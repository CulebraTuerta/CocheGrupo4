using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNeuroDrive : MonoBehaviour
{
    public static readonly string[] Niveles = { "Iniciacion", "Intermedio", "Avanzado" };

    public void Jugar()
    {
        SceneManager.LoadScene(Niveles[Mathf.Clamp(ConfiguracionDificultad.NivelGuardado, 0, 2)]);
    }

    public void Demostracion()
    {
        SceneManager.LoadScene("Circuito");
    }
}