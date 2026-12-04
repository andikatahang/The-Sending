using UnityEditor;

namespace TheSending.EditorTools
{
    // Memperbarui aset buatan skrip: gaya PSX (aset URP/Volume), aset pengganti, prefab props asli, ikon barang,
    // prefab tangan, dan data dialog/jurnal Fase 1-7. Scene TIDAK disentuh: scene disunting tim di Editor.
    // Aset yang sudah ada diperbarui di tempat (GUID tetap) atau dilewati, jadi rujukan di scene tidak putus.
    // Batchmode: bash tools/perbarui-aset.sh (atau -executeMethod TheSending.EditorTools.PerbaruiAset.Jalankan)
    public static class PerbaruiAset
    {
        [MenuItem("The Sending/Perbarui Aset")]
        public static void Jalankan()
        {
            PembuatGayaPsx.Pasang();
            PembuatPengganti.Buat();
            PembuatAsetAsli.Buat();
            PembuatIkonBarang.Buat();
            PembuatTangan.Buat();
            PembuatDataFase1.Buat();
            PembuatDataFase2.Buat();
            PembuatDataFase3.Buat();
            PembuatDataFase4.Buat();
            PembuatDataFase5.Buat();
            PembuatDataFase6.Buat();
            PembuatDataFase7.Buat();
            AssetDatabase.SaveAssets();
        }
    }
}
