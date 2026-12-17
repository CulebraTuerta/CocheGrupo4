using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(UIDocument))]
public sealed class DemostracionAdmitancia : MonoBehaviour
{
    [SerializeField] private Transform coche;
    [SerializeField] private Camera camaraPista;
    [SerializeField] private SpriteRenderer pista;
    [SerializeField] private string escenaMenu = "MainMenu";
    [SerializeField, Min(0.01f)] private float unidadesUnityPorMetro = 1f;

    [Header("Encuadre")]
    [SerializeField, Range(0.50f, 0.85f)] private float AnchoPista = 0.66f;
    [Tooltip("Fracción central de la imagen que contiene todo el recorrido, incluido el margen de seguridad.")]
    [SerializeField, Range(0.75f, 1f)] private float zonaVisible = 0.79f;
    [SerializeField] private bool encuadreAutomatico = true;

    [Header("Amortiguamiento (N·s/m)")]
    [SerializeField, Min(0.01f)] private float c1 = 4f, c2 = 6f, c3 = 8f;

    private const float Masa = 2f;
    private const float Fuerza = 4f;
    private const float DuracionPulso = 2f;
    private const float DuracionPrueba = 5f;
    private static readonly Color Cian = new Color32(83, 229, 248, 255);
    private static readonly Color Amarillo = new Color32(255, 201, 68, 255);
    private static readonly Color Gris = new Color32(127, 149, 178, 255);

    private readonly List<Vector2> actual = new List<Vector2>();
    private readonly List<Vector2>[,] curvas = new List<Vector2>[2, 3];
    private readonly Color[] colores = { Cian, Amarillo, new Color32(246, 139, 218, 255) };
    private readonly Button[] opciones = new Button[3];
    private readonly Label[] leyenda = new Label[3];
    private VisualElement grafico, vectores, panel;
    private Label estado, lectura, tituloGrafico;
    private Button horizontal, diagonal;
    private Vector3 salida;
    private Quaternion rotacionSalida;
    private Vector2 fuerzaJuego, velocidad, fuerzaPulso;
    private Vector2Int pantalla;
    private float[] valores;
    private float tiempo, escala;
    private int seleccion, tipo;
    private float c => valores[seleccion];
    private bool listo, enCurso, completa, mixta;

    private void Start()
    {
        UIDocument documento = GetComponent<UIDocument>();
        if (coche == null || camaraPista == null || documento.panelSettings == null || (encuadreAutomatico && pista == null))
        {
            Debug.LogError("Asigna Coche, Cámara Pista y Panel Settings. El encuadre automático también requiere Pista.", this);
            return;
        }

        valores = new[] { c1, c2, c3 };
        escala = Mathf.Ceil(10f * Fuerza / Mathf.Min(c1, c2, c3)) / 10f;
        salida = coche.position;
        rotacionSalida = coche.rotation;
        CrearPanel(documento.rootVisualElement);
        AjustarCamara();
        ActualizarPanel();
        listo = true;
    }

    private void Update()
    {
        if (!listo) return;
        if (pantalla.x != Screen.width || pantalla.y != Screen.height) AjustarCamara();
        lectura.text = $"Fuerza simulada: {fuerzaJuego.magnitude:F2} N  |  Velocidad: {velocidad.magnitude:F2} m/s";
        AudioNeuroDrive.Instancia?.ActualizarMotor(velocidad.magnitude);
        vectores.MarkDirtyRepaint();
    }

    private void FixedUpdate()
    {
        if (!listo) return;
        float paso = Time.fixedDeltaTime;
        if (!enCurso)
        {
            fuerzaJuego = LeerFlechas() * Fuerza;
            Integrar(fuerzaJuego, paso);
            return;
        }

        float fin = Mathf.Min(tiempo + paso, DuracionPrueba);
        if (tiempo < DuracionPulso)
        {
            float finConFuerza = Mathf.Min(fin, DuracionPulso);
            Integrar(fuerzaPulso, finConFuerza - tiempo);
            tiempo = finConFuerza;
        }

        if (fin > tiempo) Integrar(Vector2.zero, fin - tiempo);
        tiempo = fin;
        fuerzaJuego = tiempo < DuracionPulso ? fuerzaPulso : Vector2.zero;
        actual.Add(new Vector2(tiempo, velocidad.magnitude));
        grafico.MarkDirtyRepaint();

        if (tiempo >= DuracionPrueba)
        {
            enCurso = false;
            completa = true;
            if (!mixta) curvas[tipo, seleccion] = new List<Vector2>(actual);
            ActualizarPanel();
        }
    }

    private void Integrar(Vector2 fuerza, float paso)
    {
        // Solución de m dv/dt = F - c v para una fuerza constante durante el paso.
        float tasa = c / Masa;
        float factor = 1f - Mathf.Exp(-tasa * paso);
        Vector2 equilibrio = fuerza / c;
        Vector2 diferencia = velocidad - equilibrio;
        Vector2 desplazamiento = equilibrio * paso + diferencia * (factor / tasa);
        velocidad -= diferencia * factor;
        coche.position += (Vector3)(desplazamiento * unidadesUnityPorMetro);
        if (velocidad.sqrMagnitude > 0.0001f)
        {
            float angulo = Mathf.Atan2(velocidad.y, velocidad.x) * Mathf.Rad2Deg - 90f;
            coche.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    private static Vector2 LeerFlechas()
    {
        Vector2 entrada = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            entrada.x = (teclado.rightArrowKey.isPressed ? 1f : 0f) - (teclado.leftArrowKey.isPressed ? 1f : 0f);
            entrada.y = (teclado.upArrowKey.isPressed ? 1f : 0f) - (teclado.downArrowKey.isPressed ? 1f : 0f);
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        entrada.x = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        entrada.y = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
#endif
        // Ejes de pantalla: (F_Y del robot, F_X del robot).
        return Vector2.ClampMagnitude(entrada, 1f);
    }

    private void AjustarCamara()
    {
        pantalla = new Vector2Int(Screen.width, Screen.height);
        float aspecto = pantalla.x / (float)Mathf.Max(1, pantalla.y);
        float ancho = Mathf.Min(AnchoPista, 1.25f / aspecto, 0.54f + 0.12f * (aspecto - 1f) / 0.78f);
        vectores.style.width = Length.Percent(ancho * 100f);
        panel.style.width = Length.Percent((1f - ancho) * 100f);
        camaraPista.rect = new Rect(0f, 0f, ancho, 1f);
        camaraPista.orthographic = true;
        camaraPista.clearFlags = CameraClearFlags.SolidColor;
        camaraPista.backgroundColor = new Color32(226, 188, 151, 255);
        if (!encuadreAutomatico || pista == null) return;
        Bounds imagen = pista.bounds;
        camaraPista.orthographicSize = zonaVisible * Mathf.Max(imagen.extents.y,
            imagen.extents.x / (aspecto * ancho));
        camaraPista.transform.position = new Vector3(imagen.center.x, imagen.center.y, camaraPista.transform.position.z);
    }

    private void Seleccionar(int indice)
    {
        if (seleccion == indice) return;
        if (enCurso && c != valores[indice]) mixta = true;
        seleccion = indice;
        ActualizarPanel();
    }

    private void EjecutarPulso(int modo)
    {
        Reiniciar();
        tipo = modo;
        fuerzaPulso = Fuerza * (tipo == 0 ? Vector2.right : Vector2.one.normalized);
        fuerzaJuego = fuerzaPulso;
        actual.Add(Vector2.zero);
        enCurso = true;
        ActualizarPanel();
    }

    private void Reiniciar()
    {
        actual.Clear();
        enCurso = completa = mixta = false;
        fuerzaJuego = velocidad = Vector2.zero;
        tiempo = 0f;
        coche.SetPositionAndRotation(salida, rotacionSalida);
        ActualizarPanel();
    }

    private void CrearPanel(VisualElement raiz)
    {
        raiz.Clear();
        raiz.pickingMode = PickingMode.Ignore;
        vectores = new VisualElement { pickingMode = PickingMode.Ignore };
        vectores.style.position = Position.Absolute;
        vectores.style.left = 0;
        vectores.style.height = Length.Percent(100f);
        vectores.style.overflow = Overflow.Hidden;
        vectores.generateVisualContent += DibujarVectores;
        raiz.Add(vectores);

        panel = new ScrollView();
        panel.style.position = Position.Absolute;
        panel.style.right = 0;
        panel.style.top = 0;
        panel.style.bottom = 0;
        panel.style.backgroundColor = new StyleColor((Color)new Color32(8, 24, 49, 255));
        panel.contentContainer.style.paddingLeft = 14;
        panel.contentContainer.style.paddingRight = 14;
        panel.contentContainer.style.paddingTop = 14;
        raiz.Add(panel);
        panel.style.paddingTop = 22;
        Texto(panel, "NEURODRIVE    /    NIVEL 01", Cian, 16);
        Texto(panel, "Demostración de admitancia", Color.white, 26);
        Texto(panel, "Amortiguamiento C (N·s/m)", Gris, 18);
        VisualElement fila = Fila(panel);
        for (int i = 0; i < 3; i++)
        {
            int indice = i;
            opciones[i] = Boton(fila, $"C = {valores[i]}", () => Seleccionar(indice));
        }
        estado = Texto(panel, "", Amarillo, 17);
        lectura = Texto(panel, "", Color.white, 17);
        Texto(panel, "Fuerza en cian · Velocidad en amarillo", Gris, 15);
        horizontal = Boton(panel, "Aplicar pulso de 4 N durante 2 s", () => EjecutarPulso(0));
        diagonal = Boton(panel, "Pulso diagonal X + Y", () => EjecutarPulso(1));
        tituloGrafico = Texto(panel, "", Color.white, 20);
        tituloGrafico.style.marginTop = 18;
        VisualElement claves = Fila(panel);
        for (int i = 0; i < 3; i++)
        {
            leyenda[i] = Texto(claves, "", colores[i], 16);
            leyenda[i].style.flexGrow = 1;
        }
        grafico = new VisualElement();
        grafico.style.height = 290;
        grafico.style.marginLeft = 52;
        grafico.style.marginRight = 14;
        grafico.style.marginTop = 14;
        grafico.style.marginBottom = 28;
        grafico.generateVisualContent += DibujarGrafico;
        panel.Add(grafico);
        for (int i = 0; i <= 5; i++)
        {
            Marca(i.ToString(), i * 20, 100, -15, 3);
            Marca((escala * i / 5f).ToString("0.##"), 0, 100 - i * 20, -48, -10);
        }
        Texto(panel, "Tiempo (s)    ·    Fin del pulso en 2 s", Gris, 16);
        VisualElement acciones = Fila(panel);
        Boton(acciones, "Volver", Volver);
        Boton(acciones, "Reiniciar", Reiniciar);
        Boton(acciones, "Borrar historial", () =>
        {
            System.Array.Clear(curvas, 0, curvas.Length);
            ActualizarPanel();
        });
        Texto(panel, "Usa las flechas para conducir entre pruebas.", Gris, 13);
    }

    private void Volver()
    {
        if (Application.CanStreamedLevelBeLoaded(escenaMenu))
            SceneManager.LoadScene(escenaMenu);
        else
            Debug.LogWarning($"La escena {escenaMenu} debe existir en la lista de escenas.", this);
    }

    private static VisualElement Fila(VisualElement padre)
    {
        VisualElement fila = new VisualElement();
        fila.style.flexDirection = FlexDirection.Row;
        fila.style.flexWrap = Wrap.Wrap;
        padre.Add(fila);
        return fila;
    }

    private static Label Texto(VisualElement padre, string texto, Color color, int tamano)
    {
        Label etiqueta = new Label(texto);
        etiqueta.style.color = color;
        etiqueta.style.fontSize = tamano;
        etiqueta.style.whiteSpace = WhiteSpace.Normal;
        etiqueta.style.marginBottom = 6;
        padre.Add(etiqueta);
        return etiqueta;
    }

    private static Button Boton(VisualElement padre, string texto, System.Action accion)
    {
        Button boton = new Button(() =>
        {
            AudioNeuroDrive.Instancia?.ReproducirClic();
            accion();
        }) { text = texto };
        boton.style.flexGrow = 1;
        boton.style.minHeight = 44;
        boton.style.fontSize = 17;
        boton.style.marginBottom = 5;
        boton.style.color = Color.white;
        boton.style.backgroundColor = new StyleColor((Color)new Color32(32, 54, 81, 255));
        padre.Add(boton);
        return boton;
    }

    private void Marca(string texto, float x, float y, float dx, float dy)
    {
        Label marca = Texto(grafico, texto, Gris, 15);
        marca.style.position = Position.Absolute;
        marca.style.left = Length.Percent(x);
        marca.style.top = Length.Percent(y);
        marca.style.marginLeft = dx;
        marca.style.marginTop = dy;
        marca.style.width = 32;
        marca.style.unityTextAlign = TextAnchor.MiddleCenter;
    }

    private void ActualizarPanel()
    {
        for (int i = 0; i < 3; i++)
        {
            bool activa = i == seleccion;
            opciones[i].style.backgroundColor = activa ? colores[i] : (Color)new Color32(32, 54, 81, 255);
            opciones[i].style.color = activa ? Color.black : Color.white;
            leyenda[i].text = $"C = {valores[i]}" + (curvas[tipo, i] == null ? "  —" : "  ●");
        }
        string fase = enCurso ? "En curso" : completa ? "Completada" : "Lista";
        estado.text = $"C = {c} N·s/m   ·   " + (mixta ? "C variable. No se guarda esta prueba." : fase);
        tituloGrafico.text = "Velocidad (m/s)   ·   " + (tipo == 0 ? "Horizontal X" : "Diagonal X + Y");
        horizontal.SetEnabled(!enCurso);
        diagonal.SetEnabled(!enCurso);
        grafico.MarkDirtyRepaint();
    }

    private void DibujarGrafico(MeshGenerationContext contexto)
    {
        Rect area = grafico.contentRect;
        if (area.width <= 0f || area.height <= 0f) return;
        Painter2D p = contexto.painter2D;
        Color rejilla = new Color32(42, 65, 92, 255);
        for (int i = 0; i <= 5; i++)
        {
            float x = area.width * i / 5f;
            float y = area.height * (1f - i / 5f);
            Linea(p, new Vector2(0, y), new Vector2(area.width, y), i == 0 ? Gris : rejilla, 1f);
            Linea(p, new Vector2(x, 0), new Vector2(x, area.height),
                i == 0 || i == DuracionPulso ? Gris : rejilla, i == DuracionPulso ? 2f : 1f);
        }
        for (int i = 0; i < 3; i++)
            Trazo(p, curvas[tipo, i], area, colores[i]);
        if (enCurso && !mixta) Trazo(p, actual, area, colores[seleccion]);
    }

    private void Trazo(Painter2D p, List<Vector2> datos, Rect area, Color color)
    {
        if (datos == null || datos.Count < 2) return;
        p.strokeColor = color;
        p.lineWidth = 3f;
        p.BeginPath();
        p.MoveTo(new Vector2(0, area.height));
        for (int i = 1; i < datos.Count; i++)
            p.LineTo(new Vector2(area.width * datos[i].x / DuracionPrueba,
                area.height * (1f - datos[i].y / escala)));
        p.Stroke();
    }

    private void DibujarVectores(MeshGenerationContext contexto)
    {
        Vector3 vista = camaraPista.WorldToViewportPoint(coche.position);
        if (vista.z <= 0f) return;
        Vector2 origen = new Vector2(vista.x * vectores.contentRect.width, (1f - vista.y) * vectores.contentRect.height);
        Flecha(contexto.painter2D, origen + Vector2.up * 5f, fuerzaJuego * 12f, Cian);
        Flecha(contexto.painter2D, origen - Vector2.up * 5f, velocidad * 68f, Amarillo);
    }

    private static void Flecha(Painter2D p, Vector2 origen, Vector2 vector, Color color)
    {
        vector.y = -vector.y;
        if (vector.sqrMagnitude < 4f) return;
        Vector2 punta = origen + vector;
        Vector2 basePunta = punta - vector.normalized * 7f;
        Vector2 ala = Vector2.Perpendicular(vector.normalized) * 4f;
        Linea(p, origen, punta, color, 3f);
        Linea(p, basePunta - ala, punta, color, 3f);
        Linea(p, punta, basePunta + ala, color, 3f);
    }

    private static void Linea(Painter2D p, Vector2 inicio, Vector2 fin, Color color, float ancho)
    {
        p.strokeColor = color;
        p.lineWidth = ancho;
        p.BeginPath();
        p.MoveTo(inicio);
        p.LineTo(fin);
        p.Stroke();
    }
}
