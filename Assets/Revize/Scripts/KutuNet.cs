using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Taşınabilir, fırlatılabilir kutu. Fiziği sunucu yürütür.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class KutuNet : NetworkBehaviour
    {
        public float OlumY = -12f;

        public readonly NetworkVariable<bool> Kilitli = new NetworkVariable<bool>(false);
        /// <summary>BEDEN kutuyu F ile olduğu yere sabitledi: kıpırdamaz, gölgesi sağlam basamak olur.</summary>
        public readonly NetworkVariable<bool> Sabit = new NetworkVariable<bool>(false);
        /// <summary>Şu an BEDEN'in elinde mi? (gölge önizlemesi için)</summary>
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

        /// <summary>Sabit kutunun kenarlarında turkuaz çerçeve.</summary>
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

        // ---------- Sunucu ----------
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

        public void HedefeCek(Vector3 hedef)
        {
            Rb.linearVelocity = Vector3.ClampMagnitude((hedef - Rb.position) * 16f, 25f);
            Rb.angularVelocity = Vector3.zero;
            Rb.MoveRotation(Quaternion.Slerp(Rb.rotation, Quaternion.Euler(0f, Rb.rotation.eulerAngles.y, 0f), 0.3f));
        }

        /// <summary>Olduğu yerde sabitle (havada bile): kıpırdamaz, itilemez.</summary>
        public void Sabitle()
        {
            if (!IsServer) return;
            GovdeKontrol.I?.BirakEger(this);
            Rb.linearVelocity = Vector3.zero;
            Rb.angularVelocity = Vector3.zero;
            Rb.useGravity = true;
            Rb.freezeRotation = false;
            // Düz dursun: gölgesi tam kare basamak olsun
            Rb.rotation = Quaternion.Euler(0f, Mathf.Round(Rb.rotation.eulerAngles.y / 90f) * 90f, 0f);
            KinematikYap(true);
            Sabit.Value = true;
        }

        public void Firlat(Vector3 itme)
        {
            Rb.linearVelocity = Vector3.zero;
            Rb.AddForce(itme, ForceMode.Impulse);
        }

        /// <summary>Plakaya oturt: kutu sabitlenir.</summary>
        public void Kilitle(Vector3 konum)
        {
            GovdeKontrol.I?.BirakEger(this);
            Kilitli.Value = true;
            Rb.useGravity = true;
            Rb.freezeRotation = false;
            KinematikYap(true);
            Isinla(konum, Quaternion.identity);
        }

        /// <summary>Hedefi vurunca kutu kaybolur.</summary>
        public void Gizle()
        {
            GovdeKontrol.I?.BirakEger(this);
            Kilitli.Value = true;
            KinematikYap(true);
            Isinla(baslangicKonum + Vector3.down * 500f, baslangicDonus);
        }
    }
}
