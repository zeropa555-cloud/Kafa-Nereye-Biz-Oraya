// ============================================================================
// Kafa Nereye Biz Oraya · KutuNet.cs
// Mekanik: BEDEN'in taşıyıp fırlatabildiği, sabitlenebilen ve plakaya oturtulabilen ağ kutusunu
//          yönetir; fiziğini sunucu yürütür.
// Neden:   Kutu hem odada hem sayfada (gölge) etkili; fiziğin tek otoriteden yürümesi senkron için
//          şart.
// ============================================================================

// BEDEN'in taşıyıp fırlatabildiği, sabitlenebilen ve plakaya oturtulabilen ağ kutusunu yönetir; fiziğini sunucu yürütür.
// Handles the networked box BEDEN can carry, throw, pin in place or lock onto plates; the server runs its physics.

using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Taşınabilir, fırlatılabilir kutu; fiziği sunucu yürütür — Carryable, throwable box; server-side physics</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class KutuNet : NetworkBehaviour
    {
        public float OlumY = -12f;

        public readonly NetworkVariable<bool> Kilitli = new NetworkVariable<bool>(false);
        /// <summary>F ile sabitlendi: kıpırdamaz, gölgesi sağlam basamak olur — Pinned with F: its shadow becomes a solid step</summary>
        public readonly NetworkVariable<bool> Sabit = new NetworkVariable<bool>(false);
        /// <summary>Şu an BEDEN'in elinde mi? (gölge önizlemesi için) — Held by BEDEN right now? Used for shadow preview</summary>
        public readonly NetworkVariable<bool> Tutuluyor = new NetworkVariable<bool>(false);
        GameObject sabitIsareti;

        public Rigidbody Rb { get; private set; }
        NetworkTransform nt;
        NetworkRigidbody nrb;
        Vector3 baslangicKonum;
        Quaternion baslangicDonus;

        void Awake()
        {
            Rb = GetComponent<Rigidbody>();
            nt = GetComponent<NetworkTransform>();
            nrb = GetComponent<NetworkRigidbody>();
            baslangicKonum = transform.position;
            baslangicDonus = transform.rotation;
        }

        public override void OnNetworkSpawn()
        {
            Sabit.OnValueChanged += (_, yeni) => IsaretGoster(yeni);
            IsaretGoster(Sabit.Value);
        }

        /// <summary>Sabit kutunun kenarlarında turkuaz çerçeve — Turquoise outline on a pinned box</summary>
        void IsaretGoster(bool goster)
        {
            if (goster && sabitIsareti == null)
            {
                sabitIsareti = new GameObject("SabitIsareti");
                sabitIsareti.transform.SetParent(transform, false);
                Material m = Kaynaklar.I != null ? Kaynaklar.I.Sabit : null;
                const float k = 0.53f, t = 0.06f;
                for (int eksen = 0; eksen < 3; eksen++)
                    for (int a = -1; a <= 1; a += 2)
                        for (int b = -1; b <= 1; b += 2)
                        {
                            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            Destroy(c.GetComponent<Collider>());
                            c.layer = gameObject.layer;
                            c.transform.SetParent(sabitIsareti.transform, false);
                            Vector3 p = eksen == 0 ? new Vector3(0, a * k, b * k) : eksen == 1 ? new Vector3(a * k, 0, b * k) : new Vector3(a * k, b * k, 0);
                            Vector3 s = eksen == 0 ? new Vector3(1.1f, t, t) : eksen == 1 ? new Vector3(t, 1.1f, t) : new Vector3(t, t, 1.1f);
                            c.transform.localPosition = p;
                            c.transform.localScale = s;
                            if (m != null) c.GetComponent<Renderer>().sharedMaterial = m;
                        }
            }
            if (sabitIsareti != null) sabitIsareti.SetActive(goster);
        }

        void Update()
        {
            if (IsSpawned && IsServer && !Kilitli.Value && transform.position.y < OlumY)
                Sifirla();
        }

        void KinematikYap(bool deger)
        {
            if (nrb != null) nrb.SetIsKinematic(deger);
            else Rb.isKinematic = deger;
        }

        void Isinla(Vector3 konum, Quaternion donus)
        {
            if (!Rb.isKinematic)
            {
                Rb.linearVelocity = Vector3.zero;
                Rb.angularVelocity = Vector3.zero;
            }
            Rb.position = konum;
            Rb.rotation = donus;
            transform.SetPositionAndRotation(konum, donus);
            if (nt != null) nt.Teleport(konum, donus, transform.localScale);
        }

        // Sunucu — Server
        public void Sifirla()
        {
            if (!IsServer) return;
            GovdeKontrol.I?.BirakEger(this);
            Kilitli.Value = false;
            Sabit.Value = false;
            Tutuluyor.Value = false;
            KinematikYap(false);
            Rb.useGravity = true;
            Rb.freezeRotation = false;
            Isinla(baslangicKonum, baslangicDonus);
        }

        /// <summary>Atölye: başlangıç yerini değiştir ve oraya koy — Workshop: move spawn point and place box there</summary>
        public void YeniBaslangic(Vector3 konum)
        {
            if (!IsServer) return;
            baslangicKonum = konum;
            baslangicDonus = Quaternion.identity;
            Sifirla();
        }

        public void Tutuldu()
        {
            if (Sabit.Value) { Sabit.Value = false; KinematikYap(false); }
            Tutuluyor.Value = true;
            Rb.useGravity = false;
            Rb.freezeRotation = true;
        }

        public void Birakildi()
        {
            if (IsServer) Tutuluyor.Value = false;
            Rb.useGravity = true;
            Rb.freezeRotation = false;
        }

        /// <summary>Mıknatıs: kutupları hep arka duvara (demir şeride, +Z) baksın — Magnet: poles always face the back wall (iron strip, +Z)</summary>
        [HideInInspector] public bool HareketeBak;
        static readonly Quaternion DuvaraBak = Quaternion.Euler(90f, 0f, 0f); // Yerel +Y (kutuplar) → +Z — Local +Y (poles) → +Z

        /// <summary>Tutulan kutuyu hedefe çeker; taşıyanın hızı da eklenir ki yürürken geride kalmasın
        /// Pulls the held box to its target; the carrier's velocity is added so it doesn't trail behind while walking</summary>
        public void HedefeCek(Vector3 hedef, Vector3 tasiyanHizi = default)
        {
            Rb.linearVelocity = Vector3.ClampMagnitude(tasiyanHizi + (hedef - Rb.position) * 16f, 25f);
            Rb.angularVelocity = Vector3.zero;
            if (HareketeBak) { Rb.MoveRotation(Quaternion.Slerp(Rb.rotation, DuvaraBak, 0.2f)); return; }
            Rb.MoveRotation(Quaternion.Slerp(Rb.rotation, Quaternion.Euler(0f, Rb.rotation.eulerAngles.y, 0f), 0.3f));
        }

        /// <summary>Olduğu yerde sabitle (havada bile): kıpırdamaz, itilemez — Pin in place, even mid-air</summary>
        public void Sabitle()
        {
            if (!IsServer) return;
            GovdeKontrol.I?.BirakEger(this);
            Rb.linearVelocity = Vector3.zero;
            Rb.angularVelocity = Vector3.zero;
            Rb.useGravity = true;
            Rb.freezeRotation = false;
            // Düz dursun: gölgesi tam kare basamak olsun — Snap rotation so the shadow is a square step
            Rb.rotation = Quaternion.Euler(0f, Mathf.Round(Rb.rotation.eulerAngles.y / 90f) * 90f, 0f);
            KinematikYap(true);
            Sabit.Value = true;
        }

        public void Firlat(Vector3 itme)
        {
            Rb.linearVelocity = Vector3.zero;
            Rb.AddForce(itme, ForceMode.Impulse);
        }

        public void Kilitle(Vector3 konum)
        {
            GovdeKontrol.I?.BirakEger(this);
            Kilitli.Value = true;
            Rb.useGravity = true;
            Rb.freezeRotation = false;
            KinematikYap(true);
            Isinla(konum, Quaternion.identity);
        }

        public void Gizle()
        {
            GovdeKontrol.I?.BirakEger(this);
            Kilitli.Value = true;
            KinematikYap(true);
            Isinla(baslangicKonum + Vector3.down * 500f, baslangicDonus);
        }
    }
}
