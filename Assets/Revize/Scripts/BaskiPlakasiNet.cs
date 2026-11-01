using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Kutu üstüne gelince oturur ve bölümün kilidini açar.</summary>
    public class BaskiPlakasiNet : MonoBehaviour
    {
        public Bolum Bolum;
        public float Yukseklik = 0.55f;

        void OnTriggerEnter(Collider c)
        {
            if (!Sunucu.Mi || Bolum == null || Bolum.Acik.Value) return;
            if (c.attachedRigidbody == null) return;
            KutuNet k = c.attachedRigidbody.GetComponent<KutuNet>();
            if (k == null || k.Kilitli.Value) return;

            k.Kilitle(transform.position + Vector3.up * Yukseklik);
            SesYonetici.Herkese(Ses.Plaka);
            Bolum.Ac();
        }
    }
}
