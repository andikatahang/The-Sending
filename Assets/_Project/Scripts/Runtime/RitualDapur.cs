using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Ritual Penangkal di dapur (Game Story 6.5, desain 4.5, K65): Raka memegang media atau bahan di hotbar lalu E di anglo
    // (BendaRitual); urutannya dicek RitualPenangkal (Core). Setelah diaduk, abu diambil dari anglo lalu dikubur di
    // pekarangan lewat KuburAbu (langkah keenam). Salah langkah = gagal, ulang dari anglo. Instans ritual tidak disimpan: pindah scene di tengah ritual berarti mulai lagi.
    public class RitualDapur : MonoBehaviour
    {
        public const int LangkahDiDapur = 5;
        const int LangkahApi = 4;   // NyalakanApi adalah langkah keempat
        // Game Story 6.2.
        static readonly string[] Nama =
        {
            "boneka kain", "tujuh paku", "bungkusan rambut", "telur ayam cemani", "kendi tanah merah", "kain kafan rajah", "kendi induk",
        };
        static readonly string[] PesanLangkah =
        {
            "Media diletakkan di atas anglo.", "Garam ditaburkan.", "Media ditutup daun kelor.", "Api dinyalakan.",
            "Raka mengaduk dengan bilah bambu kuning sambil berdoa. Media menjadi abu.",
        };
        // Sejajar RitualPenangkal.Bahan: garam, daun kelor, korek api, bambu kuning.
        static readonly string[] PromptBahan = { "Taburkan garam", "Tutup dengan daun kelor", "Nyalakan api", "Aduk dengan bilah bambu kuning" };
        static readonly LangkahRitual[] LangkahBahan =
            { LangkahRitual.TaburGaram, LangkahRitual.TutupKelor, LangkahRitual.NyalakanApi, LangkahRitual.AdukBambu };
        const string IngatUrutan =
            "Halaman 4: letakkan media di anglo, taburkan garam, tutup dengan daun kelor, nyalakan api, aduk dengan bilah bambu kuning. " +
            "Aku pegang barangnya dulu [1-5], lalu [E] di anglo.";

        [SerializeField] Hud hud;
        [SerializeField] GameObject api, perlengkapan;   // perlengkapan: garam, kelor, korek, bambu di samping anglo
        [SerializeField] Suara suaraApi;

        RitualPenangkal ritual;

        public int Media { get; private set; } = -1;
        public bool MenungguKubur => ritual != null && ritual.Kemajuan == LangkahDiDapur;
        public bool AbuDiambil { get; private set; }

        public static string NamaMedia(int m) => Nama[m];

        // K65: anglo satu-satunya titik ritual; langkah ditentukan barang yang dipegang (hotbar).
        public bool AngloAktif => !(MenungguKubur && AbuDiambil);

        public string PromptAnglo(string bawaan)
        {
            if (MenungguKubur) return "Ambil abu";
            string id = hud.Dipegang;
            int m = MediaDari(id);
            if (m >= 0) return $"Letakkan {NamaMedia(m)} di anglo";
            int i = System.Array.IndexOf(RitualPenangkal.Bahan, id);
            return i < 0 ? bawaan : PromptBahan[i];
        }

        public void PakaiAnglo()
        {
            var s = GameManager.Instance.State;
            if (MenungguKubur)
            {
                if (AbuDiambil) return;
                AbuDiambil = true;
                Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);   // hotbar penuh: abu menggantikan bambu yang baru dipakai
                hud.Pikir("Abunya harus kukubur di pekarangan belakang.");
                return;
            }
            string id = hud.Dipegang;
            int m = MediaDari(id);
            int i = System.Array.IndexOf(RitualPenangkal.Bahan, id);
            if (m < 0 && i < 0)
            {
                hud.Pikir(s.RitualDiketahui ? IngatUrutan : "Aku belum tahu cara menetralkan media santet.");
                return;
            }
            if (ritual == null)
            {
                if (!Mulai(s, m)) return;
            }
            Lakukan(m >= 0 ? LangkahRitual.LetakkanMedia : LangkahBahan[i]);
        }

        void Lakukan(LangkahRitual langkah)
        {
            if (!ritual.Lakukan(langkah))
            {
                ritual = null;
                Media = -1;
                hud.Pikir("Ritualnya gagal, urutannya salah. Aku harus mulai lagi dari awal: letakkan media di anglo.");
                return;
            }
            hud.Tampilkan(PesanLangkah[ritual.Kemajuan - 1]);
        }

        bool Mulai(GameState s, int media)
        {
            int berikut = RitualPenangkal.MediaBerikutnya(s);
            if (!s.RitualDiketahui) hud.Pikir("Aku belum tahu cara menetralkan media santet.");
            else if (!RitualPenangkal.BahanLengkap(s)) hud.Pikir("Bahannya belum lengkap. Aku butuh garam, daun kelor, korek api, dan bilah bambu kuning.");
            else if (media < 0) hud.Pikir("Belum ada media di atas anglo. Aku letakkan medianya dulu.");
            else if (berikut < 0) hud.Pikir("Tidak ada media yang bisa kunetralkan sekarang.");
            else if (media != berikut) hud.Pikir($"Bukan ini dulu. Yang harus kunetralkan lebih dulu: {NamaMedia(berikut)}.");
            else
            {
                Media = media;
                ritual = new RitualPenangkal(s, Media);
                AbuDiambil = false;
                Inventaris.Hapus(s, Inventaris.Abu);   // abu sisa ritual yang terputus (pindah scene) tidak berlaku lagi
                return true;
            }
            return false;
        }

        static int MediaDari(string id)
        {
            if (id == null) return -1;
            for (int m = 0; m < Kode.JumlahMedia; m++)
                if (Inventaris.Media(m) == id) return m;
            return -1;
        }

        // Dipanggil KuburAbu di pekarangan: langkah keenam. Core menetralkan media (+8) dan menandai RitualPertama.
        public bool Kubur()
        {
            if (!MenungguKubur || !AbuDiambil) return false;
            ritual.Lakukan(LangkahRitual.KuburAbu);
            ritual = null;
            Media = -1;
            return true;
        }

        void OnDestroy() => ritual?.Batalkan();

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var s = gm.State;
            bool siap = s.MalamKe >= 3 && s.RitualDiketahui && RitualPenangkal.BahanLengkap(s);
            if (perlengkapan.activeSelf != siap) perlengkapan.SetActive(siap);
            bool nyala = ritual != null && ritual.Kemajuan >= LangkahApi;
            if (api.activeSelf == nyala) return;
            api.SetActive(nyala);
            if (nyala) suaraApi.Putar();
            else suaraApi.Hentikan();
        }
    }
}
