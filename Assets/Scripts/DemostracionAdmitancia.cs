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
    [SerializeField] private string escenaMenu = "MenuPrincipal";
    [SerializeField, Min(0.01f)] private float unidadesUnityPorMetro = 1f;

    [Header("Encuadre")]
    [SerializeField, Range(0.50f, 0.85f)] private float AnchoPista = 0.66f;
    [Tooltip("Centra la cámara sobre la pista. El zoom se ajusta en Size de la cámara.")]
    [SerializeField] private bool encuadreAutomatico;

    private const float Masa = 2f;
    private const float Fuerza = 4f;
    private const float DuracionPulso = 2f;
    private const float DuracionPrueba = 5f;
    private static readonly Color Cian = new Color32(83, 229, 248, 255);
    private static readonly Color Amarillo = new Color32(255, 201, 68, 255);
    private static readonly Color Gris = new Color32(127, 149, 178, 255);

    private readonly List<Vector2> actual = new List<Vector2>();
    private readonly List<Vector2> anterior = new List<Vector2>();
    private VisualElement grafico, vectores;
    private Label estado, historial, lectura;
    private Button opcion4, opcion8, iniciar;
    private Vector3 salida;
    private Quaternion rotacionSalida;
    private Vector2 fuerzaJuego, velocidad;
    private Vector2Int pantalla;
    private float c = 4f, cAnterior, tiempo;
    private bool listo, enCurso, completa;

    private void Start()
    {
        UIDocument documento = GetComponent<UIDocument>();
        if (coche == null || camaraPista == null || documento.panelSettings == null || (encuadreAutomatico && pista == null))
        {
            Debug.LogError("Asigna Coche, Cámara Pista y Panel Settings. El encuadre automático también requiere Pista.", this);
            return;
        }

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
            Integrar(Vector2.right * Fuerza, finConFuerza - tiempo);
            tiempo = finConFuerza;
        }

        if (fin > tiempo) Integrar(Vector2.zero, fin - tiempo);
        tiempo = fin;
        fuerzaJuego = tiempo < DuracionPulso ? Vector2.right * Fuerza : Vector2.zero;
        actual.Add(new Vector2(tiempo, velocidad.magnitude));
        grafico.MarkDirtyRepaint();

        if (tiempo >= DuracionPrueba)
        {
            enCurso = false;
            completa = true;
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
        camaraPista.rect = new Rect(0f, 0f, AnchoPista, 1f);
        camaraPista.orthographic = true;
        if (!encuadreAutomatico || pista == null) return;

        Vector3 centro = pista.bounds.center;
        camaraPista.transform.position = new Vector3(centro.x, centro.y, camaraPista.transform.position.z);
    }

    private void Seleccionar(float valor)
    {
        if (valor == c) return;
        Reiniciar();
        c = valor;
        ActualizarPanel();
    }

    private void EjecutarPulso()
    {
        Reiniciar();
        actual.Add(Vector2.zero);
        enCurso = true;
        ActualizarPanel();
    }

    private void Reiniciar()
    {
        if (completa)
        {
            anterior.Clear();
            anterior.AddRange(actual);
            cAnterior = c;
        }

        actual.Clear();
        enCurso = completa = false;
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
        vectores.style.width = Length.Percent(AnchoPista * 100f);
        vectores.style.height = Length.Percent(100f);
        vectores.style.overflow = Overflow.Hidden;
        vectores.generateVisualContent += DibujarVectores;
        raiz.Add(vectores);

        ScrollView panel = new ScrollView();
        panel.style.position = Position.Absolute;
        panel.style.right = 0;
        panel.style.top = 0;
        panel.style.bottom = 0;
        panel.style.width = Length.Percent((1f - AnchoPista) * 100f);
        panel.style.backgroundColor = new StyleColor((Color)new Color32(8, 24, 49, 255));
        panel.contentContainer.style.paddingLeft = 14;
        panel.contentContainer.style.paddingRight = 14;
        panel.contentContainer.style.paddingTop = 14;
        raiz.Add(panel);
        Texto(panel, "Demostración de admitancia", Color.white, 23);
        Texto(panel, "Amortiguamiento c (N·s/m)", Gris, 15);
        VisualElement opciones = Fila(panel);
        opcion4 = Boton(opciones, "c = 4", () => Seleccionar(4f));
        opcion8 = Boton(opciones, "c = 8", () => Seleccionar(8f));
        estado = Texto(panel, "", Cian, 15);
        historial = Texto(panel, "", Amarillo, 15);
        Texto(panel, "Velocidad (0–1 m/s)", Color.white, 16);

        grafico = new VisualElement();
        grafico.style.height = 195;
        grafico.generateVisualContent += DibujarGrafico;
        panel.Add(grafico);

        Texto(panel, "Tiempo: 0–5 s · Marca vertical: se suelta en 2 s", Gris, 13);
        lectura = Texto(panel, "", Color.white, 15);
        Texto(panel, "Vectores: fuerza en cian · velocidad en amarillo", Gris, 13);
        iniciar = Boton(panel, "Aplicar pulso de 4 N durante 2 s", EjecutarPulso);
        iniciar.style.backgroundColor = new StyleColor((Color)new Color32(168, 35, 44, 255));
        VisualElement acciones = Fila(panel);
        Boton(acciones, "Volver", Volver);
        Boton(acciones, "Reiniciar", Reiniciar);
        Boton(acciones, "Borrar historial", () =>
        {
            anterior.Clear();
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
        boton.style.minHeight = 32;
        boton.style.marginBottom = 5;
        boton.style.color = Color.white;
        boton.style.backgroundColor = new StyleColor((Color)new Color32(32, 54, 81, 255));
        padre.Add(boton);
        return boton;
    }

    private void ActualizarPanel()
    {
        estado.text = $"Actual · c = {c:0}   " + (enCurso ? "· En curso" : completa ? "· Completa" : "· Lista");
        historial.text = anterior.Count == 0 ? "Anterior · Sin prueba" : $"Anterior · c = {cAnterior:0}";
        opcion4.style.color = c == 4f ? Cian : Color.white;
        opcion8.style.color = c == 8f ? Cian : Color.white;
        opcion4.SetEnabled(!enCurso);
        opcion8.SetEnabled(!enCurso);
        iniciar.SetEnabled(!enCurso);
        grafico.MarkDirtyRepaint();
    }

    private void DibujarGrafico(MeshGenerationContext contexto)
    {
        Rect area = new Rect(12f, 8f, grafico.contentRect.width - 22f, grafico.contentRect.height - 16f);
        if (area.width <= 0f || area.height <= 0f) return;
        Painter2D p = contexto.painter2D;
        Linea(p, new Vector2(area.xMin, area.yMin), new Vector2(area.xMin, area.yMax), Gris, 1f);
        Linea(p, new Vector2(area.xMin, area.yMax), new Vector2(area.xMax, area.yMax), Gris, 1f);
        Linea(p, GraficoXY(area, new Vector2(DuracionPulso, 1f)), GraficoXY(area, new Vector2(DuracionPulso, 0f)), Gris, 1f);
        Trazo(p, anterior, area, Amarillo, true);
        Trazo(p, actual, area, Cian, false);
    }

    private static Vector2 GraficoXY(Rect area, Vector2 muestra)
    {
        return new Vector2(area.xMin + area.width * muestra.x / DuracionPrueba, area.yMax - area.height * muestra.y);
    }

    private static void Trazo(Painter2D p, List<Vector2> datos, Rect area, Color color, bool punteado)
    {
        if (datos.Count < 2) return;
        p.strokeColor = color;
        p.lineWidth = 2f;
        p.BeginPath();
        p.MoveTo(GraficoXY(area, datos[0]));
        for (int i = 1; i < datos.Count; i++)
        {
            Vector2 punto = GraficoXY(area, datos[i]);
            if (punteado && (i / 4) % 2 == 1) p.MoveTo(punto);
            else p.LineTo(punto);
        }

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
