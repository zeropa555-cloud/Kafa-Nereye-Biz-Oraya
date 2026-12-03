// ============================================================================
// Kafa Nereye Biz Oraya · Gunluk.cs
// Mekanik: Günün bulmacasını yönetir: her gün herkese tarihten seçilen aynı bölüm ve kural gelir,
//          sonuç ve seri bu bilgisayarda saklanır.
// Neden:   Her gün geri dönmek için bir sebep ve herkesin aynı bulmacada yarışması için.
// ============================================================================

// Günün bulmacasını yönetir: her gün herkese tarihten seçilen aynı bölüm ve kural gelir, sonuç ve seri bu bilgisayarda saklanır.
// Runs the daily puzzle: everyone gets the same date-picked level and rule each day; results and streak are saved locally.

using System;
using UnityEngine;

namespace KafaNereye
{
    public enum GunKurali : byte { Telsiz, Isaretsiz, TekNefes, Yaris, Hizli }

    /// <summary>Tarih UTC'den seçilir, internet gerekmez; odayı kuran açar; normal ilerlemeyi etkilemez — UTC date-based, offline, host starts it, separate from progress</summary>
    public static class Gunluk
    {
        public const int KuralSayisi = 5;

        static readonly string[] Adlar = { "Telsiz yok", "İşaret yok", "Tek nefes", "Zamana karşı", "Hızlı adımlar" };
        static readonly string[] Aciklamalar =
        {
            "Bugünün kuralı: Sesli sohbet kapalı. Sadece işaretlerle ve hızlı mesajlarla anlaşın.",
            "Bugünün kuralı: İşaret ve hızlı mesaj yok. Sadece konuşarak anlaşın.",
            "Bugünün kuralı: Tek nefes. Biriniz düşerse bölüm baştan başlar.",
            "Bugünün kuralı: Zamana karşı. Hedef süre çok daha kısa.",
            "Bugünün kuralı: Hızlı adımlar. İkiniz de her zamankinden hızlı yürüyorsunuz.",
        };
        static readonly string[] Aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };

        static readonly string[] AdlarBuyuk = { "TELSİZ YOK", "İŞARET YOK", "TEK NEFES", "ZAMANA KARŞI", "HIZLI ADIMLAR" };
        public static string AdBuyuk(GunKurali k) => AdlarBuyuk[Mathf.Clamp((int)k, 0, AdlarBuyuk.Length - 1)];
        public static string Ad(GunKurali k) => Adlar[Mathf.Clamp((int)k, 0, Adlar.Length - 1)];
        public static string Aciklama(GunKurali k) => Aciklamalar[Mathf.Clamp((int)k, 0, Aciklamalar.Length - 1)];
        /// <summary>Kuralı okuyan anlatıcının ses dosyası (Resources/Hikaye) — Narrator clip that reads the rule</summary>
        public static string SesId(GunKurali k) => $"gunluk_{(int)k + 1}";

        /// <summary>Bugünün tarihi (UTC) yyyyAAgg, ör. 20261103 — Today's UTC date as yyyyMMdd</summary>
        public static int Bugun()
        {
            var d = DateTime.UtcNow;
            return d.Year * 10000 + d.Month * 100 + d.Day;
        }

        static DateTime Tarih(int t) => new DateTime(t / 10000, Mathf.Clamp(t / 100 % 100, 1, 12), Mathf.Clamp(t % 100, 1, 28 + 3));

        static readonly string[] AylarBuyuk = { "OCAK", "ŞUBAT", "MART", "NİSAN", "MAYIS", "HAZİRAN", "TEMMUZ", "AĞUSTOS", "EYLÜL", "EKİM", "KASIM", "ARALIK" };

        /// <summary>Büyük harfli tarih, Türkçe İ'ler doğru: "3 KASIM" — Uppercase date with correct Turkish İ</summary>
        public static string TarihBuyuk(int t) => $"{t % 100} {AylarBuyuk[Mathf.Clamp(t / 100 % 100, 1, 12) - 1]}";

        public static string TarihYaz(int t)
        {
            int ay = Mathf.Clamp(t / 100 % 100, 1, 12);
            return $"{t % 100} {Aylar[ay - 1]}";
        }

        static uint Karistir(uint x)
        {
            x ^= x >> 16; x *= 0x7feb352du;
            x ^= x >> 15; x *= 0x846ca68bu;
            x ^= x >> 16;
            return x;
        }

        static int onbellekTarih = -1, onbellekBolum, onbellekKural;

        /// <summary>1 Ocak 2026'dan gün gün zincirlenir: art arda iki gün aynı bölüm/kural gelmez; Son Sayfa hariç — Chained daily so no repeats on consecutive days</summary>
        static void Hesapla(int tarih)
        {
            if (tarih == onbellekTarih) return;
            int m = Mathf.Max(2, Bolum.Sayi - 1);
            int b = 0, k = 0;
            DateTime bas = new DateTime(2026, 1, 1), hedef;
            try { hedef = Tarih(tarih); } catch { hedef = bas; }
            for (var d = bas; d <= hedef; d = d.AddDays(1))
            {
                uint h = Karistir((uint)(d.Year * 10000 + d.Month * 100 + d.Day));
                b = (b + 1 + (int)(h % (uint)(m - 1))) % m;
                k = (k + 1 + (int)((h >> 8) % (uint)(KuralSayisi - 1))) % KuralSayisi;
            }
            onbellekTarih = tarih; onbellekBolum = b; onbellekKural = k;
        }

        public static int GununBolumu(int tarih) { Hesapla(tarih); return onbellekBolum; }

        public static GunKurali GununKurali(int tarih) { Hesapla(tarih); return (GunKurali)onbellekKural; }

        // Oyun içinde — In game
        public static bool Acik => OyunDurumu.I != null && OyunDurumu.I.IsSpawned && OyunDurumu.I.GunlukMod.Value && !OyunDurumu.I.SunumModu.Value;
        public static GunKurali Kural => OyunDurumu.I != null ? (GunKurali)OyunDurumu.I.GunKuraliAg.Value : GunKurali.Telsiz;
        /// <summary>Bu kural şu an geçerli mi? (lobide hiçbir kural işlemez) — Is this rule active now? Never in the lobby</summary>
        public static bool KuralVar(GunKurali k) => (Acik && OyunDurumu.I.Faz != Asama.Lobi && Kural == k) || Yayin.EtkiVar(k);

        public static float HizCarpani => KuralVar(GunKurali.Hizli) ? 1.25f : 1f;

        public static float HedefSure(int bolum)
        {
            float h = Ayar.HedefSure[Mathf.Clamp(bolum, 0, Ayar.HedefSure.Length - 1)];
            return Kural == GunKurali.Yaris ? Mathf.Round(h * 0.6f) : h;
        }

        public static int Yildiz(int bolum, float sure, int dusme) => 1 + (dusme == 0 ? 1 : 0) + (sure <= HedefSure(bolum) ? 1 : 0);

        // Kayıt (bu bilgisayarda) — Save (local)
        public static int Seri
        {
            get
            {
                int son = PlayerPrefs.GetInt("kn_gunluk_son", 0);
                int bugun = Bugun();
                if (son == bugun || son == Dun(bugun)) return PlayerPrefs.GetInt("kn_gunluk_seri", 0);
                return 0;
            }
        }

        static int Dun(int t)
        {
            try { var d = Tarih(t).AddDays(-1); return d.Year * 10000 + d.Month * 100 + d.Day; }
            catch { return 0; }
        }

        public static int EnIyiYildiz(int tarih) => PlayerPrefs.GetInt("kn_gunluk_y_" + tarih, 0);
        public static float EnIyiSure(int tarih) => PlayerPrefs.GetFloat("kn_gunluk_s_" + tarih, 0f);

        /// <summary>Bitince en iyi sonucu ve seriyi günceller, yeni seriyi döndürür — Updates best result and streak, returns new streak</summary>
        public static int Kaydet(int tarih, int yildiz, float sure)
        {
            if (yildiz > EnIyiYildiz(tarih)) PlayerPrefs.SetInt("kn_gunluk_y_" + tarih, yildiz);
            float es = EnIyiSure(tarih);
            if (es <= 0f || sure < es) PlayerPrefs.SetFloat("kn_gunluk_s_" + tarih, sure);
            int son = PlayerPrefs.GetInt("kn_gunluk_son", 0);
            int seri = PlayerPrefs.GetInt("kn_gunluk_seri", 0);
            if (son != tarih)
            {
                seri = son == Dun(tarih) ? seri + 1 : 1;
                PlayerPrefs.SetInt("kn_gunluk_son", tarih);
                PlayerPrefs.SetInt("kn_gunluk_seri", seri);
            }
            PlayerPrefs.Save();
            return Mathf.Max(1, seri);
        }
    }
}
