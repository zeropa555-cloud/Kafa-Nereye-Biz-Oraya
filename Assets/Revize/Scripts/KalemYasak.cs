// ============================================================================
// Kafa Nereye Biz Oraya · KalemYasak.cs
// Mekanik: Silgi izi bölgesi: içinde kalem tutmaz, böylece bulmaca kalemle kısa yoldan geçilemez.
// Neden:   Bulmacaların kalemle kısa yoldan geçilmemesi için.
// ============================================================================

// Silgi izi bölgesi: içinde kalem tutmaz, böylece bulmaca kalemle kısa yoldan geçilemez.
// Eraser zone: the pen doesn't stick inside it, so puzzles can't be skipped by drawing.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Bulmacanın kalemle kısa yoldan geçilmesini önler (ör. gölge basamağı gereken duvar) — Stops pen shortcuts, e.g. around shadow-step walls</summary>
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
