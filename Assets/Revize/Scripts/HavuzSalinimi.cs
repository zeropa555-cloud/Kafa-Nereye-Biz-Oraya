// ============================================================================
// Kafa Nereye Biz Oraya · HavuzSalinimi.cs
// Mekanik: Havuz salınımı (23. bölüm süsü): su yavaşça döner ve kabarır; tekneler ve ördek dalgada
//          sallanıp dolaşır.
// Neden:   Havuzu canlı göstermek ve vantilatörle etkileşime girmesi için.
// ============================================================================

// Havuz salınımı (23. bölüm süsü): su yavaşça döner ve kabarır; tekneler ve ördek dalgada sallanıp dolaşır.
// Vantilatör havuza doğru eserse su hızlanır, tekneler rüzgâr yönüne kayar ve yan yatar. Yalnız görsel.
// Pool sway (level 23 decor): the water slowly turns and swells; the boats and the duck bob and drift.
// When the fan blows toward the pool the water speeds up and the boats slide downwind and heel. Cosmetic only.

using UnityEngine;

namespace KafaNereye
{
    public class HavuzSalinimi : MonoBehaviour
    {
        public Transform Su;                               // Su yüzeyi (dalga halkalarıyla) — water surface (with ripple rings)
        public Transform[] Yuzenler = new Transform[0];    // Tekneler, ördek — boats, duck
        public VantilatorAlani Vantilator;
        public float IcYaricap = 1.3f;                     // Yüzenlerin kalacağı yarıçap (m) — radius the floaters stay within (m)

        Vector3 suTaban; Quaternion suDon;
        Vector3[] taban; Quaternion[] tabanDon; Vector3[] kayma;
        float ruzgar, suAci;

        void Awake()
        {
            if (Su != null) { suTaban = Su.localPosition; suDon = Su.localRotation; }
            int n = Yuzenler.Length;
            taban = new Vector3[n]; tabanDon = new Quaternion[n]; kayma = new Vector3[n];
            for (int i = 0; i < n; i++)
                if (Yuzenler[i] != null) { taban[i] = Yuzenler[i].localPosition; tabanDon[i] = Yuzenler[i].localRotation; }
        }

        void Update()
        {
            float t = Time.time, dt = Time.deltaTime;
            // Rüzgâr havuza doğru mu esiyor? — is the wind blowing toward the pool?
            float hedef = 0f;
            int yon = Vantilator != null ? Vantilator.Yon : 0;
            if (yon != 0)
            {
                Vector3 kaynak = Vantilator.Kafa != null ? Vantilator.Kafa.position : Vantilator.transform.position;
                if (Mathf.Sign(transform.position.x - kaynak.x) == yon) hedef = yon;
            }
            ruzgar = Mathf.MoveTowards(ruzgar, hedef, dt * 0.8f);
            float guc = Mathf.Abs(ruzgar);

            if (Su != null)
            {
                suAci += dt * (6f + 30f * guc);
                Su.localRotation = Quaternion.AngleAxis(suAci, Vector3.up) * suDon;
                Su.localPosition = suTaban + Vector3.up * (Mathf.Sin(t * 1.3f) * 0.012f * (1f + guc));
            }

            Vector3 ruzgarYerel = transform.InverseTransformDirection(Vector3.right * ruzgar);
            for (int i = 0; i < Yuzenler.Length; i++)
            {
                var y = Yuzenler[i];
                if (y == null) continue;
                float ph = i * 2.1f;
                kayma[i] = Vector3.MoveTowards(kayma[i], ruzgarYerel * 0.7f, dt * 0.35f);
                Vector3 hedefKonum = taban[i] + new Vector3(Mathf.Cos(t * 0.35f + ph), 0f, Mathf.Sin(t * 0.35f + ph)) * 0.12f + kayma[i];
                Vector2 yatay = new Vector2(hedefKonum.x, hedefKonum.z);
                float sinir = IcYaricap - 0.25f;
                if (yatay.magnitude > sinir) { yatay = yatay.normalized * sinir; hedefKonum.x = yatay.x; hedefKonum.z = yatay.y; }
                hedefKonum.y = taban[i].y + Mathf.Sin(t * 2.1f + ph) * 0.025f * (1f + guc);
                y.localPosition = hedefKonum;
                // Dalgada sallanma ve rüzgârla yan yatma (dünya eksenlerinde) — rocking on the waves and heeling in the wind (world axes)
                Quaternion dunyaTaban = transform.rotation * tabanDon[i];
                float yalpa = Mathf.Sin(t * 1.7f + ph) * 4f - ruzgar * 8f, baskic = Mathf.Sin(t * 1.3f + ph * 1.3f) * 3f;
                y.rotation = Quaternion.AngleAxis(yalpa, Vector3.forward) * Quaternion.AngleAxis(baskic, Vector3.right)
                           * Quaternion.AngleAxis(Mathf.Sin(t * 0.3f + ph) * 10f, Vector3.up) * dunyaTaban;
            }
        }
    }
}
