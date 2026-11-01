using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Sayfadaki çıkış kapısı (KAFA için). BEDEN'in odadaki çıkışını Bolum kendisi kontrol eder.
    /// İkisi aynı anda kendi çıkışında olunca bölüm biter.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class BolumCikisi : MonoBehaviour
    {
        public Bolum Bolum;
        BoxCollider2D alan;
        readonly Collider2D[] sonuc = new Collider2D[8];

        void Awake() { alan = GetComponent<BoxCollider2D>(); }

        // Duran gövdede tetik olayı kesilebildiği için alanı her fizik adımında yoklarız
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
