using System.Collections.Generic;
using System.IO;
using TheSending.Core;
using TheSending.Runtime;
using UnityEditor;
using UnityEngine;
using static TheSending.EditorTools.PembuatSandbox;

namespace TheSending.EditorTools
{
    // Tangan first person (TanganPemain) di bawah kamera pemain. Dipanggil PembuatRig, jadi ada di semua scene gameplay.
    // Prefab tangan pengganti di Prefabs/Pengganti/TanganKanan dan TanganKiri (tidak ditimpa bila sudah ada; Prefabs/Asli
    // dengan nama sama dipakai lebih dulu). Visual barang di tangan kanan dibuat di scene. Spesifikasi model asli: docs/aset/tangan-first-person.md.
    internal static class PembuatTangan
    {
        const string FolderAsli = "Assets/_Project/Prefabs/Asli", FolderPengganti = "Assets/_Project/Prefabs/Pengganti";
        const string NamaGenggam = "Genggam";   // titik genggam di prefab tangan kanan (sumbu y = arah gagang)

        // Barang yang bisa dipegang -> prefab visual (Asli, selain itu Pengganti) dan panjang terbesarnya di tangan (meter).
        // Tabel ikon (PembuatIkonBarang) tidak dipakai langsung: ia sengaja melewati beberapa prefab yang kurang terbaca
        // sebagai ikon, padahal di tangan cukup jelas. Kunci tanpa prefab digambar dari bentuk dasar.
        static readonly (string id, string prefab, float panjang)[] Barang =
        {
            (Inventaris.Linggis, "Linggis", 0.55f), (Inventaris.Tang, "Tang", 0.2f), (Inventaris.Pacul, "Pacul", 0.55f),
            (Inventaris.Galah, "Galah", 0.8f), (Inventaris.Pengait, "PengaitBesi", 0.22f), (Inventaris.TaliTambang, "TaliTambang", 0.18f),
            (Inventaris.TehHangat, "GelasTeh", 0.1f), (Inventaris.SisaMakanan, "SisaMakanan", 0.16f),
            (Inventaris.KunciGudang, null, 0.07f), (Inventaris.KunciLaci, null, 0.05f),
        };

        internal static void Buat()
        {
            BuatPrefab("TanganKanan", false);
            BuatPrefab("TanganKiri", true);
        }

        internal static TanganPemain Pasang(Transform kamera, PemainGerak pemain, SenterHP senter)
        {
            Buat();

            var akar = new GameObject("Tangan");
            akar.transform.SetParent(kamera, false);
            // Di bawah tengah layar, sekitar 0,4 m di depan kamera (near clip 0,05); FOV 60 jadi titik bidik bebas.
            var kanan = Salin("TanganKanan", akar.transform, new Vector3(0.2f, -0.19f, 0.42f), new Vector3(20f, -10f, 8f));
            var kiri = Salin("TanganKiri", akar.transform, new Vector3(-0.2f, -0.2f, 0.4f), new Vector3(20f, 60f, -10f));

            var genggam = kanan.transform.Find(NamaGenggam) ?? kanan.transform;
            var id = new List<string>();
            var visual = new List<GameObject>();
            foreach (var b in Barang)
            {
                id.Add(b.id);
                visual.Add(VisualBarang(b.id, b.prefab, b.panjang, genggam));
            }
            Dekorasi(akar);

            var tangan = akar.AddComponent<TanganPemain>();
            Set(tangan, "pemain", pemain);
            Set(tangan, "senter", senter);
            Set(tangan, "tanganKanan", kanan);
            Set(tangan, "tanganKiri", kiri);
            var so = new SerializedObject(tangan);
            var pId = so.FindProperty("idBarang");
            var pVis = so.FindProperty("visualBarang");
            pId.arraySize = pVis.arraySize = id.Count;
            for (int i = 0; i < id.Count; i++)
            {
                pId.GetArrayElementAtIndex(i).stringValue = id[i];
                pVis.GetArrayElementAtIndex(i).objectReferenceValue = visual[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return tangan;
        }

        // Salinan biasa (bukan instance prefab) supaya collider dan bayangan bisa dibuang; scene toh dibangun ulang skrip.
        static GameObject Salin(string nama, Transform induk, Vector3 posisi, Vector3 putar)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{FolderAsli}/{nama}.prefab")
                ?? AssetDatabase.LoadAssetAtPath<GameObject>($"{FolderPengganti}/{nama}.prefab")
                ?? throw new FileNotFoundException($"Prefab {nama} tidak ada di Prefabs/Asli maupun Prefabs/Pengganti.");
            var g = Object.Instantiate(prefab, induk, false);
            g.name = nama;
            g.transform.localPosition = posisi;
            g.transform.localEulerAngles = putar;
            return g;
        }

        // Dekorasi saja: tanpa collider (raycast E/Q) dan tanpa bayangan (senter di kamera akan membayangkan tangan ke dunia).
        static void Dekorasi(GameObject akar)
        {
            foreach (var c in akar.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var r in akar.GetComponentsInChildren<Renderer>(true))
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
        }

        // Barang diskalakan ke `panjang`; benda panjang (alat) ditegakkan searah gagang dan dipegang di sepertiga bawah.
        static GameObject VisualBarang(string id, string namaPrefab, float panjang, Transform genggam)
        {
            var wadah = new GameObject(id);
            wadah.transform.SetParent(genggam, false);
            wadah.SetActive(false);

            GameObject benda = null;
            if (namaPrefab != null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{FolderAsli}/{namaPrefab}.prefab")
                    ?? AssetDatabase.LoadAssetAtPath<GameObject>($"{FolderPengganti}/{namaPrefab}.prefab");
                if (prefab != null) benda = Object.Instantiate(prefab);
                else Debug.LogWarning($"Prefab {namaPrefab} untuk barang di tangan ({id}) tidak ada; memakai bentuk dasar.");
            }
            if (benda == null) benda = Kunci(id == Inventaris.KunciGudang ? "Kuningan" : "Logam");
            // Bungkus di titik nol: batas diukur di ruang pembungkus, putaran/skala akar prefab tetap utuh.
            var isi = new GameObject(namaPrefab ?? "Kunci");
            benda.transform.SetParent(isi.transform, true);

            var batas = new Bounds();
            bool ada = false;
            foreach (var r in isi.GetComponentsInChildren<Renderer>())
            {
                if (!ada) { batas = r.bounds; ada = true; }
                else batas.Encapsulate(r.bounds);
            }
            var u = batas.size;
            int sumbu = u.x >= u.y && u.x >= u.z ? 0 : u.y >= u.z ? 1 : 2;
            float terbesar = Mathf.Max(u.x, u.y, u.z, 0.001f);
            float kedua = sumbu == 0 ? Mathf.Max(u.y, u.z) : sumbu == 1 ? Mathf.Max(u.x, u.z) : Mathf.Max(u.x, u.y);
            bool alat = terbesar > 2f * kedua;
            var putar = alat ? Quaternion.FromToRotation(sumbu == 0 ? Vector3.right : sumbu == 1 ? Vector3.up : Vector3.forward, Vector3.up) : Quaternion.identity;
            float skala = panjang / terbesar;

            isi.transform.SetParent(wadah.transform, false);
            isi.transform.localRotation = putar;
            isi.transform.localScale = Vector3.one * skala;
            var tujuan = alat ? Vector3.up * (0.3f * panjang) : Vector3.zero;
            isi.transform.localPosition = tujuan - putar * (batas.center * skala);
            return wadah;
        }

        // Kunci pengganti: daun kunci mencuat dari kepalan, kepala kunci di dalam genggaman.
        static GameObject Kunci(string material)
        {
            var akar = new GameObject("Kunci");
            Bagian(akar.transform, PrimitiveType.Cube, material, new Vector3(0f, 0f, 0f), new Vector3(0.006f, 0.028f, 0.026f), Vector3.zero);
            Bagian(akar.transform, PrimitiveType.Cylinder, material, new Vector3(0f, 0.035f, 0f), new Vector3(0.008f, 0.022f, 0.008f), Vector3.zero);
            Bagian(akar.transform, PrimitiveType.Cube, material, new Vector3(0f, 0.045f, 0.007f), new Vector3(0.004f, 0.016f, 0.008f), Vector3.zero);
            return akar;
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
