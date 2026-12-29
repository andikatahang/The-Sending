# Tas Raka, rancangan A: ransel kanvas hijau lumut, tutup atas, dua tali kulit bergesper.
exec(open('D:/The Sending/docs/aset/blender/alat.py', encoding='utf8').read())
sc = adegan('TasRaka')

def jahit(b, w, benang, u=.72, leb=.1):
    s = b.f('MULTIPLY', b.ramp(b.f('ABSOLUTE', b.f('SUBTRACT', b.f('ABSOLUTE', b.u), u)), leb, leb * .5), b.ramp(b.f('SINE', b.f('MULTIPLY', b.v, 780)), -.5, -.1))
    return b.mix(s, w, benang), s
def kanvas(nama, c, pudar, benang=(.42, .40, .27)):
    b = Bahan(nama); k = b.noise(24, 6); k2 = b.noise(7, 3); ao = b.ao(.045)
    w = b.mix(b.ramp(k, .3, .7), tuple(x * .72 for x in c), tuple(x * 1.2 for x in c)); w = b.mix(b.ramp(k2, .5, .72, 0, .55), w, pudar)
    w = b.mix(b.f('MULTIPLY', b.ramp(b.z, .11, .0), b.ramp(b.noise(16, 5), .35, .65)), w, (.075, .055, .032))   # tanah di bagian bawah
    w = b.mix(b.ramp(ao, .35, .95, .8, 0), w, (.03, .03, .017)); w, s = jahit(b, w, benang)
    wv = b.f('MULTIPLY', b.f('ADD', b.f('SINE', b.f('MULTIPLY', b.f('ADD', b.x, b.y), 1500)), b.f('SINE', b.f('MULTIPLY', b.f('SUBTRACT', b.z, b.y), 1500))), .045)
    h = b.f('ADD', b.f('ADD', b.f('MULTIPLY', b.noise(30, 5, (1, 1, .55)), 1.6), wv), b.f('MULTIPLY', s, .5))
    return b.selesai(w, .93, 0.0, h, .75, .0035)
KAIN = kanvas('Kain', (.20, .20, .10), (.36, .35, .20)); GELAP = kanvas('KainGelap', (.115, .108, .055), (.20, .19, .11))
b = Bahan('Kulit'); k = b.noise(45, 6); w = b.mix(b.ramp(k, .3, .72), (.075, .032, .013), (.24, .11, .045)); w = b.mix(b.ramp(b.f('ABSOLUTE', b.u), .86, 1, 0, .6), w, (.34, .19, .09)); w, s = jahit(b, w, (.45, .36, .22), .66, .13)
lub = b.f('MULTIPLY', b.f('MULTIPLY', b.ramp(b.f('ABSOLUTE', b.u), .24, .12), b.ramp(b.f('COSINE', b.f('MULTIPLY', b.v, 2 * math.pi / .014)), .45, .75)), b.ramp(b.v, .062, .058))
w = b.mix(b.ramp(b.ao(.02), .4, .9, .7, 0), b.mix(lub, w, (.008, .005, .003)), (.02, .01, .005)); KULIT = b.selesai(w, .55, 0.0, b.f('SUBTRACT', b.f('ADD', b.noise(110, 4), b.f('MULTIPLY', s, .4)), lub), .5, .0015)
b = Bahan('Gesper'); k = b.noise(70, 5); r = b.ramp(k, .52, .66); GESPER = b.selesai(b.mix(r, (.42, .36, .24), (.13, .065, .03)), b.ramp(k, .4, .7, .32, .8), b.f('SUBTRACT', 1, r), k, .3, .001)

def kantong(nama, c, h, r, mat, baris, nx, nz, cembung=.0, dasar=True, lebar_y=None, amp=.004, f=11):
    """Badan kain: cincin persegi membulat dari bawah ke atas dengan tepi atas dan bawah membulat."""
    R = []; q = [(-h[1] + r * (1 - math.cos(a)), r * (1 - math.sin(a))) for a in (0, .5, 1.05)] if dasar else []
    q += [(-h[1] + (r if dasar else 0) + (2 * h[1] - r * (2 if dasar else 1)) * i / baris, 0) for i in range(baris + 1)]
    q += [(h[1] - r * (1 - math.sin(a)), r * (1 - math.cos(a))) for a in (.5, 1.05, 1.5)]
    for y, ins in q:
        g = lebar_y(y) if lebar_y else (1, 1); pf = 1 + cembung * math.cos(min(1, abs(y / h[1])) * math.pi / 2)
        R.append([(c[0] + x, c[1] + y, c[2] + z) for x, z in persegi((h[0] - ins) * g[0], (h[2] - ins) * g[1] * pf, max(r - ins * .6, .008), nx, nz)])
    for s, dy in ((.62, .004), (.25, .006)):
        a = R[-1] if s == .62 else akhir; akhir = R[-1] if s == .62 else akhir; m = np.mean(akhir, axis=0)
        R.append([(m[0] + (p[0] - m[0]) * s, c[1] + h[1] + dy, m[2] + (p[2] - m[2]) * s) for p in akhir])
    o = loft(nama, R, mat, True, dasar, None, 80); kerut(o, amp, f, (1, 1, .6)); return o

badan = kantong('Badan', (0, .176, -.01), (.165, .174, .075), .05, KAIN, 9, 8, 4, .05, True, lambda y: (1 / (1 + .3 * max(y, 0)), 1 / (1 + .5 * max(y, 0))), .0055)
saku = kantong('SakuDepan', (0, .115, .07), (.12, .085, .040), .028, KAIN, 5, 8, 2, .10)
samping = [kantong('SakuSamping', (sx * .168, .097, -.005), (.028, .077, .052), .022, KAIN, 4, 2, 4, .08) for sx in (-1, 1)]

# tutup atas: tepi bawah bergelombang, bibir dilipat ke dalam
def tepi(x): return .245 + .012 * math.cos(x * 18)
hx, hz, cz = .170, .097, -.001; R = []; U = []; NX, NZ = 10, 5
for y, ins, t in ((.262, .010, 0), (None, .004, 0), (None, 0, .004), (None, 0, .012), (None, 0, .03), (None, 0, .06), (None, .001, .085), (None, .004, .105), (None, .013, .124), (None, .030, .137)):
    P = persegi(hx - ins, hz - ins, .045 - ins * .5, NX, NZ, 4); r = []
    for x, z in P:
        yy = y if y else tepi(x) + t; f = 1 - .35 * max(0, yy - .3)
        r.append((x * f, yy, cz + z * f)); U.append((max(0, 1 - max(t, 0) / .03), math.atan2(z, x) * .13))
    R.append(r)
for s, dy in ((.6, .008), (.25, .012)):
    a = R[9]; m = np.mean(a, axis=0); R.append([(m[0] + (p[0] - m[0]) * s, m[1] + dy, m[2] + (p[2] - m[2]) * s) for p in a]); U += [(0, 0)] * len(a)
tutup = loft('Tutup', R, KAIN, True, False, U, 80); kerut(tutup, .0055, 10, (1, 1, .7))
pipa('KelimTutup', [(p[0], p[1] + .001, p[2]) for p in R[1]][::1], .0032, GELAP, 5, True)

# tutup saku depan
psaku = kantong('TutupSaku', (0, .172, .100), (.127, .026, .017), .010, GELAP, 2, 8, 1, 0, True, None, .0022)

def bvh(obs):
    V, F = [], []
    for o in obs: n = len(V); V += [v.co.copy() for v in o.data.vertices]; F += [[i + n for i in p.vertices] for p in o.data.polygons]
    return BVHTree.FromPolygons(V, F)
T = bvh([badan, saku, tutup, psaku])
def muka(x, y):   # z permukaan terdepan
    z = [h[0] for dx in (-.011, 0, .011) if (h := T.ray_cast(B((x + dx, y, 1)), B((0, 0, -1))))[0]]
    return max(-p.y for p in z) if z else 0
for sx in (-1, 1):
    x = sx * .075; ys = [.072 + .0105 * i for i in range(28)]; ys = [y for y in ys if y < .362]; zs = [muka(x, y) for y in ys]
    zs = [max(z, (zs[max(i - 1, 0)] + zs[min(i + 1, len(zs) - 1)]) / 2, (zs[max(i - 2, 0)] + zs[min(i + 2, len(zs) - 1)]) / 2) for i, z in enumerate(zs)]
    pita('TaliKulit', [(x, y, z + .0028) for y, z in zip(ys, zs)], .0125, .0045, KULIT)
    gz = max(z for y, z in zip(ys, zs) if .145 < y < .185) + .0055; gy = .165
    pipa('Gesper', [(x + a, gy + c, gz) for a, c in persegi(.0185, .0155, .005, 1, 1, 2)], .0027, GESPER, 6, True)
    pipa('Lidah', [(x, gy + .0155, gz + .002), (x, gy, gz + .0035), (x, gy - .0165, gz + .002)], .0016, GESPER, 5)
    pita('Simpai', [(x - .0155, gy - .030, gz - .006), (x - .0145, gy - .030, gz - .0012), (x + .0145, gy - .030, gz - .0012), (x + .0155, gy - .030, gz - .006)], .0045, .003, KULIT, (0, 1, 0))
    # tali bahu: bantalan lebar di atas, webbing sempit di bawah dengan pengatur
    n = 22; A = [math.radians(100 + 160 * i / (n - 1)) for i in range(n)]
    P = [(sx * (.066 + .022 * i / (n - 1)), .178 + .160 * math.sin(a), -.082 + .060 * math.cos(a) * (1.0 if i < 15 else .92)) for i, a in enumerate(A)]
    lw = [.026 if i < 14 else (.021 if i == 14 else .0125) for i in range(n)]; tb = [.012 if i < 14 else (.009 if i == 14 else .0035) for i in range(n)]
    c = P[16]; P = [(P[0][0], .336, -.070)] + P + [(P[-1][0], .030, -.055)]   # kedua ujung masuk ke badan tas
    pita('TaliBahu', P, [lw[0]] + lw + [lw[-1]], [tb[0]] + tb + [tb[-1]], GELAP)
    pipa('Pengatur', [(c[0] + a, c[1] + e, c[2] - .003) for a, e in persegi(.0165, .009, .003, 1, 1, 1)], .0024, GESPER, 5, True)
pipa('Pegangan', [(.040 * math.cos(a), .372 + .040 * math.sin(a), -.040) for a in (math.pi * i / 10 for i in range(11))], .0075, GELAP, 8, False, .7)
# panel punggung
panel = pita('Punggung', [(0, .03 + .205 * i / 8, -.090 + .003 * (i / 8) ** 2) for i in range(9)], .115, .008, GELAP)
for d in panel.data.uv_layers['uvm'].data: d.uv = (0, 0)   # tanpa jahitan: polanya mengikuti lebar pita, di panel selebar ini jadi garis besar
bagian = len(sc.objects)
o = panggang('TasRaka', 1024); ekspor(o); studio()
result = dict(info(o), bagian=bagian)
