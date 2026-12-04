using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TheSending.EditorTools
{
    // Ruang tengah rumah keluarga diperbesar 1,5 m ke dua arah (rencana editor-driven, Task 1) tanpa mengubah angka
    // di setiap pembuat: angka di pembuat tetap denah lama, lalu PembuatRumahKeluarga.Buat memetakan seluruh scene
    // sekali sebelum disimpan (Terapkan). Pita 1,5 m disisipkan di garis potong x = GarisX dan z = GarisZ:
    // - GarisX 0,88: di antara pintu depan/dapur (|x| <= 0,675) dan saka timur (x >= 1,275); pekarangan ikut melebar.
    // - GarisZ 2,855: di antara collider ketuk saka selatan (z <= 2,85) dan laci meja ruang tengah (z >= 2,86); kamar Raka dan kamar mandi ikut memanjang.
    // Titik di sisi jauh bergeser 1,5 m; balok (lantai, dinding, plafon, blandar) dan zona tanpa visual yang melintasi garis
    // diperpanjang 1,5 m. Arah hadap titik (Titik) dihitung ulang dari sasaran yang juga dipetakan; Timeline (Gerak) juga.
    internal static class PetaRumah
    {
        internal const float GarisX = 0.88f, GarisZ = 2.855f, Pita = 1.5f;

        // Aktif hanya selama PembuatRumahKeluarga.Buat; scene lain tidak dipetakan.
        internal static bool Aktif;
        static readonly Dictionary<Transform, Vector3> Sasaran = new Dictionary<Transform, Vector3>();

        internal static void Mulai() { Aktif = true; Sasaran.Clear(); }
        internal static void Selesai() { Aktif = false; Sasaran.Clear(); }

        internal static Vector3 Peta(Vector3 p) =>
            new Vector3(p.x > GarisX ? p.x + Pita : p.x, p.y, p.z > GarisZ ? p.z + Pita : p.z);

        // Dipanggil PembuatRig.Titik: sasaran hadap disimpan supaya arah dihitung ulang setelah dipetakan.
        internal static void CatatSasaran(Transform titik, Vector3 menghadap)
        {
            if (Aktif) Sasaran[titik] = menghadap;
        }

        // Posisi dan putaran titik setelah pemetaan (untuk kunci Timeline yang dibuat sebelum scene dipetakan).
        internal static (Vector3 posisi, Quaternion putar) Pose(Transform t)
        {
            if (!Aktif) return (t.position, t.rotation);
            var p = Peta(t.position);
            return (p, Sasaran.TryGetValue(t, out var s) ? Quaternion.LookRotation(Peta(s) - p) : t.rotation);
        }

        // Memetakan semua objek akar scene. Objek di titik nol tanpa putaran/skala (kelompok, misalnya TujuhPaku)
        // diturunkan ke anaknya; instance prefab Dekor_RumahKeluarga tidak (prefabnya dipetakan sendiri, MigrasiDekor).
        internal static void Terapkan(IEnumerable<GameObject> akar)
        {
            foreach (var g in akar) Objek(g.transform);
        }

        static void Objek(Transform t)
        {
            bool kelompok = t.localPosition == Vector3.zero && t.localRotation == Quaternion.identity && t.localScale == Vector3.one
                && t.childCount > 0 && t.GetComponent<Collider>() == null && !PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject);
            if (kelompok)
            {
                foreach (Transform anak in t) Objek(anak);
                return;
            }
            var lama = t.position;
            var mf = t.GetComponent<MeshFilter>();
            if (mf != null && PembuatAsetAsli.MeshKubus(mf.sharedMesh)) Balok(t);
            else if (t.GetComponentInChildren<Renderer>(true) == null && t.TryGetComponent<BoxCollider>(out var kotak)) Zona(t, kotak);
            else t.position = Peta(lama);
            if (Sasaran.TryGetValue(t, out var s)) t.rotation = Quaternion.LookRotation(Peta(s) - t.position);
        }

        // Rentang [min, max] satu sumbu setelah pita disisipkan di garis.
        static (float min, float max) Rentang(float min, float max, float garis) =>
            (min > garis ? min + Pita : min, max > garis ? max + Pita : max);

        static (Vector3 min, Vector3 max) Kotak(Vector3 min, Vector3 max)
        {
            var (x0, x1) = Rentang(min.x, max.x, GarisX);
            var (z0, z1) = Rentang(min.z, max.z, GarisZ);
            return (new Vector3(x0, min.y, z0), new Vector3(x1, max.y, z1));
        }

        // Balok bermesh KubusMeter (localScale = ukuran): diperpanjang jika melintasi garis, mesh diganti ukuran baru.
        static void Balok(Transform t)
        {
            if (t.rotation != Quaternion.identity || t.childCount > 0)
            {
                if (Melintas(t.position - t.lossyScale / 2f, t.position + t.lossyScale / 2f)) Debug.LogWarning($"[PetaRumah] Balok {t.name} berputar/beranak tidak diperpanjang.");
                t.position = Peta(t.position);
                return;
            }
            var ukuran = t.lossyScale;
            var (min, max) = Kotak(t.position - ukuran / 2f, t.position + ukuran / 2f);
            t.position = (min + max) / 2f;
            var baru = max - min;
            if (baru != ukuran)
            {
                t.localScale = baru;
                PemulihUvBalok.Rapikan(t.gameObject);
                Debug.Log($"[PetaRumah] Balok {t.name} diperpanjang {ukuran} -> {baru} di {t.position}");
            }
        }

        // Zona/batas tanpa visual: collider diperpanjang jika melintasi garis; titik nol objek dipetakan seperti titik.
        static void Zona(Transform t, BoxCollider kotak)
        {
            if (t.rotation != Quaternion.identity || t.lossyScale != Vector3.one)
            {
                t.position = Peta(t.position);
                return;
            }
            var pusat = t.position + kotak.center;
            var (min, max) = Kotak(pusat - kotak.size / 2f, pusat + kotak.size / 2f);
            t.position = Peta(t.position);
            if (max - min != kotak.size) Debug.Log($"[PetaRumah] Zona {t.name} diperpanjang {kotak.size} -> {max - min}");
            kotak.center = (min + max) / 2f - t.position;
            kotak.size = max - min;
        }

        static bool Melintas(Vector3 min, Vector3 max) =>
            (min.x <= GarisX && max.x > GarisX) || (min.z <= GarisZ && max.z > GarisZ);

        // Pemeriksaan: benda bervisual yang hanya digeser (tidak diperpanjang) padahal melintasi garis. Dicatat untuk laporan.
        internal static void LaporMelintas(IEnumerable<GameObject> akar)
        {
            foreach (var g in akar)
                foreach (var r in g.GetComponentsInChildren<Renderer>(true))
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && PembuatAsetAsli.MeshKubus(mf.sharedMesh) && r.transform.rotation == Quaternion.identity) continue;
                    var b = r.bounds;
                    if (b.size == Vector3.zero) continue;
                    // Setelah pemetaan pita (garis..garis+pita) kosong; visual yang menyentuhnya tadinya melintasi garis.
                    if ((b.min.x < GarisX + Pita && b.max.x > GarisX) || (b.min.z < GarisZ + Pita && b.max.z > GarisZ))
                        Debug.Log($"[PetaRumah] Visual di dekat pita: {Jalur(r.transform)} batas {b.min:F2}..{b.max:F2}");
                }
        }

        static string Jalur(Transform t) => t.parent == null ? t.name : Jalur(t.parent) + "/" + t.name;
    }
}
