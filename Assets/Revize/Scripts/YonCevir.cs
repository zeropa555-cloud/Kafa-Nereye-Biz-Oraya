// ============================================================================
// Kafa Nereye Biz Oraya · YonCevir.cs
// Mekanik: 2D'de karakteri yürüdüğü yöne hafifçe döndürür ve adım atarken sallar.
// Neden:   2D karaktere ağırlık ve yön hissi vermek için.
// ============================================================================

// 2D'de karakteri yürüdüğü yöne hafifçe döndürür ve adım atarken sallar.
// Tilts the 2D character toward its walking direction and bobs it while stepping.

using UnityEngine;

namespace KafaNereye
{
    public class YonCevir : MonoBehaviour
    {
        public float Aci = 35f;
        public float SallanmaYuksekligi = 0.06f;

        /// <summary>Ters yer çekiminde baş aşağı dönüş (GovdeKontrol yazar) — Upside-down turn under reverse gravity (set by GovdeKontrol)</summary>
        [System.NonSerialized] public float TersAci;

        float hedefAci, yaw;
        float adimZamani;
        Vector3 sonKonum;
        Vector3 yerelBaslangic;

        void Start()
        {
            sonKonum = transform.position;
            yerelBaslangic = transform.localPosition;
        }

        void LateUpdate()
        {
            Vector3 p = transform.parent != null ? transform.parent.position : transform.position;
            float dx = p.x - sonKonum.x;
            sonKonum = p;

            bool yuruyor = Mathf.Abs(dx) > 0.002f;
            if (dx > 0.002f) hedefAci = -Aci;
            else if (dx < -0.002f) hedefAci = Aci;

            // Yürüme yönüne dönüş + (varsa) baş aşağı dönüş; ters iken sağ-sol yer değiştirir — Turn toward walking direction + optional upside-down flip; left/right swap while flipped
            yaw = Mathf.LerpAngle(yaw, hedefAci, 10f * Time.deltaTime);
            float yy = TersAci > 90f ? -yaw : yaw;
            transform.localRotation = Quaternion.Euler(0f, 0f, TersAci) * Quaternion.Euler(0f, yy, 0f);

            adimZamani = yuruyor ? adimZamani + Time.deltaTime * 14f : 0f;
            float y = yuruyor ? Mathf.Abs(Mathf.Sin(adimZamani)) * SallanmaYuksekligi : 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, yerelBaslangic + Vector3.up * y, 20f * Time.deltaTime);
        }
    }
}
