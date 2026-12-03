// ============================================================================
// Kafa Nereye Biz Oraya · HedefNet.cs
// Mekanik: Fırlatılan kutu hedefe isabet edince bölümün kilidini açar.
// Neden:   BEDEN'e nişan becerisi gerektiren bir görev vermek için.
// ============================================================================

// Fırlatılan kutu hedefe isabet edince bölümün kilidini açar.
// Unlocks the level when a thrown box hits the target.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class HedefNet : MonoBehaviour
    {
        public Bolum Bolum;
        /// <summary>Kutu kaybolmasın, hedefe yapışsın (cırt cırtlı top) — the box sticks to the target instead of vanishing (velcro ball)</summary>
        public bool Yapistir;
        /// <summary>Yapışma yüzeyi: konumu hedefin ön yüzünün ortası, ileri yönü odaya bakar — the sticking surface: front-face centre, forward faces the room</summary>
        public Transform YapismaYuzeyi;
        public float YapismaYaricap = 0.6f;   // Topun merkezi hedefin bu kadar içinde kalır — the ball's centre stays within this radius of the target centre
        public float TopYaricap = 0.35f;      // Yüzeyden uzaklık (cırt cırt biraz gömülür) — distance from the surface (velcro sinks in a little)

        void OnTriggerEnter(Collider c)
        {
            if (!Sunucu.Mi || Bolum == null || Bolum.Acik.Value) return;
            if (c.attachedRigidbody == null) return;
            KutuNet k = c.attachedRigidbody.GetComponent<KutuNet>();
            if (k == null || k.Kilitli.Value) return;

            if (Yapistir && YapismaYuzeyi != null)
            {
                // Çarptığı yere yapışır: yüzey düzlemine izdüşür, hedefin içinde tut — sticks where it hit: project onto the surface plane, keep it on the target
                Vector3 yerel = YapismaYuzeyi.InverseTransformPoint(k.transform.position);
                Vector2 d = Vector2.ClampMagnitude(new Vector2(yerel.x, yerel.y), YapismaYaricap);
                k.Kilitle(YapismaYuzeyi.TransformPoint(new Vector3(d.x, d.y, 0f)) + YapismaYuzeyi.forward * TopYaricap);
            }
            else k.Gizle();
            SesYonetici.Herkese(Ses.HedefVuruldu);
            Bolum.Ac();
        }
    }
}
