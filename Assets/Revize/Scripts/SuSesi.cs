// ============================================================================
// Kafa Nereye Biz Oraya · SuSesi.cs
// Mekanik: Banyo sesleri: musluk vanası gıcırtısı, tıpa "plop"u, musluk açıkken akan su, tıpa
//          açıkken giderin fokurtusu.
// Neden:   Banyo bulmacasında yapılan işi sesle de geri bildirmek için.
// ============================================================================

// Banyo sesleri: musluk vanası gıcırtısı, tıpa "plop"u, musluk açıkken akan su, tıpa açıkken giderin fokurtusu.
// Bathroom sounds: tap valve squeak, plug "plop", running water while the tap is open, drain gurgle while the plug is open.
// Sesler kodla üretilir; ek ses dosyası gerekmez. — Sounds are generated in code; no extra audio files needed.

using UnityEngine;

namespace KafaNereye
{
    public static class SuSesi
    {
        const int Hz = 22050;
        static AudioClip vana, plop, akis, gider;

        public static AudioClip Vana => vana ??= Uret(0.32f, VanaOrnek, "Su_Vana");
        public static AudioClip Plop => plop ??= Uret(0.16f, PlopOrnek, "Su_Plop");
        public static AudioClip Akis => akis ??= Dongu(2.5f, AkisOrnek, "Su_Akis");
        public static AudioClip Gider => gider ??= Dongu(3f, GiderOrnek, "Su_Gider");

        static AudioSource tek;

        /// <summary>Tek seferlik ses (efekt ayarına bağlı) — One-shot (follows the effects volume)</summary>
        public static void Cal(AudioClip k, float seviye, float perde = 1f)
        {
            var sy = SesYonetici.I;
            if (sy == null || k == null || Intro.Aktif) return;
            if (tek == null) { tek = sy.gameObject.AddComponent<AudioSource>(); tek.playOnAwake = false; }
            tek.pitch = perde * Random.Range(0.95f, 1.05f);
            tek.PlayOneShot(k, sy.EfektSesi * seviye);
            if (k == vana) SesIsareti.Goster("Musluk döndü", new Color32(90, 190, 255, 255));
            else if (k == plop) SesIsareti.Goster("Tıpa", new Color32(90, 190, 255, 255));
        }

        // ------------------------------------------------ üretim — synthesis
        delegate float Ornek(float t, float sure, System.Random r, ref float a, ref float b, ref float c);

        static AudioClip Uret(float sure, Ornek f, string ad)
        {
            int n = Mathf.CeilToInt(sure * Hz);
            var v = new float[n];
            var r = new System.Random(ad.GetHashCode());
            float a = 0f, b = 0f, c = 0f;
            for (int i = 0; i < n; i++) v[i] = f(i / (float)Hz, sure, r, ref a, ref b, ref c);
            Normalize(v, 0.85f);
            var k = AudioClip.Create(ad, n, 1, Hz, false);
            k.SetData(v, 0);
            return k;
        }

        /// <summary>Uçları birbirine karışan döngü: tıkırtısız tekrar — Crossfaded loop: repeats without a click</summary>
        static AudioClip Dongu(float sure, Ornek f, string ad)
        {
            float bindirme = 0.3f;
            int n = Mathf.CeilToInt(sure * Hz), m = Mathf.CeilToInt(bindirme * Hz);
            var ham = new float[n + m];
            var r = new System.Random(ad.GetHashCode());
            float a = 0f, b = 0f, c = 0f;
            for (int i = 0; i < ham.Length; i++) ham[i] = f(i / (float)Hz, sure, r, ref a, ref b, ref c);
            var v = new float[n];
            for (int i = 0; i < n; i++) v[i] = ham[i];
            for (int i = 0; i < m; i++)
            {
                float k = i / (float)m;
                v[i] = ham[i] * k + ham[n + i] * (1f - k);
            }
            Normalize(v, 0.7f);
            var clip = AudioClip.Create(ad, n, 1, Hz, false);
            clip.SetData(v, 0);
            return clip;
        }

        static void Normalize(float[] v, float tepe)
        {
            float t = 0.0001f;
            foreach (var x in v) t = Mathf.Max(t, Mathf.Abs(x));
            for (int i = 0; i < v.Length; i++) v[i] = v[i] / t * tepe;
        }

        static float Gurultu(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        // Vana: metalik gıcırtı, perde aşağı kayar — Valve: metallic squeak sliding down
        static float VanaOrnek(float t, float sure, System.Random r, ref float faz, ref float b, ref float c)
        {
            float f = Mathf.Lerp(1050f, 620f, t / sure) + Mathf.Sin(t * 2f * Mathf.PI * 38f) * 40f;
            faz += 2f * Mathf.PI * f / Hz;
            float zarf = Mathf.Clamp01(t / 0.02f) * Mathf.Clamp01((sure - t) / 0.08f);
            float ton = Mathf.Sin(faz) * 0.6f + Mathf.Sin(faz * 2.01f) * 0.25f + Mathf.Sin(faz * 3.02f) * 0.1f;
            return ton * zarf * (0.75f + 0.25f * Mathf.Sin(t * 2f * Mathf.PI * 21f)) + Gurultu(r) * 0.04f * zarf;
        }

        // Tıpa: kısa, aşağı kayan "plop" — Plug: short falling "plop"
        static float PlopOrnek(float t, float sure, System.Random r, ref float faz, ref float b, ref float c)
        {
            float f = Mathf.Lerp(420f, 140f, Mathf.Sqrt(t / sure));
            faz += 2f * Mathf.PI * f / Hz;
            return Mathf.Sin(faz) * Mathf.Clamp01(t / 0.004f) * Mathf.Exp(-t * 30f) + Gurultu(r) * Mathf.Exp(-t * 200f) * 0.2f;
        }

        // Akış: bant geçiren gürültü + küçük kabarcıklar — Running water: band-passed noise + small bubbles
        static float AkisOrnek(float t, float sure, System.Random r, ref float lp, ref float hp, ref float kab)
        {
            float g = Gurultu(r);
            lp += (g - lp) * 0.35f;              // Alçak geçiren — low-pass
            float sesli = lp * (0.8f + 0.2f * Mathf.Sin(t * 2f * Mathf.PI * 3.1f) * Mathf.Sin(t * 2f * Mathf.PI * 0.7f));
            if (r.NextDouble() < 0.0009) kab = 1f; // Ara sıra kabarcık — occasional bubble
            kab *= 0.9993f;
            float kabarcik = Mathf.Sin(t * 2f * Mathf.PI * (600f + 400f * kab)) * kab * 0.25f;
            return sesli + kabarcik;
        }

        // Gider: alçak fokurtu, düzensiz kabarcıklar — Drain: low gurgle with irregular bubbles
        static float GiderOrnek(float t, float sure, System.Random r, ref float lp, ref float kab, ref float faz)
        {
            float g = Gurultu(r);
            lp += (g - lp) * 0.06f;
            if (r.NextDouble() < 0.0016) kab = 1f;
            kab *= 0.9985f;
            faz += 2f * Mathf.PI * (180f + 260f * kab) / Hz;
            return lp * 2.2f * (0.6f + 0.4f * Mathf.Sin(t * 2f * Mathf.PI * 4.3f)) + Mathf.Sin(faz) * kab * 0.5f;
        }
    }
}
