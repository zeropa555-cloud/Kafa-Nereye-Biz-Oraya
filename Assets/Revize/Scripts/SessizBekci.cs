// ============================================================================
// Kafa Nereye Biz Oraya · SessizBekci.cs
// Mekanik: Sessiz bölümdeki (13. bölüm) uyuyan mürekkep bekçisini yönetir: gürültü ölçeği dolarsa
//          bekçi uyanır ve KAFA başa döner.
// Neden:   Gürültüyü bir kaynak yapmak; iki oyuncunun da sessiz hareket etmesi gerekiyor.
// ============================================================================

// Sessiz bölümdeki (13. bölüm) uyuyan mürekkep bekçisini yönetir: gürültü ölçeği dolarsa bekçi uyanır ve KAFA başa döner.
// Runs the sleeping ink guard on the quiet level (level 13): if the noise meter fills, it wakes and HEAD goes back to the start.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Gürültü: yüksek sesle konuşma (fısıltı serbest), zıplama, kutu; sunucuda hesaplanır (Bolum.Gurultu) — Noise: loud voice, jumps, boxes; computed on server</summary>
    public class SessizBekci : MonoBehaviour
    {
        public Bolum Bolum;
        public Transform GozKapagiSol, GozKapagiSag;
        public Renderer[] Gozbebekleri;
        public Transform Metre2D, Metre3D;              // Dolum çubukları (x ölçeği 0..1) — Fill bars (x scale 0..1)
        public Renderer[] MetreGorselleri;
        [Header("Uyanınca — On waking")]
        public Transform Sallanan2D;                    // Sayfadaki baykuş: kanat çırpar gibi sarsılır — the page owl shakes as if flapping
        public Transform Sallanan3D;                    // Odadaki köpek: kalkıp zıplar — the room dog jumps up
        public GameObject Uyari2D, Uyari3D;             // "HUU HUU!" ve "HAV HAV!" yazıları — the "HOO HOO!" and "WOOF WOOF!" texts
        const float UyanmaSuresi = 2.6f;                // Uyanma gösterisi kaç saniye sürer — how long the waking show lasts

        // Birden çok bekçi olabilir (sessiz bölüm, atölye): sadece oynanan bölümünki duyar — Several guards may exist: only the active level's one listens
        static readonly System.Collections.Generic.List<SessizBekci> hepsi = new System.Collections.Generic.List<SessizBekci>();
        float sonBildirim;
        Vector3 kapakSolUst, kapakSagUst;
        float gorselUyanik;
        MaterialPropertyBlock blok;
        Vector3 sallanan2DYer, sallanan2DOlcek, sallanan3DYer;

        /// <summary>Oynanan bölümde dinleyen bir bekçi var mı (Shift = yavaş ve sessiz yürüme) — Is a guard listening on the current level (Shift = sneak)</summary>
        public static bool Etkin
        {
            get { foreach (var b in hepsi) if (Dinliyor(b)) return true; return false; }
        }

        void Start()
        {
            if (!hepsi.Contains(this)) hepsi.Add(this);
            if (GozKapagiSol) kapakSolUst = GozKapagiSol.localPosition;
            if (GozKapagiSag) kapakSagUst = GozKapagiSag.localPosition;
            if (Sallanan2D) { sallanan2DYer = Sallanan2D.localPosition; sallanan2DOlcek = Sallanan2D.localScale; }
            if (Sallanan3D) sallanan3DYer = Sallanan3D.localPosition;
            if (Uyari2D) Uyari2D.SetActive(false);
            if (Uyari3D) Uyari3D.SetActive(false);
            Bolum.UyanmaSayisi.OnValueChanged += (_, __) =>
            {
                gorselUyanik = UyanmaSuresi;
                SesYonetici.Cal(Ses.Dustu, 0.6f);
                SesYonetici.Cal(Ses.KapiAcildi, 0.5f);
                if (Bolum.BuBolumde) SesIsareti.Goster("Bekçi uyandı!", new Color32(235, 40, 40, 255));
                if (Arayuz.I != null && Bolum.BuBolumde)
                    Arayuz.I.Bildir(Rol.Kafa, "Bekçi uyandı! İkiniz de başa döndünüz. Shift ile sessiz yürüyün!",
                                    Rol.Beden, "Bekçi uyandı! İkiniz de başa döndünüz, kutu da yerine döndü.");
            };
        }

        void OnDestroy() { hepsi.Remove(this); }

        static bool Dinliyor(SessizBekci b) =>
            b != null && b.isActiveAndEnabled && b.Bolum != null && b.Bolum.BuBolumde && OyunDurumu.I != null && OyunDurumu.I.OyunAktif;

        /// <summary>Sunucu: gürültü oldu (zıplama, fırlatma); bu bölümde değilsek yok sayılır — Server: a noise happened; ignored if not on this level</summary>
        public static void Duyur(float miktar)
        {
            if (!Sunucu.Mi) return;
            foreach (var b in hepsi) if (Dinliyor(b)) { b.Ekle(miktar); return; }
        }

        void Ekle(float miktar)
        {
            if (!Bolum.IsSpawned) return;
            float g = Bolum.Gurultu.Value + miktar;
            if (g >= 1f)
            {
                Bolum.Gurultu.Value = 0f;
                Bolum.UyanmaSayisi.Value++;
                if (GovdeKontrol.I != null) GovdeKontrol.I.BekciUyandi(); // İkisi de başa döner, kutu yerine — both back to start, the box too
            }
            else Bolum.Gurultu.Value = Mathf.Max(0f, g);
        }

        /// <summary>Mikrofon seviyesinden (0..1) bir saniyelik gürültü payı — Per-second noise from mic level (0..1)</summary>
        public static float SesPayi(float enerji) => Mathf.Max(0f, enerji - Ayar.FisiltiSiniri) * Ayar.SesGurultusu;

        void Update()
        {
            if (Bolum == null) return;
            bool burada = Bolum.BuBolumde && OyunDurumu.I != null && OyunDurumu.I.OyunAktif;

            if (burada && Bolum.IsSpawned)
            {
                float enerji = SesliSohbet.I != null ? SesliSohbet.I.BenEnerji : 0f;
                if (Sunucu.Mi)
                {
                    // Ölçek boşalır; sunucudaki oyuncunun sesi doğrudan eklenir — Meter drains; host player's voice is added directly
                    float g = Bolum.Gurultu.Value - Ayar.GurultuSonmesi * Time.deltaTime;
                    if (g != Bolum.Gurultu.Value) Bolum.Gurultu.Value = Mathf.Max(0f, g);
                    if (enerji > Ayar.FisiltiSiniri) Ekle(SesPayi(enerji) * Time.deltaTime);
                }
                else if (enerji > Ayar.FisiltiSiniri && Time.unscaledTime - sonBildirim > 0.2f)
                {
                    Bolum.SesBildirRpc(enerji, Time.unscaledTime - sonBildirim > 0.5f ? 0.2f : Time.unscaledTime - sonBildirim);
                    sonBildirim = Time.unscaledTime;
                }
            }

            float o = Bolum.IsSpawned ? Bolum.Gurultu.Value : 0f;
            gorselUyanik = Mathf.MoveTowards(gorselUyanik, 0f, Time.deltaTime);
            float uyanik = Mathf.Clamp01(gorselUyanik);                                      // Son saniyede yavaşça kapanır — closes slowly in the last second
            float acik = Mathf.Max(uyanik, Mathf.InverseLerp(0.55f, 1f, o) * 0.6f); // 0 = uyuyor — 0 = asleep
            UyanmaGosterisi();
            if (GozKapagiSol) GozKapagiSol.localPosition = kapakSolUst + Vector3.up * (acik * 0.9f);
            if (GozKapagiSag) GozKapagiSag.localPosition = kapakSagUst + Vector3.up * (acik * 0.9f);
            foreach (var t in new[] { Metre2D, Metre3D })
            {
                if (!t) continue;
                var s = t.localScale; s.x = Mathf.Max(0.001f, o); t.localScale = s;
                var p = t.localPosition; p.x = -0.5f + o * 0.5f; t.localPosition = p;
            }
            if (blok == null) blok = new MaterialPropertyBlock();
            Color mc = Color.Lerp(new Color(0.31f, 0.84f, 0.47f), new Color(0.92f, 0.3f, 0.3f), o);
            foreach (var r in MetreGorselleri) Boya(r, mc);
            Color gc = gorselUyanik > 0.05f ? new Color(0.9f, 0.15f, 0.15f) : new Color(0.08f, 0.08f, 0.1f);
            foreach (var r in Gozbebekleri) Boya(r, gc);
        }

        /// <summary>Uyanınca: baykuş kanat çırpar gibi sarsılır, köpek zıplar, "HUU HUU!" / "HAV HAV!" yazıları çıkar.
        /// On waking: the owl shakes as if flapping, the dog jumps, "HOO HOO!" / "WOOF WOOF!" pop up.</summary>
        void UyanmaGosterisi()
        {
            bool gosteri = gorselUyanik > 0.05f;
            float g = Mathf.Clamp01(gorselUyanik);
            if (Uyari2D && Uyari2D.activeSelf != gosteri) Uyari2D.SetActive(gosteri);
            if (Uyari3D && Uyari3D.activeSelf != gosteri) Uyari3D.SetActive(gosteri);
            float t = Time.time;
            if (Sallanan2D)
            {
                Sallanan2D.localPosition = sallanan2DYer + new Vector3(Mathf.Sin(t * 38f) * 0.12f, Mathf.Abs(Mathf.Sin(t * 9f)) * 0.35f, 0f) * g;
                Sallanan2D.localScale = sallanan2DOlcek * (1f + Mathf.Sin(t * 18f) * 0.06f * g);
            }
            if (Sallanan3D) Sallanan3D.localPosition = sallanan3DYer + Vector3.up * (Mathf.Abs(Mathf.Sin(t * 10f)) * 0.35f * g);
            if (Uyari2D && gosteri) Uyari2D.transform.localScale = Vector3.one * (1f + Mathf.Sin(t * 12f) * 0.08f);
            if (Uyari3D && gosteri) Uyari3D.transform.localScale = Vector3.one * (1f + Mathf.Sin(t * 12f) * 0.08f);
        }

        void Boya(Renderer r, Color c)
        {
            if (!r) return;
            r.GetPropertyBlock(blok);
            blok.SetColor("_BaseColor", c);
            blok.SetColor("_Color", c);
            r.SetPropertyBlock(blok);
        }
    }
}
