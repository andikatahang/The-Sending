# Pembuat model low-poly untuk desain ulang (dipakai model_a.py .. model_e.py). Bentuk dari titik dan segitiga, tekstur bersama dari tekstur/.
# Ruang rancangan: x kanan, y atas, z depan (meter), sama dengan alat.py. Di Unity: (-x, y, z). Titik pangkal = titik pangkal prefab lama.
import bpy, bmesh, math, os, random
import numpy as np
from mathutils import Vector as V, Matrix, noise
DIR = 'D:/The Sending/docs/aset/blender/'; TEK = DIR + 'tekstur/'
pi, tau = math.pi, math.tau; sin, cos = math.sin, math.cos
def B(p): return V((p[0], -p[2], p[1]))
# ukuran satu ulangan tekstur (meter), kasar, logam
BAHAN = dict(Kayu=(.6, .75, 0), KayuTua=(.6, .9, 0), KayuGelap=(.6, .7, 0), Hangus=(.7, .95, 0), Bambu=(.42, .55, 0), BambuHijau=(.42, .5, 0), BambuTua=(.42, .7, 0), BambuKuning=(.42, .5, 0), Terakota=(.5, .85, 0), TerakotaHitam=(.5, .4, 0), TerakotaAnglo=(.6, .95, 0), TerakotaKendi=(.5, .85, 0), TerakotaJelaga=(.5, .95, 0),
  Tanah=(1, 1, 0), TanahMerah=(1, 1, 0), TanahPasir=(1, 1, 0), TanahHitam=(1, 1, 0), Semen=(1.4, .9, 0), Batu=(.7, .95, 0), Plester=(1.6, .9, 0), PlesterBata=(1.6, .9, 0), Ubin=(.8, .35, 0), Genteng=(1, .85, 0),
  Kafan=(.6, .95, 0), KafanNoda=(.6, .95, 0), KainHitam=(.4, .55, 0), Lurik=(.55, .95, 0), Goni=(.5, 1, 0), Jaket=(.16, .9, 0), Gedek=(1, .9, 0), GedekHangus=(1, 1, 0), Rotan=(.24, .8, 0), Karat=(.4, .75, .5), Seng=(.4, .4, .8), Kuningan=(.2, .35, .9),
  Email=(.35, .25, 0), Keramik=(.4, .15, 0), Kertas=(.4, .9, 0), TepiKertas=(.08, .9, 0), Kardus=(.4, .95, 0), KulitBuku=(.3, .55, 0), KulitTangan=(.1, .6, 0), Tali=(.05, .95, 0), Ijuk=(.25, .8, 0), Rumbia=(1, .95, 0), Rambut=(.12, .4, 0), Jerami=(.4, .9, 0),
  BuluAnjing=(.35, .8, 0), BuluHitam=(.25, .4, 0), Garam=(.12, .7, 0), Abu=(.25, 1, 0), Arang=(.16, .9, 0), Bara=(.16, .9, 0), Nasi=(.09, .7, 0), Mi=(.07, .35, 0), DaunPisang=(.4, .5, 0), LidahMertua=(.4, .45, 0), DaunKamboja=(.3, .45, 0), Rumput=(1, .9, 0),
  Air=(3, .06, 0), CangkangHitam=(.12, .3, 0), Polos=(1, .62, 0), Gambar=(1, .75, 0), Kartu=(1, .75, 0), Kaca=(1, .05, 0))
PALET = 'putih kuningtelur teh jeruk apel pisang merah hitam lilin telur kelopak kuningbunga kopi besi bata gading dagingayam darah jahe emas biru hijau cokelat abu paruh jengger mata kuku plastik kabel krem tembaga'.split()

def bahan(n):
    m = bpy.data.materials.get('DU_' + n)
    if m: return m
    uk, kasar, logam = BAHAN[n]; m = bpy.data.materials.new('DU_' + n); m.use_nodes = True; t = m.node_tree; p = next(x for x in t.nodes if x.type == 'BSDF_PRINCIPLED'); p.inputs['Roughness'].default_value = kasar; p.inputs['Metallic'].default_value = logam
    def tx(f, data=False):
        i = bpy.data.images.load(TEK + f, check_existing=True); i.colorspace_settings.name = 'Non-Color' if data else 'sRGB'; x = t.nodes.new('ShaderNodeTexImage'); x.image = i; return x
    m.use_backface_culling = n not in ('Kartu', 'Kaca')
    if n == 'Kaca': m.surface_render_method = 'BLENDED'; p.inputs['Base Color'].default_value = (.75, .85, .83, 1); p.inputs['Alpha'].default_value = .16; return m
    w = tx(n + '_warna.png'); t.links.new(w.outputs[0], p.inputs['Base Color'])
    if n == 'Kartu': t.links.new(w.outputs[1], p.inputs['Alpha'])
    if n == 'Bara': t.links.new(w.outputs[0], p.inputs['Emission Color']); p.inputs['Emission Strength'].default_value = .9
    if os.path.exists(TEK + n + '_normal.png'): b = t.nodes.new('ShaderNodeNormalMap'); t.links.new(tx(n + '_normal.png', True).outputs[0], b.inputs[1]); t.links.new(b.outputs[0], p.inputs['Normal'])
    return m

def persegi(hx, hz, r, k=1):
    """persegi bersudut tumpul di bidang xz, urut berlawanan jarum jam dilihat dari atas"""
    P = []
    for sx, sz, a0 in ((1, 1, 0), (1, -1, 90), (-1, -1, 180), (-1, 1, 270)):
        for i in range(k + 1): a = math.radians(a0 + 90 * i / k); P.append((sx * (hx - r) + r * sin(a), sz * (hz - r) + r * cos(a)))
    return P

class Model:
    def __init__(s, nama, sk=1.0, sudut=40):
        s.nama, s.sk, s.sudut = nama, sk, sudut; s.v, s.f, s.m, s.uv, s.N, s.w = [], [], [], [], {}, {}; s.T = Matrix(); s.r = random.Random(nama); s.geser = (0, 0)
    # ---- letak ----
    def di(s, pos=(0, 0, 0), rot=(0, 0, 0), sk=1):
        """atur letak bentuk berikutnya: rot derajat, urutan z lalu x lalu y"""
        a, b, c = (math.radians(q) for q in rot); s.T = Matrix.Translation(V(pos)) @ Matrix.Rotation(b, 4, 'Y') @ Matrix.Rotation(a, 4, 'X') @ Matrix.Rotation(c, 4, 'Z') @ Matrix.Scale(sk, 4); return s
    def p(s, q): s.v.append(s.T @ V(q)); return len(s.v) - 1
    def uk(s, mat): return BAHAN[mat][0] * s.sk
    def muka(s, idx, mat, uv):
        if mat[:2] == 'p:':   # warna polos: satu sel palet
            k = PALET.index(mat[2:]); r, q = divmod(k, 8); f = lambda a: .5 + .36 * sin(a * 9); uv = [((q + f(a)) / 8, (r + f(b)) / 4) for a, b in uv]; mat = 'Polos'
        s.f.append(tuple(idx)); s.m.append(mat); s.uv.append(uv)
    def acak(s): s.geser = (s.r.random(), s.r.random())
    # ---- bentuk dasar ----
    def datar(s, idx, mat, serat=None):
        """uv proyeksi bidang dari titik yang sudah ada; serat = arah memanjang tekstur"""
        P = [s.v[i] for i in idx]; n = V((0, 0, 0))
        for i in range(len(P)): n += P[i].cross(P[(i + 1) % len(P)])
        n.normalize(); a = V(serat) if serat else (V((0, 1, 0)) if abs(n.y) < .8 else V((0, 0, 1))); a = a - n * a.dot(n)
        if a.length < .1: a = V((0, 0, 1)) - n * n.z if abs(n.z) < .8 else V((1, 0, 0)) - n * n.x
        a.normalize(); b = a.cross(n); k = s.uk(mat if mat[:2] != 'p:' else 'Polos') * s.T.median_scale; g = s.geser; s.muka(idx, mat, [(q.dot(b) / k + g[0], q.dot(a) / k + g[1]) for q in P])
    def loft(s, rings, mat, tutup=(0, 0), uvf=None, matt=None, putar=0):
        """rings: daftar cincin (jumlah titik sama, atau 1 titik untuk ujung lancip). mat boleh daftar per ruas."""
        n = max(len(r) for r in rings); I = [[s.p(q) for q in r] for r in rings]; L = [0]; mats = mat if isinstance(mat, list) else [mat] * (len(rings) - 1); mats = mats + [mats[-1]] * len(rings)
        c = [sum((V(q) for q in r), V((0, 0, 0))) / len(r) for r in rings]; far = lambda j: max(((V(q) - c[j]).length for q in rings[j]))
        for j in range(1, len(rings)): L.append(L[-1] + math.hypot((c[j] - c[j - 1]).length, far(j) - far(j - 1)))
        kel = max(sum((V(r[i]) - V(r[(i + 1) % n])).length for i in range(n)) for r in rings if len(r) == n); s.acak()
        for j in range(len(rings) - 1):
            m = mats[j]; k = s.uk(m if m[:2] != 'p:' else 'Polos'); U = max(1, round(kel / k)); g = s.geser
            q = uvf or (lambda i, jj: (U * i / n + g[0], L[jj] / k + g[1]))
            for i in range(n):
                e = (i + 1) % n; a, b = I[j], I[j + 1]
                if len(a) == 1: s.muka((a[0], b[e], b[i]), m, [q(i + .5, j), q(i + 1, j + 1), q(i, j + 1)])
                elif len(b) == 1: s.muka((a[i], a[e], b[0]), m, [q(i, j), q(i + 1, j), q(i + .5, j + 1)])
                else: s.muka((a[i], a[e], b[e], b[i]), m, [q(i, j), q(i + 1, j), q(i + 1, j + 1), q(i, j + 1)])
        for t, r, m in ((tutup[0], I[0][::-1], mats[0]), (tutup[1], I[-1], mats[len(rings) - 2])):
            if t: s.datar([s.p2(i) for i in r], t if isinstance(t, str) else m)
        return I
    def p2(s, i): s.v.append(s.v[i].copy()); s.w[len(s.v) - 1] = s.w.get(i); return len(s.v) - 1
    def putar(s, prof, n, mat, tutup=(0, 0), bentuk=None, uvf=None, elips=(1, 1), fase=0):
        """benda putar: prof = [(r, y)], dari bawah luar ke atas"""
        R = []
        for r, y in prof:
            if r < 1e-6: R.append([(0, y, 0)]); continue
            ring = []
            for i in range(n): a = tau * i / n + fase; q = bentuk(a, r, y) if bentuk else r; ring.append((q * sin(a) * elips[0], y, q * cos(a) * elips[1]))
            R.append(ring)
        return s.loft(R, mat, tutup, uvf)
    def pipa(s, path, r, n, mat, loop=False, tutup=(1, 1), sisi=None, fase=0):
        """pipa mengikuti titik; r angka, daftar, atau daftar (rx, ry); sisi = arah samping tetap"""
        P = [V(q) for q in path]; k = len(P); R = []; prev = None
        for i, q in enumerate(P):
            t = (P[(i + 1) % k] - P[i - 1]) if loop else (P[min(i + 1, k - 1)] - P[max(i - 1, 0)]); t.normalize()
            if sisi: a = V(sisi); a = (a - t * a.dot(t)).normalized()
            else: a = prev if prev else t.orthogonal(); a = (a - t * a.dot(t)).normalized(); prev = a
            b = t.cross(a); rr = r[i] if isinstance(r, list) else r; rx, ry = rr if isinstance(rr, tuple) else (rr, rr)
            R.append([tuple(q)] if rx < 1e-6 else [tuple(q + a * cos(tau * j / n + fase) * rx + b * sin(tau * j / n + fase) * ry) for j in range(n)])
        if loop: R.append(R[0]); tutup = (0, 0)
        return s.loft(R, mat, (tutup[0] and len(R[0]) > 1, tutup[1] and len(R[-1]) > 1))
    def tabung(s, a, b, r, r2, n, mat, tutup=(1, 1), ruas=1):
        a, b = V(a), V(b); return s.pipa([a.lerp(b, i / ruas) for i in range(ruas + 1)], [r + (r2 - r) * i / ruas for i in range(ruas + 1)], n, mat, tutup=tutup)
    def bola(s, c, r, n, k, mat, bawah=1.0, pangkat=1.0):
        """bola/telur; bawah < 1 memotong bagian bawah (0 = setengah bola)"""
        r = r if isinstance(r, tuple) else (r, r, r); a1 = -pi / 2 * bawah; R = []
        f = lambda x: math.copysign(abs(x) ** pangkat, x)
        for j in range(k + 1):
            a = a1 + (pi / 2 - a1) * j / k
            if cos(a) < 1e-4: R.append([(c[0], c[1] + r[1] * sin(a), c[2])])
            else: R.append([(c[0] + r[0] * f(cos(a)) * f(sin(tau * i / n)), c[1] + r[1] * f(sin(a)), c[2] + r[2] * f(cos(a)) * f(cos(tau * i / n))) for i in range(n)])
        return s.loft(R, mat)
    def kotak(s, c, u, mat, rot=(0, 0, 0), tumpul=0, tanpa='', ujung=None):
        """balok; tanpa = sisi yang dibuang ('x+', 'y-', ...); serat mengikuti sisi terpanjang"""
        T = s.T; s.di0(c, rot); h = [q / 2 for q in u]; ax = max(range(3), key=lambda i: u[i]); sr = [0, 0, 0]; sr[ax] = 1; sr = (s.T.to_3x3() @ V(sr)); s.acak(); b = min(tumpul, *[q * .8 for q in h])
        if b:
            P = [(sx * (h[0] - b * (e != 0)), sy * (h[1] - b * (e != 1)), sz * (h[2] - b * (e != 2))) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1) for e in range(3)]; s.hull(P, mat, sr)
        else:
            for k, (a, sg) in enumerate(((0, 1), (0, -1), (1, 1), (1, -1), (2, 1), (2, -1))):
                if 'xyz'[a] + '-+'[sg > 0] in tanpa: continue
                i, j = (a + 1) % 3, (a + 2) % 3; q = []
                for p1, p2 in ((-1, -1), (1, -1), (1, 1), (-1, 1))[::sg]: o = [0, 0, 0]; o[a] = sg * h[a]; o[i] = p1 * h[i]; o[j] = p2 * h[j]; q.append(s.p(o))
                s.datar(q, ujung if ujung and a == ax else mat, sr)
        s.T = T
    def di0(s, pos, rot):
        a, b, c = (math.radians(q) for q in rot); s.T = s.T @ Matrix.Translation(V(pos)) @ Matrix.Rotation(b, 4, 'Y') @ Matrix.Rotation(a, 4, 'X') @ Matrix.Rotation(c, 4, 'Z')
    def hull(s, P, mat, serat=None):
        bm = bmesh.new(); [bm.verts.new(s.T @ V(q)) for q in P]; r = bmesh.ops.convex_hull(bm, input=bm.verts); bmesh.ops.dissolve_limit(bm, angle_limit=.02, verts=bm.verts, edges=bm.edges); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.verts.index_update()
        T = s.T; s.T = Matrix(); o = {v: s.p(v.co) for v in bm.verts if v.link_faces}; s.T = T
        for f in bm.faces: s.datar([o[v] for v in f.verts], mat, serat)
        bm.free()
    def bongkah(s, c, r, mat, n=8, gepeng=.75):
        """bongkahan tak beraturan (tanah, arang, batu)"""
        s.acak(); u = s.r.uniform; a = u(0, tau); P = [V((x + u(-.45, .45), y + u(-.4, .4), z + u(-.45, .45))) * .62 for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)][:n]
        s.hull([(c[0] + r * (q.x * cos(a) - q.z * sin(a)), c[1] + r * gepeng * q.y, c[2] + r * (q.x * sin(a) + q.z * cos(a))) for q in P], mat)
    def lembar(s, fn, nu, nv, mat, dua=False, uv=None, balik=False, mat2=None, lubang=(), tebal=.0015):
        """lembaran fn(u, v) -> titik, u v 0..1. uv: None = skala meter, atau fungsi (u, v)"""
        for sisi in range(2 if dua else 1):
            I = [[s.p(fn(i / nu, j / nv)) for i in range(nu + 1)] for j in range(nv + 1)]; m = (mat2 or mat) if sisi else mat; k = s.uk(m if m[:2] != 'p:' else 'Polos')
            lu = sum((s.v[I[nv // 2][i + 1]] - s.v[I[nv // 2][i]]).length for i in range(nu)) / k; lv = sum((s.v[I[j + 1][nu // 2]] - s.v[I[j][nu // 2]]).length for j in range(nv)) / k
            q = uv if uv and not (sisi and mat2) else (lambda u, v: (u * lu, v * lv))
            for j in range(nv):
                for i in range(nu):
                    if (i, j) in lubang: continue
                    a = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; a = a[::-1] if (sisi == 1) != balik else a; s.muka([I[y][x] for x, y in a], m, [q(x / nu, y / nv) for x, y in a])
            if sisi:   # sisi belakang digeser tipis supaya tidak berimpit
                g = {(i, j): (s.v[I[j][min(i + 1, nu)]] - s.v[I[j][max(i - 1, 0)]]).cross(s.v[I[min(j + 1, nv)][i]] - s.v[I[max(j - 1, 0)][i]]).normalized() for i in range(nu + 1) for j in range(nv + 1)}
                for (i, j), n in g.items(): s.v[I[j][i]] -= n * tebal * (-1 if balik else 1)
        return I
    def pelat(s, garis, tebal, mat, sumbu='z', bawah=True, serat=None, matsisi=None):
        """potongan papan dari garis tepi 2D (berlawanan jarum jam), tebal ke depan sumbu z / atas sumbu y / kanan sumbu x"""
        f = dict(z=lambda a, b, t: (a, b, t), y=lambda a, b, t: (a, t, -b), x=lambda a, b, t: (t, b, -a))[sumbu]; s.acak(); n = len(garis); t0, t1 = tebal; at = [s.p(f(*q, t1)) for q in garis]; ba = [s.p(f(*q, t0)) for q in garis]; s.datar(at, mat, serat)
        if bawah: s.datar(ba[::-1], mat, serat)
        for i in range(n): e = (i + 1) % n; s.datar([s.p2(ba[i]), s.p2(ba[e]), s.p2(at[e]), s.p2(at[i])], matsisi or mat, serat)
    def gambar(s, q4, sel, sub=(0, 0, 1, 1), atlas='Gambar'):
        """empat sudut (kiri bawah, kanan bawah, kanan atas, kiri atas) diisi satu sel gambar"""
        s.muka([s.p(q) for q in q4], atlas, [s.sel(sel, *a, atlas) for a in ((sub[0], sub[1]), (sub[2], sub[1]), (sub[2], sub[3]), (sub[0], sub[3]))])
    @staticmethod
    def sel(k, u, v, atlas='Gambar'):
        brs = 4 if atlas == 'Gambar' else 2; r, q = divmod(k, 4); e = .004; return ((q + e + u * (1 - 2 * e)) / 4, (brs - 1 - r + e + v * (1 - 2 * e)) / brs)
    def cincin(s, rings, sel, ulang=1, atlas='Gambar'):
        """selimut melingkar yang diisi satu sel gambar, diulang beberapa kali"""
        n = len(rings[0]); k = n // ulang; I = [[s.p(q) for q in r] for r in rings]; m = len(rings) - 1
        for j in range(m):
            for i in range(n): e = (i + 1) % n; u, w = i % k / k, (i % k + 1) / k; s.muka((I[j][i], I[j][e], I[j + 1][e], I[j + 1][i]), atlas, [s.sel(sel, a, b, atlas) for a, b in ((u, j / m), (w, j / m), (w, (j + 1) / m), (u, (j + 1) / m))])
    def kartu(s, c, kanan, atas, sel, pusat=None, bengkok=None):
        """kartu daun dua sisi; pusat = arah normal keluar dari titik ini supaya tajuk tampak bulat"""
        c, a, b = V(c), V(kanan) / 2, V(atas) / 2; k = len(s.v); s.gambar([c - a - b, c + a - b, c + a + b, c - a + b], sel, atlas='Kartu')
        if pusat is not None:
            for i in range(k, k + 4): s.N[i] = (s.v[i] - s.T @ V(pusat)).normalized()
    # ---- ubah bentuk ----
    def goyang(s, i0, amp, f, regang=(1, 1, 1), batas=None):
        for i in range(i0, len(s.v)):
            q = s.v[i]; k = V([q[j] * f * regang[j] for j in range(3)]) + V((3.1, 7.7, 1.3)); a = amp * (batas(q) if batas else 1); s.v[i] = q + V([noise.noise(k), noise.noise(k + V((9, 0, 0))), noise.noise(k + V((0, 9, 0)))]) * a
    def ubah(s, i0, fn):
        for i in range(i0, len(s.v)): s.v[i] = V(fn(s.v[i]))
    # ---- hasil ----
    def jumlah(s): return sum(len(f) - 2 for f in s.f)
    def jadi(s, koleksi=None):
        me = bpy.data.meshes.new(s.nama); me.from_pydata([B(q) for q in s.v], [], s.f); nm = sorted(set(s.m)); [me.materials.append(bahan(n)) for n in nm]; l = me.uv_layers.new(name='UVMap')
        me.polygons.foreach_set('material_index', [nm.index(x) for x in s.m]); l.data.foreach_set('uv', [c for u in s.uv for q in u for c in q])
        o = bpy.data.objects.new(s.nama, me); (koleksi or bpy.context.scene.collection).objects.link(o); gr = {}
        for i, w in s.w.items():
            for b, x in (w or {}).items(): gr.setdefault(b, o.vertex_groups.new(name=b) if b not in gr else gr[b]).add([i], x, 'REPLACE')
        me.shade_smooth(); me.set_sharp_from_angle(angle=math.radians(s.sudut))
        if s.N:
            me.normals_split_custom_set_from_vertices([B(s.N[i]) if i in s.N else (0, 0, 0) for i in range(len(s.v))])
        me.validate(); return o

DAFTAR = {}
def model(id, *berkas):
    def d(f): DAFTAR[id] = (f, berkas or (f.__name__,)); return f
    return d
def susut(P, d):
    """geser tepi poligon (x, z) ke dalam sejauh d; urut berlawanan jarum jam dilihat dari atas"""
    R = []
    for i in range(len(P)):
        a, b, c = (V((q[0], -q[1])) for q in (P[i - 1], P[i], P[(i + 1) % len(P)])); u, w = (b - a).normalized(), (c - b).normalized(); m = V((-u.y - w.y, u.x + w.x)); q = b + m * (d / max(.2, 1 + u.dot(w))); R.append((q.x, -q.y))
    return R
def datarkan(P, y): return [(a, y, b) for a, b in P]
def lingkar(n, r, y=0, c=(0, 0, 0), e=(1, 1)): return [(c[0] + r * sin(tau * i / n) * e[0], c[1] + y, c[2] + r * cos(tau * i / n) * e[1]) for i in range(n)]
