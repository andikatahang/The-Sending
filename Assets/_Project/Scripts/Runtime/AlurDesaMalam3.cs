using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Scene_Desa pada Malam 3 (K17-B): jalan malam dari rumah keluarga ke rumah Bu Sumi dan kembali.
    // Rumah keluarga ada di scene ini: keluar lewat pintu depan tanpa muat (pikiran kedatangan saat ZonaRumah.Keluar pertama).
    // Kembali dari Scene_RumahBuSumi: Raka dipindah ke depan rumah Bu Sumi. Prolog diurus AlurProlog.
    public class AlurDesaMalam3 : MonoBehaviour
    {
        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] InteraktifAlur pintuBuSumi;
        [SerializeField] Transform titikDepanBuSumi;
        [SerializeField] Suara suaraKetuk;
        [SerializeField] ZonaRumah zona;

        bool berjalan, sibuk, sudahTiba;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            zona.Keluar += SaatKeluarRumah;
            pintuBuSumi.Ditekan += SaatPintuBuSumi;
        }

        void OnDisable()
        {
            zona.Keluar -= SaatKeluarRumah;
            pintuBuSumi.Ditekan -= SaatPintuBuSumi;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State.MalamKe != 3) return;
            var s = gm.State;
            berjalan = true;
            bool dariBuSumi = PetaScene.DiDepanRumahBuSumi(s);
            pintuBuSumi.UbahPrompt(dariBuSumi ? "Pintu rumah Bu Sumi" : null);
            if (!PetaScene.DiLuarRumah(s)) return;   // awal malam di rumah: AlurMalam3 yang bertindak
            sudahTiba = true;
            kartu.HitamSeketika();
            pemain.Pindah(titikDepanBuSumi);
            StartCoroutine(Tiba(s, dariBuSumi, true));
        }

        void SaatKeluarRumah()
        {
            if (!berjalan || sudahTiba) return;
            sudahTiba = true;
            StartCoroutine(Tiba(State, PetaScene.DiDepanRumahBuSumi(State), false));
        }

        IEnumerator Tiba(GameState s, bool dariBuSumi, bool dariHitam)
        {
            sibuk = true;
            if (dariHitam) yield return kartu.StartCoroutine(kartu.DariHitam());
            if (!dariBuSumi)
            {
                yield return hud.PikirDanTunggu("Kabutnya tebal sekali. Desa ini sepi kalau malam.",
                    "Rumah Bu Sumi di sisi kanan jalan, ke arah jembatan. Jendelanya masih menyala.");
            }
            else if (!KepercayaanSumi.PintuTerbuka(s))
            {
                yield return hud.PikirDanTunggu("Bu Sumi membanting pintu di belakangku.",
                    "Tidak apa-apa. Cara ritualnya masih ada di Halaman 4 buku harian Bapak. Aku pulang saja.");
            }
            else yield return hud.PikirDanTunggu("Saatnya pulang. Rumahku di ujung utara jalan.");
            sibuk = false;
        }

        void SaatPintuBuSumi()
        {
            if (!berjalan || sibuk) return;
            if (TujuanMalam.Sudah(State, TujuanMalam.KunjungiSumi))
                hud.Pikir("Sudah larut. Bu Sumi tidak akan membuka pintunya lagi malam ini.");
            else
                StartCoroutine(Pindah(PetaScene.RumahBuSumi, suaraKetuk));
        }

        IEnumerator Pindah(string scene, Suara suara)
        {
            sibuk = true;
            adegan.Mulai();
            suara.Putar();
            yield return kartu.StartCoroutine(kartu.KeHitam());
            GameManager.Instance.MuatScene(scene);   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
