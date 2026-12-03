// ============================================================================
// Kafa Nereye Biz Oraya · TakimKarnesi.cs
// Mekanik: Takım karnesi (#50): bölüm boyunca iki oyuncunun nasıl anlaştığını ölçer, bölüm sonunda
//          okul karnesi gibi not verir (5 Pekiyi ... 1 Zayıf).
// Neden:   İki oyuncunun ne kadar iyi anlaştığını eğlenceli bir dille göstermek; iletişimi
//          ödüllendirmek için.
// ============================================================================

// Takım karnesi (#50): bölüm boyunca iki oyuncunun nasıl anlaştığını ölçer, bölüm sonunda okul karnesi gibi not verir (5 Pekiyi ... 1 Zayıf).
// Dersler: Zamanlama (hedef süre), Dikkat (düşme), İletişim (işaret, hızlı mesaj, oyun içi sesli sohbet), İş bölümü (ikisi de iş yaptı mı).
// Her bilgisayar kendi ölçer: iki gövdenin konumu ve sesli sohbet durumu iki tarafta da görünür.
// Team report card (#50): measures how well the two players got along during a level and grades it like a school report (5 Excellent ... 1 Weak).
// Subjects: Timing (target time), Care (falls), Communication (pings, quick messages, in-game voice chat), Teamwork split (did both of them work).
// Each PC measures on its own: both bodies' positions and the voice chat state are visible on both sides.

using UnityEngine;

namespace KafaNereye
{
    public class TakimKarnesi : MonoBehaviour
    {
        static TakimKarnesi I;
        int sonNo = -999;
        double sonBas = -1;
        float sure, kafa, beden, konusma;
        int mesaj;
        Vector2 kafaOnce; Vector3 bedenOnce;
        bool ilk = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Kur()
        {
            if (I != null) return;
            var go = new GameObject("TakimKarnesi");
            DontDestroyOnLoad(go);
            I = go.AddComponent<TakimKarnesi>();
        }

        /// <summary>Hızlı mesaj gösterildi (iki tarafta da çağrılır) — A quick message was shown (called on both sides)</summary>
        public static void Mesaj() { if (I != null) I.mesaj++; }

        void Sifirla() { sure = kafa = beden = konusma = 0f; mesaj = 0; ilk = true; }

        void Update()
        {
            var od = OyunDurumu.I;
            if (od == null || !od.IsSpawned) return;
            int no = od.BolumNo.Value;
            double bas = od.BolumBaslangic.Value;
            if (no != sonNo || bas != sonBas) { Sifirla(); sonNo = no; sonBas = bas; }   // Yeni bölüm ya da baştan — new level or restart
            if (!od.OyunAktif || od.AraSahnede) { ilk = true; return; }
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Rb2 == null || gk.Cc == null) return;
            float dt = Time.unscaledDeltaTime;
            Vector2 k = gk.Rb2.position;
            Vector3 b = gk.Cc.transform.position;
            if (!ilk && dt > 0f)
            {
                // Işınlanma (düşüp başa dönme) hareket sayılmaz — a teleport (falling back to the start) is not movement
                float dk = (k - kafaOnce).magnitude, db = new Vector2(b.x - bedenOnce.x, b.z - bedenOnce.z).magnitude;
                sure += dt;
                if (dk < 3f && dk / dt > 0.4f) kafa += dt;
                if (db < 3f && db / dt > 0.4f) beden += dt;
                var ss = SesliSohbet.I;
                if (ss != null && (ss.BenKonusuyor || ss.OrtakKonusuyor)) konusma += dt;
            }
            kafaOnce = k; bedenOnce = b; ilk = false;
        }

        // ---------------- Not — Grading ----------------

        public struct Karne
        {
            public int Zamanlama, Dikkat, Iletisim, IsBolumu;
            public float Ortalama => (Zamanlama + Dikkat + Iletisim + IsBolumu) / 4f;
        }

        static int Esik(float v, float n5, float n4, float n3, float n2) => v >= n5 ? 5 : v >= n4 ? 4 : v >= n3 ? 3 : v >= n2 ? 2 : 1;

        /// <summary>Bölüm sonunda karneyi hesaplar — Computes the report card at the end of a level</summary>
        public static Karne Hesapla(int no, float gecen, int dusme, int ping)
        {
            var k = new Karne();
            float hedef = Mathf.Max(1f, Ayar.Hedef(no));
            k.Zamanlama = Esik(hedef / Mathf.Max(1f, gecen), 1.4f, 1f, 0.77f, 0.6f);          // Süre / hedef: 0,7 → 5, 1 → 4, 1,3 → 3, 1,7 → 2
            k.Dikkat = dusme == 0 ? 5 : dusme == 1 ? 4 : dusme == 2 ? 3 : dusme <= 4 ? 2 : 1;
            float dk = Mathf.Max(0.5f, (I != null && I.sure > 1f ? I.sure : gecen) / 60f);
            float isaret = (ping + (I != null ? I.mesaj : 0)) / dk;                            // Dakikada işaret ve mesaj — signals per minute
            float ses = I != null && I.sure > 1f ? I.konusma / I.sure : 0f;                     // Konuşulan zamanın payı — share of time talking
            k.Iletisim = Mathf.Max(Esik(isaret, 2f, 1f, 0.5f, 0.01f), Esik(ses, 0.2f, 0.12f, 0.06f, 0.02f));
            float denge = I != null && Mathf.Max(I.kafa, I.beden) > 1f ? Mathf.Min(I.kafa, I.beden) / Mathf.Max(I.kafa, I.beden) : 0.5f;
            k.IsBolumu = Esik(denge, 0.6f, 0.45f, 0.3f, 0.15f);
            return k;
        }

        public static string NotAdi(int n) => n >= 5 ? "Pekiyi" : n == 4 ? "İyi" : n == 3 ? "Orta" : n == 2 ? "Geçer" : "Zayıf";
        static string Renk(int n) => n >= 5 ? "#50D678" : n == 4 ? "#A8E05A" : n == 3 ? "#FFD54A" : n == 2 ? "#FF8A3D" : "#FF5A5A";
        static string Not(string ders, int n) => $"{ders} <b><color={Renk(n)}>{n}</color></b>";

        static string Yorum(Karne k)
        {
            float o = k.Ortalama;
            if (o >= 4.5f) return "Kafa kafaya verdiniz!";
            if (k.Iletisim <= 2) return "Biraz daha konuşun!";
            if (k.IsBolumu <= 2) return "Biriniz hep bekledi: işi paylaşın!";
            if (k.Dikkat <= 2) return "Acele etmeyin, birbirinizi bekleyin.";
            if (o >= 3.5f) return "İyi bir takımsınız.";
            return "Bir dahaki bölümde daha iyisi!";
        }

        /// <summary>Bölüm sonu kartı için iki satır — Two lines for the level end card</summary>
        public static string Yazi(Karne k)
        {
            float o = k.Ortalama;
            int on = Mathf.RoundToInt(o);
            return $"<size=24><color=#AAACB4>TAKIM KARNESİ</color>   {Not("Zamanlama", k.Zamanlama)}  ·  {Not("Dikkat", k.Dikkat)}  ·  " +
                   $"{Not("İletişim", k.Iletisim)}  ·  {Not("İş bölümü", k.IsBolumu)}</size>\n" +
                   $"Takım notu  <b><color={Renk(on)}>{o:0.0} {NotAdi(on)}</color></b>  <size=24><color=#AAACB4>{Yorum(k)}</color></size>";
        }
    }
}
