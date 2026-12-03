// ============================================================================
// Kafa Nereye Biz Oraya · Temel.cs
// Mekanik: Rol ve aşama türlerini, renkleri, Türkçe büyük harf yardımcısını ve oyunun bütün ayar
//          sabitlerini tutar.
// Neden:   Ortak sabitleri tek yerde tutmak; denge ayarı kolay olsun diye.
// ============================================================================

// Rol ve aşama türlerini, renkleri, Türkçe büyük harf yardımcısını ve oyunun bütün ayar sabitlerini tutar.
// Holds role and phase enums, colors, the Turkish uppercase helper and all game tuning constants.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Oyuncunun tek bedendeki görevi — Player's role in the shared body</summary>
    public enum Rol : byte { Yok = 0, Kafa = 1, Beden = 2 }

    public enum Asama : byte { Lobi = 0, Oyun = 1, BolumSonu = 2, OyunSonu = 3, Atolye = 4 }

    public static class Renkler
    {
        public static readonly Color Kafa = new Color32(255, 138, 61, 255);
        public static readonly Color Beden = new Color32(106, 162, 255, 255);
        public static readonly Color Kagit = new Color32(243, 239, 230, 255);
        public static readonly Color Murekkep = new Color32(23, 24, 29, 255);

        public static Color Of(Rol r) => r == Rol.Kafa ? Kafa : r == Rol.Beden ? Beden : Color.white;
        public static string Ad(Rol r) => r == Rol.Kafa ? "KAFA" : r == Rol.Beden ? "BEDEN" : "-";
        public static string Hex(Rol r) => "#" + ColorUtility.ToHtmlStringRGB(Of(r));
        public static Rol Diger(Rol r) => r == Rol.Kafa ? Rol.Beden : r == Rol.Beden ? Rol.Kafa : Rol.Yok;
    }

    /// <summary>Türkçe büyük harf: i→İ, ı→I (ToUpper bilgisayar diline göre yanlış çevirebilir) — Turkish uppercase; ToUpper is culture-dependent</summary>
    public static class TrMetin
    {
        public static string Buyuk(string s) =>
            string.IsNullOrEmpty(s) ? s : s.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();
    }

    public static class Katman
    {
        public const string Ad2D = "Dunya2D";
        public const string Ad3D = "Dunya3D";
        public static int D2 => LayerMask.NameToLayer(Ad2D);
        public static int D3 => LayerMask.NameToLayer(Ad3D);
        public static int Maske2D => 1 << D2;
        public static int Maske3D => 1 << D3;
    }

    public static class Ayar
    {
        public const float Yurume3D = 7f;
        public const float EgikYurume3D = 3.5f;
        public const float Zipla3D = 8f;
        public const float Yercekimi3D = -20f;
        public const float NormalBoy = 2f;
        public const float EgikBoy = 1f;
        public const float BakisEsigi = 15f;      // Derece: yukarı/aşağı sayılma eşiği — Degrees: threshold to count as up/down
        public const float Yurume2D = 7f;
        public const float Zipla2D = 10f;
        public const float FareYukariOrani = 0.55f; // 2D'de imleç ekranın bu oranının üstündeyse "yukarı bakıyor" — In 2D, cursor above this screen ratio means looking up
        public const float TutmaMesafesi = 5f;
        public const float AynaAdim = 6f;     // Her tıkta ışın kaç derece döner — Beam rotation per click (degrees)
        public const float AynaSinir = 40f;   // Işın en fazla bu kadar sağa/sola döner — Max beam rotation left/right
        public const float ZamanDurmaSuresi = 4f; // Saat sayfada zamanı kaç sn durdurur — Seconds the clock freezes time on the page
        public const float ZamanBekleme = 2f;     // Durma bitince saatin yeniden dolma süresi — Clock cooldown after the freeze
        // Sessiz bölüm: gürültü 1'e ulaşınca bekçi uyanır — Quiet level: guard wakes when noise reaches 1
        public const float FisiltiSiniri = 0.15f;  // Bu mikrofon seviyesinin altı (fısıltı) gürültü sayılmaz — Mic level below this (whisper) isn't noise
        public const float SesGurultusu = 0.9f;    // Seviye başına saniyelik gürültü (normal konuşma ≈ 3 sn'de uyandırır) — Noise per level per second (normal talk wakes in ≈3 s)
        public const float GurultuSonmesi = 0.1f;  // Saniyede boşalma — Decay per second
        // Tek zıplama sessiz; ArdArdaSure içinde ikinci zıplama gürültü yapar — a single jump is silent; a second jump within ArdArdaSure is noisy
        public const float GurultuZiplaKafa = 0.3f, GurultuZiplaBeden = 0.3f, GurultuFirlat = 0.35f, GurultuBirak = 0.12f;
        public const float ArdArdaSure = 2.5f;     // Art arda zıplama sayılan süre (sn) — window that counts as jumping again (s)
        public const float GurultuAdim = 0.25f;    // Normal yürürken saniyelik gürültü (Shift ile yavaş yürümek sessiz) — noise per second while walking normally (sneaking with Shift is silent)
        public const float SessizYurume = 0.5f;    // Shift basılıyken yürüme hızı çarpanı (bu bölümde koşu yok) — walk speed multiplier while sneaking (no running here)
        public const float FirlatmaGucu = 18f;
        public const float BolumSonuBekleme = 7f;   // Takım karnesi okunabilsin diye 5 → 7 — 5 → 7 so the team report card can be read
        public const float AraSahneSuresi = 10f;
        public static readonly string[] HizliMesajlar = { "Bekle!", "Buraya gel!", "Tamam!", "Şimdi!" };

        /// <summary>Bölüm hedef süreleri (sn): altında bitirene bir yıldız daha — Target times (s): beat it for an extra star</summary>
        public static readonly float[] HedefSure = { 90f, 90f, 90f, 120f, 120f, 120f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 120f, 150f, 180f, 150f, 180f, 120f, 120f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 150f, 600f }; // 18-20 mutfak, 21 terazi, 22 vantilatör, 23 müzik kutusu, 24 ters yer çekimi, 25 renkli kalemler, 26 sapan, 27 domino, 28 balon, 29-31 çatı katı, 32 sayfa katlama, 33 daktilo, 34 ev kedisi, 35 kar küresi, 36 tren makası, 37 slayt makinesi, 38 sulama, 39 Son Sayfa — 18-20 kitchen, 21 scale, 22 fan, 23 music box, 24 reverse gravity, 25 coloured pens, 26 slingshot, 27 domino, 28 balloon, 29-31 attic, 32 Last Page

        /// <summary>Son bölüm (Son Sayfa); banyo, büyüteç, mutfak (18-20) ve terazi (21) eklenince 13'ten 22'ye kaydı — Last level; moved 13→22 after new levels</summary>
        public const int SonSayfa = 39;   // 38: Sulama (Bahçe) eklendi — Watering added; 37: Slayt Makinesi (Çatı Katı) eklendi — Slide Projector added; 32: Sayfa Katlama (Çocuk Odası), 33: Daktilo (Çatı Katı), 34: Ev Kedisi (Bahçe), 35: Kar Küresi (Çalışma Masası), 36: Tren Makası (Çocuk Odası) eklendi — Page Folding, Typewriter, House Cat, Snow Globe and Train Switch added

        /// <summary>1 yıldız bitirmek, 1 hiç düşmemek, 1 hedef süre altı — Stars: finish, no falls, under target time</summary>
        public static int Yildiz(int bolum, float sure, int dusme)
        {
            return 1 + (dusme == 0 ? 1 : 0) + (sure <= Hedef(bolum) ? 1 : 0);
        }

        /// <summary>Bölümün hedef süresi (zor modda kısalır) — Level target time (shorter on hard)</summary>
        public static float Hedef(int bolum)
        {
            float h = HedefSure[Mathf.Clamp(bolum, 0, HedefSure.Length - 1)];
            return Zor.Aktif ? h * Zor.SureOrani : h;
        }
        public const ushort LanPort = 7777;
    }
}
