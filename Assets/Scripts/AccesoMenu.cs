using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class AccesoMenu : MaskableGraphic, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] bool salida;
    [SerializeField] GameObject fondoAyuda, textoAyuda;
    [SerializeField] Color borde = new Color32(83, 229, 248, 255);
    [SerializeField] Color alerta = new Color32(255, 87, 83, 255);
    bool encima;
    float luz;

    public void OnPointerEnter(PointerEventData evento) => Ayuda(true);
    public void OnPointerExit(PointerEventData evento) => Ayuda(false);

    void Ayuda(bool visible)
    {
        encima = visible;
        fondoAyuda.SetActive(visible);
        textoAyuda.SetActive(visible);
    }

    protected override void OnDisable()
    {
        if (Application.isPlaying && fondoAyuda && textoAyuda) Ayuda(false);
        luz = 0;
        base.OnDisable();
    }

    void Update()
    {
        float destino = encima ? 1f : 0f;
        if (luz == destino) return;
        luz = Mathf.MoveTowards(luz, destino, Time.unscaledDeltaTime * 7);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper m)
    {
        m.Clear();
        Rect r = rectTransform.rect;
        float escala = Mathf.Min(r.width, r.height) / 80f;
        Color tono = salida ? Color.Lerp(borde, alerta, luz) : borde;
        void Vertice(Vector2 p, Color c) => m.AddVert(r.center + p * escala, c, Vector2.zero);
        Vector2 Radio(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a));

        void Disco(Vector2 centro, float radio, Color tinta, int pasos = 64)
        {
            int k = m.currentVertCount;
            Vertice(centro, tinta);
            for (int i = 0; i <= pasos; i++)
            {
                Vertice(centro + Radio(-2 * Mathf.PI * i / pasos) * radio, tinta);
                if (i > 0) m.AddTriangle(k, k+i, k+i+1);
            }
        }

        void Trazo(Vector2 a, Vector2 b)
        {
            int k = m.currentVertCount;
            Vector2 n = Vector2.Perpendicular((b-a).normalized) * 2;
            Vertice(a+n, Color.white); Vertice(b+n, Color.white);
            Vertice(b-n, Color.white); Vertice(a-n, Color.white);
            m.AddTriangle(k,k+1,k+2); m.AddTriangle(k,k+2,k+3);
            Disco(a,2,Color.white,10);
            Disco(b,2,Color.white,10);
        }

        Disco(Vector2.zero, 40, tono);
        Color fondo = Color.Lerp(color, tono, luz * 0.28f);
        fondo.a = color.a;
        Disco(Vector2.zero, 37.5f, fondo);
        if (salida)
        {
            Trazo(new Vector2(0,20),new Vector2(0,2));
            Vector2 Punto(int i) => Radio((58 - i * 296f / 40) * Mathf.Deg2Rad) * 17 + Vector2.down * 2;
            for (int i=0; i<40; i++) Trazo(Punto(i),Punto(i+1));
        }
        else
        {
            Vector2[] onda = { new(-22,0), new(-13,0), new(-6,17), new(3,-17), new(11,7), new(15,0), new(22,0) };
            for (int i=1; i<onda.Length; i++) Trazo(onda[i-1],onda[i]);
        }
    }
}
