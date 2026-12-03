// ============================================================================
// Kafa Nereye Biz Oraya · SapanAlani.cs
// Mekanik: Sapan (#37): BEDEN odadaki dev sapanın lastiğini sol tık basılı tutarak gerer, bırakınca
//          atar; KAFA sayfadaki sapanın önündeyse o kadar uzağa fırlatılır.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Sapan (#37): BEDEN odadaki dev sapanın lastiğini sol tık basılı tutarak gerer, bırakınca atar; KAFA sayfadaki sapanın önündeyse o kadar uzağa fırlatılır.
// Slingshot (#37): BEDEN holds left click to pull the giant room slingshot and lets go to fire; if KAFA stands at a page slingshot, KAFA is launched that far.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class SapanAlani : MonoBehaviour
    {
        [System.Serializable]
        public class Rampa
        {
            public float X0, X1, YMax;             // KAFA bu dikdörtgendeyse fırlatılır — KAFA is launched when inside this rectangle
        }

        public Bolum Bolum;
        public Rampa[] Rampalar = new Rampa[0];
        public float MinHiz = 9f, MaxHiz = 23f;    // Gerginliğe göre fırlatma hızı (m/sn) — Launch speed by tension
        public float Aci = 50f;                    // Fırlatma açısı (derece, sağa) — Launch angle (degrees, rightward)
        public float GermeSuresi = 2f;             // Tam gerilme süresi — Time to full tension
        public float Menzil = 3.5f;
        [Header("Oda (3D)")]
        public Transform Kese;                     // Lastiğin ortasındaki deri kese — Leather pouch
        public Transform UcSol, UcSag;             // Çatal uçları — Fork tips
        public Transform LastikSol, LastikSag;     // Uçtan keseye uzanan lastikler — Bands from tips to pouch
        public Transform Merkez;
        public Vector3 KeseDinlenme;               // Kesenin boştaki yerel konumu — Pouch rest local position
        public float CekmeMesafesi = 0.55f;        // Tam gerilmede kesenin geri çekilmesi (yerel +Z, modelin ölçeğiyle büyür) — Pouch pull-back at full tension (local +Z, scales with the model)

        static readonly List<SapanAlani> hepsi = new List<SapanAlani>();
        float gorunenGerginlik, geriTepme;
        bool oncekiGeriliyor;
        readonly List<Transform> noktalar = new List<Transform>();

        public static SapanAlani Bul(Bolum b) => b != null && b.GetComponent<SapanAlani>() is SapanAlani a && a.enabled ? a : null;   // Atölyede kullanılmayan parça kapalı durur — unused workshop parts stay disabled

        public float Gerginlik => Bolum != null && Bolum.IsSpawned ? Bolum.SapanGerginlik.Value : 0f;
        public bool Geriliyor => Bolum != null && Bolum.IsSpawned && Bolum.SapanGeriliyor.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            // KAFA'nın sayfasında tahmini uçuş yolu (noktalar) — Predicted flight path dots on KAFA's page
            for (int i = 0; i < 16; i++)
            {
                var d = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(d.GetComponent<Collider>());
                d.layer = Katman.D2;
                d.name = "SapanYolu_" + i;
                d.transform.SetParent(transform, false);
                d.transform.localScale = Vector3.one * 0.22f;
                var r = d.GetComponent<Renderer>();
                if (Kaynaklar.I != null && Kaynaklar.I.Kalem != null) r.sharedMaterial = Kaynaklar.I.Kalem;
                var blok = new MaterialPropertyBlock();
                Color c = new Color32(232, 120, 60, 255);
                blok.SetColor("_BaseColor", c); blok.SetColor("_Color", c);
                r.SetPropertyBlock(blok);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                d.SetActive(false);
                noktalar.Add(d.transform);
            }
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN sapana bastı: germeye başla (tek basış modunda ikinci basış atar) — BEDEN pressed: start pulling (one-press mode: second press fires)</summary>
        public void Ger(bool tekBasis)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (tekBasis && Bolum.SapanGeriliyor.Value) { At(); return; }
            Bolum.SapanGeriliyor.Value = true;
        }

        /// <summary>Lastiği bırak: KAFA rampadaysa gerginliğe göre fırlat — Let go: launch KAFA by tension if on a ramp</summary>
        public void At()
        {
            if (Bolum == null || !Bolum.IsServer || !Bolum.SapanGeriliyor.Value) return;
            float t = Bolum.SapanGerginlik.Value;
            Bolum.SapanGeriliyor.Value = false;
            Bolum.SapanGerginlik.Value = 0f;
            SesYonetici.Herkese(Ses.Firlat);
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Rb2 == null || t < 0.05f || !RampadaMi(gk.Rb2.position)) return;
            gk.Firlat(Hiz(t));
        }

        public static void HepsiniBirak()
        {
            foreach (var s in hepsi) if (s != null) s.At();
        }

        Vector2 Hiz(float t)
        {
            float s = Mathf.Lerp(MinHiz, MaxHiz, Mathf.Clamp01(t));
            float a = Aci * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s;
        }

        bool RampadaMi(Vector2 p)
        {
            foreach (var r in Rampalar)
                if (r != null && p.x >= r.X0 && p.x <= r.X1 && p.y < r.YMax) return true;
            return false;
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın sapan — Fallback: slingshot horizontally near the chest point</summary>
        public static SapanAlani Yakindaki(Vector3 goz, float menzil)
        {
            SapanAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var s in hepsi)
            {
                if (s == null || s.Merkez == null || !s.isActiveAndEnabled) continue;
                Vector3 f = s.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 1.2f;
                if (d <= menzil && d < enYakin) { enYakin = d; en = s; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Sunucu.Mi) return;
            if (!Bolum.SapanGeriliyor.Value) return;
            if (!Aktif) { Bolum.SapanGeriliyor.Value = false; Bolum.SapanGerginlik.Value = 0f; return; }
            if (BedenUzak()) { At(); return; }
            float yeni = Mathf.MoveTowards(Bolum.SapanGerginlik.Value, 1f, Time.fixedDeltaTime / Mathf.Max(0.2f, GermeSuresi));
            if (!Mathf.Approximately(yeni, Bolum.SapanGerginlik.Value)) Bolum.SapanGerginlik.Value = yeni;
        }

        bool BedenUzak()
        {
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Cc == null || Merkez == null) return false;
            Vector3 f = Merkez.position - gk.Cc.transform.position; f.y = 0f;
            return f.magnitude - 1.2f > Menzil;
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            bool ger = Geriliyor;
            // Bırakınca kese geri fırlar ve biraz sallanır — On release the pouch snaps back and wobbles
            if (oncekiGeriliyor && !ger) geriTepme = gorunenGerginlik;
            gorunenGerginlik = ger ? Mathf.MoveTowards(gorunenGerginlik, Gerginlik, 4f * Time.deltaTime) : Mathf.MoveTowards(gorunenGerginlik, 0f, 12f * Time.deltaTime);
            geriTepme = Mathf.MoveTowards(geriTepme, 0f, 2f * Time.deltaTime);
            float sallanma = geriTepme > 0f ? -Mathf.Sin(Time.time * 40f) * geriTepme * 0.25f : 0f;

            // Kese geriye ve biraz aşağı çekilir; sınırı aşmaz — Pouch pulls back and slightly down, never past the limit
            float cek = Mathf.Clamp01(gorunenGerginlik) * CekmeMesafesi + sallanma;
            if (Kese) Kese.localPosition = KeseDinlenme + new Vector3(0f, -0.3f * Mathf.Clamp01(gorunenGerginlik) * CekmeMesafesi, cek);
            Lastik(LastikSol, UcSol);
            Lastik(LastikSag, UcSag);

            // Germe sırasında KAFA rampadaysa uçuş yolu gösterilir — While pulling, show the flight path if KAFA is on a ramp
            var gk = GovdeKontrol.I;
            bool goster = ger && Aktif && gk != null && gk.Rb2 != null && RampadaMi(gk.Rb2.position);
            if (goster)
            {
                Vector2 p0 = gk.Rb2.position, v = Hiz(Gerginlik);
                float g = Physics2D.gravity.y * 2.5f;
                for (int i = 0; i < noktalar.Count; i++)
                {
                    float t = (i + 1) * 0.09f;
                    noktalar[i].position = new Vector3(p0.x + v.x * t, p0.y + v.y * t + 0.5f * g * t * t, -0.3f);
                    if (!noktalar[i].gameObject.activeSelf) noktalar[i].gameObject.SetActive(true);
                }
            }
            else foreach (var n in noktalar) if (n.gameObject.activeSelf) n.gameObject.SetActive(false);

            if (ger != oncekiGeriliyor && Aktif)
                SesIsareti.Goster(ger ? "Sapan geriliyor" : "Sapan atıldı", new Color32(232, 120, 60, 255));
            oncekiGeriliyor = ger;
        }

        void Lastik(Transform lastik, Transform uc)
        {
            if (lastik == null || uc == null || Kese == null) return;
            // Lastik kesenin uca bakan yanına bağlanır (çaprazlanmasın) — The band ties to the pouch side facing its tip (so they never cross)
            float yan = Mathf.Sign(Kese.InverseTransformPoint(uc.position).x);
            Vector3 a = uc.position, b = Kese.TransformPoint(new Vector3(0.3f * yan, 0f, 0f));
            Vector3 d = b - a;
            lastik.position = (a + b) * 0.5f;
            lastik.rotation = Quaternion.FromToRotation(Vector3.up, d.sqrMagnitude > 1e-6f ? d : Vector3.up);
            var s = lastik.localScale;
            lastik.localScale = new Vector3(s.x, d.magnitude * 0.5f, s.z); // Silindir 2 birim boyunda — Cylinder is 2 units tall
        }

        public string DurumYazisi()
        {
            if (Geriliyor) return "<color=#E8783C>Sapan geriliyor: %" + Mathf.RoundToInt(Gerginlik * 100f) + "</color>  ·  bırak: at";
            return Erisim.TekBasisFirlat ? "Sapan  ·  sol tık: germeye başla, tekrar: at" : "Sapan  ·  sol tık basılı tut: ger, bırak: at";
        }

        public string KafaYazisi()
        {
            if (Geriliyor) return "Sapan geriliyor: %" + Mathf.RoundToInt(Gerginlik * 100f) + "  ·  noktalar nereye düşeceğini gösterir";
            return "Sapanın önünde dur, BEDEN gersin";
        }
    }
}
