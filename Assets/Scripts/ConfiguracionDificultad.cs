using UnityEngine;
using UnityEngine.UI;

public class ConfiguracionDificultad : MonoBehaviour
{
    private const string Clave = "NeuroDrive.Dificultad";

    [SerializeField] private Toggle iniciacion;
    [SerializeField] private Toggle intermedio;
    [SerializeField] private Toggle avanzado;

    // 0 = Iniciación, 1 = Intermedio, 2 = Avanzado
    public static int NivelGuardado => PlayerPrefs.GetInt(Clave, 0);

    public void CargarSeleccion()
    {
        switch (NivelGuardado)
        {
            case 1:
                intermedio.isOn = true;
                break;
            case 2:
                avanzado.isOn = true;
                break;
            default:
                iniciacion.isOn = true;
                break;
        }
    }

    public void GuardarSeleccion()
    {
        int nivel = 0;
        if (intermedio.isOn) nivel = 1;
        if (avanzado.isOn) nivel = 2;

        PlayerPrefs.SetInt(Clave, nivel);
        PlayerPrefs.Save();
    }
}
