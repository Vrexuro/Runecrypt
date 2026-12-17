"""Dasar cerita pembuka (M5c-2): kanvas 320x180, palet, pola titik, sprite guru dan murid tampak belakang.
Tiap adegan adalah fungsi murni dari t. Teks tidak digambar di sini; Unity yang menampilkannya."""
import math, random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
W,H=320,180; FPS=30
A=(Path(__file__).resolve().parents[2]/"Assets/Runecrypt/Art").as_posix()+"/"
sin,cos=math.sin,math.cos; e_=math.exp
hx=lambda s:tuple(int(s[i:i+2],16) for i in(1,3,5))
Y,X=np.mgrid[0:H,0:W].astype(np.float32)+.5
B4=np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]])/16+1/32-.5
BAY=np.tile(B4,(H//4+1,W//4))[:H,:W]
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
ez=lambda a,b,t:float(ss(a,b,t))
def spr(t,t0,a,w=4.2,d=1.7): return 0 if t<t0 else a*e_(-(t-t0)*d)*sin((t-t0)*w)
def curve(p,n=12):
    p=[p[0]]+list(p)+[p[-1]]; o=[]
    for i in range(1,len(p)-2):
        for k in range(n):
            t=k/n; o.append(tuple(.5*(2*p[i][c]+(p[i+1][c]-p[i-1][c])*t+(2*p[i-1][c]-5*p[i][c]+4*p[i+1][c]-p[i+2][c])*t*t+(3*p[i][c]-p[i-1][c]-3*p[i+1][c]+p[i+2][c])*t**3) for c in(0,1)))
    return o+[p[-2]]
def edge(m,dx,dy): return m&~np.roll(m,(dy,dx),(0,1))
def roll0(a,dx):
    o=np.zeros_like(a)
    if dx==0: return a
    if dx>0: o[:,dx:]=a[:,:-dx]
    else: o[:,:dx]=a[:,-dx:]
    return o
SKY=["#08060E","#0E0A14","#15101E","#1F1830","#281F40","#342852","#4A3462","#6A4058"]
CLO=["#0E0A14","#15101E","#211A2E","#322944","#473A60"]; WRM=["#211A2E","#35202C","#4A2A2C","#6A3426","#96461E","#C8632A"]
NOISE=np.random.default_rng(5).random((200,200))
def px(I,x,y,c):
    x,y=math.floor(x),math.floor(y)
    if 0<=x<W and 0<=y<H: I[y,x]=hx(c) if isinstance(c,str) else c
def over(I,T,m=None):
    v=T[...,3]>0
    if m is not None: v=v&m
    I[v]=T[v][:,:3]
def blend(I,D,L,k):                  # redup bertahap rata, tanpa pola titik
    k=round(max(0,min(1,k))*6)/6; v=D[...,3]>0; I[v]=(D[v][:,:3]*(1-k)+L[v][:,:3]*np.array([k,k**1.35,k**1.6])).astype(np.uint8)
def ramp(I,mask,lev,cols,dith=.5,B=BAY):
    c=np.array([hx(s) for s in cols],np.uint8); I[mask]=c[np.clip(np.floor(lev[mask]+B[mask]*dith+.5),0,len(cols)-1).astype(int)]
# ---------- guru dan murid dari sprite gim, tampak belakang
def back(im,kind):
    a=np.array(im.convert("RGBA")); key={hx(v) for v in("#1A1420","#281F40","#342852","#544280","#6C579C","#9C86CC")}; h,w=a.shape[:2]; rgb=lambda y,x:tuple(int(v) for v in a[y,x,:3])
    if kind=="guru":
        for y in range(29,59):
            xs=[x for x in range(19,40) if a[y,x,3] and rgb(y,x) not in key]
            if not xs: continue
            for x in range(min(xs)-1,max(xs)+2):
                f=(x-30)+(y-44)*.06*(1 if x>30 else -1); c="#544280"
                if abs(f-4)<1 or abs(f+5)<.8: c="#342852"
                if abs(f)<.8 and y>41: c="#281F40"
                if abs(f+3.6)<.6 or abs(f-5.4)<.6: c="#6C579C"
                if y<40 and abs(f)<.8: c="#6C579C"
                if 39<=y<=41: c="#281F40" if abs((y-39)-(1.6-((x-30)/6)**2))<1 else c
                a[y,x]=hx(c)+(255,)
        a[20:42,44:56]=0; a[38:50,46:56]=0
        for y,xe in zip(range(38,52),(40,41,41,42,42,43,43,44,44,44,45,45,45,45)):
            a[y,xe+1:56]=0
            if a[y,xe,3]: a[y,xe]=hx("#1A1420")+(255,)
    else:
        for y in range(h):
            for x in range(w):
                if not a[y,x,3]: continue
                t=rgb(y,x)
                if x>=12 and t[0]>200: a[y,x]=0
                elif 4<=x<=12 and 3<=y<=8 and t not in{hx("#342852"),hx("#544280")}: a[y,x]=hx("#544280" if x<8 else "#342852")+(255,)
        a[4:9,7]=hx("#6C579C")+(255,)
    return a
G=back(Image.open(A+"Bosses/guru_free_0.png"),"guru")[:,::-1]; MG=back(Image.open(A+"Prototype/mage_0.png"),"mage")
col=lambda *c:np.any([np.all(G[...,:3]==np.array(hx(v)),-1) for v in c],0)&(G[...,3]>0)
XX,YY_=np.meshgrid(np.arange(64),np.arange(64))
LAM=(XX>=49)&(YY_>=25)&(YY_<=33)&(G[...,3]>0)&(XX<=56)
STF=(XX>=44)&(YY_<58)&(G[...,3]>0)&~LAM&(col("#2E1E1C","#4A2E1F","#6A4028","#8C5A36","#D29A72","#9C664C","#5E3C38","#B48A40","#6E5226")|((YY_<37)&(XX>=44))|((XX>=46)&(XX<=51)&col("#1A1420")&(YY_<57)))
def cut(m): o=G.copy(); o[~m]=0; return o
GL,GS=cut(LAM),cut(STF); GB=G.copy(); GB[LAM|STF]=0
for y in range(36,58):               # badan di balik tongkat ditutup supaya tidak berlubang saat tongkat naik
    xs=np.where(GB[y,:,3]>0)[0]; r=np.where(GB[y,48:,3]>0)[0]
    if len(r) and len(xs):
        for x in range(40,48+r.max()):
            if not GB[y,x,3]: GB[y,x]=hx("#342852")+(255,)
def warp(a,t,wind,ph,lean,base,breath,wc):   # kain tertiup: sisi kiri bawah melambai, badan condong, bahu bernapas
    h,w=a.shape[:2]; pad=6; o=np.zeros((h,w+pad*2,4),np.uint8); yy,xx=np.mgrid[0:h,0:w+pad*2].astype(float); xs=xx-pad
    l=np.clip((yy-base*.45)/(base*.55),0,1); left=ss(wc+base*.12,wc-base*.35,xs)
    d=-wind*l*left*(1.6+1.5*np.sin(t*5.2+yy*.35+ph)+.8*np.sin(t*8.1+yy*.6+ph))*base/60*1.5+lean*(base-yy)
    sy=np.where(yy<base*.8,yy-(1 if breath>.35 else 0),yy); sy=np.clip(sy,0,h-1).astype(int); sx=np.floor(xs-d+.5).astype(int)
    ok=(sx>=0)&(sx<w); o[ok]=a[sy[ok],sx[ok]]; return o,pad
def put(I,a,x0,y0,base,LX,LY,lx,rimy,rimb=99):
    h,w=a.shape[:2]; vis=a[...,3]>0; yy,xx=np.mgrid[0:h,0:w]; gx,gy=xx+x0,yy+y0; ok=vis&(gx>=0)&(gx<W)&(gy>=0)&(gy<H)
    dd=np.hypot(gx-LX,gy-LY); k=np.round((base+.50*lx*np.exp(-(dd/20)**2))*5)/5; c=np.clip(a[...,:3]*k[...,None]*np.array([1.06,.96,.98]),0,255).astype(np.uint8)
    r=vis&~np.roll(vis,-1,1)&(yy>rimy)&(yy<rimb); c[r&(dd<40)]=hx("#7A3A2A"); c[r&(dd<24*lx)]=hx("#C8632A"); I[gy[ok],gx[ok]]=c[ok]
def selesai(I,masuk=1,keluar=1,sx=0,sy=0):   # getar, pita hitam untuk teks, gelap-terang bertahap
    if sx or sy: I=I[np.clip(np.arange(H)+sy,0,H-1)][:,np.clip(np.arange(W)+sx,0,W-1)]
    I=I.copy(); I[:8]=hx("#060409"); I[162:]=hx("#060409"); f=round(min(masuk,keluar)*8)/8
    return Image.fromarray((I*f).astype(np.uint8) if f<1 else I)
