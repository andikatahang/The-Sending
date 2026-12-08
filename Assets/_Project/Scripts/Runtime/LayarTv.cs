using UnityEngine;

namespace TheSending.Runtime
{
    // Layar TV ruang tengah: menampilkan gambar berita bergantian (waktu nyata, ikut berjalan saat adegan menjeda).
    public class LayarTv : MonoBehaviour
    {
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        [SerializeField] Renderer layar;
        [SerializeField] Light cahaya;
        [SerializeField] float detikPerGambar = 4f;

        Texture2D[] gambar;
        int indeks;
        float waktu;
        MaterialPropertyBlock blok;

        void Awake() => Matikan();

        public void Nyalakan(Texture2D[] daftar)
        {
            gambar = daftar;
            indeks = 0;
            waktu = 0f;
            Tampilkan();
            layar.enabled = true;
            if (cahaya != null) cahaya.enabled = true;
        }

        public void Matikan()
        {
            gambar = null;
            if (layar != null) layar.enabled = false;
            if (cahaya != null) cahaya.enabled = false;
        }

        void Update()
        {
            if (gambar == null || gambar.Length < 2) return;
            waktu += Time.unscaledDeltaTime;
            if (waktu < detikPerGambar) return;
            waktu = 0f;
            indeks = (indeks + 1) % gambar.Length;
            Tampilkan();
        }

        void Tampilkan()
        {
            if (gambar == null || gambar.Length == 0) return;
            blok ??= new MaterialPropertyBlock();
            layar.GetPropertyBlock(blok);
            blok.SetTexture(BaseMap, gambar[indeks]);
            layar.SetPropertyBlock(blok);
        }
    }
}
