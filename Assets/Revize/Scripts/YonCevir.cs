using UnityEngine;

namespace KafaNereye
{
    /// <summary>2D'de karakter yürüdüğü yöne hafifçe döner ve adım atarken zıplar gibi sallanır.</summary>
    public class YonCevir : MonoBehaviour
    {
        public float Aci = 35f;
        public float SallanmaYuksekligi = 0.06f;

        float hedefAci;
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
            if (dx > 0.002f) hedefAci = -Aci;       // sağa yürürken yüzü sağa
            else if (dx < -0.002f) hedefAci = Aci;  // sola yürürken yüzü sola

            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.Euler(0f, hedefAci, 0f), 10f * Time.deltaTime);

            adimZamani = yuruyor ? adimZamani + Time.deltaTime * 14f : 0f;
            float y = yuruyor ? Mathf.Abs(Mathf.Sin(adimZamani)) * SallanmaYuksekligi : 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, yerelBaslangic + Vector3.up * y, 20f * Time.deltaTime);
        }
    }
}
