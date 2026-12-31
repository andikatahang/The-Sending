# blender -b rancang.blend -P foto.py -- <folder> <lebar> <sampel> <siang|malam> nama...
import bpy, math, sys
from mathutils import Vector as V
K,W,SP,MODE,*NM=sys.argv[sys.argv.index('--')+1:]; W=int(W); S=bpy.context.scene
B=lambda p:V((-p[0],-p[2],p[1]))
CAM=dict(luar=((-6.2,1.9,-13.2),(.4,1.75,0),30),luar2=((9.8,2.4,-10.4),(.2,1.7,1),30),teras=((4.75,1.6,-2.9),(-1.2,1.15,-.3),24),tengah=((3.9,1.65,.55),(-1.2,1.0,7.2),20),tengah2=((-2.5,1.65,8.7),(3.2,1.0,1.8),20),raka=((-3.35,1.65,5.1),(-6.0,.85,.7),19),raka2=((-3.4,1.65,.5),(-6.4,.95,4.6),19),
 ibu=((-3.35,1.65,8.5),(-6.5,.95,6.4),19),ibu2=((-5.0,1.65,5.75),(-3.75,1.0,9.2),19),laras2=((8.2,1.65,9.15),(5.6,.85,5.9),18),laras=((4.95,1.65,5.95),(7.6,.95,9.0),18),mandi=((4.95,1.65,4.9),(7.4,.8,.6),18),mandi2=((8.0,1.65,1.5),(5.6,.9,5.4),18),dapur=((2.2,1.65,12.6),(-5.2,.95,10.4),20),dapur2=((-5.6,1.65,10.9),(1.0,.95,13.0),20),gudang=((4.95,1.65,13.0),(7.2,.8,9.9),18),gudang2=((5.0,1.65,10.3),(7.8,.8,13.0),18),belakang=((1.4,1.75,18.6),(-2.3,1.15,13.9),19),belakang2=((-3.7,1.75,14.5),(2.3,.95,17.6),18))
LAMPU=dict(tengah=(.21,2.35,5.5,70),t2=(1.8,2.75,1.8,35),t3=(1,2.75,8.4,30),raka=(-5,2.5,2.6,45),ibu=(-5,2.5,7.4,40),laras=(6.5,2.5,7.4,45),mandi=(6.5,2.5,2.7,45),dapur=(-4.6,2.5,11.6,45),d2=(.6,2.5,11.6,40),gudang=(6.5,2.5,11.5,30),teras=(0,2.3,-1,18))
malam=MODE=='malam'
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; t=w.node_tree; bg=t.nodes['Background']
if malam: bg.inputs[0].default_value=(.02,.035,.07,1); bg.inputs[1].default_value=.35
else:
    s=t.nodes.new('ShaderNodeTexSky'); T=[e.identifier for e in s.bl_rna.properties['sky_type'].enum_items]; s.sky_type='MULTIPLE_SCATTERING' if 'MULTIPLE_SCATTERING' in T else T[-1]; s.sun_disc=False; s.sun_elevation=math.radians(38); s.sun_rotation=math.radians(150); t.links.new(s.outputs[0],bg.inputs[0]); bg.inputs[1].default_value=.16
l=bpy.data.lights.new('m','SUN'); l.energy=.45 if malam else 3.2; l.color=(.45,.6,1) if malam else (1,.90,.76); l.angle=.02; o=bpy.data.objects.new('m',l); S.collection.objects.link(o); o.rotation_euler=(V((.55,.62,.62) if NM[0][:3]!='bel' else (.35,-.62,.75)) ).to_track_quat('Z','Y').to_euler()
for n,(x,y,z,e) in LAMPU.items():
    if malam and n in('t2','t3','d2'): continue
    l=bpy.data.lights.new(n,'POINT'); l.energy=e*(.55 if malam else 2.0); l.color=(1,.72,.42) if malam else (1,.90,.76); l.shadow_soft_size=.12 if malam else .16; o=bpy.data.objects.new(n,l); o.location=B((x,y,z)); S.collection.objects.link(o)
if malam:
    m=bpy.data.materials['DU_KacaTerang'].node_tree.nodes; next(x for x in m if x.type=='BSDF_PRINCIPLED').inputs['Emission Strength'].default_value=.03; next(x for x in m if x.type=='BSDF_PRINCIPLED').inputs['Base Color'].default_value=(.02,.03,.05,1)
S.render.engine='CYCLES'; p=bpy.context.preferences.addons['cycles'].preferences
for d in ('OPTIX','CUDA'):
    try: p.compute_device_type=d; p.get_devices(); break
    except Exception: pass
for d in p.devices: d.use=d.type!='CPU'
S.cycles.device='GPU'; S.cycles.samples=int(SP); S.cycles.use_denoising=True; S.cycles.max_bounces=10; S.cycles.diffuse_bounces=6; S.cycles.transparent_max_bounces=16; S.render.use_persistent_data=True
S.render.resolution_x=W; S.render.resolution_y=W*9//16; S.view_settings.view_transform='AgX'; S.view_settings.look='AgX - Medium High Contrast'
c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); S.collection.objects.link(co); S.camera=co; c.clip_start=.03; c.clip_end=300
import time
for n in NM:
    a,b,f=CAM[n]; co.location=B(a); co.rotation_euler=(B(a)-B(b)).to_track_quat('Z','Y').to_euler(); c.lens=f; S.view_settings.exposure=(1.5 if malam else -.15) if n in('luar','luar2','teras','belakang','belakang2') else (1.0 if malam else .65); S.render.filepath=f'{K}/{n}{"_malam" if malam else ""}.png'; q=time.time(); bpy.ops.render.render(write_still=True); print('FOTO',n,round(time.time()-q,1))
