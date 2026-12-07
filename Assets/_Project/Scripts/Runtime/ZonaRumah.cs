using System;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Kotak (collider trigger) yang menutup seluruh interior rumah keluarga dan pekarangan belakang, tanpa emper.
    // RakaDiDalam dihitung dari posisi pemain; Masuk/Keluar dipicu saat pemain melewati batas (bukan saat awal scene,
    // supaya Pindah di Start sutradara tidak terhitung). Saat masuk, SceneAsal dikosongkan (checkpoint berikutnya = di rumah).
    // Juga memegang aturan pintu depan (PintuDepanRumah, hanya dari dalam) dan memudarkan suasana desa saat masuk.
    [RequireComponent(typeof(BoxCollider))]
    public class ZonaRumah : MonoBehaviour
    {
        const float LamaPudar = 1f;

        [SerializeField] PemainGerak pemain;
        [SerializeField] PintuKamar pintuDepan;
        [SerializeField] AudioSource[] suasanaLuar = new AudioSource[0];   // suasana desa: memudar saat Raka masuk

        public event Action Masuk, Keluar;
        public PintuKamar PintuDepan => pintuDepan;
        public bool RakaDiDalam => kotak.bounds.Contains(pemain.transform.position);

        BoxCollider kotak;
        bool siap, diDalam;
        float faktorDalam;
        float[] volumeLuar;

        void Awake()
        {
            kotak = GetComponent<BoxCollider>();
            volumeLuar = Volume(suasanaLuar);
            pintuDepan.AlasanTerkunci = () =>
                RakaDiDalam && GameManager.Instance != null
                    ? PintuDepanRumah.AlasanTerkunci(GameManager.Instance.State,
                        FindAnyObjectByType<SosokSantet>() != null)
                    : null;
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
        }
    }
}
