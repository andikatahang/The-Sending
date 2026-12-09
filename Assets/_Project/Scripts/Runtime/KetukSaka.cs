using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Puzzle mencari saka (Game Story Malam 3): E mengetuk saka guru. Saka yang benar berbunyi berongga (TujuhPaku.Ketuk)
    // dan paku di baliknya ditemukan; sutradara menampilkannya lewat Perubahan.Media.
    public class KetukSaka : Interaktif
    {
        [SerializeField, Range(0, 3)] int nomor;
        [SerializeField] Hud hud;
        [SerializeField] Suara padat, berongga;

        public override bool BisaDiinteraksi
        {
            get
            {
                var gm = GameManager.Instance;
                // Teka-teki paku baru mulai setelah Pakde datang (Pakde menunggu di emper tanpa menjeda).
                return gm != null && gm.State.MalamKe == 3 && !gm.State.MediaDitemukan[Kode.M2]
                    && TujuanMalam.Sudah(gm.State, TujuanMalam.PakdeDatang);
            }
        }

        // Collider ketuk lebih besar dari tiang supaya sinar E tidak terhalang collider prefab tiang; setelah paku
        // ditemukan collider dimatikan supaya tidak menutupi paku.
        void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.State.MediaDitemukan[Kode.M2]) GetComponent<Collider>().enabled = false;
        }

        public override void Interaksi()
        {
            if (TujuhPaku.Ketuk(GameManager.Instance.State, nomor))
            {
                berongga.Putar();
                return;
            }
            padat.Putar();
            hud.Pikir("Bunyinya padat. Bukan tiang yang ini. Aku coba ketuk tiang lain.");
        }
    }
}
