// ============================================================================
// Kafa Nereye Biz Oraya · Siralama.cs
// Mekanik: Çevrimiçi sıralamaları (Unity Leaderboards) gönderir ve getirir: günün bulmacası süresi
//          ve toplam yıldız.
// Neden:   Çiftlerin birbiriyle yarışması için küresel sıralama.
// ============================================================================

// Çevrimiçi sıralamaları (Unity Leaderboards) gönderir ve getirir: günün bulmacası süresi ve toplam yıldız.
// Submits and fetches online leaderboards (Unity Leaderboards): daily puzzle time and total stars.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Unity.Services.Leaderboards;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>kn_gunluk: süre (küçük önde, 00:00 UTC sıfırlanır); kn_yildiz: yıldız. İnternet yoksa sessizce atlanır — Offline: silently skipped</summary>
    public static class Siralama
    {
        public const string Gunluk = "kn_gunluk";
        public const string Yildiz = "kn_yildiz";

        [Serializable]
        class Ek { public string ortak; public int yildiz; public int tarih; }

        /// <summary>"Keos#1234" → "Keos"</summary>
        public static string Kisa(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return "Oyuncu";
            int d = ad.IndexOf('#');
            return d > 0 ? ad.Substring(0, d) : ad;
        }

        static async Task<bool> Hazirla()
        {
            try { await Arkadaslar.ServisleriHazirla(); return true; }
            catch (Exception e) { Debug.LogWarning("Sıralama: servislere bağlanılamadı: " + e.Message); return false; }
        }

        /// <summary>Günün bulmacası bitti: süreyi gönder (sadece bugünün bulmacasıysa) — Daily puzzle done: submit time (only if it's today's)</summary>
        public static async void GunlukGonder(int tarih, float sure, int yildiz, string ortak)
        {
            if (tarih != KafaNereye.Gunluk.Bugun() || sure <= 0f) return;
            if (!await Hazirla()) return;
            try
            {
                var ek = new Ek { ortak = Kisa(ortak), yildiz = yildiz, tarih = tarih };
                await LeaderboardsService.Instance.AddPlayerScoreAsync(Gunluk, Math.Round(sure, 2),
                    new AddPlayerScoreOptions { Metadata = ek });
            }
            catch (Exception e) { Debug.LogWarning("Sıralama (günlük) gönderilemedi: " + e.Message); }
        }

        /// <summary>Bölüm bitti: bu bilgisayardaki toplam en iyi yıldızı gönder — Level done: submit this PC's total best stars</summary>
        public static async void YildizGonder(int toplam, string ortak)
        {
            if (toplam <= 0) return;
            if (!await Hazirla()) return;
            try
            {
                var ek = new Ek { ortak = Kisa(ortak), yildiz = toplam };
                await LeaderboardsService.Instance.AddPlayerScoreAsync(Yildiz, toplam, new AddPlayerScoreOptions { Metadata = ek });
            }
            catch (Exception e) { Debug.LogWarning("Sıralama (yıldız) gönderilemedi: " + e.Message); }
        }

        static string SureYaz(double s)
        {
            int t = Mathf.Max(0, (int)Math.Round(s));
            return $"{t / 60:00}:{t % 60:00}";
        }

        /// <summary>Tablonun ilk 10'u ve senin yerin, ekrana yazılacak hâlde — Top 10 and your rank, formatted for display</summary>
        public static async Task<string> Getir(string tablo)
        {
            if (!await Hazirla()) return "Bağlanılamadı. İnternet bağlantını kontrol et.";
            bool gunluk = tablo == Gunluk;
            var sb = new StringBuilder();
            try
            {
                var sayfa = await LeaderboardsService.Instance.GetScoresAsync(tablo, new GetScoresOptions { Limit = 10, IncludeMetadata = true });
                if (sayfa.Results == null || sayfa.Results.Count == 0)
                    sb.Append(gunluk ? "Bugün henüz kimse bitirmedi. İlk sen ol!" : "Henüz kimse yok. İlk sen ol!");
                else
                    foreach (var e in sayfa.Results)
                    {
                        Ek ek = null;
                        try { if (!string.IsNullOrEmpty(e.Metadata)) ek = JsonUtility.FromJson<Ek>(e.Metadata); } catch { }
                        string ortak = ek != null && !string.IsNullOrEmpty(ek.ortak) ? $" <color=#AAACB4>& {ek.ortak}</color>" : "";
                        string deger = gunluk ? $"<color=#50D678>{SureYaz(e.Score)}</color>" + (ek != null ? $"  <color=#FFD54A>{ek.yildiz}/3 yıldız</color>" : "")
                                              : $"<color=#FFD54A>{(int)e.Score} yıldız</color>";
                        sb.Append($"{e.Rank + 1,2}.  {Kisa(e.PlayerName)}{ortak}   {deger}\n");
                    }
            }
            catch (Exception e)
            {
                Debug.LogWarning("Sıralama okunamadı: " + e.Message);
                return "Sıralama tablosu bulunamadı. (Unity Cloud'da '" + tablo + "' tablosu kurulmalı.)";
            }
            try
            {
                var ben = await LeaderboardsService.Instance.GetPlayerScoreAsync(tablo);
                sb.Append($"\n<b>SEN: {ben.Rank + 1}. sıradasın</b>  ·  " + (gunluk ? SureYaz(ben.Score) : $"{(int)ben.Score} yıldız"));
            }
            catch { sb.Append(gunluk ? "\n<b>SEN:</b> bugün henüz bitirmedin." : "\n<b>SEN:</b> henüz yıldızın yok."); }
            return sb.ToString();
        }
    }
}
