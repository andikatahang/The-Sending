# Tekstur rumah keluarga: blender -b -P tekstur_rumah.py -- <folder hasil> (butuh motif.png di folder kerja)
import sys, os
T0='D:/The Sending/docs/aset/blender/tekstur.py'; exec(open(T0,encoding='utf-8').read().split('\nk, k2, h = nz(8)')[0].replace('os.path.abspath(__file__)',repr(T0)))
DIR=sys.argv[-1].rstrip('/')+'/'; os.makedirs(DIR,exist_ok=True)
def ukuran(n):
    global N,X,Y; N=n; Y,X=np.mgrid[0:N,0:N]/N
def kali(a,c,t): return a*(1-(1-np.array(c))*np.asarray(t)[...,None])
# cat dinding 4 x 3 m: noda waktu, lembap di kaki, rembesan di atas; dikali warna material
ukuran(1024); W=np.ones((N,N,3)); a=nz(5,4,6,1,.6); b=nz(9,7,5,2,.55); h=nz(200,150,2,3)
w=kali(W,(.62,.57,.48),.42*ss(.45,.85,a)); w=kali(w,(.45,.43,.36),.60*ss(.10,.42,.75*b-Y*3*.9)); w=kali(w,(.60,.52,.40),.45*ss(.55,.9,nz(14,2,4,4)-(1-Y)*2.2)); w*=(.93+.07*h)[...,None]; simpan('CatDinding',w,.5*h+.3*a,.35)
w=kali(W,(.60,.55,.46),.50*ss(.42,.85,nz(4,o=6,s=5,g=.6)))*(.92+.08*nz(150,o=2,s=6))[...,None]; simpan('CatPolos',w,.5*nz(150,o=2,s=6),.35)
r1,r2=sel(110,8); t=ss(.004,.016,r2)
q=np.random.default_rng(8).random((110,2)); id_=np.zeros((N,N)); best=np.full((N,N),9.)
for i,(p0,p1) in enumerate(q):
    dx=np.abs(X-p0); dy=np.abs(Y-p1); d=np.hypot(np.minimum(dx,1-dx),np.minimum(dy,1-dy)); m=d<best; best=np.where(m,d,best); id_=np.where(m,(i*.618)%1,id_)
simpan('BatuTempel',mx((.50,.47,.40),mx((.09,.09,.085),(.30,.27,.22),id_),t)*(.7+.3*nz(20,s=9))[...,None],ss(.0,.045,r2)*.8+.2*nz(20,s=9),2.2)
ta=nz(5,o=6,s=12,g=.62); rumput=ss(.42,.60,ta); d=nz(120,o=3,s=13); e=nz(40,240,2,14)
simpan('HalamanRumput',mx(mx((.075,.050,.032),(.17,.118,.074),d),mx((.030,.052,.014),(.105,.150,.045),.5*d+.5*e),rumput)*(.75+.25*nz(6,s=15))[...,None],d,1.2)
ukuran(512)
def ubin(n,a,b,kx,ky,nat,tebal,kuat=1.2,kotor=.35):
    i=np.floor(X*kx).astype(int); j=np.floor(Y*ky).astype(int); r=np.random.default_rng(len(n)*31).random((ky,kx))[j%ky,i%kx]; g=np.minimum(np.minimum(X*kx%1,1-X*kx%1)/kx,np.minimum(Y*ky%1,1-Y*ky%1)/ky*1.0); t=ss(tebal*.4,tebal,g)
    w=kali(mx(nat,mx(a,b,r),t),(.55,.48,.38),kotor*ss(.45,.85,nz(3,o=5,s=len(n)))); simpan(n,w,t+.05*r,kuat)
ubin('Tegel',(.40,.37,.31),(.34,.32,.27),4,4,(.10,.095,.085),.0035); ubin('KeramikMarun',(.27,.075,.05),(.22,.06,.042),4,4,(.10,.095,.085),.0035); ubin('KeramikKrem',(.56,.50,.40),(.52,.46,.36),4,4,(.12,.11,.09),.0035)
ubin('MosaikBiru',(.16,.33,.40),(.45,.52,.52),10,10,(.42,.42,.40),.0045); ubin('DindingBiru',(.42,.58,.62),(.38,.55,.60),4,4,(.66,.68,.66),.0045); ubin('UbinDapur',(.60,.57,.48),(.56,.53,.45),4,4,(.25,.22,.18),.0045); ubin('Triplek',(.60,.56,.46),(.56,.52,.43),2,2,(.10,.05,.025),.009,1.6)
i=bpy.data.images.load('D:/The Sending/docs/aset/blender/tekstur/Kayu_warna.png'); k=np.empty(i.size[0]*i.size[1]*4,'f4'); i.pixels.foreach_get(k); k=k.reshape(i.size[1],i.size[0],4)[...,:3].mean(2); k=ss(np.percentile(k,2),np.percentile(k,70),k); simpan('KayuCat',mx((.60,)*3,(1,)*3,k),k,.6)
# motif: jenuh .82, terang .80 (seperti rancangan)
o=bpy.data.images.load(os.path.abspath('motif.png')); m=np.empty(2048*2048*4,'f4'); o.pixels.foreach_get(m); m=m.reshape(2048,2048,4)[...,:3]; m=np.where(m<.04045,m/12.92,((m+.055)/1.055)**2.4); g=m.max(2,keepdims=True); m=(g+(m-g)*.82)*.80
M=[m[2048-(q//4+1)*512:2048-q//4*512,q%4*512:(q%4+1)*512] for q in range(16)]
for q in (0,1,2,3,4,5,11,15): png(f'Motif{q}_warna',srgb(M[q]))
png('GambarRumah_warna',srgb(np.vstack([np.hstack([M[q] for q in (10,12,13,14)]),np.hstack([M[q] for q in (6,7,8,9)])])))   # baris atas 6 7 8 9
