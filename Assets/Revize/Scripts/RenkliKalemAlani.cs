// ============================================================================
// Kafa Nereye Biz Oraya · RenkliKalemAlani.cs
// Mekanik: Renkli kalemler (#36): BEDEN odadaki kalemlikten bir kalem seçince KAFA o mürekkeple
//          çizer: sarı zıplatır, buz mavisi kaydırır, kahverengi büyür.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Renkli kalemler (#36): BEDEN odadaki kalemlikten bir kalem seçince KAFA o mürekkeple çizer: sarı zıplatır, buz mavisi kaydırır, kahverengi büyür.
// Coloured pens (#36): BEDEN picks a pen from the room's pen holder and KAFA draws with that ink: yellow bounces, ice blue slides, brown grows.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class RenkliKalemAlani : MonoBehaviour
    {
        public Bolum Bolum;
        public bool NormalYasak = true;            // Bu bölümde düz kalem çizmez — Plain pen doesn't draw in this level
        [Header("Oda (3D)")]
        public Transform[] Kalemler = new Transform[3]; // Sırayla sarı, mavi, kahverengi — Yellow, blue, brown in order
        public Transform Merkez;
        public float Kalkma = 0.7f;                // Seçilen kalem bu kadar yükselir — Selected pen rises this much

        static readonly List<RenkliKalemAlani> hepsi = new List<RenkliKalemAlani>();
        Vector3[] taban;
        int oncekiTur = -1;

        public static RenkliKalemAlani Bul(Bolum b) => b != null ? b.GetComponent<RenkliKalemAlani>() : null;

        public MurekkepTuru Tur => Bolum != null && Bolum.IsSpawned ? (MurekkepTuru)Mathf.Clamp(Bolum.KalemTuru.Value, 0, 3) : MurekkepTuru.Normal;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null && OyunDurumu.I.OyunAktif;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            taban = new Vector3[Kalemler.Length];
            for (int i = 0; i < Kalemler.Length; i++) if (Kalemler[i]) taban[i] = Kalemler[i].localPosition;
        }

        /// <summary>BEDEN bir kalem seçti (sunucu); aynı kaleme yine basmak bırakır — BEDEN picked a pen (server); clicking it again puts it back</summary>
        public void Sec(MurekkepTuru tur)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            Bolum.KalemTuru.Value = Bolum.KalemTuru.Value == (int)tur ? 0 : (int)tur;
        }

        /// <summary>Şu an çizilen mürekkep (sunucu, çizerken sorar) — Current ink (server asks while drawing)</summary>
        public static MurekkepTuru AktifTur(out bool normalYasak)
        {
            foreach (var r in hepsi)
                if (r != null && r.Aktif) { normalYasak = r.NormalYasak; return r.Tur; }
            normalYasak = false;
            return MurekkepTuru.Normal;
        }

        /// <summary>Yedek: göğüs noktasına en yakın kalem — Fallback: the pen nearest the chest point</summary>
        public static bool Yakindaki(Vector3 goz, float menzil, out RenkliKalemAlani alan, out MurekkepTuru tur)
        {
            alan = null; tur = MurekkepTuru.Normal;
            float enYakin = menzil;
            foreach (var r in hepsi)
            {
                if (r == null || !r.isActiveAndEnabled) continue;
                for (int i = 0; i < r.Kalemler.Length; i++)
                {
                    if (r.Kalemler[i] == null) continue;
                    Vector3 f = r.Kalemler[i].position - goz; f.y = 0f;
                    float d = f.magnitude - 0.3f;
                    if (d < enYakin) { enYakin = d; alan = r; tur = (MurekkepTuru)(i + 1); }
                }
            }
            return alan != null;
        }

        void Update()
        {
            if (taban == null) return;
            int secili = (int)Tur;
            // Seçilen kalem kalkar ve yavaşça döner — The selected pen rises and slowly turns
            for (int i = 0; i < Kalemler.Length; i++)
            {
                var k = Kalemler[i];
                if (k == null) continue;
                bool bu = secili == i + 1;
                Vector3 hedef = taban[i] + (bu ? Vector3.up * Kalkma : Vector3.zero);
                k.localPosition = Vector3.MoveTowards(k.localPosition, hedef, 2.5f * Time.deltaTime);
                if (bu) k.Rotate(0f, 60f * Time.deltaTime, 0f, Space.Self);
            }
            if (secili != oncekiTur && oncekiTur >= 0 && Aktif)
                SesIsareti.Goster(secili == 1 ? "Sarı kalem: zıplatan" : secili == 2 ? "Mavi kalem: kaydıran" : secili == 3 ? "Kahverengi kalem: büyüyen" : "Kalem bırakıldı",
                    secili == 1 ? (Color)KalemCizgisi.Sari : secili == 2 ? (Color)KalemCizgisi.BuzMavi : secili == 3 ? (Color)KalemCizgisi.Kahve : Color.white);
            oncekiTur = secili;
        }

        static string Ad(MurekkepTuru t) => t == MurekkepTuru.Ziplatan ? "<color=#F0E43C>sarı (zıplatan)</color>"
                                         : t == MurekkepTuru.Kaygan ? "<color=#96DEF6>mavi (kaydıran)</color>"
                                         : t == MurekkepTuru.Buyuyen ? "<color=#B07040>kahverengi (büyüyen)</color>" : "yok";

        public string DurumYazisi() => "Seçili kalem: " + Ad(Tur) + "  ·  sol tık: kalem seç";

        public string KafaYazisi() => Tur == MurekkepTuru.Normal
            ? "Kalem yok: BEDEN kalemlikten bir renk seçsin"
            : "Mürekkep: " + Ad(Tur);
    }
}
