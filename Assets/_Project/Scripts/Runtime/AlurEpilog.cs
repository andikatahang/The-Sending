using System;
using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Satu bidikan epilog (butir 34): suara (opsional) lalu teks gaya telepon Prolog (teks putih di layar hitam, E lanjut).
    // set + timeline hanya untuk gambar Daftar Ending (pose awal kamera); set tidak pernah tampil lagi.
    [Serializable]
    public class BidikanEpilog
    {
        public GameObject set;
        public PemutarTimeline timeline;    // hanya pose kamera untuk gambar
        public bool pagi;
        public string judul;                // pembicara; tanpa teks = judul saja yang tampil
        [TextArea] public string teks;      // "kalimat\n(terjemahan)" dipisah menjadi terjemahan
        public DataDialog dialog;           // opsional, menggantikan judul/teks
        public Suara suara;                 // opsional
    }

    // Sutradara Scene_Epilog (K50-A): GameManager memuat scene ini begitu State.Ending terisi. Kartu judul ending lalu teks per bidikan (gaya telepon),
    // lalu save menjadi awal malam ending itu atau dihapus jika Daftar Ending penuh (K52, K66) dan kembali ke menu utama. Tidak ada pemain. Kartu pesan penutup dihapus (butir 35).
    public class AlurEpilog : MonoBehaviour
    {
        static readonly Color KabutPagi = new Color32(0x9A, 0x9C, 0x98, 0xFF), AmbienPagi = new Color32(0x6A, 0x66, 0x5E, 0xFF);

        [SerializeField] BidikanEpilog[] sejati, fitnah, balas, terlambat;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog panelDialog;
        [SerializeField] Suara musik;
        [SerializeField] Camera kamera;
        [SerializeField] Light cahayaPagi;

        Color kabutMalam, ambienMalam;

        void Start()
        {
            kartu.HitamSeketika();
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurEpilog butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            if (gm.State.Ending == Ending.Belum)
            {
                gm.MuatScene(GameManager.SceneMenuUtama);
                return;
            }
            kabutMalam = RenderSettings.fogColor;
            ambienMalam = RenderSettings.ambientLight;
            StartCoroutine(Putar(gm));
        }

        BidikanEpilog[] Daftar(Ending e) => e switch
        {
            Ending.Sejati => sejati,
            Ending.Fitnah => fitnah,
            Ending.BalasDendam => balas,
            _ => terlambat,
        };

        IEnumerator Putar(GameManager gm)
        {
            var ending = gm.State.Ending;
            PenyimpanEnding.Catat(ending);
            var daftar = Daftar(ending);
            // Gambar Daftar Ending diambil diam-diam di balik layar hitam dari bidikan pertama yang punya set.
            foreach (var b in daftar)
            {
                if (b.set == null) continue;
                Siapkan(b);
                if (b.timeline != null) b.timeline.EvaluasiAwal();
                TangkapGambar(ending);
                break;
            }
            foreach (var x in daftar) if (x.set != null) x.set.SetActive(false);
            if (musik != null) musik.Putar();
            yield return kartu.Tampilkan($"{CatatanEnding.Judul(ending)}: {CatatanEnding.Subjudul(ending)}", "", 0f, tetapHitam: true);
            foreach (var b in daftar)
            {
                if (b.suara != null) b.suara.Putar();
                var data = b.dialog != null ? b.dialog : DialogDari(b);
                if (data != null) yield return panelDialog.MulaiDanTunggu(data, telepon: true);
                if (data != null && data != b.dialog) Destroy(data);
            }
            gm.SetelahEnding();   // K66: daftar ending belum penuh = Lanjutkan dari awal malam ending ini
            gm.MulaiBaru();
            gm.MuatScene(GameManager.SceneMenuUtama);
        }

        // Satu baris telepon dari judul/teks bidikan. Teks "kalimat\n(terjemahan)" dipisah.
        static DataDialog DialogDari(BidikanEpilog b)
        {
            string pembicara = b.judul ?? "", teks = b.teks ?? "", terjemahan = "";
            if (teks == "") { teks = pembicara; pembicara = ""; }
            if (teks == "") return null;
            int i = teks.LastIndexOf("\n(", StringComparison.Ordinal);
            if (i > 0 && teks.EndsWith(")"))
            {
                terjemahan = teks.Substring(i + 2, teks.Length - i - 3);
                teks = teks.Substring(0, i).TrimEnd();
            }
            var d = ScriptableObject.CreateInstance<DataDialog>();
            d.Baris = new[] { new BarisDialog { Pembicara = pembicara, Teks = teks, Terjemahan = terjemahan, Akhir = true } };
            return d;
        }

        void TangkapGambar(Ending e)
        {
            var rt = new RenderTexture(480, 270, 24);
            var tex = new Texture2D(480, 270, TextureFormat.RGB24, false);
            var lama = RenderTexture.active;
            try
            {
                kamera.targetTexture = rt;
                kamera.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, 480, 270), 0, 0);
                tex.Apply();
                System.IO.File.WriteAllBytes(PenyimpanEnding.JalurGambar(e), tex.EncodeToPNG());
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Gambar ending tidak tersimpan: {ex.Message}");
            }
            finally
            {
                kamera.targetTexture = null;
                RenderTexture.active = lama;
                Destroy(rt);
                Destroy(tex);
            }
        }

        // Hanya set bidikan ini yang menyala; cahaya pagi atau malam. Tanpa set: latar hitam (kartu memudar tanpa terlihat).
        void Siapkan(BidikanEpilog b)
        {
            foreach (var daftar in new[] { sejati, fitnah, balas, terlambat })
                foreach (var x in daftar)
                    if (x.set != null) x.set.SetActive(x.set == b.set);
            if (b.set != null) b.set.SetActive(true);
            RenderSettings.fogColor = b.pagi ? KabutPagi : kabutMalam;
            RenderSettings.ambientLight = b.pagi ? AmbienPagi : ambienMalam;
            cahayaPagi.enabled = b.pagi;
            kamera.backgroundColor = b.set == null ? Color.black : RenderSettings.fogColor;
        }
    }
}
