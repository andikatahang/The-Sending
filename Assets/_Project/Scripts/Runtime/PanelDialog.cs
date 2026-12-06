using System;
using System.Collections;
using TheSending.Core;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Kotak dialog di bawah layar. E atau klik kiri melanjutkan; tombol 1-4 memilih jawaban.
    // Jalan setelah PemainInteraksi: di frame tutup gim masih di-pause saat E dibaca, jadi E tidak membuka dialog lagi.
    [DefaultExecutionOrder(100)]
    public class PanelDialog : MonoBehaviour
    {
        const int MaksPilihan = PemeriksaDialog.MaksPilihan;

        VisualElement kotak, daftarPilihan;
        Label pembicara, ucapan, terjemahan, petunjuk;
        JalannyaDialog dialog;
        DataDialog sumber;
        Action saatSelesai;
        int frameMulai;
        string teksPenuh = "";
        float waktuKetik;
        bool terjemahanTampil;

        public bool Terbuka => dialog != null;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Dialog", 45);   // di atas kartu hitam (40): dialog telepon Prolog
            kotak = UiTk.Kotak(akar);
            kotak.pickingMode = PickingMode.Ignore;
            kotak.style.position = Position.Absolute;
            kotak.style.left = kotak.style.right = Length.Percent(8);
            kotak.style.bottom = Length.Percent(4);
            kotak.style.maxHeight = Length.Percent(40);
            kotak.style.backgroundColor = new Color(0.04f, 0.035f, 0.03f, 0.95f);
            kotak.style.borderTopWidth = 4;
            kotak.style.borderTopColor = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
            kotak.style.borderLeftWidth = kotak.style.borderRightWidth = kotak.style.borderBottomWidth = 2;
            kotak.style.borderLeftColor = kotak.style.borderRightColor = kotak.style.borderBottomColor = (Color)new Color32(0x3A, 0x2C, 0x1E, 255);
            kotak.style.paddingLeft = kotak.style.paddingRight = 44;
            kotak.style.paddingTop = 40;
            kotak.style.paddingBottom = 28;

            pembicara = UiTk.Teks(kotak, "", "kertas-sobek");
            pembicara.style.position = Position.Absolute;
            pembicara.style.left = 36;
            pembicara.style.top = -24;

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

            petunjuk = UiTk.Teks(kotak, "[E] lanjut >", "kedip");
            petunjuk.style.alignSelf = Align.FlexEnd;
            petunjuk.style.fontSize = 22;
            var syne = Resources.Load<FontAsset>("Font_SyneMono");
            if (syne != null) petunjuk.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
            foreach (var e in new VisualElement[] { pembicara, ucapan, terjemahan, daftarPilihan, petunjuk }) e.pickingMode = PickingMode.Ignore;
            Tampilkan(false);
        }

        void AturGaya(bool telepon)
        {
            var s = kotak.style;
            s.backgroundColor = telepon ? new StyleColor(Color.clear) : new Color(0.04f, 0.035f, 0.03f, 0.95f);
            s.borderTopWidth = s.borderLeftWidth = s.borderRightWidth = s.borderBottomWidth = telepon ? 0 : 2;
            s.borderTopWidth = telepon ? 0 : 4;
            // Telepon: kotak selebar layar sampai dekat bawah (teks dijaga 15% dari tepi lewat padding), supaya petunjuk [E]
            // bisa di pojok kanan bawah layar seperti dialog biasa, bukan di bawah teks di tengah.
            s.left = s.right = Length.Percent(telepon ? 0 : 8);
            s.paddingLeft = s.paddingRight = telepon ? new StyleLength(Length.Percent(15)) : new StyleLength(44);
            if (telepon) { s.top = Length.Percent(30); s.bottom = Length.Percent(4); s.maxHeight = StyleKeyword.None; }
            else { s.top = StyleKeyword.Auto; s.bottom = Length.Percent(4); s.maxHeight = Length.Percent(40); }
            var warna = telepon ? new StyleColor(Color.white) : new StyleColor(StyleKeyword.Null);
            var rata = telepon ? TextAnchor.UpperCenter : TextAnchor.UpperLeft;
            foreach (var l in new[] { ucapan, terjemahan })
            {
                l.style.color = warna;
                l.style.unityTextAlign = rata;
            }
            pembicara.style.position = telepon ? Position.Relative : Position.Absolute;
            pembicara.style.left = telepon ? 0 : 36;
            pembicara.style.top = telepon ? 0 : -24;
            pembicara.style.alignSelf = telepon ? Align.Center : Align.Auto;
            // Telepon: nama putih tanpa kertas, miring, atau garis; mode biasa kembali ke USS (.kertas-sobek).
            pembicara.style.backgroundColor = telepon ? new StyleColor(Color.clear) : new StyleColor(StyleKeyword.Null);
            pembicara.style.color = warna;
            pembicara.style.rotate = telepon ? new StyleRotate(new Rotate(0f)) : new StyleRotate(StyleKeyword.Null);
            pembicara.style.borderRightWidth = pembicara.style.borderBottomWidth = telepon ? new StyleFloat(0f) : new StyleFloat(StyleKeyword.Null);
            petunjuk.style.color = warna;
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
            if (kotak != null) Tampilkan(false);
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        // telepon: teks putih di tengah layar tanpa latar panel (Prolog, di atas kartu hitam).
        public bool Mulai(DataDialog data, Action saatSelesai = null, bool telepon = false)
        {
            if (Terbuka || data == null) return false;
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("PanelDialog butuh GameManager di scene.", this);
                return false;
            }
            sumber = data;
            this.saatSelesai = saatSelesai;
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
            gm.Jeda(true);
            Tampilkan(true);
            Gambar();
            return true;
        }

        // Untuk adegan berskrip: yield return panel.MulaiDanTunggu(data);
        public IEnumerator MulaiDanTunggu(DataDialog data, bool telepon = false)
        {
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
                        dialog.Pilih(i);
                        Maju();
                        return;
                    }
                }
                else if (k.Interaksi.WasPressedThisFrame() || k.Klik.WasPressedThisFrame())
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
            ucapan.text = teksPenuh.Substring(0, EfekKetik.HurufTampil(waktuKetik, teksPenuh.Length));
            bool selesai = EfekKetik.Selesai(waktuKetik, teksPenuh.Length);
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
            pembicara.text = b.Pembicara;
            pembicara.style.display = string.IsNullOrEmpty(b.Pembicara) ? DisplayStyle.None : DisplayStyle.Flex;
            teksPenuh = b.Teks ?? "";
            terjemahan.text = string.IsNullOrEmpty(b.Terjemahan) ? "" : $"({b.Terjemahan})";
            daftarPilihan.Clear();
            // Baris pilihan: ucapan langsung penuh, pilihan langsung tampil.
            waktuKetik = dialog.MenungguPilihan ? SelesaiKetik() : 0f;
            if (dialog.MenungguPilihan)
            {
                if (b.Pilihan.Length > MaksPilihan)
                    Debug.LogWarning($"Dialog '{sumber.name}' baris {dialog.Indeks}: {b.Pilihan.Length} pilihan, hanya {MaksPilihan} yang tampil.", sumber);
                var syne = Resources.Load<FontAsset>("Font_SyneMono");
                for (int i = 0; i < b.Pilihan.Length && i < MaksPilihan; i++)
                {
                    var baris = UiTk.Kotak(daftarPilihan);
                    baris.style.flexDirection = FlexDirection.Row;
                    baris.style.marginBottom = 6;
                    baris.pickingMode = PickingMode.Ignore;
                    var no = UiTk.Teks(baris, $"{i + 1}.", "teks");
                    no.style.color = (Color)new Color32(0xE2, 0xA0, 0x8F, 255);
                    no.style.marginRight = 12;
                    if (syne != null) no.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
                    var isi = UiTk.Teks(baris, b.Pilihan[i].Teks, "teks");
                    isi.style.flexShrink = 1;
                    no.pickingMode = isi.pickingMode = PickingMode.Ignore;
                }
                var gl = daftarPilihan.GetFirstAncestorOfType<ScrollView>();
                if (gl != null) gl.schedule.Execute(() => gl.ScrollTo(daftarPilihan));
            }
            terjemahanTampil = !EfekKetik.Selesai(waktuKetik, teksPenuh.Length);   // paksa AturSelesai di Ketik
            Ketik();
        }

        void Tutup()
        {
            dialog = null;
            Tampilkan(false);
            GameManager.Instance.Jeda(false);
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
