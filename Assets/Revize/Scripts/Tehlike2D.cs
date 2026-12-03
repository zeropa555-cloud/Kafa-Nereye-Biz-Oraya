// ============================================================================
// Kafa Nereye Biz Oraya · Tehlike2D.cs
// Mekanik: Sayfada dokununca KAFA'yı bölüm başına gönderen tehlike (zaman bölümündeki silgiler).
// Neden:   Zaman bölümünde dikkatsizliğin bedeli olsun diye.
// ============================================================================

// Sayfada dokununca KAFA'yı bölüm başına gönderen tehlike (zaman bölümündeki silgiler).
// Page hazard that sends KAFA back to the level start on touch (the erasers in the Time level).

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Zaman dursa da tehlikeli: donmuş silginin üstünden atlamak gerek — Still deadly when time is frozen; jump over</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Tehlike2D : MonoBehaviour
    {
        BoxCollider2D alan;
        readonly Collider2D[] sonuc = new Collider2D[8];

        void Awake() { alan = GetComponent<BoxCollider2D>(); }

        void FixedUpdate()
        {
            if (!Sunucu.Mi) return;
            var gk = GovdeKontrol.I;
            if (gk == null) return;
            Vector2 merkez = (Vector2)transform.position + alan.offset;
            Vector2 boyut = Vector2.Scale(alan.size, transform.lossyScale);
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = false };
            int n = Physics2D.OverlapBox(merkez, boyut, 0f, filtre, sonuc);
            for (int i = 0; i < n; i++)
                if (sonuc[i].attachedRigidbody == gk.Rb2) { gk.KafaTehlikeyeDegdi(); return; }
        }
    }
}
