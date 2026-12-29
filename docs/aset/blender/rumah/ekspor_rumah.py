# Rancangan rumah -> FBX per ruangan untuk Unity: blender -b -P ekspor_rumah.py   (hasil di fbx/, daftar material bahan.txt, kotak tabrakan tabrakan.txt)
import os, re
src=open('rancang.py',encoding='utf-8').read(); src=src[:src.index('\nn=0\nfor s in BARU:')]
def g(a,b,n=1):
    global src; assert a in src,a; src=src.replace(a,b,n) if n else src.replace(a,b)
DUA={'Motif0','Motif1','Motif2','Motif3','Motif4','Motif5','Motif11','Renda','Handuk','DaunPisang'}   # URP tidak membalik normal muka belakang: kain selalu dua lapis (Kelambu tembus pandang, cukup satu)
g("S=bpy.context.scene;","""_l=Model.lembar
def _lembar(s,fn,nu,nv,mat,dua=False,uv=None,balik=False,mat2=None,**k): return _l(s,fn,nu,nv,mat,(dua or mat in DUA) and mat!='Kelambu',uv,balik,mat2,**k)
Model.lembar=_lembar
S=bpy.context.scene;""")
g("s.lembar(f,lip*6,6,m,dua","s.lembar(f,lip*4,4,m,dua")
g("s=T('AtapTeras',0,0,0)","s=T('AtapTeras',0,.07,0)"); g("abs(sin(u*pi*40)),.02-2.62*v),160,8,","abs(sin(u*pi*20)),.02-2.62*v),80,2,")
g("for i in range(28)],.0028,5,'Krom',True)","for i in range(16)],.0028,3,'Krom',True)"); g(".0018,4,'Krom')",".0018,3,'Krom')")
g("s.lembar(f,4,12,'DaunPisang'","s.lembar(f,2,7,'DaunPisang'"); g(",24,14,m,True); bantal",",12,8,m,True); bantal"); g("-1.06+2.12*u),90,2,","-1.06+2.12*u),44,1,")
g("for j in range(8):\n    for i in range(17-j%2)","for j in range(7):\n    for i in range(15-j%2)"); g("+R.uniform(-.04,.05)),.050,.052,7,","+R.uniform(-.04,.05)),.056,.058,5,")
g("s=T('Halaman',0,0,0); s.lembar(lambda u,v:(-400+800*u,-.024+(-.0),-400+800*v) ,2,2,'Tanah')","""s=T('Halaman',0,0,0)
for a in (-1,1): s.lembar(lambda u,v:(a*(2.25+.28*noise.noise(V((v*9,a*3,0)))*2+(6.55-2.25)*u),-.009,-.05-(6.2+.5*noise.noise(V((u*6,a,5))))*(1-v)),6,14,'Tanah',balik=a<0)""")
g("(-7,-3,4.5,8.5)","(-7,-3,4.5,8.5)"); g("ember(-5.25,6.25,","ember(-6.0,9.17,"); g("s=T('Lap',-5.12,.12,6.32,20)","s=T('Lap',-5.87,.12,9.24,20)"); g("kipas(-3.5,6.35,140,.95)","kipas(-6.62,9.12,150,.95)")
# benda hias tidak menempati tempat adegan (mangkuk, teplok, teh, tokoh)
g("s=T('Boneka',7.92,.70,6.35,-20)","s=T('Boneka',8.12,.71,6.06,-20)"); g("s=T('MejaRias',6.75,","s=T('MejaRias',7.38,"); g("s=T('Bangku',6.75,0,8.68)","s=T('Bangku',7.38,0,8.74)")
g("Bt(s,-.30,.004,0,.20,.03,'p:cokelat','p:putih'); Bt(s,-.20,.004,-.08","Bt(s,-.40,.004,0,.20,.03,'p:cokelat','p:putih'); Bt(s,-.32,.004,-.08"); g("Bt(s,-.10,.004,.02,.12","Bt(s,-.24,.004,.02,.12"); g("gelas(s,.05,.004,.08,'p:putih'); s.kotak((.20,.008,.10)","gelas(s,.17,.004,.10,'p:putih'); s.kotak((.27,.008,.13)"); g("s.kotak((.21,.03,-.08),(.14,.05,.09),'Motif13');","s.kotak((.22,.03,-.10),(.14,.05,.09),'Motif13'); s.di0((.40,0,0),(0,0,0));")
g("s=T('HiasMeja',.76,.385,","s=T('HiasMeja',.76,.380,"); g("Tp(s,-.32,.004,0,'p:kuningtelur',.065,.16); Tp(s,-.15,.004,-.05,'p:cokelat',.065,.16); gelas(s,.12,.004,.12); s.kotak((.40,.012,.02)","Tp(s,.02,.004,.09,'p:kuningtelur',.065,.16); Tp(s,.17,.004,.07,'p:cokelat',.065,.16); gelas(s,.60,.004,.12); s.kotak((-.53,.010,.02)"); g("rot=(0,-18,0)); s.putar([(.05,.004)","rot=(0,-6,0)); s.di0((.60,0,-.08),(0,0,0)); s.putar([(.05,.004)")
g("s=T('TudungSaji',mx_-.46 if mw>md else mx_,my_+.006,mz_+(.0 if mw>md else .30))","s=T('TudungSaji',-.46,my_+.006,11.88)"); g("s=T('RakBumbuDinding',-4.2+.95,","s=T('RakBumbuDinding',-3.46,")
g("sandal(-.55,-.95,10,'Plastikbiru'); sandal(.42,-1.05,-14,'Plastikmerah'); sandal(.75,-.85,30,","sandal(-1.05,-.36,10,'Plastikbiru'); sandal(1.0,-.34,-14,'Plastikmerah'); sandal(1.28,-.38,20,"); g(",(-6.2,20.2,2.7),(-5.4,20.6,1.8)","")
g("def T(n,ux,y,uz,yaw=0,sk=1,sudut=40): s=Model(n,1,sudut);","def T(n,ux,y,uz,yaw=0,sk=1,sudut=40): s=Model(n,1,sudut); s.pos=(-ux,y,uz); s.u=(ux,uz); s.yaw=yaw;")
src=re.sub(r"\npakai\('A16'.*","",src); g("pakai('E6',-5.9,0,15.0,-60); ","")
src=src.replace("u=BAHAN[k][0]","u,uy=SKALA.get(k,(BAHAN[k][0],)*2)").replace("else ((q.y if abs(n.x)>.7 else q.x)/u,q.z/u)","else ((q.y if abs(n.x)>.7 else q.x)/u,q.z/uy)").replace("((q.x/u,q.y/u) if abs(n.z)>.7","((q.x/u,q.y/uy) if abs(n.z)>.7")
g("if n.z<.5: return 'Semen'\n","if n.z<.5: return 'Semen'\n"); g("dapur='Acian',gudang='Acian'); PLAF","dapur='AcianLantai',gudang='AcianLantai'); PLAF"); g("cat('Acian',","cat('AcianLantai',(.29,.275,.245)); cat('AsinAtas',(.47,.58,.44)); cat('Acian',"); g("lambda *a:'AsinTerang'","lambda *a:'AsinAtas'")
CD=('Krem','HijauTua','BiruMuda','BiruTua','Kuning','CokelatCat','Merahmuda','Ungu','Kapur','AsinTerang','Acian'); CP=('PutihPlafon','AcianLantai','AsinAtas')
UB=dict(Tegel=(1,1),KeramikMarun=(1.2,1.2),KeramikKrem=(1.2,1.2),MosaikBiru=(1,1),DindingBiru=(1,.8),UbinDapur=(.8,.8),Triplek=(2.4,2.4),BatuTempel=(2,2),HalamanRumput=(4,4),Motif15=(.5,.5))
SKALA={**{k:(4,3) for k in CD},**{k:(2.5,2.5) for k in CP},**UB}
exec(compile(src,'rancang','exec'))
WARNA={}
for m in bpy.data.materials:
    if m.name[:3]=='DU_' and m.use_nodes:
        p=next((x for x in m.node_tree.nodes if x.type=='BSDF_PRINCIPLED'),None); WARNA[m.name[3:]]=(tuple(p.inputs['Base Color'].default_value)[:3],p.inputs['Roughness'].default_value) if p else None
PAL='Plastikbiru Plastikmerah Plastikhijau Plastikputih Krom Hitam Cermin LampuKecil Merahcat Kulitjok Handuk KacaTerang Renda'.split(); GB=(6,7,8,9,10,12,13,14)
KC=dict(KayuHijau=(.075,.20,.125),KayuPutih=(.62,.60,.52),KayuBiru=(.22,.37,.42),Jati=(.30,.145,.06),KayuKuning=(.60,.38,.13))
CT=dict(Krem=(.66,.58,.42),HijauTua=(.105,.215,.165),BiruMuda=(.36,.49,.56),BiruTua=(.12,.20,.27),Kuning=(.66,.50,.29),CokelatCat=(.26,.14,.08),Merahmuda=(.66,.40,.42),Ungu=(.33,.17,.25),Kapur=(.62,.60,.53),AsinTerang=(.47,.58,.44),AsinAtas=(.47,.58,.44),Acian=(.29,.275,.245),AcianLantai=(.29,.275,.245),PutihPlafon=(.68,.65,.57))
def rapikan(s):
    """warna polos ke satu tekstur palet, gambar ke satu atlas"""
    for i,m in enumerate(s.m):
        k=re.match(r'Motif(\d+)$',m); n=int(k[1]) if k else -1
        if m in PAL:
            q=PAL.index(m); r,c=divmod(q,4); s.uv[i]=[((c+.5+.2*sin(9*a))/4,1-(r+.5+.2*sin(9*b))/4) for a,b in s.uv[i]]; s.m[i]='PaletKain' if m in('Handuk','Renda') else 'PaletRumah'
        elif n in GB:
            u=s.uv[i]; lo=[min(a[j] for a in u) for j in(0,1)]; hi=[max(a[j] for a in u) for j in(0,1)]; f=[(1e-6 if lo[j]>=-1e-4 and hi[j]<=1.0001 else lo[j],1 if lo[j]>=-1e-4 and hi[j]<=1.0001 else 1/max(1,hi[j]-lo[j])) for j in(0,1)]; r,c=divmod(GB.index(n),4)
            s.uv[i]=[((c+.004+.992*(a-f[0][0])*f[0][1])/4,(1-r+.004+.992*(b-f[1][0])*f[1][1])/2) for a,b in u]; s.m[i]='GambarRumah'
        elif m=='DaunPisang': s.m[i]='DaunLebar'
def bahan(n): return bpy.data.materials.get('DU_'+n) or bpy.data.materials.new('DU_'+n)
def ruangan(s):
    u,z=s.u; a=math.radians(s.yaw); u,z=u-.1*sin(a),z+.1*cos(a); r=ruang(u,z); return 'luar' if r=='belakang' else r
def tekan(p): return ruangan(p)
RAPAT={'Lis','LubangAngin','Jendela','Gorden'}; TAB='LemariHias MesinJahit Lincak MejaRadio RakSandal MejaRias LaciPlastik RakPiring Gentong KayuBakar KarungBeras Rak KayuTumpuk MejaCuci MotorBebek KursiRotan MejaTeras Pot'.split()
for o in list(bpy.data.objects):
    if o.name!='nr' and not re.search(r'RumahKeluarga/(Dinding|AmbangPintu|Lantai|Plafon|TutupLubang|Sisi)|AtapRumah/Sisi|LantaiEmper',o.name): bpy.data.objects.remove(o)
KEL=os.path.abspath('fbx')+'/'; os.makedirs(KEL,exist_ok=True)
def tulis(nama,obs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active=obs[0]
    bpy.ops.export_scene.fbx(filepath=f'{KEL}{nama}.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',bake_space_transform=True,apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='OFF',use_tspace=False,use_triangles=True,add_leaf_bones=False,bake_anim=False)
def pangkal(o,b): o.data.transform(Matrix.Translation(-b)); o.location=b
kel={}; hit={}; tab=[]; jml=0
PINTU={(-3,2):'PintuKamarRaka',(-3,7):'PintuKamarIbu',(4,2):'PintuKamarMandi',(4,7):'DaunPintuKamarLaras',(4,11):'PintuGudang',(0,0):'PintuDepan',(-4,13):'PintuBelakang'}
SEMUA=set()
for s in BARU:
    if not s.f: continue
    rapikan(s); SEMUA|=set(s.m); jml+=s.jumlah(); o=s.jadi(); r=ruangan(s); n=s.nama
    if n=='PanelPintu': u,z=s.u; k=min(PINTU,key=lambda q:abs(q[0]+(.5 if q[0]==4 else 0)-u)+abs(q[1]+(.45 if q[1]!=0 else 0)-z)); n='Panel_'+PINTU[k]; r='pintu'
    elif n in RAPAT: n='Pasangan' if n!='Gorden' else 'Gorden'
    elif n in('Rumput','Pisang'): n='Tanaman' if n=='Rumput' else n
    satu=n in('Pasangan','Gorden') or n.startswith('Panel_')
    if satu: kel.setdefault((r,n),[]).append((o,(0,0,0)))
    else: hit[r,n]=hit.get((r,n),0)+1; kel[r,n+(f'_{hit[r,n]}' if hit[r,n]>1 else '')]=[(o,s.pos)]
    if s.nama in TAB:
        c=[o.matrix_world@v.co for v in o.data.vertices]; a=math.radians(s.yaw); q=[V((v.x*1,v.y,v.z)) for v in c]
        p=B(s.pos); R=Matrix.Rotation(-a,3,'Z'); l=[R@(v-p) for v in q]; lo=[min(v[i] for v in l) for i in range(3)]; hi=[max(v[i] for v in l) for i in range(3)]
        if s.nama=='Pot': lo=[-.17,-.17,0]; hi=[.17,.17,.5]
        if s.nama=='MotorBebek': lo[0],hi[0]=-.28,.28
        # ruang rancangan lokal -> Unity lokal: x balik, tinggi = z Blender, dalam = -y Blender
        nm=n+(f'_{hit[r,n]}' if hit[r,n]>1 else ''); tab.append(f"{r}\t{nm}\t{-s.yaw}\t{-(lo[0]+hi[0])/2:.3f} {(lo[2]+hi[2])/2:.3f} {-(lo[1]+hi[1])/2:.3f}\t{hi[0]-lo[0]:.3f} {hi[2]-lo[2]:.3f} {hi[1]-lo[1]:.3f}")
nr=bpy.data.objects['nr']; nr.data.resolution_u=2; bpy.ops.object.select_all(action='DESELECT'); nr.select_set(True); bpy.context.view_layer.objects.active=nr; bpy.ops.object.convert(target='MESH'); nr=bpy.context.object; nr.data.transform(nr.matrix_world); nr.matrix_world=Matrix(); nr.data.materials.clear(); nr.data.materials.append(bahan('PaletRumah')); u=nr.data.uv_layers.new(name='UVMap') if not nr.data.uv_layers else nr.data.uv_layers[0]
for l in u.data: l.uv=(1.5/4,1-1.5/4)
kel['luar','NomorRumah'].append((nr,None)); fb={}
for (r,n),L in kel.items():
    obs=[o for o,_ in L]; p=next((q for _,q in L if q),(0,0,0)); bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active=obs[0]
    if len(obs)>1: bpy.ops.object.join()
    o=bpy.context.view_layer.objects.active; pangkal(o,B(p)); o.name=n+'__'+r; o.data.name=o.name; fb.setdefault(r,[]).append(o)
for r,L in fb.items(): tulis('Rumah_'+r,L); print('FBX',r,len(L),sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in L))
D=[o for o in bpy.data.objects if o.name[:4].isdigit()]
for o in D:
    SEMUA|={q.material.name[3:] for q in o.material_slots if q.material}; o.name='L'+o.name[:4]
tulis('Rumah_Lapis',D); print('LAPIS',len(D)); L=[]
sr=lambda c:' '.join(f'{(12.92*v if v<.0031308 else 1.055*v**(1/2.4)-.055):.4f}' for v in c)
SEMUA|={'KayuHijau','KayuPutih','Jati','HalamanRumput','Putih'}
for n in sorted(SEMUA):
    if n in CT: L.append(f"{n}\t{'CatDinding' if n in CD else 'CatPolos'}\t{sr(CT[n])}\t{.30 if n in('HijauTua','BiruTua','CokelatCat','Ungu') else .08}\t0")
    elif n in KC: L.append(f'{n}\tKayuCat\t{sr(KC[n])}\t.25\t0')
    elif n=='Putih': L.append(f'{n}\tCatPolos\t{sr((.62,.62,.58))}\t.45\t0')
    elif n in UB: L.append(f"{n}\t{n}\t1 1 1\t{.05 if n in('Triplek','BatuTempel','HalamanRumput') else .45}\t0")
    elif n in('PaletRumah','PaletKain'): L.append(f"{n}\tPaletRumah\t1 1 1\t{.35 if n=='PaletRumah' else .05}\t{0}")
    elif n in('GambarRumah',): L.append(f'{n}\t{n}\t1 1 1\t.1\t0')
    elif n=='DaunLebar': L.append(f'{n}\tDaunPisang\t1 1 1\t.3\t0')
    elif n=='Kelambu': L.append(f'{n}\t-\t{sr((.85,.84,.78))}\t.05\t2')
    elif n[:5]=='Motif': L.append(f'{n}\t{n}\t1 1 1\t.05\t0')
    else: print('LAMA',n)
open('bahan.txt','w').write('\n'.join(L)); open('tabrakan.txt','w').write('\n'.join(tab)); print('SEGITIGA',jml,'bahan',len(L),'tabrakan',len(tab))
import numpy as np
C=np.zeros((128,128,4),'f4'); C[...,3]=1
W={**{k:WARNA[k][0] for k in PAL},'KacaTerang':(.012,.020,.035),'Cermin':(.17,.20,.22),'Krom':(.36,.36,.37),'LampuKecil':(.75,.50,.22)}
for q,k in enumerate(PAL): r,c=divmod(q,4); C[128-(r+1)*32:128-r*32,c*32:(c+1)*32,:3]=[(12.92*v if v<.0031308 else 1.055*v**(1/2.4)-.055) for v in W[k]]
im=bpy.data.images.new('pal',128,128); im.pixels.foreach_set(C.ravel()); im.filepath_raw=os.path.abspath('texu/PaletRumah_warna.png'); im.file_format='PNG'; im.save()
bpy.ops.wm.save_as_mainfile(filepath='ekspor.blend')
