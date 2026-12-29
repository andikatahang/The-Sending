# Kelompok C: tangan dan alat. Batas dan titik pangkal dari prefab lama; di tangan, benda diatur TanganPemain/VisualBarang.
def tangan(s, k):
    """k = 1 tangan kanan (telapak di -x), k = -1 cermin; jari menggenggam ke depan (+z) lalu ke sisi lain"""
    L = lambda P: [(x * k, y, z) for x, y, z in P]; n = 10
    def ring(c, rx, rz, t=None): R = [(c[0] + rx * abs(sin(a)) ** .8 * (1 if sin(a) > 0 else -1), c[1], c[2] + rz * abs(cos(a)) ** .8 * (1 if cos(a) > 0 else -1)) for a in [tau * i / n for i in range(n)]]; return L(R) if k > 0 else L(R)[::-1]
    s.loft([ring((-.014, -.074, -.047), .021, .024), ring((-.017, -.050, -.026), .020, .031), ring((-.022, -.022, -.004), .019, .040), ring((-.024, .008, .000), .017, .043), ring((-.023, .034, .001), .015, .041), ring((-.021, .048, .000), .008, .030)], 'KulitTangan', (0, 1))
    for i in range(4):
        y = .034 - .0208 * i; l = (.98, 1.05, 1.0, .88)[i]; hp = k < 0; P = [(-.029, y, .022), (-.027, y + .001, .046 * l), (-.006 if hp else .000, y, .060 * l), (.012 if hp else .021, y - .001, .050 * l), (.0155 if hp else .024, y - .002, .026)]
        s.pipa(L(P), [.0112, .0122, .0110, .0106, .0082], 6, 'KulitTangan', tutup=(0, 1)); a, b = V(P[4]), V(P[3]); q = a.lerp(b, .30); r = .0100
        s.muka([s.p(p) for p in L([(q.x + r, q.y - .0042, q.z + .005), (q.x + r - .001, q.y - .0036, q.z - .005), (q.x + r - .001, q.y + .0036, q.z - .005), (q.x + r, q.y + .0042, q.z + .005)])[::k]], 'p:kuku', [(0, 0)] * 4)
    P = [(-.012, -.030, -.026), (.008, -.006, -.034), (.022, .018, -.026), (.030, .036, -.008), (.032, .046, .010)] if k > 0 else [(-.012, -.030, -.026), (.004, -.004, -.040), (.012, .020, -.036), (.0165, .040, -.022), (.0165, .054, -.010)]
    s.pipa(L(P), [.0165, .0160, .0125, .0125, .0085], 7, 'KulitTangan', tutup=(0, 1)); a, b = V(P[4]), V(P[3]); q = a.lerp(b, .25); t = (a - b).normalized(); h = V((1, 0, 0)); u = t.cross(h).normalized() * .0066; h = u.cross(t).normalized(); h = h if h.x > 0 else -h; q = q + h * .0118
    I = L([tuple(q - u - t * .008), tuple(q + u - t * .008), tuple(q + u * .8 + t * .008), tuple(q - u * .8 + t * .008)]); nn = (V(I[1]) - V(I[0])).cross(V(I[2]) - V(I[0])); s.muka([s.p(p) for p in (I if nn.x * k > 0 else I[::-1])], 'p:kuku', [(0, 0)] * 4)
    # lengan jaket: manset lalu lipatan
    W, t = V((-.013, -.066, -.042)), V((0, -.819, -.574)); S_ = [(-.004, .024, 'KainHitam'), (-.002, .0335, 'KainHitam'), (.022, .035, 'KainHitam'), (.024, .040, 'Jaket'), (.050, .0445, 'Jaket'), (.074, .041, 'Jaket'), (.100, .0465, 'Jaket'), (.128, .043, 'Jaket'), (.160, .048, 'Jaket'), (.250, .050, 'Jaket')]
    c = [tuple(W + t * d) for d, _, _ in S_]; c = [(x * k, y, z) for x, y, z in c]; i0 = len(s.v); s.pipa(c, [r for _, r, _ in S_], 11, [m for _, _, m in S_][:-1], tutup=(0, 1)); s.goyang(i0, .006, 34, batas=lambda q: min(1, max(0, (-q.y - .10) * 20)))

@model('C1')
def TanganKanan(): s = Model('TanganKanan', 1, 70); tangan(s, 1); return s

@model('C2')
def TanganKiri():
    s = Model('TanganKiri', 1, 70); tangan(s, -1); s.kotak((0, .06, .005), (.012, .130, .065), 'p:hitam', tumpul=.0035); s.gambar([(-.0064, .004, -.0225), (-.0064, .004, .0325), (-.0064, .116, .0325), (-.0064, .116, -.0225)], 8)
    s.datar([s.p((.0001 + .0042 * cos(a), .115 + .0042 * sin(a), .0379)) for a in [tau * i / 6 for i in range(6)]], 'p:putih'); return s

@model('C3')
def Pacul():
    s = Model('Pacul', .8, 40); s.pipa([(0, 0, 0), (.004, .35, .004), (-.003, .75, .003), (0, 1.13, 0)], [.0195, .0185, .0190, .0205], 8, 'Kayu'); s.kotak((0, 1.055, .008), (.062, .078, .060), 'Karat', rot=(14, 0, 0), tumpul=.010)
    f = lambda u, v: ((2 * u - 1) * (.078 + .022 * v), 1.078 - .070 * v - .085 * v * v + .012 * (2 * u - 1) ** 2, .022 + .212 * v + (.010 * (1 - (2 * u - 1) ** 2) if v == 1 else 0))
    s.lembar(lambda u, v: f(u, .82 * v), 4, 4, 'Karat', True, balik=True, tebal=.0035); s.lembar(lambda u, v: f(u, .82 + .18 * v), 4, 1, 'Seng', True, balik=True, tebal=.002); return s

@model('C4')
def Galah():
    s = Model('Galah', 1, 45); s.pipa([(0, 0, 0), (.012, 1.3, .004), (-.008, 2.7, 0), (0, 3.93, 0)], [.021, .020, .018, .0155], 7, 'Bambu'); s.pipa([(0, 3.66, .020), (0, 3.95, .019), (.018, 4.03, .017), (.055, 4.062, .017), (.092, 4.035, .017), (.105, 3.975, .017), (.094, 3.925, .017)], [.007, .008, .008, .008, .0075, .006, .001], 5, 'Karat')
    s.putar([(.021, 3.71), (.028, 3.725), (.028, 3.83), (.021, 3.845)], 8, 'Tali', uvf=lambda i, j: ((0, .3, 2.7, 3)[j], i * .35)); return s

@model('C5')
def TaliTambang():
    s = Model('TaliTambang', .7, 100)
    for i in range(3): q = i * 2.1; c = (.004 * sin(q), .022 + .0345 * i, .004 * cos(q)); r = (.140, .136, .139)[i]; s.pipa([(c[0] + r * cos(tau * j / 11), c[1] + .004 * sin(tau * j / 11 * 2 + i), c[2] + r * sin(tau * j / 11)) for j in range(11)], .0215, 4, 'Tali', True, fase=.5)
    for z in (0, .036): s.pipa([(.134 + .044 * cos(a), .070 + .052 * sin(a), z - .01 + .004 * sin(a)) for a in [tau * i / 6 for i in range(6)]], .0165, 4, 'Tali', True)
    s.pipa([(-.10, .020, .118), (-.03, .019, .172), (.05, .019, .160), (.115, .019, .195)], [.020, .019, .019, .023], 4, 'Tali'); return s

@model('C6')
def PengaitBesi():
    s = Model('PengaitBesi', .5, 60); A = [(-.045 + .045 * cos(a), .049 + .045 * sin(a), 0) for a in [-pi * i / 6 for i in range(7)]]; s.pipa([(0, .262, 0), (.001, .16, 0)] + A + [(-.094, .078, 0), (-.099, .122, 0)], [.0075, .0082] + [.0084] * 6 + [.0082, .0068, 0], 6, 'Karat')
    s.pipa([(-.093, .092, 0), (-.074, .070, 0)], [.004, 0], 4, 'Karat', tutup=(0, 0)); s.pipa([(.019 * sin(a), .278 + .019 * cos(a), 0) for a in [tau * i / 9 for i in range(9)]], .0055, 4, 'Karat', True); s.pipa([(0, .250, 0), (0, .259, 0), (0, .268, 0)], [.0085, .0125, .0085], 6, 'Karat', tutup=(0, 0)); return s

@model('C7')
def KunciGudang():   # rebah, panjang di sumbu x
    s = Model('KunciGudang', 3, 50); s.di((.0, .0035, 0), sk=.045)
    for x, z in ((-.80, 0), (-.56, .17), (-.56, -.17)): s.pipa([(x + .16 * cos(a), 0, z + .16 * sin(a)) for a in [tau * i / 8 for i in range(8)]], .052, 3, 'Kuningan', True)
    s.pipa([(-.46, 0, 0), (.97, 0, 0)], .066, 6, 'Kuningan', tutup=(0, 1)); s.pipa([(-.32, 0, 0), (-.27, 0, 0), (-.22, 0, 0)], [.07, .115, .07], 6, 'Kuningan', tutup=(0, 0))
    s.pelat([(.57, 0), (.57, -.36), (.69, -.36), (.70, -.24), (.78, -.24), (.79, -.36), (.91, -.36), (.91, 0)], (-.033, .033), 'Kuningan', 'y'); return s

@model('C8')
def KunciLaci():
    s = Model('KunciLaci', 3, 50); s.di((0, .0022, 0), sk=.027); s.pipa([(-.60 + .24 * cos(a), 0, .22 * sin(a)) for a in [tau * i / 9 for i in range(9)]], (.035, .095), 4, 'Seng', True, sisi=(0, 1, 0)); s.pipa([(-.38, 0, 0), (.74, 0, 0)], .056, 5, 'Seng', tutup=(0, 1))
    s.pelat([(.44, 0), (.44, -.28), (.53, -.28), (.56, -.18), (.60, -.28), (.68, -.28), (.68, 0)], (-.03, .03), 'Seng', 'y', bawah=False); s.pipa([(-.93 + .20 * cos(a), .02 * sin(2 * a), .10 + .24 * sin(a)) for a in [tau * i / 6 for i in range(6)]], .020, 3, 'p:merah', True); return s

@model('C9')
def Obor():   # nyala api = partikel Unity di y 1.0
    s = Model('Obor', .7, 55); s.tabung((0, 0, 0), (0, .90, 0), .0205, .0185, 7, 'BambuTua', tutup=(1, 0)); i0 = len(s.v)
    s.putar([(.024, .840), (.042, .862), (.036, .880), (.050, .905), (.044, .926), (.052, .950), (.045, .972), (.046, .995), (.026, 1.018), (0, 1.022)], 10, ['Goni'] + ['Hangus'] * 8, bentuk=lambda a, r, y: r * (1 + .07 * sin(2 * a + y * 90))); s.goyang(i0, .004, 45)
    for y, r in ((.882, .046), (.966, .054)): s.pipa([(r * cos(a), y + .006 * sin(a), r * sin(a)) for a in [tau * i / 9 for i in range(9)]], .0022, 3, 'Seng', True)
    return s
