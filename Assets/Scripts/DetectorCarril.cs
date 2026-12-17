using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DetectorCarril : MonoBehaviour
{
    [SerializeField] private SpriteRenderer pista;
    [SerializeField] private Texture2D mascara;

    [Header("Aviso fuera del carril")]
    [SerializeField, Range(0.5f, 3f)] private float pulsosPorSegundo = 1.5f;
    [SerializeField, Range(0.2f, 1f)] private float opacidadMinima = 0.55f;

    private SpriteRenderer coche;
    private Rigidbody2D cuerpo;
    private Color colorNormal;
    private float fasePulso;
    private bool estabaEnCarril;

    public event System.Action Salida;

    public void Configurar(SpriteRenderer imagen, Texture2D mapa)
    {
        pista = imagen;
        mascara = mapa;
        enabled = true;
        estabaEnCarril = EstaEnCarril();
        RestaurarColor();
    }

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        coche = GetComponent<SpriteRenderer>();
        colorNormal = coche.color;
    }

    private void LateUpdate()
    {
        if (pista == null || pista.sprite == null || mascara == null)
        {
            estabaEnCarril = false;
            RestaurarColor();
            return;
        }

        bool enCarril = EstaEnCarril();
        if (estabaEnCarril && !enCarril)
        {
            Salida?.Invoke();
            AudioNeuroDrive.Instancia?.ReproducirAlarmaFueraDePista();
        }

        estabaEnCarril = enCarril;
        if (enCarril)
        {
            RestaurarColor();
            return;
        }

        // Empieza con un pulso visible y vuelve suavemente al color normal.
        float intensidad = (1f + Mathf.Cos(fasePulso * 2f * Mathf.PI)) * 0.5f;
        Color colorPulso = new Color(
            colorNormal.r * 0.8f,
            colorNormal.g * 0.45f,
            colorNormal.b * 0.45f,
            colorNormal.a * opacidadMinima);
        coche.color = Color.Lerp(colorNormal, colorPulso, intensidad);
        fasePulso = Mathf.Repeat(fasePulso + Time.deltaTime * pulsosPorSegundo, 1f);
    }

    private void OnDisable()
    {
        estabaEnCarril = false;
        if (coche != null)
        {
            RestaurarColor();
        }
    }

    private void RestaurarColor()
    {
        fasePulso = 0f;
        coche.color = colorNormal;
    }

    public bool EstaEnCarril()
    {
        Vector3 punto = pista.transform.InverseTransformPoint(cuerpo ? (Vector3)cuerpo.position : transform.position);
        Bounds limites = pista.sprite.bounds;

        float u = (punto.x - limites.min.x) / limites.size.x;
        float v = (punto.y - limites.min.y) / limites.size.y;

        if (u < 0f || u > 1f || v < 0f || v > 1f)
        {
            return false;
        }

        return mascara.GetPixelBilinear(pista.flipX ? 1f - u : u, v).r < 0.5f;
    }
}
