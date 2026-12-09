using System.Collections;
using TheSending.Core;
using UnityEngine;
using UnityEngine.AI;

namespace TheSending.Runtime
{
    // Sutradara Scene_RumahPakde (Malam 5): menyelinap melewati anjing penjaga, kunci laci di pot teras, laci memberi B6.
    // K33-A: anjing memakai SosokSantet; ketahuan = gonggong, layar hitam, dilempar ke desa, tanpa penalti Kondisi Ibu.
    // Sisa makanan di mangkuk menyibukkan anjing sampai Raka meninggalkan scene.
    public class AlurRumahPakde : MonoBehaviour
    {

        [SerializeField] KartuTeks kartu;
        [SerializeField] KameraAdegan adegan;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] SosokSantet anjing;
        [SerializeField] PakaiAlat pot, laci, mangkuk;
        [SerializeField] InteraktifAlur pagarKeluar;
        [SerializeField] Transform titikMulai, titikMangkuk;
        [SerializeField] Suara suaraGonggong, suaraMakan, suaraPintu;

        bool sibuk;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            anjing.Menangkap += SaatKetahuan;
            mangkuk.Dipakai += SaatMangkuk;
            laci.Dipakai += SaatLaci;
            pagarKeluar.Ditekan += SaatKeluar;
        }

        void OnDisable()
        {
            anjing.Menangkap -= SaatKetahuan;
            mangkuk.Dipakai -= SaatMangkuk;
            laci.Dipakai -= SaatLaci;
            pagarKeluar.Ditekan -= SaatKeluar;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurRumahPakde butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            var s = gm.State;
            kartu.HitamSeketika();
            pemain.Pindah(titikMulai);
            kartu.StartCoroutine(kartu.DariHitam());
            if (s.MalamKe != 5)   // B6 hanya bisa didapat di Malam 5
            {
                anjing.gameObject.SetActive(false);
                hud.Pikir("Rumah Pakde gelap. Tidak ada yang bisa kulakukan di sini malam ini.");
                return;
            }
            anjing.gameObject.SetActive(!s.BuktiKunci[Kode.B6]);
            if (s.BuktiKunci[Kode.B6]) hud.Pikir("Kuitansi Pakde sudah kubawa. Tidak ada lagi yang perlu kucari di sini.");
            else hud.Pikir("Anjing Pakde berpatroli di halaman. Aku harus jalan pelan, jangan lari, supaya dia tidak menggonggong.",
                "Kata Laras dulu, Pakde selalu menyelipkan kunci laci di pot teras. Aku cari kuncinya di sana.");
        }

        void SaatKetahuan()
        {
            if (sibuk || this == null || !isActiveAndEnabled) return;
            StartCoroutine(Ketahuan());
        }

        // K33-A: tanpa GameManager.Tertangkap; Raka boleh mencoba lagi dari desa.
        IEnumerator Ketahuan()
        {
            sibuk = true;
            suaraGonggong.Putar();
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.Kedip(2f, true));
            }
            finally { adegan.Selesai(); }
            PetaScene.CatatAsal(State, PetaScene.RumahPakde);
            GameManager.Instance.MuatScene(PetaScene.Desa);
        }

        // Inventaris tidak punya hapus barang: sisa makanan tetap tercatat, mangkuk sekali pakai per kunjungan.
        void SaatMangkuk()
        {
            if (!anjing.isActiveAndEnabled) return;
            anjing.enabled = false;   // OnDisable SosokSantet mematikan agen; nyalakan lagi untuk berjalan ke mangkuk
            var agen = anjing.GetComponent<NavMeshAgent>();
            agen.enabled = true;
            if (agen.Warp(anjing.transform.position)) agen.SetDestination(titikMangkuk.position);
            suaraMakan.Putar();
            hud.Pikir(Inventaris.Punya(State, Inventaris.KunciLaci)
                ? "Anjingnya sibuk makan. Sekarang aku buka laci meja Pakde."
                : "Anjingnya sibuk makan. Sekarang aku cari kunci laci di pot teras.");
        }

        void SaatLaci()
        {
            hud.Pikir("Kuitansi uang muka dan catatan pembayaran untuk \"W\"... Pakde sudah menerima uang dari pembeli tanah?",
                "Ini bukti. Aku bawa pulang sebelum anjingnya kembali.");
        }

        void SaatKeluar()
        {
            if (sibuk) return;
            StartCoroutine(Keluar());
        }

        IEnumerator Keluar()
        {
            sibuk = true;
            adegan.Mulai();
            suaraPintu.Putar();
            yield return kartu.StartCoroutine(kartu.KeHitam());
            PetaScene.CatatAsal(State, PetaScene.RumahPakde);
            GameManager.Instance.MuatScene(PetaScene.Desa);
        }
    }
}
