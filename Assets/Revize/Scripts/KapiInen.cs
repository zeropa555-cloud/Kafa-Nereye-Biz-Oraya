using UnityEngine;

namespace KafaNereye
{
    /// <summary>Odadaki kapı: şalter basılıyken (ya da kalıcı açıkken) yavaşça yere gömülür.</summary>
    public class KapiInen : MonoBehaviour
    {
        public Bolum Bolum;
        public float Derinlik = 3.05f;
        public float Hiz = 4f;
        Vector3 ust;

        void Awake() { ust = transform.position; }

        void Update()
        {
            if (Bolum == null) return;
            Vector3 hedef = Bolum.KapiAcik ? ust + Vector3.down * Derinlik : ust;
            transform.position = Vector3.MoveTowards(transform.position, hedef, Hiz * Time.deltaTime);
        }
    }
}
