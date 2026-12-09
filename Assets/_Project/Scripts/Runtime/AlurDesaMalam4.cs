using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Scene_Desa pada Malam 4 (K26-A): pos ronda (pinjam tali, gosip K1/K2, bela atau diam). Keluar-masuk rumah
    // lewat pintu depan tanpa muat; pikiran kedatangan saat ZonaRumah.Keluar pertama. Efek ada di DataDialog.
    public class AlurDesaMalam4 : MonoBehaviour
    {
        [SerializeField] Hud hud;
        [SerializeField] PanelDialog panel;
        [SerializeField] InteraktifAlur pakJoko, warga;
        [SerializeField] Suara suasana;   // volumenya diatur ZonaRumah (hanya terdengar di luar)
        [SerializeField] ZonaRumah zona;
        [SerializeField] DataDialog dialogPakJoko;   // pinjam tali + pengait
        [SerializeField] DataDialog dialogGosip;     // K1/K2 + pilihan bela/diam
        [SerializeField] DataDialog dialogB2;        // ayam cemani, hanya jika M4 sudah ditemukan

        bool berjalan, sibuk, sudahJoko, sudahGosip, sudahTiba;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            zona.Keluar += SaatKeluarRumah;
            pakJoko.Ditekan += SaatPakJoko;
            warga.Ditekan += SaatWarga;
        }

        void OnDisable()
        {
            zona.Keluar -= SaatKeluarRumah;
            pakJoko.Ditekan -= SaatPakJoko;
            warga.Ditekan -= SaatWarga;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State.MalamKe != 4) return;
            berjalan = true;
            suasana.Putar();
        }

        void SaatKeluarRumah()
        {
            if (!berjalan || sudahTiba) return;
            sudahTiba = true;
            StartCoroutine(Tiba());
        }

        IEnumerator Tiba()
        {
            sibuk = true;
            yield return hud.PikirDanTunggu("Kentongan terdengar dari pos ronda di ujung jalan. Ada yang ronda malam ini.",
                "Aku minta tolong pinjam tali dan pengait di pos ronda.");
            sibuk = false;
        }

        void SaatPakJoko()
        {
            if (!berjalan || sibuk) return;
            if (sudahJoko) { hud.Pikir("Pak Joko sudah meminjamkan tali dan pengait. Aku pulang dan turunkan ke sumur belakang."); return; }
            sudahJoko = Bicara(dialogPakJoko);
        }

        void SaatWarga()
        {
            if (!berjalan || sibuk) return;
            // Syarat B2 dicek di sini: DataDialog/PemeriksaDialog belum punya syarat tampil.
            if (State.MediaDitemukan[Kode.M4] && !State.BuktiKunci[Kode.B2]) Bicara(dialogB2);
            else if (!sudahGosip) sudahGosip = Bicara(dialogGosip);
            else hud.Tampilkan("Para warga kembali berbisik di antara mereka.");
        }

        // true jika dialog benar-benar mulai; sibuk dilepas saat dialog ditutup.
        bool Bicara(DataDialog data)
        {
            if (!panel.Mulai(data, () => sibuk = false)) return false;
            sibuk = true;
            return true;
        }
    }
}
