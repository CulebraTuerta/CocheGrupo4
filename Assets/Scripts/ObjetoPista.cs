using UnityEngine;
using UnityEngine.UI;

// Dibujo vectorial en el espacio de la pista. No intercepta clics de la barra.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class ObjetoPista : MaskableGraphic
{
    public bool EsCopa { get; private set; }
    bool tocado;
    Vector3 origen;
    float instante;

    public static ObjetoPista Crear(bool copa, Transform padre)
    {
        var raiz = new GameObject(copa ? "Trofeo" : "Cono", typeof(RectTransform), typeof(CanvasRenderer));
        raiz.transform.SetParent(padre, false);
        var objeto = raiz.AddComponent<ObjetoPista>();
        objeto.EsCopa = copa;
        objeto.raycastTarget = false;
        objeto.rectTransform.sizeDelta = Vector2.one * 100;
        return objeto;
    }

    public void Colocar(Vector2 posicion)
    {
        origen = posicion;
        transform.SetPositionAndRotation(origen, Quaternion.identity);
        transform.localScale = Vector3.one * (EsCopa ? 0.0048f : 0.0039f);
        tocado = false;
        gameObject.SetActive(true);
        canvasRenderer.SetAlpha(1);
    }

    public bool Tocar(Vector2 coche)
    {
        float radio = EsCopa ? 0.285f : 0.185f;
        if (tocado || (coche - (Vector2)origen).sqrMagnitude > radio * radio) return false;
        tocado = true;
        instante = Time.time;
        return true;
    }

    void Update()
    {
        if (!tocado) return;
        float t = Mathf.Clamp01((Time.time - instante) / (EsCopa ? 0.35f : 0.16f));
        if (EsCopa)
        {
            transform.position = origen + Vector3.up * (0.52f * t);
            transform.localScale = Vector3.one * (0.0048f * (1 + t * 0.6f));
            canvasRenderer.SetAlpha(1 - t * t);
            if (t >= 1) gameObject.SetActive(false);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, -72 * t);
            canvasRenderer.SetAlpha(1 - 0.57f * t);
        }
    }

    protected override void OnPopulateMesh(VertexHelper m)
    {
        m.Clear();
        Color32 borde = new Color32(20, 19, 35, 255);
        Color32 blanco = new Color32(255, 254, 226, 255);
        Color32 oro = new Color32(255, 201, 30, 255);
        Color32 sombra = new Color32(187, 94, 8, 255);
        Color32 naranja = new Color32(255, 91, 13, 255);

        void Pieza(float y, float arriba, float baseY, float abajo, Color32 tono, float x = 0)
        {
            int k = m.currentVertCount;
            m.AddVert(new Vector3(x-arriba,y), tono, Vector2.zero);
            m.AddVert(new Vector3(x+arriba,y), tono, Vector2.zero);
            m.AddVert(new Vector3(x+abajo,baseY), tono, Vector2.zero);
            m.AddVert(new Vector3(x-abajo,baseY), tono, Vector2.zero);
            m.AddTriangle(k,k+1,k+2);
            m.AddTriangle(k,k+2,k+3);
        }

        if (EsCopa)
        {
            // Asas, pie y copa facetada con borde iluminado.
            foreach (int lado in new[] { -1, 1 })
            {
                Pieza(32,13,-2,7,borde, lado*33);
                Pieza(28,10,2,5,oro, lado*33);
                Pieza(22,4,9,2,borde, lado*33);
            }
            Pieza(0,11,-32,10,borde);
            Pieza(-22,22,-42,29,borde);
            Pieza(0,7,-28,6,oro);
            Pieza(-25,17,-32,21,oro);
            Pieza(-33,12,-38,12,blanco);
            Pieza(41,32,1,22,borde);
            Pieza(2,23,-12,9,borde);
            Pieza(36,27,3,18,oro);
            Pieza(4,18,-7,7,oro);
            Pieza(31,5,6,2,sombra,15);
            Pieza(31,4,8,2,blanco,-13);
            Pieza(38,28,32,28,blanco);
        }
        else
        {
            Pieza(-19,36,-38,46,borde);
            Pieza(-38,46,-45,42,borde);
            Pieza(-23,33,-36,40,naranja);
            Pieza(45,10,-32,35,borde);
            Pieza(41,6,-28,29,naranja);
            Pieza(27,11,15,15,blanco);
            Pieza(1,19,-13,24,blanco);
            Pieza(-29,29,-34,32,sombra);
            Pieza(-37,39,-40,38,naranja);
        }
    }
}
