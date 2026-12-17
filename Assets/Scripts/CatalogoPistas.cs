using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "NeuroDrive/Catálogo")]
public class CatalogoPistas : ScriptableObject
{
    public FichaPista[] pistas;

    public class Sesion
    {
        readonly List<FichaPista> orden = new List<FichaPista>();
        int indice;
        public Sesion(CatalogoPistas catalogo)
        {
            foreach (var pista in catalogo.pistas)
                if (pista && (pista.abierta.Disponible || pista.PuedeCerrar) && !orden.Contains(pista)) orden.Add(pista);
            indice = orden.Count;
        }

        public FichaPista Siguiente()
        {
            if (orden.Count == 0) return null;
            if (indice == orden.Count)
            {
                var ultima = orden[indice - 1];
                for (int i = indice - 1; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (orden[i], orden[j]) = (orden[j], orden[i]);
                }
                if (iniciada && indice > 1 && orden[0] == ultima)
                {
                    int j = Random.Range(1, indice);
                    (orden[0], orden[j]) = (orden[j], orden[0]);
                }
                iniciada = true;
                indice = 0;
            }
            return orden[indice++];
        }
        bool iniciada;
    }
}
