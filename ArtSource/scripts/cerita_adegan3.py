"""Adegan 3 (api tertua): sosok luruh menjadi asap, menyusuri makam ke bawah, dan obor penjaga padam satu per satu."""
from cerita_interior import *
DUR=7.5; POTONG=2.1
SOUNDS=[(0,"sfx_steam.wav",.6),(.2,"Music/extinguisher_base.ogg",.65,7.3,.8,1.2),(2.1,"sfx_snuff_hiss.wav",.7),(2.75,"sfx_snuff_hiss.wav",.5),(3.0,"sfx_death_tulang.wav",.6),(3.9,"sfx_snuff_hiss.wav",.5),(4.2,"sfx_death_tulang.wav",.55),(5.9,"sfx_pemadam_intro.wav",.7)]
rd=random.Random(21)
# ---------- bagian A: pintu makam dari dekat
GX=160; DPT=[(rd.random(),rd.uniform(-1,1),rd.random()*6.3,rd.random()) for _ in range(150)]
BINT=[(rd.randrange(W),rd.randrange(8,80),rd.random()) for _ in range(26)]
def makam():
    m=np.zeros((H,W)); k=np.zeros((H,W),bool)
    def kotak(x0,y0,x1,y1,v,tepi=.95):
        x0,x1=GX+x0,GX+x1; s=np.s_[y0:y1+1,x0:x1+1]; m[s]=v+.08*(acak(np.floor(Y[s]/5),np.floor(X[s]/9))-.5)*2; k[s]=1; m[y0,x0:x1+1]=tepi; m[y1,x0:x1+1]=.1
    for i in range(16): w=18+i*5; y=46+i; m[y,GX-w:GX+w]=.55 if i<14 else .9; k[y,GX-w:GX+w]=1; m[y,GX-w:GX-w+5]=m[y,GX+w-5:GX+w]=.95
    kotak(-102,62,101,69,.6); kotak(-94,70,93,73,.35)
    kotak(-84,74,83,146,.22,.1)
    for c in(-78,-48,34,64):                      # tiang beralur
        kotak(c-2,74,c+16,78,.8); kotak(c-2,139,c+16,146,.7); s=np.s_[79:139,GX+c:GX+c+15]; u=np.arange(15); m[s]=.38+.34*np.sin(u/14*math.pi)[None]-.22*(u%4==0)[None]; k[s]=1
    kotak(-26,80,25,86,.75); kotak(-26,87,-20,146,.6); kotak(19,87,25,146,.6)
    for i,y in enumerate((147,152,157)): kotak(-100-i*9,y,99+i*9,y+4,.62-.06*i)
    return m,k
MK_M,MK=makam(); PINTU=(np.abs(X-GX)<19)&(Y>87)&(Y<147)
def adegan_a(t):
    tl=math.floor(t*8)/8             # kedip api melangkah 8x per detik supaya pola titik tidak bergetar
    I=np.zeros((H,W,3),np.uint8); ramp(I,np.ones((H,W),bool),1.2+Y/180*3.0+.4*np.sin(X/40),["#08060E","#0E0A14","#15101E","#1F1830","#281F40"],.6)
    for x,y,r in BINT:
        if sin(t*3+r*20)<.9: px(I,x,y,"#544280" if r<.7 else "#9C86CC")
    tanah=Y>150+4*np.sin(X/31)+2*np.sin(X/9); I[tanah]=hx("#0E0B15")
    ob=[1-ez(.55+i*.18,.85+i*.18,t) for i in(0,1)]; L=sum(sorot(GX+s*31,100,24,1.0*o*(1+.06*sin(tl*13+s)),2.2) for s,o in zip((-1,1),ob))
    L=L+.0*X; N=np.clip(.62-.0026*np.abs(X-GX)-.0016*Y,.1,1); sinari(I,MK,MK_M,L,N)
    I[PINTU]=hx("#060409"); v=PINTU&(Y>136); ramp(I,v,(Y-136)/10*1.6,["#060409","#0E0B15","#14101E"],.5)
    for s,o in zip((-1,1),ob):
        x=GX+s*31
        for y in range(101,110): px(I,x,y,"#4A2E1F"); px(I,x+1,y,"#2E1E1C")
        api(I,x,101,8*o,t,s); 
        if o>.2: halo(I,x,97,11*o,o)
        elif t<1.9:
            for j in range(3): c=(t*1.3+j*.33)%1; px(I,x+2*sin(c*5+j),99-c*16,"#473A60" if c<.5 else "#322944")
    # jubah luruh: gumpal besar di atas, berpusar mengecil ke dalam pintu
    P=[]; hab=ez(1.35,2.05,t)
    for q,sx,ph,k in DPT:
        c=(t*.80+q)%1; 
        if t*.80+q-c<.0 or (c<hab): continue
        y=-30+c**1.15*150; w=(92*(1-c)**1.3+5)*(1-.5*hab); x=GX+w*(.75*sx+.35*sin(c*7-t*3+ph)); r=(19*(1-c)+7.5)*(.75+.5*k)
        P.append((x,min(y,124),r*(1-ez(.9,1,c)*.6)))
    B=asap(I,P); e=ez(.1,.3,t)*(1-ez(1.35,1.5,t)); ym=34+78*ez(.5,1.45,t); mata(I,GX+5*sin(t*4)*(1-ez(.8,1.4,t)),ym,e,4 if t<1 else 3)
    return I,ez(0,.35,t)*(1-ez(POTONG-.22,POTONG,t))
# ---------- bagian B: penampang makam, tiga tingkat
L1,L2,L3=(18,52),(68,101),(113,156)               # langit-langit, lantai
KAN=(X>286)&(X<308); KIR=(X>12)&(X<34)
RU=((Y>L1[0])&(Y<L1[1])&(X<308))|(KAN&(Y>=L1[0])&(Y<L2[1]))|((Y>L2[0])&(Y<L2[1])&(X>12)&(X<308))|(KIR&(Y>=L2[0])&(Y<L3[1]))|((Y>L3[0])&(Y<L3[1])&(X>12)&(X<290))
MB=bata(X,Y); MT=batu(X,Y); PIL=np.zeros((H,W),bool)
for (a,b),xs in((L1,(52,128,204)),(L2,(70,146,222)),(L3,(84,196,276))):
    for x in xs:
        s=np.s_[a+1:b,x:x+9]; PIL[s]=1; MB[s]=.45+.35*np.sin(np.arange(9)/8*math.pi)[None]; MB[a+1:a+4,x-2:x+11]=.85; MB[b-3:b,x-2:x+11]=.75; MB[a+4,x:x+9]=.1
        for q in(np.s_[a+1:a+4,x-2:x+11],np.s_[b-3:b,x-2:x+11]): PIL[q]=1
LT=edge(~RU,0,1)&(Y>L1[0]+5); AT=edge(~RU,0,-1)
JAL=[(-30,38),(60,36),(150,38),(240,36),(285,38),(297,48),(298,70),(290,86),(240,86),(150,88),(70,86),(34,88),(23,98),(23,124),(36,138),(90,138),(150,134),(172,132)]
JP=curve(JAL,20); JL=np.concatenate([[0],np.cumsum([math.dist(a,b) for a,b in zip(JP,JP[1:])])]); JPX,JPY=np.array(JP).T
di=lambda s:(float(np.interp(s,JL,JPX)),float(np.interp(s,JL,JPY)))
def kepala(t): return -10+(JL[-1]+10)*(.5*np.clip((t-2.15)/3.75,0,1)+.5*ez(2.1,6.0,t))
TW=[float(x) for x in np.arange(2.1,6.6,.01)]; KW=[kepala(x) for x in TW]
def saat(x,y):                                     # kapan kepala asap melewati titik ini
    s=JL[int(np.argmin((JPX-x)**2+(JPY-y)**2))]; return float(np.interp(s,KW,TW))
OB=[(x,33,saat(x,38)) for x in(30,92,168,248)]+[(x,82,saat(x,87)) for x in(262,186,110,52)]+[(x,129,saat(x,137)) for x in(62,)]
PJ=[(70,52,saat(76,38),1),(146,52,saat(152,38),1),(226,52,saat(232,38),1),(200,101,saat(204,87),-1),(86,101,saat(90,87),-1)]
MGF=spr_("Prototype/mage_0"); TL_,TLM=spr_("Prototype/skeleton_0"),spr_("Prototype/skeleton_eyes_0")
PJG=MGF.copy()                                     # penjaga: jubah tembaga, tengkorak di balik tudung
for a,b in(("#342852","#4A2A2C"),("#544280","#7A4234"),("#281F40","#35202C")): PJG[np.all(PJG[...,:3]==hx(a),-1)]=hx(b)+(255,)
PJG[4:11,12:]=np.where((PJG[4:11,12:,:1]>150),0,PJG[4:11,12:])
for x,y,c in((5,5,"#D6CCB6"),(6,5,"#D6CCB6"),(7,5,"#D6CCB6"),(8,5,"#D6CCB6"),(5,6,"#060409"),(6,6,"#D6CCB6"),(7,6,"#D6CCB6"),(8,6,"#060409"),(6,7,"#988C78"),(7,7,"#988C78")): PJG[y,x]=hx(c)+(255,)
TULANG=TL_.copy(); TULANG[np.all(TL_[...,:3]==TLM[...,:3],-1)&(TLM[...,3]>0)]=(6,4,9,255)
TUNGKU=[spr_(f"Finale/furnace_{i}") for i in range(5)]; FXX,FYY=222,118
GP=[(rd.random(),rd.uniform(-1,1),rd.random()*6.3) for _ in range(46)]
def adegan_b(t):
    I=np.zeros((H,W,3),np.uint8); s0=kepala(t); ks=1-.45*ez(6.1,7.1,t); tl=math.floor(t*8)/8; fl=ks*(1+.06*sin(tl*11)+.04*sin(tl*19)); Lh=np.zeros((H,W))
    lantai=lambda y:(np.abs(Y-y)<26)                # cahaya tidak menembus batu ke tingkat lain
    for x,y,tp in OB:
        o=1-ez(tp-.12,tp+.06,t)
        if o>0: Lh+=sorot(x,y-2,15,.95*o*(1+.07*sin(tl*12+x)),2.4)*lantai(y)
    for x,y,tp,a in PJ:
        o=1-ez(tp-.10,tp+.05,t)
        if o>0: Lh+=sorot(x+(15 if a>0 else 0),y-15,12,.8*o*(1+.07*sin(tl*14+x)),2.4)*lantai(y-18)
    Lh+=sorot(FXX+20,FYY+28,40,1.35*fl,2.2)*(Y>L3[0]-9)*(X>20)
    sinari(I,~RU,MT,Lh*.55,np.full((H,W),.21)); sinari(I,RU,MB*.85,Lh,np.full((H,W),.25)); sinari(I,PIL,MB,Lh*1.25,np.full((H,W),.36))
    tp=LT; sinari(I,tp,np.full((H,W),.95),Lh*1.3,np.full((H,W),.46)); I[AT]=hx("#060409")
    for x,y,tp in OB:
        o=1-ez(tp-.12,tp+.06,t); w=MB
        for j,c in enumerate(("#4A2E1F","#4A2E1F","#4A2E1F","#4A4452","#2E1E1C")): px(I,x,y+j,c); px(I,x+1,y+j,"#2E1E1C")
        api(I,x,y,6*o,t,x)
        if o>.3: halo(I,x,y-3,9,o)
        elif tp<t<tp+1.1:
            for j in range(3): c=(t-tp+j*.2)/1.3; px(I,x+2*sin(c*6+j),y-2-c*13,"#473A60" if c<.5 else "#322944")
    f=TUNGKU[0] if ks<.02 else TUNGKU[1+int(t*9)%4]; tempel(I,f,FXX,FYY-1,.62+.42*ks); halo(I,FXX+20,FYY+29,26*ks,ks*.8)
    for q,sx,ph in GP[:14]: c=(t*.5+q)%1; px(I,FXX+20+sx*9+3*sin(c*6+ph),FYY+20-c*22,"#FF8A3D" if c<.5 else "#96461E")
    for x,y,tp,a in PJ:                             # penjaga tumbang: jubah rebah, tulang tersisa, lalu mata merah
        q=(t-tp)/.42; arah=1 if a>0 else -1; spt=PJG if a>0 else PJG[:,::-1]
        if q<1:
            h=1-.72*max(0,q)**2; n=max(3,int(round(16*h))); idx=(np.arange(n)/n*16).astype(int); sh=spt[idx]; kr=round(arah*3*max(0,q))
            tempel(I,sh,x+kr,y-n,.75 if q<0 else .75-.3*q,"#C8632A" if q<0 else None,arah,1)
            ox=x+(15 if a>0 else 0)+round(arah*9*max(0,q)); oy=y-12+round(11*max(0,q)**2)
            for j in range(5): px(I,ox-(round(j*max(0,q))*arah),oy+(j if q<.5 else 0),"#4A2E1F")
            api(I,ox,oy-1,5*(1-ez(-.3,.1,q)),t,x)
            if q<-.2: halo(I,ox,oy-3,7,1)
        else:
            for a_,b_,c in((1,-1,"#4A2A2C"),(2,-2,"#7A4234"),(3,-1,"#4A2A2C"),(4,-1,"#35202C"),(11,-1,"#4A2A2C"),(12,-1,"#35202C"),(13,-1,"#4A2A2C")): px(I,x+a_,y+b_,c)
            naik=ez(1.2,2.6,q); n=max(4,int(round(16*(.35+.65*naik)))); idx=(np.arange(n)/n*16).astype(int); tempel(I,TULANG[idx],x+1,y-n,.42)
            if q>2.2 and sin(q*9)>-.8:
                for d in(5,8): px(I,x+1+d,y-n+round(4*n/16),"#FF3A2E")
    # asap menyusuri lorong
    P=[]; pj=150+60*ez(2.6,4,t); pj*=1-.72*ez(5.5,6.3,t); diam=ez(5.7,6.5,t)
    for j in range(100):
        u=j/99; k=u*33; s=s0-u*pj
        if s<-25: continue
        x,y=di(max(0,s)) if s>=0 else(-30+s,38); w=1-u; r=(11.5*w**.6+2.2)*(.80+.30*abs(sin(s*.085+1.5*sin(s*.031)+t*.8))+.14*sin(s*.21-t*1.3)); P.append((x+1.5*sin(k*.6+t*4),y+4.5*(1-w*.5)*sin(u*9-t*7+k*.2)-6*diam*w*(1+sin(k*2.1)),r*(1+.35*diam*w)))
    for q,sx,ph in GP: 
        c=(t*1.1+q)%1; s=s0-30-c*pj*1.05
        if s>0 and t<6.4: x,y=di(s); P.append((x+6*sx,y-5-11*c+sx*3,(3+4*abs(sx))*(1-c)))
    B=asap(I,P,.55)
    hx_,hy_=di(min(s0,JL[-1])); mata(I,hx_+(1 if t<3.9 or t>5 else -2),hy_-2-6*diam,ez(2.2,2.5,t)*(1 if not 6.35<t<6.45 else 0),3)
    g=max(0,diam-.2)
    if g>0:                                        # bara tungku mulai tersedot
        for q,sx,ph in GP: c=(t*.8+q)%1; e=c**1.4; px(I,FXX+16+(hx_+4-FXX-16)*e,FYY+26+(hy_-FYY-26)*e+sx*7*sin(c*math.pi),"#FFCC66" if c<.4 else "#FF8A3D" if c<.75 else "#96461E")
    return I,ez(POTONG,POTONG+.25,t)*(1-ez(DUR-.45,DUR-.05,t))
def frame(t):
    I,f=adegan_a(t) if t<POTONG else adegan_b(t); return selesai(I,f)
