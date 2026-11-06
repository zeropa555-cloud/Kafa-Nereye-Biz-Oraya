// Zaman bölümünde sayfada ileri geri giden silgi ya da mürekkep sütununu, bölümün sayfa saatine göre hareket ettirir.
// Moves the eraser or ink column on the time level from the level's page clock; it freezes and turns blue when BODY stops time.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Konum ortak sayfa saatinden hesaplanır, bu yüzden iki bilgisayarda da aynı yerde görünür — Position comes from the shared clock, so both PCs match</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class ZamanHareketli : MonoBehaviour
    {
        public Bolum Bolum;
        public Vector2 Merkez;
        public Vector2 Genlik;
        public float Periyot = 3f;
        [Range(0f, 1f)] public float Faz;

        static readonly Color Donmus = new Color32(120, 190, 255, 255);
        Rigidbody2D rb;
        GolgePlatform platform;
        Renderer[] gorseller;
        Color[] asilRenk;
        MaterialPropertyBlock blok;
        bool sonDonmus;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            platform = GetComponent<GolgePlatform>();
            gorseller = GetComponentsInChildren<Renderer>();
            asilRenk = new Color[gorseller.Length];
            for (int i = 0; i < gorseller.Length; i++)
            {
                var m = gorseller[i].sharedMaterial;
                asilRenk[i] = m == null ? Color.white : m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
            }
        }

        Vector2 Konum()
        {
            if (Bolum == null || Periyot <= 0f) return Merkez;
            double t = Bolum.SayfaZamani() / Periyot + Faz;
            float a = (float)(t - System.Math.Floor(t)) * Mathf.PI * 2f;
            return Merkez + Genlik * Mathf.Sin(a);
        }

        void Start() { rb.position = Konum(); transform.position = rb.position; }

        void FixedUpdate()
        {
            Vector2 hedef = Konum();
            Vector2 hiz = (hedef - rb.position) / Time.fixedDeltaTime;
            bool sicrama = hiz.sqrMagnitude > 900f; // Bölüm baştan alındı: ışınla — Level restarted: teleport
            if (platform != null) platform.Hiz = sicrama ? Vector2.zero : hiz;
            if (sicrama) { rb.position = hedef; transform.position = hedef; }
            else rb.MovePosition(hedef);

            bool donmus = Bolum != null && Bolum.ZamanDurdu;
            if (donmus != sonDonmus) Boya(donmus);
        }

        void Boya(bool donmus)
        {
            sonDonmus = donmus;
            if (blok == null) blok = new MaterialPropertyBlock();
            for (int i = 0; i < gorseller.Length; i++)
            {
                if (gorseller[i] == null) continue;
                gorseller[i].GetPropertyBlock(blok);
                Color c = donmus ? Color.Lerp(asilRenk[i], Donmus, 0.7f) : asilRenk[i];
                blok.SetColor("_BaseColor", c);
                blok.SetColor("_Color", c);
                gorseller[i].SetPropertyBlock(blok);
            }
        }
    }
}
