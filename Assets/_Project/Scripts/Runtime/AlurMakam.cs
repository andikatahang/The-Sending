using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara makam desa (Malam 5), bagian Scene_Desa: makam dicapai lewat gerbang di barat jalan, yang dibuka
    // AlurDesaMalam5 setelah kendi digali. Tiga sampel tanah dibandingkan dengan tanah kendi; setelah ketiganya tidak cocok,
    // Pak Lasno datang dan memberi B3 (tanah makam Watuireng). Perbandingan tidak disimpan: berulang jika desa dimuat ulang.
    public class AlurMakam : MonoBehaviour
    {
        static readonly string[] Kendi = { "Merah bata", "Lengket, liat, menggumpal", "Anyir, seperti karat" };
        static readonly string[][] Sampel =
        {
            new[] { "Hitam", "Berpasir, lepas di jari", "Tanah basah biasa" },
            new[] { "Hitam keabuan", "Berpasir kasar", "Bau akar kamboja" },
            new[] { "Hitam pekat", "Berpasir halus", "Bau daun busuk" },
        };

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PanelTanah panel;
        [SerializeField] PakaiAlat[] titikSampel = new PakaiAlat[3];
        [SerializeField] InteraktifAlur nisanHadi;
        [SerializeField] ZonaPemicu zonaMakam;
        [SerializeField] GameObject pakLasno;
        [SerializeField] Transform titikLasno, bidikLasno;
        [SerializeField] DataDialog dialogNisan, dialogLasno;
        [SerializeField] Suara suasana, suaraGali;

        readonly PerbandinganTanah perbandingan = new PerbandinganTanah();
        readonly System.Action[] saatSampel = new System.Action[3];
        bool berjalan, sibuk, nisanSudah, sudahMasuk;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            for (int i = 0; i < titikSampel.Length; i++)
            {
                int n = i;
                saatSampel[i] = () => SaatSampel(n);
                titikSampel[i].Dipakai += saatSampel[i];
            }
            nisanHadi.Ditekan += SaatNisan;
            zonaMakam.Masuk += SaatMasuk;
        }

        void OnDisable()
        {
            for (int i = 0; i < titikSampel.Length; i++) titikSampel[i].Dipakai -= saatSampel[i];
            nisanHadi.Ditekan -= SaatNisan;
            zonaMakam.Masuk -= SaatMasuk;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var s = gm.State;
            bool sudahBanding = TujuanMalam.Sudah(s, TujuanMalam.BandingkanTanah);
            pakLasno.SetActive(s.MalamKe == 5 && sudahBanding);
            if (s.MalamKe != 5 || sudahBanding) foreach (var t in titikSampel) t.gameObject.SetActive(false);
            if (s.MalamKe != 5)
            {
                nisanHadi.gameObject.SetActive(false);
                return;
            }
            berjalan = true;
        }

        // Pertama kali Raka melangkah masuk makam pada kunjungan ini.
        void SaatMasuk()
        {
            if (!berjalan || sudahMasuk) return;
            sudahMasuk = true;
            suasana.Putar();
            if (!TujuanMalam.Sudah(State, TujuanMalam.BandingkanTanah)) StartCoroutine(Datang());
        }

        IEnumerator Datang()
        {
            sibuk = true;
            yield return hud.PikirDanTunggu("Makam desa. Sudah lama aku tidak ziarah ke makam Bapak, di bawah kamboja besar itu.",
                "Aku ambil contoh tanah di tiga titik tanah gembur, lalu kubandingkan dengan tanah kendi.");
            sibuk = false;
        }

        void SaatSampel(int i)
        {
            if (!berjalan) return;
            suaraGali.Putar();
            panel.Buka(i, Kendi, Sampel[i], () => SetelahBanding(i));
        }

        // Bisa terpanggil dari OnDisable PanelTanah saat scene dibongkar: abaikan jika sutradara sudah tidak aktif.
        void SetelahBanding(int i)
        {
            if (!berjalan || this == null || !isActiveAndEnabled) return;
            perbandingan.Bandingkan(i);
            if (perbandingan.SemuaSudahDibandingkan)
            {
                if (!TujuanMalam.Sudah(State, TujuanMalam.BandingkanTanah)) StartCoroutine(PakLasno());
                return;
            }
            int sisa = 0;
            for (int t = 0; t < PerbandinganTanah.JumlahTitik; t++) if (!titikSampel[t].Sudah) sisa++;
            hud.Pikir($"Tidak cocok. Masih ada {sisa} titik lagi.");
        }

        IEnumerator PakLasno()
        {
            sibuk = true;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                pakLasno.transform.SetPositionAndRotation(titikLasno.position, titikLasno.rotation);
                pakLasno.SetActive(true);
                adegan.Bidik(bidikLasno);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogLasno);   // efek bukti:B3; tujuan:BandingkanTanah
            }
            finally { adegan.Selesai(); }
            yield return hud.PikirDanTunggu("Tanah makam Watuireng... Aku pulang dan bicara dengan Laras.");
            sibuk = false;
        }

        void SaatNisan()
        {
            if (!berjalan || sibuk || nisanSudah) return;
            nisanSudah = true;
            StartCoroutine(Nisan());
        }

        IEnumerator Nisan()
        {
            sibuk = true;
            yield return dialog.MulaiDanTunggu(dialogNisan);
            sibuk = false;
        }
    }
}
