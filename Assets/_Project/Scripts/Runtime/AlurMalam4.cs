using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 4 di rumah keluarga (Game Story, Malam 4): pinjam tali dan pengait di pos ronda (pintu depan ke
    // Scene_Desa, AlurDesaMalam4), tarik bungkusan dari sumur (KerekanSumur), Sosok keluar dari arah sumur dan mengejar
    // (K29-A: lolos = masuk pintu belakang dapur), dua warga mengetuk pintu depan dan menuduh (K63), lalu obat dan pergantian malam. Plafon (NaikPlafon),
    // ritual, dan obat berjalan sendiri.
    public class AlurMalam4 : MonoBehaviour
    {
        // Game Story, Malam 4 dan Malam 5, "Ringkasan siang" (dikutip persis).
        const string RingkasanMalam4 =
            "Air sumur berbau busuk. Kabar bahwa keluarga Raka kena santet sudah menyebar ke seluruh desa.";
        const string TujuanBab = "Tujuan: Mengangkat apa yang ada di dasar sumur";

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataDialog dialogWargaMenuduh;   // efek katanya:K3 (Task 7)
        [SerializeField] DataDialog dialogLaras;          // K63: Laras membuka malam
        [SerializeField] Transform titikMulai, titikPulang, titikMunculSosok, titikWarga;   // titikWarga: bidikan pintu depan dari dalam
        [SerializeField] Transform titikDepanPintu;       // Raka di dalam pintu depan saat warga datang
        [SerializeField] Transform titikLaras, bidikLaras;
        [SerializeField] GameObject laras;                // Laras di ruang tengah (objek yang sama dengan Malam 3)
        [SerializeField] Renderer daunPintuDepan;         // disembunyikan selama warga di ambang (pintu terbuka)
        [SerializeField] GameObject emperDepan;           // lantai 4 x 2 m di luar pintu depan, hanya selama adegan warga
        [SerializeField] Transform titikSumur;            // halaman belakang dekat sumur: awal ulang kejaran
        [SerializeField] GameObject warga;                // dua warga di luar pintu depan; mati di luar adegan
        [SerializeField] KerekanSumur kerekan;
        [SerializeField] InteraktifAlur pintuDepan;
        [SerializeField] ZonaPemicu pintuBelakang;        // trigger di ambang pintu belakang dapur: lolos dari kejaran
        [SerializeField] PintuKamar daunPintuBelakang;
        [SerializeField] SosokSantet sosok;
        [SerializeField] PemutarTimeline cutsceneKejar;   // boleh kosong: Sosok langsung muncul
        [SerializeField] Suara suaraPintuDepan, suaraStinger, suaraDetak, musikTegang, suaraKetuk;

        bool berjalan, sibuk, petunjukObat, gantiDimulai, kejarBerjalan, detakBerbunyi;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            kerekan.BungkusanNaik += SaatBungkusanNaik;
            pintuDepan.Ditekan += SaatPintuDepan;
            pintuBelakang.Masuk += SaatMasukPintuBelakang;
            sosok.Menangkap += SaatTertangkap;
        }

        void OnDisable()
        {
            kerekan.BungkusanNaik -= SaatBungkusanNaik;
            pintuDepan.Ditekan -= SaatPintuDepan;
            pintuBelakang.Masuk -= SaatMasukPintuBelakang;
            sosok.Menangkap -= SaatTertangkap;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam4 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            var s = gm.State;
            if (s.MalamKe != 4) return;
            berjalan = true;
            kartu.HitamSeketika();
            sosok.gameObject.SetActive(false);
            warga.SetActive(false);
            laras.SetActive(false);
            hud.Kerekan(false, 0f, 0f);
            PerbaruiPromptPintu(s);
            // Checkpoint sebelum kejar (K29-A) menyimpan bungkusan sudah naik: kejaran diulang dari awal.
            if (TujuanMalam.Sudah(s, TujuanMalam.AmbilBungkusanSumur) && !TujuanMalam.Sudah(s, TujuanMalam.LolosKejaranSumur))
                StartCoroutine(Kejaran(dariCheckpoint: true));
            // shortcut: "sudah meminjam tali" dipakai sebagai tanda pulang dari desa (tanpa static); ke desa tanpa
            // meminjam lalu pulang menampilkan kartu pembuka lagi. Upgrade jika tim merasa mengganggu.
            else if (!Inventaris.Punya(s, Inventaris.TaliTambang)) StartCoroutine(Pembuka());
            else StartCoroutine(Pulang());
        }

        public bool SedangDikejar => kejarBerjalan;

        void PerbaruiPromptPintu(GameState s) =>
            pintuDepan.UbahPrompt(Inventaris.Punya(s, Inventaris.TaliTambang) ? "Keluar ke desa" : "Pergi ke pos ronda");

        IEnumerator Pembuka()
        {
            sibuk = true;
            pemain.Pindah(titikMulai);
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 4: Rambut di Dasar Sumur", KalenderJawa.NamaMalam(4) + "\n\n" + RingkasanMalam4 + "\n\n" + TujuanBab, 8f,
                tetapHitam: true));
            // K63: Laras bercerita soal air sumur dan Ibu yang muntah.
            adegan.Mulai();
            try
            {
                laras.SetActive(true);
                pemain.Pindah(titikLaras);
                adegan.Bidik(bidikLaras);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogLaras);
                yield return kartu.StartCoroutine(kartu.KeHitam());
                laras.SetActive(false);
                pemain.Pindah(titikMulai);
            }
            finally { adegan.Selesai(); }
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return hud.PikirDanTunggu("Tali dan pengait ada di pos ronda desa. Aku ke sana lewat pintu depan.");
            sibuk = false;
        }

        // Kembali dari desa (K26-A, boleh bolak-balik), "Lanjutkan", atau muat ulang.
        IEnumerator Pulang()
        {
            sibuk = true;
            pemain.Pindah(titikPulang);
            yield return kartu.StartCoroutine(kartu.DariHitam());
            if (Inventaris.Punya(State, Inventaris.Pengait) && !TujuanMalam.Sudah(State, TujuanMalam.AmbilBungkusanSumur))
                yield return hud.PikirDanTunggu("Tali dan pengait sudah ada. Aku ke sumur belakang lewat pintu dapur.");
            sibuk = false;
            // K38-A: checkpoint di antara lolos dan K3 tidak boleh melewatkan adegan warga.
            if (TujuanMalam.Sudah(State, TujuanMalam.LolosKejaranSumur) && !State.KatanyaDiketahui[Kode.K3])
                yield return WargaMenuduh(baruLolos: false);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (!berjalan || gm == null || gm.Dijeda) return;
            hud.Kerekan(kerekan.Menarik, kerekan.Progres, kerekan.Kecepatan);
            var s = gm.State;
            if (sibuk || s.MalamKe != 4 || s.Ending != Ending.Belum) return;
            if (kejarBerjalan) AturDetak();
            if (kejarBerjalan || !TujuanMalam.MalamSelesai(s)) return;
            if (!JamGim.ObatSelesai(s))
            {
                if (!petunjukObat)
                {
                    petunjukObat = true;
                    hud.Pikir($"Obat Ibu pukul {JamGim.Format(JamGim.MulaiJendelaObat(4))}. Aku tunggu di kursi kamar Ibu saja.");
                }
                return;
            }
            if (!gantiDimulai && PergantianMalam.BisaLanjut(s)) StartCoroutine(GantiMalam(s));
        }

        // Dipanggil KerekanSumur saat bungkusan sampai di atas pada tempo aman.
        void SaatBungkusanNaik()
        {
            if (!berjalan) return;
            var s = State;
            if (!s.MediaDitemukan[Kode.M3]) MediaSantet.Temukan(s, Kode.M3);   // M3 otomatis terfoto
            TujuanMalam.Selesaikan(s, TujuanMalam.AmbilBungkusanSumur);
            hud.Pikir("Rambut putih panjang... siapa yang menaruh ini di sumur kami?",
                "Bungkusan kain hitam berisi gumpalan rambut dan tanah. Ini media santet ketiga.");
            StartCoroutine(Kejaran(dariCheckpoint: false));
        }

        // K29-A dan desain 2.6: checkpoint dulu, cutscene pendek, lalu Sosok keluar dari arah sumur.
        IEnumerator Kejaran(bool dariCheckpoint)
        {
            sibuk = true;
            var gm = GameManager.Instance;
            if (dariCheckpoint)
            {
                pemain.Pindah(titikSumur);   // ulang di sumur: titikPulang terlalu dekat zona Lolos
                daunPintuBelakang.AturLangsung(true);   // terbuka seperti saat Raka keluar ke sumur
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            else gm.SimpanCheckpoint();
            if (cutsceneKejar != null)
            {
                adegan.Mulai();
                try { yield return cutsceneKejar.PutarDanTunggu(); }
                finally { adegan.Selesai(); }
            }
            suaraStinger.Putar();
            sosok.transform.SetPositionAndRotation(titikMunculSosok.position, titikMunculSosok.rotation);
            sosok.gameObject.SetActive(true);   // Kejar dipicu PerilakuSantet saat Sosok melihat/mendengar Raka
            musikTegang.Putar();
            kejarBerjalan = true;
            hud.Pikir("Gemerincing paku dari arah sumur... Dia di sini!",
                "Aku harus lari ke pintu belakang dapur!");
            sibuk = false;
        }

        void AturDetak()
        {
            if (pemain.Bersembunyi == detakBerbunyi) return;
            detakBerbunyi = pemain.Bersembunyi;
            if (detakBerbunyi) suaraDetak.Putar();
            else suaraDetak.Hentikan();
        }

        void SaatMasukPintuBelakang()
        {
            if (!berjalan || !kejarBerjalan) return;
            kejarBerjalan = false;
            sosok.gameObject.SetActive(false);
            musikTegang.Hentikan();
            suaraDetak.Hentikan();
            detakBerbunyi = false;
            TujuanMalam.Selesaikan(State, TujuanMalam.LolosKejaranSumur);
            StartCoroutine(WargaMenuduh(baruLolos: true));
        }

        // Game Story Malam 4 dan K63: warga yang mendengar keributan mengetuk pintu depan, melihat bungkusan, dan menuduh
        // Bu Sumi (K3).
        IEnumerator WargaMenuduh(bool baruLolos)
        {
            sibuk = true;
            if (baruLolos) yield return hud.PikirDanTunggu("Aku lolos... Gemerincing paku itu sudah hilang.");
            suaraKetuk.Putar();
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                warga.SetActive(true);
                emperDepan.SetActive(true);
                daunPintuDepan.enabled = false;   // Raka membukakan pintu depan
                pemain.Pindah(titikDepanPintu);
                adegan.Bidik(titikWarga);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                if (dialogWargaMenuduh != null) yield return dialog.MulaiDanTunggu(dialogWargaMenuduh);
                else Debug.LogError("AlurMalam4: dialogWargaMenuduh belum diisi.", this);
                yield return kartu.StartCoroutine(kartu.KeHitam());
            }
            finally
            {
                warga.SetActive(false);
                emperDepan.SetActive(false);
                daunPintuDepan.enabled = true;
                adegan.Selesai();
            }
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return hud.PikirDanTunggu("Bungkusan itu harus kunetralkan. Aku pegang bungkusannya, lalu ke anglo dapur.");
            sibuk = false;
        }

        void SaatTertangkap()
        {
            if (!kejarBerjalan) return;
            kejarBerjalan = false;
            StartCoroutine(Tertangkap());
        }

        // Desain 4.2: muat checkpoint sebelum kejar, lalu Kondisi Ibu -5.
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

        // K26-A: pintu depan ke pos ronda kapan saja di Malam 4, kecuali saat dikejar.
        void SaatPintuDepan()
        {
            if (!berjalan || sibuk) return;
            if (kejarBerjalan) hud.Pikir("Gemerincing paku masih terdengar. Aku jangan keluar sekarang.");
            else StartCoroutine(KeDesa());
        }

        IEnumerator KeDesa()
        {
            sibuk = true;
            adegan.Mulai();
            suaraPintuDepan.Putar();
            yield return kartu.StartCoroutine(kartu.KeHitam());
            GameManager.Instance.MuatScene(PetaScene.Desa);   // AlurDesaMalam4 menaruh Raka di depan rumah keluarga
        }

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
                PergantianMalam.Lanjut(s);        // Malam 5, Kondisi Ibu -12
                if (KeEpilogJikaEnding(gm))
                {
                    dimuat = true;
                    yield break;
                }
                gm.SimpanAwalMalam();             // checkpoint awal Malam 5
                gm.MuatScene(gm.SceneUntukState);
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }
        }
    }
}
