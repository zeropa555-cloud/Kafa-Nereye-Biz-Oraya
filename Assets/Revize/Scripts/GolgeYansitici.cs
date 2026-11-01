using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Odadaki kutunun gölgesini defter sayfasına düşürür: kutu odanın ışıklı şeridindeyse
    /// sayfada aynı x/y konumunda, kutunun boyunda bir platform belirir. Kutu taşınırsa gölge de taşınır.
    /// Kutu elde ama şeridin dışındaysa sayfada kesik çizgili bir önizleme görünür ("ışığa koyarsan burada olur").
    /// Her bilgisayar kendi kopyasını kutunun ağdan gelen konumuna göre günceller.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class GolgeYansitici : MonoBehaviour
    {
        public Bolum Bolum;
        /// <summary>Gölgenin üst yüzeyi kutudan biraz geniş: kenardan kayıp düşmesin.</summary>
        public float EkGenislik = 0.35f;

        BoxCollider kutuCol;
        KutuNet kutu;
        GameObject golge, onizleme;
        Rigidbody2D rb2;
        BoxCollider2D col2;
        GolgePlatform platform;
        Transform gorsel;
        Transform[] onizlemeKenar;
        float sonAktifOlma = -10f, sonPasif = -10f;
        bool oncekiAktif;
        float gorselYukseklik = 1f;

        void Start()
        {
            kutuCol = GetComponent<BoxCollider>();
            kutu = GetComponent<KutuNet>();

            golge = new GameObject(name + "_Golge");
            golge.layer = Katman.D2;
            rb2 = golge.AddComponent<Rigidbody2D>();
            rb2.bodyType = RigidbodyType2D.Kinematic;
            rb2.interpolation = RigidbodyInterpolation2D.Interpolate;
            col2 = golge.AddComponent<BoxCollider2D>();
            // Tek yönlü platform: gölgeye sadece üstten basılır. Yandan ya da alttan çarpışma yok,
            // bu yüzden hareket eden gölge KAFA'yı asla itemez (duvardan geçiremez).
            col2.usedByEffector = true;
            var efektor = golge.AddComponent<PlatformEffector2D>();
            efektor.useOneWay = true;
            efektor.surfaceArc = 150f;
            efektor.useSideFriction = false;
            efektor.useSideBounce = false;
            platform = golge.AddComponent<GolgePlatform>();

            var kup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(kup.GetComponent<Collider>());
            kup.name = "Gorsel";
            kup.layer = Katman.D2;
            kup.transform.SetParent(golge.transform, false);
            var r = kup.GetComponent<Renderer>();
            if (Kaynaklar.I != null && Kaynaklar.I.Golge != null) r.sharedMaterial = Kaynaklar.I.Golge;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            gorsel = kup.transform;

            OnizlemeKur();
            golge.SetActive(false);
            Guncelle(true);
        }

        /// <summary>Kesik çizgili çerçeve: 4 kenar × 3 parça.</summary>
        void OnizlemeKur()
        {
            onizleme = new GameObject(name + "_Onizleme");
            onizleme.layer = Katman.D2;
            Material m = Kaynaklar.I != null ? Kaynaklar.I.Onizleme : null;
            onizlemeKenar = new Transform[12];
            for (int i = 0; i < 12; i++)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(c.GetComponent<Collider>());
                c.layer = Katman.D2;
                c.transform.SetParent(onizleme.transform, false);
                var rr = c.GetComponent<Renderer>();
                if (m != null) rr.sharedMaterial = m;
                rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                onizlemeKenar[i] = c.transform;
            }
            onizleme.SetActive(false);
        }

        void OnizlemeYerlestir(Vector2 merkez, Vector2 boyut)
        {
            onizleme.transform.position = new Vector3(merkez.x, merkez.y, -0.6f);
            const float k = 0.07f;
            int i = 0;
            for (int kenar = 0; kenar < 4; kenar++)
            {
                bool yatay = kenar < 2;
                float uzun = yatay ? boyut.x : boyut.y;
                float parca = uzun / 5f; // 3 çizgi, 2 boşluk
                for (int p = 0; p < 3; p++)
                {
                    float ofset = -uzun / 2f + parca * (p * 2 + 0.5f);
                    Vector3 konum = yatay
                        ? new Vector3(ofset, kenar == 0 ? boyut.y / 2f : -boyut.y / 2f, 0f)
                        : new Vector3(kenar == 2 ? boyut.x / 2f : -boyut.x / 2f, ofset, 0f);
                    onizlemeKenar[i].localPosition = konum;
                    onizlemeKenar[i].localScale = yatay ? new Vector3(parca, k, k) : new Vector3(k, parca, k);
                    i++;
                }
            }
        }

        void OnDestroy()
        {
            if (golge) Destroy(golge);
            if (onizleme) Destroy(onizleme);
        }

        void FixedUpdate() { Guncelle(false); }

        void Update()
        {
            // Gölge yeni belirdiyse kısa bir "pof" büyümesi
            if (golge != null && golge.activeSelf && gorsel != null)
            {
                float t = Time.time - sonAktifOlma;
                float pof = t < 0.35f ? 1f + 0.35f * (1f - t / 0.35f) : 1f;
                gorsel.localScale = new Vector3((col2.size.x - EkGenislik) * pof, gorselYukseklik * pof, 0.5f);
            }
        }

        void Guncelle(bool ani)
        {
            if (golge == null) return;
            Bounds b = kutuCol.bounds;
            float z = b.center.z;
            bool gorunur = gameObject.activeInHierarchy && b.center.y > -20f && Bolum != null;
            bool seritte = gorunur && z >= Bolum.GolgeZMin && z <= Bolum.GolgeZMax;

            Vector2 hedef = new Vector2(b.center.x, b.center.y);
            Vector2 boyut = new Vector2(b.size.x, b.size.y) * 0.98f;

            // Önizleme: kutu elde ama ışığın dışında
            bool onizle = gorunur && !seritte && kutu != null && kutu.Tutuluyor.Value;
            if (onizleme.activeSelf != onizle) onizleme.SetActive(onizle);
            if (onizle) OnizlemeYerlestir(hedef, boyut);

            if (golge.activeSelf != seritte) golge.SetActive(seritte);
            if (seritte && !oncekiAktif) GolgeBelirdi();
            if (!seritte && oncekiAktif) sonPasif = Time.time;
            oncekiAktif = seritte;
            if (!seritte) { platform.Hiz = Vector2.zero; return; }

            // Çarpışma sadece gölgenin üst yüzünde ince bir tabaka: Kafa zıplarken gölgenin
            // içinden yükselse bile içinde "takılı" kalmaz, inince üst yüze basar (tek yönlü platform)
            gorselYukseklik = boyut.y;
            const float kalinlik = 0.25f;
            col2.size = new Vector2(boyut.x + EkGenislik, kalinlik);
            col2.offset = new Vector2(0f, boyut.y / 2f - kalinlik / 2f);
            Vector2 hiz = ani ? Vector2.zero : (hedef - rb2.position) / Time.fixedDeltaTime;
            platform.Hiz = hiz.sqrMagnitude > 400f ? Vector2.zero : hiz; // ışınlanma
            if (ani || hiz.sqrMagnitude > 400f) { rb2.position = hedef; golge.transform.position = hedef; }
            else rb2.MovePosition(hedef);
        }

        void GolgeBelirdi()
        {
            // Aynı kutu şeride girip çıkıp duruyorsa her seferinde bağırmasın
            bool yeni = Time.time - sonPasif > 1.5f;
            sonAktifOlma = Time.time;
            if (!yeni || OyunDurumu.I == null || !OyunDurumu.I.OyunAktif) return;
            SesYonetici.Cal(Ses.Plaka, 1.5f);
            if (Arayuz.I != null)
                Arayuz.I.Bildir(Rol.Kafa, "BEDEN sana gölge basamağı yaptı!", Rol.Beden, "Gölgen sayfaya düştü! KAFA artık üstüne basabilir.");
        }
    }
}
