// ============================================================================
// Kafa Nereye Biz Oraya · ZamanSaati.cs
// Mekanik: Zaman bölümündeki duvar saati: BEDEN tıklayınca sayfada zaman birkaç saniye durur.
// Neden:   BEDEN'in zamanı durdurarak KAFA'ya geçiş açması: zamanlama bulmacası.
// ============================================================================

// Zaman bölümündeki duvar saati: BEDEN tıklayınca sayfada zaman birkaç saniye durur.
// Wall clock in the Time level: when BEDEN clicks it, time on the page stops for a few seconds.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Yelkovan mürekkep sütunlarıyla aynı hızda; kadran: krem hazır, mavi durdu, gri doluyor — Dial: cream ready, blue stopped, grey recharging</summary>
    public class ZamanSaati : MonoBehaviour
    {
        public Bolum Bolum;
        public Transform Yelkovan;
        public Renderer Kadran;
        public float Periyot = 4f;      // Sütunlarla aynı — Same as the ink columns
        public float TepeFazi;          // Sütunların en yüksekte olduğu faz (0..1) — Phase at which the columns peak

        static readonly Color Hazir = new Color32(250, 243, 224, 255);
        static readonly Color Durdu = new Color32(120, 190, 255, 255);
        static readonly Color Doluyor = new Color32(150, 150, 158, 255);
        MaterialPropertyBlock blok;
        int sonDurum = -1;

        public static ZamanSaati Bul(Collider c) => c != null ? c.GetComponentInParent<ZamanSaati>() : null;

        void Update()
        {
            if (Bolum == null) return;
            if (Yelkovan != null && Periyot > 0f)
            {
                double t = Bolum.SayfaZamani() / Periyot - TepeFazi;
                float tur = (float)(t - System.Math.Floor(t));
                Yelkovan.localRotation = Quaternion.Euler(0f, 0f, -tur * 360f);
            }
            int d = Bolum.IsSpawned ? Bolum.SaatDurumu() : 0;
            if (d == sonDurum || Kadran == null) return;
            sonDurum = d;
            if (blok == null) blok = new MaterialPropertyBlock();
            Color c = d == 1 ? Durdu : d == 2 ? Doluyor : Hazir;
            Kadran.GetPropertyBlock(blok);
            blok.SetColor("_BaseColor", c);
            blok.SetColor("_Color", c);
            Kadran.SetPropertyBlock(blok);
        }
    }
}
