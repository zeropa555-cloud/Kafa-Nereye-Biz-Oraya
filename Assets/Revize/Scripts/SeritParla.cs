// ============================================================================
// Kafa Nereye Biz Oraya · SeritParla.cs
// Mekanik: Odadaki ışıklı şeridi BEDEN kutu taşırken nabız gibi parlatır ("kutuyu buraya getir").
// Neden:   BEDEN'e yazı olmadan ne yapacağını göstermek için.
// ============================================================================

// Odadaki ışıklı şeridi BEDEN kutu taşırken nabız gibi parlatır ("kutuyu buraya getir").
// Pulses the room's light strip while BEDEN carries a box ("bring the box here").

using UnityEngine;

namespace KafaNereye
{
    [RequireComponent(typeof(Renderer))]
    public class SeritParla : MonoBehaviour
    {
        static readonly int RenkId = Shader.PropertyToID("_BaseColor");
        static readonly int RenkIdEski = Shader.PropertyToID("_Color");
        Renderer r;
        MaterialPropertyBlock blok;
        Color temel;
        Vector3 olcek;
        float parlaklik;

        void Awake()
        {
            r = GetComponent<Renderer>();
            blok = new MaterialPropertyBlock();
            var m = r.sharedMaterial;
            temel = m != null && m.HasProperty(RenkId) ? m.GetColor(RenkId) : m != null && m.HasProperty(RenkIdEski) ? m.color : Color.yellow;
            olcek = transform.localScale;
        }

        void Update()
        {
            var gk = GovdeKontrol.I;
            bool tasiyor = gk != null && gk.IsSpawned && gk.KutuTutuluyor.Value;
            parlaklik = Mathf.MoveTowards(parlaklik, tasiyor ? 1f : 0f, 3f * Time.deltaTime);
            float nabiz = parlaklik * (0.5f + 0.5f * Mathf.Sin(Time.time * 6f));
            Color c = Color.Lerp(temel, Color.white, nabiz * 0.7f);
            r.GetPropertyBlock(blok);
            blok.SetColor(RenkId, c);
            blok.SetColor(RenkIdEski, c);
            r.SetPropertyBlock(blok);
            transform.localScale = new Vector3(olcek.x, olcek.y * (1f + nabiz * 2f), olcek.z);
        }
    }
}
