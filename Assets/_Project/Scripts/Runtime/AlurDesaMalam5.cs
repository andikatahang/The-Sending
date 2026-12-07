using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Scene_Desa pada Malam 5 (K32-A): gerbang makam (makam ada di scene ini), rumah Bu Sumi, rumah Pakde, dan pulang.
    // Titik muncul dari GameState.SceneAsal. Tidak ada checkpoint di desa.
    public class AlurDesaMalam5 : MonoBehaviour
    {
        [SerializeField] KartuTeks kartu;
        [SerializeField] KameraAdegan adegan;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] InteraktifAlur pintuRumah, gerbangMakam, pintuBuSumi, pagarPakde;
        [SerializeField] Transform titikDepanRumah, titikDepanBuSumi, titikDepanPakde;
        [SerializeField] GameObject palangMakam;   // collider di celah gerbang makam; dimatikan saat makam terbuka
        [SerializeField] Suara suaraPintu, suaraKetuk, suasana;

        bool berjalan, sibuk, pesanPakde;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            pintuRumah.Ditekan += SaatPintuRumah;
            gerbangMakam.Ditekan += SaatGerbangMakam;
            pintuBuSumi.Ditekan += SaatPintuBuSumi;
            pagarPakde.Ditekan += SaatPagarPakde;
        }

        void OnDisable()
        {
            pintuRumah.Ditekan -= SaatPintuRumah;
            gerbangMakam.Ditekan -= SaatGerbangMakam;
            pintuBuSumi.Ditekan -= SaatPintuBuSumi;
            pagarPakde.Ditekan -= SaatPagarPakde;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null || (gm.State.MalamKe != 5 && gm.State.MalamKe != 6) || SidangWarga.SaatnyaSidang(gm.State)) return;   // sidang diurus AlurDesaMalam6
            berjalan = true;
            // Gerbang makam terbuka untuk dilewati hanya di Malam 5 setelah kendi digali.
            bool makamTerbuka = gm.State.MalamKe == 5 && TujuanMalam.Sudah(gm.State, TujuanMalam.GaliKendi);
            palangMakam.SetActive(!makamTerbuka);
            gerbangMakam.gameObject.SetActive(!makamTerbuka);
            suasana.Putar();
            kartu.HitamSeketika();
            var asal = gm.State.SceneAsal;
            pemain.Pindah(asal == PetaScene.RumahBuSumi ? titikDepanBuSumi
                : asal == PetaScene.RumahPakde ? titikDepanPakde
                : titikDepanRumah);
            StartCoroutine(Tiba(asal == PetaScene.RumahKeluarga || string.IsNullOrEmpty(asal)));
        }

        IEnumerator Tiba(bool dariRumah)
        {
            sibuk = true;
            yield return kartu.StartCoroutine(kartu.DariHitam());
            if (dariRumah && State.MalamKe == 6)
                yield return hud.PikirDanTunggu("Jalan desa sepi. Dari arah balai dusun terdengar orang ramai.",
                    "Pakde ikut berkumpul di sana. Kalau masih butuh bukti, rumahnya ada di seberang rumah Bu Sumi.");
            else if (dariRumah)
                yield return hud.PikirDanTunggu("Makam desa di ujung utara jalan. Rumah Bu Sumi di selatan, rumah Pakde di seberangnya.");
            sibuk = false;
        }

        bool Siap => berjalan && !sibuk && !SidangWarga.SaatnyaSidang(State);

        void SaatGerbangMakam()
        {
            if (!Siap) return;
            if (State.MalamKe == 6) hud.Pikir("Tidak ada lagi yang perlu kulakukan di makam.");
            else hud.Pikir("Belum ada yang perlu kubandingkan di makam. Kompas tadi menunjuk pohon asem di pekarangan rumah; aku gali di sana dulu.");
        }

        void SaatPintuBuSumi()
        {
            if (!Siap) return;
            if (State.MalamKe == 6) hud.Pikir("Dari balik pintu terdengar Bu Sumi menangis. Dia tidak mau membukakan pintu.");
            else if (!KepercayaanSumi.PintuTerbuka(State)) hud.Pikir("Pintu Bu Sumi tertutup rapat. Tidak ada jawaban. Mungkin dia masih marah padaku.");
            else StartCoroutine(Pindah(PetaScene.RumahBuSumi, suaraKetuk));
        }

        void SaatPagarPakde()
        {
            if (!Siap) return;
            StartCoroutine(KeRumahPakde());
        }

        // Pikiran ditunggu dulu: pikiran yang diantre hilang saat scene berganti.
        IEnumerator KeRumahPakde()
        {
            sibuk = true;
            if (!pesanPakde)
            {
                pesanPakde = true;
                yield return hud.PikirDanTunggu(State.MalamKe == 6
                    ? "Pakde ikut berkumpul di balai dusun. Rumahnya kosong, hanya ada anjingnya."
                    : "Pakde sedang di pos ronda. Rumahnya kosong, hanya ada anjingnya.");
            }
            yield return Pindah(PetaScene.RumahPakde, suaraPintu);
        }

        void SaatPintuRumah()
        {
            if (Siap) StartCoroutine(Pindah(PetaScene.RumahKeluarga, suaraPintu));
        }

        IEnumerator Pindah(string scene, Suara suara)
        {
            sibuk = true;
            adegan.Mulai();
            suara.Putar();
            yield return kartu.StartCoroutine(kartu.KeHitam());
            PetaScene.CatatAsal(State, PetaScene.Desa);
            GameManager.Instance.MuatScene(scene);   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
