# Tekstur bersama untuk model desain ulang: warna + normal, 512 px, bisa diulang tanpa sambungan.
# Pakai: blender -b -P tekstur.py -- <folder berisi tulis.png dan daun.png dari gambar.html>
import numpy as np, zlib, struct, sys, os, bpy
N = 512; DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'tekstur') + os.sep; ATLAS = sys.argv[-1]
Y, X = np.mgrid[0:N, 0:N] / N   # Y dari bawah ke atas (arah v)

def png(nama, a):
    a = (np.clip(a[::-1], 0, 1) * 255 + .5).astype('u1'); h, w, k = a.shape
    d = np.concatenate([np.zeros((h, 1), 'u1'), a.reshape(h, -1)], 1).tobytes(); c = lambda t, b: struct.pack('>I', len(b)) + t + b + struct.pack('>I', zlib.crc32(t + b))
    open(DIR + nama + '.png', 'wb').write(b'\x89PNG\r\n\x1a\n' + c(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6 if k == 4 else 2, 0, 0, 0)) + c(b'IDAT', zlib.compress(d, 9)) + c(b'IEND', b''))
def nz(fx, fy=None, o=4, s=0, g=.5):
    """derau berulang, fx sel mendatar dan fy sel tegak, 0..1"""
    fy = fy or fx; r = np.random.default_rng(s * 7919 + fx * 31 + fy); t = np.zeros((N, N)); a = 1
    for k in range(o):
        w, h = min(fx << k, N), min(fy << k, N); q = r.random((h, w)); x, y = X * w, Y * h; i, j = x.astype(int), y.astype(int); f, e = x - i, y - j; f = f * f * (3 - 2 * f); e = e * e * (3 - 2 * e)
        I, K = (i + 1) % w, (j + 1) % h; t += a * ((q[j, i] * (1 - f) + q[j, I] * f) * (1 - e) + (q[K, i] * (1 - f) + q[K, I] * f) * e); a *= g
    lo, hi = np.percentile(t, (1, 99)); return np.clip((t - lo) / (hi - lo), 0, 1)
def sel(n, s=0, rx=1.0):
    """jarak ke titik terdekat dan ke tepi sel (voronoi berulang)"""
    p = np.random.default_rng(s).random((n, 2)); d1 = np.full((N, N), 9.); d2 = d1.copy()
    for a, b in p:
        dx = np.abs(X - a); dy = np.abs(Y - b); d = np.hypot(np.minimum(dx, 1 - dx) * rx, np.minimum(dy, 1 - dy)); m = d < d1; d2 = np.where(m, d1, np.minimum(d2, d)); d1 = np.where(m, d, d1)
    return d1, d2 - d1
def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def mx(a, b, t):
    a, b = (np.asarray(q, float) for q in (a, b)); return a + (b - a) * np.asarray(t)[..., None]
def srgb(c): c = np.clip(c, 0, 1); return np.where(c < .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055)
def simpan(nama, w, t=None, kuat=2.0, alfa=None):
    w = np.broadcast_to(w, (N, N, 3)) if np.ndim(w) < 3 else w; q = srgb(w); png(nama + '_warna', np.dstack([q, alfa]) if alfa is not None else q)
    if t is not None:
        dx = (np.roll(t, -1, 1) - np.roll(t, 1, 1)) * kuat * 4; dy = (np.roll(t, -1, 0) - np.roll(t, 1, 0)) * kuat * 4; n = np.dstack([-dx, -dy, np.ones_like(t)]); n /= np.linalg.norm(n, axis=2, keepdims=True); png(nama + '_normal', n * .5 + .5)

k, k2, h = nz(8), nz(3, s=1), nz(48, o=3, s=2)
bl = (.65 + .55 * k2)[..., None]   # belang besar
# kayu: serat memanjang di v
urat = nz(30, 2, 4, 3); alur = nz(90, 3, 3, 4); lk = (Y + .06 * nz(2, 2, 2, 5) + X * 0); ring = .5 + .5 * np.sin(2 * np.pi * (X * 6 + 1.2 * nz(3, 1, 2, 6)))
v = .5 * urat + .3 * alur + .2 * ring
for nm, a, b in (('Kayu', (.085, .043, .020), (.33, .185, .088)), ('KayuTua', (.055, .040, .028), (.235, .185, .135)), ('KayuGelap', (.030, .016, .009), (.125, .066, .034))):
    simpan(nm, mx(a, b, v) * bl * (1 - .55 * ss(.80, .95, 1 - alur))[..., None], v, 1.4)
r1, r2 = sel(60, 3, .5); simpan('Hangus', mx((.012, .011, .010), (.075, .068, .062), k * .7 + .3 * h) * mx((.3,) * 3, (1,) * 3, ss(0, .02, r2)) + mx((0,) * 3, (.11, .10, .095), ss(.72, .95, nz(6, s=9))), ss(0, .03, r2) + .3 * h, 2)
# bambu: satu ruas per ulangan, buku di v = 0
bk = np.minimum(Y, 1 - Y); buku = np.exp(-(bk / .012) ** 2); sr = nz(60, 2, 3, 11); k3 = nz(4, 6, s=12)
for nm, a, b in (('Bambu', (.27, .20, .085), (.50, .40, .20)), ('BambuHijau', (.085, .125, .035), (.235, .27, .095)), ('BambuTua', (.13, .10, .055), (.31, .25, .145)), ('BambuKuning', (.42, .27, .035), (.68, .47, .085))):
    w = mx(a, b, .55 * sr + .45 * k3) * bl
    if nm == 'BambuKuning':
        for p, l in ((.30, .035), (.62, .018), (.80, .010)): w = w + (np.array((.10, .17, .035)) - w) * (ss(l, l * .6, np.abs(X - p + .004 * np.sin(Y * 6.283))) * .9)[..., None]
    w = w * (1 - .62 * np.exp(-((bk - .016) / .010) ** 2))[..., None] + (np.array((.55, .48, .33)) * .5 - w * .5) * (np.exp(-(bk / .007) ** 2))[..., None]; simpan(nm, w, buku * .8 + .12 * sr, 2.2)
# tanah liat, tanah, semen, batu
t = nz(12, s=20); simpan('Terakota', mx((.20, .080, .040), (.47, .215, .110), t * .6 + .4 * k) * bl, t * .5 + .3 * h, 1.2)
simpan('TerakotaJelaga', mx((.018, .012, .009), (.11, .055, .032), t * .5 + .3 * k) * bl, t * .5 + .3 * h, 1.2)
tk = mx((.20, .080, .040), (.47, .215, .110), t * .6 + .4 * k) * bl; je = mx((.018, .012, .009), (.11, .055, .032), t * .5 + .3 * k) * bl; vt = np.linspace(0, 1, N)[:, None]   # v 0 pangkal, v 1 bibir (tidak diulang tegak)
simpan('TerakotaAnglo', tk + (je - tk) * ss(.42, .74, vt + .30 * (nz(5, s=91) - .5))[..., None], t * .5 + .3 * h, 1.2)
w = tk * 1.12; w = w + (mx((.075, .020, .010), (.27, .085, .042), h * .5 + .5 * k) - w) * (ss(.52, .74, nz(4, o=6, s=92) + .42 * (.5 - vt)))[..., None]; w = w * (1 - .55 * ((np.abs(vt - .52) < .013) | (np.abs(vt - .475) < .007)))[..., None]; simpan('TerakotaKendi', w, t * .5 + .3 * h, 1.2)
simpan('TerakotaHitam', mx((.010, .010, .012), (.050, .047, .050), t * .5 + .5 * k), t * .5 + .3 * h, .6)
g1, g2 = sel(150, 5); ker = ss(.030, .012, g1) * (nz(5, s=8) > .5); tn = nz(14, s=21)
for nm, a, b in (('Tanah', (.045, .030, .018), (.175, .118, .073)), ('TanahMerah', (.115, .036, .018), (.33, .125, .066)), ('TanahPasir', (.15, .115, .070), (.36, .29, .19)), ('TanahHitam', (.018, .015, .012), (.085, .068, .052))):
    simpan(nm, mx(a, b, tn * .6 + .4 * h) * bl * (1 + .5 * ker)[..., None], tn * .7 + .4 * h + .5 * ker, 2.4)
sm = nz(6, o=6, s=22); hs = nz(70, o=2, s=23); r1, r2 = sel(9, 11); rt = ss(.012, .004, r2 + .02 * (nz(20, s=24) - .5)) * (nz(3, s=25) > .55)
simpan('Semen', mx((.15, .143, .128), (.37, .355, .32), sm * .75 + .25 * hs) * bl * (1 - .7 * rt)[..., None], sm * .5 + .3 * hs - rt, .6)
simpan('Batu', mx((.13, .128, .120), (.40, .39, .365), nz(16, s=26) * .6 + .4 * h) * bl, nz(16, s=26) + .5 * h, 3.2)
lm = ss(.45, .72, nz(4, o=6, s=27)); pl = mx((.33, .315, .275), (.60, .575, .505), sm * .6 + .4 * hs) * bl; pl = pl + (mx((.045, .060, .022), (.145, .175, .070), k) - pl) * (lm * .75)[..., None]
bx = X * 5 + .5 * (np.floor(Y * 14) % 2); fx, fy = np.abs(bx % 1 - .5), np.abs(Y * 14 % 1 - .5); nat = np.maximum(ss(.455, .475, fx), ss(.40, .45, fy)); bt = np.random.default_rng(4).random((14, 6))[np.floor(Y * 14).astype(int), np.floor(bx % 5).astype(int)]
bata = mx((.20, .065, .035), (.42, .155, .085), bt * .6 + .4 * h) * (.7 + .5 * k)[..., None]; bata = bata + (np.array((.25, .23, .20)) - bata) * nat[..., None]
lp = ss(.535, .560, nz(3, o=6, s=29)); simpan('Plester', pl, sm * .4 + .3 * hs, 1.4); simpan('PlesterBata', pl + (bata - pl) * lp[..., None] * (1 - .4 * ss(.0, .5, lp) * (1 - ss(.5, 1, lp)))[..., None], (1 - lp) * 1.6 + .5 * lp * (1 - nat) + .2 * hs, 1.8)
q = 4; ux, uy = X * q, Y * q; gx, gy = np.minimum(ux % 1, 1 - ux % 1), np.minimum(uy % 1, 1 - uy % 1); nt = ss(.030, .016, np.minimum(gx, gy)); rb = np.random.default_rng(8).random((q, q))[np.floor(uy).astype(int), np.floor(ux).astype(int)]
r1, r2 = sel(26, 14); rk = ss(.006, .002, r2) * (rb > .62); w = mx((.46, .45, .41), (.66, .65, .60), rb * .4 + .6 * sm) * (.75 + .35 * k2)[..., None]; w = w * (1 - .75 * rk)[..., None]; simpan('Ubin', w + (np.array((.105, .098, .085)) - w) * nt[..., None], 1 - nt - .6 * rk, 1.2)
# genteng: 4 kolom x 4 baris, tiap baris menindih baris di bawahnya
a = X * 4 + .0; b = Y * 4; bar = np.floor(b).astype(int); lb = a % 1; f = b % 1; gl = np.where(lb < .62, np.sin(np.pi * lb / .62), -.55 * np.sin(np.pi * (lb - .62) / .38)); tep = f - .035 * gl
rb = np.random.default_rng(6).random((4, 4))[bar, np.floor(a).astype(int)]; w = mx((.115, .042, .022), (.36, .150, .082), rb * .45 + .3 * t + .25 * k) * (.55 + .45 * ss(-.6, .9, gl))[..., None] * (.30 + .70 * ss(.0, .10, 1 - tep) * 1)[..., None]
w = w * (1 - .55 * ss(.10, .0, tep))[..., None]; lt = ss(.62, .85, nz(5, o=5, s=33)) * .55; simpan('Genteng', w + (np.array((.055, .060, .030)) - w) * lt[..., None], gl * .55 + (1 - np.clip(tep, 0, 1)) * .8 + .08 * h, 2.6)
# kain
def tenun(n): i, j = np.floor(X * n), np.floor(Y * n); return np.where((i + j) % 2 > 0, np.sin(np.pi * (X * n % 1)), np.sin(np.pi * (Y * n % 1)))
an = tenun(64); lip = nz(5, 2, 3, 41)
nd = ss(.52, .82, nz(3, o=6, s=42)); w = mx((.40, .365, .285), (.66, .62, .52), lip * .5 + .3 * k + .2 * an); simpan('Kafan', w, lip * 1.2 + .03 * an, 1.2)
simpan('KafanNoda', w + (mx((.10, .045, .022), (.24, .125, .070), k) - w) * (nd * .85)[..., None], lip * 1.2 + .03 * an, 1.2)
simpan('KainHitam', mx((.010, .010, .012), (.050, .048, .054), lip * .6 + .25 * k + .15 * an), lip * 1.3 + .1 * an, 1.6)
s = X * 4 % 1; w = np.zeros((N, N, 3))
for a, b, c in ((0, .25, (.26, .055, .045)), (.25, .32, (.52, .44, .29)), (.32, .70, (.070, .098, .145)), (.70, .77, (.52, .44, .29)), (.77, 1, (.145, .070, .048))): w[(s >= a) & (s < b)] = c
simpan('Lurik', w * (.62 + .45 * k + .22 * an)[..., None], lip + .15 * an, 1.3)
an = tenun(40); simpan('Goni', mx((.135, .098, .052), (.46, .36, .22), .45 * an + .55 * nz(9, s=43)) * bl, an * .5 + .5 * lip, 1.6)
simpan('Jaket', mx((.018, .023, .036), (.075, .090, .130), .4 * (.5 + .5 * np.sin(2 * np.pi * (X + Y) * 40)) + .6 * lip), lip + .1 * np.sin(2 * np.pi * (X + Y) * 40), 1.6)
# anyaman: bilah selang-seling
def anyam(n, m): i, j = np.floor(X * n), np.floor(Y * m); u, v_ = X * n % 1, Y * m % 1; a = (i + j) % 2 > 0; tg = np.where(a, np.sin(np.pi * u) ** .5 * (1 - (2 * v_ - 1) ** 6), np.sin(np.pi * v_) ** .5 * (1 - (2 * u - 1) ** 6)); return tg, a, i * 3 + j * 7
tg, a, id_ = anyam(12, 12); ser = np.where(a, nz(4, 90, 3, 44), nz(90, 4, 3, 45)); w = mx((.17, .118, .055), (.46, .355, .19), .35 * ser + .4 * (np.sin(id_ * 12.9) * .5 + .5) + .25 * k) * (.28 + .75 * tg)[..., None] * bl
simpan('Gedek', w, tg, 1.8); simpan('GedekHangus', w * .16 + mx((.006,) * 3, (.020, .017, .014), k), tg, 1.8)
tg, a, _ = anyam(8, 8); simpan('Rotan', mx((.13, .080, .038), (.42, .290, .150), .5 * k + .5 * nz(20, s=46)) * (.22 + .85 * tg)[..., None], tg, 2.6)
# logam
kr = ss(.40, .62, nz(5, o=6, s=50)); w = mx((.030, .030, .032), (.085, .080, .076), k); w = w + (mx((.105, .036, .012), (.36, .150, .050), h * .6 + .4 * k) - w) * kr[..., None]; simpan('Karat', w, kr * .3 + .4 * h * kr, 1.6)
kr = ss(.68, .85, nz(5, o=6, s=51)); w = mx((.24, .245, .25), (.46, .465, .47), k * .5 + .5 * nz(60, 3, 2, 52)); simpan('Seng', w + (mx((.13, .055, .022), (.30, .150, .070), h) - w) * kr[..., None], .15 * k + .1 * kr, 1)
simpan('Kuningan', mx((.27, .175, .055), (.58, .40, .140), ss(.15, .8, nz(6, o=5, s=53))), .2 * h, .8)
em = ss(.665, .680, nz(4, o=6, s=54)); w = mx((.52, .53, .51), (.70, .70, .67), sm); simpan('Email', w + (mx((.045, .028, .018), (.14, .075, .040), h) - w) * em[..., None], (1 - em) * .6, 1.2)
simpan('Keramik', mx((.58, .575, .54), (.76, .755, .72), sm), None)
# kertas, kulit
nd = ss(.55, .9, k2); w = mx((.44, .355, .215), (.66, .565, .390), nz(7, o=6, s=55) * .7 + .3 * h); simpan('Kertas', w * (1 - .28 * nd)[..., None], .2 * h, .8)
simpan('TepiKertas', mx((.24, .185, .110), (.62, .53, .37), nz(2, 100, 2, 56)), nz(2, 100, 2, 56), 1.2)
simpan('Kardus', mx((.225, .145, .075), (.43, .300, .175), nz(5, 40, 3, 57) * .3 + .7 * nz(6, o=5, s=58)) * bl, .15 * h, .8)
r1, r2 = sel(420, 21); simpan('KulitBuku', mx((.060, .024, .012), (.235, .108, .055), nz(5, o=5, s=59)) * (.75 + .25 * ss(0, .012, r2))[..., None], ss(0, .012, r2) * .5 + .3 * k, 1)
w = mx((.33, .175, .105), (.52, .305, .195), nz(6, o=5, s=60)); w = w + (np.array((.42, .175, .115)) - w) * (ss(.6, .95, k2) * .35)[..., None]; r1, r2 = sel(900, 23); simpan('KulitTangan', w * (.88 + .12 * ss(0, .010, r2))[..., None], ss(0, .010, r2) * .15 + .1 * nz(14, s=61), .35)
# tali pilin: u melingkar, v memanjang
f = (X * 1 + Y * 2) % (1 / 3) * 3; pl_ = np.sin(np.pi * f) ** .7; sr = .5 + .5 * np.sin(2 * np.pi * (X * 10 - Y * 12)); simpan('Tali', mx((.10, .062, .028), (.46, .345, .195), .55 * pl_ + .25 * sr + .2 * k) * (.35 + .7 * pl_)[..., None], pl_, 2.4)
# serat
for nm, a, b, n_ in (('Ijuk', (.012, .008, .005), (.095, .062, .038), 110), ('Rumbia', (.085, .060, .030), (.40, .300, .170), 70), ('Rambut', (.24, .23, .205), (.80, .78, .71), 120)):
    f = nz(n_, 3, 2, 70 + n_); u = nz(n_ // 5, 2, 2, 71); simpan(nm, mx(a, b, .6 * f + .4 * u) * (.35 + .65 * ss(.1, .5, f))[..., None], .6 * f + .5 * u, 2)
r1, r2 = sel(260, 31, .35); simpan('Jerami', mx((.17, .115, .036), (.56, .435, .165), nz(40, 6, 3, 72) * .5 + .5 * h) * (.3 + .7 * ss(0, .03, r2))[..., None], ss(0, .03, r2), 2)
for nm, a, b in (('BuluAnjing', (.235, .130, .060), (.345, .200, .098)), ('BuluHitam', (.008, .010, .012), (.050, .062, .064))):
    f = nz(44, 10, 3, 73); simpan(nm, mx(a, b, .6 * f + .4 * k) * bl, f, 1.2)
# butiran
simpan('Garam', mx((.52, .515, .50), (.84, .83, .80), nz(90, o=2, s=74)), nz(90, o=2, s=74), 1.6); simpan('Abu', mx((.12, .115, .11), (.40, .385, .37), nz(10, o=6, s=75)) * bl, nz(20, o=5, s=76), 2)
r1, r2 = sel(46, 33); simpan('Arang', mx((.008,) * 3, (.055, .050, .048), h) * (.2 + .8 * ss(0, .04, r2))[..., None], ss(0, .05, r2) + .2 * h, 2.4)
w = mx((.012, .008, .006), (.07, .045, .03), h); br = ss(.055, .0, r2 + .03 * (h - .5)) + .5 * ss(.62, .9, k); w = w + (mx((.75, .085, .008), (1., .42, .06), ss(.4, 1, br)) - w) * np.clip(br, 0, 1)[..., None]; simpan('Bara', w, ss(0, .05, r2), 2)
r1, r2 = sel(330, 35, .55); simpan('Nasi', mx((.36, .345, .29), (.76, .745, .67), ss(0, .030, r2)), ss(0, .030, r2), 2.6)
f = .5 + .5 * np.sin(2 * np.pi * (X * 14 + .9 * np.sin(2 * np.pi * Y * 5) + 1.3 * nz(3, s=77))); simpan('Mi', mx((.27, .125, .022), (.78, .53, .160), f), f, 3)
# daun pisang: tulang daun di u = 0,5; garis melintang
gr = .5 + .5 * np.sin(2 * np.pi * Y * 26); tl = ss(.022, .008, np.abs(X - .5)); w = mx((.050, .105, .020), (.155, .255, .055), .35 * gr + .65 * nz(5, 9, 4, 78)); w = w + (np.array((.28, .34, .11)) - w) * tl[..., None]; simpan('DaunPisang', w, gr * .3 + tl, 1.4)
f = np.sin(2 * np.pi * (Y * 9 + .35 * nz(4, 4, 3, 79))); w = mx((.030, .065, .026), (.155, .205, .095), ss(-.2, .5, f)); w = w + (np.array((.36, .33, .10)) - w) * ss(.42, .46, np.abs(X - .5))[..., None]; simpan('LidahMertua', w, .1 * k, .6)
tl = ss(.03, .008, np.abs(X - .5)); w = mx((.030, .070, .018), (.095, .165, .045), nz(6, 8, 4, 80) * .6 + .4 * (.5 + .5 * np.sin(2 * np.pi * (Y * 16 + np.abs(X - .5) * 14)))); simpan('DaunKamboja', w + (np.array((.24, .28, .11)) - w) * tl[..., None], tl, 1)
simpan('Rumput', mx((.050, .072, .018), (.170, .205, .062), nz(60, 40, 3, 81) * .6 + .4 * k) * bl, nz(60, 40, 3, 81), 1.6)
simpan('Air', mx((.020, .030, .028), (.060, .070, .058), nz(4, s=82)), nz(10, o=3, s=83), .35)
simpan('CangkangHitam', mx((.010, .010, .012), (.045, .044, .050), k) * (1 - .8 * ss(.008, .002, sel(16, 41)[1]))[..., None], ss(0, .012, sel(16, 41)[1]), 1.2)

# palet warna polos: 8 x 4 sel
P = dict(zip('putih kuningtelur teh jeruk apel pisang merah hitam lilin telur kelopak kuningbunga kopi besi bata gading dagingayam darah jahe emas biru hijau cokelat abu paruh jengger mata kuku plastik kabel krem tembaga'.split(),
  ((.72, .71, .66), (.72, .40, .05), (.26, .085, .018), (.66, .27, .03), (.38, .045, .030), (.62, .46, .08), (.36, .035, .026), (.018, .018, .021), (.62, .555, .41), (.62, .49, .345), (.74, .70, .60), (.70, .47, .07), (.050, .022, .010), (.13, .13, .135), (.30, .10, .055), (.55, .50, .39), (.32, .165, .075), (.13, .010, .007), (.36, .22, .10), (.5, .34, .1), (.09, .19, .35), (.09, .15, .04), (.13, .07, .035), (.22, .215, .21), (.028, .027, .028), (.045, .022, .024), (.20, .010, .006), (.50, .300, .200), (.40, .385, .33), (.020, .020, .022), (.50, .44, .32), (.30, .13, .06))))
w = np.zeros((N, N, 3))
for i, c in enumerate(P.values()): r, q = divmod(i, 8); w[r * 128:r * 128 + 128, q * 64:q * 64 + 64] = c
simpan('Polos', w * (.82 + .26 * nz(16, s=90))[..., None]); open(DIR + 'palet.txt', 'w').write(' '.join(P))

# gambar: tulisan di atas bahan dasarnya, 4 x 4 sel; daun: alfa
def baca(n): i = bpy.data.images.load(os.path.join(ATLAS, n + '.png')); w, h = i.size; a = np.empty(w * h * 4, 'f'); i.pixels.foreach_get(a); return a.reshape(h, w, 4)
def dasar(n): i = bpy.data.images.load(DIR + n + '_warna.png'); a = np.empty(N * N * 4, 'f'); i.pixels.foreach_get(a); return a.reshape(N, N, 4)[..., :3]
T = baca('tulis'); al = T[..., 3:]; D = np.zeros((2048, 2048, 3))
ds = ['Keramik', 'Kardus', 'Kafan', 'Kardus', 'Kertas', 'Kertas', 'Karat', 'TerakotaHitam', 'Polos', 'Kertas', 'Kayu', 'KayuTua', 'KulitBuku', 'Kertas', 'Kertas', 'Kertas']; pudar = {1: .85, 3: .9, 6: 1, 7: .75, 10: .85}
for i, n in enumerate(ds):
    r, q = 3 - i // 4, i % 4; s = np.s_[r * N:r * N + N, q * N:q * N + N]; b = dasar(n); rgb = T[s][..., :3]; m = al[s] * pudar.get(i, 1) * (.72 + .28 * h[..., None] if i not in (0, 8) else 1)
    if i == 6: b = b * 1.25; rgb = rgb * 0 + .03   # ukiran gelap di kepala paku
    if i in (1, 3, 4): rgb = rgb * (.78 + .22 * k[..., None])
    if i == 10: b = np.rot90(b)
    D[s] = b * (1 - m) + rgb * m
png('Gambar_warna', D)
T = baca('daun'); a = T[..., 3]; w = T[..., :3].copy()
for i in range(8):   # tepi tembus diisi warna rata-rata supaya tidak ada garis putih
    r, q = 1 - i // 4, i % 4; s = np.s_[r * N:r * N + N, q * N:q * N + N]; m = a[s] > .5; w[s][~m] = w[s][m].mean(0) * .8
png('Kartu_warna', np.dstack([w, (a > .45).astype(float)]))
print('SELESAI', len(os.listdir(DIR)))
