using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Partida : MonoBehaviour
{
    public CatalogoPistas catalogo;
    public BarraPartida barra;
    public SpriteRenderer pista, fondo;
    public Camera camara;
    public DetectorCarril detector;
    public Rigidbody2D coche;
    public BoxCollider2D meta;
    [Min(0.01f)] public float c1 = 4, c2 = 6, c3 = 8;
    CatalogoPistas.Sesion sesion;
    FichaPista ficha;
    FichaPista.Variante ruta;
    bool espejo, jugando;
    int seleccion, salidas, trofeos, choques, totalTrofeos;
    readonly ObjetoPista[] objetos = new ObjetoPista[8];
    Canvas elementos;
    float inicio;
    Vector2 velocidad, sentido, anterior;
    Vector2Int pantalla;
    Texture2D fondoSuave;
    float C => seleccion == 0 ? c1 : seleccion == 1 ? c2 : c3;

    void Start()
    {
        // Contorno del sprite Coche (100 píxeles por unidad), sin el margen transparente.
        var carroceria = coche.gameObject.AddComponent<PolygonCollider2D>();
        carroceria.isTrigger = true;
        carroceria.points = new Vector2[] {
            new(-2.2f,6.8f), new(2.2f,6.8f), new(3.1f,5.8f), new(3.5f,4.7f),
            new(3.5f,1.1f), new(3.15f,0.6f), new(3.5f,-3.3f), new(3.5f,-5.1f),
            new(2.5f,-6.8f), new(-2.5f,-6.8f), new(-3.5f,-5.1f), new(-3.5f,-3.3f),
            new(-3.15f,0.6f), new(-3.5f,1.1f), new(-3.5f,4.7f), new(-3.1f,5.8f)
        };
        // La meta conserva el detector central original.
        Physics2D.IgnoreCollision(carroceria, meta);
        elementos = new GameObject("Objetos de pista", typeof(Canvas)).GetComponent<Canvas>();
        elementos.renderMode = RenderMode.WorldSpace;
        elementos.sortingOrder = 2;
        sesion = new CatalogoPistas.Sesion(catalogo);
        detector.Salida += Contar;
        for (int i = 0; i < 3; i++)
        {
            int indice = i;
            Vincular(barra.opciones[i], () => Elegir(indice));
        }
        Elegir(0);
        Vincular(barra.espejo, () => { espejo = !espejo; Comenzar(); });
        Vincular(barra.musica, () =>
        {
            AudioNeuroDrive.AlternarMusica();
            MostrarMusica();
        });
        MostrarMusica();
        Vincular(barra.reiniciar, Comenzar);
        Vincular(barra.siguiente, Siguiente);
        Vincular(barra.salir, Salir);
        Vincular(barra.salirResultado, Salir);
        Siguiente();
    }

    static void Vincular(Button boton, UnityEngine.Events.UnityAction accion)
    {
        boton.onClick.AddListener(() => AudioNeuroDrive.Instancia?.ReproducirClic());
        boton.onClick.AddListener(accion);
    }

    void MostrarMusica()
    {
        barra.musica.GetComponentInChildren<TMP_Text>().text = AudioNeuroDrive.TextoMusica;
        barra.Marcar(barra.musica, AudioNeuroDrive.MusicaActiva);
    }

    void Elegir(int valor)
    {
        seleccion = valor;
        for (int i = 0; i < 3; i++)
        {
            Button boton = barra.opciones[i];
            barra.Marcar(boton, i == valor);
            boton.GetComponentInChildren<TMP_Text>().text = $"{barra.prefijoC}{(i == 0 ? c1 : i == 1 ? c2 : c3)}";
        }
    }

    void Siguiente()
    {
        ficha = sesion.Siguiente();
        if (!ficha)
        {
            Debug.LogError("CatÃ¡logo sin pistas con mÃ¡scara legible.", catalogo);
            Salir();
            return;
        }
        espejo = false;
        Comenzar();
    }

    Vector2 Reflejar(Vector2 v) => espejo ? new Vector2(-v.x, v.y) : v;
    Vector2 Mundo(Vector2 uv) => (Vector2)pista.bounds.center +
        Reflejar(Vector2.Scale(uv - Vector2.one * 0.5f, pista.bounds.size));
    static float Angulo(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - 90f;

    void Comenzar()
    {
        ruta = ficha.abierta;
        if (pista.sprite != ruta.imagen || !fondoSuave) PrepararFondo(ruta.imagen);
        pista.sprite = ruta.imagen;
        pista.flipX = fondo.flipX = espejo;
        Encuadrar();
        velocidad = coche.linearVelocity = Vector2.zero;
        coche.angularVelocity = 0;
        anterior = coche.position = Mundo(ruta.salida);
        coche.rotation = Angulo(Reflejar(ruta.direccionSalida));
        sentido = Reflejar(ruta.direccionMeta).normalized;
        meta.transform.SetPositionAndRotation(Mundo(ruta.meta), Quaternion.Euler(0, 0, Angulo(sentido)));
        meta.size = new Vector2(ruta.anchoMeta * pista.bounds.size.x, 0.12f);
        detector.Configurar(pista, ruta.mascara);
        salidas = trofeos = choques = 0;
        totalTrofeos = Mathf.Min(5, ruta.trofeos.Length);
        for (int i = 0; i < objetos.Length; i++)
        {
            bool copa = i < 5;
            Vector2[] puntos = copa ? ruta.trofeos : ruta.conos;
            int indice = copa ? i : i - 5;
            if (indice >= puntos.Length)
            {
                if (objetos[i]) objetos[i].gameObject.SetActive(false);
                continue;
            }
            if (!objetos[i]) objetos[i] = ObjetoPista.Crear(copa, elementos.transform);
            objetos[i].Colocar(Mundo(puntos[indice]), meta.size.x);
        }
        MostrarMarcador();
        string nivel = gameObject.scene.name;
        if (nivel == "Iniciacion") nivel = "Iniciación";
        barra.pista.text = $"<color=#53E5F8>{nivel}</color>";
        barra.Marcar(barra.espejo, espejo);
        barra.resultados.SetActive(false);
        MostrarTiempo(0);
        inicio = Time.time;
        jugando = true;
    }

    // Reduce por etapas una sola vez por imagen. El filtrado bilineal al ampliar
    // evita que en los márgenes se confunda una segunda meta con la real.
    void PrepararFondo(Sprite imagen)
    {
        const int lado = 24;
        var anteriorActivo = RenderTexture.active;
        RenderTexture temporal = null;
        try
        {
            Texture fuente = imagen.texture;
            for (int n = lado * 32; n >= lado; n /= 2)
            {
                var destino = RenderTexture.GetTemporary(n, n, 0, RenderTextureFormat.ARGB32);
                destino.filterMode = FilterMode.Bilinear;
                Graphics.Blit(fuente, destino);
                if (temporal) RenderTexture.ReleaseTemporary(temporal);
                fuente = temporal = destino;
            }
            RenderTexture.active = temporal;
            if (!fondoSuave)
            {
                fondoSuave = new Texture2D(lado, lado, TextureFormat.RGB24, false);
                fondoSuave.wrapMode = TextureWrapMode.Clamp;
                fondo.sprite = Sprite.Create(fondoSuave, new Rect(0, 0, lado, lado),
                    Vector2.one * 0.5f, lado / imagen.bounds.size.y, 0, SpriteMeshType.FullRect);
            }
            fondoSuave.ReadPixels(new Rect(0, 0, lado, lado), 0, 0);
            fondoSuave.Apply(false);
        }
        finally
        {
            RenderTexture.active = anteriorActivo;
            if (temporal) RenderTexture.ReleaseTemporary(temporal);
        }
    }

    void OnDestroy()
    {
        if (!fondoSuave) return;
        if (fondo) Destroy(fondo.sprite);
        Destroy(fondoSuave);
    }

    void Encuadrar()
    {
        pantalla = new Vector2Int(Screen.width, Screen.height);
        float aspecto = camara.aspect;
        // La barra ocupa la franja superior del Canvas de referencia.
        Canvas.ForceUpdateCanvases();
        var rect = (RectTransform)barra.transform;
        float fraccion = ((RectTransform)barra.pista.transform.parent).rect.height / rect.rect.height;
        float alto = pista.bounds.size.y / Mathf.Min(aspecto, 1f - fraccion);
        camara.orthographicSize = alto * 0.5f;
        camara.transform.position = new Vector3(0, alto * fraccion * 0.5f, -10);
        fondo.transform.localScale = Vector3.one * (alto * Mathf.Max(1f, aspecto) / pista.bounds.size.y * 1.1f);
        fondo.transform.position = new Vector3(0, camara.transform.position.y, 0);
    }

    void Update()
    {
        if (pantalla.x != Screen.width || pantalla.y != Screen.height) Encuadrar();
        if (!jugando) return;
        MostrarTiempo(Time.time - inicio);
        AudioNeuroDrive.Instancia?.ActualizarMotor(velocidad.magnitude);
    }

    void FixedUpdate()
    {
        if (!jugando) return;
        anterior = coche.position;
        var paso = Admitancia.Integrar(ref velocidad, Admitancia.LeerFlechas() * 4f, C, Time.fixedDeltaTime);
        coche.MovePosition(anterior + paso);
        if (velocidad.sqrMagnitude > 0.0001f) coche.MoveRotation(Angulo(velocidad));
    }

    void MostrarTiempo(float t)
    {
        barra.tiempo.text = $"{Reloj(t)}\n<size=75%>{barra.etiquetaSalidas}  {salidas}</size>";
    }

    void MostrarMarcador()
    {
        barra.salidas.text = $"<color=#FFD34A>Trofeos  {trofeos}/{totalTrofeos}</color>\n<color=#FFAA70>Choques  {choques}</color>";
    }

    void Contar()
    {
        if (jugando) salidas++;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!jugando) return;
        if (otro == meta)
        {
            Cruzar(otro);
            return;
        }
        if (!otro.TryGetComponent(out ObjetoPista objeto) || !objeto.Tocar()) return;
        if (objeto.EsCopa)
        {
            trofeos++;
            AudioNeuroDrive.Instancia?.ReproducirCopa();
        }
        else
        {
            choques++;
            AudioNeuroDrive.Instancia?.ReproducirChoque();
        }
        MostrarMarcador();
    }
    void OnTriggerStay2D(Collider2D otro) => Cruzar(otro);

    void Cruzar(Collider2D otro)
    {
        if (!jugando || otro != meta) return;
        Vector2 centro = meta.transform.position;
        if (Vector2.Dot(anterior - centro, sentido) >= 0 ||
            Vector2.Dot(coche.position - centro, sentido) < 0 || !detector.EstaEnCarril()) return;
        jugando = false;
        velocidad = coche.linearVelocity = Vector2.zero;
        coche.angularVelocity = 0;
        detector.enabled = false;
        float total = Time.time - inicio;
        MostrarTiempo(total);
        barra.resumen.text = $"{ficha.titulo}\n{barra.etiquetaTiempo}  {Reloj(total)}   ·   {barra.etiquetaSalidas}  {salidas}\n" +
            $"<color=#FFD34A>Trofeos  {trofeos}/{totalTrofeos}</color>   ·   <color=#FFAA70>Choques  {choques}</color>";
        barra.resultados.SetActive(true);
        AudioNeuroDrive.Instancia?.ActualizarMotor(0);
        AudioNeuroDrive.Instancia?.ReproducirMeta();
    }

    static string Reloj(float t)
    {
        int centesimas = Mathf.FloorToInt(t * 100);
        return $"{centesimas / 6000:00}:{centesimas / 100 % 60:00}.{centesimas % 100:00}";
    }
    static void Salir() => SceneManager.LoadScene("MainMenu");
}
