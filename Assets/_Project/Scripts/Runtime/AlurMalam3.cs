using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 3 (Game Story, Malam 3): Pakde Darmo datang membujuk menjual tanah, Halaman 3 di kotak sepatu,
    // Ibu menjerit setiap jam berdentang, kompas ke saka guru, tujuh paku (salah urutan: Sosok Santet muncul), pintu depan
    // ke jalan desa menuju rumah Bu Sumi, lalu Ritual Penangkal. Ketukan saka (KetukSaka), paku (PakuDiSaka), tang
    // (AmbilBarang), bahan (AmbilBahan), ritual (RitualDapur, BendaRitual), abu (KuburAbu), obat, dan kursi berjalan sendiri.
    public class AlurMalam3 : MonoBehaviour
    {
        const float LamaJerit = 2.5f, KuatJerit = 0.02f;
        const float LamaSosok = 40f;   // detik waktu gim; nilai awal, disetel dari daftar cek (R5)
        // Game Story, Malam 3 dan Malam 4, "Ringkasan siang" dan tujuan bab (dikutip persis).
        const string RingkasanMalam3 =
            "Raka mencari informasi di desa. Sebagian warga menyapanya ramah, sebagian menghindar.";
        const string TujuanBab = "Tujuan: Menghentikan jeritan Ibu dan mencari sekutu";

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataDialog dialogPakde, dialogLarasSetelahPakde;
        [SerializeField] Transform titikTamu, titikKamarRaka, titikGudang, titikRuangTengah, titikPulang, titikMunculSosok, bidikPakde, bidikIbu;
        [SerializeField] Transform titikLaras, bidikLaras;   // Laras di ruang tengah sesudah Pakde pergi (sama dengan Malam 4)
        [SerializeField] Transform ibu;   // visual Ibu di ranjang; diguncang saat menjerit
        [SerializeField] GameObject pakde, laras, buahTangan, dempul, pakuSaka;
        [SerializeField] PakuDiSaka[] paku = new PakuDiSaka[0];
        [SerializeField] ZonaRumah zona;   // pintu depan (aturan di ZonaRumah/PintuDepanRumah) dan pulang dari desa tanpa muat
        [SerializeField] PintuKamar pintuBelakang;   // pintu belakang dapur, ada di semua malam
        [SerializeField] SosokSantet sosok;
        [SerializeField] Suara suaraMotorDatang, suaraMotorPergi, suaraKetuk, suaraDentang, suaraJerit, suaraCabut;
        [SerializeField] Suara suaraStinger, suaraDetak, musikTegang;

        bool berjalan, sibuk, diLuar, petunjukKalender, jeritanPertama, petunjukBuSumi, gantiDimulai, sosokBerjalan, detakBerbunyi;
        float sisaSosok, detikDentang;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            foreach (var p in paku) p.Dicabut += SaatPakuDicabut;
            zona.Masuk += SaatMasukRumah;
            zona.Keluar += SaatKeluarRumah;
            sosok.Menangkap += SaatTertangkap;
            if (GameManager.Instance != null) GameManager.Instance.Berubah += SaatBerubah;
        }

        void OnDisable()
        {
            foreach (var p in paku) p.Dicabut -= SaatPakuDicabut;
            zona.Masuk -= SaatMasukRumah;
            zona.Keluar -= SaatKeluarRumah;
            sosok.Menangkap -= SaatTertangkap;
            if (GameManager.Instance != null) GameManager.Instance.Berubah -= SaatBerubah;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam3 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            var s = gm.State;
            // Terkunci sebelum Malam 3; mulai Malam 3 pekarangan dipakai ritual, sumur, dan kejaran.
            pintuBelakang.SyaratBuka = () => GameManager.Instance.State.MalamKe >= 3;
            if (s.MalamKe != 3) return;
            berjalan = true;
            PakuDiSaka.PeringatanTampil = false;
            KeadaanSesuaiState(s);
            if (PetaScene.DiLuarRumah(s))   // kembali dari rumah Bu Sumi: AlurDesaMalam3 menaruh Raka di desa
            {
                diLuar = true;
                return;
            }
            kartu.HitamSeketika();
            // Pakde dulu: tertangkap sebelum kunjungannya (save lama) mengulang pembuka, bukan siuman di gudang.
            if (!TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang)) { s.BaruTertangkapMalam3 = false; StartCoroutine(Pembuka()); }
            else if (s.BaruTertangkapMalam3) { s.BaruTertangkapMalam3 = false; StartCoroutine(DiGudang()); }
            else if (TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi)) StartCoroutine(Pulang(s, true));
            else StartCoroutine(Lanjut());
        }

        // Isi rumah mengikuti state: awal malam, kembali dari rumah Bu Sumi, "Lanjutkan", atau muat ulang setelah tertangkap.
        void KeadaanSesuaiState(GameState s)
        {
            pakde.SetActive(false);
            buahTangan.SetActive(TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang));
            TampilkanPaku(s.MediaDitemukan[Kode.M2]);
            jeritanPertama = s.HalamanDiary[Kode.H3];  // sudah terjadi sebelum save ini
            petunjukKalender = s.HalamanDiary[Kode.H4];
            petunjukBuSumi = TujuanMalam.Sudah(s, TujuanMalam.CabutPaku);
            sosok.gameObject.SetActive(false);
        }

        void TampilkanPaku(bool ditemukan)
        {
            dempul.SetActive(!ditemukan);
            pakuSaka.SetActive(ditemukan);
        }

        void SaatBerubah(Perubahan p)
        {
            if (!berjalan) return;
            var s = State;
            // Game Story Malam 3 butir 4: di saka yang benar, tujuh paku berkarat tertutup dempul hitam.
            if (p == Perubahan.Media && s.MediaDitemukan[Kode.M2] && !pakuSaka.activeSelf)
            {
                TampilkanPaku(true);
                hud.Pikir("Paku lagi... berkarat, persis paku yang Ibu muntahkan kemarin.",
                    "Tiap jam berdentang Ibu menjerit, dan kompas berputar paling kencang di tiang ini. Paku-paku ini yang menyakiti Ibu.",
                    "Tapi jangan asal cabut. Bapak pasti pernah mencatat soal beginian. Aku cari catatannya di gudang.");
            }
            if (p == Perubahan.Diary && !petunjukKalender && s.HalamanDiary[Kode.H4])
            {
                petunjukKalender = true;
                hud.Pikir("Urutannya ikut hari. Aku cek kalender di dapur dulu, hari apa sekarang.");
            }
        }

        IEnumerator Pembuka()
        {
            sibuk = true;
            pemain.Pindah(titikKamarRaka);   // butir 19: Malam 3 dimulai di kamar Raka, tempat Malam 2 berakhir
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 3: Tujuh Paku di Tiang", KalenderJawa.NamaMalam(3) + "\n\n" + RingkasanMalam3 + "\n\n" + TujuanBab, 8f));
            yield return PakdeDatang(State);
            sibuk = false;
        }

        // Game Story Malam 3 butir 1: Pakde Darmo datang membawa buah, bersikap sangat peduli, lalu membujuk Raka menjual
        // tanah "untuk biaya rumah sakit". Raka menolak. Desain Bagian 5: adegan berskrip (dialog).
        IEnumerator PakdeDatang(GameState s)
        {
            suaraMotorDatang.Putar();
            suaraKetuk.Putar();
            pakde.SetActive(true);   // di emper, buah tangan di tangan
            yield return hud.PikirDanTunggu("Ada motor berhenti di depan, lalu pintu depan diketuk. Siapa yang datang?");
            yield return zona.TungguTamuDibukakan();
            pemain.Pindah(titikTamu);
            adegan.Mulai(bidikPakde);
            try
            {
                yield return dialog.MulaiDanTunggu(dialogPakde);   // efek: katanya:K4, tujuan:PakdeDatang
                yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
                pakde.SetActive(false);
                zona.TamuPergi();
                buahTangan.SetActive(true);   // buah tangan kini di meja ruang tengah
                suaraMotorPergi.Putar();
                // M3-2: Laras muncul sebentar di ruang tengah.
                laras.SetActive(true);
                pemain.Pindah(titikLaras);
                adegan.Bidik(bidikLaras);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogLarasSetelahPakde);
                yield return kartu.StartCoroutine(kartu.KeHitam());
                laras.SetActive(false);
                pemain.Pindah(titikKamarRaka);
            }
            finally
            {
                zona.TamuPergi();   // sudah dipanggil saat layar hitam; di sini hanya jika adegan terputus
                adegan.Selesai();
            }
            if (!TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang))
            {
                Debug.LogError("Dialog Pakde selesai tanpa efek tujuan:PakdeDatang; ditandai sekarang.", this);
                TujuanMalam.Selesaikan(s, TujuanMalam.PakdeDatang);
            }
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return hud.PikirDanTunggu("Bapak nyimpen apa di kotak sepatuku? Kotaknya ada di kamarku ini, aku cek.");
        }

        // M3-8: tertangkap, paku tertancap lagi dan tang kembali ke rak. Raka siuman di gudang menghadap rak tang.
        IEnumerator DiGudang()
        {
            sibuk = true;
            pemain.Pindah(titikGudang);
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return hud.PikirDanTunggu("Kepalaku pusing... Aku di gudang? Paku-paku itu tertancap lagi.",
                "Aku ambil tang lagi di rak. Kali ini urutannya harus benar: mulai Jumat.");
            sibuk = false;
        }

        // "Lanjutkan" atau muat ulang setelah tertangkap, sesudah Pakde pergi.
        IEnumerator Lanjut()
        {
            sibuk = true;
            pemain.Pindah(titikRuangTengah);
            yield return kartu.StartCoroutine(kartu.Kedip(2f));   // K64: tanpa teks; tujuan tetap di HUD
            sibuk = false;
        }

        // Hanya keluar yang diizinkan aturan pintu (sebelum ke Bu Sumi) yang dihitung: melangkah ke emper sesudah
        // berkunjung lalu masuk lagi tidak mengulang Pulang (checkpoint dan pikiran).
        void SaatKeluarRumah()
        {
            if (berjalan && PintuDepanRumah.AlasanTerkunci(State, false) == null) diLuar = true;
        }

        // Melangkah masuk lewat pintu depan (ZonaRumah sudah mengosongkan SceneAsal).
        void SaatMasukRumah()
        {
            if (!berjalan || !diLuar) return;
            diLuar = false;
            if (TujuanMalam.Sudah(State, TujuanMalam.KunjungiSumi)) StartCoroutine(Pulang(State, false));
        }

        // Kembali setelah berkunjung ke Bu Sumi (K17-B; desa dan rumah Bu Sumi tidak punya checkpoint), atau "Lanjutkan" sesudahnya.
        IEnumerator Pulang(GameState s, bool pindah)
        {
            sibuk = true;
            GameManager.Instance.SimpanCheckpoint(); // hasil kunjungan (kepercayaan, bahan, pintu tertutup) tidak hilang saat keluar gim
            if (pindah)
            {
                pemain.Pindah(titikPulang);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            if (!s.RitualDiketahui) yield return hud.PikirDanTunggu("Aku belum tahu cara menetralkan paku ini. Aku cari halaman buku harian Bapak di gudang.");
            else if (!RitualPenangkal.BahanLengkap(s)) yield return hud.PikirDanTunggu("Bahan ritualnya belum lengkap. Tempatnya tertulis di Halaman 4 buku harian Bapak.");
            else yield return hud.PikirDanTunggu("Bahan ritualnya sudah lengkap. Di anglo dapur, aku pegang medianya lalu bahannya satu per satu sesuai Halaman 4.");
            sibuk = false;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (!berjalan || sibuk || gm == null || gm.Dijeda || !zona.RakaDiDalam) return;   // di desa: seperti dulu, sutradara rumah diam
            var s = gm.State;
            if (s.MalamKe != 3 || s.Ending != Ending.Belum) return;
            if (sosokBerjalan) AturSosok();
            JamBerdentang(s);
            if (!jeritanPertama && s.HalamanDiary[Kode.H3])
            {
                StartCoroutine(JeritanPertama());
                return;
            }
            if (!petunjukBuSumi && TujuanMalam.Sudah(s, TujuanMalam.CabutPaku))
            {
                petunjukBuSumi = true;
                hud.Pikir("Paku ketujuh tercabut. Akhirnya... Ibu berhenti menjerit.",
                    "Aku teringat Bu Sumi, peracik jamu dekat jembatan. Aku ke rumahnya lewat pintu depan.");
            }
            if (sosokBerjalan || !TujuanMalam.MalamSelesai(s)) return;
            if (JamGim.SaatnyaObat(s))
            {
                if (!dialog.Terbuka && !hud.PikiranMenunggu) StartCoroutine(MomenObat(s));
                return;
            }
            if (!JamGim.ObatSelesai(s)) return;   // K19-A
            if (!gantiDimulai && PergantianMalam.BisaLanjut(s)) StartCoroutine(GantiMalam(s));
        }

        // Game Story Malam 3 butir 3: setiap kali jam dinding berdentang, Ibu menjerit seperti ditusuk (sampai paku dicabut).
        // Jam Malam 3 berhenti (desain 2026-12-12): dentang tiap DetikNyataPerJamGim detik main nyata sejak jeritan pertama.
        void JamBerdentang(GameState s)
        {
            if (!jeritanPertama || TujuanMalam.Sudah(s, TujuanMalam.CabutPaku)) return;
            detikDentang += Time.deltaTime;
            if (detikDentang < JamGim.DetikNyataPerJamGim) return;
            detikDentang = 0f;
            suaraDentang.Putar();
            suaraJerit.Putar();
            hud.Tampilkan("Jam berdentang. Ibu menjerit seperti ditusuk.");   // tiap jam: notifikasi saja, bukan pikiran yang menjeda
        }

        // Jeritan pertama setelah Halaman 3 dibaca (desain Bagian 5: adegan berskrip). Jam dentang berikutnya hanya bunyi.
        IEnumerator JeritanPertama()
        {
            sibuk = true;
            jeritanPertama = true;
            adegan.Mulai(bidikIbu);
            try
            {
                suaraDentang.Putar();
                suaraJerit.Putar();
                yield return Guncang.Posisi(ibu, LamaJerit, KuatJerit);
            }
            finally { adegan.Selesai(); }
            yield return hud.PikirDanTunggu("Setiap kali jam dinding berdentang, Ibu menjerit seperti ditusuk.",
                "Aku coba pakai kompas. Jarumnya mungkin berputar dekat salah satu tiang kayu besar di ruang tengah.");
            sibuk = false;
        }

        // Desain 2026-12-12: jam Malam 0-6 berhenti; setelah semua tujuan, cerita memajukannya ke 21.00 (JadwalObat lalu
        // mengingatkan lewat HP). Sekali per malam: sesudahnya jam 21.00 sehingga SaatnyaObat false.
        IEnumerator MomenObat(GameState s)
        {
            sibuk = true;
            adegan.Mulai();
            try
            {
                JamGim.Majukan(s, JamGim.Jam21 - s.MenitGim);
                yield return kartu.StartCoroutine(kartu.Kedip(2f));
            }
            finally { adegan.Selesai(); }
            yield return hud.PikirDanTunggu("Sudah jam sembilan. Waktunya obat Ibu.");
            sibuk = false;
        }

        // Game Story Malam 3: salah urutan membuat Sosok Santet muncul. Kondisi Ibu -5 sudah diberikan TujuhPaku.Cabut.
        void SaatPakuDicabut(HasilCabut hasil)
        {
            if (!berjalan) return;
            if (hasil == HasilCabut.Benar)
            {
                suaraCabut.Putar();
                return;
            }
            var gm = GameManager.Instance;
            hud.Pikir("Nggak mau lepas... salah urutan! Ibu mengerang dari kamarnya.",
                "Bodoh, bodoh... harusnya aku lebih teliti. Maaf, Bu.",
                "...Kenapa tengkukku dingin? Rasanya ada yang memperhatikan dari dapur.");
            if (KeEpilogJikaEnding(gm)) return;
            // K21-A: checkpoint sesudah penalti dan sebelum Sosok muncul (desain 2.6), supaya penalti dan paku yang sudah
            // dicabut tidak hilang saat tertangkap.
            gm.SimpanCheckpoint();
            if (!sosokBerjalan) SosokMuncul();
        }

        void SosokMuncul()
        {
            sosokBerjalan = true;
            sisaSosok = LamaSosok;
            suaraStinger.Putar();
            sosok.transform.SetPositionAndRotation(titikMunculSosok.position, titikMunculSosok.rotation);
            sosok.gameObject.SetActive(true);   // SosokSantet.OnEnable menaruhnya di NavMesh dan mulai berpatroli
            musikTegang.Putar();
            hud.Pikir("Gemerincing paku dari dapur! Aku harus sembunyi di lemari dan menahan napas.");
        }

        // Sosok pergi setelah LamaSosok detik waktu gim (berhenti saat jeda). Detak jantung selama Raka bersembunyi.
        void AturSosok()
        {
            if (pemain.Bersembunyi != detakBerbunyi)
            {
                detakBerbunyi = pemain.Bersembunyi;
                if (detakBerbunyi) suaraDetak.Putar();
                else suaraDetak.Hentikan();
            }
            sisaSosok -= Time.deltaTime;
            if (sisaSosok > 0f) return;
            sosokBerjalan = false;
            sosok.gameObject.SetActive(false);
            musikTegang.Hentikan();
            suaraDetak.Hentikan();
            detakBerbunyi = false;
            hud.Pikir("Gemerincing paku itu menjauh, lalu hilang. Aku lanjut mencabut paku, kali ini urutannya harus benar.");
        }

        void SaatTertangkap()
        {
            if (!sosokBerjalan) return;
            sosokBerjalan = false;
            StartCoroutine(Tertangkap());
        }

        // Desain 4.2: muat checkpoint (salah cabut terakhir, K21-A), lalu Kondisi Ibu -5. Scene dimuat ulang dari state itu.
        IEnumerator Tertangkap()
        {
            sibuk = true;
            var gm = GameManager.Instance;
            adegan.Mulai();
            musikTegang.Hentikan();
            suaraDetak.Hentikan();
            suaraStinger.Putar();
            yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
            gm.Tertangkap();
            // Jeda dilepas KameraAdegan.OnDisable saat scene dibongkar.
            gm.MuatScene(gm.SceneUntukState);
        }

        // Ending: muat Epilog (PetaScene.Untuk memilihnya saat Ending terisi).
        bool KeEpilogJikaEnding(GameManager gm)
        {
            if (gm.State.Ending == Ending.Belum) return false;
            gm.MuatScene(gm.SceneUntukState);
            return true;
        }

        IEnumerator GantiMalam(GameState s)
        {
            gantiDimulai = true;
            sibuk = true;
            var gm = GameManager.Instance;
            bool dimuat = false;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                PergantianMalam.Lanjut(s);        // Malam 4, Kondisi Ibu -12
                if (KeEpilogJikaEnding(gm))         // catatan 0B: -12 bisa langsung memicu ending
                {
                    dimuat = true;
                    yield break;
                }
                gm.SimpanAwalMalam();             // checkpoint awal Malam 4
                gm.MuatScene(gm.SceneUntukState);   // AlurMalam4 memulai Malam 4
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
