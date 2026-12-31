// Mesin gambar konsep: setiap objek digambar dari rumus jarak (SDF) di WebGL, tanpa Blender. Data objek di objek-*.js.
const DAFTAR=[]; const O=(id,nama,seg,ket,o)=>DAFTAR.push({id,nama,seg,ket,...o});
const ALAT=`#version 300 es
precision highp float;
out vec4 o; uniform vec2 R; uniform vec3 CAM,TGT; uniform float Z; uniform sampler2D TX; int gk=1;
#define A(d,m) r=U(r,vec2(d,m))
float h1(vec3 p){p=fract(p*.3183099+.1);p*=17.;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}
float ns(vec3 x){vec3 i=floor(x),f=fract(x);f=f*f*(3.-2.*f);return mix(mix(mix(h1(i),h1(i+vec3(1,0,0)),f.x),mix(h1(i+vec3(0,1,0)),h1(i+vec3(1,1,0)),f.x),f.y),mix(mix(h1(i+vec3(0,0,1)),h1(i+vec3(1,0,1)),f.x),mix(h1(i+vec3(0,1,1)),h1(i+vec3(1,1,1)),f.x),f.y),f.z);}
float fb(vec3 p){p+=31.7;return ns(p)*.5+ns(p*2.1)*.25+ns(p*4.3)*.125+ns(p*8.7)*.0625;}
float rb(vec3 p,vec3 b,float r){vec3 q=abs(p)-b+r;return length(max(q,0.))+min(max(q.x,max(q.y,q.z)),0.)-r;}
float kp(vec3 p,vec3 a,vec3 b,float r1,float r2){vec3 pa=p-a,ba=b-a;float h=clamp(dot(pa,ba)/dot(ba,ba),0.,1.);return length(pa-ba*h)-mix(r1,r2,h);}
float cap(vec3 p,vec3 a,vec3 b,float r){return kp(p,a,b,r,r);}
float cyl(vec3 p,float h,float r){vec2 d=abs(vec2(length(p.xz),p.y))-vec2(r,h);return min(max(d.x,d.y),0.)+length(max(d,0.));}
float ep(vec3 p,vec3 r){float a=length(p/r),b=length(p/(r*r));return a*(a-1.)/max(b,1e-4);}
float tr(vec3 p,float a,float b){return length(vec2(length(p.xz)-a,p.y))-b;}
float kn(vec3 p,float h,float a,float b){return max((length(p.xz)-mix(a,b,clamp(p.y/h,0.,1.)))*.9,abs(p.y-h*.5)-h*.5);}
float rp(float x,float s,float n){return x-s*clamp(floor(x/s+.5),-n,n);}
float ir(float x,float s,float n){return clamp(floor(x/s+.5),-n,n);}
vec2 po(vec2 p,float n){float a=6.28318/n,t=atan(p.y,p.x);t=mod(t+a*.5,a)-a*.5;return length(p)*vec2(cos(t),sin(t));}
float ip(vec2 p,float n){return mod(floor(atan(p.y,p.x)/(6.28318/n)+.5),n);}
mat2 ro(float a){return mat2(cos(a),-sin(a),sin(a),cos(a));}
float smin(float a,float b,float k){float h=clamp(.5+.5*(b-a)/k,0.,1.);return mix(b,a,h)-k*h*(1.-h);}
float bam(vec3 p,float h,float r,float s){float t=(fract(p.y/s)-.5)*s/(r*.4);return cyl(p-vec3(0,h*.5,0),h*.5,r)-r*.16*exp(-t*t);}
float kc(float d){return gk>0?d:1e3;}
vec2 U(vec2 a,vec2 b){return a.x<b.x?a:b;}
float ub(vec2 u,float z,float g){vec2 f=abs(fract(u/z)-.5)*z;return smoothstep(g*.5,g,min(z*.5-f.x,z*.5-f.y));}
vec4 tx(vec2 u){return (u.x<0.||u.y<0.||u.x>1.||u.y>1.)?vec4(0):texture(TX,u);}
float anyam(vec2 u,float z){vec2 q=u/z,i=floor(q),f=fract(q);float a=mod(i.x+i.y,2.);return a>.5?sin(f.x*3.1416):sin(f.y*3.1416);}
`;
const BAHAN=`
vec3 W(float m,vec3 p,vec3 n,out float sp){float k=fb(p*9.),k2=fb(p*2.7);int i=int(m+.5);vec3 c=vec3(.4);sp=.08;vec2 uv=abs(n.y)>.6?p.xz:abs(n.x)>.6?p.zy:p.xy;
 if(i==0){sp=.03;c=vec3(.21,.195,.175)*(.75+.5*k2)*(.9+.2*k);}
 else if(i<=3){vec3 g=i==1?vec3(1.5,24.,24.):i==2?vec3(24.,1.5,24.):vec3(24.,24.,1.5);float v=fb(p*g);c=mix(vec3(.075,.04,.022),vec3(.30,.175,.09),v)*(.65+.7*k2);sp=.12;}
 else if(i==4){c=vec3(.035,.032,.03)*(.5+1.4*k);c=mix(c,vec3(.17,.16,.15),smoothstep(.55,.8,k2));}
 else if(i==5){c=mix(vec3(.30,.225,.10),vec3(.48,.39,.20),k)*(.7+.6*k2);sp=.25;}
 else if(i==6){c=mix(vec3(.11,.14,.045),vec3(.25,.27,.10),k)*(.7+.6*k2);sp=.22;}
 else if(i==7){c=vec3(.37,.165,.085)*(.6+.8*k)*(.7+.6*k2);sp=.1;}
 else if(i==8){c=vec3(.26,.095,.05)*(.45+1.1*k);}
 else if(i==9){c=vec3(.115,.078,.05)*(.4+1.2*k);}
 else if(i==10){c=vec3(.52,.47,.37)*(.7+.5*k)*(.75+.5*k2);}
 else if(i==11){c=vec3(.026,.025,.028)*(.6+.9*k);sp=.35;}
 else if(i==12){float s=fract(p.x*7.);c=s<.25?vec3(.26,.06,.05):s<.32?vec3(.5,.42,.28):s<.7?vec3(.075,.10,.14):s<.76?vec3(.5,.42,.28):vec3(.14,.07,.05);c*=.65+.7*k;}
 else if(i==13){c=vec3(.33,.255,.155)*(.6+.8*k)*(.72+.28*anyam(uv,.022));}
 else if(i==14){c=mix(vec3(.10,.085,.075),vec3(.27,.115,.045),smoothstep(.35,.6,k));sp=.3;}
 else if(i==15){c=mix(vec3(.30,.31,.32),vec3(.19,.13,.09),smoothstep(.52,.72,k));sp=.7;}
 else if(i==16){c=mix(vec3(.46,.33,.13),vec3(.17,.12,.06),smoothstep(.45,.75,k));sp=.8;}
 else if(i==17){c=vec3(.3,.36,.36);sp=1.;}
 else if(i==18){c=vec3(.68,.67,.62)*(.88+.2*k);sp=.7;}
 else if(i==19){c=vec3(.55,.46,.31)*(.8+.35*k)*(.8+.4*k2);}
 else if(i==20){c=mix(vec3(.05,.10,.025),vec3(.17,.25,.07),k)*(.6+.8*k2);sp=.15;}
 else if(i==21){c=mix(vec3(.025,.055,.018),vec3(.085,.14,.04),k)*(.6+.8*k2);sp=.12;}
 else if(i==22){c=vec3(.31,.30,.28)*(.5+.95*k)*(.75+.5*k2);}
 else if(i==23){c=vec3(.40,.225,.14)*(.85+.3*k);sp=.18;}
 else if(i==24){c=vec3(.022,.022,.025)*(.8+.5*k);sp=.9;}
 else if(i==25){c=vec3(.30,.215,.12)*(.5+1.*k);}
 else if(i==26){c=vec3(.055,.038,.025)*(.5+1.1*k);sp=.15;}
 else if(i==29){c=vec3(.36,.045,.03)*(.7+.6*k);sp=.4;}
 else if(i==30){c=vec3(.74,.73,.70)*(.75+.4*fb(p*40.));sp=.4;}
 else if(i==31){c=vec3(.27,.26,.25)*(.5+1.*k);}
 else if(i==32){c=vec3(.62,.42,.13)*(.75+.5*k);sp=.5;}
 else if(i==33){float l=smoothstep(.42,.66,k2+.25*smoothstep(.5,0.,p.y));c=mix(vec3(.47,.45,.40)*(.6+.8*k),vec3(.10,.125,.055)*(.6+.8*k),l*.75);}
 else if(i==34){c=mix(vec3(.24,.09,.05),vec3(.10,.06,.045),k)*(.6+.9*k2);}
 else if(i==35){c=mix(vec3(.17,.10,.05),vec3(.30,.19,.10),k)*(.65+.7*k2);}
 else if(i==36){c=vec3(.022,.024,.03)*(.6+1.*k);sp=.5;}
 else if(i==38){c=vec3(.22,.075,.018);sp=.8;}
 else if(i==39){c=vec3(.62,.50,.36)*(.9+.2*k);sp=.3;}
 else if(i==40){c=vec3(.70,.66,.55)*(.85+.3*k);}
 else if(i==41){c=mix(vec3(.13,.17,.04),vec3(.30,.33,.10),k);}
 else if(i==42){c=vec3(.035,.055,.055);sp=1.;}
 else if(i==44){c=vec3(.045,.055,.08)*(.7+.6*k)*(.85+.15*sin(p.y*220.+p.x*220.));}
 else if(i==45){c=vec3(.36,.25,.145)*(.75+.4*k)*(.75+.5*k2);}
 else if(i==46){c=vec3(.66,.60,.46)*(.9+.2*k);sp=.45;}
 else if(i==47){float a=anyam(uv,.09);c=mix(vec3(.13,.085,.04),vec3(.35,.26,.14),a*(.5+.7*k))*(.6+.8*k2);}
 else if(i==49){c=vec3(.66,.64,.56)*(.85+.25*k);}
 else if(i==50){c=vec3(.12,.058,.032)*(.5+1.*k);sp=.3;}
 //C
 return c;}
uniform int NOL;vec3 N(vec3 p){float w=.0009*max(Z,.6);vec3 n=vec3(0);for(int i=NOL;i<4;i++){vec3 e=.5773*(2.*vec3((((i+3)>>1)&1),((i>>1)&1),(i&1))-1.);n+=e*M(p+e*w*1.7).x;}return normalize(n);}
float sh(vec3 p,vec3 l,float mx){float t=.012*Z,s=1.;for(int i=NOL;i<50;i++){float d=M(p+l*t).x;s=min(s,10.*d/t);t+=clamp(d,.007*Z,.12*Z);if(s<.01||t>mx)break;}return clamp(s,0.,1.);}
float ao(vec3 p,vec3 n){float a=0.,k=1.;for(int i=1+NOL;i<6;i++){float h=.026*Z*float(i);a+=(h-M(p+n*h).x)*k;k*=.72;}return clamp(1.-3.*a/Z,0.,1.);}
vec3 gm(vec2 px){gk=1;vec2 u=(2.*px-R)/R.y;vec3 f=normalize(TGT-CAM),s=normalize(cross(f,vec3(0,1,0))),v=cross(s,f),rd=normalize(f*2.9+u.x*s+u.y*v),ro=CAM,col=vec3(0),bo=vec3(1),bg=vec3(.055,.06,.07);
 for(int b=NOL;b<2;b++){float t=0.,mx=Z*13.;vec2 h=vec2(0);for(int i=NOL;i<230;i++){h=M(ro+rd*t);if(h.x<.0005*Z||t>mx)break;t+=h.x*.78;}
  if(t>mx){col+=bo*bg;break;}
  vec3 p=ro+rd*t,n=N(p);float sp;vec3 c=W(h.y,p,n,sp),lp=TGT+Z*vec3(-1.3,3.1,2.4),l=lp-p;float ld=length(l);l/=ld;vec3 hv=normalize(l-rd);
  if(h.y>16.5&&h.y<17.5){float fr=.05+.75*pow(1.-abs(dot(n,rd)),3.);col+=bo*(fr*vec3(.34,.38,.40)+vec3(1.,.9,.75)*pow(max(dot(n,hv),0.),90.)*.9);bo*=vec3(.86,.90,.89)*(1.-fr*.6);gk=0;ro=p;continue;}
  if(h.y>26.5&&h.y<28.5){float q=h.y<27.5?pow(abs(dot(n,rd)),1.3):.35+.9*fb(p*9.);col+=bo*(h.y<27.5?mix(vec3(.75,.12,.01),vec3(1.7,.75,.14),q):vec3(1.7,.32,.03)*q*q*1.6);break;}
  gk=0;float e=.004*Z,q=fb(p*30./Z);if(sp<.3)n=normalize(n-.16*(vec3(fb((p+vec3(e,0,0))*30./Z),fb((p+vec3(0,e,0))*30./Z),fb((p+vec3(0,0,e))*30./Z))-q)/(e*30./Z));
  float df=max(dot(n,l),0.);if(df>0.)df*=sh(p+n*.003*Z,l,ld);float at=17.*Z*Z/(ld*ld),a=ao(p,n);
  vec3 lt=vec3(1.,.87,.69)*df*at+vec3(.30,.35,.43)*a*(.6+.4*n.y)+vec3(.20,.16,.12)*a*max(dot(n,normalize(vec3(.9,.25,.5))),0.);
  vec3 cc=c*lt+sp*pow(max(dot(n,hv),0.),sp>.6?80.:24.)*df*at*vec3(1.,.9,.75)*.3+sp*sp*.09*a*pow(1.-max(dot(n,-rd),0.),3.);
  col+=bo*mix(cc,bg,smoothstep(Z*5.,Z*12.,t));break;}
 return col;}
void main(){vec3 c=gm(gl_FragCoord.xy)*.95;c=c*(2.51*c+.03)/(c*(2.43*c+.59)+.14);c=pow(c,vec3(1./2.2));vec2 v=gl_FragCoord.xy/R-.5;o=vec4(c*(1.-.4*dot(v,v)),1);}`;
const kepala=`<meta charset=utf-8>`;
const desimal=s=>s.replace(/(?<![\w.])(\d+)(?![\w.])/g,'$1.');   // 3 menjadi 3. karena GLSL menolak bilangan bulat
const c=document.createElement('canvas');c.width=1140;c.height=820;const g=c.getContext('webgl2',{preserveDrawingBuffer:true,powerPreference:'high-performance'});   // satu konteks untuk semua gambar
function gambar(tuju,d){const t0=performance.now();if(!g||g.isContextLost()){console.log('GALAT '+d.id+' tanpa webgl');return}
 const F=ALAT+desimal(d.F||'')+`\nvec2 M(vec3 p){vec2 r=vec2(p.y,0.);${desimal(d.M)}\nreturn r;}\n`+BAHAN.replace('//C',desimal(d.C||'').replace(/i==(\d+)\./g,'i==$1'));
 const P=g.createProgram(),s=(t,x)=>{const h=g.createShader(t);g.shaderSource(h,x);g.compileShader(h);if(!g.getShaderParameter(h,g.COMPILE_STATUS)){const e=document.createElement('pre');e.style.cssText='color:#f66;font-size:15px;white-space:pre-wrap';e.textContent=d.id+' '+g.getShaderInfoLog(h);tuju.replaceWith(e);console.log('GALAT '+d.id+' '+g.getShaderInfoLog(h));return}g.attachShader(P,h)};
 s(g.VERTEX_SHADER,`#version 300 es
 void main(){vec2 p=vec2((gl_VertexID<<1)&2,gl_VertexID&2);gl_Position=vec4(p*2.-1.,0,1);}`);s(g.FRAGMENT_SHADER,F);g.linkProgram(P);const t1=(g.getProgramParameter(P,g.LINK_STATUS),performance.now());if(!g.getProgramParameter(P,g.LINK_STATUS))return;g.useProgram(P);
 if(d.T){const k=document.createElement('canvas');k.width=k.height=512;const x=k.getContext('2d');x.textAlign='center';d.T(x);g.pixelStorei(g.UNPACK_FLIP_Y_WEBGL,true);g.pixelStorei(g.UNPACK_PREMULTIPLY_ALPHA_WEBGL,false);g.bindTexture(g.TEXTURE_2D,g.createTexture());g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,k);g.generateMipmap(g.TEXTURE_2D)}
 const u=n=>g.getUniformLocation(P,n),t=d.t||[0,d.s*.9,0],v=d.d||[.62,.45,.9],l=Math.hypot(...v),Z=d.s;
 g.viewport(0,0,c.width,c.height);g.uniform2f(u('R'),c.width,c.height);g.uniform1f(u('Z'),Z);g.uniform3f(u('TGT'),...t);g.uniform3f(u('CAM'),...v.map((a,i)=>t[i]+a/l*Z*3.5));
 g.enable(g.SCISSOR_TEST);const px=new Uint8Array(4*114);for(let y=0;y<c.height;y+=82)for(let x=0;x<c.width;x+=228){g.scissor(x,y,228,82);g.drawArrays(g.TRIANGLES,0,3);g.readPixels(x,y,1,1,g.RGBA,g.UNSIGNED_BYTE,px)}
 const k2=tuju.getContext('2d');k2.imageSmoothingQuality='high';k2.drawImage(c,0,0,570,410);g.readPixels(300,410,114,1,g.RGBA,g.UNSIGNED_BYTE,px);if(g.getError()||!px.some((v,i)=>i%4<3&&v>8&&v<250))console.log('GALAT '+d.id+' gambar kosong');g.deleteProgram(P);console.log(`WAKTU ${d.id} susun ${Math.round(t1-t0)} gambar ${Math.round(performance.now()-t1)}`)}   // per petak supaya driver kartu grafis tidak kehabisan waktu
function lembar(){const e=g&&g.getExtension('WEBGL_debug_renderer_info');console.log('WAKTU '+(e&&g.getParameter(e.UNMASKED_RENDERER_WEBGL)));const q=new URLSearchParams(location.search),ids=q.get('id').split(','),x=q.get('uji');
 const S={A:'A-rumah-keluarga',B:'B-ritual-santet',C:'C-tangan-alat',D:'D-desa-makam',E:'E-pakde-watuireng'};
 document.body.innerHTML=`<h1>${q.get('judul')||''}</h1><div class=g>`+ids.map(i=>{const d=DAFTAR.find(e=>e.id==i),n=+i.slice(1)-1;return `<div><div class=k><canvas id=c${i} width=570 height=410></canvas><i style="background:url(../../redesain/sekarang-${S[i[0]]}.png) -${3+280*(n%6)}px -${54+314*Math.floor(n/6)}px"></i></div><h2>${i} ${d.nama}<b>maks ${d.seg.toLocaleString('id-ID')} segitiga</b></h2><p>${d.ket}</p></div>`}).join('')+'</div>';
 ids.forEach(i=>gambar(document.getElementById('c'+i),DAFTAR.find(e=>e.id==i)))}
