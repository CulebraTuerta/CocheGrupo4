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
        [Tooltip("Posiciones normalizadas desde abajo a la izquierda. Máximo 5 copas y 3 conos.")]
        public Vector2[] trofeos = new Vector2[0], conos = new Vector2[0];
        public bool Disponible => imagen && mascara && mascara.isReadable;
    }
    public string titulo;
    public Variante abierta;
}
