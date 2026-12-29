O('A3','Meja cor dapur',500,'Cor semen bertepi tumpul, ubin putih kusam yang sebagian retak, rongga di bawah untuk tabung gas.',{s:1.75,t:[0,.4,-.05],d:[.5,.55,1],
M:`float g=(fb(p*5)-.47)*.03;float a=min(rb(p-vec3(0,.81,-.6),vec3(1.96,.045,.32),.02),rb(p-vec3(-1.64,.81,.3),vec3(.32,.045,.66),.02));A(a+g*.4,22);
vec3 q=p-vec3(0,.385,-.6);q.x=abs(abs(q.x)-1.28)-.63;A(rb(q,vec3(.055,.39,.29),.015)+g*.4,22);A(rb(p-vec3(-1.64,.385,.88),vec3(.29,.39,.055),.015)+g*.4,22);`,
C:`if(i==22&&n.y>.7&&p.y>.8){vec2 b=floor(p.xz/.2);c=vec3(.56,.55,.50)*(.8+.3*h1(vec3(b,1)))*(.75+.45*k2);c=mix(vec3(.13,.12,.10),c,ub(p.xz,.2,.012));if(h1(vec3(b,4))>.75)c*=smoothstep(.0,.012,abs(p.x-b.x*.2-.1+.4*(p.z-b.y*.2-.1)+.03*sin(p.z*60)));sp=.4;}`});
O('A4','Mangkuk mi',450,'Mangkuk ayam jago berongga, mi kuning dengan kuah, telur, sawi, dan sendok.',{s:.86,t:[0,.46,0],d:[.35,.42,.95],
M:`float b=length(p-vec3(0,.98,0))-.94;float s=max(abs(b)-.03,p.y-.82);s=smin(s,max(abs(length(p.xz)-.36)-.03,abs(p.y-.05)-.05),.05);A(s*.9,18);
float w=.022*sin(p.x*42+6*sin(p.z*7))+.022*sin(p.z*40+7*sin(p.x*6+1));A(max(b+.02,p.y-.6-.10*exp(-3.*dot(p.xz,p.xz))-w)*.5,32);A(max(b+.02,p.y-.6),38);
vec3 q=p-vec3(-.28,.70,.22);q.xy*=ro(.25);A(max(ep(q,vec3(.27,.17,.21)),q.y-.03),49);A(max(ep(q-vec3(.02,0,0),vec3(.14,.14,.13)),q.y-.045),32);
vec3 l=p-vec3(.30,.70+.05*sin(p.x*13),.28);l.xz*=ro(.6);A(ep(l,vec3(.32,.03,.14))*.6,20);
A(kp(p,vec3(.30,.70,-.22),vec3(.86,1.10,-.55),.035,.05),15);`,T:x=>{x.font='300px "Segoe UI Emoji"';x.fillText('🐓',256,370)},
C:`if(i==18){float a=atan(p.x,p.z);if(length(p-vec3(0,.98,0))>.93){vec4 t=tx(vec2((mod(a+.25,1.57)-.785)*.85+.5,(p.y-.17)*1.85));c=mix(c,t.rgb*t.rgb*.8,t.a);if(abs(p.y-.755)<.012)c=vec3(.33,.05,.04);}}`});
O('A5','Ranjang Ibu',900,'Ranjang jati tua, sandaran berlengkung, kasur kapuk cekung di tengah, bantal, selimut lurik.',{s:1.12,t:[0,.42,0],d:[.85,.55,.75],
M:`float g=(fb(p*7)-.47)*.02;vec3 q=vec3(abs(p.x),p.yz);A(kp(q,vec3(.56,0,-.98),vec3(.56,.98,-.98),.04,.034),2);A(ep(q-vec3(.56,1.02,-.98),vec3(.05,.055,.05)),2);A(kp(q,vec3(.56,0,.98),vec3(.56,.56,.98),.04,.034),2);A(ep(q-vec3(.56,.60,.98),vec3(.05,.055,.05)),2);
A(max(rb(p-vec3(0,.62,-.98),vec3(.55,.40,.022),.01),p.y-.80-.17*cos(p.x*2.7)),1);A(rb(p-vec3(0,.40,.98),vec3(.55,.12,.02),.01),1);A(rb(q-vec3(.555,.32,0),vec3(.022,.075,.97),.01),3);
float ck=.05*exp(-3.*(p.x*p.x+p.z*p.z*.6));A((rb(p-vec3(0,.43-ck,0),vec3(.54,.10,.95),.075)+g)*.8,10);A((ep(p-vec3(-.02,.585,-.68),vec3(.36,.10,.22))+g)*.8,40);
float lp=.012*sin(p.z*22+4*sin(p.x*5))+g;A(max(rb(p-vec3(0,.43-ck,.42),vec3(.585,.135,.52),.085)+lp,.25-p.y+.03*sin(p.z*9))*.7,12);`});
O('A6','Kotak kayu',350,'Peti papan dengan tutup, engsel, sudut besi, dan selot. Tutup tetap datar untuk tempat boneka.',{s:.62,t:[0,.3,0],
M:`float g=(fb(p*9)-.47)*.012;float a=rb(p-vec3(0,.26,0),vec3(.50,.26,.35),.012);a+=.010*smoothstep(.012,0,abs(abs(p.y-.26)-.087));A((a+g)*.8,1);
A(rb(p-vec3(0,.56,0),vec3(.52,.04,.37),.012)+g,1);vec3 q=vec3(abs(p.x),p.yz);q.z=abs(q.z);A(max(rb(p-vec3(0,.26,0),vec3(.507,.26,.357),.012),max(.43-abs(p.x),.28-abs(p.z))),14);
A(max(rb(p-vec3(0,.56,0),vec3(.527,.046,.377),.012),max(.43-abs(p.x),.28-abs(p.z))),14);A(rb(q-vec3(.26,.50,.352),vec3(.03,.09,.010),.005),14);A(rb(p-vec3(0,.47,.36),vec3(.05,.075,.012),.006),14);A(tr((p-vec3(0,.42,.378)).xzy,.028,.009),14);`});
O('A7','Kotak sepatu lama',250,'Kardus penyok yang menguning, tutup bersandar miring, label pudar, kertas di dalam.',{s:.66,t:[.05,.25,.05],d:[.5,.7,.9],
M:`float g=(fb(p*4)-.47)*.05;float b=rb(p-vec3(0,.21,0),vec3(.52,.21,.33),.01);b=max(b,-rb(p-vec3(0,.25,0),vec3(.50,.225,.31),.01));A((b+g*.4)*.8,45);
vec3 q=p-vec3(.17,.40,.10);q.xy*=ro(-.18);q.yz*=ro(.10);float t=rb(q,vec3(.54,.055,.35),.01);t=max(t,-rb(q+vec3(0,.02,0),vec3(.525,.055,.335),.005));A((t+g*.3)*.8,45);A(rb(p-vec3(-.36,.38+.02*sin(p.z*20),0),vec3(.12,.004,.24),.003)*.7,19);`,
T:x=>{x.fillStyle='#d8caa0';x.fillRect(0,0,512,512);x.fillStyle='#7a2a20';x.fillRect(0,0,512,130);x.fillStyle='#e9dcc0';x.font='bold 100px Georgia';x.fillText('SEPATU',256,102);x.fillStyle='#40342a';x.font='bold 230px Georgia';x.fillText('42',256,400)},
C:`if(i==45&&n.z>.6&&p.z>.3&&p.z<.36){vec4 t=tx((p.xy-vec2(-.42,.06))/vec2(.24,.2));c=mix(c,t.rgb*t.rgb*(.5+.5*k),t.a*.85);}`});
O('A8','Lampu teplok',400,'Tangki minyak, kepala sumbu kuningan, semprong kaca, dan pemantul seng di belakang.',{s:.60,t:[0,.52,0],d:[.5,.25,.9],
M:`A(smin(ep(p-vec3(0,.17,0),vec3(.19,.12,.19)),cyl(p-vec3(0,.03,0),.03,.13),.05),29);A(smin(cyl(p-vec3(0,.31,0),.035,.07),cyl(p-vec3(0,.36,0),.012,.10),.02),16);vec3 w=p-vec3(.12,.33,0);A(min(cap(w,vec3(-.06,0,0),vec3(.03,0,0),.009),cyl((w-vec3(.035,0,0)).yxz,.006,.028)),16);
float R1=.065+.055*exp(-pow((p.y-.52)/.09,2))+.012*smoothstep(.8,1,p.y);A(kc(max(abs(length(p.xz)-R1)-.004,abs(p.y-.68)-.31)*.8),17);
A(ep(p-vec3(0,.49,0),vec3(.022,.075,.022)),27);vec3 q=p-vec3(0,.60,-.16);float s=length(q-vec3(0,0,.5))-.55;A(max(max(abs(s)-.006,length(q.xy)-.23),q.z-.2),15);A(rb(p-vec3(0,.34,-.18),vec3(.02,.20,.006),.003),15);`,C:`if(i==29){c=mix(c,vec3(.12,.06,.04),smoothstep(.5,.7,k));}`});
O('A9','Sapu ijuk',300,'Gagang bambu, ikatan tali, serat ijuk yang mengembang dan tidak rata di ujung.',{s:1.02,t:[0,.95,0],d:[.3,.2,1],
M:`vec3 q=p-vec3(-.12,0,0);q.xy*=ro(-.10);A(bam(q-vec3(0,.42,0),1.5,.022,.42),5);float t=clamp((.52-q.y)/.5,0,1);float w=mix(.035,.24,pow(t,.8));float sr=.006*sin(q.x*mix(420,130,t));
float a=max(rb(q-vec3(0,.27,0),vec3(w,.27,mix(.032,.06,t)),.02)+sr,.03+.04*ns(vec3(q.x*40,1,1))-q.y);A(a*.6,26);A(min(min(tr(q-vec3(0,.50,0),.045,.012),tr(q-vec3(0,.475,0),.05,.012)),tr(q-vec3(0,.45,0),.055,.012)),25);`});
O('A10','Rak bumbu',450,'Rak kayu berpagar rendah, tiga toples kaca berisi ketumbar, cabai bubuk, dan merica, tutup seng.',{s:.80,t:[0,.32,0],d:[.35,.42,.95],
M:`A(rb(p-vec3(0,.04,0),vec3(1,.04,.42),.012),1);A(rb(p-vec3(0,.20,.40),vec3(1,.035,.018),.008),1);A(rb(p-vec3(0,.33,-.41),vec3(1,.27,.018),.008),1);A(rb(vec3(abs(p.x)-.98,p.y-.30,p.z),vec3(.022,.30,.42),.012),2);
float j=ir(p.x,.60,1);vec3 q=vec3(p.x-.60*j,p.y-.08,p.z);float gx=cyl(q-vec3(0,.23,0),.21,.20)-.02;A(kc(gx),17);A(max(cyl(q-vec3(0,.17+.03*j,0),.15+.03*j,.185),q.y-.31-.05*j-.03*ns(p*14)),j<-.5?25:j<.5?29:9);A(cyl(q-vec3(0,.50,0),.045,.20)-.012+.004*sin(atan(q.x,q.z)*30)*step(q.y,.52),15);`});
O('A11','Gelas teh',300,'Gelas belimbing bergaris dengan teh, di atas tatakan kecil.',{s:.66,t:[0,.48,0],d:[.4,.45,.95],
M:`float a=atan(p.x,p.z);float R1=.27+.075*p.y+.012*abs(sin(a*7))*smoothstep(.85,.7,p.y);float g=max(length(p.xz)-R1,abs(p.y-.55)-.48);A(kc(max(g,-max(length(p.xz)-R1+.025,.14-p.y))*.8),17);A(max(length(p.xz)-R1+.03,abs(p.y-.46)-.33)*.8,38);
float t=abs(p.y-.035-.10*smoothstep(.3,.62,length(p.xz)))-.014;A(max(t,length(p.xz)-.60)*.7,18);`,C:`if(i==18&&abs(length(p.xz)-.55)<.012)c=vec3(.10,.22,.40);`});
O('A12','Sisa makanan',350,'Nasi dan tulang ayam di atas sobekan daun pisang yang melengkung.',{s:.92,t:[0,.18,0],d:[.4,.75,.9],
M:`float h=.05+.10*pow(abs(p.x)*.85,2.)+.05*sin(p.z*3+p.x*2)*abs(p.x)+.008*sin(p.z*60);A(max(abs(p.y-h)-.012,max(abs(p.x)-.98-.05*sin(p.z*9),abs(p.z)-.78-.04*sin(p.x*17)))*.6,20);
float n1=ep(p-vec3(-.12,.12,-.05),vec3(.50,.30,.42))+.05*(ns(p*24)-.5);A(n1*.6,49);vec3 q=p-vec3(.38,.20,.30);q.xz*=ro(.5);q.xy*=ro(.12);float b=kp(q,vec3(-.28,0,0),vec3(.26,0,0),.04,.032);b=smin(b,length(q-vec3(-.31,0,.035))-.055,.03);b=smin(b,length(q-vec3(-.31,0,-.035))-.055,.03);b=smin(b,length(q-vec3(.28,0,0))-.05,.03);A(b,39);
vec3 e=p-vec3(.10,.36,.12);e.xz*=ro(-.7);A(smin(kp(e,vec3(-.2,0,0),vec3(.12,.02,0),.03,.028),ep(e-vec3(.17,.01,0),vec3(.12,.07,.075)),.04),35);`,C:`if(i==20){c=mix(c,vec3(.20,.26,.08),smoothstep(.03,.0,abs(p.z)));}`});
O('A13','Buah tangan Pakde',600,'Keranjang rotan bergagang berisi jeruk, apel, dan pisang.',{s:.92,t:[0,.62,0],d:[.5,.45,.9],
M:`float w=.74+.12*p.y;vec3 q=vec3(p.x/1.28,p.yz);float l=length(q.xz);float b=max(abs(l-w)-.025,abs(p.y-.30)-.28);b+=.014*(1-2*anyam(vec2(atan(q.x,q.z)*.95,p.y),.10));b=min(b,cyl(q-vec3(0,.05,0),.03,w));A(b*.6,25);A(tr(q-vec3(0,.59,0),.81,.045)*.8,25);
A(max(abs(length(p.xy-vec2(0,.55))-.86)-.032,abs(p.z)-.035),25);
A(min(min(length(p-vec3(-.50,.62,.22)),length(p-vec3(-.12,.66,.42))),length(p-vec3(-.36,.70,-.24)))-.25,32);A(min(length(p-vec3(.30,.64,.36)),length(p-vec3(.10,.72,-.05)))-.24,29);
for(float i=0;i<4;i++){vec3 e=p-vec3(.52,.58,-.05+.13*i);e.xz*=ro(.2*i-.3);float a=length(vec2(length(e.xy)-.36,e.z))-.075*smoothstep(-.42,-.1,e.y+.34);A(max(a,-e.y+.02)*.7,41);}`,C:`if(i==41)c=vec3(.55,.40,.07)*(.7+.5*k);if(i==32){c=vec3(.62,.25,.035)*(.8+.3*k);sp=.3;}`});
O('A14','Tumpukan karung',600,'Tiga karung goni gemuk, saling menindih dan menggelambir, mulut karung diikat tali.',{s:1.28,t:[.05,.84,0],d:[.75,.4,.8],
F:`vec2 krg(vec3 p,vec3 b,vec2 r){vec3 q=p;q.y+=.13*q.x*q.x-.05;float g=.045*(fb(p*2.2)-.47)+.010*sin(p.z*26+4*ns(p*3))*smoothstep(.45,.95,p.x/b.x);float t=smoothstep(.55,1.05,p.x/b.x),k=smoothstep(-.7,-1.05,p.x/b.x);float d=ep(q,vec3(b.x*1.12,b.y*1.12,b.z*1.12));d=smin(d,rb(q,vec3(b.x*.86,b.y*.86,b.z*.88),.26),.20)+g;
vec3 l=q-vec3(b.x+.13,.05,0);float a=atan(l.z,l.y);float m=max((length(l.yz)-mix(.10,.24,smoothstep(-.02,.24,l.x))-.03*sin(a*7)*smoothstep(0,.2,l.x)),abs(l.x-.06)-.17);d=smin(d,m,.10);r=U(r,vec2(d*.7,13));return U(r,vec2(tr((l).yxz,.115,.026)*.8,25));}`,
M:`vec3 a=p-vec3(.0,.40,.50);a.xz*=ro(-.12);r=krg(a,vec3(.72,.40,.44),r);vec3 b=p-vec3(-.02,.40,-.46);b.xz*=ro(.10);r=krg(b,vec3(.74,.40,.44),r);vec3 c=p-vec3(-.06,1.08,.02);c.xz*=ro(-.35);r=krg(c,vec3(.70,.37,.46),r);`});
O('A15','Rak alat tani',700,'Papan gantungan berpaku kayu dengan sabit, garu, dan cangkul tua berkarat.',{s:.98,t:[0,1,0],d:[.35,.12,1],
M:`A(p.z+.25,33);A(rb(p-vec3(0,1.55,-.2),vec3(1,.09,.045),.012),1);vec3 k=p-vec3(0,1.55,-.12);k.x=abs(abs(k.x)-.32)-.20;A(cap(k,vec3(0,0,0),vec3(0,.05,.14),.022),2);
vec3 q=p-vec3(-.60,0,-.05);A(cap(q,vec3(0,.35,0),vec3(0,1.75,0),.028),2);A(rb(q-vec3(0,.34,.03),vec3(.24,.03,.03),.01),14);vec3 g=q-vec3(0,.24,.05);g.x=rp(g.x,.08,3);A(kp(g,vec3(0,.10,0),vec3(0,-.07,.05),.014,.006),14);
q=p-vec3(0,0,-.05);A(cap(q,vec3(0,1.05,0),vec3(0,1.60,0),.032),2);float s=max(abs(length(q.xy-vec2(.17,.83))-.24)-.045*smoothstep(-.35,.25,q.y-.6+q.x*.6),abs(q.z)-.008);s=max(s,-(q.x-.17+.10+ (q.y-.83)*.2)*-1*step(.0,q.y-.83)-1*step(q.y-.83,0));A(max(s,(q.x-.30)*step(.83,q.y))*.7,15);
q=p-vec3(.58,0,-.05);A(cap(q,vec3(0,.35,0),vec3(0,1.72,0),.03),2);vec3 m=q-vec3(0,.42,.10);m.yz*=ro(.9);A(rb(m,vec3(.15,.012,.20),.006),14);A(rb(q-vec3(0,.44,0),vec3(.05,.06,.05),.01),14);`});
O('A16','Bale-bale bambu',900,'Rangka bambu bulat, bilah berjajar di atasnya, ikatan tali di setiap sudut.',{s:1.02,t:[0,.2,0],d:[.6,.55,.9],
M:`vec3 q=vec3(abs(p.x),p.y,abs(p.z));A(bam(q-vec3(.88,0,.42),.42,.038,.30),5);A(bam((p-vec3(-1,.36,0)).yxz-vec3(0,0,sign(p.z)*.42),2,.034,.36),5);A(bam(vec3(q.x-.88,p.z+.5,p.y-.31),1,.03,.3),5);A(bam(vec3(p.x,p.z+.5,p.y-.33),1,.026,.3),5);
float j=ir(p.z,.056,8);vec3 b=vec3(p.x,p.y-.405-.004*sin(j*7),p.z-.056*j);float d=max(length(vec2(b.z,b.y+.018))-.031,abs(b.x)-.98-.02*sin(j*5));d=max(d,-b.y-.006);d-=.004*exp(-pow((fract(p.x*2.6+j*.37)-.5)*26,2));A(d*.8,5);A(max(abs(length(q.xz-vec2(.88,.42))-.045)-.010,abs(p.y-.345)-.045),26);`});
O('A17','Papan lantai kopong',80,'Papan aus dengan ujung patah, lubang paku, dan goresan bekas dicongkel.',{s:.72,t:[0,.03,0],d:[.35,.8,.9],
M:`vec3 q=p-vec3(0,.05,0);q.xz*=ro(.25);float e=.04*ns(vec3(q.z*30,1,1))+.05*sin(q.z*9);float d=rb(q,vec3(1.0,.028,.26),.006);d=max(d,q.x-.92-e);d=max(d,-q.x-.95-e*.7);d+=(fb(q*vec3(2,20,20))-.47)*.012;d=max(d,.018-length(vec2(abs(q.x)-.80,abs(q.z)-.17)));A(d*.7,1);`});
O('A18','Kotak saklar',350,'Kotak sekring lama dengan dua tuas, kabel masuk dari atas, sekrup di sudut, stiker listrik.',{s:1.02,t:[0,1.02,0],d:[.45,.2,1],
M:`A(p.z+.2,33);vec3 q=p-vec3(0,1,0);A(rb(q,vec3(.72,.92,.20),.05),18);A(rb(q-vec3(0,.10,.19),vec3(.50,.42,.04),.03),24);vec3 m=vec3(abs(q.x)-.24,q.y-.10,q.z-.24);A(rb(m,vec3(.19,.34,.045),.02),18);vec3 t=m-vec3(0,.02,.07);t.yz*=ro(q.x>0.?.5:-.5);A(rb(t,vec3(.08,.05,.09),.015),24);
A(cyl((vec3(abs(q.x)-.60,abs(q.y)-.80,q.z-.20)).xzy,.012,.045),15);vec3 k=vec3(abs(q.x)-.12,q.y,q.z+.05);A(cap(k+vec3(.03*sin(p.y*4),0,0),vec3(0,.9,0),vec3(0,2.5,0),.045),24);A(cap(q+vec3(.03*sin(p.y*5),0,.05),vec3(.3,-.9,0),vec3(.3,-2.5,0),.045),24);`,
T:x=>{x.fillStyle='#c9a227';x.fillRect(0,0,512,512);x.fillStyle='#111';x.font='bold 330px Arial';x.fillText('⚡',256,370)},C:`if(i==18){c=vec3(.42,.40,.34)*(.7+.5*k)*(.7+.6*k2);vec4 t=tx((p.xy-vec2(.28,.27))/.28);if(n.z>.8&&p.z<.23)c=mix(c,t.rgb*t.rgb*.7,t.a);sp=.3;}`});
O('A20','Halaman buku Bapak',60,'Kertas menguning yang melengkung, satu sisi sobek, tulisan tangan dan gambar paku.',{s:.95,t:[0,.10,.05],d:[.25,1,.75],
M:`float h=.05+.16*pow(abs(p.x)*.75,3.)+.05*sin(p.x*3+p.z*2)+.03;float e=.035*ns(vec3(1,1,p.z*26))+.03*ns(vec3(1,2,p.z*7));A(max(abs(p.y-h)-.005,max(max(p.x-.75,-p.x-.72+e*1.6),abs(p.z)-.92))*.6,19);`,
T:x=>{x.fillStyle='rgba(40,25,15,.85)';x.font='italic 34px "Segoe Print","Ink Free",cursive';['Tujuh paku di saka.','Cabut menurut hari,','mulai dari Jumat.','Jangan salah urut.'].forEach((s,i)=>x.fillText(s,256,70+i*58));x.lineWidth=5;x.strokeStyle='rgba(40,25,15,.8)';for(let i=0;i<7;i++){x.beginPath();x.moveTo(90+i*55,340);x.lineTo(90+i*55,450);x.moveTo(72+i*55,340);x.lineTo(108+i*55,340);x.stroke()}},
C:`if(i==19&&n.y>.3){vec4 t=tx(vec2(p.x/1.45+.5,.5-p.z/1.8));c=mix(c,t.rgb,t.a);c*=1-.35*smoothstep(.45,.7,k2);}`});
O('A21','Lubang bawah papan',150,'Rongga tanah di bawah lantai dengan tepi papan patah, bukan lembar hitam.',{s:.85,t:[0,.35,0],d:[.3,1,.8],
M:`r.x=p.y;float e=.05*ns(vec3(p.x*22,1,1))+.03*sin(p.x*13);float f=rb(p-vec3(0,.52,0),vec3(3,.05,3),.001);f=max(f,.004-abs(rp(p.z+.27,.54,9)-.0));f=max(f,.27-max(abs(p.z)-0.,0.)-0. > 0. && abs(p.x)<.98+e ? .02 : f);
float lb=max(abs(p.x)-.95-e,abs(p.z)-.27);A(max(rb(p-vec3(0,.52,0),vec3(3,.05,3),.001),-lb)*.8,1);A((p.y-.12-.16*fb(p*3)+.02*sin(p.x*9))*.6,9);A(max(rb(p-vec3(0,.38,.0),vec3(3,.10,3),.01),.0-abs(abs(p.x)-1.15)+.0-(.05-abs(abs(p.x)-1.15))),2);`,
C:`if(i==1){vec2 b=vec2(floor((p.z+.27)/.54),0);c*=.7+.6*h1(vec3(b,2));c*=smoothstep(.0,.012,abs(fract((p.z+.27)/.54+.5)-.5)*.54);}`});
