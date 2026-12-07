using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Langkah keenam Ritual Penangkal: abu dari anglo dikubur dengan tangan di pekarangan (Game Story 6.5, desain 4.5).
    public class KuburAbu : Interaktif
    {
        [SerializeField] RitualDapur dapur;
        [SerializeField] Hud hud;

        public override bool BisaDiinteraksi => dapur != null && dapur.MenungguKubur && dapur.AbuDiambil;

        public override void Interaksi()
        {
            if (hud.Dipegang != Inventaris.Abu)
            {
                hud.Pikir("Aku pegang abunya dulu [1-5].");
                return;
            }
            int media = dapur.Media;
            if (dapur.Kubur()) hud.Pikir($"Abu {RitualDapur.NamaMedia(media)} sudah kukubur. Satu media santet sudah dinetralkan.");
        }
    }
}
