# Alat bersama untuk model desain ulang (dijalankan di Blender lewat MCP).
# Ruang rancangan: x kanan, y atas, z depan (meter). Di Blender menjadi (x, -z, y); setelah FBX di Unity menjadi (-x, y, z).
import bpy, bmesh, math, os
import numpy as np
from mathutils import Vector, noise
from mathutils.bvhtree import BVHTree

DIR = 'D:/The Sending/docs/aset/blender/'
def B(p): return Vector((p[0], -p[2], p[1]))

def adegan(nama):
    lama = bpy.data.scenes.get(nama)
    sc = bpy.data.scenes.new(nama)
    if lama:
        for o in list(lama.objects): bpy.data.objects.remove(o)
        bpy.data.scenes.remove(lama); sc.name = nama
    bpy.context.window.scene = sc
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 32
    try:
        pr = bpy.context.preferences.addons['cycles'].preferences
        for t in ('OPTIX', 'CUDA'):
            try: pr.compute_device_type = t; pr.get_devices(); break
            except Exception: pass
        for d in pr.devices: d.use = True
        sc.cycles.device = 'GPU'
    except Exception: pass
    return sc

def jala(nama, verts, faces, mat, uvm=None, sudut=40):
    """uvm: per titik (u -1..1 melintang, v meter memanjang) untuk jahitan."""
    m = bpy.data.meshes.new(nama); m.from_pydata([B(v) for v in verts], [], faces)
    m.uv_layers.new(name='UVMap'); l = m.uv_layers.new(name='uvm')
    for lp in m.loops: l.data[lp.index].uv = uvm[lp.vertex_index] if uvm else (0, 0)
    bm = bmesh.new(); bm.from_mesh(m); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(m); bm.free()
    m.materials.append(mat); m.shade_smooth(); m.set_sharp_from_angle(angle=math.radians(sudut))
    o = bpy.data.objects.new(nama, m); bpy.context.scene.collection.objects.link(o); return o

def persegi(hx, hz, r, nx, nz, k=3):
    r = min(r, hx, hz); P = []
    for cx, cz, a0, n, d in ((1, 1, 0, nx, (-1, 0)), (-1, 1, 90, nz, (0, -1)), (-1, -1, 180, nx, (1, 0)), (1, -1, 270, nz, (0, 1))):
        for i in range(k + 1):
            a = math.radians(a0 + 90 * i / k); P.append((cx * (hx - r) + r * math.cos(a), cz * (hz - r) + r * math.sin(a)))
        L = 2 * (hx - r) if d[0] else 2 * (hz - r); x, z = P[-1]
        for i in range(1, n): P.append((x + d[0] * L * i / n, z + d[1] * L * i / n))
    return P

def loft(nama, rings, mat, tutup_atas=True, tutup_bawah=False, uvm=None, sudut=40):
    n = len(rings[0]); V = [p for r in rings for p in r]; F = []
    for j in range(len(rings) - 1):
        for i in range(n): a, b = j * n + i, j * n + (i + 1) % n; F.append((a, b, b + n, a + n))
    for ada, j in ((tutup_atas, len(rings) - 1), (tutup_bawah, 0)):
        if ada:
            c = np.mean(rings[j], axis=0); V.append(tuple(c)); q = len(V) - 1
            if uvm: uvm = uvm + [(0, 0)]
            F += [(j * n + i, j * n + (i + 1) % n, q) for i in range(n)]
    return jala(nama, V, F, mat, uvm, sudut)

def pita(nama, path, lebar, tebal, mat, arah=(1, 0, 0)):
    path = [Vector(p) for p in path]; W = Vector(arah); V = []; U = []; s = 0
    for i, p in enumerate(path):
        t = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized(); nn = t.cross(W).normalized()
        if i: s += (p - path[i - 1]).length
        w = lebar[i] if isinstance(lebar, (list, tuple)) else lebar; h = tebal[i] / 2 if isinstance(tebal, (list, tuple)) else tebal / 2
        for a, b, u in ((-1, -1, -1), (1, -1, 1), (1, 1, 1), (-1, 1, -1)): V.append(p + W * w * a + nn * h * b); U.append((u, s))
    F = [(j * 4 + i, j * 4 + (i + 1) % 4, j * 4 + 4 + (i + 1) % 4, j * 4 + 4 + i) for j in range(len(path) - 1) for i in range(4)]
    e = len(V) - 4; F += [(0, 1, 2, 3), (e, e + 1, e + 2, e + 3)]
    return jala(nama, V, F, mat, U, 50)

def pipa(nama, path, r, mat, sisi=8, tutup=False, pipih=1.0):
    path = [Vector(p) for p in path]; n = len(path); rings = []; prev = None
    for i, p in enumerate(path):
        t = (path[(i + 1) % n] - path[i - 1]) if tutup else (path[min(i + 1, n - 1)] - path[max(i - 1, 0)]); t.normalize()
        if prev is None: prev = t.orthogonal().normalized()
        a = (prev - t * prev.dot(t)).normalized(); b = t.cross(a); prev = a; rr = r[i] if isinstance(r, (list, tuple)) else r
        rings.append([tuple(p + a * math.cos(2 * math.pi * k / sisi) * rr + b * math.sin(2 * math.pi * k / sisi) * rr * pipih) for k in range(sisi)])
    if tutup: rings.append(rings[0])
    return loft(nama, rings, mat, not tutup, not tutup)

def lingkar(c, r, y, n=20): return [(c[0] + r * math.cos(2 * math.pi * i / n), c[1] + y, c[2] + r * math.sin(2 * math.pi * i / n)) for i in range(n)]

def fbm(p, f, o=3): return sum(noise.noise(Vector(p) * f * 2 ** i) / 2 ** i for i in range(o))
def kerut(o, amp, f=9, regang=(1, 1, 1), batas=None):
    m = o.data; N = [v.normal.copy() for v in m.vertices]
    for v, n in zip(m.vertices, N):
        a = amp if batas is None else amp * batas(v.co)
        v.co += n * a * fbm([v.co[i] * regang[i] for i in range(3)], f)

# ---- simpul material ----
class Bahan:
    def __init__(s, nama):
        s.m = bpy.data.materials.get(nama)
        if s.m: bpy.data.materials.remove(s.m)
        s.m = bpy.data.materials.new(nama); s.m.use_nodes = True; s.t = s.m.node_tree; s.t.nodes.clear()
        s.co = s.n('ShaderNodeTexCoord').outputs['Object']; u = s.n('ShaderNodeUVMap'); u.uv_map = 'uvm'; q = s.n('ShaderNodeSeparateXYZ'); s.t.links.new(u.outputs[0], q.inputs[0]); s.u, s.v = q.outputs[0], q.outputs[1]
        q = s.n('ShaderNodeSeparateXYZ'); s.t.links.new(s.co, q.inputs[0]); s.x, s.y, s.z = q.outputs
    def n(s, t, **k):
        x = s.t.nodes.new(t)
        for a, b in k.items(): setattr(x, a, b)
        return x
    def set(s, sok, v):
        if isinstance(v, bpy.types.NodeSocket): s.t.links.new(v, sok)
        else: sok.default_value = (*v, 1) if isinstance(v, tuple) and len(v) == 3 and sok.type == 'RGBA' else v
    def f(s, op, a, b=0.0, c=0.0):
        x = s.n('ShaderNodeMath', operation=op)
        for i, v in enumerate((a, b, c)): s.set(x.inputs[i], v)
        return x.outputs[0]
    def noise(s, sk, det=4, regang=None):
        x = s.n('ShaderNodeTexNoise'); v = s.co
        if regang: g = s.n('ShaderNodeMapping'); s.set(g.inputs[0], s.co); g.inputs['Scale'].default_value = regang; v = g.outputs[0]
        s.set(x.inputs['Vector'], v); x.inputs['Scale'].default_value = sk; x.inputs['Detail'].default_value = det; return x.outputs[0]
    def ramp(s, v, a, b, c=0.0, d=1.0):
        x = s.n('ShaderNodeMapRange', interpolation_type='SMOOTHSTEP')
        for i, q in enumerate((v, a, b, c, d)): s.set(x.inputs[i], q)
        return x.outputs[0]
    def mix(s, f, a, b, mode='MIX'):
        x = s.n('ShaderNodeMix', data_type='RGBA', blend_type=mode); s.set(x.inputs[0], f); s.set(x.inputs[6], a); s.set(x.inputs[7], b); return x.outputs[2]
    def ao(s, d=.05):
        x = s.n('ShaderNodeAmbientOcclusion', samples=16); x.inputs['Distance'].default_value = d; return x.outputs['AO']
    def selesai(s, warna, kasar=.9, logam=0.0, tinggi=None, kuat=.4, jarak=.002):
        p = s.n('ShaderNodeBsdfPrincipled'); o = s.n('ShaderNodeOutputMaterial'); s.set(p.inputs['Base Color'], warna); s.set(p.inputs['Roughness'], kasar); s.set(p.inputs['Metallic'], logam)
        if tinggi is not None:
            b = s.n('ShaderNodeBump'); b.inputs['Strength'].default_value = kuat; b.inputs['Distance'].default_value = jarak; s.set(b.inputs['Height'], tinggi); s.t.links.new(b.outputs[0], p.inputs['Normal'])
        s.t.links.new(p.outputs[0], o.inputs[0])
        for nm, v in (('W', warna), ('L', logam)):
            e = s.n('ShaderNodeEmission'); e.name = nm; s.set(e.inputs[0], v if isinstance(v, bpy.types.NodeSocket) or isinstance(v, tuple) else (v, v, v, 1))
        p.name = 'P'; o.name = 'O'; return s.m

def panggang(nama, ukuran=1024):
    """Gabung semua mesh adegan, satu atlas UV, panggang warna/normal/logam-halus, ganti jadi satu material."""
    sc = bpy.context.scene; obs = [o for o in sc.objects if o.type == 'MESH']
    for q in [x for d in (bpy.data.images, bpy.data.materials, bpy.data.meshes) for x in d if x.name.split('.')[0].startswith(nama) and (not x.users or d is not bpy.data.meshes)]: bpy.data.batch_remove([q])   # sisa bangun sebelumnya
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); o = bpy.context.object; o.name = o.data.name = nama
    o.data.uv_layers.active = o.data.uv_layers['UVMap']; o.data.uv_layers['UVMap'].active_render = True
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.quads_convert_to_tris(); bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=.004, area_weight=.3)
    bpy.ops.uv.average_islands_scale(); bpy.ops.uv.pack_islands(margin=.004); bpy.ops.object.mode_set(mode='OBJECT')
    im = {}
    def bake(kunci, tipe, simpul):
        im[kunci] = i = bpy.data.images.new(f'{nama}_{kunci}', ukuran, ukuran, alpha=False, is_data=kunci != 'warna')
        for m in o.data.materials:
            t = m.node_tree; x = t.nodes.new('ShaderNodeTexImage'); x.image = i; t.nodes.active = x
            t.links.new(t.nodes[simpul].outputs[0], t.nodes['O'].inputs[0])
        bpy.ops.object.bake(type=tipe, margin=10, margin_type='EXTEND')   # ADJACENT_FACES salah untuk normal map
    bake('warna', 'EMIT', 'W'); bake('logam', 'EMIT', 'L'); bake('normal', 'NORMAL', 'P'); bake('kasar', 'ROUGHNESS', 'P')
    a = [np.empty(ukuran * ukuran * 4, 'f') for _ in range(2)]; im['logam'].pixels.foreach_get(a[0]); im['kasar'].pixels.foreach_get(a[1])
    ms = a[0].copy(); ms[3::4] = 1 - a[1][0::4]
    q = bpy.data.images.new(f'{nama}_logamhalus', ukuran, ukuran, alpha=True, is_data=True); q.alpha_mode = 'CHANNEL_PACKED'; q.pixels.foreach_set(ms); im['logamhalus'] = q
    for k in ('warna', 'normal', 'logamhalus'): im[k].filepath_raw = f'{DIR}{nama}_{k}.png'; im[k].file_format = 'PNG'; im[k].save()
    m = bpy.data.materials.new(nama); m.use_nodes = True; t = m.node_tree; p = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED')
    def tx(k): x = t.nodes.new('ShaderNodeTexImage'); x.image = im[k]; return x
    t.links.new(tx('warna').outputs[0], p.inputs['Base Color']); g = tx('logamhalus'); t.links.new(g.outputs[0], p.inputs['Metallic'])
    v = t.nodes.new('ShaderNodeMath'); v.operation = 'SUBTRACT'; v.inputs[0].default_value = 1; t.links.new(g.outputs[1], v.inputs[1]); t.links.new(v.outputs[0], p.inputs['Roughness'])
    nm = t.nodes.new('ShaderNodeNormalMap'); nm.uv_map = 'UVMap'; t.links.new(tx('normal').outputs[0], nm.inputs[1]); t.links.new(nm.outputs[0], p.inputs['Normal'])
    lama = list(o.data.materials); o.data.materials.clear(); o.data.materials.append(m)
    o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); o.data.uv_layers.remove(o.data.uv_layers['uvm'])
    for x in lama: bpy.data.materials.remove(x)
    return o

def ekspor(o):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f'{DIR}{o.name}.fbx', use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', use_tspace=True, add_leaf_bones=False, bake_anim=False)

def info(o):
    m = o.data; m.calc_loop_triangles(); c = np.array([o.matrix_world @ v.co for v in m.vertices])
    return dict(segitiga=len(m.loop_triangles), titik=len(m.vertices), min=c.min(0).round(3).tolist(), maks=c.max(0).round(3).tolist(), material=len(m.materials))

def studio(ubin=(.35, .35), warna=(.6, .57, .5), dinding=False):
    """Lantai (dan dinding) hanya untuk render, di koleksi terpisah."""
    sc = bpy.context.scene; k = bpy.data.collections.new('Studio ' + sc.name); sc.collection.children.link(k)
    def bid(nama, vs, ub, wr, geser=0):
        m = bpy.data.meshes.new(nama); m.from_pydata([B(v) for v in vs], [], [(0, 1, 2, 3)]); o = bpy.data.objects.new(nama, m); k.objects.link(o)
        l = m.uv_layers.new(); d1 = (Vector(vs[1]) - Vector(vs[0])).length; d2 = (Vector(vs[2]) - Vector(vs[1])).length
        for i, uv in enumerate(((0, 0), (d1, 0), (d1, d2), (0, d2))): l.data[i].uv = uv
        a = bpy.data.materials.new(nama); a.use_nodes = True; t = a.node_tree; b = t.nodes.new('ShaderNodeTexBrick'); u = t.nodes.new('ShaderNodeTexCoord'); t.links.new(u.outputs['UV'], b.inputs[0])
        b.offset = geser; b.inputs['Scale'].default_value = 1; b.inputs['Brick Width'].default_value, b.inputs['Row Height'].default_value = ub; b.inputs['Mortar Size'].default_value = .003
        b.inputs['Color1'].default_value = (*wr, 1); b.inputs['Color2'].default_value = (*[x * .85 for x in wr], 1); b.inputs['Mortar'].default_value = (*[x * .45 for x in wr], 1)
        p = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED'); t.links.new(b.outputs[0], p.inputs['Base Color']); p.inputs['Roughness'].default_value = .55; m.materials.append(a)
    if dinding:
        bid('Lantai', [(-.5, 0, 4), (4, 0, 4), (4, 0, -.5), (-.5, 0, -.5)], ubin, warna)
        bid('DindingZ', [(-.5, 0, -.5), (4, 0, -.5), (4, 3, -.5), (-.5, 3, -.5)], (.24, .12), (.62, .61, .56), .5)
        bid('DindingX', [(-.5, 0, 4), (-.5, 0, -.5), (-.5, 3, -.5), (-.5, 3, 4)], (.24, .12), (.62, .61, .56), .5)
    else: bid('Lantai', [(-4, 0, 4), (4, 0, 4), (4, 0, -4), (-4, 0, -4)], ubin, warna)
    w = bpy.data.worlds.new('Studio'); w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.17, .2, .27, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .35; sc.world = w
    return k

def foto(o, berkas, kam, tuju, lampu, daya, zoom, res=(1260, 860), sampel=96):
    sc = bpy.context.scene; k = next(c for c in sc.collection.children if c.name.startswith('Studio'))
    for n in ('Kam', 'Lampu'):
        x = next((q for q in k.objects if q.name.startswith(n)), None)
        if x: bpy.data.objects.remove(x)
    c = bpy.data.objects.new('Kam', bpy.data.cameras.new('Kam')); k.objects.link(c); c.location = B(kam); c.rotation_euler = (B(tuju) - B(kam)).to_track_quat('-Z', 'Y').to_euler()
    c.data.sensor_fit = 'VERTICAL'; c.data.angle = 2 * math.atan(1 / zoom); c.data.clip_start = .01; sc.camera = c
    l = bpy.data.objects.new('Lampu', bpy.data.lights.new('Lampu', 'SPOT')); k.objects.link(l); l.location = B(lampu); l.rotation_euler = (B(tuju) - B(lampu)).to_track_quat('-Z', 'Y').to_euler()
    l.data.energy = daya; l.data.color = (1, .86, .66); l.data.shadow_soft_size = .06; l.data.spot_size = 1.6; l.data.spot_blend = .6
    sc.render.resolution_x, sc.render.resolution_y = res; sc.cycles.samples = sampel; sc.cycles.use_denoising = True; sc.view_settings.view_transform = 'AgX'
    sc.render.filepath = berkas; bpy.ops.render.render(write_still=True)
