using UnityEngine;

namespace KafaNereye
{
    /// <summary>Çalışma anında lazım olan materyaller (sahne kurucu atar).</summary>
    public class Kaynaklar : MonoBehaviour
    {
        public static Kaynaklar I { get; private set; }
        public Material KafaPing;
        public Material BedenPing;
        public Material Kalem;
        public Material Golge;
        public Material Sabit;
        public Material Onizleme;

        void Awake() { I = this; }
    }
}
