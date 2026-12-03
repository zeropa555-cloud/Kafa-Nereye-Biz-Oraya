// ============================================================================
// Kafa Nereye Biz Oraya · Topluluk.cs
// Mekanik: Topluluk bölümleri: atölye bölümlerini internete gönderir, en beğenilen ve en yeni
//          listeleri getirir; beğeni ve şikayeti sunucu sayar.
// Neden:   Atölye bölümlerini oyuncular arasında paylaşmak için.
// ============================================================================

// Topluluk bölümleri: atölye bölümlerini internete gönderir, en beğenilen ve en yeni listeleri getirir; beğeni ve şikayeti sunucu sayar.
// Community levels: uploads workshop levels, fetches most-liked and newest lists; likes and reports are counted on the server.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.Networking;

namespace KafaNereye
{
    /// <summary>Unity Cloud Code'daki "topluluk" betiğini REST ile çağırır (ek paket gerekmez); internet yoksa Editörün seçimi kalır — Calls the Cloud Code script over REST; offline keeps Editor's picks</summary>
    public static class Topluluk
    {
        const string Betik = "topluluk";

        [Serializable]
        public class Kayit
        {
            public string i, a, k, y;   // kimlik, ad, kod, yapan — id, name, code, creator
            public int b;               // beğeni — likes
            public long t;              // gönderilme zamanı (ms) — upload time (ms)
            public bool Editor => i != null && i.StartsWith("ed_");
        }

        [Serializable] class Liste { public Kayit[] enCok, yeni; public string[] begendiklerim; public int benimSayi, benimBegeni; public string hata; }
        [Serializable] class Sonuc { public bool tamam; public string hata, id; public int b; }
        [Serializable] class Cikti { public string output; }
        [Serializable] class Istek { public string islem, ad, kod, id; }

        public static Kayit[] EnCok = new Kayit[0], Yeni = new Kayit[0];
        public static readonly HashSet<string> Begenilen = new HashSet<string>();
        public static int BenimSayi, BenimBegeni;
        public static bool Yuklendi { get; private set; }
        /// <summary>Menüde seçilen bölüm (lobide arkadaşla oynamak için) — Level picked in the menu (to play with a friend in the lobby)</summary>
        public static Kayit Secili;

        // Editörün seçimi: internet olmadan da oynanır — Editor's picks: playable offline
        public static readonly Kayit[] Editor =
        {
            new Kayit { i = "ed_1", a = "Şalter ve Kapı", y = "Kafa Nereye", k = "KN1-Ai4DNB8fHx8fHx8fHx8fBxWAHwyAHwyAHwyAHwyAHwyAHwyAHwyAHx8agB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgBYlASoIABkB________________AggNCgQBFggAAADN" },
            new Kayit { i = "ed_2", a = "Kırmızı Duvar", y = "Kafa Nereye", k = "KN1-Aj8nEKJgoh8AomCiHwCiYKIfAKJgoh8AomCiHwCiYKIfAKJgoh8AomCiHwCiYKIPHx8fHx8fHx8fHx8fHx8fHx8fHx8fHx8fHx8fHxclASoIAP____8PDf__________AggHCw8AAAAAJw" },
            new Kayit { i = "ed_3", a = "Görünmez Köprü", y = "Kafa Nereye", k = "KN1-AilTKQmhgamBoYETpYGhgacTsxOzE7MTsxOzE7MTswkLgBSAFoAUgBaAFIAWgBSAFoAUgBaAFIAWgAqACIAWgAqACIAWgAqACIAWgAqACIAWgAqACIAWgAqACIAWgAqACIAWgAqACIAfAoAfDIAfDIAfDIAfDIAfDIAUJQEqCAD__________________wAAAAAAfA" },
            new Kayit { i = "ed_4", a = "Cam Köprü", y = "Kafa Nereye", k = "KN1-AjECMh8fHx8fHx8fHx8fBxEmHwYmHwYmHwYmHwYmHwYmHwYmHwZhQmEfBkJgQGEfBmNCHwYmHwYmHwYmHwYmHwYmHwYmHwYmHwYmHwYmHwYmFCUBKggA__________________8AAAAAAEU" },
            new Kayit { i = "ed_5", a = "Zaman Durdu", y = "Kafa Nereye", k = "KN1-Aj8nHx8fHx8fHx8fHx8HHx8fHx8fHx8fHx8fHx8fHx8fHx8fHx8fHx8fHxclASoIAP__________Cgz_____AAADDgEWAR4BAADB" },
            new Kayit { i = "ed_6", a = "Hepsi Bir Arada", y = "Kafa Nereye", k = "KN1-AicCPBiiYKIfAKJgoh8AomCiHwCiYKIfAKJgoh8AomCiHwCiYKIfAKJgoh8AomCiBw-AHwyAHwyAHwyAHwyAHwyAHwyAHwyAHx8agB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgB8MgBwlASoIAA4B__8eDP__________AQYNARAIAAAA2A" },
        };

        // ------------------------------------------------ bitirilen bölümler (beğeni/gönderme şartı) — finished levels (needed to like/upload)
        /// <summary>Kodun kısa özeti (FNV-1a) — Short hash of a code</summary>
        static string Ozet(string kod)
        {
            var v = AtolyeVeri.Coz(kod);
            if (v != null) kod = v.Kodla(); // Aynı bölümün her yazımı aynı özete düşsün — Same level, same hash
            uint h = 2166136261;
            foreach (char c in kod ?? "") { h ^= c; h *= 16777619; }
            return h.ToString("x8");
        }

        /// <summary>Atölye testi bitti: bu kod bu bilgisayarda bitirildi — Workshop test finished: this code was finished on this PC</summary>
        public static void Bitirildi(string kod)
        {
            if (string.IsNullOrEmpty(kod)) return;
            PlayerPrefs.SetInt("kn_tb_bitti_" + Ozet(kod), 1);
            PlayerPrefs.Save();
        }

        public static bool BittiMi(string kod) => !string.IsNullOrEmpty(kod) && PlayerPrefs.GetInt("kn_tb_bitti_" + Ozet(kod), 0) == 1;

        // ------------------------------------------------ sunucu — server
        static string JsonMetin(string s)
        {
            var sb = new StringBuilder("\"");
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: if (c < 32) sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c); break;
                }
            }
            return sb.Append('"').ToString();
        }

        /// <summary>Betiği çalıştırır, betiğin döndürdüğü JSON metnini verir; bağlantı yoksa null — Runs the script; null when offline</summary>
        static async Task<string> Cagir(Istek istek)
        {
            try { await Arkadaslar.ServisleriHazirla(); }
            catch (Exception e) { Debug.LogWarning("Topluluk: servislere bağlanılamadı: " + e.Message); return null; }
            string proje = Application.cloudProjectId;
            if (string.IsNullOrEmpty(proje)) { Debug.LogWarning("Topluluk: proje kimliği yok (Unity Cloud'a bağlı değil)."); return null; }
            string url = $"https://cloud-code.services.api.unity.com/v1/projects/{proje}/scripts/{Betik}";
            string govde = "{\"params\":{\"istek\":" + JsonMetin(JsonUtility.ToJson(istek)) + "}}";
            using (var r = new UnityWebRequest(url, "POST"))
            {
                r.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(govde));
                r.downloadHandler = new DownloadHandlerBuffer();
                r.SetRequestHeader("Content-Type", "application/json");
                r.SetRequestHeader("Authorization", "Bearer " + AuthenticationService.Instance.AccessToken);
                r.timeout = 12;
                var op = r.SendWebRequest();
                while (!op.isDone) await Task.Yield();
                if (r.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"Topluluk: istek başarısız ({r.responseCode}): {r.error}");
                    return null;
                }
                try { return JsonUtility.FromJson<Cikti>(r.downloadHandler.text)?.output; }
                catch { return null; }
            }
        }

        /// <summary>Listeleri yeniler; hata metni ya da null döner — Refreshes lists; returns an error message or null</summary>
        public static async Task<string> Yenile()
        {
            string s = await Cagir(new Istek { islem = "liste" });
            if (s == null) return "Topluluğa bağlanılamadı. İnternet yoksa EDİTÖRÜN SEÇİMİ'ni oynayabilirsin.";
            Liste l;
            try { l = JsonUtility.FromJson<Liste>(s); } catch { return "Topluluk listesi okunamadı."; }
            if (l == null || !string.IsNullOrEmpty(l.hata)) return "Topluluk listesi okunamadı.";
            EnCok = l.enCok ?? new Kayit[0];
            Yeni = l.yeni ?? new Kayit[0];
            Begenilen.Clear();
            if (l.begendiklerim != null) foreach (var id in l.begendiklerim) Begenilen.Add(id);
            BenimSayi = l.benimSayi;
            BenimBegeni = l.benimBegeni;
            Yuklendi = true;
            if (BenimBegeni >= 10) Basarim.Ac("topluluk_sevilen");
            return null;
        }

        static string HataMetni(string kod)
        {
            switch (kod)
            {
                case "ad": return "Bölüme en az 2 harfli bir ad ver.";
                case "kufur": return "Bu ad gönderilemez. Başka bir ad dene.";
                case "kod": return "Bölüm kodu bozuk, gönderilemedi.";
                case "ayni": return "Bu bölüm zaten toplulukta.";
                case "sinir": return "En çok 3 bölüm gönderebilirsin.";
                case "zaten": return "Bunu zaten yaptın.";
                case "kendi": return "Kendi bölümünü beğenemez ya da şikayet edemezsin.";
                case "yok": return "Bu bölüm artık toplulukta yok.";
                default: return "Bir sorun çıktı, sonra tekrar dene.";
            }
        }

        /// <summary>Bölümü gönderir; çıktı ekrana yazılacak mesaj — Uploads; returns the message to show</summary>
        public static async Task<string> Gonder(string ad, string kod)
        {
            string s = await Cagir(new Istek { islem = "gonder", ad = ad, kod = kod });
            if (s == null) return "Topluluğa bağlanılamadı. İnternetini kontrol et.";
            Sonuc r = null;
            try { r = JsonUtility.FromJson<Sonuc>(s); } catch { }
            if (r == null || !r.tamam) return HataMetni(r?.hata);
            Basarim.Ac("topluluk_ilk");
            await Yenile();
            return $"Gönderildi: {ad}. Artık herkes oynayabilir!";
        }

        /// <summary>Beğen ya da şikayet et — Like or report</summary>
        public static async Task<string> Oyla(Kayit k, bool begen)
        {
            if (k == null || k.Editor) return null;
            string s = await Cagir(new Istek { islem = begen ? "begen" : "sikayet", id = k.i });
            if (s == null) return "Topluluğa bağlanılamadı. İnternetini kontrol et.";
            Sonuc r = null;
            try { r = JsonUtility.FromJson<Sonuc>(s); } catch { }
            if (r == null || !r.tamam) return HataMetni(r?.hata);
            if (begen)
            {
                Begenilen.Add(k.i);
                k.b = r.b;
                return $"Beğendin: {k.a}";
            }
            await Yenile();
            return "Şikayetin alındı. Teşekkürler!";
        }
    }
}
