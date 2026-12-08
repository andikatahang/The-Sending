using System;
using System.Collections;
using TheSending.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Kotak dialog di bawah layar. E atau klik kiri melanjutkan; tombol 1-4 memilih jawaban.
    // Jalan setelah PemainInteraksi: di frame tutup gim masih di-pause saat E dibaca, jadi E tidak membuka dialog lagi.
    [DefaultExecutionOrder(100)]
    public class PanelDialog : MonoBehaviour
    {
        const int MaksPilihan = PemeriksaDialog.MaksPilihan;

        static readonly Color Redup = new Color32(0xC8, 0xC8, 0xC8, 255);

        VisualElement kotak, daftarPilihan;
        Label ucapan, terjemahan, petunjuk;
        string awalan = "";   // "<b>Sopir:</b> " sebelum ucapan yang diketik
        JalannyaDialog dialog;
        DataDialog sumber;
        Action saatSelesai;
        int frameMulai;
        string teksPenuh = "";
        float waktuKetik;
        float waktuTahan;      // detik (unscaled) sejak baris selesai diketik, untuk dialog otomatis
        bool terjemahanTampil;
        bool menjeda;          // false = pikiran Raka: gim jalan, pemain tetap bisa bergerak, E melanjutkan
        bool otomatis;         // baris maju sendiri setelah EfekKetik.TahanOtomatis (E tetap mempercepat)
        AudioSource suaraKetik;
        const float VolumeKetik = 0.15f;

        // Pikiran Raka yang tidak menjeda sedang tampil: E milik panel ini, bukan untuk interaksi atau keluar persembunyian.
        public bool TerbukaTanpaJeda => Terbuka && !menjeda;

        public bool Terbuka => dialog != null;
        // Nomor pilihan terakhir (0..) pada dialog yang sedang/terakhir berjalan; -1 = belum memilih (sidang Malam 6).
        public int PilihanTerakhir { get; private set; } = -1;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Dialog", 45);   // di atas kartu hitam (40): dialog telepon Prolog
            kotak = UiTk.Kotak(akar);
            kotak.pickingMode = PickingMode.Ignore;
            kotak.style.position = Position.Absolute;
            kotak.style.paddingTop = 24;
            kotak.style.paddingBottom = 20;

            // Nama pembicara ditulis tebal di depan ucapan ("Sopir: ..."), bukan label terpisah.
            var gulir = UiTk.Gulir(kotak);
            gulir.style.flexShrink = 1;
            ucapan = UiTk.Teks(gulir, "", "teks");
            ucapan.style.fontSize = 30;
            terjemahan = UiTk.Teks(gulir, "", "teks");
            terjemahan.style.fontSize = 24;
            terjemahan.style.unityFontStyleAndWeight = FontStyle.Italic;
            terjemahan.style.opacity = 0.7f;
            terjemahan.style.marginTop = 6;
            daftarPilihan = UiTk.Kotak(gulir);
            daftarPilihan.style.marginTop = 14;

            petunjuk = UiTk.Teks(kotak, "[E] lanjut", "teks");
            petunjuk.style.alignSelf = Align.FlexEnd;
            petunjuk.style.fontSize = 20;
            foreach (var l in new[] { ucapan, terjemahan }) l.style.color = Color.white;
            petunjuk.style.color = Redup;
            foreach (var e in new VisualElement[] { ucapan, terjemahan, daftarPilihan, petunjuk }) e.pickingMode = PickingMode.Ignore;
            Tampilkan(false);

            suaraKetik = gameObject.AddComponent<AudioSource>();
            suaraKetik.clip = Resources.Load<AudioClip>("FastTyping");
            suaraKetik.loop = true;
            suaraKetik.playOnAwake = false;
            suaraKetik.volume = VolumeKetik;
            suaraKetik.ignoreListenerPause = true;
            // Prioritas tertinggi dan 2D: sejak rumah dan desa satu scene, banyak loop berbunyi dan suara pelan ini divirtualkan.
            suaraKetik.priority = 0;
            suaraKetik.spatialBlend = 0f;
            suaraKetik.bypassReverbZones = true;
            if (suaraKetik.clip != null) suaraKetik.clip.LoadAudioData();
            else Debug.LogWarning("PanelDialog: Resources/FastTyping tidak ditemukan, dialog tanpa suara ketik.", this);
            var mixer = Resources.Load<UnityEngine.Audio.AudioMixer>(PenyimpanPengaturan.JalurMixer);
            var grup = mixer != null ? mixer.FindMatchingGroups("SFX") : null;
            if (grup != null && grup.Length > 0) suaraKetik.outputAudioMixerGroup = grup[0];
        }

        // Bunyi ketik hanya selama huruf masih bermunculan.
        void AturSuaraKetik(bool mengetik)
        {
            if (suaraKetik == null || suaraKetik.clip == null) return;
            if (mengetik && !suaraKetik.isPlaying) suaraKetik.Play();
            else if (!mengetik && suaraKetik.isPlaying) suaraKetik.Stop();
        }

        // Biasa: teks putih di atas kotak hitam 90% di bawah layar. Telepon: tanpa latar, teks di tengah.
        void AturGaya(bool telepon)
        {
            var s = kotak.style;
            s.backgroundColor = telepon ? Color.clear : new Color(0f, 0f, 0f, 0.9f);
            // Telepon: kotak selebar layar sampai dekat bawah (teks dijaga 15% dari tepi lewat padding), supaya petunjuk [E]
            // bisa di pojok kanan bawah layar seperti dialog biasa, bukan di bawah teks di tengah.
            s.left = s.right = Length.Percent(telepon ? 0 : 12.5f);
            s.paddingLeft = s.paddingRight = telepon ? new StyleLength(Length.Percent(15)) : new StyleLength(36);
            if (telepon) { s.top = Length.Percent(30); s.bottom = Length.Percent(4); s.maxHeight = StyleKeyword.None; }
            else { s.top = StyleKeyword.Auto; s.bottom = Length.Percent(5.5f); s.maxHeight = Length.Percent(40); }
            var rata = telepon ? TextAnchor.UpperCenter : TextAnchor.UpperLeft;
            foreach (var l in new[] { ucapan, terjemahan }) l.style.unityTextAlign = rata;
            petunjuk.style.position = telepon ? Position.Absolute : Position.Relative;
            petunjuk.style.right = telepon ? new StyleLength(Length.Percent(8)) : new StyleLength(StyleKeyword.Auto);
            petunjuk.style.bottom = telepon ? new StyleLength(0f) : new StyleLength(StyleKeyword.Auto);
        }

        // Jangan menonaktifkan GameObject UIDocument (UI-nya hilang saat diaktifkan lagi): sembunyikan lewat display.
        void Tampilkan(bool ya) => kotak.style.display = ya ? DisplayStyle.Flex : DisplayStyle.None;

        // Panel dimatikan atau dihancurkan saat dialog terbuka (misalnya ganti scene): lepaskan jeda tanpa memanggil callback.
        void OnDisable()
        {
            if (!Terbuka) return;
            dialog = null;
            saatSelesai = null;
            AturSuaraKetik(false);
            if (kotak != null) Tampilkan(false);
            if (menjeda && GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        // telepon: teks putih di tengah layar tanpa latar panel (Prolog, di atas kartu hitam).
        // jeda false: pikiran Raka, gim tetap jalan (WASD) dan E melanjutkan. Dialog yang menjeda menggeser pikiran itu.
        // otomatis: baris (selain pilihan) maju sendiri setelah EfekKetik.TahanOtomatis sejak selesai diketik.
        public bool Mulai(DataDialog data, Action saatSelesai = null, bool telepon = false, bool jeda = true, bool otomatis = false)
        {
            if (data == null) return false;
            if (Terbuka && jeda && !menjeda) Tutup();   // dialog cerita lebih penting daripada pikiran yang sedang tampil
            if (Terbuka) return false;
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("PanelDialog butuh GameManager di scene.", this);
                return false;
            }
            sumber = data;
            this.saatSelesai = saatSelesai;
            PilihanTerakhir = -1;
            try
            {
                dialog = new JalannyaDialog(gm.State, data.Baris);
            }
            catch (Exception e) when (e is FormatException || e is ArgumentException || e is InvalidOperationException)
            {
                Gagal(e);
                return false;
            }
            AturGaya(telepon);
            frameMulai = Time.frameCount;   // tombol E yang membuka dialog tidak ikut melanjutkannya
            menjeda = jeda;
            this.otomatis = otomatis || (!telepon && PemeriksaDialog.MonologRaka(data.Baris));
            if (jeda) gm.Jeda(true);
            Tampilkan(true);
            Gambar();
            return true;
        }

        // Untuk adegan berskrip: yield return panel.MulaiDanTunggu(data);
        // Menunggu dialog lain (mis. pikiran Raka dari Hud.Pikir) selesai dulu, supaya dialog cerita tidak terlewat.
        public IEnumerator MulaiDanTunggu(DataDialog data, bool telepon = false)
        {
            while (Terbuka) yield return null;
            if (!Mulai(data, null, telepon)) yield break;
            while (Terbuka) yield return null;
        }

        void Update()
        {
            if (!Terbuka || Time.frameCount == frameMulai) return;
            var k = GameManager.Instance.Kontrol;
            try
            {
                if (dialog.MenungguPilihan)
                {
                    int jumlah = Math.Min(dialog.Sekarang.Pilihan.Length, MaksPilihan);
                    for (int i = 0; i < jumlah; i++)
                    {
                        if (!k.PilihanAngka[i].WasPressedThisFrame()) continue;
                        PilihanTerakhir = i;
                        dialog.Pilih(i);
                        Maju();
                        return;
                    }
                }
                else if (k.Interaksi.WasPressedThisFrame() || k.Klik.WasPressedThisFrame()
                         || (otomatis && waktuTahan >= EfekKetik.TahanOtomatis(teksPenuh.Length)))
                {
                    if (!EfekKetik.Selesai(waktuKetik, teksPenuh.Length)) waktuKetik = SelesaiKetik();
                    else
                    {
                        dialog.Lanjut();
                        Maju();
                        return;
                    }
                }
            }
            catch (Exception e) when (e is FormatException || e is ArgumentException || e is InvalidOperationException)
            {
                Gagal(e);
                return;
            }
            Ketik();
        }

        float SelesaiKetik() => teksPenuh.Length / EfekKetik.HurufPerDetik + 1f;

        void Maju()
        {
            if (dialog.Selesai) Tutup();
            else Gambar();
        }

        void Ketik()
        {
            waktuKetik += Time.unscaledDeltaTime;
            ucapan.text = awalan + teksPenuh.Substring(0, EfekKetik.HurufTampil(waktuKetik, teksPenuh.Length));
            bool selesai = EfekKetik.Selesai(waktuKetik, teksPenuh.Length);
            waktuTahan = selesai ? waktuTahan + Time.unscaledDeltaTime : 0f;
            AturSuaraKetik(!selesai);
            if (selesai != terjemahanTampil) AturSelesai(selesai);
        }

        // Terjemahan dan petunjuk baru tampil setelah ucapan selesai diketik; petunjuk tidak ada di baris pilihan.
        void AturSelesai(bool selesai)
        {
            terjemahanTampil = selesai;
            terjemahan.style.display = selesai && terjemahan.text != "" ? DisplayStyle.Flex : DisplayStyle.None;
            petunjuk.style.display = selesai && !dialog.MenungguPilihan ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Gambar()
        {
            var b = dialog.Sekarang;
            awalan = string.IsNullOrEmpty(b.Pembicara) ? "" : $"<b>{b.Pembicara}:</b> ";
            teksPenuh = b.Teks ?? "";
            terjemahan.text = string.IsNullOrEmpty(b.Terjemahan) ? "" : $"({b.Terjemahan})";
            daftarPilihan.Clear();
            // Baris pilihan: ucapan langsung penuh, pilihan langsung tampil.
            waktuKetik = dialog.MenungguPilihan ? SelesaiKetik() : 0f;
            waktuTahan = 0f;
            if (dialog.MenungguPilihan)
            {
                if (b.Pilihan.Length > MaksPilihan)
                    Debug.LogWarning($"Dialog '{sumber.name}' baris {dialog.Indeks}: {b.Pilihan.Length} pilihan, hanya {MaksPilihan} yang tampil.", sumber);
                for (int i = 0; i < b.Pilihan.Length && i < MaksPilihan; i++)
                {
                    var baris = UiTk.Kotak(daftarPilihan);
                    baris.style.flexDirection = FlexDirection.Row;
                    baris.style.marginBottom = 6;
                    baris.pickingMode = PickingMode.Ignore;
                    var no = UiTk.Teks(baris, $"{i + 1}.", "teks");
                    no.style.marginRight = 12;
                    var isi = UiTk.Teks(baris, b.Pilihan[i].Teks, "teks");
                    isi.style.flexShrink = 1;
                    no.style.color = isi.style.color = Color.white;
                    no.pickingMode = isi.pickingMode = PickingMode.Ignore;
                }
                var gl = daftarPilihan.GetFirstAncestorOfType<ScrollView>();
                if (gl != null) gl.schedule.Execute(() => gl.ScrollTo(daftarPilihan));
            }
            terjemahanTampil = !EfekKetik.Selesai(waktuKetik, teksPenuh.Length);   // paksa AturSelesai di Ketik
            Ketik();
        }

        // Menutup pikiran yang tidak menjeda (callback dipanggil), mis. sebelum cutscene. Dialog yang menjeda dibiarkan.
        public void TutupTanpaJeda()
        {
            if (TerbukaTanpaJeda) Tutup();
        }

        void Tutup()
        {
            dialog = null;
            AturSuaraKetik(false);
            Tampilkan(false);
            if (menjeda) GameManager.Instance.Jeda(false);
            var selesai = saatSelesai;
            saatSelesai = null;
            selesai?.Invoke();
        }

        // Data dialog salah adalah kesalahan penulisan: catat jelas, tutup dialog, gim tetap jalan.
        void Gagal(Exception e)
        {
            Debug.LogError($"Dialog '{(sumber != null ? sumber.name : "?")}' berisi data salah: {e.Message}", sumber);
            if (dialog != null)
            {
                Tutup();
                return;
            }
            var selesai = saatSelesai;
            saatSelesai = null;
            selesai?.Invoke();
        }
    }
}
