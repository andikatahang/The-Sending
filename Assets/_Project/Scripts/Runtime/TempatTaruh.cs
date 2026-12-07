using System;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Tempat menaruh satu barang (Malam 1: tas, mangkuk mi). Kosong + Taruh = bayangan transparan (hantu);
    // terisi = benda padat. Mode Ambil: benda padat bisa diambil lagi sebagai barang yang dipegang.
    // barang kosong = tidak butuh barang (tas dibawa Raka tanpa masuk inventaris). Sutradara mengatur Mode.
    public class TempatTaruh : Interaktif
    {
        public enum Cara { Mati, Taruh, Ambil }

        [SerializeField] Hud hud;
        [SerializeField] string barang = "";
        [SerializeField] string promptAmbil = "Ambil";
        [SerializeField] GameObject hantu, padat;

        Cara mode;
        bool terisi;

        public event Action Berubah;

        public Cara Mode { get => mode; set { mode = value; Selaraskan(); } }
        public bool Terisi { get => terisi; set { terisi = value; Selaraskan(); } }

        public override bool BisaDiinteraksi => mode == Cara.Taruh ? !terisi : mode == Cara.Ambil && terisi;
        public override string Prompt => mode == Cara.Ambil ? promptAmbil : base.Prompt;

        void Awake() => Selaraskan();

        void Selaraskan()
        {
            if (hantu != null) hantu.SetActive(mode == Cara.Taruh && !terisi);
            if (padat != null) padat.SetActive(terisi);
            var c = GetComponent<Collider>();
            if (c != null) c.enabled = BisaDiinteraksi;   // tempat mati tidak menghalangi E dan langkah
        }

        public override void Interaksi()
        {
            var s = GameManager.Instance.State;
            if (mode == Cara.Ambil)
            {
                if (Inventaris.Punya(s, barang)) { hud.Pikir("Satu-satu saja. Aku taruh dulu yang kubawa."); return; }
                // Hotbar penuh: mangkuk menggantikan barang yang dipegang (atau kotak 2); dikembalikan Inventaris.Hapus saat ditaruh.
                Inventaris.Tambah(s, barang, hud.Dipegang ?? s.Hotbar[0]);
            }
            else if (!string.IsNullOrEmpty(barang))
            {
                if (hud.Dipegang != barang)
                {
                    string nama = Inventaris.Nama(barang).ToLowerInvariant();
                    hud.Pikir(Inventaris.Punya(s, barang) ? $"Aku pegang {nama} dulu [1-5]." : $"Aku belum membawa {nama}.");
                    return;
                }
                Inventaris.Hapus(s, barang);
            }
            Terisi = mode != Cara.Ambil;
            Berubah?.Invoke();
        }
    }
}
