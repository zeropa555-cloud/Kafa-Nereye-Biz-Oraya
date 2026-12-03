// ============================================================================
// Kafa Nereye Biz Oraya · YuvarlananTop.cs
// Mekanik: Yuvarlanan top (oyun odası süsü): BEDEN dokununca top itildiği yöne yuvarlanır,
//          duvarlardan seker.
// Neden:   Oyun odasına küçük, oynanabilir bir detay katmak için; sadece görsel.
// ============================================================================

// Yuvarlanan top (oyun odası süsü): BEDEN dokununca top itildiği yöne yuvarlanır, duvarlardan seker.
// Yalnız görsel; her istemci BEDEN'in eşlenen konumundan kendi topunu sürer (ağ trafiği yok).
// Rolling ball (playroom decor): when BEDEN touches it, the ball rolls the way it was pushed and bounces off walls.
// Cosmetic only; each client drives its own ball from BEDEN's synced position (no network traffic).

using UnityEngine;

namespace KafaNereye
{
    [RequireComponent(typeof(Rigidbody))]
    public class YuvarlananTop : MonoBehaviour
    {
        public float Yaricap = 0.7f;        // Topun yarıçapı (m) — ball radius (m)
        public float Itis = 1f;             // İtme çarpanı — push multiplier
        public float TemasPayi = 0.55f;     // BEDEN'in gövde yarıçapı + boşluk — BEDEN's body radius + margin

        Rigidbody rb;
        Vector3 baslangic, oncekiGovde;
        Quaternion basDon;
        bool oncekiVar;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            baslangic = transform.position;
            basDon = transform.rotation;
            var c = GetComponent<Collider>();
            if (c != null)   // Zıplak, hafif sürtünmeli malzeme — bouncy, low-friction material
                c.sharedMaterial = new PhysicsMaterial("TopZiplak")
                {
                    bounciness = 0.55f, dynamicFriction = 0.35f, staticFriction = 0.35f,
                    bounceCombine = PhysicsMaterialCombine.Maximum
                };
        }

        void FixedUpdate()
        {
            Vector3 p = rb.position;
            var gk = GovdeKontrol.I;
            if (gk != null && gk.Cc != null)
            {
                Vector3 gp = gk.Cc.transform.position;
                Vector3 hiz = oncekiVar ? (gp - oncekiGovde) / Time.fixedDeltaTime : Vector3.zero;
                oncekiGovde = gp; oncekiVar = true;
                if (hiz.sqrMagnitude > 400f) hiz = Vector3.zero;   // Işınlanma (bölüm geçişi) — teleport (level change)

                Vector3 fark = p - gp; float dy = fark.y; fark.y = 0f;
                float d = fark.magnitude, temas = Yaricap + TemasPayi;
                if (d < temas && d > 1e-3f && dy > -2.5f && dy < Yaricap + 1.2f)
                {
                    Vector3 yon = fark / d;
                    float yaklasma = Mathf.Max(0f, Vector3.Dot(hiz, yon));          // BEDEN topa doğru ne hızla geliyor — how fast BEDEN comes at the ball
                    float hedef = (yaklasma * 1.4f + 1.2f) * Itis;
                    float simdiki = Vector3.Dot(rb.linearVelocity, yon);
                    if (simdiki < hedef)
                        rb.AddForce(yon * (hedef - simdiki) + Vector3.up * (yaklasma > 4f ? 1.6f : 0.3f) * Itis, ForceMode.VelocityChange);
                }
            }
            // Odadan düşerse yerine döner — if it falls out of the room, it goes back
            if (p.y < baslangic.y - 6f)
            {
                rb.position = baslangic; rb.rotation = basDon;
                rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            }
        }
    }
}
