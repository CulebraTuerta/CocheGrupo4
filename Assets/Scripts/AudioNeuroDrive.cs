using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class AudioNeuroDrive : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string escenaMenu = "MainMenu";
    [SerializeField] private string escenaJuego = "Circuito";

    [Header("Clips")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaJuego;
    [SerializeField] private AudioClip clicBoton;
    [SerializeField] private AudioClip motorAuto;
    [SerializeField] private AudioClip meta;
    [SerializeField] private AudioClip contadorInicio;
    [SerializeField] private AudioClip alarmaFueraDePista;

    [SerializeField] private AudioClip copa, cono;

    [Header("Volumen")]
    [SerializeField, Range(0f, 1f)] private float volumenMusica = 0.35f;
    [SerializeField, Range(0f, 1f)] private float volumenEfectos = 0.65f;
    [SerializeField, Range(0f, 1f)] private float volumenMotor = 0.25f;
    [SerializeField, Min(0.01f)] private float velocidadMotorMaxima = 1f;

    public static AudioNeuroDrive Instancia { get; private set; }

    private const string ClaveMusica = "NeuroDrive.Musica";
    private const string ClaveSonidos = "NeuroDrive.Sonidos";
    public static bool MusicaActiva => PlayerPrefs.GetInt(ClaveMusica, 1) != 0;
    public static string TextoMusica => MusicaActiva ? "Música: Sí" : "Música: No";
    public static int Sonidos => Mathf.Clamp(PlayerPrefs.GetInt(ClaveSonidos, 100), 0, 100);

    public static void AlternarMusica()
    {
        PlayerPrefs.SetInt(ClaveMusica, MusicaActiva ? 0 : 1);
        PlayerPrefs.Save();
        if (Instancia) Instancia.musica.mute = !MusicaActiva;
    }

    public static void CambiarSonidos()
    {
        PlayerPrefs.SetInt(ClaveSonidos, Sonidos == 0 ? 100 : Mathf.Max(0, Sonidos - 25));
        PlayerPrefs.Save();
        if (Instancia) Instancia.AplicarSonidos();
    }

    private float nivelSonidos;
    private void AplicarSonidos()
    {
        nivelSonidos = Sonidos / 100f;
        efectos.volume = nivelSonidos;
        motor.mute = nivelSonidos == 0f;
    }

    private AudioSource musica;
    private AudioSource efectos;
    private AudioSource motor;
    private bool enJuego;
    private float respuestaMotor;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
        musica = CrearFuente(true);
        efectos = CrearFuente(false);
        motor = CrearFuente(true);
        AplicarSonidos();
        musica.mute = !MusicaActiva;
        motor.volume = 0f;
    }

    private void Start()
    {
        if (Instancia != this) return;

        SceneManager.sceneLoaded += PrepararEscena;
        PrepararEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        if (Instancia != this) return;

        SceneManager.sceneLoaded -= PrepararEscena;
        Instancia = null;
    }

    private void Update()
    {
        if (!enJuego || !motor.isPlaying) return;

        float mezcla = 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime);
        motor.volume = Mathf.Lerp(motor.volume, respuestaMotor * volumenMotor * nivelSonidos, mezcla);
        motor.pitch = Mathf.Lerp(motor.pitch, Mathf.Lerp(0.8f, 1.45f, respuestaMotor), mezcla);
    }

    public void ActualizarMotor(float velocidadMetrosPorSegundo)
    {
        respuestaMotor = Mathf.Clamp01(velocidadMetrosPorSegundo / Mathf.Max(0.01f, velocidadMotorMaxima));
    }

    public void ReproducirCopa() => ReproducirEfecto(copa);
    public void ReproducirChoque() => ReproducirEfecto(cono);
    public void ReproducirClic() => ReproducirEfecto(clicBoton);
    public void ReproducirMeta() => ReproducirEfecto(meta);
    public void ReproducirContador() => ReproducirEfecto(contadorInicio);
    public void ReproducirAlarmaFueraDePista() => ReproducirEfecto(alarmaFueraDePista);

    private void PrepararEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single) return;

        enJuego = escena.name == escenaJuego || System.Array.IndexOf(MenuNeuroDrive.Niveles, escena.name) >= 0;
        musica.Stop();
        musica.clip = enJuego ? musicaJuego : escena.name == escenaMenu ? musicaMenu : null;
        musica.volume = volumenMusica;
        if (musica.clip != null) musica.Play();

        if (escena.name == escenaMenu)
        {
            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                foreach (UnityEngine.UI.Button boton in raiz.GetComponentsInChildren<UnityEngine.UI.Button>(true))
                {
                    boton.onClick.AddListener(ReproducirClic);
                }
            }
        }

        motor.Stop();
        respuestaMotor = 0f;
        motor.volume = 0f;
        motor.pitch = 0.8f;
        motor.clip = enJuego ? motorAuto : null;
        if (motor.clip != null) motor.Play();
    }

    private AudioSource CrearFuente(bool repetir)
    {
        AudioSource fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = repetir;
        fuente.spatialBlend = 0f;
        return fuente;
    }

    private void ReproducirEfecto(AudioClip clip)
    {
        if (clip != null && efectos != null)
        {
            efectos.PlayOneShot(clip, volumenEfectos);
        }
    }
}
