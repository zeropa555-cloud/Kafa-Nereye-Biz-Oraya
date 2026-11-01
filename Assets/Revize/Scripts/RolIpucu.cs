using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Sadece belirli roldeki oyuncunun ekranında görünen şey (ipucu).</summary>
    public class RolIpucu : MonoBehaviour
    {
        public Rol GorenRol = Rol.Beden;
        Renderer[] rendererlar;

        void Awake() { rendererlar = GetComponentsInChildren<Renderer>(true); }

        void LateUpdate()
        {
            bool gorunur = OyunDurumu.I != null && OyunDurumu.I.YerelOynar(GorenRol);
            foreach (var r in rendererlar) if (r) r.enabled = gorunur;
        }
    }
}
