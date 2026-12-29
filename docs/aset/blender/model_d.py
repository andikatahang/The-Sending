# Kelompok D: desa, makam, rumah Bu Sumi. Ukuran rancangan dari ../preview/sumber/objek-d.js.
def bukit(s, prof, n, mat, amp, f, fase=0, kaki=True):
    i0 = len(s.v); s.putar(prof, n, mat, bentuk=lambda a, r, y: r * (1 + .08 * sin(3 * a + fase) + .06 * sin(5 * a + 2 * fase))); y0 = prof[0][1]
    s.goyang(i0, amp, f, batas=lambda q: min(1, max(0, (q.y - y0) * 30)))

@model('D1')
def PosRonda():   # sisi terbuka di +z rancangan
    s = Model('PosRonda', 1, 45)
    for x in (-1.4, 1.4):
        for z in (-1.1, 1.1): s.tabung((x, 0, z), (x, 2.19, z), .062, .055, 8, 'Bambu', tutup=(0, 0))
        s.kotak((x, .43, 0), (.07, .10, 2.3), 'KayuTua'); s.kotak((x, .92, 0), (.035, .80, 2.12), 'Gedek', tanpa='y-z+z-'); s.tabung((x, 1.34, -1.12), (x, 1.34, 1.12), .040, .036, 7, 'Bambu')
        s.pelat([(-1.15, 2.20), (1.15, 2.20), (0, 2.58)], (x - .015, x + .015), 'Gedek', 'x')
    for z in (-1.1, 1.1): s.kotak((0, .43, z), (2.8, .10, .07), 'KayuTua'); s.tabung((-1.5, 2.20, z), (1.5, 2.20, z), .042, .038, 7, 'Bambu')
    for i in range(6): s.kotak((0, .485, -1.0 + .4 * i), (3.0, .030, .388), 'Kayu')
    s.kotak((0, .92, -1.1), (2.72, .80, .035), 'Gedek', tanpa='y-x+x-'); s.tabung((-1.42, 1.34, -1.1), (1.42, 1.34, -1.1), .040, .036, 7, 'Bambu')
    ly = lambda z: 2.70 - .40 * abs(z); n = 28
    for k in (1, -1):   # genteng: bidang + tepi bergelombang + sisi bawah
        X = lambda u: k * (2 * u - 1) * 1.72
        s.lembar(lambda u, v: (X(u), ly(1.45 * (1 - v)) + (.022 * abs(sin(u * n / 2 * pi)) if v == 0 else .0) - .015 * sin(pi * v), k * 1.47 * (1 - v)), n, 2, 'Genteng', uv=lambda u, v: (u * 3.5, v * 1.5 + .02)); s.lembar(lambda u, v: (X(u), ly(1.45) - .030 + v * (.030 + .022 * abs(sin(u * n / 2 * pi))), k * 1.47), n, 1, 'Terakota')
        s.datar([s.p(q) for q in [(-1.72, ly(1.45) - .03, k * 1.47), (1.72, ly(1.45) - .03, k * 1.47), (1.72, 2.665, 0), (-1.72, 2.665, 0)][::-k]], 'KayuTua', (0, 0, 1))
        for i in range(5): s.kotak((-1.4 + .7 * i, ly(.72) - .070, k * .72), (.05, .06, 1.56), 'KayuTua', rot=(k * 21.8, 0, 0), tanpa='y+')
        for x in (-1.725, 1.725): s.kotak((x, ly(.73) - .03, k * .73), (.025, .11, 1.60), 'KayuTua', rot=(k * 21.8, 0, 0))
    s.pipa([(-1.76 + .32 * i + (.05 if i % 2 else 0), 2.700 + .012 * (i % 2), 0) for i in range(12)], [.062 + .014 * (i % 2) for i in range(12)], 6, 'Terakota')
    s.kotak((-.45, 1.75, -1.065), (.80, .58, .02), 'KayuTua'); s.gambar([(-.82, 1.49, -1.053), (-.08, 1.49, -1.053), (-.08, 2.01, -1.053), (-.82, 2.01, -1.053)], 9)
    s.tabung((.5, 2.22, .3), (.5, 2.55, .3), .006, .006, 3, 'p:kabel', tutup=(0, 0)); s.tabung((.5, 2.17, .3), (.5, 2.23, .3), .022, .018, 6, 'p:hitam'); s.bola((.5, 2.12, .3), (.045, .055, .045), 7, 4, 'p:lilin')
    s.kotak((0, .80, .05), (.70, .035, .70), 'Kayu', tumpul=.008)   # meja kecil, termos, gelas: isi lama
    for x in (-.3, .3):
        for z in (-.25, .35): s.kotak((x, .64, z), (.045, .29, .045), 'KayuGelap', tanpa='y+y-')
    s.di((-.9, .5, .3)); s.putar([(.062, 0), (.068, .02), (.068, .22), (.040, .27), (.040, .30)], 9, 'p:biru'); s.putar([(.043, .295), (.043, .345), (.035, .36)], 8, 'p:plastik', (0, 1)); s.di((-.55, .5, .4)); s.putar([(.028, 0), (.036, .09), (.030, .088), (.026, .06)], 8, 'Keramik', (0, 'p:kopi')); return s

@model('D2')
def Kentongan():
    s = Model('Kentongan', .6, 50); n = 9; c = lambda x, r: [(x, .30 + r * cos(tau * i / n), .02 + r * sin(tau * i / n)) for i in range(n)]; s.loft([c(-.285, .040), c(-.262, .068), c(-.12, .075), c(.12, .075), c(.262, .068), c(.285, .040)], 'Kayu', (1, 1))
    R = lambda a, b, z: [(x * a, .302 + y * b, z) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; s.loft([R(.180, .021, .090), R(.172, .013, .0985), R(.165, .009, .0965)], 'KayuGelap', (0, 'p:hitam'))
    for x in (-.19, .19): s.loft([[(x + d, .30 + r * cos(tau * i / 8), .02 + r * sin(tau * i / 8)) for i in range(8)] for d, r in ((-.011, .074), (0, .087), (.011, .074))], 'Tali', uvf=lambda i, j: (j * .5, i * .8)); s.tabung((x, .38, .02), (x, .60, .02), .007, .007, 4, 'Tali', tutup=(0, 0))
    s.tabung((-.32, .62, .02), (.32, .62, .02), .023, .020, 7, 'KayuTua'); s.tabung((.285, .47, .075), (.285, .62, .035), .004, .004, 3, 'Tali', tutup=(0, 0)); s.pipa([(.285, .245, .078), (.285, .27, .078), (.285, .47, .075)], [.014, .019, .012], 6, 'KayuGelap'); return s

@model('D3')
def JembatanBambu():
    s = Model('JembatanBambu', 1, 55); r = s.r; N = 66; p = 8 / N
    for j in range(N):   # bilah melintang: hanya sisi yang terlihat
        z = -4 + p * (j + .5); a, b = -1.02 + r.uniform(-.03, .03), 1.02 + r.uniform(-.03, .03); y = .045 + r.uniform(-.008, .008); t = r.uniform(-.012, .012); q = p * .53; g = r.random(); C = [(q, -.025), (q * .62, .047), (-q * .62, .047), (-q, -.025)]
        A = [s.p((a, y + h, z + d - t)) for d, h in C]; D = [s.p((b, y + h, z + d + t)) for d, h in C]
        for i in range(3): s.muka((A[i], D[i], D[i + 1], A[i + 1]), 'Bambu', [(g + .22 * i, g), (g + .22 * i, g + 4.8), (g + .22 * i + .22, g + 4.8), (g + .22 * i + .22, g)])
        s.datar([s.p2(i) for i in A[::1]], 'BambuTua'); s.datar([s.p2(i) for i in D[::-1]], 'BambuTua')
    s.datar([s.p(q) for q in ((-1, .015, -4), (1, .015, -4), (1, .015, 4), (-1, .015, 4))], 'BambuTua', (1, 0, 0))
    for x in (-1, 1):
        s.tabung((x * .78, -.07, -4), (x * .78, -.07, 4), .080, .072, 7, 'BambuTua', ruas=1); s.pipa([(x * 1.0, .70, -4.05), (x * 1.01, .685, 0), (x * 1.0, .70, 4.05)], .036, 6, 'Bambu'); s.pipa([(x * 1.0, .35, -4.0), (x * .99, .34, 0), (x * 1.0, .35, 4.0)], .030, 6, 'Bambu')
        for i in range(7):
            z = -3.9 + 1.3 * i; s.tabung((x * .955, -.35, z), (x * .965, .80 + r.uniform(-.02, .05), z + r.uniform(-.04, .04)), .043, .038, 6, 'BambuTua', tutup=(0, 1))
            for y in (.35, .70): s.pipa([(x * .982, y, z - .028), (x * .982, y, z + .028)], [(.072, .054), (.072, .054)], 6, 'Tali', tutup=(0, 0), sisi=(1, 0, 0))
    return s

def tajuk(s, sel, daftar, ukur, amp=.25):
    """kartu daun di kulit gumpalan; daftar = (pusat, jari-jari xyz, jumlah kartu)"""
    r = s.r
    for c, R, k in daftar:
        for i in range(k):
            y = 1 - 2 * (i + .5) / k; a = i * 2.39996 + r.uniform(-.3, .3); q = math.sqrt(1 - y * y); d = V((q * cos(a), max(y, -.55), q * sin(a))); f = r.uniform(.62, .98); p = V(c) + V((d.x * R[0], d.y * R[1], d.z * R[2])) * f
            nn = (d + V((r.uniform(-amp, amp), r.uniform(-amp, amp) + .25, r.uniform(-amp, amp)))).normalized(); u = nn.cross(V((0, 1, 0))); u = u.normalized() if u.length > .1 else V((1, 0, 0)); w = nn.cross(u); t = r.uniform(0, tau); u, w = u * cos(t) + w * sin(t), w * cos(t) - u * sin(t); g = ukur * r.uniform(.8, 1.2)
            s.kartu(p, u * g, w * g, sel, V(c) - V((0, R[1] * .5, 0)))

@model('D4')
def PohonAsem():   # dahan ke -x (tempat kain kafan) tetap di garis (-.13, 3.7) ke (-2.27, 5.5)
    s = Model('PohonAsem', 1.6, 70); n = 14
    prof = [(.78, -.05), (.60, .22), (.45, .75), (.385, 1.6), (.36, 2.6), (.34, 3.4), (.24, 4.2)]; i0 = len(s.v); s.putar(prof, n, 'KayuTua', bentuk=lambda a, r, y: r * (1 + (.55 * max(0, sin(a * 5 + .6)) - .08) * (1 - mulus(0, 1.9, y)) + .05 * sin(a * 7 + y))); s.ubah(i0, lambda q: (q.x + .10 * sin(q.y * .9), q.y, q.z + .06 * sin(q.y * 1.3)))
    for P, r in (([(0, 3.45, 0), (-.128, 3.75, 0), (-1.2, 4.60, 0), (-2.272, 5.5, 0)], [.24, .20, .13, .06]), ([(-1.2, 4.6, 0), (-1.6, 5.0, .5), (-2.2, 5.3, 1.0)], [.10, .07, .03]), ([(0, 3.5, 0), (.5, 4.1, .1), (1.2, 4.9, .3), (1.6, 5.7, .4)], [.23, .17, .11, .04]), ([(0, 3.7, 0), (.05, 4.6, -.3), (-.2, 5.6, -.8), (-.2, 6.5, -1.0)], [.23, .17, .11, .04]), ([(.4, 4.0, .1), (.6, 4.7, .8), (.5, 5.4, 1.5)], [.13, .09, .03]), ([(.05, 4.5, -.25), (.9, 5.2, -.9), (1.3, 5.9, -1.2)], [.12, .08, .03])): s.pipa(P, r, 7, 'KayuTua', tutup=(0, 0))
    tajuk(s, 0, [((0, 6.15, 0), (1.75, 1.25, 1.7), 130), ((-1.95, 5.45, .5), (1.10, .72, 1.1), 62), ((1.15, 5.35, .55), (.95, .70, 1.0), 50), ((.7, 5.5, -1.0), (1.1, .75, .95), 46), ((-.6, 5.5, -1.1), (1.0, .7, .9), 36), ((.2, 5.2, 1.3), (.95, .6, .75), 36)], 1.05); return s

@model('D5')
def PohonKelor():
    s = Model('PohonKelor', 1, 70); s.pipa([(0, -.03, 0), (.03, .45, .01), (.06, 1.0, .02), (.01, 1.5, .03), (-.02, 1.95, .02), (.04, 2.35, 0), (.05, 2.7, 0)], [.085, .066, .060, .052, .042, .030, .012], 7, 'KayuTua', tutup=(0, 0)); G = []
    for i in range(7):
        a = i * 2.4 + .4; y = 1.25 + .19 * i; l = .52 - .035 * i; e = (.02 + l * sin(a), y + .30, l * cos(a)); s.pipa([(.01, y, .02), (.02 + l * .5 * sin(a), y + .12, l * .5 * cos(a)), e], [.022, .015, .005], 4, 'KayuTua', tutup=(0, 0)); G.append(((e[0] * 1.05, e[1] + .05, e[2] * 1.05), (.30, .19, .30), 18))
    G.append(((.04, 2.72, 0), (.33, .24, .33), 26)); tajuk(s, 1, G, .36, .5); return s

@model('D6')
def Kamboja():
    s = Model('Kamboja', 1, 65); r = s.r; ujung = []
    def cab(p, d, l, w, t):
        a = d.orthogonal().normalized(); a = a * cos(t * 1.9 + 1.1) + d.cross(a) * sin(t * 1.9 + 1.1)
        for k in (1, -1):
            e = (d * .80 + a * k * .62 + V((0, .20, 0))).normalized(); q = p + e * l; s.pipa([tuple(p - e * w * .2), tuple(p + e * l * .55), tuple(q)], [w, w * .84, w * .88], 6, 'Semen', tutup=(0, t == 2))
            if t < 2: cab(q, e, l * .74, w * .80, t + 1)
            else: ujung.append((q, e))
    s.pipa([(0, -.03, 0), (.02, .35, 0), (.05, .80, .01), (.04, 1.15, 0)], [.145, .115, .100, .098], 8, 'Semen', tutup=(0, 0)); cab(V((.04, 1.12, 0)), V((0, 1, 0)), .66, .085, 0)
    def bunga(p, n, g):
        a = n.orthogonal().normalized(); b = n.cross(a)
        for i in range(5): t = tau * i / 5; u = a * cos(t) + b * sin(t); w = n.cross(u); I = [s.p(tuple(q)) for q in (p, p + u * g * .6 + w * -g * .34 + n * g * .12, p + u * g + n * g * .22, p + u * g * .6 + w * g * .30 + n * g * .05)]; s.muka(I, 'p:kelopak', [(0, 0)] * 4)
        I = [s.p(tuple(p + (a * cos(t) + b * sin(t)) * g * .22 + n * g * .10)) for t in (0, 1.57, 3.14, 4.71)]; s.muka(I, 'p:kuningbunga', [(0, 0)] * 4)
    for q, e in ujung:
        a = e.orthogonal().normalized(); b = e.cross(a)
        for i in range(7):
            t = tau * i / 7 + q.x; u = a * cos(t) + b * sin(t); w = e.cross(u); L = r.uniform(.30, .40); P = [q, q + u * L * .55 + e * .10, q + u * L + e * (.02 + r.uniform(-.05, .05))]; W = [.022, .062, .008]
            for f in (1, -1):
                I = [s.p(tuple(P[j] + w * W[j] * k + e * f * .0012)) for j in range(3) for k in (-1, 1)]
                for j in (0, 1): s.muka([I[2 * j + z] for z in (0, 2, 3, 1)][::f], 'DaunKamboja', [((0, 1)[z % 2], (j + z // 2) / 2) for z in (0, 2, 3, 1)][::f])
        if r.random() < .75: bunga(q + e * .045, e, .085)
    for i in range(6): bunga(V((1.0 * sin(i * 2.4 + .5) * (.6 + .08 * i), .008, .9 * cos(i * 2.4 + .5) * (.6 + .08 * i))), V((.1 * sin(i), 1, .1 * cos(i))).normalized(), .085)
    return s

@model('D7')
def GerbangMakam():
    s = Model('GerbangMakam', 1, 40)
    for x in (-1.2, 1.2):
        def R(h, y): return [(x + a, y, b) for a, b in persegi(h, h, .02)]
        i0 = len(s.v); s.loft([R(.25, 0), R(.25, .26), R(.20, .30), R(.20, .85), R(.20, 1.40), R(.20, 1.98), R(.255, 2.01), R(.255, 2.10), R(.205, 2.14), R(.205, 2.24), R(.24, 2.27), R(.24, 2.30), [(x, 2.58, 0)]], 'PlesterBata'); s.goyang(i0, .014, 5)
    i0 = len(s.v); s.kotak((0, 2.09, 0), (2.02, .26, .22), 'PlesterBata', tumpul=.015); s.pelat([(-.60, 2.21), (.60, 2.21)] + [(.60 * cos(a), 2.21 + .34 * sin(a)) for a in [pi * i / 8 for i in range(1, 8)]], (-.095, .095), 'PlesterBata'); s.goyang(i0, .008, 5)
    s.kotak((0, 2.09, 0), (1.32, .22, .28), 'KayuTua'); 
    for k in (1, -1): s.gambar([(-.63 * k, 1.99, .1415 * k), (.63 * k, 1.99, .1415 * k), (.63 * k, 2.19, .1415 * k), (-.63 * k, 2.19, .1415 * k)], 10)
    return s

@model('D8')
def NisanHadi():
    s = Model('NisanHadi', .8, 35); s.pelat([(-.150, .02), (.150, .02), (.146, .40), (.152, .60)] + [(.152 * cos(a), .60 + .19 * sin(a)) for a in [pi * i / 6 for i in range(1, 6)]] + [(-.152, .60), (-.146, .40)], (-.026, .026), 'KayuTua'); s.kotak((0, .055, 0), (.36, .11, .10), 'KayuTua', tanpa='y-')
    s.gambar([(-.140, .37, .0268), (.140, .37, .0268), (.140, .65, .0268), (-.140, .65, .0268)], 11); [s.kotak((0, y, .0275), (.286, .014, .006), 'KayuGelap', tanpa='z-') for y in (.366, .654)]; s.di((0, 0, .20)); bukit(s, [(.33, -.01), (.20, .045), (0, .070)], 11, 'Tanah', .012, 14); s.di()
    for i in range(9): x, z = .24 * sin(i * 2.4), .23 + .13 * cos(i * 2.4); b = i * 1.3; s.muka([s.p(q) for q in lingkar(4, .019, .062 - .10 * abs(x), (x, 0, z))], ('p:merah', 'p:kelopak')[i % 2], [(0, 0)] * 4)
    return s

@model('D9', 'NisanKayu', 'NisanKayu_2', 'NisanKayu_3')
def NisanKayu():
    L = []; G = [[(.122 * cos(a), .57 + .125 * sin(a)) for a in [pi * i / 6 for i in range(7)]], [(.122, .52), (.02, .695), (-.02, .695), (-.122, .52)], [(.120, .655), (.075, .60), (.045, .64), (.010, .565), (-.035, .60), (-.070, .53), (-.122, .55)]]
    for k, g in enumerate(G):
        s = Model('NisanKayu' + ('', '_2', '_3')[k], .7, 35); s.di((0, 0, 0), (0, 0, (4, -2, -6)[k])); s.pelat([(-.118, -.06), (.118, -.06), (.124, .25)] + g + [(-.124, .25)], (-.024, .024), 'KayuTua'); L.append(s)
    return L

@model('D10', 'SampelTanah_1', 'SampelTanah_2', 'SampelTanah_3')
def SampelTanah():
    L = []
    for k, m in enumerate(('TanahHitam', 'Tanah', 'TanahPasir')):
        s = Model('SampelTanah_%d' % (k + 1), .8, 60); bukit(s, [(.44, -.02), (.35, .055), (.26, .070), (.15, .012), (0, .004)], 10, m, .012, 9, k)
        for i in range(4): a = i * 2.4 + k; s.bongkah((.35 * sin(a), .062, .32 * cos(a)), .030, m)
        L.append(s)
    return L

@model('D11')
def TumpukanTanah():
    s = Model('TumpukanTanah', .9, 60); bukit(s, [(.52, -.03), (.40, .08), (.27, .24), (.13, .35), (0, .385)], 13, 'Tanah', .06, 5, 1)
    for i in range(10): a = i * 2.4; b = .20 + .030 * i; s.bongkah((b * sin(a), .37 * (1 - (b / .52) ** 1.3) + .01, b * cos(a)), .036 + .006 * (i % 3), 'Tanah' if i % 4 else 'Batu')
    s.pipa([(.02, .20, .20), (.15, .25, .30), (.26, .24, .37), (.36, .29, .38)], [.016, .014, .010, .004], 4, 'KayuTua', tutup=(0, 0)); s.pipa([(-.20, .16, .10), (-.36, .17, .17), (-.50, .13, .19)], [.014, .011, .003], 4, 'KayuTua', tutup=(0, 0)); return s

@model('D12')
def PuingRumahKecil():
    s = Model('PuingRumahKecil', 1.2, 40); r = s.r; s.lembar(lambda u, v: (-2.75 + 5.5 * u, .035 + (r.uniform(0, .10) if 0 < u < 1 and 0 < v < 1 else -.10), 2.25 - 4.5 * v), 9, 8, 'TanahHitam')
    def dinding(p0, p1, tinggi, mat='GedekHangus'):   # sisa dinding bergerigi dari p0 ke p1
        a, b = V((p0[0], 0, p0[1])), V((p1[0], 0, p1[1])); t = (b - a).normalized(); n = V((-t.z, 0, t.x)) * .016; k = len(tinggi) - 1; P = [a + (b - a) * (i / k) for i in range(k + 1)]; L = (b - a).length
        for sg in (1, -1):
            B0 = [s.p(q + n * sg) for q in P]; T0 = [s.p(q + n * sg + V((0, h, 0))) for q, h in zip(P, tinggi)]
            for i in range(k): s.datar([B0[i], T0[i], T0[i + 1], B0[i + 1]][::-sg], mat)
        for i in range(k): s.datar([s.p(q) for q in (P[i] + n + V((0, tinggi[i], 0)), P[i] - n + V((0, tinggi[i], 0)), P[i + 1] - n + V((0, tinggi[i + 1], 0)), P[i + 1] + n + V((0, tinggi[i + 1], 0)))][::-1], 'Hangus')
    dinding((-2.6, -2.15), (2.6, -2.15), [1.75, 1.35, 1.55, .95, 1.10, .62, .80, .35, .72, 1.25, 1.05, 1.62, 1.45, 1.85]); dinding((-2.65, 2.15), (-2.65, -2.1), [.55, .80, .50, 1.05, .85, 1.35, 1.15, 1.55, 1.40, 1.70]); dinding((2.65, -2.1), (2.65, 1.2), [1.7, 1.25, 1.4, .8, .95, .45, .60, .15]); dinding((-.7, 2.15), (2.2, 2.15), [.12, .45, .30, .62, .40, .50, .10])
    for x, z, h in ((-2.65, -2.15, 2.05), (0, -2.15, 1.45), (2.65, -2.15, 2.30), (-2.65, 2.15, 1.30), (2.65, 2.15, 1.75), (-2.65, .1, 1.65)): s.pipa([(x, -.05, z), (x + .01, h * .6, z), (x + r.uniform(-.05, .05), h, z), (x + r.uniform(-.06, .06), h + .16, z + .04)], [.095, .088, .074, 0], 6, 'Hangus', tutup=(0, 0), fase=.5)
    for a, b, w in (((-2.3, 1.62, -1.9), (.9, .14, .9), .070), ((2.4, 1.15, -1.9), (-.7, .16, .4), .065), ((.3, .12, 1.75), (2.45, .85, -.5), .058), ((-1.9, .10, 1.4), (.2, .32, -.6), .055), ((-1.0, .85, -1.9), (.2, .12, 1.3), .050)): m = (V(a) + V(b)) / 2 + V((0, -.03, 0)); s.pipa([a, tuple(m), b], [w, w * .95, w * .75], 6, 'Hangus')
    T = s.T; s.T = Matrix.Translation(V((-.5, .42, -.55))) @ Matrix.Rotation(-.14, 4, 'Y') @ Matrix.Rotation(.24, 4, 'X') @ Matrix.Rotation(.16, 4, 'Z')   # rangka atap roboh
    for i in range(4): s.kotak((-1.2 + .8 * i, 0, 0), (.07, .08, 2.6), 'Hangus')
    for i in range(6): s.kotak((0, .055, -1.1 + .44 * i), (2.9 - .3 * (i % 2), .03, .05), 'Hangus', tanpa='y-')
    s.lembar(lambda u, v: (.25 + 1.0 * u + .07 * sin(v * 9), .085, 1.15 - 1.1 * v + .06 * sin(u * 8)), 3, 3, 'Genteng', True, tebal=.02); s.T = T
    for i in range(38):   # genteng berserakan
        x, z = r.uniform(-2.4, 2.4), r.uniform(-1.8, 2.0); s.T = Matrix.Translation(V((x, .13 + r.uniform(0, .05), z))) @ Matrix.Rotation(r.uniform(0, tau), 4, 'Y') @ Matrix.Rotation(r.uniform(-.3, .3), 4, 'X') @ Matrix.Rotation(r.uniform(-.3, .3), 4, 'Z'); g = r.uniform(.6, 1); s.lembar(lambda u, v: (.115 * (2 * u - 1), .030 * sin(pi * u), .16 * g * (1 - 2 * v)), 2, 1, 'Terakota', True, tebal=.012)
    s.T = T
    for i in range(12): s.bongkah((r.uniform(-2.3, 2.3), .10, r.uniform(-1.8, 1.9)), r.uniform(.06, .15), ('Arang', 'Abu')[i % 3 == 0], 8, .6)
    return s

@model('D13')
def Lumpang():
    s = Model('Lumpang', .7, 50); i0 = len(s.v); s.kotak((0, .028, 0), (.39, .056, .39), 'Batu', tumpul=.012); s.putar([(.150, .05), (.165, .11), (.192, .22), (.200, .295), (.188, .306), (.142, .296), (.125, .20), (.075, .13), (0, .115)], 14, 'Batu'); s.goyang(i0, .010, 16)
    s.pipa([(.035, .125, .0), (.028, .15, 0), (-.030, .32, .005), (-.050, .38, .006), (-.088, .49, .010), (-.140, .64, .014), (-.152, .675, .015)], [.028, .038, .034, .022, .019, .030, .018], 7, 'Kayu'); return s

@model('D14')
def PintuDepanBuSumi():   # muka ke +z, pangkal di tengah bawah
    s = Model('PintuDepanBuSumi', .9, 35); r = s.r; w = 1.06 / 5
    for i in range(5): s.kotak((-.53 + w * (i + .5), 1.02, r.uniform(-.003, .003)), (w - .007, 2.02, .040), ('Kayu', 'KayuTua')[i % 2 if i != 2 else 0], tanpa='y-')
    for y in (.32, 1.72): s.kotak((0, y, .032), (1.02, .13, .030), 'KayuGelap', tanpa='z-'); s.kotak((-.36, y, .050), (.34, .045, .008), 'Karat', tanpa='z-'); s.tabung((-.535, y - .06, .045), (-.535, y + .06, .045), .018, .018, 6, 'Karat')
    s.kotak((0, 1.02, .031), (1.62, .12, .026), 'KayuGelap', rot=(0, 0, -53), tanpa='z-x+x-'); s.tabung((.42, .93, .085), (.42, 1.15, .085), .016, .016, 6, 'KayuGelap')
    for y in (.96, 1.12): s.kotak((.42, y, .050), (.022, .022, .07), 'KayuGelap', tanpa='z-z+')
    for x in (-1, 1): s.kotak((x * .568, 1.05, 0), (.064, 2.10, .11), 'KayuTua', tanpa='y-')
    s.kotak((0, 2.07, 0), (1.20, .065, .112), 'KayuTua'); return s

@model('D15')
def AtapRumah():   # pangkal: dunia Unity (0.75, 3, 111.5), punggung atap memanjang di x
    s = Model('AtapRumah', 1, 40); X = 8.1; e0, e1 = (.26, -11.92), (2.80, 2.45); pk = 3.50; n = 128; m = 64
    def lereng(e, k, n, amp, rows):
        y0, z0 = e; L = math.hypot(z0, pk - y0); q = .30 / L; x = lambda u: k * (2 * u - 1) * X; f = lambda u, t: (x(u), y0 + (pk - y0) * t - .05 * sin(pi * t) * (abs(z0) > 5), z0 * (1 - t)); gel = lambda u: amp * abs(sin(u * 32.4 * pi))
        tepi = [s.p((f(i / n, 0)[0], y0 + gel(i / n), z0)) for i in range(n + 1)]; V_ = lambda t: t * L; U = lambda u: u * 16.2
        for i in range(n): u, w = i / n, (i + 1) / n; mid = [s.p(f(u, q)), s.p(f(w, q))]; s.muka((tepi[i], tepi[i + 1], mid[1], mid[0]), 'Genteng', [(U(u), .02), (U(w), .02), (U(w), V_(q)), (U(u), V_(q))])
        s.lembar(lambda u, v: f(u, q + (1 - q) * v), 6, rows, 'Genteng', uv=lambda u, v: (U(u), V_(q + (1 - q) * v)))
        return y0, z0, L
    lereng(e0, -1, n, .045, 5); lereng(e1, 1, 32, 0, 1)
    A = [(-X, e0[0] - .06, e0[1]), (X, e0[0] - .06, e0[1]), (X, pk - .09, 0), (-X, pk - .09, 0), (X, e1[0] - .06, e1[1]), (-X, e1[0] - .06, e1[1])]; s.datar([s.p(A[i]) for i in (0, 1, 2, 3)], 'KayuTua', (0, 0, 1)); s.datar([s.p(A[i]) for i in (3, 2, 4, 5)], 'KayuTua', (0, 0, 1))
    def kaso(x, p, q, w, h, tanpa=''): a, b = V((x, p[0], p[1])), V((x, q[0], q[1])); d = b - a; c = (a + b) / 2; s.kotak(tuple(c), (w, h, d.length), 'KayuTua', rot=(-math.degrees(math.atan2(d.y, d.z)), 0, 0), tanpa=tanpa)
    for i in range(18): x = -7.65 + .9 * i; kaso(x, (e0[0] - .125, e0[1] + .06), (pk - .16, -.05), .07, .11, 'y+z+')
    for x in (-X - .012, X + .012): kaso(x, (e0[0] - .03, e0[1]), (pk - .03, 0), .03, .20); kaso(x, (pk - .03, 0), (e1[0] - .03, e1[1]), .03, .20)
    s.kotak((0, e0[0] - .10, e0[1] + .02), (2 * X, .14, .028), 'KayuTua'); s.kotak((0, e1[0] - .10, e1[1] - .02), (2 * X, .14, .028), 'KayuTua'); s.pipa([(-X - .05 + 1.355 * i, pk + .02, 0) for i in range(13)], [.11 + .02 * (i % 2) for i in range(13)], 6, 'Terakota'); return s
