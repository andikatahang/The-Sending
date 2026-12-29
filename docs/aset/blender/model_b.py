# Kelompok B: ritual dan media santet. Ukuran rancangan dari ../preview/sumber/objek-b.js.
def arang(s, c, r, k, n, mats, y0, dy):
    for i in range(k): a = 2.4 * i + .4; q = r * math.sqrt((i + .3) / k); s.bongkah((c[0] + q * sin(a), y0 + s.r.uniform(0, dy), c[2] + q * cos(a)), s.r.uniform(.8, 1.15) * n, mats[i % len(mats)], 8, .7)

@model('B1')
def Anglo():
    s = Model('Anglo', 1, 50); s.di(sk=.2); n = 14; P = [(.68, 0), (.715, .12), (.655, .30), (.72, .62), (.88, 1.08), (.99, 1.50), (.90, 1.53), (.76, 1.16), (.56, .92)]; vv = [0, .08, .19, .40, .70, .97, 1, .92, .8]; i0 = len(s.v)
    s.putar(P, n, 'TerakotaAnglo', (0, 'Arang'), uvf=lambda i, j: (2 * i / n, vv[j])); s.goyang(i0, .004, 14)
    for i in range(3): a = tau * i / 3 + .5; T = s.T; s.T = T @ Matrix.Translation(V((.86 * sin(a), 1.52, .86 * cos(a)))); s.loft([lingkar(6, .14, -.05), lingkar(6, .11, .08), [(0, .13, 0)]], 'TerakotaJelaga'); s.T = T
    arang(s, (0, 0, 0), .52, 7, .15, ['Arang'], .94, .07)
    R = lambda f, z: [(x * f, .36 + y * f, z - .10 * abs(x * f) ** 1.6 - .02 * y) for x, y in [(-.26, -.17), (.26, -.17), (.27, .06), (.14, .19), (-.14, .19), (-.27, .06)]]
    s.loft([R(1.24, .665), R(1.14, .745), R(1.0, .745), R(.94, .705)], 'Terakota', (0, 'p:hitam')); return s

@model('B2')
def ApiAnglo():   # hanya bara; nyala api = partikel Unity
    s = Model('ApiAnglo', 1, 50); s.di(sk=.2); s.lembar(lambda u, v: (.60 * (2 * u - 1) * math.sqrt(1 - .5 * (2 * v - 1) ** 2), .985 + .03 * sin(u * 9 + v * 7), -.60 * (2 * v - 1) * math.sqrt(1 - .5 * (2 * u - 1) ** 2)), 4, 4, 'Bara'); arang(s, (0, 0, 0), .54, 9, .15, ['Bara', 'Bara', 'Arang'], 1.02, .08); return s

@model('B3')
def GaramToples():
    s = Model('GaramToples', 2, 45); s.di(sk=.102); n = 12; s.putar([(.42, .01), (.50, .09), (.50, 1.08), (.42, 1.20), (.42, 1.30)], n, 'Kaca'); s.putar([(.45, .06), (.455, .90), (.25, .97), (0, .93)], 10, 'Garam')
    s.putar([(.455, 1.27), (.455, 1.42), (.42, 1.455)], n, 'p:merah', (0, 1)); a = lambda u: (u - .5) * 1.10; s.lembar(lambda u, v: (.512 * sin(a(u)), .36 + .42 * v, .512 * cos(a(u))), 4, 1, 'Gambar', uv=lambda u, v: Model.sel(2, u, .12 + .76 * v)); return s

@model('B4')
def IkatKelor():   # tangkai ke +x seperti prefab lama
    s = Model('IkatKelor', .8, 60); s.di((.018, -.012, .005), (0, 180, 0), .125)
    for i in range(7):
        T = s.T; s.T = T @ Matrix.Translation(V((-.50, .13 + .035 * (i % 3), 0))) @ Matrix.Rotation(-(i - 3) * .17, 4, 'Y') @ Matrix.Rotation(.10 - .06 * (2 * i % 3), 4, 'Z'); y = lambda x: .16 * sin(max(x, 0) * 1.7) - .04 * max(0, x - .8); s.pipa([(x, y(x), 0) for x in (-.42, .1, .55, 1.0, 1.45)], [.022, .017, .013, .010, .005], 3, 'p:hijau', tutup=(1, 0))
        for j in range(8):
            x = .22 + .155 * j; w = .19 * (1.1 - .05 * j)
            for z in (-1, 1):
                q = [(x, y(x), 0), (x + .10, y(x) + .035, z * w * .45), (x + .09, y(x) + .015 * (-1) ** (i + j), z * w), (x - .035, y(x) + .03, z * w * .55)][::z]; uv = [(.5, 0), (1, .5), (.5, 1), (0, .5)][::z]
                for f in (1, -1):
                    I = [s.p(a) for a in q[::f]]; s.muka(I, 'DaunKamboja', uv[::f]); s.N.update({k: V((0, -f, 0)) for k in I})
        s.T = T
    s.pipa([(x, .15, 0) for x in (-.555, -.52, -.485, -.45, -.415)], [.095, .125, .105, .125, .09], 8, 'Tali', tutup=(0, 0)); return s

@model('B5')
def KorekApi():
    s = Model('KorekApi', 2, 30); s.di((-.0035, 0, 0), sk=.0315); K = [(-.77, -.46), (-.77, .46), (.47, .46), (.47, -.46)]; h = .56
    for y0, y1, z in ((0, h, .46),): s.gambar([(-.77, h, .46), (.47, h, .46), (.47, h, -.46), (-.77, h, -.46)], 3)
    for z in (1, -1): s.datar([s.p(q) for q in [(-.77, 0, z * .46), (.47, 0, z * .46), (.47, h, z * .46), (-.77, h, z * .46)][::z]], 'p:cokelat'); s.datar([s.p(q) for q in [(-.77, 0, z * .44), (.47, 0, z * .44), (.47, h, z * .44), (-.77, h, z * .44)][::-z]], 'Kardus')
    s.datar([s.p(q) for q in datarkan([(-.77, -.46), (.47, -.46), (.47, .46), (-.77, .46)], 0)], 'Kardus'); s.datar([s.p(q) for q in datarkan([(-.77, .44), (-.25, .44), (-.25, -.44), (-.77, -.44)], .012)], 'Kardus'); s.datar([s.p(q) for q in datarkan([(-.77, -.44), (.47, -.44), (.47, .44), (-.77, .44)], h - .02)], 'Kardus')
    P = [(-.28, -.42), (-.28, .42), (.92, .42), (.92, -.42)]; s.loft([datarkan(P, .02), datarkan(P, .50), datarkan(susut(P, .03), .50), datarkan(susut(P, .03), .06)], 'Kertas', (0, 1))
    def batang(p, yaw, tilt=0): T = s.T; s.T = T @ Matrix.Translation(V(p)) @ Matrix.Rotation(yaw, 4, 'Y') @ Matrix.Rotation(tilt, 4, 'Z'); s.kotak((0, 0, 0), (1.0, .045, .045), 'Bambu', tanpa='x+y-'); s.pipa([(.42, 0, 0), (.50, 0, 0), (.585, 0, 0)], [.028, .048, 0], 4, 'p:merah', tutup=(0, 0), fase=pi / 4); s.T = T
    for j in range(5): batang((.27, .13 + .05 * (j % 2), -.28 + .14 * j), .02 * (j - 2))
    batang((.33, .50, .10), .30, .03); return s

@model('B6')
def BambuKuning():
    s = Model('BambuKuning', .75, 45); s.T = Matrix.Translation(V((-.084, 0, 0))) @ Matrix.Rotation(-math.atan2(.168, 1.19), 4, 'Z'); R = []
    for y, k in ((.015, .92), (.402, 1), (.42, 1.14), (.438, 1), (.84, 1), (.858, 1.14), (1.19, .92)):
        z = .014 * cos((y - .6) * 2.6); A = [-.95, -.32, .32, .95]; R.append([(.026 * k * sin(a), y, z - .016 + .026 * k * cos(a)) for a in A] + [(.019 * sin(a), y, z - .016 + .019 * cos(a)) for a in A[::-1]])
    s.loft(R, 'BambuKuning', (1, 1), uvf=lambda i, j: (i / 3 if i < 4 else .1 * i, R[j][0][1] / .438 + .04)); return s

@model('B7')
def Abu():
    s = Model('Abu', 2.5, 50); s.di(sk=.100); r = s.r; J = {(i, j): (r.uniform(-.09, .09), r.uniform(-.09, .09)) for i in range(9) for j in range(9)}
    def kain(u, v):
        i, j = round(u * 8), round(v * 8); e = i in (0, 8) or j in (0, 8); x, z = -1 + 2 * u + J[i, j][0] * e, 1 - 2 * v + J[i, j][1] * e; l = math.hypot(x, z); return (x, .012 + .15 * mulus(.55, 1.15, l) * (.5 + .5 * sin(math.atan2(x, z) * 7 + 2 * x)), z)
    s.lembar(kain, 8, 8, 'Kafan'); i0 = len(s.v); s.putar([(.68, .01), (.55, .19), (.30, .32), (0, .36)], 12, 'Abu'); s.goyang(i0, .005, 40)
    for i in range(5): s.bongkah((.40 * sin(i * 2.4), .27 + .05 * cos(i * 3), .36 * cos(i * 2.4)), .12, 'Arang', 7, .6)
    return s

@model('B8')
def Paku():
    s = Model('Paku', .35, 30)
    for a, b, d in (((-.095, -.094), (-.005, .014), 1), ((.11, -.033), (.05, .093), 2), ((-.031, .078), (-.169, .102), 0)):
        a, b = V((a[0], .0135, a[1])), V((b[0], .004, b[1])); t = (b - a).normalized(); q = lambda k: a + (b - a) * k; m = [['Karat', 'Karat', 'p:darah'], ['Karat', 'p:darah', 'p:darah'], ['p:darah', 'p:darah', 'Karat']][d]; g = s.r.uniform(0, 1)
        s.pipa([q(.0), q(.35), q(.70), q(1)], [.0078, .0062, .0042, 0], 4, m, tutup=(0, 0), fase=g); s.pipa([q(-.045), q(-.03), q(.01), q(.022)], [(.010, .009), (.0145, .013), (.0145, .0125), (.009, .009)], 7, ['Karat', 'p:darah' if d == 0 else 'Karat', 'Karat'], fase=g)
    return s

@model('B9', *['PakuSaka_%d_%s' % (i + 1, h) for i, h in enumerate('Selasa Jumat Minggu Kamis Sabtu Rabu Senin'.split())])
def PakuSaka():   # tujuh paku, urut dari atas ke bawah di saka; kepala berukir di +x rancangan (barat, -x Unity)
    L = []
    for i, h in enumerate('Selasa Jumat Minggu Kamis Sabtu Rabu Senin'.split()):
        s = Model('PakuSaka_%d_%s' % (i + 1, h), .3, 35); s.pipa([(-.04, 0, 0), (.026, 0, 0)], [.0035, .0075], 4, 'Karat', tutup=(1, 0)); g = s.r.uniform(-.12, .12); ring = lambda r, x: [(x, r * w * cos(a + g), r * w * sin(a + g)) for k in range(8) for a, w in [(tau * k / 8 + pi / 8, 1 + .06 * sin(k * 2.7 + i))]]
        s.loft([ring(.012, .022), ring(.021, .027), ring(.0215, .033)], 'Karat'); c, b = i % 3, i // 3
        uv = lambda q: Model.sel(6, (85 + 170 * c) / 512 - q[2] / .0215 * .172, 1 - (93 + 170 * b) / 512 + q[1] / .0215 * .172); A, C = ring(.0215, .033), ring(.0165, .038)
        for k in range(8): e = (k + 1) % 8; q = [A[k], A[e], C[e], C[k]]; s.muka([s.p(a) for a in q], 'Gambar', [uv(a) for a in q])
        s.muka([s.p(a) for a in C], 'Gambar', [uv(a) for a in C]); L.append(s)
    return L

@model('B10')
def Dempul():
    s = Model('Dempul', .5, 30); L, R = [.085, .098, .078, .100, .088, .072, .097, .083], [.090, .080, .100, .086, .099, .078, .094, .088]; k = len(L)
    s.pelat([(-L[i], .475 - .95 * i / (k - 1) + .012 * (i % 2)) for i in range(k)] + [(R[i], -.475 + .95 * i / (k - 1) - .010 * (i % 2)) for i in range(k)], (-.010, .010), 'Hangus', 'x'); return s

@model('B11')
def BungkusanHitam():
    s = Model('BungkusanHitam', 1.5, 50); s.di(sk=.105); n = 14; lp = lambda q: (lambda a, r, y: r * (1 + q * mulus(.1, .9, y) * sin(a * 7 + pi / 2)))
    s.putar([(.36, 0), (.62, .13), (.73, .46), (.60, .80), (.26, 1.02), (.19, 1.08), (.30, 1.24), (.41, 1.37)], n, 'KainHitam', bentuk=lp(.07)); s.putar([(.41, 1.37), (.16, 1.18)], n, 'KainHitam', bentuk=lp(.07))
    s.putar([(.20, .985), (.275, 1.02), (.22, 1.055), (.262, 1.09), (.19, 1.12)], 9, 'Tali', uvf=lambda i, j: (j * .5, i * .8)); Y = [(.24, 1.07), (.42, .93), (.70, .72), (.775, .44), (.72, .16), (.86, .015), (1.12, .012)]
    for i in range(11):
        a0 = .35 + (i - 5) * .035; a1 = .35 + (i - 5) * .125 + s.r.uniform(-.05, .05); l = s.r.uniform(.86, 1.1); w = s.r.uniform(.06, .085); g = s.r.random(); d = .012 * (i % 3)
        def helai(u, v): k = round(v * 6); r, y = Y[k]; a = a0 + (a1 - a0) * min(1, v * 1.7) + .06 * sin(v * 6 + i); r = (r + d) * (l if k > 4 else 1); e = (2 * u - 1) * w * (.6 + .8 * v) * (1 if k < 6 else .12); return (r * sin(a) + e * cos(a), y + d * (k > 4), r * cos(a) - e * sin(a))
        s.lembar(helai, 1, 6, 'Rambut', uv=lambda u, v: (g + u * .30, -v * 1.6), balik=True)
    return s

@model('B12')
def TelurCemani():
    s = Model('TelurCemani', 4, 60); s.di((0, .0335, 0), (0, 0, -14), .0745); W = lambda y: .36 * math.sqrt(max(0, 1 - (y / .45) ** 2)) * (1 - .20 * y); s.putar([(0, -.45)] + [(W(.45 * sin(a)), .45 * sin(a)) for a in (-1.0, -.5, 0, .5, 1.0)] + [(0, .45)], 10, 'CangkangHitam')
    for t, o, f in ((.55, -.05, 0), (.62, .035, .4), (.48, .12, 1.1), (-.35, .0, .7)):   # lilitan benang: pita tipis di permukaan telur
        N = V((sin(t) * cos(f), cos(t), sin(t) * sin(f))); U = N.orthogonal().normalized(); K = N.cross(U); R = [[], []]
        for i in range(12):
            for j, e in enumerate((-.017, .017)):
                q = (U * cos(tau * i / 12) + K * sin(tau * i / 12)) * .4 + N * (o + e)
                for _ in range(6): y = max(-.44, min(.44, q.y)); h = math.hypot(q.x, q.z); f_ = (h / max(W(y), .02)) ** 1; g = math.sqrt((q.x ** 2 + q.z ** 2) / (.36 * (1 - .20 * y)) ** 2 + (q.y / .45) ** 2); c = N * q.dot(N); q = c + (q - c) * (1 / g) ** .9
                R[j].append(tuple(q * 1.018))
        s.loft(R if N.y > 0 else R[::-1], 'p:merah')
    s.di((0, 0, 0), sk=.0745); s.pipa([(.40, .03, -.12), (-.34, 1.06, .18)], [.003, .016], 4, 'Seng', tutup=(0, 0)); s.bola((-.35, 1.08, .183), .038, 5, 3, 'Seng'); s.pipa([(-.35, 1.06, .19), (-.40, .90, .22), (-.42, .72, .25), (-.47, .54, .27)], .009, 3, 'p:merah'); return s

@model('B13')
def KendiTanahMerah():
    s = Model('KendiTanahMerah', 2, 50); s.di(sk=.1375); n = 12; P = [(.45, 0), (.42, .09), (.60, .24), (.74, .62), (.65, .93), (.38, 1.16), (.20, 1.38), (.18, 1.52)]; s.putar(P, n, 'TerakotaKendi', uvf=lambda i, j: (3 * i / n, P[j][1] / 1.6))
    s.pipa([(.56, .80, 0), (.72, .95, 0), (.88, 1.13, 0), (1.0, 1.27, 0)], [.16, .10, .070, .058], 7, 'Terakota', tutup=(0, 'p:hitam')); g = lambda q: (lambda a, r, y: r * (1 + q * sin(5 * a)))
    s.putar([(.37, 1.44), (.29, 1.57), (.315, 1.66), (.30, 1.80), (.17, 1.88), (0, 1.89)], 13, 'p:merah', bentuk=g(.07)); s.putar([(.29, 1.55), (.345, 1.59), (.295, 1.63)], 9, 'Tali', uvf=lambda i, j: (j * .5, i * 1.2)); return s

@model('B14')
def KendiInduk():
    s = Model('KendiInduk', 1.2, 50); s.di(sk=.2585); n = 18; P = [(.52, 0), (.48, .10), (.70, .27), (.865, .72), (.80, 1.05), (.56, 1.28), (.29, 1.52), (.255, 1.72), (.32, 1.80), (.26, 1.87)]; s.putar(P, n, 'TerakotaHitam')
    J = lambda y: next(a[0] + (b[0] - a[0]) * (y - a[1]) / (b[1] - a[1]) for a, b in zip(P, P[1:]) if a[1] <= y <= b[1])
    pit = lambda d, r: [(( J(d + .10 * sin(a + 1)) + r) * sin(a), d + .10 * sin(a + 1) + .015 * sin(a * 5), (J(d + .10 * sin(a + 1)) + r) * cos(a)) for a in [tau * i / n for i in range(n)]]
    s.loft([pit(1.00, .005), pit(1.01, .05), pit(1.10, .035), pit(1.16, .055), pit(1.265, .035), pit(1.275, 0)], 'KafanNoda'); s.loft([pit(1.10, .03), pit(1.13, .10), pit(1.16, .04)], 'Tali', uvf=lambda i, j: (j * .5, i * 1.6))
    s.putar([(.25, 1.80), (.285, 1.89), (.22, 2.0), (0, 2.03)], 12, 'Kafan', bentuk=lambda a, r, y: r * (1 + .08 * sin(4 * a))); a = lambda u: .15 + (u - .5) * 1.25
    s.lembar(lambda u, v: ((J(.16 + .80 * v) + .012) * sin(a(u)), .16 + .80 * v, (J(.16 + .80 * v) + .012) * cos(a(u))), 5, 5, 'Gambar', uv=lambda u, v: Model.sel(7, u, v)); return s

@model('B15')
def KainKafan():   # pangkal di atas, tersampir di dahan
    s = Model('KainKafan', 1, 60); r = s.r; B_ = [r.uniform(-.06, .05) + .07 * (i % 2) for i in range(10)]
    def dpn(u, v): y = -.86 * v + (B_[round(u * 9)] if v == 1 else 0); w = .2 * (1 - .10 * sin(v * 5) - .06 * v); f = .020 * sin(u * 13 + v * 2) * (.35 + v); return (w * (2 * u - 1), y, .045 + f)
    s.lembar(dpn, 9, 6, 'KafanNoda', True, lubang={(5, 4), (6, 4)}); s.lembar(lambda u, v: (.2 * (2 * u - 1), .045 * sin(pi * v), .045 - .09 * v + .03 * sin(u * 13) * .25 * (1 - v)), 4, 3, 'KafanNoda')
    s.lembar(lambda u, v: (.195 * (2 * u - 1), -(.40 + .05 * (round(u * 4) % 2)) * v, -.045 - .012 * sin(u * 13) * v), 4, 2, 'KafanNoda'); return s

@model('B16')
def LingkaranGaram():
    s = Model('LingkaranGaram', 1, 60); n = 34; r = s.r; W = [r.uniform(.035, .062) for _ in range(n)]; g = lambda k, y: [((.825 + k * W[i]) * sin(tau * i / n), y * W[i] / .05, (1.265 + k * W[i]) * cos(tau * i / n)) for i in range(n)]
    s.loft([g(1, 0), g(.15, .030), g(-1, 0)], 'Garam')
    for i in range(46): a = r.uniform(0, tau); k = r.choice((-1, 1)) * r.uniform(.05, .13); x, z, q = (.825 + k) * sin(a), (1.265 + k) * cos(a), r.uniform(.006, .013); b = r.uniform(0, tau); s.datar([s.p((x + q * sin(b + c), .002, z + q * cos(b + c))) for c in (0, 2.1, 4.2)], 'Garam')
    for i in range(13): a = tau * i / 13 + .2; T = s.T; s.T = Matrix.Translation(V((.93 * sin(a), .008, 1.37 * cos(a)))) @ Matrix.Rotation(i * 1.9, 4, 'Y'); s.muka([s.p(q) for q in ((0, 0, .055), (.024, .010, 0), (0, 0, -.055), (-.024, .010, 0))], 'DaunKamboja', [(.5, 0), (1, .5), (.5, 1), (0, .5)]); s.T = T
    return s

@model('B17')
def TanahKuburAbu():
    s = Model('TanahKuburAbu', .8, 60); s.di(sk=.45); i0 = len(s.v); s.putar([(1.02, -.015), (.80, .06), (.52, .16), (.24, .22), (0, .235)], 14, 'Tanah', bentuk=lambda a, r, y: r * (1 + .10 * sin(3 * a + 1) + .06 * sin(5 * a))); s.goyang(i0, .022, 9, batas=lambda q: min(1, max(0, q.y * 40)))
    for i in range(8): a = i * 2.4; b = .35 + .07 * i; s.bongkah((b * sin(a), .235 - .20 * b ** 1.3, b * cos(a)), .055 + .012 * (i % 3), 'Batu', 7, .7)
    for i in range(4):
        a = i * 1.7 + .6
        for k in range(2): b = a + 1.57 * k; s.kartu((.90 * sin(a), .19, .86 * cos(a)), (.40 * cos(b), 0, .40 * sin(b)), (0, .42, 0), 3, (.90 * sin(a), -.6, .86 * cos(a)))
    return s
