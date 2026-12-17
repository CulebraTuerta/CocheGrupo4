using UnityEngine;
using UnityEngine.UI;

// Iconos vectoriales del menú. El tamaño de referencia es 80 unidades de alto.
public sealed class IconoAudio : MaskableGraphic
{
    [SerializeField] bool musica;
    [SerializeField] Color acento = new Color32(83, 229, 248, 255);
    [SerializeField] Color silenciado = new Color32(172, 190, 208, 255);
    int nivel = 100;

    public void Mostrar(int porcentaje)
    {
        nivel = porcentaje;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper m)
    {
        m.Clear();
        Rect r = rectTransform.rect;
        float escala = r.height / 80f;
        Vector2 centro = new Vector2(r.xMin + r.height / 2, r.center.y);
        Color tinta = nivel > 0 ? acento : silenciado;

        void Vertice(float x, float y, Color tono) =>
            m.AddVert(centro + new Vector2(x, y) * escala, tono, Vector2.zero);

        void Cuadro(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tono)
        {
            int k = m.currentVertCount;
            Vertice(a.x,a.y,tono); Vertice(b.x,b.y,tono);
            Vertice(c.x,c.y,tono); Vertice(d.x,d.y,tono);
            m.AddTriangle(k,k+1,k+2); m.AddTriangle(k,k+2,k+3);
        }

        void Linea(Vector2 a, Vector2 b, float grosor, Color tono)
        {
            Vector2 n = Vector2.Perpendicular((b-a).normalized) * (grosor/2);
            Cuadro(a+n,b+n,b-n,a-n,tono);
        }

        void Capsula(float x, float y, float largo, float radio, Color tono)
        {
            int k = m.currentVertCount;
            Vertice(x+largo/2,y,tono);
            for (int i=0; i<50; i++)
            {
                float angulo = Mathf.PI * (0.5f - (i%25)/24f - i/25);
                Vertice(x + (i<25 ? largo : 0) + Mathf.Cos(angulo)*radio,
                    y + Mathf.Sin(angulo)*radio,tono);
                m.AddTriangle(k,k+1+i,k+1+(i+1)%50);
            }
        }

        float extension = Mathf.Max(0, r.width / escala - 80);
        Capsula(0,0,extension,40,tinta);
        Capsula(0,0,extension,37.5f,color);
        if (musica)
        {
            Linea(new Vector2(-9,-10),new Vector2(-9,13),4,tinta);
            Linea(new Vector2(14,-6),new Vector2(14,17),4,tinta);
            Linea(new Vector2(-11,11),new Vector2(16,16),7,tinta);
            Capsula(-16,-11,3,6,tinta);
            Capsula(7,-7,3,6,tinta);
        }
        else
        {
            Cuadro(new Vector2(-21,7),new Vector2(-12,7),new Vector2(-12,-7),new Vector2(-21,-7),tinta);
            Cuadro(new Vector2(-12,7),new Vector2(0,17),new Vector2(0,-17),new Vector2(-12,-7),tinta);
            for (int onda=0; onda<3 && nivel>onda*33; onda++)
            {
                float radio = 9+onda*7;
                Vector2 Punto(int i) => new Vector2(Mathf.Cos((i-6)*0.12f), Mathf.Sin((i-6)*0.12f))*radio;
                for (int i=0; i<12; i++) Linea(Punto(i),Punto(i+1),3.5f,tinta);
            }
        }
        if (nivel == 0)
        {
            Linea(new Vector2(-19,19),new Vector2(19,-19),9,color);
            Linea(new Vector2(-19,19),new Vector2(19,-19),4,tinta);
        }
    }
}
