// ============================================================================
// Kafa Nereye Biz Oraya · BolumCikisi.cs
// Mekanik: KAFA'nın sayfadaki çıkış kapısını izler; iki oyuncu aynı anda kendi çıkışındayken bölüm
//          biter.
// Neden:   Bölümün ancak ikisi birlikte bitirince geçilmesi, co-op'u zorunlu kılıyor.
// ============================================================================

// KAFA'nın sayfadaki çıkış kapısını izler; iki oyuncu aynı anda kendi çıkışındayken bölüm biter.
// Watches KAFA's exit door on the page; the level ends when both players are at their exits together.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>BEDEN'in odadaki çıkışını Bolum kendisi kontrol eder — BEDEN's room exit is checked by Bolum itself</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class BolumCikisi : MonoBehaviour
    {
        public Bolum Bolum;
        BoxCollider2D alan;
        readonly Collider2D[] sonuc = new Collider2D[8];

        void Awake() { alan = GetComponent<BoxCollider2D>(); }

        // Duran gövdede tetik olayı kesilebilir, bu yüzden her fizik adımında yoklanır — Triggers can drop on resting bodies, so poll each physics step
        void FixedUpdate()
        {
            if (!Sunucu.Mi || Bolum == null) return;
            var gk = GovdeKontrol.I;
            if (gk == null) return;
            Vector2 merkez = (Vector2)transform.position + alan.offset;
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = false };
            int n = Physics2D.OverlapBox(merkez, alan.size, 0f, filtre, sonuc);
            for (int i = 0; i < n; i++)
                if (sonuc[i].attachedRigidbody == gk.Rb2) { Bolum.CikistaBildir(Rol.Kafa); return; }
        }
    }
}
