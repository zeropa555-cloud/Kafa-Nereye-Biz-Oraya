// Eski kayıtları yeni bölüm sırasına taşır; sürüm başına bir kez çalışır.
// Migrates old saves to the new level order; runs once per version.

using System.IO;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Son Sayfa yıldızı ve hayaleti taşınır: sürüm 0: 13, 1: 16, 2: 18, 3: 21, 4: 22, 5: 23, 6: 24, 7: 25, 8: 26, 9: 27, 10: 28 → 29 (mutfak, terazi, vantilatör, müzik kutusu, ters yer çekimi, renkli kalemler, sapan, domino ve balon eklendi) — Last Page star and ghost move to 29</summary>
    public static class SurumGecisi
    {
        const int Guncel = 12;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Gec()
        {
            int surum = PlayerPrefs.GetInt("kn_gecis_surum", PlayerPrefs.GetInt("kn_gecis_banyo", 0) == 1 ? 1 : 0);
            if (surum >= Guncel) return;
            Tasi(surum == 0 ? 13 : surum == 1 ? 16 : surum == 2 ? 18 : surum == 3 ? 21 : surum == 4 ? 22 : surum == 5 ? 23 : surum == 6 ? 24 : surum == 7 ? 25 : surum == 8 ? 26 : surum == 9 ? 27 : surum == 10 ? 28 : 29, Ayar.SonSayfa);
            PlayerPrefs.SetInt("kn_gecis_surum", Guncel);
            PlayerPrefs.SetInt("kn_gecis_banyo", 1);
            PlayerPrefs.Save();
        }

        static void Tasi(int eskiNo, int yeniNo)
        {
            string eski = "kn_yildiz_" + eskiNo, yeni = "kn_yildiz_" + yeniNo;
            if (PlayerPrefs.HasKey(eski))
            {
                if (!PlayerPrefs.HasKey(yeni)) PlayerPrefs.SetInt(yeni, PlayerPrefs.GetInt(eski));
                PlayerPrefs.DeleteKey(eski);
            }
            try
            {
                string k = Path.Combine(Application.persistentDataPath, "Hayaletler");
                string a = Path.Combine(k, "b" + eskiNo + ".bin"), b = Path.Combine(k, "b" + yeniNo + ".bin");
                if (File.Exists(a))
                {
                    if (!File.Exists(b)) File.Move(a, b);
                    else File.Delete(a);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("Hayalet kaydı taşınamadı: " + e.Message); }
        }
    }
}
