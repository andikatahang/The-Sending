using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Tangan Raka di depan kamera pemain (anak kamera, dipasang PembuatRig). Kanan memegang barang Genggaman,
    // kiri memegang HP saat senter menyala. Hanya visual: tanpa collider, tidak menghalangi E/Q.
    // shortcut: tanpa kamera overlay, jadi tangan bisa menembus dinding saat pemain menempel dinding; tambah overlay jika tim keberatan.
    public class TanganPemain : MonoBehaviour
    {
        [SerializeField] PemainGerak pemain;
        [SerializeField] SenterHP senter;
        [SerializeField] GameObject tanganKanan;
        [SerializeField] GameObject tanganKiri;
        [SerializeField] string[] idBarang = new string[0];
        [SerializeField] GameObject[] visualBarang = new GameObject[0];

        // Task 10 (hotbar, roda mouse) memakai instance ini.
        public Genggaman Genggaman { get; } = new Genggaman();

        Vector3 posisiAwal;
        int jumlahBarang = -1, frameBarangBaru = -1;
        float fase, ayun;
        const float AmbangGulir = 1f, JedaGulirDetik = 0.25f;
        float akumulasiGulir, jedaGulir;

        void Awake() => posisiAwal = transform.localPosition;

        // Start, bukan OnEnable: GameManager di scene yang sama mungkin belum Awake. Anak-anak dimatikan Update, objek ini tetap hidup.
        void Start()
        {
            if (GameManager.Instance != null) GameManager.Instance.Berubah += SaatBerubah;
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.Berubah -= SaatBerubah;
        }

        // Inventaris.Tambah menaruh barang baru di akhir daftar; hanya penambahan yang mengganti tangan.
        // Satu aksi bisa menambah beberapa barang dalam satu frame (garam + korek): pegang yang pertama.
        void SaatBerubah(Perubahan p)
        {
            if (p != Perubahan.Barang) return;
            var s = GameManager.Instance.State;
            if (s.Barang.Count > jumlahBarang && s.Barang.Count > 0 && Time.frameCount != frameBarangBaru)
            {
                Genggaman.BarangBaru(s, s.Barang[s.Barang.Count - 1]);
                frameBarangBaru = Time.frameCount;
            }
            jumlahBarang = s.Barang.Count;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            bool tampil = gm != null && pemain != null && !gm.Sinematik && !pemain.Bersembunyi && gm.State.Ending == Ending.Belum;
            if (gm != null)
            {
                Genggaman.Periksa(gm.State);   // Inventaris.Hapus tidak mengumumkan (misalnya tang Malam 3)
                if (jumlahBarang < 0 || gm.State.Barang.Count < jumlahBarang) jumlahBarang = gm.State.Barang.Count;   // awal, Hapus, atau save dimuat
                if (tampil && !gm.Dijeda)   // dialog pilihan 1-4 dan panel menjeda, jadi tidak bentrok
                    for (int i = 0; i < gm.Kontrol.Hotbar.Length; i++)
                        if (gm.Kontrol.Hotbar[i].WasPressedThisFrame()) Genggaman.Pilih(gm.State, i);
                float roda = gm.Kontrol.Gulir.ReadValue<float>();
                // Trackpad mengirim banyak nilai kecil + momentum; satu ayunan = satu langkah. Takik mouse (Windows 120, Mac >= 1) selalu >= 1.
                if (Time.unscaledTime < jedaGulir || !tampil || gm.Dijeda) akumulasiGulir = 0f;
                else if (roda != 0f)
                {
                    akumulasiGulir += roda;
                    if (Mathf.Abs(akumulasiGulir) >= AmbangGulir)
                    {
                        Genggaman.Gulir(gm.State, akumulasiGulir > 0f ? 1 : -1);
                        akumulasiGulir = 0f;
                        jedaGulir = Time.unscaledTime + JedaGulirDetik;
                    }
                }
            }

            if (tanganKanan != null) tanganKanan.SetActive(tampil);
            if (tanganKiri != null) tanganKiri.SetActive(tampil && senter != null && senter.Menyala);
            for (int i = 0; i < visualBarang.Length && i < idBarang.Length; i++)
                if (visualBarang[i] != null) visualBarang[i].SetActive(idBarang[i] == Genggaman.Dipegang);
            if (tampil) Ayun();
        }

        // Ayunan langkah: makin cepat dan lebar saat berlari, mereda pelan saat diam.
        void Ayun()
        {
            var gerak = pemain.GerakSekarang;
            float target = gerak == Gerak.Lari ? 1f : gerak == Gerak.Jalan ? 0.5f : 0f;
            ayun = Mathf.MoveTowards(ayun, target, Time.deltaTime * 3f);
            fase += Time.deltaTime * (gerak == Gerak.Lari ? 14f : 9f);
            transform.localPosition = posisiAwal + new Vector3(Mathf.Sin(fase) * 0.012f, -Mathf.Abs(Mathf.Cos(fase)) * 0.016f, 0f) * ayun;
        }
    }
}
