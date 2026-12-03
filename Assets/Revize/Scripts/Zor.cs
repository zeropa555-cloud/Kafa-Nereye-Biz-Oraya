// ============================================================================
// Kafa Nereye Biz Oraya · Zor.cs
// Mekanik: Zor modu: yarım mürekkep, kısa hedef süre, ipucu yok; zor modda bitirilen bölümleri ve
//          ödülleri tutar.
// Neden:   Bitirmiş oyunculara yeni bir meydan okuma sunmak için.
// ============================================================================

// Zor modu: yarım mürekkep, kısa hedef süre, ipucu yok; zor modda bitirilen bölümleri ve ödülleri tutar.
// Hard mode: half ink, shorter target times, no hints; tracks levels finished on hard and their rewards.

using UnityEngine;

namespace KafaNereye
{
    public static class Zor
    {
        public const float MurekkepOrani = 0.5f;   // Mürekkep sınırı yarıya iner — Ink limit is halved
        public const float SureOrani = 0.6f;       // Yıldız için hedef süre %40 kısalır — Target time for the star is 40% shorter
        public const int KalemNo = 8;              // Gorunum.KalemRenkleri: Alev kalem — Flame pen
        public const int KalemIcin = 5;            // Alev kalem için zor modda bitirilecek bölüm — Levels to finish on hard for the Flame pen

        /// <summary>Şu anki bölüm zor modda mı (günlük, atölye ve yarışta kapalı) — Is the current level on hard (off in daily, workshop, race)</summary>
        public static bool Aktif => OyunDurumu.I != null && OyunDurumu.I.IsSpawned && OyunDurumu.I.ZorAktif;

        public static bool Bitti(int bolum) => PlayerPrefs.GetInt("kn_zor_" + bolum, 0) == 1;

        public static void Kaydet(int bolum)
        {
            if (Bitti(bolum)) return;
            PlayerPrefs.SetInt("kn_zor_" + bolum, 1);
            PlayerPrefs.Save();
        }

        /// <summary>Zor modda bitirilen bölüm sayısı — Number of levels finished on hard</summary>
        public static int Sayi
        {
            get { int n = 0; for (int i = 0; i < Bolum.Sayi; i++) if (Bitti(i)) n++; return n; }
        }
    }
}
