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
        float fase, ayun;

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

        // Inventaris.Tambah menaruh barang baru di akhir daftar.
        void SaatBerubah(Perubahan p)
        {
            var s = GameManager.Instance.State;
            if (p == Perubahan.Barang && s.Barang.Count > 0) Genggaman.BarangBaru(s, s.Barang[s.Barang.Count - 1]);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            bool tampil = gm != null && pemain != null && !gm.Sinematik && !pemain.Bersembunyi && gm.State.Ending == Ending.Belum;
            if (gm != null) Genggaman.Periksa(gm.State);   // Inventaris.Hapus tidak mengumumkan (misalnya tang Malam 3)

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
