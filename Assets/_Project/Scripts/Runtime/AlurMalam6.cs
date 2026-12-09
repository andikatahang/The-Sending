using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 6 di rumah keluarga: Ibu kerasukan (K39-A), lalu Raka di kamarnya mendengar keributan warga
    // berobor di luar. Keluar lewat pintu depan = sidang (AlurDesaMalam6). Obat memakai JadwalObat/PemberiObat.
    public class AlurMalam6 : MonoBehaviour
    {
        // Game Story, Malam 6, "Ringkasan siang" (dikutip persis).
        const string RingkasanMalam6 =
            "Warga berkumpul di balai dusun. Nama Bu Sumi disebut-sebut. Raka tidak diajak bicara.";
        const string TujuanBab = "Tujuan: Mencegah warga main hakim sendiri";
        const float LamaKerasukan = 3f, JedaKedip = 0.12f;

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] Transform titikMulai, bidikRanjang, titikKamarRaka;
        [SerializeField] Transform ibu;
        [SerializeField] Light[] lampuKamar;
        [SerializeField] PakaiAlat kainKafan;
        [SerializeField] DataDialog dialogKerasukan;
        [SerializeField] Suara suaraGeram, suaraKeributan;

        bool berjalan;

        void OnEnable() => kainKafan.Dipakai += SaatKainKafan;
        void OnDisable() => kainKafan.Dipakai -= SaatKainKafan;

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam6 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            var s = gm.State;
            if (s.MalamKe != 6) return;
            berjalan = true;
            if (SidangWarga.SaatnyaSidang(s)) return;   // checkpoint sidang: AlurDesaMalam6 yang memulai
            kartu.HitamSeketika();
            StartCoroutine(Pembuka());   // Malam 6 tidak punya checkpoint lain selain awal malam dan awal sidang
        }

        IEnumerator Pembuka()
        {
            pemain.Pindah(titikMulai);
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 6: Obor", KalenderJawa.NamaMalam(6) + "\n\n" + RingkasanMalam6 + "\n\n" + TujuanBab, 8f));
            yield return Kerasukan();
            yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
            pemain.Pindah(titikKamarRaka);
            suaraKeributan.Lanjutkan();
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return hud.PikirDanTunggu("Ibu sudah tenang lagi.",   // DRAF
                "Suara apa itu? Ramai sekali di luar... orang-orang berteriak. Arahnya ke rumah Bu Sumi!",   // DRAF
                "Aku harus keluar lewat pintu depan sekarang.");   // DRAF
        }

        // K39-A: Ibu kerasukan, ranjang berguncang dan lampu kamar berkedip.
        IEnumerator Kerasukan()
        {
            adegan.Mulai(bidikRanjang);
            try
            {
                suaraGeram.Putar();
                StartCoroutine(KedipLampu());
                yield return StartCoroutine(Guncang.Posisi(ibu, LamaKerasukan, 0.04f));
                yield return dialog.MulaiDanTunggu(dialogKerasukan);
            }
            finally { adegan.Selesai(); }
        }

        IEnumerator KedipLampu()
        {
            bool nyala = true;
            for (float t = 0f, kedip = 0f; t < LamaKerasukan; t += Time.unscaledDeltaTime, kedip += Time.unscaledDeltaTime)
            {
                if (kedip >= JedaKedip)
                {
                    kedip = 0f;
                    nyala = !nyala;
                    foreach (var l in lampuKamar) l.enabled = nyala;
                }
                yield return null;
            }
            foreach (var l in lampuKamar) l.enabled = true;
        }

        // M6 dicatat efek dialog kainKafan (media:M6).
        void SaatKainKafan()
        {
            if (!berjalan) return;
            hud.Pikir("Kain kafan berajah... ini media santet juga. Aku pegang kainnya, lalu netralkan di anglo dapur.");
        }
    }
}
