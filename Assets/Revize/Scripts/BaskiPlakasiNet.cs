// ============================================================================
// Kafa Nereye Biz Oraya · BaskiPlakasiNet.cs
// Mekanik: Baskı plakası: üstüne kutu gelince kutuyu oturtur ve bölümün kilidini açar (sadece
//          sunucu).
// Neden:   Klasik plaka bulmacasını iki boyutlu yapıya bağlamak için.
// ============================================================================

// Baskı plakası: üstüne kutu gelince kutuyu oturtur ve bölümün kilidini açar (sadece sunucu).
// Pressure plate: locks a box onto itself and unlocks the level (server only).

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Kutu üstüne gelince oturur ve bölümü açar — Seats the box on contact and unlocks the level</summary>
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
