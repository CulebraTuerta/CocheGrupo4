using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DetectorCarril : MonoBehaviour
{
    [SerializeField] private SpriteRenderer pista;
    [SerializeField] private Texture2D mascara;

    [Header("Aviso fuera del carril")]
    [SerializeField, Range(0.5f, 3f)] private float pulsosPorSegundo = 1.5f;
    [SerializeField] private Shader avisoAmarillo;

    private SpriteRenderer coche;
    private Rigidbody2D cuerpo;
    private Material original, amarillo;
    private static readonly int Pulso = Shader.PropertyToID("_Pulso");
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
        original = coche.sharedMaterial;
        if (avisoAmarillo) amarillo = new Material(avisoAmarillo);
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
        if (amarillo)
        {
            if (coche.sharedMaterial != amarillo) coche.sharedMaterial = amarillo;
            amarillo.SetFloat(Pulso, intensidad);
        }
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
        if (coche.sharedMaterial == amarillo) coche.sharedMaterial = original;
    }

    private void OnDestroy()
    {
        if (amarillo) Destroy(amarillo);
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
