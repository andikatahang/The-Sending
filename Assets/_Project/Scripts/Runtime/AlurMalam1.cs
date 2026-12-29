using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 1 (Game Story, Malam 1): kartu bab, aktivitas berurutan (tas, mandi, masak, makan, tidur),
    // terbangun pukul 23.00, adegan dari ambang pintu kamar Ibu, listrik padam, saklar, tutorial memotret, penutup bab, kursi.
    // Obat (PemberiObat, JadwalObat) dan gembok (LemariAyah) berjalan sendiri.
    public class AlurMalam1 : MonoBehaviour
    {
        const float LamaKejang = 2.5f;
        // Nama SignalAsset di Timeline Malam1_Cutscene23 (PembuatRumahKeluarga memakai konstanta yang sama).
        public const string SinyalKejang = "Kejang", SinyalPaku = "Paku";

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataDialog dialogPenutup;
        [SerializeField] Transform titikMulai, titikBangun, bidikAmbang, ibu;
        [SerializeField] ZonaPemicu zonaAmbang;
        [SerializeField] PintuKamar pintuIbu;   // pintu kamar mulai tertutup; kamera adegan 23.00 berdiri di ambangnya
        [SerializeField] PemberiObat pemberiObat;
        [SerializeField] KursiTunggu kursi;
        [SerializeField] PemutarTimeline timeline23;
        [SerializeField] GameObject larasRuangTengah, larasDuduk, larasBerdoa, paku, darah, teplok;
        // Aktivitas: benda hanya berprompt saat gilirannya (InteraktifAlur.Aktif).
        [SerializeField] InteraktifAlur bak, kompor, larasMakan, ranjang, saklar;
        [SerializeField] TempatTaruh tas;
        // Mangkuk mi dibawa satu per satu: dapur (dekat kompor) ke meja ruang tengah, lalu kembali sesudah makan.
        [SerializeField] TempatTaruh[] mangkukDapur = new TempatTaruh[0], mangkukMeja = new TempatTaruh[0];
        [SerializeField] Transform titikSofa, bidikSofa;
        // Sejak Bidan pamit sampai diajak makan, Laras menunggu di kamarnya (berdiri menghadap pintu).
        [SerializeField] Transform titikLarasKamar;
        [SerializeField] GameObject rakaDuduk;   // pemain tanpa tubuh: Raka duduk di sofa hanya untuk bidikan makan
        [SerializeField] DataDialog dialogAjakMakan, dialogMakan, dialogPanik, dialogIbuDiam, dialogListrik, dialogTeplok;
        [SerializeField] Light[] lampuListrik = new Light[0];
        [SerializeField] Suara suaraBatuk, suaraPaku, suaraListrik, suaraLangkah, musikDrone;   // tanpa bisikan doa: suara tokoh ditunda

        bool berjalan, sibuk, penutupSudah, sudahMasak, obatDiumumkan;   // shortcut: sudahMasak tidak disimpan, kompor ulang setelah Lanjutkan
        bool bangunMulai, cutsceneMulai, padamBerjalan, padamSelesai, ibuDiamSudah, ibuBicara;
        Vector3 posLarasTengah;
        Quaternion rotLarasTengah;

        void Awake()
        {
            foreach (var b in new[] { bak, kompor, larasMakan, ranjang, saklar }) b.Aktif = false;   // Prolog: belum waktunya
            larasRuangTengah.transform.GetPositionAndRotation(out posLarasTengah, out rotLarasTengah);
        }

        void OnEnable()
        {
            timeline23.Sinyal += SaatSinyal;
            tas.Berubah += SaatTas;
            foreach (var m in mangkukDapur) m.Berubah += SaatMangkuk;
            foreach (var m in mangkukMeja) m.Berubah += SaatMangkuk;
            bak.Ditekan += SaatMandi;
            kompor.Ditekan += SaatMasak;
            larasMakan.Ditekan += SaatMakan;
            ranjang.Ditekan += SaatRanjang;
            saklar.Ditekan += SaatSaklar;
            pemberiObat.Sela = SelaIbu;
        }

        void OnDisable()
        {
            timeline23.Sinyal -= SaatSinyal;
            tas.Berubah -= SaatTas;
            foreach (var m in mangkukDapur) m.Berubah -= SaatMangkuk;
            foreach (var m in mangkukMeja) m.Berubah -= SaatMangkuk;
            bak.Ditekan -= SaatMandi;
            kompor.Ditekan -= SaatMasak;
            larasMakan.Ditekan -= SaatMakan;
            ranjang.Ditekan -= SaatRanjang;
            saklar.Ditekan -= SaatSaklar;
            pemberiObat.Sela = null;
        }

        void SaatSinyal(string nama)
        {
            switch (nama)
            {
                case SinyalKejang: suaraBatuk.Putar(); StartCoroutine(Kejang()); break;
                case SinyalPaku: darah.SetActive(true); paku.SetActive(true); suaraPaku.Putar(); break;
                default: Debug.LogWarning($"AlurMalam1: sinyal tidak dikenal '{nama}'.", this); break;
            }
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam1 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            tas.Terisi = gm.State.MalamKe >= 2;   // Prolog: tas masih dibawa Raka
            if (gm.State.MalamKe == 1)
            {
                kartu.HitamSeketika();   // "Lanjutkan" di Malam 1
                Mulai();
            }
        }

        // Dipanggil saat layar hitam: dari akhir Prolog, atau saat scene dimuat di Malam 1.
        public void Mulai()
        {
            if (berjalan) return;
            berjalan = true;
            StartCoroutine(Pembuka());
        }

        IEnumerator Pembuka()
        {
            sibuk = true;
            pemain.Pindah(titikMulai);
            SiapkanMangkuk(GameManager.Instance.State);
            if (!TujuanMalam.Sudah(GameManager.Instance.State, TujuanMalam.MakanBersama)) LarasKeKamar();
            obatDiumumkan = GameManager.Instance.State.ObatSudahDiberikan;
            // Save yang dibuat setelah cutscene (tombol uji F5): rumah langsung dalam keadaan sesudahnya.
            var st = GameManager.Instance.State;
            if (TujuanMalam.Sudah(st, TujuanMalam.Cutscene23))
            {
                KeadaanSetelahAdegan();
                if (TujuanMalam.Sudah(st, TujuanMalam.NyalakanListrik)) { Padamkan(); padamSelesai = true; }
                else StartCoroutine(PadamSetelahAdegan());   // padam dan langkah di atap belum sempat terjadi
            }
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 1: Paku Pertama",
                "Malam Rabu Wage\n\nTujuan: Mengenal rumah, memberi obat, dan mencari tahu apa yang terjadi", 5f));
            sibuk = false;
            if (!TujuanMalam.Sudah(st, TujuanMalam.TaruhTas))   // Raka masih di samping ranjang Ibu
                yield return hud.PikirDanTunggu("Ya sudah, aku simpan tas dan bebersih dulu ya, Bu.");
            hud.Tampilkan("Obat Ibu diberikan malam nanti, sesudah urusan rumah beres.");   // jam tidak tampil di HUD sebelum Malam 7
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (!berjalan || sibuk || gm == null || gm.Dijeda) return;
            var s = gm.State;
            if (s.MalamKe != 1 || s.Ending != Ending.Belum) return;

            SelarasAktivitas(s);
            if (!obatDiumumkan && s.ObatSudahDiberikan)
            {
                obatDiumumkan = true;
                hud.Pikir("Ibu sudah minum obat. Aku istirahat sebentar di kamarku.");
            }
            if (JamGim.SaatnyaObat(s))   // semua langkah sebelum tidur selesai
            {
                if (!dialog.Terbuka && !hud.PikiranMenunggu) StartCoroutine(MomenObat(s));
                return;
            }
            if (!TujuanMalam.Sudah(s, TujuanMalam.Cutscene23))
            {
                if (TujuanMalam.Sudah(s, TujuanMalam.Tidur)) MulaiBangun();   // save/checkpoint sesudah tidur
                // Dicek tiap frame, bukan hanya saat masuk: Raka yang sudah berdiri di ambang juga memicu adegan.
                if (bangunMulai && !cutsceneMulai && zonaAmbang.Berisi(pemain)) StartCoroutine(Cutscene23(s));
                return;
            }
            if (!TujuanMalam.Sudah(s, TujuanMalam.PotretPaku) || !TujuanMalam.Sudah(s, TujuanMalam.NyalakanListrik)) return;
            if (!penutupSudah) StartCoroutine(Penutup());
            else if (PergantianMalam.BisaLanjut(s)) StartCoroutine(GantiMalam(s));
        }

        // Benda aktivitas berprompt hanya saat gilirannya (spec 5.2 "Aturan urutan"); sebelum itu tanpa prompt.
        void SelarasAktivitas(GameState s)
        {
            var id = TujuanMalam.BerikutnyaBelumSelesai(s);
            var modeTas = id == TujuanMalam.TaruhTas ? TempatTaruh.Cara.Taruh : TempatTaruh.Cara.Mati;
            if (tas.Mode != modeTas) tas.Mode = modeTas;
            if (!tas.Terisi && TujuanMalam.Sudah(s, TujuanMalam.TaruhTas)) tas.Terisi = true;
            bak.Aktif = id == TujuanMalam.Mandi;
            kompor.Aktif = id == TujuanMalam.SajikanMakan && !sudahMasak;
            larasMakan.Aktif = id == TujuanMalam.MakanBersama;
            ranjang.Aktif = TujuanMalam.Sudah(s, TujuanMalam.BereskanMangkuk) && !TujuanMalam.Sudah(s, TujuanMalam.Tidur);
            saklar.Aktif = id == TujuanMalam.NyalakanListrik && padamSelesai;
            bool saji = id == TujuanMalam.SajikanMakan && sudahMasak, beres = id == TujuanMalam.BereskanMangkuk;
            var dapur = saji ? TempatTaruh.Cara.Ambil : beres ? TempatTaruh.Cara.Taruh : TempatTaruh.Cara.Mati;
            var meja = saji ? TempatTaruh.Cara.Taruh : beres ? TempatTaruh.Cara.Ambil : TempatTaruh.Cara.Mati;
            foreach (var m in mangkukDapur) if (m.Mode != dapur) m.Mode = dapur;
            foreach (var m in mangkukMeja) if (m.Mode != meja) m.Mode = meja;
        }

        // Lanjutkan: langkah mangkuk yang setengah jalan diulang dari awal (mangkuk di tangan dibuang).
        void SiapkanMangkuk(GameState s)
        {
            if (Inventaris.Punya(s, Inventaris.MangkukMie)) Inventaris.Hapus(s, Inventaris.MangkukMie);
            bool saji = TujuanMalam.Sudah(s, TujuanMalam.SajikanMakan), beres = TujuanMalam.Sudah(s, TujuanMalam.BereskanMangkuk);
            foreach (var m in mangkukMeja) m.Terisi = saji && !beres;
            foreach (var m in mangkukDapur) m.Terisi = beres;
        }

        static bool SemuaTerisi(TempatTaruh[] tempat)
        {
            foreach (var t in tempat) if (!t.Terisi) return false;
            return true;
        }

        void SaatMangkuk()
        {
            var s = GameManager.Instance.State;
            var id = TujuanMalam.BerikutnyaBelumSelesai(s);
            if (id == TujuanMalam.SajikanMakan && SemuaTerisi(mangkukMeja))
            {
                TujuanMalam.Selesaikan(s, TujuanMalam.SajikanMakan);
                hud.Pikir("Mi sudah siap di meja. Aku panggil Laras makan.");
            }
            else if (id == TujuanMalam.BereskanMangkuk && SemuaTerisi(mangkukDapur))
            {
                TujuanMalam.Selesaikan(s, TujuanMalam.BereskanMangkuk);
                if (!TujuanMalam.Sudah(s, TujuanMalam.BukaLemari))
                    hud.Pikir("Kata Laras, lemari Bapak di kamar Ibu harus dibuka. Aku lihat sekarang.");
            }
        }

        void SaatTas() => StartCoroutine(Aktivitas(TujuanMalam.TaruhTas, 5f,
            "Kamarku masih sama seperti waktu aku berangkat kuliah. Cuma lebih berdebu.",
            "Badanku lengket semua habis perjalanan. Mandi dulu."));

        void SaatMandi()
        {
            if (GameManager.Instance.State.MalamKe != 1) return;   // Malam 4-5: bak yang sama dipakai AktivitasRumah
            StartCoroutine(Aktivitas(TujuanMalam.Mandi, 20f,
                "Segar juga. Tapi kepalaku masih penuh soal Ibu.",
                "Perutku keroncongan. Dari siang belum makan. Laras pasti juga belum. Aku masak mi di dapur."));
        }

        void SaatMasak() => StartCoroutine(Aktivitas(null, 15f,
            "Mi sudah matang. Aku bawa ke meja ruang tengah, satu-satu."));

        // Satu aktivitas: layar hitam sebentar, jam maju, lalu monolog. id null = bagian masak.
        IEnumerator Aktivitas(string id, float menit, params string[] monolog)
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                JamGim.LompatAktivitas(s, menit);
                if (id != null) TujuanMalam.Selesaikan(s, id);
                else
                {
                    sudahMasak = true;
                    foreach (var m in mangkukDapur) m.Terisi = true;   // dua mangkuk di meja dapur dekat kompor
                }
                yield return kartu.StartCoroutine(kartu.Kedip(2f));
            }
            finally { adegan.Selesai(); sibuk = false; }
            yield return hud.PikirDanTunggu(monolog);
        }

        // Dipanggil AlurPrologRumah saat Bidan pamit (layar hitam) dan saat Malam 1 dimulai sebelum makan.
        public void LarasKeKamar() => larasRuangTengah.transform.SetPositionAndRotation(titikLarasKamar.position, titikLarasKamar.rotation);

        // Makan bersama: Raka mengajak Laras di kamarnya, layar hitam, Raka dan Laras di sofa, dialog, kartu +30 menit, lalu kembali. Mangkuk tetap di meja.
        void SaatMakan() => StartCoroutine(Makan());

        IEnumerator Makan()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                yield return dialog.MulaiDanTunggu(dialogAjakMakan);
                yield return kartu.StartCoroutine(kartu.KeHitam());
                larasRuangTengah.SetActive(false);   // Laras berdiri diganti Laras duduk di sofa
                larasDuduk.SetActive(true);
                rakaDuduk.SetActive(true);
                pemain.Pindah(titikSofa);
                adegan.Bidik(bidikSofa);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogMakan);
                JamGim.LompatAktivitas(s, 30f);
                yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
                larasDuduk.SetActive(false);
                rakaDuduk.SetActive(false);
                larasRuangTengah.transform.SetPositionAndRotation(posLarasTengah, rotLarasTengah);   // Laras kembali ke ruang tengah
                larasRuangTengah.SetActive(true);
                TujuanMalam.Selesaikan(s, TujuanMalam.MakanBersama);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            finally { adegan.Selesai(); sibuk = false; }
            yield return hud.PikirDanTunggu("Laras kelihatan lega ada aku di rumah.",
                "Mangkuknya kubawa kembali ke dapur dulu.");
        }

        void SaatRanjang()
        {
            var s = GameManager.Instance.State;
            if (!TujuanMalam.Sudah(s, TujuanMalam.BukaLemari))
                hud.Pikir("Jangan tidur dulu. Lemari Bapak di kamar Ibu belum kubuka. Kodenya pasti di tempat gelap, aku senter sekeliling rumah.");
            else if (!JamGim.ObatSelesai(s))
                hud.Pikir("Nanti dulu. Obat Ibu belum kuberikan.");
            else StartCoroutine(Tidur());
        }

        // Desain 2026-12-12: jam Malam 0-6 berhenti; cerita memajukannya ke 21.00 (JadwalObat lalu mengingatkan lewat HP).
        // Sekali per malam: sesudahnya jam 21.00 sehingga SaatnyaObat false.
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

        IEnumerator Tidur()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                TujuanMalam.Selesaikan(s, TujuanMalam.Tidur);
                JamGim.TidurSampai23(s);
                yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
                LarasKeKamarIbu();
                pemain.Pindah(titikBangun);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            finally { adegan.Selesai(); sibuk = false; }
            MulaiBangun();
        }

        // Dipanggil setelah tidur (atau saat save sesudah tidur dimuat): batuk, teriakan Laras dari kamar Ibu.
        // Pemain bebas bergerak selama dialog itu; berada di zona ambang pintu kamar Ibu memicu Cutscene23 (Update).
        public void MulaiBangun()
        {
            if (bangunMulai || TujuanMalam.Sudah(GameManager.Instance.State, TujuanMalam.Cutscene23)) return;
            bangunMulai = true;
            StartCoroutine(Bangun());
        }

        IEnumerator Bangun()
        {
            pemain.Pindah(titikBangun);
            LarasKeKamarIbu();
            suaraBatuk.Putar();
            // Tanpa jeda dan lanjut sendiri: Raka boleh langsung berlari ke kamar Ibu (adegan menutup dialog ini).
            while (dialog.Terbuka && !cutsceneMulai) yield return null;
            if (cutsceneMulai || !dialog.Mulai(dialogPanik, jeda: false, otomatis: true)) yield break;
            while (dialog.Terbuka && !cutsceneMulai) yield return null;
            // Tunggu panel dan kartu bebas di sini: PikirDanTunggu membuka pikiran di frame yang sama jika keduanya bebas,
            // jadi pikiran tidak pernah terbuka setelah Cutscene23 dimulai.
            while ((dialog.Terbuka || kartu.Tampil) && !cutsceneMulai) yield return null;
            if (cutsceneMulai) yield break;
            yield return hud.PikirDanTunggu("Ibu?! Itu suara Laras! Aku harus ke kamar Ibu sekarang.");
        }

        // Laras sudah di samping ranjang Ibu saat Raka terbangun.
        void LarasKeKamarIbu()
        {
            larasRuangTengah.SetActive(false);
            larasBerdoa.SetActive(true);
        }

        // Game Story: Ibu kejang lalu memuntahkan darah dan paku berkarat. Adegan sekitar 2,5 detik dari ambang pintu
        // (Timeline Malam1_Cutscene23: sinyal Kejang dan Paku). Listrik padam sesudahnya (PadamSetelahAdegan).
        IEnumerator Cutscene23(GameState s)
        {
            sibuk = true;
            cutsceneMulai = true;
            dialog.TutupTanpaJeda();   // teriakan Laras atau pikiran Raka yang masih tampil
            adegan.Mulai(bidikAmbang);
            pintuIbu.AturLangsung(true);
            try
            {
                LarasKeKamarIbu();   // Laras berlutut menangis di samping ranjang
                musikDrone.Putar();
                yield return timeline23.PutarDanTunggu();
                KeadaanSetelahAdegan();        // juga menjadi cadangan jika ada sinyal yang tidak terpicu
            }
            finally { adegan.Selesai(); sibuk = false; }
            TujuanMalam.Selesaikan(s, TujuanMalam.Cutscene23);
            yield return hud.PikirDanTunggu("Ibu... Ya Allah, Ibu muntah darah.", "Itu... paku? Ada paku di darahnya.");
            StartCoroutine(PadamSetelahAdegan());
        }

        // E pada Ibu setelah adegan, sebelum listrik padam: Ibu tidak menjawab.
        bool SelaIbu()
        {
            var s = GameManager.Instance.State;
            if (s.MalamKe != 1 || !TujuanMalam.Sudah(s, TujuanMalam.Cutscene23) || TujuanMalam.Sudah(s, TujuanMalam.NyalakanListrik)
                || sibuk || ibuDiamSudah || ibuBicara) return false;   // sibuk: urutan padam berjalan, E jatuh ke perilaku obat biasa
            StartCoroutine(IbuDiam());
            return true;
        }

        IEnumerator IbuDiam()
        {
            ibuBicara = true;
            try { yield return dialog.MulaiDanTunggu(dialogIbuDiam); }
            finally { ibuBicara = false; ibuDiamSudah = true; }
        }

        // Padam setelah dialog Ibu atau 3 detik waktu gim (urutan GS: padam, lalu langkah di atap).
        IEnumerator PadamSetelahAdegan()
        {
            if (padamBerjalan) yield break;
            padamBerjalan = true;
            while (sibuk) yield return null;
            for (float t = 0f; t < 3f && !ibuDiamSudah; t += Time.deltaTime) yield return null;
            while (ibuBicara) yield return null;
            sibuk = true;
            try
            {
                suaraBatuk.Hentikan();
                suaraListrik.Putar();
                foreach (var lampu in lampuListrik) lampu.enabled = false;
                yield return Tunggu(1.5f);
                suaraLangkah.Putar();
                yield return Tunggu(2f);
                yield return dialog.MulaiDanTunggu(dialogListrik);
                yield return hud.PikirDanTunggu("Tadi itu... langkah di atap? Ah, nanti dulu. Aku harus menyalakan listrik lagi di kotak saklar.");
                padamSelesai = true;
            }
            finally { sibuk = false; }
        }

        // Tunggu dalam waktu gim (berhenti saat jeda); tanpa WaitForSeconds.
        static IEnumerator Tunggu(float detik)
        {
            for (float t = 0f; t < detik; t += Time.deltaTime) yield return null;
        }

        void SaatSaklar()
        {
            if (!sibuk) StartCoroutine(Saklar());
        }

        // Lampu menyala sekitar 1 detik, berkedip tiga kali, lalu padam lagi. Raka kembali ke kamar Ibu; di ambang pintunya
        // Laras mengajak menyalakan lilin.
        IEnumerator Saklar()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            try
            {
                void Lampu(bool nyala) { foreach (var l in lampuListrik) l.enabled = nyala; }
                suaraListrik.Putar();
                Lampu(true);
                yield return Tunggu(1f);
                for (int i = 0; i < 3; i++)
                {
                    Lampu(false);
                    yield return Tunggu(0.15f);
                    Lampu(true);
                    yield return Tunggu(0.15f);
                }
                Lampu(false);
                suaraListrik.Putar();
                hud.Pikir("Listriknya tidak mau nyala. Aku kembali ke kamar Ibu.");
                hud.TujuanSementara = "Kembali ke kamar Ibu";
                while (!zonaAmbang.Berisi(pemain)) yield return null;
                hud.TujuanSementara = null;
                yield return dialog.MulaiDanTunggu(dialogTeplok);
                Padamkan();
                TujuanMalam.Selesaikan(s, TujuanMalam.NyalakanListrik);
                if (!TujuanMalam.Sudah(s, TujuanMalam.PotretPaku))
                {
                    yield return hud.PikirDanTunggu("Paku itu... aku harus memotretnya pakai kamera HP. Nggak ada yang bakal percaya kalau nggak ada buktinya.");
                }
            }
            finally { sibuk = false; hud.TujuanSementara = null; }
        }

        // Pengganti animasi kejang sampai model Mixamo datang: tubuh Ibu berguncang.
        IEnumerator Kejang()
        {
            var awal = ibu.localRotation;
            for (float t = 0f; t < LamaKejang; t += Time.unscaledDeltaTime)
            {
                ibu.localRotation = awal * Quaternion.Euler(Random.Range(-6f, 6f), 0f, Random.Range(-6f, 6f));
                yield return null;
            }
            ibu.localRotation = awal;
        }

        void KeadaanSetelahAdegan()
        {
            darah.SetActive(true);
            paku.SetActive(true);
            LarasKeKamarIbu();   // Laras menangis sambil berdoa di samping ranjang
        }

        void Padamkan()
        {
            foreach (var lampu in lampuListrik) lampu.enabled = false;
            teplok.SetActive(true);
        }

        IEnumerator Penutup()
        {
            sibuk = true;
            penutupSudah = true;
            try
            {
                yield return dialog.MulaiDanTunggu(dialogPenutup);
                adegan.Mulai();
                try
                {
                    yield return kartu.StartCoroutine(kartu.KeHitam());
                    larasBerdoa.SetActive(false);   // Laras ke kamarnya
                    yield return kartu.StartCoroutine(kartu.DariHitam());
                }
                finally { adegan.Selesai(); }
                kursi.IstirahatDibuka = true;
                yield return hud.PikirDanTunggu("Aku tidur di kursi dekat ranjang Ibu saja, supaya bisa menjaganya.");
            }
            finally { sibuk = false; }
        }

        IEnumerator GantiMalam(GameState s)
        {
            sibuk = true;
            var gm = GameManager.Instance;
            bool dimuat = false;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                musikDrone.Hentikan();
                PergantianMalam.Lanjut(s);        // Malam 2, Kondisi Ibu -12
                if (s.Ending != Ending.Belum)     // catatan 0B: -12 bisa langsung memicu ending
                {
                    gm.MuatScene(gm.SceneUntukState);   // Epilog
                    dimuat = true;
                    yield break;
                }
                gm.SimpanAwalMalam();             // checkpoint awal Malam 2
                // Rumah dimuat ulang untuk Malam 2: lampu menyala lagi, paku dan teplok hilang. Kartu bab ditampilkan AlurMalam2.
                gm.MuatScene(gm.SceneUntukState);
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
