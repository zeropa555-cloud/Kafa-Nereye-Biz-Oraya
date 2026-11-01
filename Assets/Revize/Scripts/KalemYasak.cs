using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Silgi izi: bu bölgede kalem tutmaz (KAFA çizemez). Bulmacanın kalemle "kısa yoldan"
    /// geçilmesini önler; örneğin gölge basamağı gereken duvarın çevresi.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class KalemYasak : MonoBehaviour
    {
        static readonly Collider2D[] sonuc = new Collider2D[8];

        public static bool Icinde(Vector2 nokta)
        {
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = true };
            int n = Physics2D.OverlapPoint(nokta, filtre, sonuc);
            for (int i = 0; i < n; i++)
                if (sonuc[i] != null && sonuc[i].GetComponent<KalemYasak>() != null) return true;
            return false;
        }
    }
}
