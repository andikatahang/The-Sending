import bpy,sys,numpy as np
a=sys.argv[sys.argv.index('--')+1:]; out,kol,*f=a; kol=int(kol); I=[]
for x in f: i=bpy.data.images.load(x); w,h=i.size; b=np.empty(w*h*4,'f4'); i.pixels.foreach_get(b); I.append(b.reshape(h,w,4))
h,w=I[0].shape[:2]; br=-(-len(I)//kol); L=np.ones((br*h,kol*w,4),'f4')
for k,b in enumerate(I): r,c=divmod(k,kol); L[(br-1-r)*h:(br-r)*h,c*w:(c+1)*w]=b
o=bpy.data.images.new('o',kol*w,br*h); o.pixels.foreach_set(L.ravel()); o.filepath_raw=out; o.file_format='PNG'; o.save()
