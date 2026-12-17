using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarraPartida : MonoBehaviour
{
    public Button[] opciones;
    public Button cerrar, espejo, salir, siguiente, salirResultado;
    public TMP_Text tiempo, salidas, pista, resumen;
    public GameObject resultados;
    [Header("Textos dinámicos")]
    public string prefijoC = "C = ";
    public string abierta = "Abierta", cerrada = "Cerrada", etiquetaSalidas = "Salidas";
    public string etiquetaTiempo = "Tiempo";
    public Color activo = new Color32(205, 56, 44, 255);
    public Color normal = new Color32(20, 42, 69, 255);

    public void Marcar(Button boton, bool seleccionado)
    {
        boton.image.color = seleccionado ? activo : normal;
    }
}
