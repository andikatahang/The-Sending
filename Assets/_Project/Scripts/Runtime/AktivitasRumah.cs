using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Alat (bukan sutradara) untuk aktivitas harian Malam 4 dan 5: mandi, menyapu, lalu nonton TV (jam melompat).
    // Benda hanya berprompt saat gilirannya. Di malam lain bak dikuasai AlurMalam1; TV dan sapu mati.
    public class AktivitasRumah : MonoBehaviour
    {
        [SerializeField] InteraktifAlur bak, tv, sapu;
        [SerializeField] LayarTv layar;
        [SerializeField] Texture2D[] beritaMalam4 = new Texture2D[0], beritaMalam5 = new Texture2D[0];
        [SerializeField] DataDialog dialogBerita4, dialogBerita5;
        [SerializeField] Transform bidikTv;
        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;

        bool sibuk;

        void OnEnable()
        {
            bak.Ditekan += SaatMandi;
            tv.Ditekan += SaatTv;
            sapu.Ditekan += SaatSapu;
        }

        void OnDisable()
        {
            bak.Ditekan -= SaatMandi;
            tv.Ditekan -= SaatTv;
            sapu.Ditekan -= SaatSapu;
        }

        static bool MalamIni(GameState s) => s.MalamKe == 4 || s.MalamKe == 5;
        // Malam 4: aktivitas baru mulai setelah warga menuduh di pintu depan (K3).
        static bool Siap(GameState s) => s.MalamKe != 4 || s.KatanyaDiketahui[Kode.K3];

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var s = gm.State;
            if (!MalamIni(s))
            {
                tv.Aktif = sapu.Aktif = false;
                return;
            }
            var id = Siap(s) ? TujuanMalam.BerikutnyaBelumSelesai(s) : null;
            bak.Aktif = !sibuk && id == TujuanMalam.Mandi;
            tv.Aktif = !sibuk && id == TujuanMalam.NontonTv;
            sapu.Aktif = !sibuk && id == TujuanMalam.BeresRumah;
        }

        bool Giliran(string id)
        {
            var s = GameManager.Instance.State;
            return !sibuk && MalamIni(s) && Siap(s) && TujuanMalam.BerikutnyaBelumSelesai(s) == id;
        }

        void SaatMandi()
        {
            if (!Giliran(TujuanMalam.Mandi)) return;
            // DRAF
            StartCoroutine(Aktivitas(TujuanMalam.Mandi, GameManager.Instance.State.MalamKe == 4
                ? "Segar. Lumpur sumur tadi akhirnya hilang dari badanku."
                : "Mandi dulu biar kepalaku dingin."));
        }

        void SaatSapu()
        {
            if (!Giliran(TujuanMalam.BeresRumah)) return;
            StartCoroutine(Aktivitas(TujuanMalam.BeresRumah, "Rumah jadi lebih rapi. Ibu dulu selalu menyapu tiap sore."));   // DRAF
        }

        void SaatTv()
        {
            if (Giliran(TujuanMalam.NontonTv)) StartCoroutine(NontonTv());
        }

        IEnumerator Aktivitas(string id, string pikiran)
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                JamGim.LompatAktivitas(s, 20f);
                TujuanMalam.Selesaikan(s, id);
                yield return kartu.StartCoroutine(kartu.Kedip(2f));
            }
            finally { adegan.Selesai(); sibuk = false; }
            yield return hud.PikirDanTunggu(pikiran);
        }

        IEnumerator NontonTv()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            bool malam4 = s.MalamKe == 4;
            adegan.Mulai(bidikTv);
            try
            {
                layar.Nyalakan(malam4 ? beritaMalam4 : beritaMalam5);
                yield return dialog.MulaiDanTunggu(malam4 ? dialogBerita4 : dialogBerita5);
                yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
                layar.Matikan();
                JamGim.LompatNontonTv(s);
                TujuanMalam.Selesaikan(s, TujuanMalam.NontonTv);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            finally { layar.Matikan(); adegan.Selesai(); sibuk = false; }
            // DRAF
            var jam = $"Wah, aku keasikan nonton sampai jam {JamGim.Format(s.MenitGim)}.";
            if (!s.ObatSudahDiberikan && JamGim.DalamJendelaObat(s))
                yield return hud.PikirDanTunggu(jam, "Obat Ibu! Aku belum memberinya. Ke kamar Ibu sekarang.");
            else yield return hud.PikirDanTunggu(jam);
        }
    }
}
