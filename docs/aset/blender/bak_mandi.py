# Bak mandi, rancangan B: semen acian tua berongga berisi air, bagian dalam dicat biru kusam, gayung, keran, lubang kuras.
# Titik pangkal di lantai, tengah bak. Dinding ruangan di x = -0,5 dan z = -0,5 (di Unity: +x dan -z, sama dengan sudut kamar mandi).
exec(open('D:/The Sending/docs/aset/blender/alat.py', encoding='utf8').read())
sc = adegan('BakMandi')

b = Bahan('Semen'); k = b.noise(16, 8); k2 = b.noise(4.5, 4); hal = b.noise(70, 5); ao = b.ao(.06)
dalam = b.f('MULTIPLY', b.f('MULTIPLY', b.ramp(b.f('ABSOLUTE', b.x), .432, .418), b.ramp(b.f('ABSOLUTE', b.y), .432, .418)), b.ramp(b.f('ADD', b.z, b.f('MULTIPLY', k, .05)), .815, .795))
w = b.mix(b.ramp(k, .3, .7), (.135, .128, .112), (.36, .345, .31)); w = b.mix(b.ramp(k2, .45, .7, 0, .55), w, (.19, .175, .145))
cat_ = b.mix(b.ramp(k, .3, .7), (.075, .16, .20), (.17, .31, .36)); lepas = b.ramp(b.f('ADD', k2, b.f('MULTIPLY', k, .5)), .80, .86)   # cat biru mengelupas
w = b.mix(dalam, w, b.mix(lepas, cat_, (.25, .24, .21)))
garis = b.f('MULTIPLY', b.ramp(b.f('ABSOLUTE', b.f('SUBTRACT', b.z, b.f('ADD', .690, b.f('MULTIPLY', k2, .02)))), .030, .004), dalam); w = b.mix(b.f('MULTIPLY', garis, .7), w, (.055, .065, .035))   # garis air
rembes = b.f('MULTIPLY', b.ramp(b.noise(9, 4, (3.2, 3.2, .25)), .52, .68), b.ramp(b.z, .12, .80)); w = b.mix(b.f('MULTIPLY', rembes, .6), w, (.05, .048, .038))
lumut = b.ramp(b.f('ADD', b.noise(7, 7), b.f('ADD', b.ramp(b.z, .26, .0, 0, .30), b.ramp(b.z, .70, .80, 0, .10))), .58, .80); w = b.mix(b.f('MULTIPLY', lumut, .8), w, b.mix(k, (.022, .032, .010), (.10, .125, .045)))
vr = b.n('ShaderNodeTexVoronoi', feature='DISTANCE_TO_EDGE'); vm = b.n('ShaderNodeVectorMath', operation='ADD'); nn = b.n('ShaderNodeTexNoise'); nn.inputs['Scale'].default_value = 5; b.set(nn.inputs['Vector'], b.co)
sc_ = b.n('ShaderNodeVectorMath', operation='SCALE'); sc_.inputs['Scale'].default_value = .35; b.set(sc_.inputs[0], nn.outputs[1]); b.set(vm.inputs[0], b.co); b.set(vm.inputs[1], sc_.outputs[0]); b.set(vr.inputs['Vector'], vm.outputs[0]); vr.inputs['Scale'].default_value = 2.2
retak = b.f('MULTIPLY', b.ramp(vr.outputs[0], .010, .002), b.ramp(b.noise(3.1, 2), .52, .60)); w = b.mix(b.f('MULTIPLY', retak, .85), w, (.02, .018, .014))
w = b.mix(b.ramp(ao, .3, .95, .6, 0), w, (.025, .024, .018))
h = b.f('SUBTRACT', b.f('ADD', b.f('MULTIPLY', k, 1.5), b.f('MULTIPLY', hal, .5)), b.f('MULTIPLY', retak, 1.2))
SEMEN = b.selesai(w, b.ramp(b.z, .0, .8, .93, .80), 0.0, h, .8, .006)

b = Bahan('Air'); k = b.noise(6, 3); tep = b.f('MAXIMUM', b.f('ABSOLUTE', b.x), b.f('ABSOLUTE', b.y))
w = b.mix(b.ramp(tep, .30, .40), (.030, .095, .105), (.070, .165, .175)); w = b.mix(b.ramp(k, .45, .75, 0, .35), w, (.05, .11, .085)); w = b.mix(b.f('MULTIPLY', b.ramp(tep, .375, .398), b.ramp(b.noise(30, 5), .45, .6)), w, (.07, .085, .045))
AIR = b.selesai(w, .06, 0.0, b.f('ADD', b.noise(13, 2), b.f('MULTIPLY', b.noise(34, 2), .25)), .22, .003)

b = Bahan('Plastik'); k = b.noise(60, 6, (1, 1, .25)); w = b.mix(b.ramp(k, .35, .7), (.035, .15, .27), (.075, .25, .39)); w = b.mix(b.ramp(b.ao(.03), .3, .9, .6, 0), w, (.015, .05, .08)); PLASTIK = b.selesai(w, b.ramp(k, .3, .7, .35, .6), 0.0, k, .25, .0008)
b = Bahan('Kuningan'); k = b.noise(55, 5); r = b.ramp(k, .5, .66); w = b.mix(r, (.44, .30, .12), (.10, .13, .085)); w = b.mix(b.ramp(b.ao(.02), .4, .9, .7, 0), w, (.04, .03, .015)); KUNINGAN = b.selesai(w, b.ramp(k, .4, .7, .35, .8), b.f('SUBTRACT', 1, r), k, .3, .001)

# badan: cincin persegi dari lantai, ke bibir, turun ke dalam rongga
N = 12; cin = [(.495, .030, y) for y in (0, .03, .10, .18, .27, .36, .45, .54, .63, .71, .765)] + [(.4925, .030, .781), (.484, .030, .793), (.470, .030, .799)]
cin += [(.448, .035, .801), (.425, .042, .799), (.411, .046, .793), (.403, .048, .781), (.400, .050, .765)] + [(.400, .050, y) for y in (.73, .69, .64)]   # di bawah permukaan air (0,685) tidak terlihat, jadi tidak dibuat
R = [[(x, y, z) for x, z in persegi(h, h, r, N, N, 4)] for h, r, y in cin]
bak = loft('Badan', R, SEMEN, False, False, None, 60)
kerut(bak, .0060, 3.2, batas=lambda c: min(1, c.z / .1)); kerut(bak, .0022, 14, batas=lambda c: min(1, c.z / .05))
gompal = [((.47, .80, .30), .050, .017), ((-.12, .80, .492), .042, .013), ((.492, .60, .488), .055, .016), ((.45, .802, -.30), .040, .011), ((.49, .02, .49), .06, .016)]   # sudut dan bibir yang gompal
for v in bak.data.vertices:
    for c, r, d in gompal:
        j = (v.co - B(c)).length
        if j < r: v.co += (B((0, .45, 0)) - v.co).normalized() * d * (1 - j / r) ** .7
    if v.co.z < 0: v.co.z = 0

G = 10; gx = [-.404 + .808 * i / G for i in range(G + 1)]
jala('Air', [(x, .685, z) for z in gx for x in gx], [(j * (G + 1) + i, j * (G + 1) + i + 1, (j + 1) * (G + 1) + i + 1, (j + 1) * (G + 1) + i) for j in range(G) for i in range(G)], AIR)

# gayung di bibir depan
c = (.25, .8035, .447); pr = [(.0, .004), (.050, 0), (.0545, .003), (.0575, .035), (.0610, .075), (.0635, .100), (.0668, .1015), (.0668, .1045), (.0625, .1050), (.0605, .100), (.0580, .075), (.0545, .035), (.0515, .008)]
loft('Gayung', [lingkar(c, max(r, .001), y, 24) for r, y in pr[1:]] + [lingkar(c, .02, .007, 24)], PLASTIK, True, True)
d = Vector((-.24, 0, -.03)).normalized(); s = Vector((-d.z, 0, d.x)); O = Vector(c)
def gg(t, y): return tuple(O + d * t + Vector((0, y, 0)))
P = [gg(.060, .088), gg(.080, .094), (gg(.11, .100)), gg(.15, .107), gg(.19, .113), gg(.225, .117)]; pita('Gagang', P, [.013, .0115, .010, .0105, .012, .0125], [.012, .010, .009, .009, .009, .008], PLASTIK, tuple(s))
pita('RusukGagang', [gg(.060, .060), gg(.075, .076), gg(.095, .092)], [.004] * 3, [.004] * 3, PLASTIK, tuple(s))
q = O + d * .236 + Vector((0, .1185, 0)); u = Vector((0, 1, 0)).cross(s).normalized()
pipa('LubangGantung', [tuple(q + d * .010 * math.cos(a) + s * .010 * math.sin(a)) for a in (2 * math.pi * i / 12 for i in range(12))], .0042, PLASTIK, 6, True)

# keran dari dinding x = -0,5
kx, ky, kz = -.5, 1.02, -.05
def K(x, y, z=0): return (kx + x, ky + y, kz + z)
def lx(x, r, n=16): return [K(x, r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n)) for i in range(n)]
loft('Keran', [lx(x, r) for x, r in ((-.03, .013), (-.002, .013), (-.002, .027), (.005, .027), (.008, .022), (.010, .0125), (.055, .0125), (.058, .0175), (.064, .0185), (.094, .0185), (.100, .0165), (.103, .012), (.118, .012))], KUNINGAN, True, True)
pipa('Cucuk', [K(.112, 0), K(.130, -.003), K(.142, -.013), K(.147, -.028), K(.148, -.050)], [.0118, .0118, .0112, .0105, .0105], KUNINGAN, 14)
pipa('BibirCucuk', [K(.148, -.044), K(.148, -.055)], .0135, KUNINGAN, 14); pipa('Leher', [K(.079, .012), K(.079, .030), K(.079, .031), K(.079, .046)], [.012, .012, .0075, .0075], KUNINGAN, 12)
pipa('Engkol', [K(.079, .048, z) for z in (-.036, -.030, -.012, 0, .012, .030, .036)], [.004, .0075, .0055, .009, .0055, .0075, .004], KUNINGAN, 10)

# lubang kuras bersumbat di sisi depan bawah
def lz(z, r, n=16): return [(.25 + r * math.cos(2 * math.pi * i / n), .075 + r * math.sin(2 * math.pi * i / n), .49 + z) for i in range(n)]
loft('Kuras', [lz(z, r) for z, r in ((-.02, .027), (.010, .027), (.014, .024), (.014, .018), (.030, .0175), (.034, .0205), (.043, .0205), (.046, .017))], KUNINGAN, True, False)
bagian = len(sc.objects)
o = panggang('BakMandi', 1024); ekspor(o); studio((.1, .1), (.19, .185, .18), True)
result = dict(info(o), bagian=bagian)
