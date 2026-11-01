using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Her sırada iki cam var, biri sahte. Sahteleri sadece Beden görür,
    /// Kafa'ya tarif eder; Kafa bakışıyla yönü seçer.
    /// </summary>
    public class CamKoprusu : NetworkBehaviour
    {
        public CamParca[] Parcalar; // index = sira * 2 + taraf (0: sol, 1: sağ)

        public readonly NetworkVariable<int> Sahte = new NetworkVariable<int>(0); // bit sira: 1 ise sağ sahte
        public readonly NetworkVariable<int> Kirik = new NetworkVariable<int>(0); // bit index

        public override void OnNetworkSpawn()
        {
            Sahte.OnValueChanged += (_, __) => Uygula();
            Kirik.OnValueChanged += (_, __) => Uygula();
            if (IsServer) Karistir();
            Uygula();
        }

        bool SahteMi(int index)
        {
            int sira = index / 2, taraf = index % 2;
            return ((Sahte.Value >> sira) & 1) == taraf;
        }

        public void Karistir()
        {
            if (!IsServer) return;
            int sira = Parcalar.Length / 2;
            int maske = 0;
            for (int i = 0; i < sira; i++) if (Random.value > 0.5f) maske |= 1 << i;
            Sahte.Value = maske;
            Kirik.Value = 0;
        }

        public void Basildi(int index)
        {
            if (!IsServer || !SahteMi(index)) return;
            if ((Kirik.Value & (1 << index)) != 0) return;
            Kirik.Value |= 1 << index;
            SesYonetici.Herkese(Ses.CamKirildi);
        }

        void Uygula()
        {
            for (int i = 0; i < Parcalar.Length; i++)
            {
                var p = Parcalar[i];
                if (p == null) continue;
                bool kirik = (Kirik.Value & (1 << i)) != 0;
                foreach (var r in p.GetComponentsInChildren<Renderer>()) r.enabled = !kirik;
                foreach (var c in p.GetComponents<Collider>()) c.enabled = !kirik;
                if (p.Catlak != null) p.Catlak.SetActive(!kirik && SahteMi(i));
            }
        }
    }
}
