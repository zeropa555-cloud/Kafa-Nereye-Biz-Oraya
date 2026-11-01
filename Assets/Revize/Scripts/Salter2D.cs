using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Sayfadaki basma şalteri. KAFA üstünde durdukça odadaki bağlı kapı yere iner (açılır);
    /// inince kapı yeniden kalkar. BEDEN açık kapıdan geçerse kapı kalıcı açık kalır.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Salter2D : MonoBehaviour
    {
        public Bolum Bolum;
        public Transform Dugme;      // basılınca yere gömülür
        Vector3 dugmeUst;
        BoxCollider2D alan;
        readonly Collider2D[] sonuc = new Collider2D[8];

        void Awake()
        {
            alan = GetComponent<BoxCollider2D>();
            if (Dugme) dugmeUst = Dugme.localPosition;
        }

        // Tetik olayları duran (uyuyan) gövdede kesilebildiği için her fizik adımında alanı kendimiz yoklarız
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
