using System.IO;
using UnityEditor;
using UnityEngine;

namespace TheSending.EditorTools
{
    // Prefab tangan pengganti di Prefabs/Pengganti/TanganKanan dan TanganKiri (tidak ditimpa bila sudah ada; Prefabs/Asli
    // dengan nama sama dipakai lebih dulu). Objek Tangan (TanganPemain) dan visual barangnya ada di rig pemain tiap scene.
    // Spesifikasi model asli: docs/aset/tangan-first-person.md.
    internal static class PembuatTangan
    {
        const string FolderPengganti = "Assets/_Project/Prefabs/Pengganti";
        const string NamaGenggam = "Genggam";   // titik genggam di prefab tangan kanan (sumbu y = arah gagang)

        internal static void Buat()
        {
            BuatPrefab("TanganKanan", false);
            BuatPrefab("TanganKiri", true);
        }

        static void BuatPrefab(string nama, bool kiri)
        {
            string jalur = $"{FolderPengganti}/{nama}.prefab";
            if (File.Exists(jalur)) return;   // aturan aset pengganti: jangan timpa (mungkin sudah ditukar tim)

            float s = kiri ? -1f : 1f;
            var akar = new GameObject(nama);
            var t = akar.transform;
            // Kepalan di titik nol, gagang tegak (sumbu y); punggung tangan di sisi luar (+x kanan, -x kiri).
            Bagian(t, PrimitiveType.Cube, "KulitSawo", new Vector3(0.022f * s, 0f, 0f), new Vector3(0.028f, 0.085f, 0.085f), Vector3.zero);
            for (int i = 0; i < 4; i++)   // empat jari melingkari gagang: ruas depan lalu ujung yang menekuk ke dalam
            {
                float y = 0.03f - i * 0.02f;
                Bagian(t, PrimitiveType.Cube, "KulitSawo", new Vector3(0f, y, 0.035f), new Vector3(0.05f, 0.018f, 0.026f), Vector3.zero);
                Bagian(t, PrimitiveType.Cube, "KulitSawo", new Vector3(-0.022f * s, y, 0.012f), new Vector3(0.018f, 0.018f, 0.04f), Vector3.zero);
            }
            Bagian(t, PrimitiveType.Cube, "KulitSawo", new Vector3(-0.018f * s, 0.045f, 0f), new Vector3(0.02f, 0.02f, 0.05f), new Vector3(0f, -20f * s, 0f));   // ibu jari
            // Pergelangan dan lengan baju turun ke belakang-bawah.
            Bagian(t, PrimitiveType.Cube, "KulitSawo", new Vector3(0.012f * s, -0.053f, -0.037f), new Vector3(0.05f, 0.055f, 0.07f), new Vector3(-55f, 0f, 0f));
            Bagian(t, PrimitiveType.Cube, "BajuGelap", new Vector3(0.012f * s, -0.164f, -0.115f), new Vector3(0.085f, 0.085f, 0.24f), new Vector3(-55f, 0f, 0f));
            if (kiri)
            {
                // HP digenggam seperti gagang: layar ke sisi dalam (+x), lampu kilat di ujung depan atas.
                Bagian(t, PrimitiveType.Cube, "Gelap", new Vector3(0f, 0.06f, 0.005f), new Vector3(0.012f, 0.13f, 0.065f), Vector3.zero);
                Bagian(t, PrimitiveType.Cube, "LayarHP", new Vector3(0.0065f, 0.065f, 0.005f), new Vector3(0.001f, 0.11f, 0.056f), Vector3.zero);
                Bagian(t, PrimitiveType.Sphere, "Perak", new Vector3(0f, 0.115f, 0.03f), new Vector3(0.008f, 0.008f, 0.008f), Vector3.zero);
            }
            else new GameObject(NamaGenggam).transform.SetParent(t, false);
            PrefabUtility.SaveAsPrefabAsset(akar, jalur);
            Object.DestroyImmediate(akar);
        }

        static void Bagian(Transform induk, PrimitiveType bentuk, string material, Vector3 posisi, Vector3 ukuran, Vector3 putar)
        {
            var g = GameObject.CreatePrimitive(bentuk);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name = material;
            g.transform.SetParent(induk, false);
            g.transform.localPosition = posisi;
            g.transform.localEulerAngles = putar;
            g.transform.localScale = ukuran;
            var r = g.GetComponent<Renderer>();
            r.sharedMaterial = PembuatPengganti.Material(material);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
