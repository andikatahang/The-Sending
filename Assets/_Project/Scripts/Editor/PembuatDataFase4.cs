using System;
using System.IO;
using TheSending.Core;
using TheSending.Runtime;
using UnityEditor;
using UnityEngine;

namespace TheSending.EditorTools
{
    // Aset dialog Malam 4 (pos ronda di desa, rumah keluarga) dan isi Jurnal yang terbuka di Malam 4.
    // Teks yang bukan kutipan Game Story adalah DRAF (R7): tim menyunting di file ini lalu The Sending > Perbarui Aset.
    // Batchmode: -executeMethod TheSending.EditorTools.PembuatDataFase4.Buat
    public static class PembuatDataFase4
    {
        const string Folder = "Assets/_Project/Data/Fase4";
        const string JalurJurnal = "Assets/_Project/Data/Jurnal.asset";

        internal const string PakJoko = "PakJoko", Gosip = "Gosip", B2Cemani = "B2Cemani", WargaMenuduh = "WargaMenuduh",
            LarasMalam4 = "LarasMalam4", KalenderMalam4 = "KalenderMalam4", TelurCemani = "TelurCemani",
            BeritaMalam4 = "BeritaMalam4";

        [MenuItem("The Sending/Buat Data Fase 4")]
        public static void Buat()
        {
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();

            // Pos ronda (AlurDesaMalam4)
            Simpan(PakJoko,
                B("Raka", "Pak Joko, boleh saya pinjam tali? Tali timba sumur di rumah putus."),
                B("Pak Joko", "Tali tambang ada di pos, Mas. Bawa juga pengait besi ini, siapa tahu timbanya nyangkut.",
                    efek: "barang:TaliTambang; barang:Pengait"));
            Simpan(Gosip,
                B("Warga 1", "Wong tuwo kae pancen dukun. Bojone mati, saiki males.",
                    "Perempuan tua itu memang dukun. Suaminya mati, sekarang dia membalas.", efek: "katanya:K1"),   // dikutip
                B("Warga 2", "Dulu dia sudah sumpahi keluarga Mas Raka. Semua orang dengar.", efek: "katanya:K2"),
                P(B("Pak Joko", "Mas Raka, kalau memang terbukti, warga yang akan bertindak. Desa ini harus aman."),   // dikutip
                    ("Belum ada bukti apa-apa, Pak. Jangan asal tuduh Bu Sumi.", "kepercayaan:BelaDiPosRonda", 3),
                    ("(Diam saja.)", "", 4)),
                B("Pak Joko", "Hm. Ya sudah, Mas. Kita lihat saja nanti.", akhir: true),
                B("Warga 1", "Tuh, Mas Raka saja tidak membantah."));
            Simpan(B2Cemani,
                B("Raka", "Pak, ada yang tahu siapa yang memelihara ayam cemani di sekitar sini?"),
                B("Warga 1", "Ayam cemani? Di sekitar sini cuma Mbah Wiryo yang punya, Mas. Di Watuireng.", efek: "bukti:B2"));

            // Rumah keluarga (AlurMalam4 dan benda di scene)
            // K63 (DRAF): Laras membuka Malam 4 setelah kartu.
            Simpan(LarasMalam4,
                B("Laras", "Mas, air sumur belakang bau busuk sejak siang. Kayak bau bangkai."),
                B("Raka", "Bau busuk? Kemarin masih jernih, Ras."),
                B("Laras", "Tadi sore Ibu minum segelas dari situ. Nggak lama langsung muntah, Mas."),
                B("Laras", "Aku nggak berani nimba lagi. Kayak ada sesuatu di dasarnya. Kelihatan hitam-hitam."),
                B("Raka", "Tali timbanya juga sudah putus. Aku pinjam tali sama pengait di pos ronda, biar kuangkat apa pun yang ada di bawah."),
                B("Laras", "Hati-hati, Mas. Orang-orang di pos lagi ramai ngomongin keluarga kita."));
            // K63: dua warga mengetuk pintu depan setelah kejaran; adegan di ambang pintu depan.
            Simpan(WargaMenuduh,
                B("Warga 1", "Mas Raka! Tadi ada yang teriak-teriak di belakang rumah. Ada apa?"),
                B("Warga 1", "Lho, itu apa yang Mas pegang? Kok kayak gumpalan rambut?"),
                B("Raka", "Ini... saya angkat dari dasar sumur, Pak. Dibungkus kain hitam."),
                B("Warga 2", "Lho, itu rambut Mbok Sumi! Siapa lagi yang rambutnya putih panjang begitu?", efek: "katanya:K3"),   // dikutip
                B("Warga 1", "Benar. Besok kita lapor Pak Joko."),
                B("Raka", "Belum tentu, Pak. Yang ubanan kan bukan cuma Bu Sumi."),
                B("Warga 2", "Ya sudah, Mas. Hati-hati saja. Kami lanjut ronda."));
            Simpan(KalenderMalam4,
                B("Raka", "Jumat. Malam ini malam Sabtu Pahing."),
                B("Raka", "Ada kertas terselip di balik kalender... halaman buku harian Bapak.", efek: "halaman:H5"));
            Simpan(TelurCemani,
                B("Raka", "Telur ayam hitam... di dalamnya jarum dan rambut. Rambut Ibu.", efek: "media:M4"),
                B("Raka", "Ayam hitam legam begini nggak sembarang orang punya."));

            // DRAF: siaran berita TV di ruang tengah (AktivitasRumah).
            Simpan(BeritaMalam4,
                B("Pembawa berita", "Selamat malam, Pemirsa. Kebakaran hutan dan lahan di Kalimantan Tengah meluas. Asap mulai mengganggu penerbangan."),
                B("Pembawa berita", "Petugas gabungan masih berupaya memadamkan titik api di lahan gambut."),
                B("Pembawa berita", "Beralih ke berita lain. Dua ekor badak dipindahkan ke suaka baru untuk menjaga populasinya."),
                B("Pembawa berita", "Demikian sekilas berita malam ini."));

            IsiJurnal();
            AssetDatabase.SaveAssets();
            Debug.Log($"Data Fase 4 dibuat: 8 dialog di {Folder}, isi Jurnal Malam 4.");
        }

        internal static DataDialog Muat(string nama) =>
            AssetDatabase.LoadAssetAtPath<DataDialog>($"{Folder}/{nama}.asset")
            ?? throw new FileNotFoundException($"Dialog Fase 4 belum ada: {Folder}/{nama}.asset. Jalankan PembuatDataFase4.Buat.");
        static BarisDialog B(string pembicara, string teks, string terjemahan = "", string efek = "", bool akhir = false) =>
            new BarisDialog { Pembicara = pembicara, Teks = teks, Terjemahan = terjemahan, Efek = efek, Akhir = akhir };

        // Baris dengan pilihan: (teks, kode efek, indeks baris berikutnya).
        static BarisDialog P(BarisDialog baris, params (string teks, string efek, int lompatKe)[] pilihan)
        {
            baris.Pilihan = Array.ConvertAll(pilihan, p => new PilihanDialog { Teks = p.teks, Efek = p.efek, LompatKe = p.lompatKe });
            return baris;
        }

        // Baris terakhir selalu menutup percakapan. Aset yang sudah ada diisi ulang di tempat supaya GUID tetap.
        static void Simpan(string nama, params BarisDialog[] baris)
        {
            foreach (var b in baris)
                if (string.IsNullOrWhiteSpace(b.Teks)) throw new InvalidDataException($"Dialog '{nama}': ada baris tanpa teks.");
            baris[baris.Length - 1].Akhir = true;
            var masalah = PemeriksaDialog.Periksa(baris);
            if (masalah.Count > 0) throw new InvalidDataException($"Dialog '{nama}': {string.Join("; ", masalah)}");

            string jalur = $"{Folder}/{nama}.asset";
            var data = AssetDatabase.LoadAssetAtPath<DataDialog>(jalur);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<DataDialog>();
                AssetDatabase.CreateAsset(data, jalur);
            }
            data.Baris = baris;
            EditorUtility.SetDirty(data);
        }

        // Isi Jurnal yang terbuka di Malam 4 (K61: singkat).
        static void IsiJurnal()
        {
            var j = AssetDatabase.LoadAssetAtPath<DataJurnal>(JalurJurnal)
                ?? throw new FileNotFoundException($"{JalurJurnal} tidak ada. Pulihkan dari git.");
            j.HalamanDiary[Kode.H5] = new EntriJurnal { Judul = "Paku di bantal Bapak",
                Isi = "Pagi ini ada paku berkarat berukir nama hari di bawah bantalku. Sejak malam itu badanku tidak enak." };
            j.Media[Kode.M3] = new EntriJurnal { Judul = "Bungkusan rambut dari sumur", Isi = "Rambut uban panjang dan kembang busuk dari dasar sumur." };
            j.Media[Kode.M4] = new EntriJurnal { Judul = "Telur ayam cemani", Isi = "Dari atas plafon dapur, berisi jarum dan rambut Ibu." };
            j.Bukti[Kode.B2] = new EntriJurnal { Judul = "Ayam cemani dari Watuireng",
                Isi = "Di sekitar sini hanya Mbah Wiryo di Watuireng yang memelihara ayam cemani." };
            j.Katanya[Kode.K1] = new EntriJurnal { Judul = "Bu Sumi itu dukun", Isi = "Gosip warga di pos ronda." };
            j.Katanya[Kode.K2] = new EntriJurnal { Judul = "Bu Sumi mengutuk keluarga Raka", Isi = "Gosip warga, tanpa bukti." };
            j.Katanya[Kode.K3] = new EntriJurnal { Judul = "Rambut di sumur milik Bu Sumi", Isi = "Tebakan warga yang melihat rambut uban di sumur." };
            EditorUtility.SetDirty(j);
        }
    }
}
