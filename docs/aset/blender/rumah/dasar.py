import bpy
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.wm.obj_import(filepath='rumah.obj',use_split_objects=True)
for o in bpy.data.objects:
    if o.type=='MESH': o.data.validate()
print('OBJ',len(bpy.data.objects))
bpy.ops.wm.save_as_mainfile(filepath='dasar.blend')
