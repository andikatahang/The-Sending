# Mangkuk mi memakai satu material: versi transparannya (Hantu) di Scene_Desa hanya mengganti material pertama.
# blender -b --factory-startup -P panggang_mangkuk.py  (jalankan lagi setelah ekspor.py menulis ulang MangkukMi)
import os; D = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
exec(open(D + '/ringan.py', encoding='utf-8').read()); exec(compile(open(D + '/model_a.py', encoding='utf-8').read(), 'model_a.py', 'exec'))
for q in list(bpy.data.objects): bpy.data.objects.remove(q)
S = bpy.context.scene; o = DAFTAR['A4'][0]().jadi(); bpy.context.view_layer.objects.active = o; o.select_set(True); me = o.data
lama = me.uv_layers[0].name; me.uv_layers[0].active_render = True; me.uv_layers.new(name='panggang'); me.uv_layers.active = me.uv_layers['panggang']
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=1.15, island_margin=.006); bpy.ops.object.mode_set(mode='OBJECT')
im = bpy.data.images.new('MangkukMi_warna', 1024, 1024)
for m in me.materials:
    t = m.node_tree; p = next(x for x in t.nodes if x.type == 'BSDF_PRINCIPLED'); w = p.inputs['Base Color'].links[0].from_socket
    e = t.nodes.new('ShaderNodeEmission'); t.links.new(w, e.inputs[0]); t.links.new(e.outputs[0], next(x for x in t.nodes if x.type == 'OUTPUT_MATERIAL').inputs[0])
    for x in [x for x in t.nodes if x.type == 'TEX_IMAGE']: u = t.nodes.new('ShaderNodeUVMap'); u.uv_map = lama; x.inputs[0].links or t.links.new(u.outputs[0], x.inputs[0])
    m.use_backface_culling = False; b = t.nodes.new('ShaderNodeTexImage'); b.image = im; t.nodes.active = b
S.render.engine = 'CYCLES'; S.cycles.samples = 4; S.view_settings.view_transform = 'Standard'; bpy.ops.object.bake(type='EMIT', margin=6)
im.filepath_raw = D + '/tekstur/MangkukMi_warna.png'; im.file_format = 'PNG'; im.save()
me.uv_layers.remove(me.uv_layers[lama]); m = bpy.data.materials.new('DU_MangkukMi'); me.materials.clear(); me.materials.append(m)
for f in me.polygons: f.material_index = 0
bpy.ops.export_scene.fbx(filepath=D + '/fbx/MangkukMi.fbx', use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', use_tspace=True, use_triangles=True, add_leaf_bones=False, bake_anim=False)
me.calc_loop_triangles(); print('PANGGANG', len(me.loop_triangles), len(me.materials))
