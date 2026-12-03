// ============================================================================
// Kafa Nereye Biz Oraya · Dil.cs
// Mekanik: Oyunun Türkçe yazılarını İngilizce seçiliyken ekranda çizilmeden önce çevirir ve
//          Türkçeye dönünce orijinallerini geri koyar.
// Neden:   Kodlardaki Türkçe yazılara dokunmadan oyunu İngilizce oynanabilir yapmak için.
// ============================================================================

// Oyunun Türkçe yazılarını İngilizce seçiliyken ekranda çizilmeden önce çevirir ve Türkçeye dönünce orijinallerini geri koyar.
// Translates the game's Turkish text to English before it is drawn when English is selected, and restores originals when switching back.

using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Sıra: tam eşleşme, büyük harfli eşleşme, kalıp, kelime sınırında ifade; etiketler ve " · " korunur — Order: exact, upper, pattern, phrase</summary>
    public static partial class Dil
    {
        public static bool Ingilizce
        {
            get => PlayerPrefs.GetInt("kn_dil", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("kn_dil", value ? 1 : 0); PlayerPrefs.Save();
                Degisti?.Invoke();
            }
        }

        public static event System.Action Degisti;

        static Dictionary<string, string> tam, buyuk;
        sealed class Ifade { public string Anahtar, En; public Regex R; }
        static List<Ifade> ifadeler;
        static readonly Dictionary<string, string> onbellek = new Dictionary<string, string>();

        static void Hazirla()
        {
            if (tam != null) return;
            tam = new Dictionary<string, string>(Tablo.Length / 2);
            buyuk = new Dictionary<string, string>(Tablo.Length / 2);
            for (int i = 0; i + 1 < Tablo.Length; i += 2)
            {
                tam[Tablo[i]] = Tablo[i + 1];
                buyuk[TrMetin.Buyuk(Tablo[i])] = Tablo[i + 1].ToUpperInvariant();
            }
            // İfadeler en uzundan kısaya, en az 3 harf, kelime sınırında — Phrases longest first, min 3 letters, word boundary
            var anahtarlar = new List<string>(tam.Keys);
            anahtarlar.Sort((a, b) => b.Length.CompareTo(a.Length));
            ifadeler = new List<Ifade>();
            foreach (var k in anahtarlar)
            {
                if (k.Length < 3 || tam[k] == k) continue;
                var r = new Regex(@"(?<![\p{L}\p{N}])" + Regex.Escape(k) + @"(?![\p{L}\p{N}])", RegexOptions.CultureInvariant);
                ifadeler.Add(new Ifade { Anahtar = k, R = r, En = tam[k] });
            }
        }

        static readonly Regex Etiket = new Regex(@"(</?(?:color|b|i|size)(?:=[^>]*)?>)", RegexOptions.CultureInvariant);
        static readonly Regex Ayrac = new Regex(@"(\n|\s{2,}·\s{2,}|\s·\s|\s{3,})", RegexOptions.CultureInvariant);

        /// <summary>Metni seçili dile çevirir (Türkçe ise aynen döner) — Translate to selected language (Turkish returns as is)</summary>
        public static string T(string s)
        {
            if (!Ingilizce || string.IsNullOrEmpty(s)) return s;
            if (onbellek.TryGetValue(s, out var o)) return o;
            Hazirla();
            var sb = new StringBuilder(s.Length + 16);
            foreach (var parca in Etiket.Split(s))
            {
                if (parca.Length == 0) continue;
                if (parca[0] == '<' && Etiket.IsMatch(parca)) { sb.Append(parca); continue; }
                foreach (var p in Ayrac.Split(parca))
                {
                    if (p.Length == 0) continue;
                    if (Ayrac.IsMatch(p) && p.Trim(' ', '·').Length == 0) { sb.Append(p); continue; }
                    sb.Append(Parca(p));
                }
            }
            string sonuc = sb.ToString();
            if (onbellek.Count > 4000) onbellek.Clear();
            onbellek[s] = sonuc;
            return sonuc;
        }

        static string Parca(string p)
        {
            int bas = 0, son = p.Length;
            while (bas < son && " •:·".IndexOf(p[bas]) >= 0) bas++;
            while (son > bas && " •:·".IndexOf(p[son - 1]) >= 0) son--;
            if (bas >= son) return p;
            string on = p.Substring(0, bas), ic = p.Substring(bas, son - bas), arka = p.Substring(son);
            return on + Cevir(ic) + arka;
        }

        static string Cevir(string s)
        {
            if (tam.TryGetValue(s, out var e)) return e;
            if (buyuk.TryGetValue(s, out e)) return e;
            if (!Turkce(s)) return s;
            foreach (var k in Kaliplar)
            {
                var m = k.Key.Match(s);
                if (!m.Success) continue;
                string r = k.Value;
                for (int g = m.Groups.Count - 1; g >= 1; g--) r = r.Replace("$" + g, Cevir(m.Groups[g].Value));
                return r;
            }
            string x = s;
            foreach (var f in ifadeler)
            {
                if (x.IndexOf(f.Anahtar, System.StringComparison.Ordinal) < 0) continue;
                x = f.R.Replace(x, f.En.Replace("$", "$$"));
            }
            return x;
        }

        static bool Turkce(string s)
        {
            foreach (char c in s) if (char.IsLetter(c)) return true;
            return false;
        }

        /// <summary>Sayılı/adlı kalıplar; $1, $2 yakalanan parçalar (onlar da çevrilir) — Patterns; $1, $2 captures are translated too</summary>
        static readonly KeyValuePair<Regex, string>[] Kaliplar =
        {
            K(@"^(\d+)\. BÖLÜM TAMAM!$", "LEVEL $1 COMPLETE!"),
            K(@"^Alev kalem: zor modda (\d+) bölüm bitir \((\d+)/(\d+)\)\.$", "Flame pen: finish $1 levels on hard mode ($2/$3)."),
            K(@"^(\d+) beğeni$", "$1 likes"),
            K(@"^Gönderildi: (.+)\. Artık herkes oynayabilir!$", "Uploaded: $1. Now everyone can play it!"),
            K(@"^Beğendin: (.+)$", "You liked: $1"),
            K(@"^Bölüm yüklendi: (.+) \((.+)\)\. TEST ET ile oyna, bitirince beğenebilirsin\.$", "Level loaded: $1 ($2). Play it with TEST, then you can like it."),
            K(@"^Bölüm yüklendi: (.+) \((.+)\)\. BİRLİKTE OYNA'ya basın, bitirince beğenebilirsiniz\.$", "Level loaded: $1 ($2). Press PLAY TOGETHER, then you can both like it."),
            K(@"^BÖLÜM (\d+)$", "LEVEL $1"),
            K(@"^BÖLÜM (\d+)/(\d+)$", "LEVEL $1/$2"),
            K(@"^Bölüm (\d+)$", "Level $1"),
            K(@"^(\d+)\. bölüm$", "Level $1"),
            K(@"^Altın son için (\d+) yıldız daha( topla)?\.$", "$1 more stars for the golden ending."),
            K(@"^Birleşme sonu için (\d+) yıldız daha( topla)?\.$", "$1 more stars for the union ending."),
            K(@"^Seri: (\d+) gün$", "Streak: $1 days"),
            K(@"^(\d+) gün$", "$1 days"),
            K(@"^(\d+) yıldız$", "$1 stars"),
            K(@"^(\d+)/3 yıldız$", "$1/3 stars"),
            K(@"^(\d+) / (\d+) yıldız$", "$1 / $2 stars"),
            K(@"^(\d+) sn$", "$1 s"),
            K(@"^düşme (\d+)$", "falls $1"),
            K(@"^Açıldı: (.+)$", "Unlocked: $1"),
            K(@"^harcanabilir (\d+) yıldızın var\s+\(toplam (\d+)\)$", "$1 stars to spend  (total $2)"),
            K(@"^En çok (\d+) bölüm kaydedilebilir\. BÖLÜMLERİM'den birini sil\.$", "You can save at most $1 levels. Delete one from MY LEVELS."),
            K(@"^(.+): (\d+) yıldız lazım, sende (\d+) var\.$", "$1: needs $2 stars, you have $3."),
            K(@"^Zaman durdu! (\d+) saniyen var, koş!$", "Time stopped! $1 seconds left, run!"),
            K(@"^Sayfada zaman durdu \((\d+) sn\)\.$", "Time stopped on the page ($1 s)."),
            K(@"^SEN: (\d+)\. sıradasın$", "YOU: rank $1"),
            K(@"^(\d+) saniyen var, koş!$", "$1 seconds left, run!"),
            K(@"^(.+) adresine bağlanılıyor\.\.\.$", "Connecting to $1..."),
            K(@"^(.+) açıldı! \((.+)\)$", "$1 unlocked! ($2)"),
            K(@"^'sin!$", "!"), K(@"^'sın!$", "!"),
            K(@"^(\d+) (OCAK|ŞUBAT|MART|NİSAN|MAYIS|HAZİRAN|TEMMUZ|AĞUSTOS|EYLÜL|EKİM|KASIM|ARALIK)( \d{4})?$", "$2 $1$3"),
            K(@"^(\d+) (Ocak|Şubat|Mart|Nisan|Mayıs|Haziran|Temmuz|Ağustos|Eylül|Ekim|Kasım|Aralık)( \d{4})?$", "$2 $1$3"),
        };

        static KeyValuePair<Regex, string> K(string desen, string en) =>
            new KeyValuePair<Regex, string>(new Regex(desen, RegexOptions.CultureInvariant), en);
    }

    /// <summary>Sahnedeki yazıları izleyip çevirir; InputField metni atlanır — Watches and translates scene text; skips InputField text</summary>
    public class DilCevirici : MonoBehaviour
    {
        public static DilCevirici I { get; private set; }

        class Kayit { public string Orijinal, Yazilan; }
        readonly Dictionary<Text, Kayit> yazilar = new Dictionary<Text, Kayit>();
        readonly Dictionary<TextMesh, Kayit> dunya = new Dictionary<TextMesh, Kayit>();
        static readonly HashSet<Object> atla = new HashSet<Object>();
        Text[] liste = new Text[0];
        TextMesh[] dListe = new TextMesh[0];
        float sonTarama = -10f;

        /// <summary>Bu yazıyı çevirme (ör. zaten İngilizce altyazı) — Don't translate this text (e.g. English subtitle)</summary>
        public static void Atla(Object o) { if (o != null) atla.Add(o); }

        void Awake()
        {
            I = this;
            Dil.Degisti += DilDegisti;
        }

        void OnDestroy() { Dil.Degisti -= DilDegisti; if (I == this) I = null; }

        void DilDegisti()
        {
            if (!Dil.Ingilizce)
            {
                foreach (var kv in yazilar) if (kv.Key != null && kv.Key.text == kv.Value.Yazilan) kv.Key.text = kv.Value.Orijinal;
                foreach (var kv in dunya) if (kv.Key != null && kv.Key.text == kv.Value.Yazilan) kv.Key.text = kv.Value.Orijinal;
            }
            yazilar.Clear(); dunya.Clear();
            sonTarama = -10f;
        }

        void Tara()
        {
            liste = FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            dListe = FindObjectsByType<TextMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var g in FindObjectsByType<InputField>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (g.textComponent != null) atla.Add(g.textComponent);
        }

        void LateUpdate()
        {
            if (!Dil.Ingilizce) return;
            if (Time.unscaledTime - sonTarama > 0.5f) { sonTarama = Time.unscaledTime; Tara(); }
            foreach (var t in liste)
            {
                if (t == null || atla.Contains(t)) continue;
                string s = t.text;
                if (yazilar.TryGetValue(t, out var k) && ReferenceEquals(s, k.Yazilan)) continue;
                if (k != null && s == k.Yazilan) continue;
                string c = Dil.T(s);
                if (k == null) { k = new Kayit(); yazilar[t] = k; }
                k.Orijinal = s; k.Yazilan = c;
                if (!ReferenceEquals(c, s) && c != s) t.text = c;
                k.Yazilan = t.text;
            }
            foreach (var t in dListe)
            {
                if (t == null) continue;
                string s = t.text;
                if (dunya.TryGetValue(t, out var k) && s == k.Yazilan) continue;
                string c = Dil.T(s);
                if (k == null) { k = new Kayit(); dunya[t] = k; }
                k.Orijinal = s;
                if (c != s) t.text = c;
                k.Yazilan = t.text;
            }
        }
    }
}
