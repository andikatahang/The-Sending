# Ringankan tas dan bak (tekstur panggangan tetap): TasRaka.fbx dan BakMandi.fbx versi rinci -> fbx/ versi gim.
# blender -b --factory-startup -P ringan_tas_bak.py
import bpy; D = 'D:/The Sending/docs/aset/blender/'; bpy.ops.wm.read_factory_settings(use_empty=True)
for nama, maks in (('TasRaka', 1500), ('BakMandi', 700)):
    bpy.ops.import_scene.fbx(filepath=D + nama + '.fbx'); o = bpy.context.selected_objects[0]; bpy.ops.object.transform_apply(); me = o.data; me.calc_loop_triangles()
    m = o.modifiers.new('d', 'DECIMATE'); m.ratio = maks * .99 / len(me.loop_triangles); m.use_collapse_triangulate = True; bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier='d')
    bpy.ops.export_scene.fbx(filepath=f'{D}fbx/{nama}.fbx', use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', use_tspace=True, add_leaf_bones=False, bake_anim=False)
