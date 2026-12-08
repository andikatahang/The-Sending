using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Sidang Warga di Scene_Desa pada Malam 6 (Game Story, Malam 6): warga berobor di depan rumah Bu Sumi,
    // tiga tuduhan dijawab lewat pilihan dialog (bukti Papan Bukti), lalu cabang berhasil (obor turun, Malam 7)
    // atau gagal (rumah dibakar, langsung ending Fitnah).
    // Aturan di JalannyaSidang (Core); sutradara hanya mengurutkan. Gerbang desa Malam 6 diurus AlurDesaMalam5.
    public class AlurDesaMalam6 : MonoBehaviour
    {
        public const string SinyalObor = "Obor", SinyalApi = "Api", SinyalTurunkanObor = "TurunkanObor";

        // Game Story, Malam 6 (dikutip persis).
        static readonly string[] Tuduhan =
        {
            "\"Rambut di sumur itu rambut Mbok Sumi!\"",
            "\"Dia dendam sama keluargamu sejak suaminya mati!\"",
            "\"Siapa lagi yang ngerti ilmu begituan di desa ini?\"",
        };

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataJurnal jurnal;
        [SerializeField] GameObject kerumunan, buSumi;
        [SerializeField] Light[] lampuObor;
        [SerializeField] PuingRumahSumi rumahSumi;
        [SerializeField] GameObject api;
        [SerializeField] Transform titikSidang, bidikKerumunan, bidikBuSumi, bidikRumah;
        [SerializeField] PemutarTimeline timelineDatang, timelineBerhasil, timelineGagal;
        [SerializeField] DataDialog dialogPembuka, dialogBerhasil, dialogGagal, dialogDiam, dialogMenuduh;
        [SerializeField] DataDialog[] dialogTuduhan = new DataDialog[3], dialogBenar = new DataDialog[3], dialogSalah = new DataDialog[3];
        [SerializeField] Suara suaraKerumunan, suaraTeriak, suaraApi, musik;
        [SerializeField] ZonaRumah zona;   // Raka keluar rumah = mendengar keributan, sidang dimulai

        bool berjalan, mulai;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            zona.Keluar += SaatKeluarRumah;
            timelineDatang.Sinyal += SaatSinyal;
            timelineBerhasil.Sinyal += SaatSinyal;
            timelineGagal.Sinyal += SaatSinyal;
        }

        void OnDisable()
        {
            zona.Keluar -= SaatKeluarRumah;
            timelineDatang.Sinyal -= SaatSinyal;
            timelineBerhasil.Sinyal -= SaatSinyal;
            timelineGagal.Sinyal -= SaatSinyal;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            kerumunan.SetActive(false);
            api.SetActive(false);
            if (gm == null || gm.State.MalamKe != 6) return;
            berjalan = true;
            if (!SidangWarga.SaatnyaSidang(gm.State)) return;
            kartu.HitamSeketika();
            StartCoroutine(Sidang(true));   // datang dari scene lain (layar hitam)
        }

        void Update()
        {
            var gm = GameManager.Instance;
            // Raka keluar rumah, atau jam mencapai 21.00 (Batas(6)) saat Raka masih di dalam: sidang tetap mulai, tidak macet.
            if (berjalan && !mulai && gm != null && !gm.Dijeda && SidangWarga.SaatnyaSidang(gm.State))
                StartCoroutine(Sidang(false));
        }

        // Finishing 4: warga sudah di depan rumah Bu Sumi sejak awal Malam 6; keluar rumah = ikut ke sana.
        void SaatKeluarRumah()
        {
            if (berjalan && !mulai && State.HasilSidang == HasilSidang.Belum)
                TujuanMalam.Selesaikan(State, TujuanMalam.DengarKeributan);
        }

        void SaatSinyal(string nama)
        {
            if (nama == SinyalObor) suaraTeriak.Putar();
            else if (nama == SinyalApi)
            {
                api.SetActive(true);
                suaraApi.Putar();
            }
            else if (nama == SinyalTurunkanObor)
            {
                foreach (var l in lampuObor) l.enabled = false;
                suaraKerumunan.Hentikan();
            }
        }

        IEnumerator Sidang(bool dariHitam)
        {
            mulai = true;
            var s = State;
            TujuanMalam.Selesaikan(s, TujuanMalam.DengarKeributan);   // jalur 21.00 atau Update mendahului ZonaRumah.Keluar
            if (!dariHitam)
            {
                // Seperti jalur rumah (K43-A): "Lanjutkan" memuat desa, Start di atas langsung memulai sidang.
                PetaScene.CatatAsal(s, PetaScene.Desa);
                GameManager.Instance.SimpanCheckpoint();
            }
            adegan.Mulai(bidikKerumunan);
            if (!dariHitam) yield return kartu.StartCoroutine(kartu.KeHitam());
            pemain.Pindah(titikSidang);
            kerumunan.SetActive(true);
            timelineDatang.EvaluasiAwal();   // kerumunan di pose awal sebelum layar terbuka
            musik.Putar();
            suaraKerumunan.Lanjutkan();
            yield return kartu.StartCoroutine(kartu.DariHitam());
            yield return timelineDatang.PutarDanTunggu();
            yield return dialog.MulaiDanTunggu(dialogPembuka);
            adegan.Bidik(bidikBuSumi);

            var j = new JalannyaSidang(s);
            for (int t = 0; t < SidangWarga.JumlahTuduhan; t++)
            {
                yield return dialog.MulaiDanTunggu(dialogTuduhan[t]);
                var pilihan = JalannyaSidang.PilihanDialog(s, t);
                var d = DialogPilihan(pilihan);
                yield return dialog.MulaiDanTunggu(d);
                Destroy(d);
                // Dialog gagal dimulai atau tidak ada pilihan terbaca: anggap diam (tidak boleh macet di tengah sidang).
                var p = dialog.PilihanTerakhir >= 0 ? pilihan[dialog.PilihanTerakhir] : PilihanSidang.Diam;
                if (p.Jenis == JenisPilihanSidang.Diam)
                {
                    j.Pilih(p);
                    yield return dialog.MulaiDanTunggu(dialogDiam);
                    break;
                }
                if (p.Jenis == JenisPilihanSidang.IkutMenuduh)
                {
                    j.Pilih(p);
                    yield return dialog.MulaiDanTunggu(dialogMenuduh);
                    break;
                }
                bool benar = j.Pilih(p);
                yield return dialog.MulaiDanTunggu(benar ? dialogBenar[t] : dialogSalah[t]);
            }

            if (s.HasilSidang == HasilSidang.Berhasil)
            {
                yield return Berhasil();
                yield return GantiMalam(s);
            }
            else
            {
                yield return Gagal();
                // Butir 33: rumah Bu Sumi terbakar = ending Fitnah; GameManager memuat Epilog (tanpa Malam 7, tanpa checkpoint Malam 7).
                PenentuEnding.SidangGagal(s);
            }
        }

        DataDialog DialogPilihan(System.Collections.Generic.List<PilihanSidang> pilihan)
        {
            var d = ScriptableObject.CreateInstance<DataDialog>();
            var isi = new PilihanDialog[pilihan.Count];
            for (int i = 0; i < pilihan.Count; i++) isi[i] = new PilihanDialog { Teks = Label(pilihan[i]) };
            d.Baris = new[] { new BarisDialog { Pembicara = "Raka", Teks = "Apa yang kutunjukkan?", Pilihan = isi } };
            return d;
        }

        string Label(PilihanSidang p)
        {
            switch (p.Jenis)
            {
                case JenisPilihanSidang.Diam: return "Diam saja";
                case JenisPilihanSidang.IkutMenuduh: return "Ikut menuduh";
                case JenisPilihanSidang.TanpaBukti: return "Tidak punya bukti";
            }
            var entri = jurnal == null ? null : p.Item.IsKatanya ? jurnal.Katanya : jurnal.Bukti;
            string judul = entri != null && p.Item.Indeks < entri.Length && entri[p.Item.Indeks] != null
                && !string.IsNullOrEmpty(entri[p.Item.Indeks].Judul) ? entri[p.Item.Indeks].Judul
                : (p.Item.IsKatanya ? "K" : "B") + (p.Item.Indeks + 1);
            return "Tunjukkan: " + judul;
        }

        IEnumerator Berhasil()
        {
            yield return timelineBerhasil.PutarDanTunggu();
            yield return dialog.MulaiDanTunggu(dialogBerhasil);
            yield return kartu.StartCoroutine(kartu.Kedip(2f, true));   // GantiMalam memuat scene dari layar hitam
        }

        IEnumerator Gagal()
        {
            adegan.Bidik(bidikRumah);
            yield return timelineGagal.PutarDanTunggu();
            yield return dialog.MulaiDanTunggu(dialogGagal);
            yield return kartu.StartCoroutine(kartu.KeHitam());
            rumahSumi.Terapkan(true);
            buSumi.SetActive(false);
            yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
        }

        // Akhir Malam 6: lanjut ke Malam 7 (kartu bab ditampilkan sutradara Malam 7), atau Epilog jika ending.
        IEnumerator GantiMalam(GameState s)
        {
            var gm = GameManager.Instance;
            bool dimuat = false;
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                PergantianMalam.Lanjut(s);        // Malam 7, Kondisi Ibu -12
                if (s.Ending != Ending.Belum)
                {
                    gm.MuatScene(gm.SceneUntukState);   // Epilog
                    dimuat = true;
                    yield break;
                }
                gm.SimpanAwalMalam();             // checkpoint awal Malam 7
                gm.MuatScene(gm.SceneUntukState);
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }
        }
    }
}
