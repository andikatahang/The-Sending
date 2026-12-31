using System.Collections;
using System.Collections.Generic;
using TheSending.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Titik bidik, prompt interaksi, bar Keadaan Ibu, jam, tujuan, senter, notifikasi, napas, dan kerekan.
    public class Hud : MonoBehaviour
    {
        const float LamaNotifikasi = 3f;
        // HUD simpel: semua teks putih satu font (Playfair dari tema), latar hitam 50% hanya di notifikasi dan hotbar.
        static readonly Color Terang = Color.white;
        static readonly Color Redup = new Color32(0xC8, 0xC8, 0xC8, 255);
        static readonly Color Darah = new Color32(0xB3, 0x26, 0x1E, 255);
        static readonly Color Latar = new Color(0f, 0f, 0f, 0.5f);

        [SerializeField] PemainInteraksi interaksi;
        [SerializeField] PemainGerak pemain;   // bar napas dan prompt saat bersembunyi; boleh kosong (scene tanpa pemain)

        [SerializeField] TanganPemain tangan;   // sumber hotbar; boleh kosong
        [SerializeField] string[] idIkon = new string[0];
        [SerializeField] Texture2D[] ikon = new Texture2D[0];

        VisualElement hotbar;
        string hotbarTerakhir;
        int frameBarangBaru = -1;
        VisualElement petunjukTombol, blokIbu, jamBlok, senterBaris, prompt, notifikasi, blokNapas, blokKerekan, titik;
        VisualElement isiIbu, isiBaterai, isiNapas, isiTarik, penandaTempo;
        Label jam, malam, hitungMundur, tujuan, teksNotifikasi, teksPrompt;
        bool barIbuDipanggil;   // instance, bukan static: bar Ibu tampil di prolog sejak sambutan Laras
        bool kerekanAktif;
        float kerekanProgres, kerekanKecepatan;
        readonly Queue<string> antrean = new Queue<string>();
        bool obatSelesaiTerakhir;   // Perubahan.Jam datang tiap frame hanya di Malam 7 (jam diam di malam lain); baris tujuan hanya dihitung ulang saat status obat berubah
        float sisaNotifikasi;
        string pesanTerakhir;   // pesan terakhir yang masuk antrean; null setelah semua selesai tampil
        PanelDialog panel;       // pikiran Raka tampil di panel dialog (K62); tanpa panel jatuh ke notifikasi
        KartuTeks kartu;
        readonly Queue<string[]> antreanPikir = new Queue<string[]>();
        string pikirTerakhir;
        // Barang yang sudah dilihat HUD. Inventaris.Hapus tidak mengumumkan, jadi diselaraskan di setiap perubahan.
        readonly HashSet<string> barangLama = new HashSet<string>();

        public void TampilkanBarIbu() => barIbuDipanggil = true;
        // Pikiran diantre yang belum terbuka: sutradara menunggu sebelum memulai momen otomatis (urutan tetap).
        public bool PikiranMenunggu => antreanPikir.Count > 0;
        // Barang di tangan kanan Raka (kotak hotbar terpilih); null = tangan kosong atau scene tanpa tangan.
        public string Dipegang => tangan != null ? tangan.Genggaman.Dipegang : null;

        // Dipanggil sutradara Malam 4 tiap frame. Sumbu bar tempo 0..1,25 x KecepatanTarikMaks: aman sampai 0,75, hati-hati sampai 1,0, bahaya di atasnya.
        public void Kerekan(bool menarik, float progres01, float kecepatan)
        {
            kerekanAktif = menarik;
            kerekanProgres = progres01;
            kerekanKecepatan = kecepatan;
        }

        static void Pos(VisualElement e, float kiri = -1, float atas = -1, float kanan = -1, float bawah = -1)
        {
            e.style.position = Position.Absolute;
            if (kiri >= 0) e.style.left = kiri;
            if (atas >= 0) e.style.top = atas;
            if (kanan >= 0) e.style.right = kanan;
            if (bawah >= 0) e.style.bottom = bawah;
        }

        static void Bayang(Label l) => l.style.textShadow = new TextShadow { offset = new Vector2(2, 2), color = Color.black };

        // HUD tidak boleh menelan klik.
        static void Abaikan(VisualElement e) => e.Query<VisualElement>().ForEach(x => x.pickingMode = PickingMode.Ignore);

        static VisualElement Bar(VisualElement induk, out VisualElement isi, float tinggi, Color warna)
        {
            var b = UiTk.Kotak(induk, "bar");
            b.style.height = tinggi;
            b.style.backgroundColor = new Color(1f, 1f, 1f, 0.25f);
            b.style.borderTopWidth = b.style.borderBottomWidth = b.style.borderLeftWidth = b.style.borderRightWidth = 0;
            isi = UiTk.Kotak(b, "bar-isi");
            isi.style.backgroundColor = warna;
            return b;
        }

        static void LebarTengah(VisualElement e)
        {
            e.style.left = Length.Percent(35);
            e.style.right = Length.Percent(35);
        }

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "HUD", 10);
            var t = UiTk.Teks(akar, "·");
            titik = t;
            Pos(t, kiri: 0, kanan: 0, atas: 518);
            t.style.unityTextAlign = TextAnchor.MiddleCenter;
            t.style.fontSize = 44;

            blokIbu = UiTk.Kotak(akar);
            Pos(blokIbu, kiri: 24, atas: 24);
            blokIbu.style.width = 300;
            var lbl = UiTk.Teks(blokIbu, "Keadaan Ibu");
            lbl.style.fontSize = 22; lbl.style.color = Terang; lbl.style.marginBottom = 8; Bayang(lbl);
            Bar(blokIbu, out isiIbu, 8, Darah);
            hitungMundur = UiTk.Teks(akar, "");
            Pos(hitungMundur, kiri: 24, atas: 82);
            hitungMundur.style.fontSize = 20; hitungMundur.style.color = Redup; Bayang(hitungMundur);

            jamBlok = UiTk.Kotak(akar);
            Pos(jamBlok, kiri: 0, kanan: 0, atas: 13);
            jamBlok.style.alignItems = Align.Center;
            jam = UiTk.Teks(jamBlok, "");
            jam.style.fontSize = 36; jam.style.color = Terang; Bayang(jam);
            malam = UiTk.Teks(jamBlok, "");
            malam.style.fontSize = 20; malam.style.color = Redup; Bayang(malam);

            tujuan = UiTk.Teks(akar, "");
            Pos(tujuan, kanan: 24, atas: 24);
            tujuan.style.width = 510;
            tujuan.style.fontSize = 22; tujuan.style.color = Terang; Bayang(tujuan);
            tujuan.style.whiteSpace = WhiteSpace.Normal;
            tujuan.style.unityTextAlign = TextAnchor.UpperRight;

            senterBaris = UiTk.Kotak(akar);
            Pos(senterBaris, kanan: 24, bawah: 24);
            senterBaris.style.flexDirection = FlexDirection.Row;
            senterBaris.style.alignItems = Align.Center;
            var sl = UiTk.Teks(senterBaris, "Senter");
            sl.style.fontSize = 20; sl.style.color = Terang; sl.style.marginRight = 12; Bayang(sl);
            Bar(senterBaris, out isiBaterai, 8, Terang).style.width = 135;

            prompt = UiTk.Kotak(akar);
            Pos(prompt, kiri: 0, kanan: 0, atas: 605);
            prompt.style.alignItems = Align.Center;
            teksPrompt = UiTk.Teks(prompt, "");
            teksPrompt.style.fontSize = 24; teksPrompt.style.color = Terang; Bayang(teksPrompt);

            notifikasi = UiTk.Kotak(akar);
            Pos(notifikasi, kiri: 24, bawah: 104);   // di atas label petunjuk tombol (bawah 24 + 3 baris sekitar 66 + jarak)
            notifikasi.style.maxWidth = Length.Percent(40);
            notifikasi.style.backgroundColor = Latar;
            notifikasi.style.paddingLeft = 14; notifikasi.style.paddingRight = 14;
            notifikasi.style.paddingTop = 6; notifikasi.style.paddingBottom = 6;
            teksNotifikasi = UiTk.Teks(notifikasi, "");
            teksNotifikasi.style.fontSize = 22; teksNotifikasi.style.color = Terang;
            notifikasi.style.display = DisplayStyle.None;

            blokNapas = UiTk.Kotak(akar);
            Pos(blokNapas, bawah: 194);
            LebarTengah(blokNapas);
            var nl = UiTk.Teks(blokNapas, "Napas");
            nl.style.fontSize = 22; nl.style.unityTextAlign = TextAnchor.MiddleCenter; Bayang(nl);
            Bar(blokNapas, out isiNapas, 12, (Color)new Color32(0x6D, 0x86, 0xA8, 255));
            blokNapas.style.display = DisplayStyle.None;

            blokKerekan = UiTk.Kotak(akar);
            Pos(blokKerekan, bawah: 151);
            LebarTengah(blokKerekan);
            var tl = UiTk.Teks(blokKerekan, "Tarik");
            tl.style.fontSize = 22; tl.style.unityTextAlign = TextAnchor.MiddleCenter; Bayang(tl);
            var barTarik = Bar(blokKerekan, out isiTarik, 18, Terang);
            barTarik.style.marginTop = 4; barTarik.style.marginBottom = 14;
            var tl2 = UiTk.Teks(blokKerekan, "Tempo");
            tl2.style.fontSize = 20; tl2.style.opacity = 0.8f; Bayang(tl2);
            var zona = UiTk.Kotak(blokKerekan);
            zona.style.flexDirection = FlexDirection.Row;
            zona.style.height = 16;
            var kayu = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
            zona.style.borderTopWidth = zona.style.borderBottomWidth = zona.style.borderLeftWidth = zona.style.borderRightWidth = 1;
            zona.style.borderTopColor = zona.style.borderBottomColor = zona.style.borderLeftColor = zona.style.borderRightColor = kayu;
            // 0..0,75 = 60%, 0,75..1,0 = 20%, sisanya 20% dari sumbu 0..1,25
            AddZona(zona, 60f, new Color32(0x2D, 0x5A, 0x35, 255));
            AddZona(zona, 20f, new Color32(0x8A, 0x5A, 0x10, 255));
            AddZona(zona, 20f, Darah);
            penandaTempo = UiTk.Kotak(zona);
            Pos(penandaTempo, atas: -8);
            penandaTempo.style.width = 5; penandaTempo.style.height = 32;
            penandaTempo.style.backgroundColor = Color.white;
            var petunjuk = UiTk.Kotak(blokKerekan);
            petunjuk.style.flexDirection = FlexDirection.Row;
            petunjuk.style.justifyContent = Justify.Center;
            petunjuk.style.marginTop = 14;
            var pk = UiTk.Teks(petunjuk, "[Tahan E] menarik kerekan");
            pk.style.fontSize = 22; pk.style.color = Terang; Bayang(pk);
            blokKerekan.style.display = DisplayStyle.None;

            petunjukTombol = UiTk.Kotak(akar);
            Pos(petunjukTombol, kiri: 24, bawah: 24);
            foreach (var baris in new[] { "[WASD] jalan  [Shift] lari", "[E] interaksi  [F] senter  [Q] foto  [C] kompas", "[I] inventaris  [Tab] jurnal  [1-5] barang  [Esc] jeda" })
            {
                var pt = UiTk.Teks(petunjukTombol, baris);
                pt.style.fontSize = 16; pt.style.color = new Color(1f, 1f, 1f, 0.7f);
            }

            hotbar = UiTk.Kotak(akar);
            Pos(hotbar, kiri: 0, kanan: 0, bawah: 24);
            hotbar.style.flexDirection = FlexDirection.Row;
            hotbar.style.justifyContent = Justify.Center;

            Abaikan(akar);
        }

        public const string IkonTangan = "Tangan";

        // Lima kotak tetap (Genggaman.Slot): tangan kosong lalu GameState.Hotbar; dibangun ulang hanya saat isi atau pilihan berubah.
        void PerbaruiHotbar(GameManager gm, DisplayStyle tampil)
        {
            var slot = Genggaman.Slot(gm.State);
            bool ada = tangan != null && !gm.Dijeda && !(pemain != null && pemain.Bersembunyi) && gm.State.Ending == Ending.Belum;
            hotbar.style.display = ada ? tampil : DisplayStyle.None;
            if (!ada) return;
            int dipilih = tangan.Genggaman.Indeks;
            string kunci = dipilih + "|" + string.Join(",", slot);
            if (kunci == hotbarTerakhir) return;
            hotbarTerakhir = kunci;
            hotbar.Clear();
            for (int i = 0; i < slot.Count; i++)
            {
                string id = slot[i];
                var k = UiTk.Kotak(hotbar);
                k.style.width = k.style.height = 72;
                k.style.marginLeft = k.style.marginRight = 4;
                k.style.alignItems = Align.Center;
                k.style.justifyContent = Justify.Center;
                bool pilih = i == dipilih;
                k.style.backgroundColor = Latar;
                k.style.borderTopWidth = k.style.borderBottomWidth = k.style.borderLeftWidth = k.style.borderRightWidth = pilih ? 3 : 0;
                k.style.borderTopColor = k.style.borderBottomColor = k.style.borderLeftColor = k.style.borderRightColor = Terang;
                // Kotak 1 = tangan kosong (ikon "Tangan" dari PembuatIkonBarang); kotak barang yang kosong tanpa gambar.
                var gambar = i == 0 ? IkonUntuk(IkonTangan) : id == null ? null : IkonUntuk(id);
                if (gambar != null)
                {
                    var g = new Image { image = gambar, scaleMode = ScaleMode.ScaleToFit };
                    g.style.width = g.style.height = 52;
                    if (i == 0 && !pilih) g.style.opacity = 0.6f;
                    k.Add(g);
                }
                var angka = UiTk.Teks(k, (i + 1).ToString());
                angka.style.position = Position.Absolute;
                angka.style.left = 5; angka.style.top = 1;
                angka.style.fontSize = 15;
                angka.style.color = pilih ? Terang : Redup;
            }
            Abaikan(hotbar);
        }

        Texture2D IkonUntuk(string id)
        {
            for (int i = 0; i < idIkon.Length && i < ikon.Length; i++)
                if (idIkon[i] == id) return ikon[i];
            return null;
        }

        static void AddZona(VisualElement zona, float persen, Color warna)
        {
            var z = UiTk.Kotak(zona);
            z.style.width = Length.Percent(persen);
            z.style.backgroundColor = warna;
        }

        void Start()
        {
            panel = FindAnyObjectByType<PanelDialog>();
            kartu = FindAnyObjectByType<KartuTeks>();
        }

        // Pikiran Raka (K62): dialog "Raka" tanpa jeda (pemain tetap bisa bergerak), lanjut sendiri (E mempercepat). Diantre sampai tidak ada dialog, kartu, adegan, atau
        // panel lain yang menjeda. Pikiran kembar berurutan cukup tampil sekali.
        public void Pikir(params string[] baris)
        {
            baris = Bersihkan(baris);
            if (baris.Length == 0) return;
            // Pikiran tidak boleh membekukan kejaran: selama Sosok mengejar atau menyelidiki, cukup notifikasi.
            if (SosokMemburu())
            {
                foreach (var b in baris) Tampilkan(b);
                return;
            }
            string kunci = string.Join("\n", baris);
            if (kunci == pikirTerakhir) return;
            pikirTerakhir = kunci;
            antreanPikir.Enqueue(baris);
        }

        // Membuang pikiran yang diantre dan menutup yang sedang tampil (koroutin yang menunggunya lanjut), supaya pikiran berikutnya langsung tampil.
        public void BuangPikiran()
        {
            antreanPikir.Clear();
            pikirTerakhir = null;
            if (panel != null) panel.TutupTanpaJeda();
        }

        // Untuk koroutin sutradara: tampil segera setelah panel bebas, juga selama adegan sutradara itu sendiri.
        public IEnumerator PikirDanTunggu(params string[] baris)
        {
            baris = Bersihkan(baris);
            if (baris.Length == 0) yield break;
            if (panel == null) panel = FindAnyObjectByType<PanelDialog>();   // dipanggil sebelum Start
            if (kartu == null) kartu = FindAnyObjectByType<KartuTeks>();
            if (panel == null) { foreach (var b in baris) Tampilkan(b); yield break; }
            var d = BuatPikiran(baris);
            while (panel.Terbuka || (kartu != null && kartu.Tampil)) yield return null;
            // Di tengah adegan (gim sudah terjeda) pikiran ikut menjeda; selain itu pemain tetap bisa bergerak.
            var gm = GameManager.Instance;
            bool jeda = gm != null && (gm.Dijeda || gm.Sinematik);
            while (!panel.Mulai(d, () => Destroy(d), jeda: jeda, otomatis: true))
            {
                if (d == null) yield break;   // data salah: PanelDialog sudah mencatat dan memanggil callback
                yield return null;
            }
            while (panel.Terbuka) yield return null;
        }

        static bool SosokMemburu()
        {
            foreach (var s in FindObjectsByType<SosokSantet>(FindObjectsSortMode.None))
                if (s.Keadaan != KeadaanSantet.Patroli) return true;
            return false;
        }

        // Teks kosong (field scene yang belum diisi) tidak boleh menjadi baris dialog.
        static string[] Bersihkan(string[] baris) =>
            baris == null ? new string[0] : System.Array.FindAll(baris, b => !string.IsNullOrEmpty(b));

        static DataDialog BuatPikiran(string[] baris)
        {
            var d = ScriptableObject.CreateInstance<DataDialog>();
            d.Baris = new BarisDialog[baris.Length];
            for (int i = 0; i < baris.Length; i++)
                d.Baris[i] = new BarisDialog { Pembicara = "Raka", Teks = baris[i], Akhir = i == baris.Length - 1 };
            return d;
        }

        void PutarPikir(GameManager gm)
        {
            if (antreanPikir.Count == 0) return;
            if (panel != null && (panel.Terbuka || gm.Dijeda || gm.Sinematik || (kartu != null && (kartu.Tampil || kartu.LayarHitam)))) return;
            // Pikiran yang diantre sebelum kejaran tidak boleh membekukan kejaran saat akhirnya terbuka.
            if (panel == null || SosokMemburu())
            {
                foreach (var b in antreanPikir.Dequeue()) Tampilkan(b);
                if (antreanPikir.Count == 0) pikirTerakhir = null;
                return;
            }
            var d = BuatPikiran(antreanPikir.Dequeue());
            // Callback menghancurkan d, juga saat Mulai gagal karena data salah; tanpa Destroy kedua di sini.
            panel.Mulai(d, jeda: false, otomatis: true, saatSelesai: () =>
            {
                Destroy(d);
                if (antreanPikir.Count == 0) pikirTerakhir = null;   // pikiran yang sama boleh tampil lagi nanti
            });
        }

        void OnEnable()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogWarning("Hud tidak menemukan GameManager; notifikasi perubahan tidak akan muncul.", this);
                return;
            }
            gm.Berubah += SaatBerubah;
            gm.StateDiganti += SaatStateDiganti;
            barangLama.Clear();
            barangLama.UnionWith(gm.State.Barang);
            PerbaruiTujuan();
        }

        void OnDisable()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.Berubah -= SaatBerubah;
            gm.StateDiganti -= SaatStateDiganti;
        }

        // Notifikasi milik state lama tidak berlaku lagi setelah save dimuat.
        void SaatStateDiganti()
        {
            antrean.Clear();
            antreanPikir.Clear();
            pikirTerakhir = null;
            AturNotifikasi("");
            sisaNotifikasi = 0f;
            pesanTerakhir = null;
            barangLama.Clear();
            barangLama.UnionWith(GameManager.Instance.State.Barang);
            PerbaruiTujuan();
        }

        // Teks tujuan sementara dari sutradara (mis. "Kembali ke kamar Ibu"); null = kembali ke TujuanMalam.BarisHud.
        string tujuanSementara;
        public string TujuanSementara
        {
            get => tujuanSementara;
            set { tujuanSementara = value; PerbaruiTujuan(); }
        }

        void PerbaruiTujuan()
        {
            var gm = GameManager.Instance;
            if (gm == null || tujuan == null) return;
            obatSelesaiTerakhir = JamGim.ObatSelesai(gm.State);
            string baris = tujuanSementara ?? TujuanMalam.BarisHud(gm.State);
            tujuan.text = string.IsNullOrEmpty(baris) ? "" : "Tujuan: " + baris;
        }

        // Pesan kembar berurutan (memotret ulang, perubahan ganda dari satu aksi) cukup tampil sekali.
        public void Tampilkan(string pesan)
        {
            if (string.IsNullOrEmpty(pesan) || pesan == pesanTerakhir) return;
            pesanTerakhir = pesan;
            antrean.Enqueue(pesan);
        }

        void SaatBerubah(Perubahan p)
        {
            barangLama.IntersectWith(GameManager.Instance.State.Barang);   // barang dihapus (abu dikubur) = baru lagi bila didapat lagi
            if (p == Perubahan.Jam) { if (JamGim.ObatSelesai(GameManager.Instance.State) != obatSelesaiTerakhir) PerbaruiTujuan(); }
            else PerbaruiTujuan();
            switch (p)
            {
                case Perubahan.Bukti: Tampilkan("Bukti baru masuk Papan Bukti (Jurnal [Tab])."); break;
                case Perubahan.Katanya: Tampilkan("Papan Bukti diperbarui (Jurnal [Tab])."); break;
                case Perubahan.Diary: Tampilkan("Halaman buku harian ditemukan. Baca di Jurnal [Tab]."); break;
                case Perubahan.Media: Tampilkan("Media santet masuk Papan Bukti (Jurnal [Tab])."); break;
                case Perubahan.Barang: BarangBaru(GameManager.Instance.State); break;
                case Perubahan.Foto: Tampilkan("Foto masuk Papan Bukti (Jurnal [Tab])."); break;
            }
        }

        // Barang media sudah diumumkan Perubahan.Media. Satu aksi bisa menambah beberapa barang dalam satu frame
        // (garam + korek): cukup satu pesan. Inventaris.Hapus tidak mengumumkan, jadi Barang = penambahan.
        void BarangBaru(GameState s)
        {
            HotbarPenuh(s);
            if (s.Barang.Count == 0 || Time.frameCount == frameBarangBaru) return;
            if (s.Barang[s.Barang.Count - 1].StartsWith("Media", System.StringComparison.Ordinal)) return;
            frameBarangBaru = Time.frameCount;
            Tampilkan("Barang baru masuk inventaris [I].");
        }

        // Barang bisa-dipegang yang baru ditambah tetapi tidak muat di hotbar (termasuk media, yang harus dipegang di anglo)
        // diberi tahu sekali per barang. Semua barang sejak perubahan terakhir diperiksa (garam + korek sekaligus).
        void HotbarPenuh(GameState s)
        {
            foreach (string id in s.Barang)
            {
                if (barangLama.Add(id) && Genggaman.BisaDipegang(id) && System.Array.IndexOf(s.Hotbar, id) < 0)
                    Tampilkan($"Kotak barang penuh. Buka [I] lalu seret {Inventaris.Nama(id)} ke kotak 2-5.");
            }
        }

        void AturNotifikasi(string teks)
        {
            teksNotifikasi.text = teks;
            notifikasi.style.display = teks.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        void AturPrompt(string teks) => teksPrompt.text = teks;

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var s = gm.State;

            // Saat adegan berskrip hanya notifikasi yang tampil (teks pengganti suara harus tetap terbaca).
            var tampil = gm.Sinematik ? DisplayStyle.None : DisplayStyle.Flex;
            bool barIbu = s.MalamKe >= 1 || barIbuDipanggil;
            blokIbu.style.display = barIbu ? tampil : DisplayStyle.None;
            titik.style.display = jamBlok.style.display = senterBaris.style.display = prompt.style.display = tampil;
            petunjukTombol.style.display = gm.State.Ending == Ending.Belum ? tampil : DisplayStyle.None;
            tujuan.style.display = tujuan.text.Length == 0 ? DisplayStyle.None : tampil;
            PerbaruiHotbar(gm, tampil);
            PutarPikir(gm);
            isiIbu.style.width = Length.Percent(Mathf.Clamp(s.KondisiIbu, 0, 100));
            string mundur = TeksHitungMundur(s);
            hitungMundur.text = mundur;
            hitungMundur.style.display = mundur.Length == 0 ? DisplayStyle.None : tampil;

            AturPrompt(pemain != null && pemain.Bersembunyi ? "[E] Keluar     [Spasi] Tahan napas"
                : interaksi != null && interaksi.Sasaran != null ? $"[E] {interaksi.Sasaran.Prompt}" : "");
            jam.text = JamGim.Format(s.MenitGim);
            jam.style.display = s.MalamKe == 7 ? DisplayStyle.Flex : DisplayStyle.None;   // Malam 0-6: jam mengikuti cerita, tidak tampil
            malam.text = s.MalamKe >= 1 ? KalenderJawa.JudulMalam(s.MalamKe) : "";
            malam.style.display = malam.text.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;

            isiBaterai.style.width = Length.Percent(Mathf.Clamp(s.BateraiPersen, 0f, 100f));
            isiBaterai.style.backgroundColor = s.BateraiPersen <= 20f ? Darah : Terang;

            float napas = SisaNapas();
            blokNapas.style.display = napas >= 0f && !gm.Sinematik ? DisplayStyle.Flex : DisplayStyle.None;
            if (napas >= 0f) isiNapas.style.width = Length.Percent(napas * 100f);

            blokKerekan.style.display = kerekanAktif && !gm.Sinematik ? DisplayStyle.Flex : DisplayStyle.None;
            if (kerekanAktif)
            {
                isiTarik.style.width = Length.Percent(Mathf.Clamp01(kerekanProgres) * 100f);
                penandaTempo.style.left = Length.Percent(Mathf.Clamp01(kerekanKecepatan / (1.25f * Core.KerekanSumur.KecepatanTarikMaks)) * 100f);
            }

            if (sisaNotifikasi > 0f)
            {
                sisaNotifikasi -= Time.unscaledDeltaTime;
                if (sisaNotifikasi > 0f) return;
                AturNotifikasi("");
                if (antrean.Count == 0) pesanTerakhir = null;   // pesan yang sama boleh tampil lagi nanti
            }
            else if (antrean.Count > 0)
            {
                AturNotifikasi(antrean.Dequeue());
                sisaNotifikasi = LamaNotifikasi;
            }
        }

        // Bar napas tampil selama menahan napas dan selama napas belum pulih penuh; -1 = sembunyi.
        float SisaNapas()
        {
            if (pemain == null) return -1f;
            var n = pemain.Napas;
            if (!n.SedangMenahan && n.Sisa >= Napas.BatasDetik) return -1f;
            return n.Sisa / Napas.BatasDetik;
        }

        // Game Story Malam 2: hitung mundur menuju weton Ibu, Selasa Kliwon (Malam 7).
        static string TeksHitungMundur(GameState s)
        {
            if (!KalenderJawa.HitungMundurBerjalan(s)) return "";
            int sisa = KalenderJawa.SisaMalamKeSelasaKliwon(s.MalamKe);
            string teks = sisa == 0 ? "Malam ini Selasa Kliwon" : $"Selasa Kliwon: {sisa} malam lagi";
            if (s.MalamKe == 7)
                return $"Malam ini Selasa Kliwon\nTengah malam: {Mathf.CeilToInt(JamGim.SisaDetikMalam7(s) / 60f)} menit lagi";
            return teks;
        }
    }
}
