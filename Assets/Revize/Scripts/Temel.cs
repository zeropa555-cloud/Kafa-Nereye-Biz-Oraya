using UnityEngine;

namespace KafaNereye
{
    /// <summary>Oyuncunun tek bedendeki görevi.</summary>
    public enum Rol : byte { Yok = 0, Kafa = 1, Beden = 2 }

    /// <summary>Oyunun genel akışı.</summary>
    public enum Asama : byte { Lobi = 0, Oyun = 1, BolumSonu = 2, OyunSonu = 3 }

    public static class Renkler
    {
        public static readonly Color Kafa = new Color32(255, 138, 61, 255);   // turuncu
        public static readonly Color Beden = new Color32(106, 162, 255, 255); // mavi
        public static readonly Color Kagit = new Color32(243, 239, 230, 255);
        public static readonly Color Murekkep = new Color32(23, 24, 29, 255);

        public static Color Of(Rol r) => r == Rol.Kafa ? Kafa : r == Rol.Beden ? Beden : Color.white;
        public static string Ad(Rol r) => r == Rol.Kafa ? "KAFA" : r == Rol.Beden ? "BEDEN" : "-";
        public static string Hex(Rol r) => "#" + ColorUtility.ToHtmlStringRGB(Of(r));
        public static Rol Diger(Rol r) => r == Rol.Kafa ? Rol.Beden : r == Rol.Beden ? Rol.Kafa : Rol.Yok;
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

    /// <summary>Oyun ayarları: hepsi tek yerde, Inspector'dan da değiştirilebilir.</summary>
    public static class Ayar
    {
        public const float Yurume3D = 7f;
        public const float EgikYurume3D = 3.5f;
        public const float Zipla3D = 8f;
        public const float Yercekimi3D = -20f;
        public const float NormalBoy = 2f;
        public const float EgikBoy = 1f;
        public const float BakisEsigi = 15f;      // derece: yukarı/aşağı sayılması için
        public const float Yurume2D = 7f;
        public const float Zipla2D = 10f;
        public const float FareYukariOrani = 0.55f; // 2D'de imleç ekranın bu oranının üstündeyse "yukarı bakıyor"
        public const float TutmaMesafesi = 5f;
        public const float FirlatmaGucu = 18f;
        public const float BolumSonuBekleme = 5f;
        public const float AraSahneSuresi = 10f;
        /// <summary>1-4 tuşlarıyla gönderilen hızlı mesajlar.</summary>
        public static readonly string[] HizliMesajlar = { "Bekle!", "Buraya gel!", "Tamam!", "Şimdi!" };

        /// <summary>Bölümlerin hedef süreleri (sn): altında bitirirsen bir yıldız daha.</summary>
        public static readonly float[] HedefSure = { 90f, 90f, 90f, 120f, 120f, 120f, 150f, 150f, 150f, 240f };

        /// <summary>1 yıldız bitirmek, 1 hiç düşmemek, 1 hedef sürenin altında kalmak.</summary>
        public static int Yildiz(int bolum, float sure, int dusme)
        {
            float hedef = HedefSure[Mathf.Clamp(bolum, 0, HedefSure.Length - 1)];
            return 1 + (dusme == 0 ? 1 : 0) + (sure <= hedef ? 1 : 0);
        }   // her bölüm başındaki tanıtım çekimi
        public const ushort LanPort = 7777;
    }
}
