# Bangun dan ekspor FBX semua model: blender -b --factory-startup -P ekspor.py -- <berkas json ringkasan> [ID...]
# Hasil di fbx/. Tas dan bak diekspor oleh ringan_tas_bak.py.
import sys, os, json; D = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/'); J, *ids = sys.argv[sys.argv.index('--') + 1:]
exec(open(D + '/ringan.py', encoding='utf-8').read())
for h in 'abcde': exec(compile(open(f'{D}/model_{h}.py', encoding='utf-8').read(), f'model_{h}.py', 'exec'))
KEL = D + '/fbx/'; os.makedirs(KEL, exist_ok=True); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]
def rangka(s, o):
    """armature dari s.tulang dan dua klip: Jalan (24 bingkai) dan Diam (48 bingkai), 24 bingkai per detik"""
    a = bpy.data.armatures.new(s.nama + '_Rangka'); r = bpy.data.objects.new(s.nama + '_Rangka', a); S = bpy.context.scene; S.collection.objects.link(r); S.render.fps = 24
    bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = r; r.select_set(True); bpy.ops.object.mode_set(mode='EDIT')
    for n, (h, e, p) in s.tulang.items(): b = a.edit_bones.new(n); b.head, b.tail = B(h), B(e); b.parent = a.edit_bones.get(p) if p else None
    bpy.ops.object.mode_set(mode='OBJECT'); o.parent = r; o.modifiers.new('Rangka', 'ARMATURE').object = r; r.animation_data_create(); P = r.pose.bones
    def putar(n, sumbu, sudut, f): R = P[n].bone.matrix_local.to_3x3(); P[n].rotation_mode = 'QUATERNION'; P[n].rotation_quaternion = (R.inverted() @ Matrix.Rotation(math.radians(sudut), 3, sumbu) @ R).to_quaternion(); P[n].keyframe_insert('rotation_quaternion', frame=f)
    def geser(n, d, f): P[n].location = P[n].bone.matrix_local.to_3x3().inverted() @ V(d); P[n].keyframe_insert('location', frame=f)
    for klip, N, L in (('Jalan', 24, 3), ('Diam', 48, 6)):
        r.animation_data.action = bpy.data.actions.new(klip); r.animation_data.action.use_fake_user = True
        for f in range(0, N + 1, L):
            t = tau * f / N
            for n, fase, dpn in (('Ki', 0, 1), ('Ka', pi, 1), ('Ka', .25, 0), ('Ki', pi + .25, 0)):
                q = t + fase; j = klip == 'Jalan'; k = 'Dpn' if dpn else 'Blk'; ay = max(0, -cos(q)) if j else 0
                putar('Paha' + k + n, 'X', (17 if dpn else 19) * sin(q) - 10 * ay if j else 0, f); putar('Betis' + k + n, 'X', (42 if dpn else 30) * ay, f); putar('Kaki' + k + n, 'X', (24 if dpn else -14) * ay, f)
            geser('Panggul', (0, 0, .008 * cos(2 * t) if klip == 'Jalan' else 0), f); putar('Leher', 'X', 3 * sin(2 * t) if klip == 'Jalan' else 1.5 * sin(t), f); putar('Kepala', 'Z', 0 if klip == 'Jalan' else 7 * sin(t), f); putar('Ekor', 'Z', 12 * sin(t) if klip == 'Jalan' else 20 * sin(3 * t), f)
    return r
if __name__ == '__main__' and J != 'pustaka':
    out = {}
    for id in ids or DAFTAR:
        R = DAFTAR[id][0](); R = R if isinstance(R, list) else [R]
        for s in R:
            o = s.jadi(); r = rangka(s, o) if hasattr(s, 'tulang') else None; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
            if r: r.select_set(True)
            bpy.ops.export_scene.fbx(filepath=f'{KEL}{s.nama}.fbx', use_selection=True, object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y', bake_space_transform=not r, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', use_tspace=True, use_triangles=True, add_leaf_bones=False, bake_anim=bool(r), bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True, bake_anim_simplify_factor=0)
            c = [v.co for v in o.data.vertices]; out[s.nama] = dict(id=id, segitiga=s.jumlah(), min=[min(v[i] for v in c) for i in range(3)], maks=[max(v[i] for v in c) for i in range(3)], bahan=sorted(set(s.m))); bpy.data.objects.remove(o)
            if r: bpy.data.objects.remove(r)
    json.dump(out, open(J, 'w')); print('EKSPOR', len(out))
