# Kelompok E: rumah Pakde dan Watuireng. Ukuran rancangan dari ../preview/sumber/objek-e.js.
@model('E1')
def Anjing():   # dibuat menghadap +x dalam satuan rancangan, lalu diputar ke +z dan dikecilkan; bobot tulang dihitung sebelum diputar
    s = Model('Anjing', .8, 75); Z = (0, 0, 1)
    def badan(q):
        a = mulus(0, .16, (q.x - .40) * .55 + (q.y - .80) * .83); b = mulus(.56, .68, q.x + .25 * (q.y - 1.08)) * a; p = mulus(-.12, -.34, q.x); return {'Kepala': b, 'Leher': a - b, 'Panggul': p, 'Dada': max(0, 1 - a - p)}
    def beri(i0, fn):
        for i in range(i0, len(s.v)): s.w[i] = {k: x for k, x in fn(s.v[i]).items() if x > .001}
    s.pipa([(-.565, .78, 0), (-.52, .772, 0), (-.38, .750, 0), (-.16, .735, 0), (.08, .720, 0), (.27, .735, 0), (.39, .800, 0), (.485, .925, 0), (.555, 1.035, 0), (.625, 1.105, 0), (.71, 1.115, 0), (.775, 1.085, 0), (.90, 1.050, 0), (.965, 1.040, 0)],
        [(.035, .045), (.095, .125), (.140, .172), (.138, .160), (.150, .190), (.155, .215), (.138, .190), (.108, .135), (.095, .112), (.105, .112), (.092, .095), (.062, .066), (.044, .042), (.024, .024)], 12, 'BuluAnjing', sisi=Z)
    s.pipa([(.72, 1.035, 0), (.82, 1.010, 0), (.91, 1.004, 0)], [(.050, .024), (.036, .020), (.020, .010)], 6, 'p:hitam', sisi=Z); s.bola((.968, 1.056, 0), (.024, .022, .026), 6, 4, 'p:hitam')
    for k in (1, -1):
        s.bola((.742, 1.150, .066 * k), (.017, .017, .014), 5, 4, 'p:hitam')
        s.lembar(lambda u, v: (.585 + .100 * (u - .5) * (1 - v) - .030 * v, 1.165 + .185 * v, k * (.068 + .022 * v + .030 * (4 * u * (1 - u)) * (1 - v) * .8)), 2, 2, 'BuluAnjing', True, balik=k < 0, mat2='p:dagingayam', tebal=.006)
    beri(0, badan); i0 = len(s.v)
    s.pipa([(-.52, .83, 0), (-.63, .90, 0), (-.72, 1.00, 0), (-.72, 1.10, 0), (-.64, 1.16, 0)], [.050, .052, .048, .038, .010], 7, 'BuluAnjing', tutup=(0, 1)); beri(i0, lambda q: (lambda t: {'Ekor': t, 'Panggul': 1 - t})(mulus(-.52, -.62, q.x)))
    for k, n in ((1, 'Ki'), (-1, 'Ka')):
        for d in (1, 0):
            i0 = len(s.v)
            if d: P, R, c, y1, y2 = [(.31, .72, .085), (.345, .54, .105), (.35, .36, .108), (.342, .20, .108), (.345, .05, .108)], [(.060, .105), (.055, .075), (.042, .046), (.034, .036), (.037, .040)], (.372, .034, .108), .37, .09
            else: P, R, c, y1, y2 = [(-.36, .74, .080), (-.345, .57, .105), (-.355, .43, .110), (-.465, .29, .112), (-.462, .16, .112), (-.450, .05, .112)], [(.060, .130), (.062, .105), (.048, .062), (.034, .040), (.031, .034), (.035, .038)], (-.425, .034, .112), .42, .09
            s.pipa([(x, y, z * k) for x, y, z in P], R, 8, 'BuluAnjing', tutup=(0, 0), sisi=Z); s.bola((c[0], c[1], c[2] * k), (.076, .040, .048), 8, 4, 'BuluAnjing', bawah=.8)
            a = 'Dpn' if d else 'Blk'; ind = 'Dada' if d else 'Panggul'
            def w(q, y1=y1, y2=y2, a=a, ind=ind, n=n): b = mulus(y1 + .06, y1 - .06, q.y); c = mulus(y2 + .03, y2 - .03, q.y); t = mulus(.74, .60, q.y); return {ind: 1 - t, 'Paha' + a + n: t * (1 - b), 'Betis' + a + n: t * b * (1 - c), 'Kaki' + a + n: c}
            beri(i0, w)
    T = {'Panggul': ((-.20, .74, 0), (-.50, .78, 0), None), 'Dada': ((-.20, .74, 0), (.36, .78, 0), 'Panggul'), 'Leher': ((.36, .78, 0), (.58, 1.07, 0), 'Dada'), 'Kepala': ((.58, 1.07, 0), (.95, 1.04, 0), 'Leher'), 'Ekor': ((-.52, .83, 0), (-.72, 1.02, 0), 'Panggul')}
    for k, n in ((1, 'Ki'), (-1, 'Ka')):
        for a, ind, P in (('Dpn', 'Dada', [(.32, .66, .10), (.35, .37, .108), (.343, .09, .108), (.42, .03, .108)]), ('Blk', 'Panggul', [(-.35, .68, .10), (-.37, .42, .11), (-.458, .09, .112), (-.38, .03, .112)])):
            for i, b in enumerate(('Paha', 'Betis', 'Kaki')): T[b + a + n] = (tuple(P[i][j] * (k if j == 2 else 1) for j in range(3)), tuple(P[i + 1][j] * (k if j == 2 else 1) for j in range(3)), ind if i == 0 else ('Paha', 'Betis')[i - 1] + a + n)
    m = lambda q: (-q[2] * .55, q[1] * .55, (q[0] - .10) * .55); s.ubah(0, m); s.tulang = {b: (m(h), m(e), p) for b, (h, e, p) in T.items()}; return s

@model('E2')
def MangkukAnjing():
    s = Model('MangkukAnjing', .8, 60); s.putar([(.076, 0), (.116, .068), (.125, .074), (.118, .080), (.106, .068), (.070, .010)], 10, 'Email', (0, 1), bentuk=lambda a, r, y: r * (1 + (.035 * sin(2 * a + 1) + .018 * sin(5 * a)) * y / .08 - .02)); return s

@model('E3')
def MejaKerjaLaci():
    s = Model('MejaKerjaLaci', .9, 35); s.kotak((0, .7325, 0), (1.2, .035, .60), 'Kayu', tumpul=.006); s.kotak((-.35, .385, -.012), (.45, .66, .536), 'KayuTua', tanpa='y+'); s.kotak((-.35, .0325, -.012), (.41, .045, .50), 'KayuGelap', tanpa='y+y-')
    for i in range(3):
        y = .605 - .213 * i; s.kotak((-.35, y, .262), (.405, .195, .026), 'Kayu', tumpul=.007); s.pipa([(-.35 + .030 * cos(a), y - .012 + .026 * sin(a), .286 + .004 * sin(a)) for a in [tau * j / 7 for j in range(7)]], .0045, 3, 'Kuningan', True); s.kotak((-.35, y + .014, .280), (.016, .016, .012), 'Kuningan', tanpa='z-')
    s.datar([s.p((-.35 + .013 * cos(a), .668 + .015 * sin(a), .2762)) for a in [tau * j / 6 for j in range(6)]], 'Kuningan'); s.datar([s.p((-.35 + x, .668 + y, .2768)) for x, y in ((-.003, -.008), (.003, -.008), (.003, .007), (-.003, .007))], 'p:hitam')
    for z in (-.255, .255): s.kotak((.552, .363, z), (.052, .705, .052), 'KayuTua', tanpa='y+')
    s.kotak((.552, .18, 0), (.026, .06, .46), 'Kayu', tanpa='z+z-'); s.kotak((.552, .670, 0), (.026, .09, .46), 'Kayu', tanpa='z+z-y+'); s.kotak((.20, .655, -.255), (.66, .12, .022), 'Kayu', tanpa='x+x-y+'); return s

@model('E4')
def PotBunga():
    s = Model('PotBunga', .9, 45); r = s.r; s.putar([(.20, 0), (.285, .040), (.272, .046), (.19, .020)], 12, 'Terakota'); s.putar([(.165, .015), (.222, .46), (.255, .468), (.262, .585), (.240, .600), (.222, .535)], 12, 'Terakota'); s.putar([(.224, .535), (0, .550)], 12, 'TanahHitam')
    for i in range(12):
        a = i * 2.4; b = .012 * i; h = .60 - .026 * i + r.uniform(-.03, .03); m = .03 + .011 * i; g = r.uniform(.034, .042); c, t = V((sin(a), 0, cos(a))), V((cos(a), 0, -sin(a))); g0 = r.uniform(-.02, .02)
        def f(u, v): w = g * (.60 + 1.2 * v) * math.sqrt(max(0, 1 - v ** 3)); x = (2 * u - 1) * w; return tuple(c * (b + m * v * v * 2.2 + .012 * sin(v * 5 + i)) + t * (x + g0 * sin(v * 4 + i)) + V((0, .535 + h * v * (1 - .1 * m * v), 0)))
        s.lembar(f, 1, 5, 'LidahMertua', True, uv=lambda u, v: (u, v * h / .36 + i * .3), tebal=.003)
    return s

@model('E5')
def PagarBesi():   # satu ruas 2 m, tengah di pangkal
    s = Model('PagarBesi', .9, 40)
    for y, h in ((.09, .040), (.92, .026), (1.10, .040)): s.kotak((0, y, 0), (1.90, h, .026), 'Karat', tanpa='x+x-')
    for i in range(8): x = -.875 + .25 * i; s.pipa([(x, .03, 0), (x, 1.155, 0)], .0125, 4, 'Karat', tutup=(0, 0), fase=pi / 4); s.pipa([(x, 1.150, 0), (x, 1.195, 0), (x, 1.300, 0)], [(.010, .010), (.034, .013), 0], 4, 'Karat', tutup=(0, 0), sisi=(1, 0, 0))
    for x in (-.75, -.25, .25, .75): s.pipa([(x + .078 * cos(a), 1.006 + .078 * sin(a), 0) for a in [tau * j / 7 for j in range(7)]], .0095, 3, 'Karat', True)
    for x in (-.972, .972): s.kotak((x, .64, 0), (.055, 1.28, .055), 'Karat', tanpa='y-'); s.bola((x, 1.32, 0), .043, 6, 4, 'Karat')
    return s

@model('E6')
def KandangAyam():
    s = Model('KandangAyam', .7, 45); r = s.r; W, D_ = .355, .255
    for x in (-W, W):
        for z in (-D_, D_): s.pipa([(x, 0, z), (x, .60, z)], [.021, .019], 6, 'Bambu', tutup=(0, 0))
    s.kotak((0, .185, 0), (.70, .014, .50), 'BambuTua')
    for y in (.205, .585):
        for z in (-D_, D_): s.tabung((-.40, y, z), (.40, y, z), .0135, .0125, 5, 'Bambu')
        for x in (-W, W): s.tabung((x, y, -.30), (x, y, .30), .0135, .0125, 5, 'Bambu', tutup=(0, 0))
    def bilah(x, z, sisi, y0=.20, y1=.59): s.kotak((x, (y0 + y1) / 2, z), ((.024, y1 - y0, .006) if sisi == 'z' else (.006, y1 - y0, .024)), ('Bambu', 'BambuTua')[r.random() < .3], rot=(0, 0, r.uniform(-1.2, 1.2)) if sisi == 'z' else (r.uniform(-1.2, 1.2), 0, 0), tanpa='y+y-x+x-' if sisi == 'z' else 'y+y-z+z-')
    for i in range(13):
        x = -.306 + .051 * i; bilah(x, -D_ - .004, 'z')
        if not .02 < x < .24: bilah(x, D_ + .004, 'z')
    for x in (-1, 1):
        for i in range(9): bilah(x * (W + .004), -.204 + .051 * i, 'x')
    s.di((.025, .395, D_ + .018), (0, -58, 0))   # pintu kecil terbuka
    for i in range(5): s.kotak((.014 + .049 * i, 0, 0), (.024, .33, .007), 'Bambu', tanpa='y+y-')
    for y in (-.12, .12): s.kotak((.112, y, .008), (.225, .022, .008), 'BambuTua', tanpa='z-')
    s.di(); s.lembar(lambda u, v: ((2 * u - 1) * .335, .200 + (.045 * r.random() if 0 < u < 1 and 0 < v < 1 else 0), (1 - 2 * v) * .235), 6, 4, 'Jerami')
    for k in (1, -1):
        f = lambda u, v: (k * (2 * u - 1) * .425, .575 + .235 * v + .012 * sin(u * 17 + v * 5) * (1 - v), k * .335 * (1 - v)); s.lembar(f, 6, 3, 'Rumbia', True, tebal=.022)
        for y0, z0, h, g in ((.590, .322, .085, .012), (.690, .185, .060, .020)):
            for i in range(5): a, b = -.43 + .172 * i, -.43 + .172 * (i + 1); s.gambar([(k * a, y0 - h, k * (z0 + h * .75 + g)), (k * b, y0 - h, k * (z0 + h * .75 + g)), (k * b, y0 + .018, k * (z0 + g - .012)), (k * a, y0 + .018, k * (z0 + g - .012))], 5, atlas='Kartu')
    s.pipa([(-.44, .812, 0), (0, .806, 0), (.44, .812, 0)], .026, 6, 'Rumbia'); return s

@model('E7')
def AyamCemani():
    K = .35; s = Model('AyamCemani', 1 / K, 70); Z = (0, 0, 1)
    s.pipa([(-.52, .92, 0), (-.40, .82, 0), (-.18, .71, 0), (.06, .68, 0), (.23, .78, 0), (.33, .96, 0), (.40, 1.11, 0), (.455, 1.225, 0), (.52, 1.27, 0), (.575, 1.245, 0)], [(.030, .040), (.130, .125), (.215, .225), (.230, .260), (.180, .200), (.120, .135), (.082, .090), (.088, .090), (.070, .070), (.030, .035)], 11, 'BuluHitam', sisi=Z)
    for k in (1, -1):
        s.lembar(lambda u, v: (.17 - .56 * u, .845 - .06 * u - (.30 - .12 * u) * v * math.sqrt(max(.0, 1 - (1.15 * u - .15) ** 4)) + .02 * sin(u * 20) * v, k * (.222 + .040 * sin(pi * min(1, u * 1.1)) * sin(pi * v) - .10 * max(0, u - .55) - .06 * max(0, .2 - u))), 4, 3, 'BuluHitam', True, balik=k > 0, tebal=.012)
        s.pipa([(-.02, .56, .105 * k), (.015, .42, .112 * k), (.02, .32, .112 * k)], [.085, .058, .026], 6, 'BuluHitam', tutup=(0, 0)); s.pipa([(.02, .34, .112 * k), (-.01, .02, .112 * k)], .021, 5, 'p:abu', tutup=(0, 0))
        for dx, dz in ((.17, 0), (.13, .10), (.13, -.09), (-.09, 0)): s.pipa([(-.01, .022, .112 * k), (-.01 + dx * .6, .024, .112 * k + dz * .6), (-.01 + dx, .008, .112 * k + dz)], [.020, .016, 0], 3, 'p:abu', tutup=(0, 0))
        s.bola((.505, 1.283, .066 * k), (.017, .017, .014), 6, 4, 'p:mata'); s.bola((.530, 1.125, .030 * k), (.030, .066, .018), 5, 4, 'p:jengger')
    for i in range(6):
        R = .30 + .055 * (i % 6) + .02 * (i // 6); cx, cy = -.36 - R * .74, .80 + .026 * (i % 6); z = ((i % 3) - 1) * .050 + (.02 if i > 5 else 0); e = 2.55 + .10 * (i % 2)
        s.lembar(lambda u, v: (cx + (R + .046 * (2 * u - 1) * (1 - .75 * v * v)) * cos(.05 + e * v), cy + (R + .046 * (2 * u - 1) * (1 - .75 * v * v)) * sin(.05 + e * v), z * (1 + .8 * v)), 1, 5, 'BuluHitam', True, tebal=.010)
    s.pelat([(.36, 1.28), (.44, 1.31), (.53, 1.335), (.585, 1.315), (.60, 1.40), (.555, 1.385), (.545, 1.475), (.495, 1.415), (.460, 1.500), (.425, 1.415), (.375, 1.470), (.370, 1.385), (.315, 1.385)], (-.016, .016), 'p:jengger')
    s.pipa([(.560, 1.262, 0), (.62, 1.245, 0), (.690, 1.200, 0)], [(.030, .034), (.022, .026), 0], 5, 'p:paruh', tutup=(0, 0), sisi=Z); s.ubah(0, lambda q: (-q.z * K, q.y * K, (q.x + .05) * K)); return s

@model('E8')
def LilinSesaji():   # nyala = partikel di Unity, letak sumbu y .142
    s = Model('LilinSesaji', .35, 55); n = 9; s.putar([(.026, 0), (.044, .009), (.043, .013), (.022, .005)], n, 'Terakota', (0, 1))
    s.putar([(.0290, .0055), (.0205, .013), (.0168, .040), (.0158, .085), (.0170, .118), (.0145, .1225), (.0060, .1165)], n, 'p:lilin', (0, 1), bentuk=lambda a, r, y: r * (1 + .10 * sin(5 * a + 90 * y) * (y < .1) + (.16 * sin(4 * a) if y < .010 else 0)))
    for i in range(3): a = i * 2.2 + .5; c = (sin(a) * .0160, cos(a) * .0160); s.pipa([(c[0], .1200, c[1]), (c[0] * 1.08, .085 - .018 * i, c[1] * 1.08), (c[0] * 1.02, .070 - .018 * i, c[1] * 1.02)], [.0030, .0042, .0010], 4, 'p:lilin', tutup=(1, 0))
    s.pipa([(0, .115, 0), (.0008, .130, 0), (.003, .141, 0)], [.0013, .0012, .0008], 3, 'p:hitam', tutup=(0, 1)); return s

@model('E9')
def NampanSesaji():
    s = Model('NampanSesaji', .45, 50); r = s.r; s.putar([(.100, 0), (.136, .008)], 18, 'Rotan', (1, 0)); s.putar([(.136, .008), (.150, .018), (.147, .030), (.136, .026), (.128, .014)], 18, 'Tali', uvf=lambda i, j: (i * .9, j * .25)); s.putar([(.128, .014), (0, .008)], 18, 'Gedek', uvf=lambda i, j: (.5 + (.33 * sin(tau * i / 18) if j == 0 else 0), .5 + (.33 * cos(tau * i / 18) if j == 0 else 0)) if j == 0 else (.5, .5))
    y = lambda x, z: .0165 + .0035 * sin(x * 60) * sin(z * 50 + 1); s.lembar(lambda u, v: (lambda x, z: (x, y(x, z) + .006 * (abs(u - .5) > .45), z))((2 * u - 1) * .100 - .012 * (v - .5), (1 - 2 * v) * (.098 + .012 * sin(u * 5))), 6, 4, 'DaunPisang', True, tebal=.0015)
    for i in range(12):   # bunga setaman: bintang lima kelopak
        b = i * 2.4; w = .010 + .0050 * i; c = (-.036 + w * sin(b), .0290 + .0030 * (i % 3), .028 + w * .75 * cos(b)); g = r.uniform(.011, .014); t = r.uniform(-.12, .12); I = [s.p((c[0] + (g if j % 2 == 0 else g * .6) * sin(tau * j / 10 + i), c[1] + (.001 if j % 2 == 0 else 0) + t * g * sin(tau * j / 10), c[2] + (g if j % 2 == 0 else g * .6) * cos(tau * j / 10 + i))) for j in range(10)]; m = s.p((c[0], c[1] + .001, c[2]))
        for j in range(0, 10, 2): s.muka((I[j - 1], I[j], I[(j + 1) % 10], m), ('p:merah', 'p:kelopak', 'p:kuningbunga')[i % 3], [(0, 0)] * 4)
    s.bola((.050, .036, .046), (.0170, .0205, .0170), 8, 5, 'p:telur'); s.di((.016, .033, .070), (0, 35, 74)); s.bola((0, 0, 0), (.0165, .0205, .0165), 9, 5, 'p:telur'); s.di((.050, .017, -.046))
    s.putar([(.021, 0), (.034, .034), (.029, .035), (.022, .024)], 10, 'Terakota'); s.putar([(.0235, .026), (0, .029)], 10, 'Abu')
    for i in range(4): a = i * 1.9; s.bongkah((.011 * sin(a), .032, .011 * cos(a)), .010, 'Bara' if i in (1, 2) else 'Arang')
    s.di((-.058, .0215, -.062), (0, 25, 0))
    for i in range(3): s.tabung((-.030, .001, -.013 + .013 * i), (.030, .001, -.012 + .013 * i), .0046, .0036, 5, 'Kertas')
    s.di((-.006, .016, -.076)); s.putar([(.014, 0), (.021, .036), (.0185, .036), (.0165, .028)], 9, 'Keramik', (0, 'p:kopi')); return s

@model('E10')
def BukuCatatan():
    s = Model('BukuCatatan', .8, 40); s.kotak((.003, .0018, 0), (.200, .0036, .285), 'KulitBuku'); s.kotak((.003, .0268, 0), (.200, .0036, .285), 'KulitBuku', rot=(0, 0, 1.0), tanpa='x-'); s.kotak((.004, .0143, 0), (.184, .0215, .268), 'TepiKertas', tanpa='y+y-')
    s.loft([[(-.097 - .0105 * sin(a), .0143 + .0143 * cos(a), z) for a in [pi * i / 4 for i in range(5)]] + [(-.090, .002, z), (-.090, .0266, z)] for z in (-.1425, .1425)], 'KulitBuku', (1, 1))
    s.gambar([(-.096, .0271, .1424), (.1025, .0306, .1424), (.1025, .0306, -.1424), (-.096, .0271, -.1424)], 12)
    s.kotak((.040, .0150, 0), (.0075, .0325, .2895), 'Tali', rot=(0, 0, .8)); s.kotak((-.002, .0150, .046), (.2145, .0325, .0075), 'Tali', rot=(0, 0, .8)); s.bola((.040, .0325, .046), (.0085, .0050, .0085), 6, 3, 'Tali', bawah=0)
    for d in ((.034, .040), (.046, .010)): s.pipa([(.040, .0325, .046), (.040 + d[0] * .5, .0335, .046 + d[1] * .3), (.040 + d[0], .0318, .046 + d[1])], [.0024, .0024, .0018], 4, 'Tali', tutup=(0, 1))
    return s

@model('E11')
def KitabPrimbon():   # meja kecil, rekal, kitab terbuka; muka baca ke +z
    s = Model('KitabPrimbon', .7, 40); s.kotak((0, .165, 0), (.300, .33, .250), 'KayuTua', tanpa='y-'); s.kotak((0, .344, 0), (.350, .028, .300), 'Kayu', tumpul=.006); s.kotak((0, .020, 0), (.330, .040, .280), 'KayuGelap', tanpa='y-')
    for x in (-.075, .075): s.kotak((x, .185, .1275), (.115, .200, .010), 'Kayu', tumpul=.004)
    for k in (1, -1):   # rekal: dua papan bersilang berkaki lengkung
        T = s.T; s.di((0, .428, 0), (0, 0, -k * 46)); s.pelat([(.105, -.092), (.105, .098), (-.105, .098), (-.105, -.092), (-.060, -.092), (-.040, -.045), (0, -.028), (.040, -.045), (.060, -.092)], (-.006, .006), 'KayuGelap', 'x'); s.T = T
    f = lambda x: .485 + .046 * sin(min(x / .162 * 2.15, 2.4)) + .048 * x / .162; X = [.162 * i / 5 for i in range(6)]
    for k in (1, -1):
        at, ba = [(k * x, f(x)) for x in X], [(k * x, f(x) - .022 - .004 * (x > 0)) for x in X]; c0, c1 = [(k * x * 1.05, f(x) - .0265) for x in X], [(k * x * 1.05, f(x) - .0325) for x in X]
        for p, q, h, m in ((at, ba, .128, 'TepiKertas'), (c0, c1, .136, 'KulitBuku')): g = (q + p[::-1]) if k > 0 else (p + q[::-1]); s.pelat(g, (-h, h), m)
        s.lembar(lambda u, v: (lambda x: (x, f(abs(x)) + .0012, .128 * (1 - 2 * v)))(.162 * (u if k > 0 else u - 1)), 5, 1, 'Gambar', uv=lambda u, v: s.sel(14 if k > 0 else 13, u, v))
    return s

def batangbambu(s, x, z, h, r, mat, miring=(0, 0)): s.pipa([(x + miring[0] * t * t, h * t, z + miring[1] * t * t) for t in (0, .33, .66, 1)], [r, r * .95, r * .86, r * .72], 6, mat, tutup=(0, 0))
@model('E12', 'BatangBambu_1', 'BatangBambu_2', 'BatangBambu_3', 'DaunBambu')
def LabirinBambu():
    L = []
    for i, (m, h, r, g) in enumerate((('BambuHijau', 4.3, .055, (.16, .05)), ('Bambu', 3.6, .045, (-.10, .08)), ('BambuTua', 4.0, .050, (.05, -.14)))): s = Model('BatangBambu_%d' % (i + 1), 1, 60); batangbambu(s, 0, 0, h, r, m, g); L.append(s)
    s = Model('DaunBambu', 1, 60)
    for i in range(8): a = i * 2.4; c = (.32 * sin(a), .10 * (i % 4) - .15, .32 * cos(a)); t = V((cos(a), 0, -sin(a))); s.kartu(c, t * 1.05, V((.25 * sin(a), .95, .25 * cos(a))), 2, (0, -.8, 0))
    return L + [s]

@model('E13', 'PagarSawah_1', 'PagarSawah_2')
def PagarWatuireng():   # ruas 2 m di sumbu x, tengah di pangkal
    L = []
    for j in (0, 1):
        s = Model('PagarSawah_%d' % (j + 1), 1, 55); r = s.r
        for x in (-.5, .5):
            dx, dz = r.uniform(-.06, .06), r.uniform(-.05, .05); s.pipa([(x, -.10, 0), (x + dx, 1.08 + r.uniform(-.05, .08), dz)], [.046, .041], 7, 'BambuTua', tutup=(0, 1))
            for y in (.42, .88): q = (x + dx * y, y, dz * y + .022); s.pipa([(q[0] - .025, y - .027, q[2]), (q[0] + .025, y + .027, q[2])], [(.058, .072)] * 2, 6, 'Ijuk', tutup=(0, 0), sisi=(0, 1, 0))
        for y, d in ((.88, .02), (.42, -.02)): d *= (1, -1)[j]; s.pipa([(-1.04, y + d, .052), (0, y - .012, .058), (1.04, y - d, .052)], [.034, .032, .030], 6, 'Bambu')
        for i in range(4): x = -.8 + .5 * i + r.uniform(-.1, .1); z = r.uniform(-.12, .16); [s.kartu((x, .15, z), (.36 * cos(a), 0, .36 * sin(a)), (0, .34, 0), 3, (x, -1.2, z)) for a in (.3, 1.6)]
        L.append(s)
    return L

@model('E14')
def GerbangKebun():   # pangkal di tengah celah 2,2 m; keluar ke +z
    s = Model('GerbangKebun', 1, 50); tiang = lambda x: s.pipa([(x, -.10, 0), (x * 1.005, 1.15, .01), (x, 2.36, 0)], [.080, .076, .070], 8, 'BambuTua', tutup=(0, 1)); tiang(-1.12); tiang(1.12); s.pipa([(-1.45, 2.20, .045), (0, 2.255, .05), (1.45, 2.32, .045)], [.060, .058, .054], 7, 'Bambu')
    for x, y in ((-1.12, 2.215), (1.12, 2.30)): s.pipa([(x - .045, y - .027, .02), (x + .045, y + .027, .02)], [(.095, .120)] * 2, 7, 'Ijuk', tutup=(0, 0), sisi=(0, 1, 0))
    s.di((-1.03, .70, .05), (0, -66, 0))
    for i in range(6): s.pipa([(.05 + .145 * i, -.60, 0), (.05 + .145 * i, .56 + .05 * sin(i * 2.3), 0)], .024, 5, 'Bambu', tutup=(0, 1))
    for y in (-.36, .36): s.tabung((-.06, y, .038), (.83, y, .038), .028, .026, 5, 'BambuTua')
    s.di((.42, 1.93, .05)); s.tabung((0, .12, 0), (0, .33, 0), .004, .004, 3, 'Karat', tutup=(0, 0)); s.putar([(.085, .085), (.030, .150), (.012, .160)], 6, 'Karat', (1, 1)); s.putar([(.070, -.125), (.074, -.090)], 6, 'Karat', (1, 1)); s.putar([(.060, -.092), (.060, .088)], 6, 'Kaca'); s.putar([(.016, -.090), (.016, -.030)], 5, 'p:lilin', (0, 1)); s.bola((0, .004, 0), (.013, .032, .013), 5, 4, 'p:kuningtelur')
    for i in range(3): a = tau * i / 3; s.tabung((.066 * sin(a), -.10, .066 * cos(a)), (.066 * sin(a), .09, .066 * cos(a)), .004, .004, 3, 'Karat', tutup=(0, 0))
    return s

@model('E15')
def SanggarWiryo():   # pangkal di tengah lantai; pintu depan ke -z (x 0), pintu belakang +z (x -3)
    s = Model('SanggarWiryo', 1.15, 40); H = 2.60; t = .06
    def dinding(a, b, z, lubang):   # lubang: (x0, x1, y0, y1)
        x = a
        for x0, x1, y0, y1 in lubang + [(b, b, 0, H)]:
            if x0 > x: s.kotak(((x + x0) / 2, H / 2, z), (x0 - x, H, t), 'Gedek', tanpa='y+y-')
            if x1 > x0:
                if y0 > .1: s.kotak(((x0 + x1) / 2, y0 / 2, z), (x1 - x0, y0, t), 'Gedek', tanpa='y-x+x-')
                s.kotak(((x0 + x1) / 2, (y1 + H) / 2, z), (x1 - x0, H - y1, t), 'Gedek', tanpa='y+x+x-'); xc, yc, w, h = (x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0
                for sx in (-1, 1): s.kotak((xc + sx * (w / 2 + .03), yc, z), (.07, h + (.12 if y0 > .1 else .06), .11), 'KayuTua', tanpa='y-y+')
                s.kotak((xc, y1 + .03, z), (w + .13, .07, .115), 'KayuTua')
                if y0 > .1:
                    s.kotak((xc, y0 - .03, z), (w + .16, .06, .13), 'KayuTua')
                    for i in range(5): s.kotak((x0 + w * (i + .5) / 5, yc, z), (.030, h, .030), 'KayuGelap', tanpa='y+y-')
            x = x1
    jd = lambda c: (c - .45, c + .45, 1.0, 1.75); dinding(-4, 4, -3, [jd(-2.5), (-.54, .54, 0, 2.1), jd(2.5)]); dinding(-4, 4, 3, [(-3.54, -2.46, 0, 2.1), jd(1.2)])
    for x in (-4, 4): s.kotak((x, H / 2, 0), (t, H, 6), 'Gedek', tanpa='y+y-z+z-'); s.pelat([(-3.0, H), (3.0, H), (0, 4.20)], (x - .02, x + .02), 'Gedek', 'x')
    for x in (-4, 4):
        for z in (-3, 0, 3): s.kotak((x, 1.33, z), (.15, 2.62, .15), 'KayuTua', tanpa='y+y-'); s.kotak((x, .10, z), (.30, .20, .30), 'Batu', tumpul=.05)
    for z in (-3, 3): s.kotak((0, 2.60, z), (8.5, .13, .13), 'KayuTua')
    s.kotak((0, .015, 0), (8.5, .050, 6.5), 'Semen', tanpa='y-')
    for x in (-3.9, -1.35, 1.35, 3.9): s.pipa([(x, .16, -4.10), (x, 2.24, -4.10)], [.060, .052], 6, 'KayuTua', tutup=(0, 0)); s.bongkah((x, .08, -4.10), .20, 'Batu', 8, .7)
    s.tabung((-4.45, 2.24, -4.10), (4.45, 2.24, -4.10), .055, .050, 6, 'KayuTua')
    for c, z, k in ((-1.13, -3.075, 1), (-1.87, 3.075, -1)):   # daun pintu papan terbuka rapat ke dinding luar
        for i in range(5): s.kotak((c - .43 + .215 * i, 1.08, z), (.207, 2.02, .035), ('KayuTua', 'KayuGelap')[i % 2], tanpa='y-')
        for y in (.45, 1.70): s.kotak((c, y, z - k * .028), (1.02, .11, .026), 'Kayu', tanpa='z+' if k > 0 else 'z-')
    # atap: bubungan y 4.35; lereng depan patah di atas emper, lereng belakang lurus
    X = 4.55; A, P_, C, E_ = (4.35, 0), (2.76, -3.05), (2.28, -4.45), (2.52, 3.50); hump = 18
    def bid(a, b, k, n, m, tepi=False):   # a bawah, b atas
        L = math.hypot(b[0] - a[0], b[1] - a[1]); f = lambda u, v: (k * (2 * u - 1) * X, a[0] + (b[0] - a[0]) * v - .03 * sin(pi * v) + .04 * sin(k * (2 * u - 1) * X * .8), a[1] + (b[1] - a[1]) * v)
        if tepi:
            q = .28 / L; g = lambda u: .05 * abs(sin(u * hump * pi)); B0 = [s.p((lambda p: (p[0], p[1] + g(i / n), p[2]))(f(i / n, 0))) for i in range(n + 1)]; T0 = [s.p(f(i / n, q)) for i in range(n + 1)]
            for i in range(n): s.muka((B0[i], B0[i + 1], T0[i + 1], T0[i]), 'Genteng', [(i / n * 9, .02), ((i + 1) / n * 9, .02), ((i + 1) / n * 9, .28), (i / n * 9, .28)])
            s.lembar(lambda u, v: f(u, q + (1 - q) * v), 9, m, 'Genteng', uv=lambda u, v: (u * 9, (q + (1 - q) * v) * L))
            for i in range(n): p, r_ = f(i / n, 0), f((i + 1) / n, 0); s.muka((s.p((p[0], p[1] - .03, p[2])), s.p((r_[0], r_[1] - .03, r_[2])), s.p((r_[0], r_[1] + g((i + 1) / n), r_[2])), s.p((p[0], p[1] + g(i / n), p[2]))), 'Terakota', [(i * .1, 0), (i * .1 + .1, 0), (i * .1 + .1, .1), (i * .1, .1)])
        else: s.lembar(f, 9, m, 'Genteng', uv=lambda u, v: (u * 9, v * L))
        s.lembar(lambda u, v: (lambda p: (p[0], p[1] - .10, p[2]))(f(u, v)), 6, 1, 'KayuGelap', balik=True)
        for x in (-X, X): c = ((a[0] + b[0]) / 2 - .02, (a[1] + b[1]) / 2); s.kotak((x, c[0], c[1]), (.03, .15, L), 'KayuTua', rot=(-math.degrees(math.atan2(b[0] - a[0], b[1] - a[1])), 0, 0))
    bid(C, P_, -1, 72, 1, True); bid(P_, A, -1, 0, 3); bid(E_, A, 1, 72, 3, True)
    for i in range(8):
        x = -3.85 + 1.1 * i
        for a, b in ((C, P_), (P_, A), (E_, A)): L = math.hypot(b[0] - a[0], b[1] - a[1]); s.kotak((x, (a[0] + b[0]) / 2 - .185, (a[1] + b[1]) / 2), (.06, .09, L), 'KayuTua', rot=(-math.degrees(math.atan2(b[0] - a[0], b[1] - a[1])), 0, 0), tanpa='y+z+z-')
    s.pipa([(-X - .05 + 9.2 * i / 14, 4.37 + .04 * sin((-X - .05 + 9.2 * i / 14) * .8), 0) for i in range(15)], [.105 + .022 * (i % 2) for i in range(15)], 6, 'Terakota'); return s

@model('E16')
def PetakSawah():   # satu petak 15 x 10 m, tengah di pangkal; diulang tiap 10 m di sumbu z
    s = Model('PetakSawah', 1, 60); r = s.r; s.datar([s.p(q) for q in ((-7.5, .04, 5), (7.5, .04, 5), (7.5, .04, -5), (-7.5, .04, -5))], 'Air')
    def pematang(a, b, n):
        a, b = V(a), V(b); t = (b - a).normalized(); w = V((t.z, 0, -t.x)); P = [a + (b - a) * (i / n) for i in range(n + 1)]; R = []
        for i, p in enumerate(P): d = 0 if i in (0, n) else r.uniform(-.06, .06); y = .17 + (0 if i in (0, n) else r.uniform(-.02, .03)); R.append([p + w * (.34 + d) + V((0, -.03, 0)), p + w * (.20 + d) + V((0, y, 0)), p - w * (.20 - d) + V((0, y, 0)), p - w * (.34 - d) + V((0, -.03, 0))])
        I = [[s.p(q) for q in x] for x in R]; L = (b - a).length / n
        for i in range(n):
            for j, m in ((0, 'Tanah'), (1, 'Rumput'), (2, 'Tanah')): s.muka((I[i][j + 1], I[i + 1][j + 1], I[i + 1][j], I[i][j]), m, [(i * L, j * .4 + .4), (i * L + L, j * .4 + .4), (i * L + L, j * .4), (i * L, j * .4)])
    pematang((-7.3, 0, -5), (-7.3, 0, 5), 7); pematang((7.3, 0, -5), (7.3, 0, 5), 7); pematang((-7.5, 0, -4.8), (7.5, 0, -4.8), 10)
    for j in range(12):   # rumpun padi: dua kartu bersilang
        for i in range(17):
            x, z = -6.55 + .82 * i + r.uniform(-.12, .12), -4.05 + .74 * j + r.uniform(-.10, .10); g = r.uniform(.72, .95); a = r.uniform(0, pi); s.kartu((x, .02 + g * .42, z), (g * cos(a), 0, g * sin(a)), (0, g * .86, 0), 4, (x, -1.5, z))
            if (i + j) % 4: s.kartu((x, .02 + g * .42, z), (-g * sin(a), 0, g * cos(a)), (0, g * .86, 0), 4, (x, -1.5, z))
    return s
