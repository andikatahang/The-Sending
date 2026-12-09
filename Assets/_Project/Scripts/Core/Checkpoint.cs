using System;
using System.IO;
using UnityEngine;

namespace TheSending.Core
{
    public static class Checkpoint
    {
        // false jika gagal menulis (file terkunci, folder read-only, disk penuh); gameplay jalan terus.
        public static bool Simpan(string folder, GameState s)
        {
            try
            {
                BerkasSave.Tulis(folder, s);
                return true;
            }
            catch (IOException e)
            {
                Debug.LogWarning($"Checkpoint gagal disimpan: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogWarning($"Checkpoint gagal disimpan: {e.Message}");
                return false;
            }
        }

        // Checkpoint awal malam: save utama plus snapshot yang tidak ditimpa checkpoint tengah malam (K66).
        public static bool SimpanAwalMalam(string folder, GameState s)
        {
            if (!Simpan(folder, s)) return false;
            try
            {
                BerkasSave.TulisAwalMalam(folder, s);
                return true;
            }
            catch (IOException e)
            {
                Debug.LogWarning($"Snapshot awal malam gagal disimpan: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogWarning($"Snapshot awal malam gagal disimpan: {e.Message}");
                return false;
            }
        }

        // Akhir epilog (K66): Daftar Ending belum penuh = "Lanjutkan" mulai dari awal malam tempat ending terjadi
        // (setelah Terlambat Kondisi dinaikkan, supaya malam itu bisa dimenangkan); penuh, tanpa snapshot,
        // snapshot rusak, atau gagal menulis = semua save dihapus. Save utama ditulis lewat .tmp (BerkasSave.Tulis).
        public static void SetelahEnding(string folder, int catatanEnding, Ending ending)
        {
            var s = CatatanEnding.Jumlah(catatanEnding) < CatatanEnding.JumlahEnding ? BerkasSave.BacaAwalMalam(folder) : null;
            if (s != null)
            {
                if (ending == Ending.Terlambat) KondisiIbu.PulihkanSetelahTerlambat(s);
                if (Simpan(folder, s)) return;
            }
            BerkasSave.Hapus(folder);
        }

        // Desain 4.2: muat checkpoint, kurangi 5, lalu simpan ulang supaya penalti tidak hilang
        // saat pemain keluar gim. null jika belum ada checkpoint.
        public static GameState MuatSetelahTertangkap(string folder)
        {
            var s = BerkasSave.Baca(folder);
            if (s == null) return null;
            KondisiIbu.SetelahTertangkap(s);
            Simpan(folder, s);
            return s;
        }
    }
}
