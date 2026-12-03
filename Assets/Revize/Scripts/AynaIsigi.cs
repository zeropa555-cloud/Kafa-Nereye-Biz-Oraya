// ============================================================================
// Kafa Nereye Biz Oraya · AynaIsigi.cs
// Mekanik: Ayna bölümünde (6. bölüm) fenerin ışığını aynadan sayfaya yansıtır ve ışığın düştüğü
//          yerde KAFA için kayan bir ışık köprüsü oluşturur.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Ayna bölümünde (6. bölüm) fenerin ışığını aynadan sayfaya yansıtır ve ışığın düştüğü yerde KAFA için kayan bir ışık köprüsü oluşturur.
// In the Mirror level (level 6) it reflects the lantern beam off the mirror onto the page and creates a moving light bridge for KAFA.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Açı Bolum.AynaAci ağ değişkeninde: iki bilgisayar aynı ışığı görür — Angle is a network variable so both machines match</summary>
    public class AynaIsigi : MonoBehaviour
    {
        public Bolum Bolum;
        public Transform Kaynak;
        public Transform Ayna;            // dönen ayna; merkezi ışığın çarptığı nokta — rotating mirror, centre is the hit point
        public Material Malzeme;          // ışıksız ışık malzemesi; sahne kurucu atar — unlit beam material, set by scene builder
        public float DuvarZ = 59.95f;     // ışığın düştüğü arka duvar (sayfa) — back wall (page) z
        public float KopruY = 0f;         // köprünün üst yüzü, zeminle aynı hizada — bridge top, level with the floor
        public float KopruGenislik = 3f;
        public float DonmeHizi = 12f;     // derece/sn: köprü yumuşak kaysın, KAFA düşmesin — deg/s, slow so KAFA doesn't fall

        public static AynaIsigi Bul(Collider c) => c != null ? c.GetComponentInParent<AynaIsigi>() : null;

        float aci;
        bool hazir;
        LineRenderer isin;
        Transform leke;
        GameObject kopru;
        Rigidbody2D rb2;
        GolgePlatform platform;

        void Start()
        {
            aci = Bolum != null ? Bolum.AynaBaslangic : 0f;

            isin = gameObject.AddComponent<LineRenderer>();
            isin.positionCount = 3;
            isin.startWidth = isin.endWidth = 0.12f;
            isin.numCapVertices = 4;
            isin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            isin.receiveShadows = false;
            var malz = Malzeme;
            if (malz == null)
            {
                malz = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
                if (malz.HasProperty("_BaseColor")) malz.SetColor("_BaseColor", new Color(1f, 0.92f, 0.55f));
            }
            isin.sharedMaterial = malz;

            var l = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(l.GetComponent<Collider>());
            l.name = "IsikLekesi";
            l.layer = Katman.D3;
            l.transform.SetParent(transform, false);
            l.transform.localScale = new Vector3(KopruGenislik, 0.9f, 1f);
            l.GetComponent<Renderer>().sharedMaterial = malz;
            leke = l.transform;

            // Işık köprüsü: tek yönlü platform, üstündekini taşır — Light bridge: one-way platform that carries riders
            kopru = new GameObject("IsikKoprusu");
            kopru.layer = Katman.D2;
            rb2 = kopru.AddComponent<Rigidbody2D>();
            rb2.bodyType = RigidbodyType2D.Kinematic;
            rb2.interpolation = RigidbodyInterpolation2D.Interpolate;
            var col = kopru.AddComponent<BoxCollider2D>();
            col.size = new Vector2(KopruGenislik, 0.25f);
            col.offset = new Vector2(0f, -0.125f);
            col.usedByEffector = true;
            var ef = kopru.AddComponent<PlatformEffector2D>();
            ef.useOneWay = true;
            ef.surfaceArc = 150f;
            ef.useSideFriction = false;
            ef.useSideBounce = false;
            platform = kopru.AddComponent<GolgePlatform>();
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.name = "Gorsel";
            g.layer = Katman.D2;
            g.transform.SetParent(kopru.transform, false);
            g.transform.localPosition = new Vector3(0f, -0.2f, 0f);
            g.transform.localScale = new Vector3(KopruGenislik, 0.4f, 1.2f);
            var r = g.GetComponent<Renderer>();
            r.sharedMaterial = malz;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            hazir = true;
            Guncelle(true);
        }

        void OnDestroy() { if (kopru) Destroy(kopru); }
        // Atölyede ayna kaldırılınca köprü de kaybolsun — Hide bridge when the mirror is removed in the workshop
        void OnDisable() { if (kopru) kopru.SetActive(false); }
        void OnEnable() { if (kopru) { kopru.SetActive(true); Guncelle(true); } }

        void FixedUpdate()
        {
            if (!hazir || Bolum == null) return;
            float hedef = Bolum.IsSpawned ? Bolum.AynaAci.Value : Bolum.AynaBaslangic;
            // Bölüm baştan alındıysa ışık yavaş dönmesin, hemen başa gelsin — Snap back instantly on level restart
            bool basa = Mathf.Approximately(hedef, Bolum.AynaBaslangic) && Mathf.Abs(hedef - aci) > 20f;
            aci = basa ? hedef : Mathf.MoveTowards(aci, hedef, DonmeHizi * Time.fixedDeltaTime);
            Guncelle(basa);
        }

        /// <summary>Işın açısına göre (0 = düz duvara) ayna, ışın, leke ve köprüyü yerleştirir — Places mirror, beam, spot, bridge by angle</summary>
        void Guncelle(bool ani)
        {
            Vector3 L = Kaynak.position, M = Ayna.position;
            Vector3 gelen = M - L; gelen.y = 0f; gelen.Normalize();
            Vector3 giden = new Vector3(Mathf.Sin(aci * Mathf.Deg2Rad), 0f, Mathf.Cos(aci * Mathf.Deg2Rad));
            Vector3 normal = (giden - gelen).normalized; // ayna yüzü gelenle gidenin tam ortasına bakar — mirror normal bisects in/out rays
            if (normal.sqrMagnitude > 1e-4f) Ayna.rotation = Quaternion.LookRotation(normal, Vector3.up);

            float t = (DuvarZ - M.z) / Mathf.Max(0.05f, giden.z);
            Vector3 P = M + giden * t;
            isin.SetPosition(0, L);
            isin.SetPosition(1, M);
            isin.SetPosition(2, P);
            leke.position = new Vector3(P.x, P.y, DuvarZ - 0.02f);
            leke.rotation = Quaternion.LookRotation(Vector3.forward);

            Vector2 kh = new Vector2(P.x, KopruY);
            Vector2 hiz = ani ? Vector2.zero : (kh - rb2.position) / Time.fixedDeltaTime;
            platform.Hiz = hiz.sqrMagnitude > 400f ? Vector2.zero : hiz;
            if (ani || hiz.sqrMagnitude > 400f) { rb2.position = kh; kopru.transform.position = kh; }
            else rb2.MovePosition(kh);
        }

        /// <summary>Tıklanan nokta aynanın sağındaysa +1, solundaysa -1 (BEDEN'in bakışına göre) — +1 right, -1 left of the mirror</summary>
        public int Yon(Vector3 nokta, Vector3 bakan)
        {
            Vector3 sag = Vector3.Cross(Vector3.up, bakan); sag.y = 0f;
            return Vector3.Dot(nokta - Ayna.position, sag) >= 0f ? 1 : -1;
        }
    }
}
