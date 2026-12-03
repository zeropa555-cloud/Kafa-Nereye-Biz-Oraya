// ============================================================================
// Kafa Nereye Biz Oraya · Dukkan.cs
// Mekanik: Kostüm dükkânını yönetir: renkler ve aksesuarlar bölümlerde kazanılan yıldızlarla
//          açılır.
// Neden:   Yıldız toplamaya bir anlam vermek ve oyuncunun kendini ifade etmesi için.
// ============================================================================

// Kostüm dükkânını yönetir: renkler ve aksesuarlar bölümlerde kazanılan yıldızlarla açılır.
// Runs the costume shop: colors and accessories are unlocked with stars earned in levels.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Bakiye = en iyi yıldızlar − harcanan; harcamak kayıtları ve sonu etkilemez; toplam fiyat 33 — Balance = best stars − spent; total price 33</summary>
    public static class Dukkan
    {
        public enum Tur { Govde, Kalem, Aksesuar }

        public struct Urun
        {
            public Tur Tur; public int No; public int Fiyat; public string Ad;
            public Urun(Tur tur, int no, int fiyat, string ad) { Tur = tur; No = no; Fiyat = fiyat; Ad = ad; }
        }

        // No: Gorunum'daki dizi sırası (ilk öğeler ücretsiz, bunlar sona eklendi) — No = index in Gorunum arrays (first items free)
        public static readonly Urun[] Urunler =
        {
            new Urun(Tur.Kalem, 6, 2, "Neon kalem"),
            new Urun(Tur.Govde, 8, 3, "Gümüş gövde"),
            new Urun(Tur.Kalem, 7, 3, "Altın kalem"),
            new Urun(Tur.Aksesuar, 5, 3, "Çiçek"),
            new Urun(Tur.Aksesuar, 6, 4, "İnşaat kaskı"),
            new Urun(Tur.Govde, 9, 5, "Altın gövde"),
            new Urun(Tur.Aksesuar, 7, 5, "Kedi kulağı"),
            new Urun(Tur.Aksesuar, 8, 8, "Hale"),
        };

        static int Bul(Tur t, int no)
        {
            for (int i = 0; i < Urunler.Length; i++)
                if (Urunler[i].Tur == t && Urunler[i].No == no) return i;
            return -1;
        }

        static string Anahtar(Tur t, int no) => $"kn_dukkan_{(int)t}_{no}";

        public static int Fiyat(Tur t, int no) { int i = Bul(t, no); return i < 0 ? 0 : Urunler[i].Fiyat; }
        public static string Ad(Tur t, int no) { int i = Bul(t, no); return i < 0 ? "" : Urunler[i].Ad; }

        public static bool Acik(Tur t, int no)
        {
            if (ZorOdulu(t, no)) return Zor.Sayi >= Zor.KalemIcin; // Alev kalem yıldızla alınmaz, zor modla açılır — Flame pen: unlocked by hard mode, not stars
            return Fiyat(t, no) == 0 || PlayerPrefs.GetInt(Anahtar(t, no), 0) == 1;
        }

        public static bool ZorOdulu(Tur t, int no) => t == Tur.Kalem && no == Zor.KalemNo;

        public static int ToplamYildiz
        {
            get
            {
                int s = 0, n = Mathf.Max(Bolum.Sayi, 1);
                for (int i = 0; i < n; i++) s += Ayarlar.EnIyiYildiz(i);
                return s;
            }
        }

        public static int Harcanan
        {
            get
            {
                int s = 0;
                foreach (var u in Urunler) if (PlayerPrefs.GetInt(Anahtar(u.Tur, u.No), 0) == 1) s += u.Fiyat;
                return s;
            }
        }

        public static int Bakiye => Mathf.Max(0, ToplamYildiz - Harcanan);

        /// <summary>Yetiyorsa yıldızla açar; zaten açıksa true — Buys with stars if enough; true if already owned</summary>
        public static bool SatinAl(Tur t, int no)
        {
            if (Acik(t, no)) return true;
            if (Bakiye < Fiyat(t, no)) return false;
            PlayerPrefs.SetInt(Anahtar(t, no), 1);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Kayıtta açılmamış ürün varsa varsayılana çevirir — Resets unowned items in a saved look to default</summary>
        public static int Dogrula(int kod)
        {
            int g = Gorunum.Govde(kod), ku = Gorunum.Kulaklik(kod), a = Gorunum.Aksesuar(kod), ka = Gorunum.Kalem(kod);
            if (!Acik(Tur.Govde, g)) g = 0;
            if (!Acik(Tur.Kalem, ka)) ka = 0;
            if (!Acik(Tur.Aksesuar, a)) a = 0;
            return Gorunum.Kod(g, ku, a, ka);
        }
    }
}
