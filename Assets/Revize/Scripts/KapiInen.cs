// ============================================================================
// Kafa Nereye Biz Oraya · KapiInen.cs
// Mekanik: Odadaki kapıyı şalter basılıyken ya da kalıcı açıkken yavaşça yere gömer.
// Neden:   Sayfadaki şalterin odada görünür bir sonucu olması için.
// ============================================================================

// Odadaki kapıyı şalter basılıyken ya da kalıcı açıkken yavaşça yere gömer.
// Slowly sinks the room door into the floor while the switch is held or latched open.

using UnityEngine;

namespace KafaNereye
{
    public class KapiInen : MonoBehaviour
    {
        public Bolum Bolum;
        public float Derinlik = 3.05f;
        public float Hiz = 4f;
        Vector3 ust;

        void Awake() { ust = transform.position; }

        /// <summary>Atölye: kapıyı yeni yerine taşı (kapalı hâli) — Workshop: move the door to a new closed position</summary>
        public void Ayarla(Vector3 kapaliKonum)
        {
            ust = kapaliKonum;
            transform.position = kapaliKonum;
        }

        void Update()
        {
            if (Bolum == null) return;
            Vector3 hedef = Bolum.KapiAcik ? ust + Vector3.down * Derinlik : ust;
            transform.position = Vector3.MoveTowards(transform.position, hedef, Hiz * Time.deltaTime);
        }
    }
}
