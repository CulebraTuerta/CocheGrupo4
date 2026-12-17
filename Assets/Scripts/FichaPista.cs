using UnityEngine;

[CreateAssetMenu(menuName = "NeuroDrive/Pista")]
public class FichaPista : ScriptableObject
{
    [System.Serializable]
    public class Variante
    {
        public Sprite imagen;
        public Texture2D mascara;
        [Tooltip("Coordenadas normalizadas desde abajo a la izquierda")]
        public Vector2 salida, meta;
        public Vector2 direccionSalida, direccionMeta;
        [Min(0.001f)] public float anchoMeta = 0.065f;
        public bool Disponible => imagen && mascara && mascara.isReadable;
    }
    public string titulo;
    public Variante abierta;
}
