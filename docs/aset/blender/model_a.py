# Kelompok A: rumah keluarga. Ukuran rancangan dari ../preview/sumber/objek-a.js, batas dari prefab lama.
def mulus(a, b, x): t = min(1, max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t)

@model('A3')
def MejaCorDapur():   # pangkal di sudut luar L (dunia lama: x 6.92, z 9.58 dengan x dibalik)
    s = Model('MejaCorDapur', 1, 30); P = [(-3.92, 0), (-3.92, .723), (-.6, .723), (-.6, 1.92), (0, 1.92), (0, 0)]
    s.loft([datarkan(q, y) for q, y in ((P, .77), (P, .835), (susut(P, .012), .85))], 'Semen', (1, 'Ubin'))
    for x, z, a, b in ((-3.77, .36, .28, .70), (-1.906, .36, .28, .70), (-.06, .36, .12, .70), (-.3, 1.77, .58, .28)): s.kotak((x, .385, z), (a, .77, b), 'Semen', tumpul=.014)
    return s

@model('A4')
def MangkukMi():
    s = Model('MangkukMi', 1, 50); s.di(sk=.0935); n = 16; R = lambda r, y: lingkar(n, r, y)
    s.loft([R(.38, 0), R(.36, .09), R(.52, .16)], 'Keramik'); s.cincin([R(.52, .16), R(.78, .42), R(.90, .70), R(.925, .80)], 0, 2)
    s.loft([R(.925, .80), R(.955, .845), R(.90, .85), R(.80, .60)], 'Keramik'); i0 = len(s.v)
    s.putar([(.82, .62), (.62, .68), (.32, .73), (0, .74)], 12, 'Mi', uvf=lambda i, j: (3 * i / 12, .4 * j)); s.goyang(i0, .035 * .0935, 60)
    T = s.T; s.di((-.026, .064, .021), (0, 0, 14), .0935); s.bola((0, 0, 0), (.29, .13, .23), 9, 2, 'p:putih', 0); s.bola((.02, .07, 0), (.14, .12, .13), 7, 2, 'p:kuningtelur', 0); s.T = T
    s.lembar(lambda u, v: (.10 + .62 * u, .78 + .05 * sin(u * 9) - .12 * (2 * v - 1) ** 2, .30 - .12 * u + .22 * (2 * v - 1) * sin(pi * min(1, .15 + u * .85)) ** .7), 4, 2, 'DaunKamboja', True, uv=lambda u, v: (v, u))
    s.pipa([(.28, .70, -.20), (.62, .93, -.40), (.88, 1.12, -.56)], [(.05, .03), (.034, .02), (.055, .022)], 6, 'Seng'); return s

@model('A5')
def Ranjang():
    s = Model('Ranjang', .9)
    for x in (-.56, .56):
        for z, h in ((-1.0, .93), (.96, .56)): s.tabung((x, 0, z), (x, h, z), .032, .036, 7, 'KayuGelap', tutup=(0, 0)); s.bola((x, h + .040, z), (.050, .050, .050), 7, 4, 'KayuGelap')
        s.kotak((x, .32, -.02), (.04, .15, 1.92), 'KayuGelap', tanpa='z+z-')
    s.pelat([(-.54, .24), (.54, .24)] + [(.54 - 1.08 * i / 8, .74 + .15 * sin(pi * i / 8)) for i in range(9)], (-1.022, -.978), 'Kayu', serat=(1, 0, 0)); s.kotak((0, .40, .96), (1.09, .24, .04), 'Kayu', tanpa='x+x-')
    lek = lambda x, z: .055 * math.exp(-3.4 * (x * x + .5 * z * z)); R = []
    for z, k in ((-.955, .82), (-.92, 1), (-.45, 1), (0, 1), (.45, 1), (.89, 1), (.925, .82)):
        P = [(-.50, .36), (.50, .36), (.545, .42), (.52, .52), (.27, .545), (0, .55), (-.27, .545), (-.52, .52), (-.545, .42)]; R.append([(x * (.96 + .04 * (k == 1)), .45 + (y - .45) * k - (lek(x, z) if y > .5 else 0), z) for x, y in P])
    s.loft(R, 'Kafan', (1, 1))
    T = s.T; s.di((-.01, .585, -.68), (4, 3, 0)); s.bola((0, 0, 0), (.36, .085, .20), 12, 4, 'Kafan', pangkat=.75); s.T = T
    G = [(-.602, .22), (-.598, .36), (-.585, .49), (-.52, .553), (-.26, .572), (0, .578), (.26, .572), (.52, .553), (.585, .49), (.598, .36), (.602, .24)]
    def sel(u, v):
        x, y = G[round(u * 10)]; z = .06 + .87 * v; q = abs(x) > .55; return (x + (.018 * sin(z * 21 + x) if q else 0), y - (lek(x, z) if not q else 0) + (.010 * sin(z * 24 + 3 * sin(x * 5)) if not q else .02 * sin(z * 13 + x * 2) * (y < .3)), z)
    s.lembar(sel, 10, 9, 'Lurik', uv=lambda u, v: (v * 1.7, u * 2.6), balik=True); return s

@model('A6')
def KotakKayu():
    s = Model('KotakKayu', .8, 30); s.kotak((0, .14, 0), (.488, .278, .338), 'KayuGelap', tanpa='y+')
    for i in range(3): s.kotak((0, .047 + .0925 * i, 0), (.50, .088, .35), 'Kayu')
    s.kotak((0, .302, 0), (.52, .045, .37), 'Kayu', tumpul=.006)
    for x in (-1, 1):
        for z in (-1, 1): s.kotak((x * .235, .139, z * .16), (.036, .279, .036), 'Karat', tanpa='y+y-'); s.kotak((x * .243, .302, z * .168), (.040, .051, .040), 'Karat')
        s.kotak((x * .13, .267, .178), (.030, .085, .010), 'Karat', tanpa='z-')
    s.kotak((0, .262, .180), (.050, .072, .014), 'Karat', tanpa='z-'); s.pipa([(.014 * cos(a), .235 + .014 * sin(a), .192) for a in [tau * i / 8 for i in range(8)]], .0045, 4, 'Karat', True); return s

@model('A7')
def KotakSepatu():
    s = Model('KotakSepatu', .7, 30); r = s.r
    def dus(hx, hz, h, t, mat):   # kotak terbuka ke atas, dinding tebal t, tepi sedikit penyok
        P = [(-hx, -hz), (-hx, 0), (-hx, hz), (0, hz), (hx, hz), (hx, 0), (hx, -hz), (0, -hz)]; g = [(r.uniform(-.003, .003), r.uniform(-.0035, .001)) for _ in P]; at = [(x + a, h + b, z + a) for (x, z), (a, b) in zip(P, g)]
        s.loft([datarkan(P, 0), at, [(x - t * (x > 0) + t * (x < 0), y, z - t * (z > 0) + t * (z < 0)) for x, y, z in at], datarkan(susut(P, t), t * 1.5)], mat, (1, 1))
    s.di(); dus(.16, .10, .105, .0035, 'Kardus'); s.gambar([(-.13, .020, .1025), (-.055, .020, .1025), (-.055, .080, .1025), (-.13, .080, .1025)], 1)
    s.lembar(lambda u, v: (-.145 + .075 * u, .085 + .032 * u + .012 * sin(v * 7), .075 - .15 * v), 2, 3, 'Kertas', True)
    s.T = Matrix.Translation(V((.068, .146, .012))) @ Matrix.Rotation(-.13, 4, 'Z') @ Matrix.Rotation(.05, 4, 'X') @ Matrix.Rotation(pi, 4, 'X'); dus(.166, .107, .036, .003, 'Kardus'); return s

@model('A8')
def Teplok():
    s = Model('Teplok', 1.5, 45); s.di(sk=.282)
    s.putar([(.135, 0), (.125, .05), (.165, .095), (.19, .17), (.155, .245), (.045, .285)], 10, 'p:merah'); s.putar([(.040, .27), (.036, .345), (.100, .35), (.100, .375), (.060, .39)], 9, 'Kuningan', (0, 1))
    s.tabung((.05, .33, 0), (.155, .33, 0), .009, .009, 4, 'Kuningan'); s.tabung((.150, .33, 0), (.163, .33, 0), .028, .028, 6, 'Kuningan'); s.putar([(.020, .39), (.018, .44), (0, .47)], 5, 'p:krem')
    s.putar([(.066, .38), (.112, .47), (.118, .54), (.080, .66), (.068, .80), (.080, .99)], 10, 'Kaca')
    c = (0, .60, -.150)
    for z, k in ((0, 1), (-.006, -1)): r = [(k * .215 * sin(a), .60 + .215 * cos(a), -.10 + z) for a in [tau * i / 12 for i in range(12)]]; r = r[::-1]; s.loft([r, [(0, .60, c[2] + z)]], 'Seng')
    s.kotak((0, .37, -.135), (.035, .30, .012), 'Seng', tanpa='y+'); return s

@model('A9')
def Sapu():
    s = Model('Sapu', 1, 50); s.tabung((0, .36, 0), (0, 1.6, 0), .0155, .0135, 7, 'BambuTua', tutup=(0, 1), ruas=1); n = 14
    R = lambda y, a, b: [(a * sin(tau * i / n) * (1 + .05 * (i % 2)), y, b * cos(tau * i / n) * (1 + .12 * (i % 2))) for i in range(n)]
    s.loft([R(.115, .118, .040), R(.24, .088, .036), R(.36, .046, .030), R(.455, .025, .024), [(0, .47, 0)]], 'Ijuk'); s.cincin([R(0, .142, .046), R(.17, .108, .041)], 7, 2, 'Kartu'); s.cincin([[(x * .8, y + .02, z * .55) for x, y, z in R(0, .142, .046)], [(x * .8, y, z * .6) for x, y, z in R(.17, .108, .041)]], 7, 2, 'Kartu')
    for y, a in ((.375, .044), (.402, .040), (.429, .036)): s.putar([(a - .006, y - .012), (a + .004, y), (a - .008, y + .012)], 9, 'Tali', elips=(1, .82), uvf=lambda i, j: (j * .5, i * .9))
    return s

@model('A10')
def RakBumbu():
    s = Model('RakBumbu', 1.6, 45); s.di(sk=.223); s.kotak((0, .035, 0), (1.93, .07, .84), 'Kayu', tanpa='x+x-y-'); s.kotak((0, .33, -.41), (1.93, .52, .035), 'Kayu', tanpa='x+x-')
    for x in (-1, 1): s.kotak((x * .98, .30, 0), (.045, .60, .86), 'KayuGelap', tanpa='y-')
    s.kotak((0, .20, .405), (1.93, .075, .032), 'Kayu', tanpa='x+x-')
    for x, m, h in ((-.6, 'TanahPasir', .34), (0, 'p:merah', .39), (.6, 'TanahHitam', .36)):
        P = lambda q: [[(x + r * sin(tau * i / 10), .072 + y, r * cos(tau * i / 10)) for i in range(10)] for r, y in q]
        s.loft(P([(.195, 0), (.215, .03), (.215, .42), (.19, .46)]), 'Kaca'); s.loft(P([(.188, .01), (.188, h)]), m, (0, 1)); s.loft(P([(.215, .44), (.215, .53), (.195, .555)]), 'Seng', (0, 1))
    return s

@model('A11')
def GelasTeh():
    s = Model('GelasTeh', 1, 35); s.di(sk=.0962); n = 14; g = lambda r, y, k: [(q * sin(tau * i / n), y, q * cos(tau * i / n)) for i in range(n) for q in [r - .018 * k * (i % 2)]]
    s.loft([g(.275, .07, 1), g(.325, .70, 1), g(.332, .79, 0), g(.348, 1.03, 0), g(.325, 1.035, 0)], 'Kaca'); s.loft([g(.250, .11, 1), g(.303, .785, .4)], 'p:teh', (0, 1))
    s.loft([g(.30, 0, 0), g(.60, .10, 0), g(.555, .115, 0)], 'Keramik'); s.loft([g(.555, .115, 0), g(.525, .104, 0)], 'p:biru'); s.loft([g(.525, .104, 0), g(.32, .045, 0)], 'Keramik', (0, 1)); return s

@model('A12')
def SisaMakanan():
    s = Model('SisaMakanan', 1.8, 50); s.di(sk=.125); r = s.r; J = {(i, j): (r.uniform(-.05, .05), r.uniform(-.06, .06)) for i in range(9) for j in range(7)}
    def daun(u, v):
        i, j = round(u * 7), round(v * 5); a, b = J[i, j]; e = i in (0, 7) or j in (0, 5); x, z = -.97 + 1.94 * u + a * (1.3 if e else .4), .78 - 1.56 * v + b * (1.4 if e else .4); return (x, .06 + .10 * (abs(x) * .85) ** 2 + .05 * sin(z * 3 + x * 2) * abs(x), z)
    s.lembar(daun, 7, 5, 'DaunPisang', True, uv=lambda u, v: (v, u * 1.25)); i0 = len(s.v); s.bola((-.12, .07, -.05), (.52, .36, .44), 11, 3, 'Nasi', .12); s.goyang(i0, .009, 90)
    T = s.T; s.T = T @ Matrix.Translation(V((.36, .19, .42))) @ Matrix.Rotation(.45, 4, 'Y') @ Matrix.Rotation(-.02, 4, 'Z'); s.pipa([(-.36, 0, 0), (-.31, 0, 0), (-.23, 0, 0), (.20, 0, 0), (.28, 0, 0), (.34, 0, 0)], [(.03, .05), (.055, .095), (.036, .040), (.034, .034), (.055, .060), (.03, .03)], 6, 'p:gading', sisi=(0, 1, 0))
    s.T = T @ Matrix.Translation(V((.08, .42, .16))) @ Matrix.Rotation(-.6, 4, 'Y') @ Matrix.Rotation(-.22, 4, 'Z'); s.pipa([(-.24, 0, 0), (-.05, 0, 0), (.08, .01, 0), (.20, .01, 0), (.29, .01, 0)], [.026, .032, .075, .080, .025], 6, 'p:dagingayam'); s.T = T; return s

@model('A13')
def BuahTangan():
    s = Model('BuahTangan', 1.6, 62); s.di(sk=.1405); n = 14; R = lambda r, y: lingkar(n, r, y, e=(1.28, 1)); uv = lambda i, j: (4 * i / n, (0, 1.1, 2)[j])
    s.loft([R(.72, 0), R(.80, .30), R(.81, .57)], 'Rotan', uvf=uv); s.loft([R(.80, .555), R(.855, .59), R(.80, .635), R(.75, .59)], 'Tali', uvf=lambda i, j: (j / 3, i * 1.1)); s.loft([R(.75, .59), R(.70, .30)], 'Rotan', (0, 'KayuGelap'), uvf=uv)
    s.pipa([(.99 * cos(a), .58 + .84 * sin(a), 0) for a in [pi * i / 8 for i in range(9)]], (.048, .030), 4, 'Tali', tutup=(0, 0), sisi=(0, 0, 1), fase=pi / 4)
    for c, r, m in (((-.55, .60, .24), .25, 'p:jeruk'), ((-.12, .64, .42), .25, 'p:jeruk'), ((-.38, .70, -.22), .25, 'p:jeruk'), ((.28, .62, .38), .24, 'p:apel'), ((.12, .72, -.10), .24, 'p:apel')): s.bola(c, r, 8, 3, m, .35)
    for i in range(3):
        T = s.T; s.T = T @ Matrix.Translation(V((.50, .52, -.10 + .15 * i))) @ Matrix.Rotation(.2 * i - .35, 4, 'Y'); s.pipa([(.37 * cos(a), .37 * sin(a), 0) for a in (-.35, .35, 1.2, 2.1, 2.7)], [.045, .080, .088, .070, .022], 5, 'p:pisang'); s.T = T
    return s

@model('A14')
def Karung():
    s = Model('Karung', 1, 60); K = .625; n = 9
    def isi(c, b, yaw, f):
        s.di(tuple(q * K for q in c), (0, yaw, 0), K); i0 = len(s.v); R = []
        for t, r in ((-1.02, .42), (-.88, .84), (-.45, 1.05), (.50, 1.0), (.86, .70), (1.06, .22)):
            x = t * b[0]; R.append([(x, max(-b[1] + .02, b[1] * r * 1.03 * cos(a)) - .10 * x * x + .03, b[2] * r * 1.03 * sin(a) * (1 + .07 * sin(3 * a + f + 4 * t))) for a in [tau * i / n for i in range(n)]])
        y = -.10 * b[0] ** 2 + .05; e = b[0] * 1.06; s.loft([[(-1.08 * b[0], -.02, 0)]] + R, 'Goni'); s.goyang(i0, .030, 5)
        M = lambda x, r, w=0: [(x, y + r * (1 + w * sin(3 * tau * i / n)) * cos(tau * i / n), r * (1 + w * sin(3 * tau * i / n)) * sin(tau * i / n)) for i in range(n)]
        s.loft([M(e - .05, .125), M(e + .03, .155), M(e + .09, .115)], 'Tali', uvf=lambda i, j: (j * .5, i * .5)); s.loft([M(e + .05, .10), M(e + .15, .19, .10), M(e + .26, .27, .16)], 'Goni'); s.loft([M(e + .26, .27, .16), M(e + .10, .06)], 'Goni')
    isi((-.12, .40, .37), (.72, .40, .38), 6, 0); isi((-.14, .40, -.37), (.74, .40, .38), -6, 2); isi((-.20, 1.10, .0), (.70, .37, .42), 16, 4); return s

@model('A15')
def AlatTani():
    s = Model('AlatTani', .8, 40); s.kotak((0, 1.36, -.125), (1.6, .15, .05), 'KayuTua', tumpul=.008)
    for x in (-.64, -.56, -.14, -.06, .46, .54): s.pipa([(x, 1.35, -.11), (x, 1.37, -.04), (x, 1.40, .01)], [.014, .013, .011], 5, 'KayuGelap', tutup=(0, 1))
    s.tabung((-.6, .10, -.05), (-.6, 1.6, -.05), .020, .018, 7, 'KayuTua', ruas=2); s.kotak((-.6, .115, -.035), (.42, .036, .036), 'Karat')
    for i in range(6): x = -.785 + .074 * i; s.loft([[(x - .010, .10, -.045), (x + .010, .10, -.045), (x + .010, .10, -.020), (x - .010, .10, -.020)], [(x - .007, .045, -.02), (x + .007, .045, -.02), (x + .007, .045, 0), (x - .007, .045, 0)], [(x, 0, .035)]], 'Karat')
    s.tabung((-.1, .935, -.05), (-.1, 1.46, -.05), .021, .019, 7, 'KayuTua'); A = [math.radians(138 + 26 * i) for i in range(10)]; P = lambda r: [(.065 + r[i] * cos(a), .815 + r[i] * sin(a)) for i, a in enumerate(A)]
    s.pelat(P([.225] * 10) + P([.195, .182, .172, .165, .160, .160, .165, .174, .190, .223])[::-1], (-.056, -.046), 'Seng')
    s.tabung((.5, .16, -.05), (.5, 1.57, -.05), .021, .019, 7, 'KayuTua', ruas=2); s.kotak((.5, .20, -.045), (.07, .085, .065), 'Karat', tumpul=.008); s.kotak((.5, .115, .035), (.22, .010, .25), 'Karat', rot=(48, 0, 0)); return s

@model('A16')
def BaleBale():
    s = Model('BaleBale', 1, 50); r = s.r
    for x in (-.88, .88):
        for z in (-.42, .42): s.tabung((x, 0, z), (x, .385, z), .040, .038, 8, 'BambuTua', tutup=(0, 0)); s.loft([[(x + q * sin(tau * i / 8), y, z + q * cos(tau * i / 8)) for i in range(8)] for q, y in ((.041, .285), (.058, .297), (.058, .368), (.041, .382))], 'Tali', uvf=lambda i, j: (j / 3, i * .5))
    for z in (-.42, .42): s.tabung((-1, .335, z), (1, .335, z), .033, .031, 7, 'BambuTua')
    for x in (-.88, 0, .88): s.tabung((x, .345, -.5), (x, .345, .5), .029, .027, 7, 'BambuTua')
    for j in range(16): z = -.465 + .062 * j; a = r.uniform(-.02, .02); s.pipa([(-.98 + a, .403 + r.uniform(-.003, .003), z), (0, .401, z + r.uniform(-.003, .003)), (.98 + a, .403 + r.uniform(-.003, .003), z)], (.031, .034), 6, 'Bambu', sisi=(0, 0, 1))
    return s

@model('A17')
def PapanLantai():
    s = Model('PapanLantai', .8, 30); s.pelat([(.150, -.55), (.149, .57), (.09, .598), (.045, .560), (-.01, .600), (-.07, .572), (-.148, .588), (-.150, -.585), (-.10, -.555), (-.04, -.600), (.02, -.560), (.08, -.592)], (0, .024), 'Kayu', 'y', serat=(0, 0, 1))
    for x in (-.10, .10):
        for z in (-.47, .47): s.datar([s.p(q) for q in lingkar(5, .008, .0243, (x, 0, z))], 'p:hitam')
    return s

@model('A18')
def KotakSaklar():   # pangkal di tengah kotak, punggung menempel dinding di z -.03
    s = Model('KotakSaklar', 1, 35); s.di(sk=.15); s.kotak((0, 0, 0), (1.44, 1.90, .40), 'p:plastik', tumpul=.06, tanpa='z-'); s.kotak((0, .10, .205), (1.02, .86, .05), 'p:hitam', tanpa='z-')
    for x, a in ((-.24, -28), (.24, 28)): s.kotak((x, .10, .235), (.38, .68, .07), 'p:plastik', tumpul=.02); s.kotak((x, .12, .30), (.16, .10, .18), 'p:hitam', rot=(a, 0, 0), tanpa='z-')
    for x in (-.6, .6):
        for y in (-.8, .8): s.pipa([(x, y, .19), (x, y, .225)], [.05, .042], 6, 'Seng', tutup=(0, 1))
    s.gambar([(.26, -.74, .203), (.55, -.74, .203), (.55, -.45, .203), (.26, -.45, .203)], 4)
    for x, d in ((-.14, .03), (0, -.02), (.14, .04)): s.pipa([(x, .92, -.08), (x + d, 1.5, -.09), (x - d, 2.5, -.12)], .045, 5, 'p:kabel', tutup=(0, 0))
    return s

@model('A20')
def HalamanSobek():
    s = Model('HalamanSobek', 1, 60); s.di((0, .003, 0), (0, 12, 0)); w = [.004, -.006, .003, .008, -.004, .005]
    s.lembar(lambda u, v: (-.075 + .15 * u + (w[round(v * 5)] if u == 0 else 0), .0005 + .010 * abs(2 * u - 1) ** 3 + .004 * v * u + .003 * (1 - v) ** 3, .10 - .20 * v), 3, 5, 'Gambar', True, uv=lambda u, v: Model.sel(5, u, v), mat2='Kertas'); return s

@model('A21')
def LubangLantai():   # rongga 15 cm di bawah lantai: lantai di Unity perlu dilubangi .30 x 1.20
    s = Model('LubangLantai', .7, 35); r = s.r; d = -.15; K = [(-.15, -.6), (-.15, .6), (.15, .6), (.15, -.6)]; s.loft([datarkan(K, 0), datarkan(K, d)], 'Tanah')
    s.lembar(lambda u, v: (-.15 + .30 * u, d + (.02 + r.uniform(0, .045)) * (0 < u < 1) + .03 * abs(2 * u - 1), .6 - 1.2 * v), 3, 7, 'Tanah')
    for x in (-1, 1): s.kotak((x * .142, -.008, 0), (.016, .030, 1.2), 'KayuTua')
    for z in (-1, 1): g = [(-.134, z * .600), (.134, z * .600)] + [(.134 - .067 * i, z * (.600 - (.030, .065, .022, .055, .035)[i])) for i in range(5)]; g = [(a, -b) for a, b in g]; s.pelat(g if z < 0 else g[::-1], (-.020, .005), 'KayuTua', 'y', serat=(0, 0, 1))
    return s
