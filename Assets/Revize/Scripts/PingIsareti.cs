// ============================================================================
// Kafa Nereye Biz Oraya · PingIsareti.cs
// Mekanik: "Buraya bak!" işareti: oyuncunun rol renginde 3 saniye görünür.
// Neden:   'Buraya bak' demenin en hızlı yolu; özellikle farklı boyuttaki ortağa yer göstermek
//          için.
// ============================================================================

// "Buraya bak!" işareti: oyuncunun rol renginde 3 saniye görünür.
// "Look here!" ping marker shown in the player's role color for 3 seconds.

using UnityEngine;

namespace KafaNereye
{
    public class PingIsareti : MonoBehaviour
    {
        const float Omur = 3f;
        float dogum;
        Vector3 taban;

        public static void Olustur(Vector3 konum, Rol rol, bool sesli = true)
        {
            var kok = new GameObject("Ping_" + Renkler.Ad(rol));
            kok.transform.position = konum;
            var p = kok.AddComponent<PingIsareti>();
            p.dogum = Time.time;
            p.taban = konum;
            if (sesli) SesYonetici.Cal(Ses.Ping, rol == Rol.Kafa ? 1.15f : 0.9f);

            Material mat = Kaynaklar.I != null ? (rol == Rol.Kafa ? Kaynaklar.I.KafaPing : Kaynaklar.I.BedenPing) : null;

            var top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(top.GetComponent<Collider>());
            top.transform.SetParent(kok.transform, false);
            top.transform.localPosition = Vector3.up * 0.6f;
            top.transform.localScale = Vector3.one * 0.5f;

            var cubuk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(cubuk.GetComponent<Collider>());
            cubuk.transform.SetParent(kok.transform, false);
            cubuk.transform.localPosition = Vector3.up * 2f;
            cubuk.transform.localScale = new Vector3(0.08f, 2f, 0.08f);

            // Hangi dünyadaysa onun katmanında (2D z≈0, 3D oda z≈50) — Uses the layer of its world (2D z≈0, 3D room z≈50)
            int katman = konum.z > 20f ? Katman.D3 : Katman.D2;
            kok.layer = top.layer = cubuk.layer = katman;

            if (mat != null)
            {
                top.GetComponent<Renderer>().sharedMaterial = mat;
                cubuk.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        void Update()
        {
            float t = Time.time - dogum;
            transform.position = taban + Vector3.up * (Mathf.Sin(t * 6f) * 0.15f);
            float s = t < 0.15f ? t / 0.15f : t > Omur - 0.3f ? Mathf.Max(0f, (Omur - t) / 0.3f) : 1f;
            transform.localScale = Vector3.one * s;
            if (t > Omur) Destroy(gameObject);
        }
    }
}
