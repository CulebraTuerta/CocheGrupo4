using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public static class Admitancia
{
    private const float Masa = 2f;

    public static Vector2 Integrar(ref Vector2 velocidad, Vector2 fuerza, float c, float paso)
    {
        // Solución de m dv/dt = F - c v para una fuerza constante durante el paso.
        float tasa = c / Masa;
        float factor = 1f - Mathf.Exp(-tasa * paso);
        Vector2 equilibrio = fuerza / c;
        Vector2 diferencia = velocidad - equilibrio;
        Vector2 desplazamiento = equilibrio * paso + diferencia * (factor / tasa);
        velocidad -= diferencia * factor;
        return desplazamiento;
    }

    public static Vector2 LeerFlechas()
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

}
