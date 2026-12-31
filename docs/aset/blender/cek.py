# Bangun model tertentu, cek batas segitiga dan arah muka, lalu render satu petak per model.
# blender -b --factory-startup -P cek.py -- <folder petak> A3 A4 ...
import sys, os, re, json; D = os.path.dirname(os.path.abspath(__file__)); K, ids = sys.argv[sys.argv.index('--') + 1], sys.argv[sys.argv.index('--') + 2:]
exec(open(D + '/ringan.py', encoding='utf-8').read())
for h in 'abcde':
    if os.path.exists(f'{D}/model_{h}.py'): exec(compile(open(f'{D}/model_{h}.py', encoding='utf-8').read(), f'model_{h}.py', 'exec'))
js = ''.join(open(f'{D}/../preview/sumber/objek-{h}.js', encoding='utf-8').read() for h in 'abcde'); maks = {'A1': 1500, 'A2': 700} | {a: int(b) for a, b in re.findall(r"O\('(\w+)','[^']*',(\d+)", js)}
arah = {m.group(1): [float(q) for q in m.group(2).split(',')] for m in re.finditer(r"O\('(\w+)'(?:(?!O\(').)*?\bd:\[([^\]]+)\]", js, re.S)}
arah |= {'B9': [1, .15, .25], 'B10': [1, .15, .45], 'C1': [1, .2, .25], 'C2': [-1, .2, .3], 'C4': [.35, .1, 1], 'E1': [1, .3, .75], 'E7': [1, .25, .6], 'E15': [.6, .3, -1], 'E13': [.45, .3, 1], 'E16': [.4, .45, .9]}
S = bpy.context.scene
class Jadi:   # tas dan bak: berkas FBX dengan tekstur panggangan sendiri
    def __init__(s, nama):
        s.nama = nama; bpy.ops.import_scene.fbx(filepath=f'{D}/fbx/{nama}.fbx'); s.o = bpy.context.selected_objects[0]; bpy.ops.object.transform_apply(); m = bpy.data.materials.new(nama); m.use_nodes = True; t = m.node_tree; p = next(x for x in t.nodes if x.type == 'BSDF_PRINCIPLED'); p.inputs['Roughness'].default_value = .75; s.m = [nama]; s.v = []; s.f = []
        for k in ('warna', 'normal'):
            a = t.nodes.new('ShaderNodeTexImage'); a.image = bpy.data.images.load(f'{D}/{nama}_{k}.png')
            if k == 'warna': t.links.new(a.outputs[0], p.inputs['Base Color'])
            else: a.image.colorspace_settings.name = 'Non-Color'; b = t.nodes.new('ShaderNodeNormalMap'); t.links.new(a.outputs[0], b.inputs[1]); t.links.new(b.outputs[0], p.inputs['Normal'])
        s.o.data.materials.clear(); s.o.data.materials.append(m)
    def jadi(s): return s.o
    def jumlah(s): s.o.data.calc_loop_triangles(); return len(s.o.data.loop_triangles)
DAFTAR |= {'A1': (lambda: Jadi('TasRaka'), ()), 'A2': (lambda: Jadi('BakMandi'), ())}; arah |= {'A1': [.3, .45, 1], 'A2': [.5, .6, .9]}
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
S.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
S.eevee.taa_render_samples = 24; S.render.resolution_x, S.render.resolution_y = 570, 410; S.view_settings.view_transform = 'AgX'; S.view_settings.exposure = .25
W = bpy.data.worlds.new('w'); S.world = W; W.use_nodes = True; W.node_tree.nodes['Background'].inputs[0].default_value = (.20, .23, .30, 1); W.node_tree.nodes['Background'].inputs[1].default_value = .75
def lampu(e, rot, w, sud): l = bpy.data.lights.new('l', 'SUN'); l.energy = e; l.color = w; l.angle = sud; o = bpy.data.objects.new('l', l); o.rotation_euler = [math.radians(q) for q in rot]; S.collection.objects.link(o)
lampu(3.6, (48, 8, -38), (1, .93, .82), .06); lampu(.9, (62, 0, 130), (.7, .8, 1), .3)
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); S.collection.objects.link(cam); S.camera = cam; cam.data.lens = 50; cam.data.clip_start = .005; cam.data.clip_end = 500
me = bpy.data.meshes.new('lt'); me.from_pydata([(-200, -200, 0), (200, -200, 0), (200, 200, 0), (-200, 200, 0)], [], [(0, 1, 2, 3)]); lt = bpy.data.objects.new('lt', me); m = bpy.data.materials.new('lt'); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.17, .16, .145, 1); m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = 1; me.materials.append(m); S.collection.objects.link(lt)
hasil = {}
for id in ids:
    try:
        R = DAFTAR[id][0](); R = R if isinstance(R, list) else [R]; O = [q.jadi() for q in R]; n = [q.jumlah() for q in R]; P = []; x = 0
        for o, q in zip(O, R):
            c = [v.co for v in o.data.vertices]; lo, hi = [min(v[i] for v in c) for i in range(3)], [max(v[i] for v in c) for i in range(3)]
            if len(O) > 1: k = id == 'B9'; o.location[k] = x - lo[k]; o.location.z = -lo[2]; x += (hi[k] - lo[k]) * 1.12
            P += [tuple(v + o.location) for v in c]
        lo, hi = [min(v[i] for v in P) for i in range(3)], [max(v[i] for v in P) for i in range(3)]; lt.location.z = lo[2] - .0005
        # arah muka: sinar dari titik muka ke luar tidak boleh langsung menabrak bagian dalam benda tertutup -> cukup hitung muka lancip/kosong
        kecil = sum(1 for o in O for f in o.data.polygons if f.area < 1e-10); d = arah.get(id, [.5, .4, .9]); cam.rotation_euler = B(d).to_track_quat('Z', 'Y').to_euler(); bpy.context.view_layer.update()
        g, _ = cam.camera_fit_coords(bpy.context.evaluated_depsgraph_get(), [c for v in P for c in v]); a = V([(p + q) / 2 for p, q in zip(lo, hi)]); cam.location = a + (V(g) - a) * 1.13; S.render.filepath = f'{K}/{id}.png'; bpy.ops.render.render(write_still=True)
        u = lambda z: '%.3f..%.3f' % z; bt = maks[id]; j = max(n) if len(n) > 1 and id in ('D9', 'E13') else sum(n) if id == 'A9' else max(n); hasil[id] = dict(nama=[q.nama for q in R], n=n, maks=bt); print('CEK', id, R[0].nama, n if len(n) > 1 else n[0], '/', bt, '' if j <= bt else 'LEBIH!', 'x', u((lo[0], hi[0])), 'y', u((lo[2], hi[2])), 'z', u((-hi[1], -lo[1])), f'kosong {kecil}' if kecil else '')
        for o in O: bpy.data.objects.remove(o)
    except Exception:
        import traceback; print('GAGAL', id, traceback.format_exc().splitlines()[-3:])
json.dump(hasil, open(f'{K}/{"_".join(ids[:1])}.json', 'w'))
