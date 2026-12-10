using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNeuroDrive : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Circuito");
    }
}