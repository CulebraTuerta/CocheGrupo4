using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNeuroDrive : MonoBehaviour
{
    public static readonly string[] Niveles = { "Iniciacion", "Intermedio", "Avanzado" };

    [SerializeField] private IconoAudio iconoMusica, iconoSonidos;
    [SerializeField] private TMPro.TMP_Text textoSonidos;

    private void OnEnable()
    {
        iconoMusica.Mostrar(AudioNeuroDrive.MusicaActiva ? 100 : 0);
        iconoSonidos.Mostrar(AudioNeuroDrive.Sonidos);
        textoSonidos.text = $"{AudioNeuroDrive.Sonidos}%";
    }

    public void Musica()
    {
        AudioNeuroDrive.AlternarMusica();
        iconoMusica.Mostrar(AudioNeuroDrive.MusicaActiva ? 100 : 0);
    }

    public void Sonidos()
    {
        AudioNeuroDrive.CambiarSonidos();
        iconoSonidos.Mostrar(AudioNeuroDrive.Sonidos);
        textoSonidos.text = $"{AudioNeuroDrive.Sonidos}%";
    }

    public void Jugar()
    {
        SceneManager.LoadScene(Niveles[Mathf.Clamp(ConfiguracionDificultad.NivelGuardado, 0, 2)]);
    }

    public void SalirJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Demostracion()
    {
        SceneManager.LoadScene("Circuito");
    }
}