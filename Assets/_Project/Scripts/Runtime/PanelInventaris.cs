using System.Collections.Generic;
using TheSending.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Inventaris (tombol I): tas berisi ikon barang di kiri, kertas keterangan barang terpilih di kanan. Menjeda gim seperti Jurnal.
    public class PanelInventaris : MonoBehaviour
    {
        const int Kolom = 3, SlotMinimal = 9;

        // Diisi PembuatRig dari Art/UI/Ikon (PembuatIkonBarang). Kosong = slot tanpa gambar.
        [SerializeField] string[] idIkon = new string[0];
        [SerializeField] Texture2D[] ikon = new Texture2D[0];

        VisualElement layar, tas;
        ScrollView gulir;
        Image gambarBesar;
        Label nama, keterangan;
        readonly List<VisualElement> slot = new List<VisualElement>();
        readonly List<string> barang = new List<string>();
        readonly List<VisualElement> kotakHotbar = new List<VisualElement>();   // kotak 2-5
        Image hantu;    // ikon yang mengikuti kursor saat menyeret
        string seret;   // barang yang sedang diseret, null = tidak menyeret
        int pilih;

        public bool Terbuka => layar != null && layar.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Inventaris", 15);
            layar = UiTk.Kotak(akar);
            layar.style.position = Position.Absolute;
            layar.style.left = layar.style.top = layar.style.right = layar.style.bottom = 0;
            layar.style.backgroundColor = new Color(0f, 0f, 0f, 0.67f);

            var judul = UiTk.Teks(layar, "Inventaris", "judul-besar");
            judul.style.position = Position.Absolute;
            judul.style.left = judul.style.right = 0;
            judul.style.top = Length.Percent(4);

            var isi = UiTk.Kotak(layar);
            isi.style.position = Position.Absolute;
            isi.style.left = isi.style.right = Length.Percent(10);
            isi.style.top = Length.Percent(13);
            isi.style.bottom = Length.Percent(12);
            isi.style.flexDirection = FlexDirection.Row;

            // Kiri: tas kain.
            tas = UiTk.Kotak(isi);
            tas.style.flexGrow = 1.1f;
            tas.style.flexBasis = 0;
            tas.style.marginRight = Length.Percent(3);
            tas.style.backgroundColor = (Color)new Color32(0x18, 0x12, 0x0D, 255);
            tas.style.borderTopWidth = 4;
            tas.style.borderTopColor = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
            tas.style.borderLeftWidth = tas.style.borderRightWidth = tas.style.borderBottomWidth = 2;
            tas.style.borderLeftColor = tas.style.borderRightColor = tas.style.borderBottomColor = (Color)new Color32(0x3A, 0x2C, 0x1E, 255);
            tas.style.paddingLeft = tas.style.paddingRight = tas.style.paddingTop = tas.style.paddingBottom = 24;
            gulir = UiTk.Gulir(tas);
            gulir.style.flexGrow = 1;
            gulir.contentContainer.style.flexDirection = FlexDirection.Row;
            gulir.contentContainer.style.flexWrap = Wrap.Wrap;

            // Hotbar kotak 2-5 di bawah tas: seret barang ke kotak, atau pilih barang lalu tekan 2-5 (K65).
            var barisHotbar = UiTk.Kotak(tas);
            barisHotbar.style.flexDirection = FlexDirection.Row;
            barisHotbar.style.justifyContent = Justify.Center;
            barisHotbar.style.marginTop = 16;
            for (int i = 1; i < Genggaman.JumlahKotak; i++)
            {
                var k = UiTk.Kotak(barisHotbar);
                k.style.width = k.style.height = 110;
                k.style.marginLeft = k.style.marginRight = 8;
                k.style.alignItems = Align.Center;
                k.style.justifyContent = Justify.Center;
                k.style.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
                k.style.borderTopWidth = k.style.borderBottomWidth = k.style.borderLeftWidth = k.style.borderRightWidth = 2;
                k.style.borderTopColor = k.style.borderBottomColor = k.style.borderLeftColor = k.style.borderRightColor = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
                kotakHotbar.Add(k);
            }

            // Kanan: kertas keterangan.
            var kertas = UiTk.Kotak(isi, "kertas");
            kertas.style.flexGrow = 1;
            kertas.style.flexBasis = 0;
            kertas.style.alignSelf = Align.FlexStart;
            kertas.style.paddingLeft = kertas.style.paddingRight = kertas.style.paddingTop = kertas.style.paddingBottom = 40;
            gambarBesar = new Image { scaleMode = ScaleMode.ScaleToFit };
            gambarBesar.style.height = 240;
            gambarBesar.style.marginBottom = 20;
            gambarBesar.style.borderTopWidth = gambarBesar.style.borderBottomWidth = gambarBesar.style.borderLeftWidth = gambarBesar.style.borderRightWidth = 2;
            gambarBesar.style.borderTopColor = gambarBesar.style.borderBottomColor = gambarBesar.style.borderLeftColor = gambarBesar.style.borderRightColor = new Color(0.48f, 0.35f, 0.16f, 0.5f);
            kertas.Add(gambarBesar);
            var label = UiTk.Teks(kertas, "BARANG");
            label.style.fontSize = 20;
            label.style.letterSpacing = 4;
            label.style.color = (Color)new Color32(0x6B, 0x2A, 0x1A, 255);
            nama = UiTk.Teks(kertas, "", "tangan");
            nama.style.fontSize = 46;
            nama.style.color = (Color)new Color32(0x2A, 0x1D, 0x12, 255);
            nama.style.whiteSpace = WhiteSpace.Normal;
            nama.style.marginTop = 2;
            nama.style.marginBottom = 12;
            keterangan = UiTk.Teks(kertas, "");
            keterangan.style.color = (Color)new Color32(0x2A, 0x1D, 0x12, 255);
            keterangan.style.whiteSpace = WhiteSpace.Normal;

            var kaki = UiTk.Teks(layar, "[I]/[Esc] tutup    [WASD] pilih    [2-5] atau seret: taruh di hotbar");
            kaki.style.position = Position.Absolute;
            kaki.style.left = kaki.style.right = 0;
            kaki.style.bottom = Length.Percent(4);
            kaki.style.unityTextAlign = TextAnchor.MiddleCenter;
            kaki.style.fontSize = 22;
            kaki.style.opacity = 0.7f;
            var syne = Resources.Load<UnityEngine.TextCore.Text.FontAsset>("Font_SyneMono");
            if (syne != null) kaki.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);

            hantu = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            hantu.style.position = Position.Absolute;
            hantu.style.width = hantu.style.height = 96;
            hantu.style.display = DisplayStyle.None;
            layar.Add(hantu);
            layar.RegisterCallback<PointerMoveEvent>(e => GeserHantu(e.position));
            layar.RegisterCallback<PointerUpEvent>(e => Lepas(e.position));

            layar.style.display = DisplayStyle.None;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var k = gm.Kontrol;

            bool tombol = k.Inventaris.WasPressedThisFrame();
            if (Terbuka && (tombol || k.JedaMenu.WasPressedThisFrame())) Tutup();
            else if (tombol && !gm.Dijeda)
            {
                layar.style.display = DisplayStyle.Flex;
                gm.Jeda(true);
                Gambar(gm.State);
            }
            else if (Terbuka) Navigasi();
        }

        // Panel dimatikan atau dihancurkan saat terbuka (misalnya ganti scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            BatalSeret();
            layar.style.display = DisplayStyle.None;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        void Navigasi()
        {
            var gm = GameManager.Instance;
            for (int i = 1; i < gm.Kontrol.Hotbar.Length; i++)
                if (gm.Kontrol.Hotbar[i].WasPressedThisFrame() && pilih >= 0 && pilih < barang.Count) Taruh(i, barang[pilih]);
            var kb = Keyboard.current;
            if (kb == null || barang.Count == 0) return;
            int geser = 0;
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) geser = -1;
            else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) geser = 1;
            else if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) geser = -Kolom;
            else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) geser = Kolom;
            int baru = pilih + geser;
            if (geser != 0 && baru >= 0 && baru < barang.Count) Pilih(baru);
        }

        Texture2D IkonUntuk(string id)
        {
            for (int i = 0; i < idIkon.Length && i < ikon.Length; i++)
                if (idIkon[i] == id) return ikon[i];
            return null;
        }

        void Gambar(GameState s)
        {
            gulir.Clear();
            slot.Clear();
            barang.Clear();
            barang.AddRange(s.Barang);
            int jumlah = Mathf.Max(SlotMinimal, (barang.Count + Kolom - 1) / Kolom * Kolom);
            for (int i = 0; i < jumlah; i++)
            {
                var kotak = UiTk.Kotak(gulir);
                kotak.style.width = Length.Percent(31);
                kotak.style.height = 170;
                kotak.style.marginRight = Length.Percent(i % Kolom == Kolom - 1 ? 0 : 2);
                kotak.style.marginBottom = 16;
                kotak.style.alignItems = Align.Center;
                kotak.style.justifyContent = Justify.Center;
                kotak.style.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
                kotak.style.borderTopWidth = kotak.style.borderBottomWidth = kotak.style.borderLeftWidth = kotak.style.borderRightWidth = 2;
                slot.Add(kotak);
                if (i >= barang.Count) { kotak.style.opacity = 0.25f; continue; }

                var id = barang[i];
                var g = new Image { image = IkonUntuk(id), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                g.style.width = g.style.height = 104;
                kotak.Add(g);
                var n = UiTk.Teks(kotak, Inventaris.Nama(id));
                n.pickingMode = PickingMode.Ignore;
                n.style.fontSize = 20;
                n.style.color = (Color)new Color32(0xCD, 0xBF, 0x9F, 255);
                n.style.unityTextAlign = TextAnchor.MiddleCenter;
                n.style.whiteSpace = WhiteSpace.Normal;
                n.style.paddingLeft = n.style.paddingRight = 6;
                int nomor = i;
                kotak.RegisterCallback<PointerDownEvent>(e => MulaiSeret(nomor, e.position));
                kotak.RegisterCallback<PointerEnterEvent>(_ => { if (seret == null) Pilih(nomor); });
                kotak.RegisterCallback<ClickEvent>(_ => Pilih(nomor));
            }
            GambarHotbar(s);
            pilih = -1;
            if (barang.Count > 0) Pilih(0);
            else
            {
                gambarBesar.image = null;
                nama.text = "";
                keterangan.text = "Belum membawa apa-apa.";
                WarnaSlot();
            }
        }

        void Pilih(int i)
        {
            if (i == pilih) return;
            pilih = i;
            var id = barang[i];
            gambarBesar.image = IkonUntuk(id);
            nama.text = Inventaris.Nama(id);
            keterangan.text = Inventaris.Keterangan(id);
            WarnaSlot();
            gulir.ScrollTo(slot[i]);
        }

        void GambarHotbar(GameState s)
        {
            for (int i = 0; i < kotakHotbar.Count; i++)
            {
                var k = kotakHotbar[i];
                k.Clear();
                var id = s.Hotbar[i];
                if (id != null)
                {
                    var g = new Image { image = IkonUntuk(id), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                    g.style.width = g.style.height = 80;
                    k.Add(g);
                }
                var angka = UiTk.Teks(k, (i + 2).ToString());
                angka.pickingMode = PickingMode.Ignore;
                angka.style.position = Position.Absolute;
                angka.style.left = 6; angka.style.top = 2;
                angka.style.fontSize = 18;
                angka.style.color = (Color)new Color32(0xCD, 0xBF, 0x9F, 255);
            }
        }

        // kotak 1..4 = hotbar kotak 2..5. Barang yang tidak bisa dipegang ditolak Genggaman.Tukar.
        void Taruh(int kotak, string id)
        {
            var s = GameManager.Instance.State;
            if (Genggaman.Tukar(s, kotak, id)) GambarHotbar(s);
        }

        void MulaiSeret(int nomor, Vector2 posisi)
        {
            Pilih(nomor);
            if (!Genggaman.BisaDipegang(barang[nomor])) return;
            seret = barang[nomor];
            hantu.image = IkonUntuk(seret);
            hantu.style.display = DisplayStyle.Flex;
            GeserHantu(posisi);
        }

        void GeserHantu(Vector2 posisi)
        {
            if (seret == null) return;
            var p = layar.WorldToLocal(posisi);
            hantu.style.left = p.x - 48;
            hantu.style.top = p.y - 48;
        }

        void Lepas(Vector2 posisi)
        {
            if (seret == null) return;
            for (int i = 0; i < kotakHotbar.Count; i++)
                if (kotakHotbar[i].worldBound.Contains(posisi)) Taruh(i + 1, seret);
            BatalSeret();
        }

        void BatalSeret()
        {
            seret = null;
            hantu.style.display = DisplayStyle.None;
        }

        void WarnaSlot()
        {
            var darah = (Color)new Color32(0x8A, 0x1A, 0x12, 255);
            var biasa = (Color)new Color32(0x4A, 0x38, 0x26, 255);
            for (int i = 0; i < slot.Count; i++)
            {
                var s = slot[i];
                bool ya = i == pilih;
                s.style.borderTopColor = s.style.borderBottomColor = s.style.borderLeftColor = s.style.borderRightColor = ya ? darah : biasa;
                s.style.backgroundColor = ya ? new Color(0.35f, 0.1f, 0.07f, 0.45f) : new Color(0f, 0f, 0f, 0.45f);
            }
        }
    }
}
