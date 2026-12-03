// ============================================================================
// Kafa Nereye Biz Oraya · Salter2D.cs
// Mekanik: Sayfadaki basma şalteri: KAFA üstünde durdukça odadaki bağlı kapı yere iner.
// Neden:   KAFA'nın da BEDEN'e yardım etmesini sağlayan ters yönlü bağlantı.
// ============================================================================

// Sayfadaki basma şalteri: KAFA üstünde durdukça odadaki bağlı kapı yere iner.
// Pressure switch on the page: while KAFA stands on it, the linked door in the room lowers.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>İnince kapı kalkar; BEDEN açık kapıdan geçerse kalıcı açık kalır — Door rises again, but stays open once BEDEN passes</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Salter2D : MonoBehaviour
    {
        public Bolum Bolum;
        public Transform Dugme;
        Vector3 dugmeUst;
        BoxCollider2D alan;
        readonly Collider2D[] sonuc = new Collider2D[8];

        void Awake()
        {
            alan = GetComponent<BoxCollider2D>();
            if (Dugme) dugmeUst = Dugme.localPosition;
        }

        // Uyuyan gövdede tetik olayları kesilebilir; alanı her fizik adımında kendimiz yoklarız — Triggers can drop on sleeping bodies, so we poll
        void FixedUpdate()
        {
            if (!Sunucu.Mi || Bolum == null) return;
            var gk = GovdeKontrol.I;
            if (gk == null) return;
            Vector2 merkez = (Vector2)transform.position + alan.offset;
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = false };
            int n = Physics2D.OverlapBox(merkez, alan.size, 0f, filtre, sonuc);
            for (int i = 0; i < n; i++)
                if (sonuc[i].attachedRigidbody == gk.Rb2) { Bolum.SalterBasili(); return; }
        }

        void Update()
        {
            if (!Dugme || Bolum == null) return;
            Vector3 hedef = Bolum.KapiAcik ? dugmeUst + Vector3.down * 0.16f : dugmeUst;
            Dugme.localPosition = Vector3.Lerp(Dugme.localPosition, hedef, 15f * Time.deltaTime);
        }
    }
}
