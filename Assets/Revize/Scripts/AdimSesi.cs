// ============================================================================
// Kafa Nereye Biz Oraya · AdimSesi.cs
// Mekanik: Yürüme sesi: karakterin bastığı zemini bulur (ahşap, karo, halı, çim, cam, metal, kâğıt,
//          kalem çizgisi...) ve ona uygun adım sesini çalar.
// Neden:   Zemine göre değişen ayak sesi dünyayı daha inandırıcı yapıyor.
// ============================================================================

// Yürüme sesi: karakterin bastığı zemini bulur (ahşap, karo, halı, çim, cam, metal, kâğıt, kalem çizgisi...) ve ona uygun adım sesini çalar.
// Footsteps: finds the surface under the character (wood, tile, rug, grass, glass, metal, paper, pen line...) and plays a matching step.
// Sesler kodla üretilir; ek ses dosyası gerekmez. — Sounds are generated in code; no extra audio files needed.

using UnityEngine;

namespace KafaNereye
{
    public enum Zemin : byte { Ahsap, Karo, Hali, Cim, Cam, Metal, Kagit, Kalem, Golge }

    public static class AdimSesi
    {
        const int Hz = 22050;
        const int Cesit = 4; // Her zemin için 4 farklı adım, tekrar etmesin — 4 variants per surface so it doesn't repeat
        static AudioClip[,] kliplar;
        static AudioSource[] kaynak;
        static int sira;

        // Zemin başına ses seviyesi ve perde — Per-surface volume and pitch
        static readonly float[] Seviye = { 0.55f, 0.5f, 0.35f, 0.45f, 0.45f, 0.45f, 0.4f, 0.4f, 0.25f };

        /// <summary>KarakterAnim her adımda çağırır (sadece oyundaki iki karakter) — Called by KarakterAnim on each step</summary>
        public static void Bas(Transform karakter)
        {
            var od = OyunDurumu.I;
            var gk = GovdeKontrol.I;
            if (od == null || !od.IsSpawned || od.Faz != Asama.Oyun || gk == null || SesYonetici.I == null || Intro.Aktif) return;
            bool kafa;
            if (gk.Rb2 != null && karakter.IsChildOf(gk.Rb2.transform)) kafa = true;
            else if (gk.Cc != null && karakter.IsChildOf(gk.Cc.transform)) kafa = false;
            else return; // Menüdeki karakter — Menu character

            Zemin z = kafa ? Zemin2D(gk.Rb2) : Zemin3D(gk.Cc.transform.position);
            // Kendi karakterin net, ortağınki daha kısık — Your own steps are clear, your partner's quieter
            Rol benim = od.SunumModu.Value ? YerelGirdi.AktifRol : od.YerelRol;
            bool kendi = (kafa && benim == Rol.Kafa) || (!kafa && benim == Rol.Beden);
            Cal(z, kendi ? 1f : 0.4f);
        }

        // ------------------------------------------------ zemin bulma — surface detection
        static Zemin Zemin3D(Vector3 p)
        {
            if (!Physics.Raycast(p + Vector3.up * 0.4f, Vector3.down, out var hit, 1.6f, Katman.Maske3D, QueryTriggerInteraction.Ignore))
                return Zemin.Ahsap;
            if (hit.collider.GetComponentInParent<CamParca>() != null) return Zemin.Cam;
            var r = hit.collider.GetComponent<Renderer>();
            string ad = r != null && r.sharedMaterial != null ? r.sharedMaterial.name : hit.collider.name;
            return Esle(ad + " " + hit.collider.name, Zemin.Ahsap);
        }

        static readonly RaycastHit2D[] isabet = new RaycastHit2D[8];

        static Zemin Zemin2D(Rigidbody2D govde)
        {
            Vector2 p = govde.position;
            // KAFA'nın kendi kapsülünü ve tetikleri atla — Skip KAFA's own capsule and triggers
            var filtre = new ContactFilter2D { useTriggers = false };
            filtre.SetLayerMask(1 << Katman.D2);
            int n = Physics2D.Raycast(new Vector2(p.x, p.y + 0.2f), Vector2.down, filtre, isabet, 1.6f);
            RaycastHit2D hit = default;
            float enYakin = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = isabet[i].collider;
                if (c == null || c.isTrigger || c.attachedRigidbody == govde) continue;
                if (isabet[i].distance < enYakin) { enYakin = isabet[i].distance; hit = isabet[i]; }
            }
            if (hit.collider == null) return Zemin.Kagit;
            if (hit.collider.GetComponentInParent<KalemCizgisi>() != null) return Zemin.Kalem;
            if (hit.collider.GetComponentInParent<GolgePlatform>() != null)
                return hit.collider.name.Contains("Gemi") || hit.collider.transform.root.name.Contains("Gemi") ? Zemin.Kagit : Zemin.Golge; // Kâğıt gemiler de GolgePlatform — Paper boats are GolgePlatform too
            var r = hit.collider.GetComponent<Renderer>();
            string ad = r != null && r.sharedMaterial != null ? r.sharedMaterial.name : hit.collider.name;
            return Esle(ad + " " + hit.collider.name, Zemin.Kagit);
        }

        /// <summary>Malzeme ya da nesne adına göre zemin türü — Surface type from material or object name</summary>
        static Zemin Esle(string ad, Zemin varsayilan)
        {
            if (Has(ad, "Cam")) return Zemin.Cam;
            if (Has(ad, "Plaka", "Metal", "Miknatis", "Demir", "Musluk")) return Zemin.Metal;
            if (Has(ad, "Banyo", "Porselen", "Karo", "Kuvet", "Mutfak", "Tezgah", "Tabak")) return Zemin.Karo;
            if (Has(ad, "Bahce", "Cim")) return Zemin.Cim;
            if (Has(ad, "Cocuk", "Kilim", "Hali")) return Zemin.Hali;
            if (Has(ad, "Kalem")) return Zemin.Kalem;
            if (Has(ad, "Gemi", "Kagit", "Defter")) return Zemin.Kagit;
            if (Has(ad, "Golge")) return Zemin.Golge;
            if (Has(ad, "Kutu", "Masa", "3D_Zemin", "Kapi")) return Zemin.Ahsap;
            return varsayilan;
        }

        static bool Has(string s, params string[] p)
        {
            foreach (var x in p) if (s.IndexOf(x, System.StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        // ------------------------------------------------ çalma — playback
        static void Cal(Zemin z, float carpan)
        {
            Hazirla();
            var k = kaynak[sira];
            sira = (sira + 1) % kaynak.Length;
            k.pitch = Random.Range(0.9f, 1.1f);
            var klip = kliplar[(int)z, Random.Range(0, Cesit)];
            if (klip == null) klip = kliplar[(int)Zemin.Ahsap, 0];   // Eksik ses: ahşaba düş (uyarı yağmasın) — Missing clip: fall back to wood (no warning spam)
            if (klip == null) return;
            k.PlayOneShot(klip, SesYonetici.I.EfektSesi * Seviye[(int)z] * carpan);
        }

        static void Hazirla()
        {
            if (kaynak != null && kaynak[0] != null) return;
            kaynak = new AudioSource[4];
            for (int i = 0; i < kaynak.Length; i++)
            {
                kaynak[i] = SesYonetici.I.gameObject.AddComponent<AudioSource>();
                kaynak[i].playOnAwake = false;
            }
            // Oyun durup yeniden başlayınca (alan yeniden yüklenmezse) eski klipler yok edilmiş olur: yeniden üret — After stopping and replaying without a domain reload the old clips are destroyed: rebuild
            if (kliplar != null && kliplar[0, 0] != null) return;
            int n = System.Enum.GetValues(typeof(Zemin)).Length;
            kliplar = new AudioClip[n, Cesit];
            for (int z = 0; z < n; z++)
                for (int c = 0; c < Cesit; c++)
                    kliplar[z, c] = Uret((Zemin)z, c);
        }

        // ------------------------------------------------ ses üretimi — synthesis
        static AudioClip Uret(Zemin z, int cesit)
        {
            var rnd = new System.Random(((int)z + 1) * 7919 + cesit * 104729);
            float sure = z == Zemin.Cam || z == Zemin.Metal ? 0.22f : z == Zemin.Cim || z == Zemin.Hali ? 0.14f : 0.1f;
            int uz = Mathf.CeilToInt(sure * Hz);
            var v = new float[uz];
            float lp = 0f, lp2 = 0f, hpOnce = 0f, hp = 0f;
            float oynat = 1f + ((float)rnd.NextDouble() - 0.5f) * 0.25f; // Çeşitler arası tını farkı — Timbre change between variants
            for (int i = 0; i < uz; i++)
            {
                float t = i / (float)Hz;
                float g = (float)(rnd.NextDouble() * 2.0 - 1.0); // Beyaz gürültü — White noise
                float s = 0f;
                switch (z)
                {
                    case Zemin.Ahsap: // Tok bir "tak": alçak ton + kısa tık — Hollow knock: low tone + short click
                        s = Mathf.Sin(2f * Mathf.PI * 140f * oynat * t) * Mathf.Exp(-t * 45f) * 0.9f;
                        lp += (g - lp) * 0.35f;
                        s += lp * Mathf.Exp(-t * 160f) * 0.8f;
                        break;
                    case Zemin.Karo: // Sert "tık": parlak tık + kısa çınlama — Hard tile click
                        hp = 0.7f * (hp + g - hpOnce); hpOnce = g;
                        s = hp * Mathf.Exp(-t * 220f) * 0.9f + Mathf.Sin(2f * Mathf.PI * 1100f * oynat * t) * Mathf.Exp(-t * 90f) * 0.25f;
                        break;
                    case Zemin.Hali: // Boğuk, yumuşak — Muffled, soft
                        lp += (g - lp) * 0.06f; lp2 += (lp - lp2) * 0.1f;
                        s = lp2 * 6f * Zarf(t, 0.012f, 28f);
                        break;
                    case Zemin.Cim: // Hışırtı: kırık kırık yüksek gürültü — Rustle: crackly high noise
                        hp = 0.85f * (hp + g - hpOnce); hpOnce = g;
                        float catir = rnd.NextDouble() < 0.18 ? 1f : 0.35f;
                        s = hp * catir * Zarf(t, 0.01f, 22f) * 0.7f;
                        break;
                    case Zemin.Cam: // İnce "tın" — Thin glass tink
                        s = (Mathf.Sin(2f * Mathf.PI * 2600f * oynat * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 3900f * oynat * t) * 0.3f) * Mathf.Exp(-t * 28f);
                        s += g * Mathf.Exp(-t * 400f) * 0.4f;
                        break;
                    case Zemin.Metal: // Kısa metal çınlaması — Short metallic ring
                        s = (Mathf.Sin(2f * Mathf.PI * 520f * oynat * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 1370f * oynat * t) * 0.35f) * Mathf.Exp(-t * 22f);
                        s += g * Mathf.Exp(-t * 300f) * 0.3f;
                        break;
                    case Zemin.Kagit: // Kâğıt hışırtısı — Paper rustle
                        hp = 0.6f * (hp + g - hpOnce); hpOnce = g;
                        s = hp * Zarf(t, 0.004f, 45f) * 0.8f;
                        break;
                    case Zemin.Kalem: // Kalem çizgisi: grafit sürtünmesi — Pencil line: graphite scratch
                        lp += (g - lp) * 0.5f;
                        hp = 0.8f * (hp + lp - hpOnce); hpOnce = lp;
                        s = hp * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 70f * t)) * Zarf(t, 0.006f, 35f);
                        break;
                    case Zemin.Golge: // Gölge: neredeyse sessiz, yumuşak — Shadow: soft, almost silent
                        lp += (g - lp) * 0.04f;
                        s = lp * 4f * Zarf(t, 0.015f, 30f);
                        break;
                }
                v[i] = s;
            }
            // Sesi normalize et, tepe 0.8 — Normalize to 0.8 peak
            float tepe = 0.0001f;
            for (int i = 0; i < uz; i++) tepe = Mathf.Max(tepe, Mathf.Abs(v[i]));
            for (int i = 0; i < uz; i++) v[i] = v[i] / tepe * 0.8f;
            var k = AudioClip.Create("Adim_" + z + "_" + cesit, uz, 1, Hz, false);
            k.SetData(v, 0);
            return k;
        }

        /// <summary>Hızlı açılıp sönen zarf — Fast attack, exponential decay</summary>
        static float Zarf(float t, float acilis, float sonum) => Mathf.Clamp01(t / acilis) * Mathf.Exp(-t * sonum);
    }
}
