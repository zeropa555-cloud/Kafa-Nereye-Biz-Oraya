// Fırlatılan kutu hedefe isabet edince bölümün kilidini açar.
// Unlocks the level when a thrown box hits the target.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class HedefNet : MonoBehaviour
    {
        public Bolum Bolum;

        void OnTriggerEnter(Collider c)
        {
            if (!Sunucu.Mi || Bolum == null || Bolum.Acik.Value) return;
            if (c.attachedRigidbody == null) return;
            KutuNet k = c.attachedRigidbody.GetComponent<KutuNet>();
            if (k == null || k.Kilitli.Value) return;

            k.Gizle();
            SesYonetici.Herkese(Ses.HedefVuruldu);
            Bolum.Ac();
        }
    }
}
