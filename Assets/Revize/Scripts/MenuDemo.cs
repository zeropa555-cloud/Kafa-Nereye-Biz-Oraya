// ============================================================================
// Kafa Nereye Biz Oraya · MenuDemo.cs
// Mekanik: Ana menüde bağlanmadan önce arka planda 2D defterde koşup 3D odada dolaşan kendi kendine
//          oynanışı gösterir.
// Neden:   Menüde oyunun iki boyutlu fikrini yazı okutmadan göstermek için.
// ============================================================================

// Ana menüde bağlanmadan önce arka planda 2D defterde koşup 3D odada dolaşan kendi kendine oynanışı gösterir.
// Plays a self-running background demo in the main menu, running on the 2D notebook then walking the 3D room, until a connection starts.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class MenuDemo : MonoBehaviour
    {
        public static bool Uc3D { get; private set; }
        /// <summary>Son 2D↔3D geçişinin zamanı (kamera geçiş efekti için) — Time of last 2D↔3D switch (for camera transition)</summary>
        public static float GecisZamani { get; private set; } = -10f;

        [Header("2D")]
        public float Hiz = 3.6f;
        public float SolUc = 2.5f;
        public float SagUc = 15f;
        public float BasamakSol = 10f, BasamakSag = 12f;
        public float Sure2D = 9f;

        [Header("3D")]
        public float Hiz3D = 3.2f;
        public float Sure3D = 11f;
        public Vector3[] Noktalar3D =
        {
            new Vector3(3.5f, 0f, 46.5f), new Vector3(14f, 0f, 48f), new Vector3(20f, 0f, 54f),
            new Vector3(15f, 0f, 57.5f), new Vector3(3.5f, 0f, 56f)
        };

        int yon = 1;
        float bekleBitis, sonZipla, asamaBasi;
        int pingSirasi, nokta;
        float dikeyHiz3D, yaw3D = 90f;
        bool menudeydi;
        bool ilkKare = true;
        GameObject menuKarakter;
        readonly RaycastHit2D[] temas = new RaycastHit2D[4];
        static readonly Vector2 Baslangic2D = new Vector2(2f, 1.2f);

        static bool Menude => NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening;

        void Start()
        {
            asamaBasi = Time.time;
            var gk = GovdeKontrol.I;
            if (gk != null && gk.Gorsel3D != null)
            {
                var t = gk.Gorsel3D.transform.Find("MenuKarakter");
                if (t != null) menuKarakter = t.gameObject;
            }
        }

        void Update()
        {
            if (Intro.Aktif) return;
            // 3D yürüyüş her karede: akıcı görünsün, animasyon hızı doğru okunsun — 3D walk every frame for smoothness and correct anim speed
            if (Menude && Uc3D && GovdeKontrol.I != null) Oyna3D(GovdeKontrol.I);

            bool menude = Menude;
            if (menude) menudeydi = true;
            else if (menudeydi)
            {
                menudeydi = false;
                if (Uc3D) GeriDon2D(GovdeKontrol.I);
                Uc3D = false;
                // Oyunda iki karakter de görünür: 3D model açık kalsın — Both characters visible in game: keep 3D model on
                if (menuKarakter) menuKarakter.SetActive(true);
            }
        }

        void FixedUpdate()
        {
            if (Intro.Aktif) return;
            if (!Menude) return;
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Rb2 == null) return;

            // Menü açılınca 3D odayla başla (ana fikir hemen görünsün) — Start in 3D room so the core idea shows at once
            if (ilkKare && gk.Cc != null)
            {
                ilkKare = false;
                Gec3D(gk, false);
            }

            float gecen = Time.time - asamaBasi;
            if (!Uc3D && gecen > Sure2D && Yerde(gk.Rb2) && Time.time >= bekleBitis) Gec3D(gk);
            else if (Uc3D && gecen > Sure3D) GeriDon2D(gk);

            if (!Uc3D) Oyna2D(gk.Rb2);
        }

        // 2D demo — 2D demo
        bool Yerde(Rigidbody2D rb) => rb.linearVelocity.y < 0.1f && rb.Cast(Vector2.down, temas, 0.08f) > 0;

        void Oyna2D(Rigidbody2D rb)
        {
            if (!rb.simulated) rb.simulated = true;
            // Bağlantı yokken ağ bileşeni gövdeyi kinematik bırakır; yer çekimi için Dynamic yap — Net component leaves body kinematic offline; force Dynamic
            if (rb.bodyType != RigidbodyType2D.Dynamic) rb.bodyType = RigidbodyType2D.Dynamic;

            // Düştüyse ya da takıldıysa başa koy — Reset if fallen or stuck
            if (rb.position.y < -6f || rb.position.y > 14f || rb.position.x < -3f || rb.position.x > 30f)
            {
                rb.position = Baslangic2D;
                rb.linearVelocity = Vector2.zero;
                yon = 1;
                return;
            }

            Vector2 v = rb.linearVelocity;
            float x = rb.position.x;
            bool yerde = Yerde(rb);

            if (Time.time < bekleBitis)
            {
                v.x = 0f;
                rb.linearVelocity = v;
                return;
            }
            if (yerde && ((yon > 0 && x >= SagUc) || (yon < 0 && x <= SolUc)))
            {
                Rol rol = pingSirasi++ % 2 == 0 ? Rol.Kafa : Rol.Beden;
                PingIsareti.Olustur((Vector3)rb.position + new Vector3(yon * 1.4f, 1.6f, 0f), rol, false);
                yon = -yon;
                bekleBitis = Time.time + 1.4f;
                rb.linearVelocity = new Vector2(0f, v.y);
                return;
            }

            v.x = yon * Hiz;

            // Basamağa yaklaşınca zıpla, sadece yerdeyken — Jump near the step, only when grounded
            bool zipla = yon > 0
                ? x > BasamakSol - 1.5f && x < BasamakSol - 0.8f
                : x < BasamakSag + 1.5f && x > BasamakSag + 0.8f;
            if (zipla && yerde && Time.time - sonZipla > 0.6f)
            {
                v.y = Ayar.Zipla2D;
                sonZipla = Time.time;
            }

            rb.linearVelocity = v;
        }

        // 3D demo — 3D demo
        void Gec3D(GovdeKontrol gk, bool sesli = true)
        {
            if (gk.Cc == null) return;
            Uc3D = true;
            asamaBasi = Time.time;
            GecisZamani = Time.time;
            gk.Rb2.linearVelocity = Vector2.zero;
            gk.Rb2.simulated = false;
            if (gk.Gorsel2D) gk.Gorsel2D.SetActive(false);
            if (menuKarakter) menuKarakter.SetActive(true);

            gk.Cc.enabled = false;
            gk.Cc.transform.SetPositionAndRotation(new Vector3(3f, 1.1f, 50f), Quaternion.Euler(0f, 90f, 0f));
            gk.Cc.enabled = true;
            yaw3D = 90f;
            dikeyHiz3D = 0f;
            nokta = 0;
            if (sesli) SesYonetici.Cal(Ses.Boyut, 1.1f);
        }

        void GeriDon2D(GovdeKontrol gk)
        {
            Uc3D = false;
            asamaBasi = Time.time;
            GecisZamani = Time.time;
            if (gk == null) return;
            if (menuKarakter) menuKarakter.SetActive(false);
            if (gk.Gorsel2D) gk.Gorsel2D.SetActive(true);
            if (gk.Rb2) gk.Rb2.simulated = true;
            if (Menude) SesYonetici.Cal(Ses.Boyut, 0.9f);
        }

        void Oyna3D(GovdeKontrol gk)
        {
            var cc = gk.Cc;
            if (cc == null || !cc.enabled) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector3 p = cc.transform.position;
            Vector3 hedef = Noktalar3D[nokta % Noktalar3D.Length];
            Vector3 fark = hedef - p;
            fark.y = 0f;
            if (fark.magnitude < 0.6f)
            {
                nokta++;
                if (cc.isGrounded && nokta % 3 == 0) dikeyHiz3D = Ayar.Zipla3D;
            }

            float hedefYaw = Mathf.Atan2(fark.x, fark.z) * Mathf.Rad2Deg;
            yaw3D = Mathf.MoveTowardsAngle(yaw3D, hedefYaw, 220f * dt);
            cc.transform.rotation = Quaternion.Euler(0f, yaw3D, 0f);
            float hizCarpan = Mathf.Clamp01(1f - Mathf.Abs(Mathf.DeltaAngle(yaw3D, hedefYaw)) / 90f);

            if (cc.isGrounded && dikeyHiz3D < 0f) dikeyHiz3D = -2f;
            dikeyHiz3D += Physics.gravity.y * dt;
            Vector3 hareket = cc.transform.forward * (Hiz3D * hizCarpan) + Vector3.up * dikeyHiz3D;
            cc.Move(hareket * dt);

            if (cc.transform.position.y < -5f) Gec3DBas(cc);
        }

        void Gec3DBas(CharacterController cc)
        {
            cc.enabled = false;
            cc.transform.position = new Vector3(3f, 1.1f, 50f);
            cc.enabled = true;
            dikeyHiz3D = 0f;
        }
    }
}
