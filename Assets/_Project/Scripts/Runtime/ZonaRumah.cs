using System;
using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Kotak (collider trigger) yang menutup seluruh interior rumah keluarga dan pekarangan belakang, tanpa emper.
    // RakaDiDalam dihitung dari posisi pemain; Masuk/Keluar dipicu saat pemain melewati batas (bukan saat awal scene,
    // supaya Pindah di Start sutradara tidak terhitung). Saat masuk, SceneAsal dikosongkan (checkpoint berikutnya = di rumah).
    // Juga memegang aturan pintu depan (PintuDepanRumah dari dalam dan dari emper), penantian tamu, dan memudarkan suasana desa saat masuk.
    [RequireComponent(typeof(BoxCollider))]
    public class ZonaRumah : MonoBehaviour
    {
        const float LamaPudar = 1f;
        const float KabutDalam = 0.06f;   // di dalam rumah dan pekarangan kabut setipis dulu; di luar nilai scene (lebih tebal)

        [SerializeField] PemainGerak pemain;
        [SerializeField] PintuKamar pintuDepan;
        [SerializeField] Transform titikSetelahTamu;   // ruang tengah 1,5 m dari pintu depan, menghadap pintu
        [SerializeField] AudioSource[] suasanaLuar = new AudioSource[0];   // suasana desa: memudar saat Raka masuk

        public event Action Masuk, Keluar;
        public PintuKamar PintuDepan => pintuDepan;
        public bool RakaDiDalam => kotak.bounds.Contains(pemain.transform.position);

        BoxCollider kotak;
        bool siap, diDalam;
        float faktorDalam, kabutLuar;
        float[] volumeLuar;

        void Awake()
        {
            kotak = GetComponent<BoxCollider>();
            volumeLuar = Volume(suasanaLuar);
            kabutLuar = RenderSettings.fogDensity;   // Awake sebelum AlurProlog.Start mengubahnya
            pintuDepan.AlasanTerkunci = () =>
                adaTamu || GameManager.Instance == null ? null
                : RakaDiDalam ? PintuDepanRumah.AlasanTerkunci(GameManager.Instance.State, FindAnyObjectByType<SosokSantet>() != null)
                : PintuDepanRumah.AlasanTerkunciDariLuar(GameManager.Instance.State);
        }

        bool adaTamu;

        // Tamu mengetuk (Malam 2-4): pintu depan berprompt "Buka pintu", juga saat aturan malam menguncinya; jam dan
        // pemain tetap jalan sampai E, lalu daun terbuka. Sutradara memanggil TamuPergi di akhir adegan.
        public IEnumerator TungguTamuDibukakan()
        {
            adaTamu = true;
            bool dibuka = false;
            void Saat() => dibuka = true;
            pintuDepan.Atur(false);   // Malam 4: pintu yang dibiarkan terbuka ditutup dulu
            pintuDepan.PromptAlih = () => "Buka pintu";
            pintuDepan.Dialihkan += Saat;
            try { while (!dibuka) yield return null; }
            finally
            {
                pintuDepan.Dialihkan -= Saat;
                pintuDepan.PromptAlih = null;
            }
            pintuDepan.Atur(true);           // bunyi pintu
            pintuDepan.AturLangsung(true);   // adegan menjeda ayunan, jadi daun langsung terbuka
        }

        // Saat layar hitam: Raka dipindah keluar dari ayunan daun dulu, baru pintu ditutup. Aman dipanggil dua kali.
        public void TamuPergi()
        {
            if (!adaTamu) return;
            adaTamu = false;
            pemain.Pindah(titikSetelahTamu);
            pintuDepan.AturLangsung(false);
        }

        static float[] Volume(AudioSource[] a)
        {
            var v = new float[a.Length];
            for (int i = 0; i < a.Length; i++) v[i] = a[i] != null ? a[i].volume : 0f;
            return v;
        }

        // Update pertama berjalan setelah semua Start, jadi keadaan awal tidak memicu event.
        void Update()
        {
            bool sekarang = RakaDiDalam;
            if (!siap)
            {
                siap = true;
                diDalam = sekarang;
                faktorDalam = sekarang ? 1f : 0f;
            }
            else if (sekarang != diDalam)
            {
                diDalam = sekarang;
                if (sekarang)
                {
                    if (GameManager.Instance != null) PetaScene.CatatAsal(GameManager.Instance.State, "");
                    Masuk?.Invoke();
                }
                else Keluar?.Invoke();
            }
            faktorDalam = Mathf.MoveTowards(faktorDalam, diDalam ? 1f : 0f, Time.unscaledDeltaTime / LamaPudar);
            for (int i = 0; i < suasanaLuar.Length; i++)
                if (suasanaLuar[i] != null) suasanaLuar[i].volume = volumeLuar[i] * (1f - faktorDalam);
            // Prolog di luar rumah: AlurProlog yang mengatur kabut (turun setelah azan).
            bool prologDiLuar = faktorDalam <= 0f && (GameManager.Instance == null || GameManager.Instance.State.MalamKe == 0);
            if (!prologDiLuar) RenderSettings.fogDensity = Mathf.Lerp(kabutLuar, KabutDalam, faktorDalam);
        }
    }
}
