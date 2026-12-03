// ============================================================================
// Kafa Nereye Biz Oraya · SonSayfaKontrol.cs
// Mekanik: Son Sayfa (40. bölüm, büyük final): her dünyadan bir mekanik art arda dizilir; bu
//          bileşen kontrol noktalarını ve istasyonların sırayla açılmasını yönetir.
// Neden:   Final bölümünde tüm dünyaların mekaniklerini sırayla test etmek; kontrol noktaları sinir
//          bozmasın diye.
// ============================================================================

// Son Sayfa (40. bölüm, büyük final): her dünyadan bir mekanik art arda dizilir. Bu bileşen iki şey yapar:
// 1) Kontrol noktaları: KAFA bir istasyonu geçince düşen ya da suya batan oyuncular bölüm başına değil o istasyonun başına döner.
// 2) Ekran yazısı: o an oyuncuların bulunduğu istasyonun mekaniği HUD'da görünür; ötekiler gizlenir (yazı kalabalığı olmasın).
// Last Page (level 40, the grand finale): one mechanic from every world in a row. This component does two things:
// 1) Checkpoints: once KAFA passes a station, players who fall or sink respawn at that station, not at the level start.
// 2) HUD: only the mechanic of the station the players are at shows its status line; the others stay hidden (no clutter).

using UnityEngine;

namespace KafaNereye
{
    public class SonSayfaKontrol : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Kontrol noktaları — Checkpoints")]
        public float[] EsikX = new float[0];               // KAFA bu x'i geçince nokta etkinleşir — the checkpoint activates once KAFA passes this x
        public Vector3[] Kafa2D = new Vector3[0];          // Yeniden doğma yeri (sayfa) — respawn spot (page)
        public Vector3[] Beden3D = new Vector3[0];         // Yeniden doğma yeri (oda) — respawn spot (room)
        [Header("İstasyonlar (HUD) — Stations (HUD)")]
        public string[] Turler = new string[0];            // Alan bileşeninin tür adı (ör. "SuAlani") — the area component's type name
        public Vector2[] Araliklar = new Vector2[0];       // O istasyonun x aralığı (sayfa ve oda) — that station's x range (page and room)

        Vector3 bas2D, bas3D;
        bool kayitli;
        int etkin = -1;

        void Awake() { Kaydet(); }

        void Kaydet()
        {
            if (kayitli || Bolum == null || Bolum.Baslangic2D == null) return;
            bas2D = Bolum.Baslangic2D.position;
            bas3D = Bolum.Baslangic3D != null ? Bolum.Baslangic3D.position : bas2D;
            kayitli = true;
        }

        /// <summary>Bölüm baştan başlarken (sunucu, SunucuSifirla) doğma yerleri ilk hâline döner — respawns go back to the start when the level restarts</summary>
        public void Sifirla()
        {
            Kaydet();
            etkin = -1;
            if (!kayitli) return;
            Bolum.Baslangic2D.position = bas2D;
            if (Bolum.Baslangic3D != null) Bolum.Baslangic3D.position = bas3D;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Bolum.IsServer || !Bolum.BuBolumde) return;
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Rb2 == null) return;
            Kaydet();
            Vector2 k = gk.Rb2.position;
            for (int i = EsikX.Length - 1; i > etkin; i--)
            {
                if (k.x < EsikX[i] || k.y < -1.5f) continue;
                etkin = i;
                if (i < Kafa2D.Length) Bolum.Baslangic2D.position = Kafa2D[i];
                if (Bolum.Baslangic3D != null && i < Beden3D.Length) Bolum.Baslangic3D.position = Beden3D[i];
                SesIsareti.Goster("Kontrol noktası", new Color32(120, 220, 140, 255));
                break;
            }
        }

        /// <summary>Bu alanın yazısı HUD'da gösterilsin mi? Son Sayfa dışında hep evet; Son Sayfa'da yalnız oyuncuların bulunduğu istasyon.
        /// Should this area's line show in the HUD? Always outside the Last Page; there only the station the players are at.</summary>
        public static bool Gorunur(MonoBehaviour alan)
        {
            if (alan == null) return false;
            var k = alan.GetComponent<SonSayfaKontrol>();
            if (k == null) return true;
            var gk = GovdeKontrol.I;
            if (gk == null) return true;
            string ad = alan.GetType().Name;
            float kx = gk.Rb2 != null ? gk.Rb2.position.x : float.NaN;
            float bx = gk.Cc != null ? gk.Cc.transform.position.x : float.NaN;
            for (int i = 0; i < k.Turler.Length && i < k.Araliklar.Length; i++)
            {
                if (k.Turler[i] != ad) continue;
                Vector2 a = k.Araliklar[i];
                return (kx >= a.x - 3f && kx <= a.y + 3f) || (bx >= a.x - 3f && bx <= a.y + 3f);
            }
            return true;
        }
    }
}
