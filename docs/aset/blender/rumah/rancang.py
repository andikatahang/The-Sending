# Rancangan ulang rumah keluarga: denah, pintu, dan benda cerita tetap; pelapis dan isi rumah baru. Koordinat = Unity lokal rumah (ux, y, uz).
import sys, os, re
bpy=__import__('bpy'); bpy.ops.wm.open_mainfile(filepath='dasar.blend')
exec(open('D:/The Sending/docs/aset/blender/ringan.py',encoding='utf-8').read())
for h in 'abcde': exec(compile(open(DIR+f'model_{h}.py',encoding='utf-8').read(),h,'exec'))
S=bpy.context.scene; HERE=os.path.abspath('.')+'/'
O={int(o.name[:4]):o for o in bpy.data.objects if o.name[:4].isdigit()}
for o in O.values(): o.data.transform(o.matrix_world); o.matrix_world=Matrix()
for m in bpy.data.materials:   # tekstur lama dimuat ulang dari folder tex
    k=re.match(r'M(\d+)_',m.name)
    if k and m.use_nodes:
        t=m.node_tree; i=next((x for x in t.nodes if x.type=='TEX_IMAGE'),None); f=HERE+f'tex/{k[1]}.png'
        if os.path.exists(f):
            if not i: i=t.nodes.new('ShaderNodeTexImage'); t.links.new(i.outputs[0],next(x for x in t.nodes if x.type=='BSDF_PRINCIPLED').inputs['Base Color'])
            i.image=bpy.data.images.load(f,check_existing=True)
for k,o in list(O.items()):   # hanya LOD terdekat
    if any(q.material and '_LOD' in q.material.name for q in o.material_slots): O.pop(k); bpy.data.objects.remove(o)
def cari(*k): return [o for o in O.values() if any(q in o.name for q in k)]
def buang(*k):
    for o in cari(*k): O.pop(int(o.name[:4])); bpy.data.objects.remove(o)
buang('BidanWulan','BuSumi','/Laras/','/LarasMalam','/Ibu/','Kertas','AtapEmper','JamDinding','/Kalender/','Luar/Table_and_Chair','/PintuKamarLaras','Raka_','pd4','KerekanM')
# ---------- bahan ----------
def pohon(n):
    m=bpy.data.materials.new('DU_'+n); m.use_nodes=True; t=m.node_tree; return m,t,next(x for x in t.nodes if x.type=='BSDF_PRINCIPLED')
def N(t,j,**k):
    x=t.nodes.new('ShaderNode'+j)
    for a,b in k.items():
        if a.startswith('i_'): x.inputs[int(a[2:]) if a[2:].isdigit() else a[2:].replace('_',' ')].default_value=b
        else: setattr(x,a,b)
    return x
def campur(t,f,a,b,mode='MIX'):
    x=t.nodes.new('ShaderNodeMix'); x.data_type='RGBA'; x.blend_type=mode; q=[s for s in x.inputs if s.enabled]; L=t.links.new
    for s,v in zip(q,(f,a,b)):
        if hasattr(v,'node'): L(v,s)
        else: s.default_value=v if not isinstance(v,tuple) or len(v)==4 else (*v,1)
    return next(s for s in x.outputs if s.enabled)
def ramp(t,x,a,b):
    r=N(t,'MapRange'); r.inputs[1].default_value=a; r.inputs[2].default_value=b; t.links.new(x,r.inputs[0]); return r.outputs[0]
def kusam(t,p,warna,kuat=.35,lembap=True,kasar=.85):
    """noda waktu, lembap di kaki dinding, permukaan sedikit kasar"""
    g=N(t,'NewGeometry'); a=N(t,'TexNoise',i_Scale=1.1,i_Detail=6.,i_Roughness=.62); t.links.new(g.outputs[0],a.inputs[0]); gelap=campur(t,1.,warna,(.60,.55,.46),'MULTIPLY')
    f=N(t,'Math',operation='MULTIPLY',i_1=kuat); t.links.new(ramp(t,a.outputs[0],.42,.72),f.inputs[0]); w=campur(t,f.outputs[0],warna,gelap)
    if lembap:
        z=N(t,'SeparateXYZ'); t.links.new(g.outputs[0],z.inputs[0]); q=N(t,'Math',operation='MULTIPLY_ADD',i_1=.9,i_2=0.); t.links.new(a.outputs[0],q.inputs[0]); r=N(t,'Math',operation='SUBTRACT'); t.links.new(q.outputs[0],r.inputs[0]); t.links.new(z.outputs[2],r.inputs[1])
        e=N(t,'Math',operation='MULTIPLY',i_1=.55); t.links.new(ramp(t,r.outputs[0],.12,.50),e.inputs[0]); w=campur(t,e.outputs[0],w,campur(t,1.,warna,(.42,.40,.33),'MULTIPLY'))
    t.links.new(w,p.inputs['Base Color']); p.inputs['Roughness'].default_value=kasar; b=N(t,'TexNoise',i_Scale=55.,i_Detail=3.); t.links.new(g.outputs[0],b.inputs[0]); u=N(t,'Bump',i_Strength=.18,i_Distance=.01); t.links.new(b.outputs[0],u.inputs['Height']); t.links.new(u.outputs[0],p.inputs['Normal'])
def cat(n,rgb,**k): m,t,p=pohon(n); kusam(t,p,(*rgb,1),**k); BAHAN[n]=(1,.8,0)
def ubin(n,a,b,uk,nat=(.10,.095,.085),tn=.005,kasar=.28,geser=0,bump=.35,**k):
    m,t,p=pohon(n); BAHAN[n]=(1,.3,0); uw,ut=uk if isinstance(uk,tuple) else (uk,uk); g=N(t,'NewGeometry'); z=N(t,'SeparateXYZ'); t.links.new(g.outputs[0],z.inputs[0]); nn=N(t,'SeparateXYZ'); t.links.new(g.outputs[3],nn.inputs[0])
    s=N(t,'Math',operation='ADD'); t.links.new(z.outputs[0],s.inputs[0]); t.links.new(z.outputs[1],s.inputs[1]); d=N(t,'CombineXYZ'); t.links.new(s.outputs[0],d.inputs[0]); t.links.new(z.outputs[2],d.inputs[1]); f=N(t,'CombineXYZ'); t.links.new(z.outputs[0],f.inputs[0]); t.links.new(z.outputs[1],f.inputs[1])
    ab=N(t,'Math',operation='ABSOLUTE'); t.links.new(nn.outputs[2],ab.inputs[0]); mx_=N(t,'Mix',data_type='VECTOR'); q=[x for x in mx_.inputs if x.enabled]; t.links.new(ramp(t,ab.outputs[0],.4,.6),q[0]); t.links.new(d.outputs[0],q[1]); t.links.new(f.outputs[0],q[2])
    r=N(t,'TexBrick',offset=geser,squash=1.,i_Scale=1.,i_Mortar_Size=tn,i_Mortar_Smooth=.1,i_Bias=0.,i_Brick_Width=uw,i_Row_Height=ut); r.inputs[1].default_value=(*a,1); r.inputs[2].default_value=(*b,1); r.inputs[3].default_value=(*nat,1); t.links.new(next(x for x in mx_.outputs if x.enabled),r.inputs[0])
    v=N(t,'TexNoise',i_Scale=1.6,i_Detail=5.); t.links.new(g.outputs[0],v.inputs[0]); h=N(t,'Math',operation='MULTIPLY',i_1=.35); t.links.new(ramp(t,v.outputs[0],.45,.75),h.inputs[0]); t.links.new(campur(t,h.outputs[0],r.outputs[0],campur(t,1.,r.outputs[0],(.55,.48,.38),'MULTIPLY')),p.inputs['Base Color'])
    p.inputs['Roughness'].default_value=kasar; u=N(t,'Bump',invert=True,i_Strength=bump,i_Distance=.004); t.links.new(r.outputs[1],u.inputs['Height']); t.links.new(u.outputs[0],p.inputs['Normal'])
def batu(n):
    m,t,p=pohon(n); BAHAN[n]=(1,.8,0); g=N(t,'NewGeometry'); a=N(t,'TexVoronoi',feature='DISTANCE_TO_EDGE',i_Scale=5.2); b=N(t,'TexVoronoi',i_Scale=5.2)
    for x in (a,b): t.links.new(g.outputs[0],x.inputs['Vector'])
    h=N(t,'SeparateColor'); t.links.new(b.outputs[1],h.inputs[0]); w=campur(t,h.outputs[0],(.10,.10,.095),(.30,.27,.22)); t.links.new(campur(t,ramp(t,a.outputs[0],.03,.06),(.50,.47,.40),w),p.inputs['Base Color']); p.inputs['Roughness'].default_value=.8
    u=N(t,'Bump',i_Strength=.8,i_Distance=.02); t.links.new(ramp(t,a.outputs[0],.02,.15),u.inputs['Height']); t.links.new(u.outputs[0],p.inputs['Normal'])
def polos(n,rgb,kasar=.6,logam=0,alfa=1,pijar=0):
    m,t,p=pohon(n); BAHAN[n]=(1,kasar,logam); p.inputs['Base Color'].default_value=(*rgb,1); p.inputs['Roughness'].default_value=kasar; p.inputs['Metallic'].default_value=logam; p.inputs['Alpha'].default_value=alfa
    if pijar: p.inputs['Emission Color'].default_value=(*rgb,1); p.inputs['Emission Strength'].default_value=pijar
def kayucat(n,rgb,kasar=.5):   # cat kayu lama: serat masih terbaca
    m,t,p=pohon(n); BAHAN[n]=(.6,kasar,0); i=N(t,'TexImage'); i.image=bpy.data.images.load(TEK+'Kayu_warna.png',check_existing=True); b=N(t,'RGBToBW'); t.links.new(i.outputs[0],b.inputs[0]); t.links.new(campur(t,ramp(t,b.outputs[0],.02,.16),tuple(c*.62 for c in rgb),rgb),p.inputs['Base Color']); p.inputs['Roughness'].default_value=kasar
import numpy as np
mo=bpy.data.images.load(HERE+'motif.png'); px=np.empty(2048*2048*4,'f4'); mo.pixels.foreach_get(px); px=px.reshape(2048,2048,4)
UKM={0:.55,1:.5,2:.5,3:.6,4:.4,5:.6,11:.8,15:.5}
for i in range(16):
    r,c=divmod(i,4); a=px[2048-(r+1)*512:2048-r*512,c*512:(c+1)*512]; im=bpy.data.images.new(f'motif{i}',512,512); im.pixels.foreach_set(a.ravel()); im.pack(); n=f'Motif{i}'; m,t,p=pohon(n); BAHAN[n]=(UKM.get(i,1),.9,0); x=N(t,'TexImage'); x.image=im
    if i==15:
        g=N(t,'NewGeometry'); s=N(t,'Mapping'); s.inputs['Scale'].default_value=(2,2,2); t.links.new(g.outputs[0],s.inputs[0]); t.links.new(s.outputs[0],x.inputs[0])
    w=N(t,'HueSaturation',i_Saturation=.82,i_Value=.80); t.links.new(x.outputs[0],w.inputs['Color']); t.links.new(w.outputs[0],p.inputs['Base Color']); p.inputs['Roughness'].default_value=.35 if i==15 else .85
cat('Krem',(.66,.58,.42)); cat('HijauTua',(.105,.215,.165),kuat=.25,kasar=.45); cat('BiruMuda',(.36,.49,.56)); cat('BiruTua',(.12,.20,.27),kasar=.5); cat('Kuning',(.66,.50,.29)); cat('CokelatCat',(.26,.14,.08),kasar=.5); cat('Merahmuda',(.66,.40,.42)); cat('Ungu',(.33,.17,.25),kasar=.5)
cat('Kapur',(.62,.60,.53),kuat=.5); cat('AsinTerang',(.47,.58,.44),kuat=.45); cat('Acian',(.29,.275,.245),kuat=.6); cat('PutihPlafon',(.68,.65,.57),kuat=.45,lembap=False)
batu('BatuTempel'); ubin('Tegel',(.40,.37,.31),(.34,.32,.27),.25); ubin('KeramikMarun',(.27,.075,.05),(.22,.06,.042),.3); ubin('KeramikKrem',(.56,.50,.40),(.52,.46,.36),.3); ubin('MosaikBiru',(.16,.33,.40),(.45,.52,.52),.1,nat=(.45,.45,.42),tn=.006); ubin('DindingBiru',(.42,.58,.62),(.38,.55,.60),(.25,.2),nat=(.66,.68,.66),tn=.007)
ubin('UbinDapur',(.60,.57,.48),(.56,.53,.45),.2,nat=(.25,.22,.18)); ubin('Triplek',(.60,.56,.46),(.56,.52,.43),(1.2,1.2),nat=(.10,.05,.025),tn=.03,kasar=.8,bump=.6)
kayucat('KayuHijau',(.075,.20,.125)); kayucat('KayuPutih',(.62,.60,.52)); kayucat('KayuBiru',(.22,.37,.42)); kayucat('Jati',(.30,.145,.06),.45); kayucat('KayuKuning',(.60,.38,.13))
polos('KacaTerang',(.80,.88,.95),.2,pijar=1.6); polos('Plastikbiru',(.05,.20,.42),.4); polos('Plastikmerah',(.45,.05,.04),.4); polos('Plastikhijau',(.08,.30,.16),.4); polos('Plastikputih',(.62,.62,.58),.45); polos('Kelambu',(.85,.84,.78),.9,alfa=.42); polos('Renda',(.75,.72,.64),.9); polos('Cermin',(.75,.8,.8),.03,1); polos('Hitam',(.012,.012,.013),.45); polos('Krom',(.6,.6,.6),.18,1); polos('LampuKecil',(1,.62,.25),.5,pijar=9); polos('Busa',(.33,.05,.05),.9); polos('Handuk',(.12,.32,.38),1); polos('Merahcat',(.33,.03,.025),.22); polos('Kulitjok',(.02,.018,.017),.5)
# sambungkan bahan lama yang memakai tekstur yang sama; daun memakai alfa
for m in list(bpy.data.materials):
    k=re.match(r'M\d+_DU_(\w+)$',m.name)
    if k and k[1] in BAHAN and os.path.exists(TEK+k[1]+'_warna.png'): m.user_remap(bahan(k[1])); continue
    if re.match(r'M\d+_',m.name) and re.search('eaves|LOD|grass|Hydr',m.name) and m.use_nodes:
        t=m.node_tree; i=next((x for x in t.nodes if x.type=='TEX_IMAGE'),None); p=next(x for x in t.nodes if x.type=='BSDF_PRINCIPLED')
        if i: t.links.new(i.outputs[1],p.inputs['Alpha'])
def mat(n): return bpy.data.materials.get('DU_'+n) or bahan(n)
# ---------- pelapis dinding, lantai, plafon ----------
def ruang(x,z):
    if x<-7 or x>8.5 or z<0: return 'luar'
    if z>13.5: return 'belakang'
    if z<9.5: return ('raka' if z<5.5 else 'ibu') if x<-3 else 'tengah' if x<4.5 else 'mandi' if z<5.5 else 'laras'
    return 'dapur' if x<4.5 else 'gudang'
DIND=dict(luar=('BatuTempel','AsinTerang'),belakang=('Acian','Gedek'),raka=('BiruTua','BiruMuda'),ibu=('CokelatCat','Kuning'),laras=('Ungu','Merahmuda'),tengah=('HijauTua','Krem'),mandi=('DindingBiru','Kapur'),dapur=('UbinDapur','Kapur'),gudang=('Acian','PlesterBata'))
LANT=dict(tengah='Tegel',raka='KeramikKrem',ibu='Tegel',laras='KeramikKrem',mandi='MosaikBiru',dapur='Acian',gudang='Acian'); PLAF=dict(dapur='Gedek',gudang='Gedek',mandi='PutihPlafon')
def lapis(o,fn,ysel=()):
    me=o.data; bm=bmesh.new(); bm.from_mesh(me)
    for co,no in [((3,0,0),(1,0,0)),((-4.5,0,0),(1,0,0)),((1.5,0,0),(1,0,0)),((-3,0,0),(1,0,0)),((0,-5.5,0),(0,1,0)),((0,-9.5,0),(0,1,0)),((0,-2.5,0),(0,1,0)),((0,-7,0),(0,1,0))]+[((0,0,y),(0,0,1)) for y in ysel]: bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=co,plane_no=no)
    bm.normal_update(); uv=bm.loops.layers.uv.verify(); me.materials.clear(); nm=[]
    for f in bm.faces:
        c=f.calc_center_median(); n=f.normal; k=fn(-c.x-n.x*.16,-c.y-n.y*.16,c.z,n)
        if k not in nm: nm.append(k); me.materials.append(mat(k))
        f.material_index=nm.index(k); u=BAHAN[k][0]
        for l in f.loops: q=l.vert.co; l[uv].uv=((q.x/u,q.y/u) if abs(n.z)>.7 else ((q.y if abs(n.x)>.7 else q.x)/u,q.z/u))
    bm.to_mesh(me); bm.free()
    for a in ('custom_normal','sharp_edge','sharp_face'):
        if a in me.attributes: me.attributes.remove(me.attributes[a])
    me.shade_flat()
for o in [o for o in O.values() if re.search(r'RumahKeluarga/(Dinding|DindingLoteng|AmbangPintuBelakang)$',o.name)]:   # ujung dinding tidak sebidang dengan dinding lain
    P=o.data.vertices; X=[-v.co.x for v in P]; Z=[-v.co.y for v in P]; rx=max(X)-min(X)>max(Z)-min(Z) or max(Z)-min(Z)<.2
    for v in P:
        a=-v.co.x if rx else -v.co.y; 
        if not rx and (min(X)<-6.9 or max(X)>8.5): v.co.y=-min(13.425,max(.075,a)); continue
        if rx and (min(Z)<0 or max(Z)>13.5) and (a<-6.9 or a>8.4): continue
        for q in ((-7,-3,4.5,8.5) if rx else (0,5.5,9.5,13.5)):
            if abs(abs(a-q)-.075)<.02: a=q
        if rx: v.co.x=-a
        else: v.co.y=-a
def fd(x,z,y,n):
    r=ruang(x,z); b=1.5 if r=='mandi' else .95; return DIND[r][y>b]
for o in [o for o in O.values() if re.search(r'RumahKeluarga/(Dinding|DindingLoteng|AmbangPintuBelakang)$',o.name)]: lapis(o,fd,(.95,1.5))
for o in cari('DindingMandi'): lapis(o,lambda *a:'DindingBiru')
for o in cari('SisiBarat','SisiTimur'): lapis(o,lambda *a:'AsinTerang')
def fl(x,z,y,n):
    if n.z<.5: return 'Semen'
    return 'Motif15' if -1.5<x<3 and 2.5<z<7 else LANT.get(ruang(x,z),'Semen')
for o in cari('/Lantai','LantaiDapur','LantaiMandi'): lapis(o,fl)
for o in cari('LantaiEmper'): lapis(o,lambda *a:'KeramikMarun')
for o in cari('/Plafon','TutupLubangPlafon'): lapis(o,lambda x,z,y,n: 'KayuGelap' if n.z>-.5 else PLAF.get(ruang(x,z),'Triplek'))
def ganti(n,*k):
    for o in cari(*k): o.data.materials.clear(); o.data.materials.append(mat(n))
ganti('KayuHijau','Bingkai','Kusen_','window_Wooden'); ganti('KayuPutih','pf2'); ganti('Plastikputih','Wastafel')
for o in cari('PintuKamar','PintuDepan','PintuGudang','PintuBelakang'):
    if 'Kusen' not in o.name:
        for i,s in enumerate(o.material_slots):
            if s.material and 'Wood027' in s.material.name: o.data.materials[i]=mat('Jati')
# ---------- perabot dan isi ----------
BARU=[]
def T(n,ux,y,uz,yaw=0,sk=1,sudut=40): s=Model(n,1,sudut); s.di((-ux,y,uz),(0,yaw,0),sk); BARU.append(s); return s
def pakai(id,ux,y,uz,yaw=0,sk=1):
    for q in (lambda r: r if isinstance(r,list) else [r])(DAFTAR[id][0]()): o=q.jadi(); o.location=B((-ux,y,uz)); o.rotation_euler=(0,0,math.radians(yaw)); o.scale=(sk,)*3
def gmb(s,q4,m): s.muka([s.p(q) for q in q4],m,[(0,0),(1,0),(1,1),(0,1)])
def bingkai(n,ux,y,uz,yaw,w,h,m,b='KayuGelap',t=.03):
    s=T(n,ux,y,uz,yaw); gmb(s,[(-w/2,-h/2,.012),(w/2,-h/2,.012),(w/2,h/2,.012),(-w/2,h/2,.012)],m)
    if b:
        for a in (-1,1): s.kotak((a*(w/2+t/2),0,.012),(t,h+2*t,.024),b); s.kotak((0,a*(h/2+t/2),.012),(w,t,.024),b)
def kain(s,x0,x1,y0,y1,z,m,lip=7,dalam=.03,susut=1.,dua=True):
    """kain tergantung berlipit"""
    def f(u,v): a=x0+(x1-x0)*(u if susut==1 else (u-.5)*(susut+(1-susut)*v**2)+.5); return (a,y0+(y1-y0)*v,z+dalam*sin(u*lip*tau)*(1-.5*v))
    k=BAHAN[m][0]; w=abs(x1-x0)*1.5/k; h=(y1-y0)/k; s.lembar(f,lip*6,6,m,dua,uv=lambda u,v:(u*w,v*h))
def gorden(ux,uz,yaw,m,w=1.0,y0=.72,y1=2.08):
    s=T('Gorden',ux,0,uz,yaw); s.tabung((-w/2-.18,y1,.07),(w/2+.18,y1,.07),.011,.011,8,'KayuGelap')
    for a in (-1,1): kain(s,a*(w/2+.12),a*(w/2-.20),y0,y1,.07,m,4,.024)
    kain(s,-w/2-.12,w/2+.12,y1-.24,y1+.02,.10,m,11,.02)
def jendela(ux,uz,yaw,m=None,w=1.0,h=1.05,y=.92):
    """hanya tampilan: ditempel pada dinding utuh. m = motif gorden (dalam), None = daun krepyak (luar)"""
    s=T('Jendela',ux,y,uz,yaw)
    for a in (-1,1): s.kotak((a*w/2,h/2,.02),(.07,h+.07,.05),'KayuHijau'); s.kotak((0,h/2+a*h/2,.02),(w,.07,.05),'KayuHijau')
    if m:
        gmb(s,[(-w/2,0,.006),(w/2,0,.006),(w/2,h,.006),(-w/2,h,.006)],'KacaTerang'); s.kotak((0,h/2,.015),(.05,h,.03),'KayuHijau')
        for i in (1,2,3): s.kotak((0,h*i/4,.012),(w,.022,.02),'KayuHijau')
        gorden(ux,uz,yaw,m,w)
    else:
        s.kotak((0,-.06,.05),(w+.16,.05,.12),'Semen')
        for a in (-1,1):
            for q in (.03,w/2-.06): s.kotak((a*q,h/2,.03),(.055,h-.06,.03),'KayuHijau')
            for i in range(13): s.kotak((a*w/4,.07+i*(h-.14)/12,.03),(w/2-.10,.062,.008),'KayuHijau',rot=(-38,0,0))
            gmb(s,[(a*w/4-w/4,0,.008),(a*w/4+w/4,0,.008),(a*w/4+w/4,h,.008),(a*w/4-w/4,h,.008)],'Hitam')
def angin(ux,uz,yaw,w=.95):
    s=T('LubangAngin',ux,2.42,uz,yaw); gmb(s,[(-w/2,-.15,.004),(w/2,-.15,.004),(w/2,.15,.004),(-w/2,.15,.004)],'Hitam')
    for a in (-1,1): s.kotak((a*w/2,0,.018),(.045,.345,.036),'KayuHijau'); s.kotak((0,a*.15,.018),(w,.045,.036),'KayuHijau')
    n=9
    for i in range(1,n): s.kotak((-w/2+w*i/n,0,.014),(.022,.28,.022),'KayuHijau',rot=(0,0,0))
    for i in range(n-1): s.kotak((-w/2+w*(i+1)/n,0,.016),(.05,.05,.02),'KayuKuning',rot=(0,0,45))
for u,z,y in ((-2.92,1.93,-90),(-3.08,1.93,90),(-2.92,7.44,-90),(-3.08,7.44,90),(4.42,1.94,90),(4.58,1.94,-90),(4.42,7.44,90),(4.58,7.44,-90),(4.42,11.45,90),(0,.08,0),(-4,13.42,180),(0,9.42,180),(0,9.58,0)): angin(u,z,y)
# panel timbul pada daun pintu
def panel(ux,uz,yaw):
    s=T('PanelPintu',ux,0,uz,yaw)
    for y0,y1 in ((.18,.92),(1.08,1.86)):
        for a in (-1,1):
            c=a*.215; w,h=.29,y1-y0; s.kotak((c,(y0+y1)/2,.004),(w,h,.012),'Jati')
            for b in (-1,1): s.kotak((c+b*w/2,(y0+y1)/2,.009),(.028,h+.028,.020),'Jati'); s.kotak((c,(y0+y1)/2+b*h/2,.009),(w,.028,.020),'Jati')
for (x0,x1),z in (((-3.035,-2.99),1.935),((-3.035,-2.99),7.435),((4.465,4.51),1.935),((4.465,4.51),7.435),((4.465,4.51),11.435)): panel(x0,z,90); panel(x1,z,-90)
panel(.015,-.035,180); panel(.015,.005,0); panel(-4.035,13.49,180); panel(-4.035,13.54,0)
def lis(u0,z0,u1,z1,yaw,y,m,t=.05,d=.018):
    L=math.hypot(u1-u0,z1-z0); s=T('Lis',(u0+u1)/2,y,(z0+z1)/2,yaw); s.kotak((0,0,d/2),(L,t,d),m)
def kel(x0,z0,x1,z1,pintu,mb,ma,yb=.95):
    """lis batas cat dan lis plafon keliling ruangan; pintu = daftar (sisi, a, b) yang dilewati lis bawah"""
    for sisi,(a0,a1) in dict(S=(x0,x1),U=(x0,x1),B=(z0,z1),T=(z0,z1)).items():
        P=lambda a: dict(S=(a,z0,0),U=(a,z1,180),B=(x0,a,-90),T=(x1,a,90))[sisi]
        lis(*P(a0)[:2],*P(a1)[:2],P(a0)[2],2.965,ma,.07,.03); g=sorted((a,b) for q,a,b in pintu if q==sisi); e=a0
        for a,b in g+[(a1,a1)]:
            if a-e>.05: lis(*P(e)[:2],*P(a)[:2],P(e)[2],yb,mb); lis(*P(e)[:2],*P(a)[:2],P(e)[2],.05,mb,.10,.012)
            e=b
kel(-2.92,.07,4.42,9.43,[('S',-1.95,-.75),('S',-.55,.55),('S',.75,1.95),('S',2.75,3.05),('U',-.58,.58),('B',1.40,2.47),('B',6.90,7.97),('T',1.40,2.47),('T',6.90,7.97)],'KayuGelap','KayuGelap')
kel(-6.92,.07,-3.08,5.42,[('S',-5.2,-4),('T',1.40,2.47)],'KayuPutih','KayuPutih'); kel(-6.92,5.58,-3.08,9.43,[('T',6.90,7.97),('B',6.9,8.1)],'KayuGelap','KayuGelap'); kel(4.58,5.58,8.43,9.43,[('B',6.90,7.97),('T',7.7,8.9)],'KayuPutih','KayuPutih')
# jendela tambahan (tampilan) dan gorden jendela depan
for x,m in ((-4.6,'Motif2'),(-1.35,'Motif0'),(1.35,'Motif0')): gorden(x,.075,0,m)
jendela(-6.92,7.5,-90,'Motif0'); jendela(-7.08,7.5,90); jendela(8.43,8.3,90,'Motif1'); jendela(8.57,8.3,-90); jendela(-2,13.43,180,'Motif5'); jendela(-2,13.57,0); jendela(1.2,13.43,180,'Motif5'); jendela(1.2,13.57,0); jendela(8.57,3,-90)
def buku(s,c,n,arah='rebah'):
    y=c[1]; W=('p:biru','p:merah','KulitBuku','p:hijau','p:kuningtelur','p:abu')
    for i in range(n):
        t=s.r.uniform(.018,.035); m=W[s.r.randrange(6)]
        if arah=='rebah': s.kotak((c[0]+s.r.uniform(-.01,.01),y+t/2,c[2]),(.21,t-.002,.15),m,rot=(0,s.r.uniform(-12,12),0)); y+=t
        else: h=s.r.uniform(.17,.24); s.kotak((c[0]+(y-c[1]),c[1]+h/2,c[2]),(t-.002,h,.15),m); y+=t
def botol(s,x,y,z,h,r,m,t='p:merah'): s.di0((x,y,z),(0,0,0)); s.putar([(r,0),(r,h*.62),(r*.42,h*.78),(r*.42,h*.9)],10,m,(1,1)); s.putar([(r*.5,h*.88),(r*.5,h)],8,t,(0,1))
def B0(s,fn): t=s.T.copy(); fn(); s.T=t
def pot(ux,uz,r=.16,h=.26,jenis='lidah',y=0,m='Terakota'):
    s=T('Pot',ux,y,uz,random.Random(ux*7+uz).uniform(0,360)); s.putar([(r*.66,0),(r*.95,h*.86),(r*1.1,h*.86),(r*1.1,h),(r*.92,h),(r*.88,h*.86)],14,m,(1,0)); s.putar([(r*.9,h*.86),(0,h*.89)],14,'TanahHitam'); R=s.r
    if jenis=='lidah':
        for i in range(11):
            a=R.uniform(0,tau); q=R.uniform(.1,.62)*r; H=R.uniform(.38,.68); mr=R.uniform(.02,.12); x,z=q*cos(a),q*sin(a); w=R.uniform(.022,.034); s.lembar(lambda u,v,x=x,z=z,a=a,H=H,mr=mr,w=w:(x+mr*cos(a)*v*v-sin(a)*(u-.5)*2*w*(1-v**3),h*.85+H*v,z+mr*sin(a)*v*v+cos(a)*(u-.5)*2*w*(1-v**3)),1,4,'LidahMertua',True,uv=lambda u,v:(u,v))
    elif jenis=='kuping':
        for i in range(12):
            a=R.uniform(0,tau); H=R.uniform(.25,.62); d=R.uniform(.12,.30); c=V((d*cos(a),h+H,d*sin(a))); s.pipa([(0,h*.85,0),(c.x*.4,h+H*.7,c.z*.4),tuple(c)],.006,5,'p:hijau'); f=V((cos(a),-.5,sin(a))).normalized(); g=V((-sin(a),0,cos(a))); L=R.uniform(.20,.30); s.lembar(lambda u,v:tuple(c+f*L*(v-.15)+g*(u-.5)*L*1.0*sin(pi*min(1,.12+v*.88))**.7+V((0,.02*sin(pi*u),0))),4,5,'DaunPisang',True,uv=lambda u,v:(u,v))
    else:
        for i in range(26):
            a=R.uniform(0,tau); b=R.uniform(.1,1.2); q=V((cos(a)*cos(b),sin(b),sin(a)*cos(b)))*R.uniform(.12,.3); s.kartu((q.x,h+.14+q.y,q.z),(.24*-sin(a),0,.24*cos(a)),(0,.24,0) if b<.8 else (.24*cos(a),.05,.24*sin(a)),0,pusat=(0,h+.1,0))
        for i in range(9 if jenis=='bunga' else 0): a=R.uniform(0,tau); s.bola((.26*cos(a),h+R.uniform(.12,.42),.26*sin(a)),.032,7,4,R.choice(('p:merah','p:kelopak','p:kuningbunga')))
def kipas(ux,uz,yaw,H=1.15):
    s=T('Kipas',ux,0,uz,yaw); s.putar([(.20,0),(.20,.025),(.05,.05)],18,'Plastikputih',(1,1)); s.tabung((0,.04,0),(0,H,0),.016,.013,10,'Krom'); s.tabung((0,H,-.12),(0,H,.02),.055,.05,12,'Plastikputih')
    for r in (.21,.14,.07):
        for z in (.03,.12): s.pipa([(r*sin(tau*i/28),H+r*cos(tau*i/28),z) for i in range(28)],.0028,5,'Krom',True)
    for i in range(20): a=tau*i/20; s.pipa([(0,H,.13),(.14*sin(a),H+.14*cos(a),.125),(.215*sin(a),H+.215*cos(a),.075),(.14*sin(a),H+.14*cos(a),.025)],.0018,4,'Krom')
    for i in range(3): a=tau*i/3; s.lembar(lambda u,v,a=a:((.03+.15*v)*sin(a+(u-.5)*1.0),H+(.03+.15*v)*cos(a+(u-.5)*1.0),.075+(u-.5)*.04),4,2,'Plastikbiru',True)
def bantal(s,c,u,m,rot=(0,0,0)): t=s.T.copy(); s.di0(c,rot); s.bola((0,0,0),(u[0]/2,u[1]/2,u[2]/2),16,6,m,pangkat=.45); s.T=t
def jaket(s,x,y,z,m,w=.42,h=.62): s.pipa([(x,y+.05,z+.02),(x,y,z+.05)],.006,6,'Karat'); s.pipa([(x-w*.42,y-.10,z+.05),(x,y-.01,z+.05),(x+w*.42,y-.10,z+.05)],.008,6,'Kayu'); s.lembar(lambda u,v:(x+(u-.5)*w*(1-.35*v**4)+.0,y-.02-h*(1-v)-(abs(u-.5)*.22 if v>.99 else 0),z+.05+.035*sin(pi*u)+.012*sin(u*15)),12,6,m,True)
def gantungan(ux,y,uz,yaw,isi):
    s=T('Gantungan',ux,y,uz,yaw); w=.32*len(isi)+.1; s.kotak((0,0,.012),(w,.07,.024),'Kayu')
    for i,m in enumerate(isi):
        x=-w/2+.21+.32*i
        if m=='caping': t=s.T.copy(); s.di0((x,-.12,.06),(82,0,0)); s.putar([(.24,0),(.03,.13),(0,.14)],18,'Rotan'); s.T=t
        else: jaket(s,x,0,0,m,.36,s.r.uniform(.5,.75))
def dus(s,c,u,m='Kardus',rot=0): s.kotak((c[0],c[1]+u[1]/2,c[2]),u,m,rot=(0,rot,0)); s.kotak((c[0],c[1]+u[1]+.001,c[2]),(u[0],.002,.05),'Kertas',rot=(0,rot,0))
def ember(ux,uz,m='Plastikbiru',r=.15,h=.26,y=0,isi=None):
    s=T('Ember',ux,y,uz); s.putar([(r*.75,0),(r,h),(r*1.06,h),(r*1.06,h-.02)],18,m,(1,0)); s.putar([(r*.70,.01),(r*.96,h)][::-1],18,m); s.pipa([(r*cos(a),h-.01+.0+.13*sin(a),0) for a in [pi*i/12 for i in range(13)]],.004,5,'Krom')
    if isi: s.putar([(r*.95,h*.86),(0,h*.88)],16,isi)
def rakkayu(ux,uz,yaw,w,d,h,n,m='KayuTua'):
    s=T('Rak',ux,0,uz,yaw)
    for x in (-1,1):
        for z in (-1,1): s.kotak((x*(w/2-.02),h/2,z*(d/2-.02)),(.04,h,.04),m)
    ys=[.12+(h-.16)*i/(n-1) for i in range(n)]
    for y in ys: s.kotak((0,y,0),(w,.022,d),m)
    return s,[y+.011 for y in ys]
def toples(s,x,y,z,m,r=.05,h=.12): s.di0((x,y,z),(0,0,0)); s.putar([(r*.92,.003),(r*.92,h*.75),(0,h*.76)],12,m); s.putar([(r,0),(r,h),(r*.7,h*1.04)],12,'Kaca'); s.putar([(r*.85,h),(r*.85,h*1.2),(0,h*1.22)],12,'Plastikmerah')
def Tp(s,*a): t=s.T.copy(); toples(s,*a); s.T=t
def Bt(s,*a): t=s.T.copy(); botol(s,*a); s.T=t
def gelas(s,x,y,z,m='p:teh'): t=s.T.copy(); s.di0((x,y,z),(0,0,0)); s.putar([(.028,.004),(.033,.075),(0,.076)],12,m); s.putar([(.031,0),(.037,.10)],12,'Kaca'); s.T=t
# -- teras dan muka rumah
s=T('AtapTeras',0,0,0); s.lembar(lambda u,v:(-4.6+9.2*u,2.95-.62*v+.028*abs(sin(u*pi*40)),.02-2.62*v),160,8,'Genteng',True,mat2='KayuTua',tebal=.03); 
for i in range(10): s.kotak((-4.4+i*.978,2.60,-1.28),(.05,.07,2.62),'KayuTua',rot=(-13.3,0,0))
s.kotak((0,2.30,-2.62),(9.24,.17,.03),'KayuHijau')
for x in (-4.6,4.6): s.kotak((x,2.62,-1.3),(.03,.16,2.68),'KayuHijau',rot=(-13.3,0,0))
for i in range(46): x=-4.5+i*.2; s.pelat([(x-.09,2.22),(x,2.12),(x+.09,2.22)],(-2.635,-2.61),'KayuKuning' if i%2 else 'KayuPutih')
for x in (-3.9,-1.6,1.6,3.9): q=T('Umpak',x,0,-1.9); q.putar([(.24,0),(.24,.10),(.17,.34),(.19,.38)],4,'KeramikMarun',(0,1),fase=pi/4); q.kotak((0,2.42,0),(.30,.12,.30),'KayuPutih')
def kursirotan(ux,uz,yaw,y=.03):
    s=T('KursiRotan',ux,y,uz,yaw,1,60)
    for x in (-.27,.27):
        s.pipa([(x,0,.26),(x,.40,.27),(x*1.06,.62,.24),(x*1.1,.66,0),(x*1.08,.66,-.20)],.016,7,'BambuKuning'); s.pipa([(x,0,-.26),(x,.40,-.24),(x*1.05,.95,-.34)],.016,7,'BambuKuning'); s.tabung((x,.12,.26),(x,.12,-.25),.010,.010,6,'BambuKuning')
    for z,y_ in ((.27,.38),(-.24,.38),(.26,.12)): s.tabung((-.27,y_,z),(.27,y_,z),.013,.013,6,'BambuKuning')
    s.lembar(lambda u,v:(-.27+.54*u,.40-.025*sin(pi*u)*sin(pi*v),.28-.52*v),6,6,'Rotan',True); s.lembar(lambda u,v:((-.27+.54*u)*(1+.06*v),.42+.55*v+.05*sin(pi*u)*v,-.23-.11*v-.03*sin(pi*u)),6,6,'Rotan',True); bantal(s,(0,.43,.03),(.44,.09,.42),'Motif0')
kursirotan(2.35,-.62,170); kursirotan(3.55,-.62,190)
s=T('MejaTeras',2.95,.03,-.62); s.putar([(.24,.50),(.24,.52)],18,'Rotan',(1,1)); 
for i in range(4): a=tau*i/4+.4; s.tabung((.20*cos(a),0,.20*sin(a)),(.14*cos(a),.50,.14*sin(a)),.012,.012,6,'BambuKuning')
gelas(s,.06,.52,.05,'p:kopi'); s.kotak((-.08,.527,-.04),(.22,.008,.16),'Motif14',rot=(0,20,0))
pakai('A16',-2.75,.03,-.5,180,1)
for x,z,j in ((-3.95,-2.5,'bunga'),(-3.2,-2.55,'lidah'),(-2.3,-2.5,'kuping'),(2.2,-2.5,'lidah'),(3.0,-2.55,'bunga'),(3.9,-2.5,'kuping'),(1.15,-2.45,'bunga'),(-1.15,-2.45,'bunga')): pot(x,z,.17,.27,j,m='Terakota' if x*z%2<1 else 'TerakotaKendi' if 'TerakotaKendi' in BAHAN else 'Semen')
s=T('Keset',0,.031,-.55); s.kotak((0,.008,0),(.75,.016,.45),'Ijuk')
def sandal(ux,uz,yaw,m,y=.03):
    s=T('Sandal',ux,y,uz,yaw)
    for x in (-.06,.06): s.pelat([(x+.045*sin(a)*(1 if cos(a)>0 else .8),.125*cos(a)) for a in [-tau*i/14 for i in range(14)]][::-1],(0,.016),'Hitam','y',matsisi=m); s.pipa([(x-.038,.016,0),(x,.045,-.05),(x,.018,-.075)],.006,5,m); s.pipa([(x+.038,.016,0),(x,.045,-.05)],.006,5,m)
sandal(-.55,-.95,10,'Plastikbiru'); sandal(.42,-1.05,-14,'Plastikmerah'); sandal(.75,-.85,30,'Plastikhijau')
s=T('SangkarBurung',-2.75,1.72,-1.35); s.pipa([(0,.44,0),(0,.62,0)],.004,5,'Karat'); s.putar([(.17,0),(.17,.03)],18,'Jati',(1,1)); s.putar([(.17,.27),(.175,.285)],18,'Jati')
for i in range(22): a=tau*i/22; s.pipa([(.165*cos(a),.03,.165*sin(a)),(.165*cos(a),.28,.165*sin(a)),(.11*cos(a),.39,.11*sin(a)),(0,.45,0)],.0025,4,'BambuKuning')
s.tabung((-.16,.14,0),(.16,.14,0),.006,.006,5,'Kayu'); s.bola((.02,.185,0),(.03,.036,.055),10,6,'p:abu'); s.bola((.02,.225,.04),.021,8,5,'p:abu'); s.tabung((.02,.222,.058),(.02,.22,.08),.006,.001,5,'p:kuningtelur')
s=T('MeteranListrik',2.28,1.75,-.08,180); s.kotak((0,0,.05),(.20,.30,.10),'Plastikputih',tumpul=.015); s.kotak((0,.05,.102),(.13,.07,.006),'Kaca'); s.kotak((0,.05,.1005),(.12,.06,.002),'Hitam'); s.kotak((0,-.08,.103),(.10,.06,.008),'Plastikbiru'); s.tabung((0,.15,.04),(0,1.1,.04),.010,.010,6,'Plastikputih')
bingkai('NomorRumah',-.0,2.28,-.09,180,.42,.16,'KayuPutih','KayuHijau')
bpy.data.curves.new('nr','FONT'); f=bpy.data.curves['nr']; f.body='RT 03 / RW 01   No. 7'; f.size=.042; f.align_x='CENTER'; f.align_y='CENTER'; f.materials.append(mat('Hitam')); o=bpy.data.objects.new('nr',f); S.collection.objects.link(o); o.location=B((0,2.28,-.106)); o.rotation_euler=(pi/2,0,0)
def motor(ux,uz,yaw):
    s=T('MotorBebek',ux,0,uz,yaw,1,50)   # depan ke +z
    for z in (-.60,.62):
        c=(0,.28,z); s.pipa([(0,.28+.245*sin(tau*i/24),z+.245*cos(tau*i/24)) for i in range(24)],.037,8,'Hitam',True); s.pipa([(0,.28+.20*sin(tau*i/24),z+.20*cos(tau*i/24)) for i in range(24)],.013,6,'Krom',True); s.tabung((-.06,.28,z),(.06,.28,z),.045,.045,12,'Krom')
        for i in range(14): a=tau*i/14; s.tabung((.02*(-1)**i,.28,z),(0,.28+.2*sin(a),z+.2*cos(a)),.0025,.0025,4,'Krom')
        s.lembar(lambda u,v:((v-.5)*.12*(1-.0*u),.28+.31*sin(pi*(.12+.72*u))+.012*sin(pi*v),z+(.31*cos(pi*(.12+.72*u)))*(1 if z<0 else -1)*-1),12,4,'Merahcat' if z>0 else 'Hitam',True)
    for x in (-.075,.075): s.tabung((x,.28,.62),(x*.7,.86,.42),.02,.022,8,'Krom'); s.tabung((x*1.5,.28,-.60),(x*1.5,.66,-.52),.026,.022,8,'Krom'); s.kotak((x*1.2,.28,-.36),(.022,.045,.5),'Hitam')
    P=lambda z,y,w,h:[(w*sin(tau*i/12),y+h*cos(tau*i/12),z) for i in range(12)]
    s.loft([P(-.98,.70,.03,.03),P(-.85,.68,.085,.06),P(-.5,.62,.13,.10),P(-.15,.56,.12,.11),P(.10,.46,.07,.07)],'Merahcat',(1,1)); s.loft([P(-.86,.755,.09,.03),P(-.5,.755,.145,.045),P(-.10,.72,.12,.045),P(0,.70,.05,.03)],'Kulitjok',(1,1)); s.kotak((0,.34,.0),(.18,.20,.34),'Seng',tumpul=.04); s.tabung((.13,.30,.1),(.15,.33,-.75),.03,.045,10,'Krom')
    s.lembar(lambda u,v:((u-.5)*(.44-.10*v),.30+.52*v,.36+.08*v-.10*(2*u-1)**2),8,6,'Merahcat',True,mat2='Hitam'); s.kotak((0,.30,.14),(.34,.03,.40),'Hitam'); s.loft([P(.40,.92,.10,.09),P(.52,.93,.10,.085),P(.575,.92,.07,.06)],'Merahcat',(1,1)); s.bola((0,.925,.55),(.07,.055,.04),12,6,'Plastikputih'); s.pipa([(-.34,.98,.26),(-.2,1.0,.36),(0,.97,.42),(.2,1.0,.36),(.34,.98,.26)],.013,7,'Hitam')
    for x in (-1,1): s.pipa([(x*.2,1.0,.36),(x*.27,1.18,.34)],.005,5,'Krom'); s.bola((x*.28,1.20,.34),(.055,.035,.012),10,5,'Hitam')
    s.tabung((-.12,.28,-.1),(-.24,.0,-.05),.012,.012,6,'Krom'); gmb(s,[(-.09,.50,-.99),(.09,.50,-.99),(.09,.58,-.97),(-.09,.58,-.97)][::-1],'Hitam')
motor(-5.55,-1.55,205)
# halaman
s=T('Halaman',0,0,0); s.lembar(lambda u,v:(-400+800*u,-.024+(-.0),-400+800*v) ,2,2,'Tanah')
m,t,p=pohon('HalamanRumput'); BAHAN['HalamanRumput']=(1,1,0)
g=N(t,'NewGeometry'); a=N(t,'TexNoise',i_Scale=.45,i_Detail=8.,i_Roughness=.7); t.links.new(g.outputs[0],a.inputs[0]); I=[]
for q in ('Tanah','Rumput'): x=N(t,'TexImage'); x.image=bpy.data.images.load(TEK+q+'_warna.png',check_existing=True); t.links.new(g.outputs[0],x.inputs[0]); I.append(x.outputs[0])
t.links.new(campur(t,ramp(t,a.outputs[0],.44,.58),I[0],I[1]),p.inputs['Base Color']); p.inputs['Roughness'].default_value=1
s.m=['HalamanRumput']*len(s.m)
for o in cari('TanahPekarangan','TanahLuar'): o.data.materials.clear(); o.data.materials.append(m)
s=T('BatuPijak',0,-.02,0)
for i in range(6): s.bongkah((.25*sin(i*2.1),.0,-3.0-i*.72),.34,'Batu',8,.12)
R=random.Random(4); s=T('Rumput',0,-.03,0)
for i in range(620):
    x,z=(R.uniform(-12,13),R.uniform(-8,-2.9)) if i<330 else (R.uniform(-7,4.5),R.uniform(14.2,20.4)) if i<480 else (R.choice((R.uniform(-11,-7.3),R.uniform(8.9,12))),R.uniform(-2,14))
    if abs(x)<.8 and z<0 or (i>=330 and i<480 and (abs(x-3)<1.6 and abs(z-17)<1.6 or abs(x+1.5)<1 and abs(z-16.5)<1)): continue
    h=R.uniform(.12,.30); a=R.uniform(0,tau); s.kartu((-x,h/2,z),(h*1.5*cos(a),0,h*1.5*sin(a)),(0,h,0),3)
def pisang(ux,uz,H,n=8):
    s=T('Pisang',ux,-.03,uz,ux*50); s.pipa([(0,0,0),(.03,H*.5,0),(.08,H,.02)],[.13,.10,.07],10,'BambuHijau'); R=s.r
    for i in range(n):
        a=tau*i/n+R.uniform(-.3,.3); L=R.uniform(1.5,2.2); nk=R.uniform(.5,1.0); w=R.uniform(.22,.30); d=V((cos(a),0,sin(a))); g=V((-sin(a),0,cos(a)))
        f=lambda u,v: tuple(V((.08,H-.08,.02))+d*(L*v*.78)+V((0,nk*sin(v*2.4)-.35*v**2*L,0))+g*(u-.5)*2*w*(sin(pi*min(1,max(0,(v-.13)/.87)))**.55 if v>.13 else .06)-V((0,abs(u-.5)*w*.7,0)))
        s.lembar(f,4,12,'DaunPisang',True,uv=lambda u,v:(u,v))
for a in ((-9.6,1.5,2.6),(-10.4,2.6,1.9),(10.6,3.5,2.8),(11.3,4.5,2.0),(-6.2,20.2,2.7),(-5.4,20.6,1.8),(-8.8,-3.5,1.6)): pisang(*a)
# -- ruang tengah
s=T('MesinJahit',-2.62,0,3.75,-90); s.kotak((0,.74,0),(.95,.035,.46),'Jati',tumpul=.008); s.kotak((-.33,.66,.02),(.24,.13,.40),'Jati')
for x in (-.36,.36):
    for a in (-1,1): s.pipa([(x,.72,0),(x,.40,a*.05),(x,.06,a*.20),(x,.02,a*.22)],.013,6,'Hitam')
    s.tabung((x,.2,-.16),(x,.2,.16),.009,.009,6,'Hitam')
s.tabung((-.36,.1,0),(.36,.1,0),.012,.012,6,'Hitam'); s.kotak((0,.10,.02),(.38,.02,.26),'Hitam'); s.pipa([(.33,.42+.15*sin(tau*i/20),.0+.15*cos(tau*i/20)) for i in range(20)],.011,6,'Hitam',True)
s.kotak((.06,.768,0),(.42,.025,.17),'Hitam',tumpul=.008); s.pipa([(.22,.78,0),(.22,.90,0),(.20,1.0,0),(.08,1.02,0),(-.08,1.01,0),(-.12,.96,0)],[(.035,.03),(.035,.032),(.04,.035),(.032,.032),(.03,.03),(.032,.03)],10,'Hitam'); s.tabung((-.12,.98,0),(-.12,.80,0),.012,.006,6,'Krom'); s.tabung((.25,.95,0),(.285,.95,0),.065,.065,16,'Krom'); s.tabung((.05,1.04,0),(.05,1.10,0),.016,.014,8,'p:merah'); s.lembar(lambda u,v:(-.42+.36*u,.768+.004*sin(u*9+v*7)-(max(0,v-.75)*1.0),-.18+.42*min(v,.8)),8,8,'Motif4',True)
bingkai('Lukisan',-2.92,1.75,3.75,-90,.95,.62,'Motif8','KayuKuning',.05)
s=T('LemariHias',4.21,0,3.42,90); s.kotak((0,.40,0),(1.25,.80,.40),'Jati'); s.kotak((0,1.86,0),(1.32,.06,.44),'Jati'); s.kotak((0,1.32,-.19),(1.25,1.05,.02),'Jati'); s.kotak((0,.82,0),(1.29,.035,.43),'Jati')
for x in (-.61,0,.61): s.kotak((x,1.33,.18 if x==0 else 0),(.03,1.02,.035 if x==0 else .40),'Jati')
for y in (1.14,1.48): s.kotak((0,y,-.01),(1.2,.015,.34),'Kayu')
for a in (-1,1): s.kotak((a*.31,.40,.205),(.56,.66,.02),'Jati'); s.kotak((a*.31,.40,.215),(.42,.50,.02),'Jati'); s.bola((a*.06,.42,.235),.015,8,5,'Kuningan'); s.kotak((a*.305,1.33,.195),(.58,.98,.004),'Kaca')
for x in (-.48,-.30,-.12): t_=s.T.copy(); s.di0((x,.90+.02,-.10),(75,0,0)); s.putar([(.02,0),(.085,.018)],16,'Keramik',(1,0)); s.putar([(.085,.018),(.05,.006),(0,.006)],16,'Keramik'); s.T=t_
for i in range(5): gelas(s,.12+.1*i,.838,-.02,'p:putih')
for i in range(4): Tp(s,-.48+.15*i,1.148,0,('p:kuningtelur','p:cokelat','p:krem','p:merah')[i],.05,.13)
s.kotak((.35,1.25,-.05),(.16,.20,.015),'KayuKuning',rot=(-10,0,0)); gmb(s,[(.29,1.17,-.02),(.41,1.17,-.02),(.41,1.33,-.049),(.29,1.33,-.049)],'Motif12'); Bt(s,-.4,1.488,0,.24,.03,'p:merah'); Bt(s,-.2,1.488,0,.2,.035,'p:kuningtelur','p:cokelat'); s.bola((.2,1.55,0),(.05,.06,.05),10,6,'Kuningan'); s.tabung((.4,1.488,0),(.4,1.60,0),.04,.055,12,'Kuningan')
s.lembar(lambda u,v:(-.3+.6*u,1.892,-.18+.4*v),6,4,'Renda'); dus(s,(-.38,1.89,0),(.34,.20,.28),rot=8); s.kotak((.42,1.97,0),(.30,.16,.22),'Motif4',tumpul=.02)
kipas(3.92,6.62,60)
s=T('Lincak',2.45,0,9.12,180)
s.kotak((0,.42,0),(1.7,.02,.52),'BambuTua')
for i in range(13): s.tabung((-.85,.438,-.24+i*.04),(.85,.438,-.24+i*.04),.017,.017,6,'Bambu')
for x in (-.8,.8):
    for z in (-.23,.23): s.tabung((x,0,z),(x,.45 if z>0 else .95,z),.028,.026,8,'BambuTua')
for y in (.66,.92): s.tabung((-.84,y,-.24),(.84,y,-.24),.020,.020,7,'BambuTua')
for i in range(12): s.tabung((-.72+i*.131,.45,-.235),(-.72+i*.131,.92,-.235),.009,.009,5,'Bambu')
bantal(s,(-.6,.53,-.05),(.36,.16,.36),'Motif4',(-12,14,0)); s.lembar(lambda u,v:(.25+.42*u,.46+.03*sin(pi*v)+.004*sin(u*22),-.18+.36*v),10,6,'Motif2',True)
bingkai('Piagam',1.75,1.75,9.42,180,.42,.32,'Motif12'); bingkai('Piagam2',2.35,1.75,9.42,180,.42,.32,'Motif12'); bingkai('KalenderToko',3.0,1.62,9.42,180,.40,.52,'Motif9',None); bingkai('Sajadah',-2.92,1.62,5.0,-90,.01,.01,'Motif10',None)
gantungan(-2.92,1.78,4.92,-90,['caping','Motif2'])
s=T('RakSandal',-1.35,0,.27,0)
for y in (.10,.28,.46): s.kotak((0,y,0),(.9,.02,.28),'Kayu')
for x in (-.44,.44): s.kotak((x,.25,0),(.025,.50,.28),'Kayu')
for i,(x,y) in enumerate(((-.3,.11),(0,.11),(.28,.11),(-.25,.29),(.1,.29))): sandal(-1.35-x,.27,180+4*i,('Plastikhijau','Hitam','Plastikmerah','KulitBuku','Plastikbiru')[i],y)
s.putar([(.0,0)]*0 or [(.05,.47),(.07,.62),(.05,.66)],12,'Keramik'); 
for i in range(7): a=tau*i/7; s.pipa([(0,.6,0),(.05*cos(a),.76,.05*sin(a)),(.11*cos(a),.84,.07*sin(a))],.003,4,'p:hijau'); s.bola((.11*cos(a),.85,.07*sin(a)),.028,7,4,('p:merah','p:kuningbunga','p:kelopak')[i%3])
s=T('MejaRadio',1.35,0,.30,0); s.kotak((0,.60,0),(.80,.03,.38),'Jati'); 
for x in (-.36,.36):
    for z in (-.15,.15): s.kotak((x,.30,z),(.04,.60,.04),'Jati')
s.kotak((0,.22,0),(.74,.02,.32),'Jati'); buku(s,(-.2,.23,0),6); s.lembar(lambda u,v:(-.44+.88*u,.618-.16*max(0,abs(v-.5)*2-.86)*7*.5,-.22+.44*v),12,10,'Motif5',True); s.kotak((-.05,.715,.0),(.36,.18,.11),'Hitam',tumpul=.012); s.kotak((-.13,.71,.057),(.15,.13,.004),'Krom'); s.kotak((.05,.74,.057),(.12,.05,.004),'p:krem'); s.tabung((.05,.68,.055),(.05,.68,.075),.02,.02,10,'Krom'); s.tabung((.1,.80,-.04),(.25,1.12,-.04),.003,.002,4,'Krom')
pot(-2.62,9.08,.19,.32,'kuping',m='Terakota')
# sofa dan meja tamu lama: kain renda, bantal, taplak, toples
s=T('HiasSofa',-.25,0,5.5,-90); bantal(s,(-.62,.56,-.02),(.42,.40,.15),'Motif4',(-22,10,0)); bantal(s,(.60,.56,-.02),(.42,.40,.15),'Motif0',(-22,-12,0))
s=T('HiasMeja',.76,.385,5.46,-90); s.lembar(lambda u,v:(-.62+1.24*u,.0+.002*sin(u*20),-.30+.60*v),8,6,'Renda',True); Tp(s,-.32,.004,0,'p:kuningtelur',.065,.16); Tp(s,-.15,.004,-.05,'p:cokelat',.065,.16); gelas(s,.12,.004,.12); s.kotak((.40,.012,.02),(.30,.012,.22),'Motif14',rot=(0,-18,0)); s.putar([(.05,.004),(.06,.03)],12,'Kaca')
for o in cari('Dekor_Kursi/'): pass
def jam(ux,uz,yaw):
    s=T('Jam',ux,1.92,uz,yaw); s.di0((0,0,0),(90,0,0)); s.putar([(.17,0),(.17,.035),(.145,.04),(.14,.025)],28,'Jati'); s.putar([(.142,.026),(0,.0261)],28,'p:putih')
    for i in range(12): a=tau*i/12; s.kotak((.115*sin(a),.028,.115*cos(a)),(.008,.002,.026),'Hitam',rot=(0,i*30,0))
    s.kotak((.025,.030,-.028),(.010,.003,.075),'Hitam',rot=(0,-42,0)); s.kotak((-.045,.032,-.01),(.007,.003,.10),'Hitam',rot=(0,78,0))
jam(4.42,5.48,90); jam(-3.5,9.575,0); bingkai('KalenderDapur',-1.5,1.55,9.575,0,.40,.52,'Motif9',None)
# -- kamar Raka
def kasur(ux,uz,yaw,w,l,m,y=.50,bt='Renda'):
    s=T('Kasur',ux,0,uz,yaw)   # kepala di -z
    s.kotak((0,y+.05,0),(w,.13,l),m,tumpul=.03); s.lembar(lambda u,v:((u-.5)*(w+.04),y+.118+.008*sin(u*17+v*5)+.006*sin(v*23) if .04<u<.96 else y-.10,-l*.12+l*.64*v),24,14,m,True); bantal(s,(0,y+.17,-l/2+.22),(w*.66,.15,.34),bt,(8,3,0)); return s
kasur(-6.2,1.12,0,.92,1.86,'Motif2')
s=T('MejaBelajar',-4.2,.752,.50,0); buku(s,(.32,0,-.05),6); buku(s,(-.02,0,-.12),7,'tegak'); s.kotak((-.18,.006,.10),(.24,.010,.18),'Kertas',rot=(0,12,0)); s.tabung((-.12,.014,.12),(-.24,.016,.04),.004,.004,5,'p:merah'); s.putar([(.08,0),(.08,.02)],14,'Merahcat',(1,1)); s.pipa([(0,.02,0),(0,.22,-.03),(0,.36,.05)],.008,6,'Krom') ; s.putar([(.075,.30),(.03,.40)],14,'Merahcat',(0,1)); gelas(s,-.38,0,-.1,'p:kopi')
bingkai('PosterBola',-6.92,1.75,1.4,-90,.62,.62,'Motif6',None); bingkai('PosterMusik',-6.92,1.70,2.35,-90,.60,.60,'Motif7',None)
s=T('RakDinding',-6.80,1.45,3.55,-90); s.kotak((0,0,0),(1.0,.025,.22),'Kayu'); s.kotak((-.4,-.09,-.03),(.02,.16,.14),'Kayu'); s.kotak((.4,-.09,-.03),(.02,.16,.14),'Kayu'); buku(s,(-.45,.013,0),13,'tegak'); s.tabung((.25,.013,0),(.25,.06,0),.05,.05,8,'Jati'); s.tabung((.25,.06,0),(.25,.10,0),.015,.015,8,'Kuningan'); s.putar([(0,0)]*0 or [(.02,.10),(.055,.18),(.05,.24),(.045,.24)],12,'Kuningan')
s=T('Gitar',-6.72,.0,3.05,-90); s.di0((0,.02,.10),(-12,0,4))
G=[(.0,.0),(.13,.03),(.185,.14),(.165,.24),(.12,.31),(.14,.40),(.11,.48),(.03,.51)]; s.pelat([(x,y) for x,y in G]+[(-x,y) for x,y in G[:0:-1]],(-.045,.045),'Kayu',matsisi='Jati'); s.tabung((0,.31,.046),(0,.31,.048),.045,.045,16,'Hitam'); s.kotak((0,.72,.05),(.05,.50,.02),'KayuGelap'); s.kotak((0,1.02,.04),(.07,.13,.018),'Jati'); s.kotak((0,.16,.052),(.13,.02,.014),'KayuGelap')
for i in range(6): s.tabung((-.018+i*.0072,.16,.062),(-.015+i*.006,1.0,.063),.0008,.0008,3,'Krom')
gantungan(-5.55,1.80,5.42,180,['Jaket','Motif2','KainHitam'])
s=T('Tikar',-5.35,.004,3.35); s.lembar(lambda u,v:(-.95+1.9*u,.004+.012*max(0,v-.93)*14*.3,-.62+1.24*v),4,6,'Motif11',True)
s=T('Bola',-3.45,.11,4.95); s.bola((0,0,0),.11,16,10,'Plastikputih')
for i in range(8): a=i*2.4; b=-.9+i*.26; q=V((cos(a)*cos(b),sin(b),sin(a)*cos(b))); s.bola(tuple(q*.082),.034,6,4,'Hitam')
kipas(-3.55,4.0,120,1.05)
# -- kamar Ibu
s=T('Kelambu',-6.2,0,7.49)
for x in (-.64,.64):
    for z in (-1.04,1.04): s.tabung((x,.5,z),(x,2.12,z),.014,.012,7,'Jati'); kain(s,x-.13,x+.13,.55,2.10,z,'Kelambu',3,.035,.35)
for z in (-1.04,1.04): s.tabung((-.64,2.12,z),(.64,2.12,z),.012,.012,6,'Jati')
for x in (-.64,.64): s.tabung((x,2.12,-1.04),(x,2.12,1.04),.012,.012,6,'Jati')
s.lembar(lambda u,v:(-.66+1.32*u,2.13-.09*sin(pi*u)*sin(pi*v),-1.06+2.12*v),10,12,'Kelambu')
for z in (-1.06,1.06): kain(s,-.66,.66,1.90,2.13,z,'Renda',12,.012)
for x in (-.66,.66): s.lembar(lambda u,v:(x+.012*sin(u*90),1.90+.23*v,-1.06+2.12*u),90,2,'Renda',True)
s=T('MejaObat',-6.3,.752,5.95,0); s.lembar(lambda u,v:(-.48+.96*u,.004-(.10*max(0,v-.88)*8 if v>.88 else 0),-.28+.60*v),8,12,'Renda',True); Bt(s,-.30,.004,0,.20,.03,'p:cokelat','p:putih'); Bt(s,-.20,.004,-.08,.16,.026,'p:cokelat','p:putih'); Bt(s,-.10,.004,.02,.12,.03,'Plastikputih','p:biru'); gelas(s,.05,.004,.08,'p:putih'); s.kotak((.20,.008,.10),(.12,.006,.05),'Seng',rot=(0,25,0)); s.kotak((.21,.03,-.08),(.14,.05,.09),'Motif13'); s.putar([(.0,0)]*0 or [(.07,.004),(.09,.12),(.04,.17),(.03,.18)],14,'Email') if 'Email' in BAHAN else None
bingkai('CerminIbu',-5.55,1.72,5.58,0,.34,.44,'Cermin','KayuKuning',.04)
s=T('GantunganSajadah',-4.30,1.75,5.58,0); s.tabung((-.45,0,.05),(.45,0,.05),.012,.012,7,'Kayu'); s.lembar(lambda u,v:(-.40+.5*u,-.95+.95*v,.065+.008*sin(u*12)),8,8,'Motif10',True,uv=lambda u,v:(u,v)); s.lembar(lambda u,v:(.14+.28*u,-.70+.70*v,.07+.014*sin(u*20)),12,5,'Renda',True)
ember(-5.25,6.25,'Email' if 'Email' in BAHAN else 'Plastikputih',.19,.12); s=T('Lap',-5.12,.12,6.32,20); s.lembar(lambda u,v:(-.15+.3*u,.012-.09*max(0,v-.55)*2,-.10+.24*v),6,8,'Handuk',True)
kipas(-3.5,6.35,140,.95); s=T('KarpetIbu',-4.35,.004,7.0); s.lembar(lambda u,v:(-.38+.76*u,.004,-.60+1.2*v),3,4,'Motif11')
s=T('AtasLemari',-3.8,2.0,9.1,180); s.kotak((-.2,.12,0),(.55,.24,.36),'KulitBuku',tumpul=.03); s.kotak((-.2,.12,.185),(.10,.03,.02),'Kuningan'); dus(s,(.34,0,0),(.34,.26,.30))
# -- kamar Laras
kasur(7.91,6.66,0,.92,1.86,'Motif3',bt='Motif1'); s=T('Boneka',7.92,.70,6.35,-20)
s.bola((0,.13,0),(.10,.12,.09),12,8,'Goni'); s.bola((0,.30,.01),(.085,.08,.08),12,8,'Goni'); s.bola((0,.285,.08),(.035,.028,.03),8,5,'p:krem'); s.bola((0,.297,.108),.010,6,4,'Hitam')
for a in (-1,1): s.bola((a*.065,.37,0),.03,8,5,'Goni'); s.bola((a*.032,.315,.080),.008,6,4,'Hitam'); s.pipa([(a*.08,.20,.02),(a*.16,.12,.07)],[.035,.03],8,'Goni'); s.pipa([(a*.05,.05,.04),(a*.09,.03,.17)],[.04,.036],8,'Goni')
s=T('MejaRias',6.75,0,9.17,180); s.kotak((0,.72,0),(1.05,.03,.44),'KayuPutih'); s.kotak((0,.62,.0),(1.0,.16,.40),'KayuPutih'); s.kotak((-.25,.62,.205),(.46,.12,.015),'KayuPutih'); s.kotak((.25,.62,.205),(.46,.12,.015),'KayuPutih')
for x in (-.25,.25): s.bola((x,.62,.225),.014,8,5,'Kuningan')
for x in (-.48,.48):
    for z in (-.18,.18): s.kotak((x,.27,z),(.045,.54,.045),'KayuPutih')
s.pelat([(.27*sin(tau*i/26),1.17+.38*cos(tau*i/26)) for i in range(26)][::-1],(-.20,-.17),'KayuPutih'); s.pelat([(.235*sin(tau*i/26),1.17+.345*cos(tau*i/26)) for i in range(26)][::-1],(-.169,-.166),'Cermin')
Bt(s,-.40,.735,-.05,.14,.022,'p:kelopak','p:putih'); Bt(s,-.33,.735,.03,.11,.024,'p:kuningbunga','p:kuningtelur'); Tp(s,-.22,.735,-.04,'p:putih',.035,.05); buku(s,(.33,.735,0),5); s.kotak((.05,.739,.10),(.20,.008,.14),'Motif1',rot=(0,15,0)); s.lembar(lambda u,v:(-.5+1.0*u,.737,-.2+.4*v),2,2,'Motif1')
s=T('Bangku',6.75,0,8.68); s.putar([(.17,.40),(.18,.44),(.15,.47),(0,.48)],18,'Motif1',(1,0)); [s.tabung((.13*cos(a),0,.13*sin(a)),(.12*cos(a),.41,.12*sin(a)),.016,.016,7,'KayuPutih') for a in (.8,2.4,3.9,5.5)]
s=T('LaciPlastik',5.02,0,9.16,180)
for i in range(4): s.kotak((0,.12+.23*i,0),(.46,.215,.42),('Plastikputih','p:kelopak')[i%2],tumpul=.015); s.kotak((0,.15+.23*i,.215),(.16,.025,.02),'Plastikputih')
s.kotak((-.05,1.0,0),(.30,.16,.24),'Motif3',tumpul=.03); 
bingkai('PosterLaras',5.1,1.72,9.42,180,.55,.55,'Motif7',None)
s=T('LampuTumblr',7.05,2.25,9.40,180); P=[(-1.25+2.5*i/40,-.16*abs(sin(i/40*pi*3)),0) for i in range(41)]; s.pipa(P,.0025,4,'Hitam')
for q in P[::3]: s.bola((q[0],q[1]-.02,q[2]+.012),.013,7,5,'LampuKecil')
for i in range(5): x=-.98+i*.13+.62*(i>1); 
for i,(x,y,r_) in enumerate(((-1.12,-.52,4),(-.93,-.50,-6),(-1.05,-.75,-3),(.80,-.45,5),(.98,-.50,-4),(.88,-.70,3))): s.kotak((x,y,.002),(.13,.155,.003),'Kertas',rot=(0,0,r_)); gmb(s,[(x-.052,y-.045,.005),(x+.052,y-.045,.005),(x+.052,y+.062,.005),(x-.052,y+.062,.005)],('Motif8','Motif10','Motif3','Motif1','Motif8','Motif4')[i])
gantungan(5.35,1.82,5.58,0,['Motif1','Renda','Motif3']); s=T('KarpetLaras',6.55,.004,7.35); s.putar([(.75,0),(.75,.012),(.62,.016),(0,.016)],36,'p:kelopak'); s.putar([(.60,.0165),(.42,.0175),(0,.0175)],36,'Renda')
pot(8.15,9.12,.13,.2,'kuping')
# -- kamar mandi
s=T('Handuk',8.41,1.55,2.7,90); s.tabung((-.45,0,.07),(.45,0,.07),.010,.010,7,'Krom'); [s.tabung((x,0,0),(x,0,.07),.008,.008,6,'Krom') for x in (-.44,.44)]
s.lembar(lambda u,v:(-.38+.38*u,-.62+.64*v,.085+.010*sin(u*14)),10,6,'Handuk',True); s.lembar(lambda u,v:(.06+.32*u,-.50+.52*v,.085+.010*sin(u*12+1)),10,6,'Motif1',True)
s=T('CerminMandi',5.7,1.50,5.40,180); s.kotak((0,0,.012),(.46,.60,.02),'Plastikbiru',tumpul=.008); gmb(s,[(-.20,-.27,.024),(.20,-.27,.024),(.20,.27,.024),(-.20,.27,.024)],'Cermin'); s.kotak((0,-.36,.07),(.50,.015,.13),'Kaca'); s.putar([(0,0)]*0 or [(.03,-.352),(.034,-.26)],10,'Plastikhijau',(1,0)); [s.tabung((.0+x,-.34,x),(x*2.2,-.16,.0),.004,.004,5,m) for x,m in ((-.012,'p:merah'),(.012,'p:biru'))]; Bt(s,.16,-.352,.07,.15,.024,'p:kuningtelur','p:putih')
s=T('RakSabun',7.0,1.35,.10,0); s.kotak((0,0,.07),(.42,.02,.13),'Plastikputih'); Bt(s,-.14,.01,.07,.20,.032,'p:hijau','p:putih'); Bt(s,-.04,.01,.07,.17,.03,'p:kelopak','p:putih'); s.kotak((.1,.03,.07),(.09,.035,.06),'p:krem',tumpul=.012)
s=T('Roster',6.3,2.35,.075,0)
for i in range(3):
    for j in range(2):
        x,y=-.32+.32*i,-.15+.30*j; gmb(s,[(x-.15,y-.14,.002),(x+.15,y-.14,.002),(x+.15,y+.14,.002),(x-.15,y+.14,.002)],'KacaTerang')
        for a in (-1,1): s.kotak((x+a*.14,y,.03),(.035,.30,.06),'Semen'); s.kotak((x,y+a*.135,.03),(.30,.035,.06),'Semen')
        for a in (-1,1): s.kotak((x,y,.03),(.36,.026,.05),'Semen',rot=(0,0,a*42))
ember(6.95,.45,'Plastikhijau',.17,.30,isi='Air'); ember(5.05,4.2,'Plastikmerah',.20,.24); s=T('BajuKotor',5.05,.17,4.2); bantal(s,(0,.05,0),(.32,.18,.30),'Motif2',(5,20,8)); bantal(s,(.03,.11,.04),(.24,.13,.22),'Motif1',(20,60,-6))
s=T('KesetMandi',5.05,.012,2.0); s.kotak((0,.008,0),(.42,.016,.65),'Handuk'); sandal(5.55,1.45,60,'Plastikbiru',.012)
s=T('SikatWc',7.55,.01,5.2); s.putar([(.055,0),(.06,.12)],10,'Plastikbiru',(1,0)); s.tabung((0,.05,0),(.02,.42,0),.010,.010,6,'Plastikputih')
# -- dapur
s=T('RelWajan',-5.0,1.62,9.575,0); s.tabung((-.95,0,.05),(.95,0,.05),.010,.010,6,'Karat')
def wajan(x,r,m,y=-.05,dalam=.09): 
    t=s.T.copy(); s.di0((x,y-r,.04),(90,0,0)); s.putar([(0,0),(r*.6,.012),(r,dalam)][::1],20,m); s.putar([(r,dalam),(r*.6,.016),(0,.006)],20,m); s.T=t
    for a in (-1,1): s.pipa([(x+a*(r-.01),y-r+.05,.12),(x+a*(r+.05),y-r,.12),(x+a*(r-.01),y-r-.05,.12)],.007,6,'Karat')
wajan(-.72,.20,'Hangus'); wajan(-.22,.16,'Seng'); wajan(.18,.13,'Seng')
for i,m in enumerate(('Kayu','Seng','Seng','Bambu')): x=.48+.12*i; s.tabung((x,0,.06),(x,-.26,.06),.006,.006,6,m); s.bola((x,-.30,.06),(.035,.045,.012),10,5,m)
s=T('RakBumbuDinding',-4.2+.95,1.35,9.68,0); s.kotak((0,0,0),(.9,.02,.18),'Kayu')
for i in range(6): Tp(s,-.37+.145*i,.01,0,('p:kopi','p:putih','p:jahe','p:kuningtelur','p:cokelat','p:merah')[i],.045,.10)
s=T('Sachet',-6.90,1.95,10.6,-90)
for j,(x,h) in enumerate(((-.3,.7),(-.12,.9),(.06,.6),(.24,.8))): 
    n=int(h/.1)
    for i in range(n): y=-.1*i; c=(j*2+0)%8; u,v=(c%4)/4,.5 if c<4 else 0; s.muka([s.p(q) for q in ((x-.06,y-.095,.03),(x+.06,y-.095,.03),(x+.06,y,.022),(x-.06,y,.022))],'Motif13',[(u,v),(u+.25,v),(u+.25,v+.5),(u,v+.5)])
s=T('MagicCom',-6.60,.85,11.05,-90); s.putar([(.12,0),(.145,.04),(.145,.20),(.13,.25),(.05,.28),(0,.28)],20,'Plastikputih',(1,0)); s.putar([(.1465,.09),(.1465,.15)],20,'Motif3'); s.kotak((0,.07,.145),(.08,.07,.02),'Hitam'); s.pipa([(-.10,.24,0),(-.06,.31,0),(.06,.31,0),(.10,.24,0)],.010,6,'Hitam')
s=T('Gentong',-6.52,0,12.95); s.putar([(.17,0),(.29,.22),(.31,.42),(.24,.60),(.20,.64),(.235,.70),(.215,.70),(.18,.64)],22,'TerakotaKendi' if 'TerakotaKendi' in BAHAN else 'Terakota',(1,0)); s.putar([(.25,.70),(.25,.72)],20,'Kayu',(1,1)); s.putar([(.055,.722),(.065,.80)],12,'Plastikmerah',(1,0)); s.pipa([(.06,.79,0),(.24,.80,0)],.010,6,'Plastikmerah')

mj=[o for o in cari('MejaMakan') if o.name.endswith('/Table')]
c=[o.matrix_world@V(v) for o in mj for v in [w.co for w in o.data.vertices]]; lo=[min(q[i] for q in c) for i in range(3)]; hi=[max(q[i] for q in c) for i in range(3)]; mx_,mz_,my_=-(lo[0]+hi[0])/2,-(lo[1]+hi[1])/2,hi[2]; mw,md=hi[0]-lo[0],hi[1]-lo[1]; print('MEJA',mx_,mz_,my_,mw,md)
s=T('Taplak',mx_,my_+.003,mz_); W,D_=mw/2+.012,md/2+.012; s.lembar(lambda u,v:((u-.5)*2*W,0,(v-.5)*2*D_),2,2,'Motif5')
for a in (-1,1): s.lembar(lambda u,v:((u-.5)*2*W,-.17*(1-v),a*(D_+.012*(1-v)*(1+sin(u*40)))),40,2,'Motif5',True); s.lembar(lambda u,v:(a*(W+.012*(1-v)*(1+sin(u*40))),-.17*(1-v),(u-.5)*2*D_),40,2,'Motif5',True)
s=T('TudungSaji',mx_-.46 if mw>md else mx_,my_+.006,mz_+(.0 if mw>md else .30)); s.putar([(.25,0),(.235,.07),(.16,.15),(.05,.19),(0,.195)],24,'Rotan'); s.putar([(.255,0),(.255,.012),(.24,.012)],24,'Plastikmerah'); s.bola((0,.205,0),.018,8,5,'Plastikmerah')
s=T('RakPiring',1.75,0,9.80,0)
for x in (-.42,.42):
    for z in (-.16,.16): s.tabung((x,0,z),(x,1.45,z),.011,.011,6,'Krom')
for y in (.18,.55,.92,1.42):
    for z in [-.16+i*.053 for i in range(7)]: s.tabung((-.42,y,z),(.42,y,z),.005,.005,5,'Krom')
for i in range(9): t_=s.T.copy(); s.di0((-.34+.05*i,1.03,0),(0,0,84)); s.putar([(.05,0),(.105,.014),(.05,.006),(0,.006)],16,('Keramik','p:putih')[i%2]); s.T=t_
for i in range(5): gelas(s,.13+.06*i,.925,.08,'p:putih')
for i,(x,r,h) in enumerate(((-.25,.13,.15),(.10,.11,.13),(.33,.08,.16))): t_=s.T.copy(); s.di0((x,.555,0),(0,0,0)); s.putar([(r,0),(r,h),(r*1.05,h),(r*.95,h*1.1),(0,h*1.2)],18,'Seng',(1,0)); s.bola((0,h*1.27,0),.014,8,5,'Hitam'); s.T=t_
s.putar([(.20,.20),(.27,.32),(.28,.33)],18,'Plastikhijau',(1,0))
s=T('Tampah',-6.0,1.75,13.42,180)
for x,y,r in ((-.35,.05,.27),(.28,.12,.22),(.10,-.42,.20)): t_=s.T.copy(); s.di0((x,y,.015),(90,0,0)); s.putar([(r,.035),(r*.98,.004),(0,.004)][::1],26,'Rotan'); s.putar([(r,0),(r*1.03,.04),(r*.97,.04)],26,'Bambu'); s.T=t_
s=T('Bawang',-3.05+.0,1.9,13.40,180)
for k,(x,m) in enumerate(((-.05,'p:kelopak'),(.13,'p:putih'),(.30,'p:merah'))):
    s.tabung((x,.05,.05),(x,-.35,.05),.004,.004,4,'Tali')
    for i in range(16): a=i*2.4; s.bola((x+.035*cos(a),-.06-.02*i,.055+.035*sin(a)),(.022,.026,.022) if k<2 else (.008,.035,.008),7,4,m)
s=T('KayuBakar',2.05,0,13.18,180); R=s.r
for j in range(4):
    for i in range(9-j): s.tabung((-.35+R.uniform(-.03,.03),.05+.085*j,-.18+.0+i*.0),(.35,.05+.085*j,-.18),.0001,.0001,3,'KayuTua') if False else s.tabung((-.38+i*.09+j*.045,.05+.082*j,-.17),(-.38+i*.09+j*.045+R.uniform(-.01,.01),.05+.082*j,.20+R.uniform(-.03,.05)),.040,.042,7,R.choice(('KayuTua','Kayu')))
s=T('KarungBeras',-3.05,0,13.05,20); s.bola((0,.30,0),(.21,.31,.16),14,8,'Goni',pangkat=.6); s.pipa([(0,.57,0),(0,.66,0)],[.05,.08],9,'Goni')
# -- gudang
s,y=rakkayu(6.15,9.80,0,1.7,.40,1.9,4); dus(s,(-.55,y[1],0),(.42,.32,.32),rot=4); dus(s,(0,y[1],0),(.46,.26,.32),rot=-5); dus(s,(.05,y[1]+.26,0),(.32,.2,.26),rot=9); dus(s,(-.5,y[2],0),(.5,.3,.34)); buku(s,(.55,y[1],0),9); dus(s,(.45,y[3],0),(.5,.24,.34),rot=3); dus(s,(-.4,y[3],0),(.38,.30,.3),rot=-8)
for i in range(4): t_=s.T.copy(); s.di0((.05+.19*i,y[2],0),(0,0,0)); s.putar([(.075,0),(.075,.17),(.08,.175)],14,'Seng',(1,1)); s.putar([(.0765,.03),(.0765,.14)],14,('p:hijau','p:biru','p:krem','p:merah')[i]); s.T=t_
s.kotak((-.55,y[0]+.17,0),(.30,.34,.24),'Plastikbiru',tumpul=.04); s.kotak((-.15,y[0]+.17,0),(.30,.34,.24),'p:krem',tumpul=.04); s.kotak((.45,y[0]+.12,0),(.55,.24,.32),'Kayu')
s=T('Ban',8.15,.0,12.35,90); 
for i in range(2): s.pipa([(.22*cos(tau*k/22),.05+.09*i,.22*sin(tau*k/22)) for k in range(22)],.05,8,'Hitam',True)
s=T('KoranTumpuk',5.0,0,12.85,12)
for i in range(9): s.kotak((R.uniform(-.015,.015),.02+.032*i,0),(.42,.028,.30),'Motif14',rot=(0,R.uniform(-6,6),0))
# -- pekarangan belakang
s=T('LantaiSumur',3,-.015,17); s.putar([(1.55,0),(1.55,.05),(0,.055)],28,'Semen')
def tiang(ux,uz): s=T('TiangJemuran',ux,-.03,uz); s.tabung((-.0,0,-.35),(0,1.9,.03),.026,.022,8,'BambuTua'); s.tabung((0,0,.35),(0,1.9,-.03),.026,.022,8,'BambuTua')
tiang(-4.0,19.2); tiang(.2,19.2); s=T('Jemuran',-1.9,0,19.2); s.tabung((-2.3,1.80,0),(2.3,1.80,0),.018,.018,7,'Bambu')
x=-1.85
for m,w,h in (('Motif4',.75,1.05),('Renda',.45,.60),('Motif2',.80,.95),('Handuk',.42,.80),('Motif1',.48,.62),('Motif3',.62,1.1)): s.lembar(lambda u,v:(x+w*u,1.82-h*(1-v),.022+.03*sin(u*9)*(1-v)+.04*(1-v)**2),12,8,m,True); x+=w+.09
s=T('KayuTumpuk',-.35,0,13.86,0); R=s.r
for j in range(8):
    for i in range(17-j%2): q=-.92+i*.112+(j%2)*.056; s.tabung((q,.06+.10*j,-.20),(q+R.uniform(-.01,.01),.06+.10*j,.22+R.uniform(-.04,.05)),.050,.052,7,R.choice(('KayuTua','Kayu','KayuTua')))
s.lembar(lambda u,v:(-1.08+2.16*u,.98-.18*v+.012*sin(u*70),-.25+.75*v),70,3,'Seng',True)
pakai('E6',-5.9,0,15.0,-60); pot(-3.05,14.0,.17,.27,'bunga'); pot(-2.6,14.05,.15,.24,'lidah'); pot(-6.5,13.95,.18,.28,'kuping'); ember(2.05,16.3,'Plastikmerah'); ember(1.75,17.1,'Seng',.16,.28,isi='Air'); ember(-.4+2.2,14.0,'Plastikbiru',.2,.32)
s=T('MejaCuci',3.55,0,14.05); s.kotak((0,.62,0),(1.1,.10,.55),'Semen'); s.kotak((-.45,.29,0),(.12,.58,.5),'Semen'); s.kotak((.45,.29,0),(.12,.58,.5),'Semen'); s.kotak((.2,.70,0),(.34,.02,.26),'Kayu'); s.kotak((-.2,.69,.05),(.12,.05,.08),'Plastikbiru',tumpul=.01)
n=0
for s in BARU:
    if s.f: n+=s.jumlah(); s.jadi()
print('BARU',len(BARU),n)
bpy.ops.wm.save_as_mainfile(filepath='rancang.blend')
