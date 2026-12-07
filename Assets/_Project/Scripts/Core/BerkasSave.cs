using System;
using System.IO;
using UnityEngine;

namespace TheSending.Core
{
    // Satu slot save: <folder>/checkpoint.json, plus snapshot awal malam <folder>/awal-malam.json (K66).
    public static class BerkasSave
    {
        public const string NamaFile = "checkpoint.json";
        public const string NamaFileAwalMalam = "awal-malam.json";

        public static string Jalur(string folder) => Path.Combine(folder, NamaFile);
        public static string JalurAwalMalam(string folder) => Path.Combine(folder, NamaFileAwalMalam);
        public static bool Ada(string folder) => File.Exists(Jalur(folder));

        // Tulis ke .tmp dulu lalu ganti file lama, supaya save lama tidak rusak jika gim mati saat menulis.
        public static void Tulis(string folder, GameState s) => TulisKe(folder, Jalur(folder), s);
        public static void TulisAwalMalam(string folder, GameState s) => TulisKe(folder, JalurAwalMalam(folder), s);

        static void TulisKe(string folder, string tujuan, GameState s)
        {
            Directory.CreateDirectory(folder);
            string sementara = tujuan + ".tmp";
            File.WriteAllText(sementara, SaveData.KeJson(s));
            if (File.Exists(tujuan)) File.Replace(sementara, tujuan, null);
            else File.Move(sementara, tujuan);
        }

        // null jika belum ada save atau file rusak; menu lalu hanya menawarkan Mulai Baru.
        public static GameState Baca(string folder) => BacaDari(Jalur(folder));

        // null jika belum ada snapshot awal malam (pemain lama) atau file rusak.
        public static GameState BacaAwalMalam(string folder) => BacaDari(JalurAwalMalam(folder));

        static GameState BacaDari(string jalur)
        {
            if (!File.Exists(jalur)) return null;
            try
            {
                return SaveData.DariJson(File.ReadAllText(jalur));
            }
            catch (FormatException e)
            {
                Debug.LogWarning($"Save rusak, diabaikan: {e.Message}");
                return null;
            }
            catch (IOException e)
            {
                Debug.LogWarning($"Save tidak bisa dibaca: {e.Message}");
                return null;
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogWarning($"Save tidak bisa dibaca: {e.Message}");
                return null;
            }
        }

        // Menghapus save utama dan snapshot awal malam.
        public static void Hapus(string folder)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var jalur in new[] { Jalur(folder), JalurAwalMalam(folder) })
            {
                File.Delete(jalur);   // aman jika file tidak ada
                File.Delete(jalur + ".tmp");
            }
        }
    }
}
