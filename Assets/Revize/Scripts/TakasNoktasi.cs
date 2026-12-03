// ============================================================================
// Kafa Nereye Biz Oraya · TakasNoktasi.cs
// Mekanik: Rol değiştirme kapısının görselini Bolum.TakasDurum'a göre yakar: boşken mor nabız,
//          ortağı beklerken parlak, takas olunca söner.
// Neden:   Rol değişiminin iki oyuncunun da onayıyla olduğunu görsel olarak göstermek için.
// ============================================================================

// Rol değiştirme kapısının görselini Bolum.TakasDurum'a göre yakar: boşken mor nabız, ortağı beklerken parlak, takas olunca söner.
// Drives the role-swap gate visual from Bolum.TakasDurum: purple pulse when idle, bright while waiting for the partner, off after swap.

using UnityEngine;

namespace KafaNereye
{
    public class TakasNoktasi : MonoBehaviour
    {
        public Bolum Bolum;
        public Rol Taraf = Rol.Kafa;      // Bu nokta kimin: sayfa (KAFA) ya da oda (BEDEN) — Whose point: page (KAFA) or room (BEDEN)
        public Renderer[] Parcalar;
        public Transform Halka;

        static readonly Color Mor = new Color32(197, 139, 255, 255);
        static readonly Color Parlak = new Color32(255, 120, 230, 255);
        static readonly Color Sonuk = new Color32(110, 104, 122, 255);
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), ColorId = Shader.PropertyToID("_Color");
        MaterialPropertyBlock blok;

        void Update()
        {
            if (Bolum == null || Parcalar == null) return;
            byte d = Bolum.TakasDurum.Value;
            bool bitti = (d & 4) != 0;
            bool ben = (d & (Taraf == Rol.Kafa ? 1 : 2)) != 0;
            bool o = (d & (Taraf == Rol.Kafa ? 2 : 1)) != 0;
            float t = Time.time;
            Color c = bitti ? Sonuk
                : ben ? Color.Lerp(Parlak, Color.white, 0.25f + 0.25f * Mathf.Sin(t * 10f))
                : o ? Color.Lerp(Mor, Parlak, 0.5f + 0.5f * Mathf.Sin(t * 6f))   // Ortağı bekliyor: sen de gel — Waiting for partner: come too
                : Color.Lerp(Mor * 0.8f, Mor, 0.5f + 0.5f * Mathf.Sin(t * 2f));
            c.a = 1f;
            if (blok == null) blok = new MaterialPropertyBlock();
            foreach (var r in Parcalar)
            {
                if (r == null) continue;
                r.GetPropertyBlock(blok);
                blok.SetColor(BaseColor, c);
                blok.SetColor(ColorId, c);
                r.SetPropertyBlock(blok);
            }
            if (Halka != null && !bitti) Halka.Rotate(0f, (ben || o ? 180f : 45f) * Time.deltaTime, 0f, Space.Self);
        }
    }
}
