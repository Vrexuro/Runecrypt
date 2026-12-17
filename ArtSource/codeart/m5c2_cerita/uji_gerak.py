"""UJI GERAK PIKSEL (sekali pakai): 320x180, tiap frame fungsi murni dari t. python pgerak.py still T.. | frames DIR"""
import sys, os, json, math, random
import numpy as np
from PIL import Image, ImageDraw
W,H=320,180; DUR,FPS=14.5,30; CX,FY=212,103
A="D:/Claude/PGIM/Runecrypt/Assets/Runecrypt/Art/"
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
# ---------- gerak (angka & waktu sama dengan gerak.py; koordinat lama = 1.5x)
def pose(t):
    p=ez(1.3,5.5,t); P={}
    P["my"]=-225*(1-p)**1.5+spr(t,5.15,9,3.6,1.5)
    sw=lambda q:(16*(1-ez(1.3,5.8,q))*sin(q*1.5+.4)+2.0*sin(q*.9)+1.0*sin(q*1.7+1))
    P["cx"]=300+sw(t); P["lag"]=sw(t-.45)-sw(t); P["drag"]=(p-ez(1.3,5.5,t-.1))/.1
    P["o"]=ez(3.9,5.6,t)+spr(t,5.45,.16,3.8,1.4); P["rl"]=ez(5.7,7.0,t)+spr(t,6.8,.10); P["rr"]=ez(6.2,7.4,t)+spr(t,7.2,.10)
    P["eat"]=ez(7.3,11.0,t); P["bow"]=ez(6.3,7.9,t)*(1-.55*ez(11.0,11.8,t)); P["turn"]=ez(11.5,12.5,t)+spr(t,12.35,.10)
    P["hx"]=-P["turn"]*10+2.0*sin(t*1.1+.5)*(1-P["turn"]*.5); P["hy"]=P["bow"]*9+1.3*sin(t*1.7-.6)+P["turn"]*3-2.5*ez(10.9,11.4,t)*(1-P["turn"])
    P["th"]=.05*sin(t*.95)*(1-P["turn"]*.6)-.10*P["turn"]+.004*P["lag"]; P["br"]=sin(t*1.7)
    P["wind"]=.35+.15*sin(t*.9)+1.5*e_(-((t-5.3)/.7)**2)+.45*P["eat"]
    P["eyes"]=ez(6.2,6.55,t)*(1-.95*e_(-((t-9.15)/.08)**2))*(1-.95*e_(-((t-11.45)/.09)**2))
    return P
XO,YO=(X-CX)*1.5+300,Y*1.5
def field(t,P):                      # layar -> bentuk asal, hasil dalam koordinat baru
    yy=YO-P["my"]; o=P["o"]; V=150+(yy-150)/(1+.22*(1-o)); w=ss(58,135,V)
    sx=1-(1-(.56+.44*o))*(.22+.78*w); U=300+(XO-P["cx"])/sx
    side=(U-300)/100; far=ss(22,105,np.abs(U-300)); low=ss(88,235,V); g=.6+.75*P["wind"]; amp=low*(.22+.78*far)*g
    dx=amp*(3.6*np.sin(V*.050-t*2.5+side*1.3)+1.7*np.sin(V*.085-t*3.9+side*3)); dy=amp*far*(2.6*np.sin(U*.055+t*2.1)+1.2*np.sin(U*.10-t*3.1))
    dx=dx-P["lag"]*low*1.5
    V2=V+dy+P["drag"]*26*low*(.35+.65*far)+P["br"]*1.7*np.exp(-((V-105)/42)**2); U2=U+dx-(U-300)*.016*P["br"]*np.exp(-((V-105)/45)**2)
    h=1-ss(72,104,V); a=P["th"]*h; rx,ry=U2-300,V2-88
    U3=300+rx*np.cos(a)+ry*np.sin(a)-P["hx"]*h; V3=88-rx*np.sin(a)+ry*np.cos(a)-P["hy"]*h
    fc=np.exp(-((U3-300)**2+(V3-52)**2)/24**2); U3=U3+P["turn"]*5*fc
    return CX+(U3-300)/1.5,V3/1.5
def fwd(U,V,x,y,gx,gy):
    for _ in range(6):
        i,j=int(np.clip(gy,0,H-1)),int(np.clip(gx,0,W-1)); gx+=(x-U[i,j])*.8; gy+=(y-V[i,j])*.8
    return gx,gy
# ---------- bentuk asal sosok: topeng 4x supaya tepi tetap rapi saat dibengkokkan
K4=4
def mask4(draw):
    im=Image.new("1",(W*K4,H*K4)); draw(ImageDraw.Draw(im)); return np.asarray(im)
def smp(m,U,V):
    i,j=np.floor(V*K4).astype(int),np.floor(U*K4).astype(int); ok=(i>=0)&(i<H*K4)&(j>=0)&(j<W*K4)
    return m[np.clip(i,0,H*K4-1),np.clip(j,0,W*K4-1)]&ok
SLV=[(34,64),(48,70),(59,84),(62,102),(57,118),(47,130),(42,126),(38,129),(34,121),(28,112),(24,104),(31,98),(38,90),(38,78),(34,64)]
SL={s:mask4(lambda d:d.polygon([((CX+s*a)*K4,b*K4) for a,b in curve(SLV)],fill=1)) for s in(-1,1)}
def _cr(d):
    for s in(-1,1):
        for pts in([(13,52),(22,60),(33,66),(44,76)],[(9,55),(15,66),(22,76),(27,88)],[(5,57),(8,68),(11,78),(12,86)]): d.line([((CX+s*a)*K4,b*K4) for a,b in curve(pts,20)],fill=1,width=5)
CREASE=mask4(_cr)
half=lambda y:np.interp(y,[12,14,17,22,30,38,44,50,57,66,90,120,150],[4,9,13,17,20,23,28,40,51,57,64,72,80])
F=[-.93,-.80,-.66,-.50,-.35,-.17,.02,.20,.36,.52,.68,.82,.94]; E0=np.array([-1.05]+F); E1=np.array(F+[1.05])
SKY=["#08060E","#0E0A14","#15101E","#1F1830","#281F40","#342852","#4A3462","#6A4058"]
CLO=["#0E0A14","#15101E","#211A2E","#322944","#473A60"]; WRM=["#211A2E","#35202C","#4A2A2C","#6A3426","#96461E","#C8632A"]
NOISE=np.random.default_rng(5).random((200,200))
# ---------- lapisan diam
rnd=random.Random(11); ST=[]
for _ in range(95):
    x,y=rnd.randrange(W),rnd.randrange(8,95)
    if abs(x-CX)<70+rnd.random()*45 and rnd.random()<.55: continue
    r=rnd.random(); ST.append((x,y,r,rnd.random()*6.3,rnd.random()))
CL=[]                                # awan: (warna terang?, x, y)
def cloud(x,y,w,c1,c2,sp):
    P=np.zeros((14,w*2,3),np.uint8); m=np.zeros((14,w*2),bool)
    for k in range(int(w/5)):
        u=rnd.uniform(-1,1); l=int((1-abs(u))*w*.3+6); yy=int(7+rnd.randrange(-2,3)*(1-abs(u))); xx=int(w+u*w*.55-l/2)
        P[yy,xx:xx+l]=hx(c1); m[yy,xx:xx+l]=1
        P[yy-1,xx+2:xx+l-2]=hx(c2); m[yy-1,xx+2:xx+l-2]=1
    CL.append((x-w,y-7,P,m,sp))
cloud(60,34,84,"#1F1830","#2B2144",1.6); cloud(118,58,56,"#281F40","#342852",2.3); cloud(22,78,52,"#2E2348","#3C2E58",2.9); cloud(305,52,44,"#281F40","#342852",2.0); cloud(96,92,60,"#3C2E58","#4A3462",3.4); cloud(-40,48,70,"#241C38","#2E2448",2.0)
hy=np.interp(X[0],[0,40,92,140,172,190,201,223,234,252,280,320],[158,156,150,140,130,124,122.5,122.5,124,131,142,150])+.7*np.sin(X[0]*.9)*(np.abs(X[0]-CX)>16)
HILL=Y>hy[None]; HD=Y-hy[None]; HL=np.exp(-((X-CX)/34)**2); HE=edge(HILL,0,1)
GR=[(x,rnd.random()) for x in(rnd.randrange(W) for _ in range(120)) if abs(x-CX)>15]
TREES=[(8,13),(14,10),(20,15),(101,10),(107,13),(112,9),(150,8),(155,10),(262,9),(267,12),(306,12),(313,15),(318,11)]
HOUSES=[(84,9,6,[1]),(116,11,7,[1,1]),(130,9,7,[1]),(142,8,6,[1]),(160,8,6,[0]),(254,9,6,[0]),(271,11,7,[1,0]),(285,9,6,[1]),(297,10,7,[1,1])]
def px(I,x,y,c):
    x,y=math.floor(x),math.floor(y)
    if 0<=x<W and 0<=y<H: I[y,x]=hx(c) if isinstance(c,str) else c
WIN=[]; HOU=np.zeros((H,W,4),np.uint8); HOUD=HOU.copy()     # rumah terang / gelap
for T,lit in((HOU,1),(HOUD,0)):
    def p(x,y,c):
        if 0<=x<W and 0<=y<H: T[y,x]=hx(c)+(255,)
    for x,w,h,L_ in HOUSES:
        b=int(hy[min(W-1,x+w//2)])+2; s=1 if x<CX else -1
        for yy in range(b-h,b+1):
            for a in range(w): p(x+a,yy,"#1E1626" if 0<a<w-1 else "#110C18")
        n=w//2+1
        for i in range(n):
            for a in range(x-1+i,x+w+1-i): p(a,b-h-1-i,"#33243A" if i%2 else "#281C30")
            p((x+w-i) if s>0 else (x-1+i),b-h-1-i,("#96461E" if abs(x-CX)<75 else "#5E3C38") if lit else "#33243A")
        p(x+2,b-h-n,"#281C30"); p(x+2,b-h-n-1,"#281C30")
        for j,a in enumerate(range(2,w-2,4)):
            p(x+a,b-h+2,"#0A0710"); p(x+a+1,b-h+2,"#0A0710"); p(x+a,b-h+3,"#0A0710"); p(x+a+1,b-h+3,"#0A0710")
            if lit and L_[j%len(L_)]: WIN.append((x+a,b-h+2))
def tomb(lit):
    T=np.zeros((H,W,4),np.uint8); g=lambda a,b:a if lit else b
    def rect(x0,y0,x1,y1,c): T[y0:y1+1,x0:x1+1]=hx(c)+(255,)
    def slab(a,y0,y1,c,t): rect(CX-a,y0,CX+a-1,y1,c); rect(CX-a,y0,CX+a-1,y0,t); T[y1,CX-a]=T[y1,CX+a-1]=hx("#1A1420")+(255,)
    slab(17,122,124,g("#3A2A30","#1A1420"),g("#96461E","#322944")); slab(14,119,121,g("#4A3436","#1E1728"),g("#C8632A","#3A2F50"))
    slab(11,110,118,g("#2E2430","#15101E"),g("#96461E","#281F40")); slab(13,107,109,g("#5E3C38","#211A2E"),g("#FF8A3D","#473A60")); slab(8,105,106,g("#6A4038","#281F36"),g("#FFCC66","#544C60"))
    for a in(-10,-7,5,8): rect(CX+a,110,CX+a+1,118,g("#5E3C38","#281F36")); q=CX+a+(0 if a>0 else 1); rect(q,110,q,118,g("#96461E","#322944"))
    for y in range(111,119):
        w=2 if y>112 else 1; rect(CX-w-1,y,CX+w,y,g("#FF8A3D" if y<114 else "#FFCC66","#060409"))
    return T
TL,TD=tomb(1),tomb(0)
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
# ---------- teks
FT=np.array(Image.open(A+"Fonts/Lilin.png").convert("RGBA")); FG={c["code"]:c for c in json.load(open(A+"Fonts/Lilin.json"))["glyphs"]}
def text(I,s,y,al):
    x=(W-sum(FG[ord(c)]["advance"] for c in s))//2; al=round(al*4)/4
    for c in s:
        q=FG[ord(c)]
        for j in range(q["h"]):
            for i in range(q["w"]):
                v=FT[q["y"]+j,q["x"]+i]
                if v[3]>127: I[y+j,x+max(0,q["minX"])+i]=(v[:3]*al+np.array(hx("#060409"))*(1-al)).astype(np.uint8)
        x+=q["advance"]
def hand(t,P,s,cx,cy):               # sama dengan gerak.py (koordinat lama)
    r=P["rl"] if s<0 else P["rr"]; gr=.5*ez(8.0,9.0,t)+.5*ez(9.6,10.4,t); rel=ez(11.2,12.2,t)
    tx,ty=300+s*27,160.5+(1.5 if s>0 else -1.5); rest=(cx-s*6,cy+5); q=r*(1-.35*rel)
    x=rest[0]+(tx-rest[0])*q+1.3*sin(t*1.9+s); y=rest[1]+(ty-rest[1])*q-4*sin(math.pi*min(1,max(0,q)))+1.5*sin(t*1.5+s*1.4)
    B=[[(cx+s*.5,cy),((cx+x)/2+s,(cy+y)/2+1.2),(x,y)]]
    for i,(kx,ky,ex,ey) in enumerate([(-7,-13.5,-19,-15.5),(-9,-7,-21,-7.5),(-9,.8,-20,1.2),(-7,7.5,-16,10)]):
        wv=sin(t*2.7-i*.75+(0 if s<0 else 1.3)); a1=(.05+.08*min(1,max(0,q)))*wv+(1-q)*(.62-.30*i)+.05*sin(t*6.1+i*2)*gr; a2=a1+.20*sin(t*2.7-i*.75-.7+(0 if s<0 else 1.3))+(1-q)*.30+gr*(.16-.10*i)
        ln=(1-.10*gr+.04*wv)*(.86+.14*min(1,max(0,q))); R=lambda x,y,a:(x*cos(a)+y*sin(a),-x*sin(a)+y*cos(a))
        k=R(kx,ky,a1); e=R(ex-kx,ey-ky,a2); pt=lambda v:(x+s*v[0],y+v[1])
        B.append([(x+s*1.5,y),pt((k[0]*.5*ln,k[1]*.55*ln)),pt((k[0]*ln,k[1]*ln)),pt(((k[0]+e[0]*.6)*ln,(k[1]+e[1]*.6-.5)*ln)),pt(((k[0]+e[0])*ln,(k[1]+e[1])*ln))])
    return [[(CX+(a-300)/1.5,b/1.5) for a,b in c] for c in B],(CX+(x-300)/1.5,y/1.5)
rs=random.Random(4); EM=[(rs.random(),rs.uniform(.8,1.4),rs.uniform(-1,1),rs.random()*6.3,rs.random()) for _ in range(95)]
SM=[tuple(random.Random(90+j).random() for _ in range(4)) for j in range(40)]
DU=[tuple(random.Random(300+j).random() for _ in range(4)) for j in range(90)]
def frame(t):
    I=np.zeros((H,W,3),np.uint8); P=pose(t); my,eat,eyes,wind,turn=P["my"]/1.5,P["eat"],P["eyes"],P["wind"],P["turn"]
    dsc=ez(1.4,5.8,t); pull=ez(7.2,8.4,t); gust=e_(-((t-5.5)/.35)**2); pan=-3+6*ez(0,DUR,t); night=dsc*.55+eat*.55
    fs=(1-eat**1.6)*(1-.35*gust); fk=fs*(1+.07*sin(t*9)+.05*sin(t*17.3)); dF=np.hypot(X-CX,(Y-FY)*1.1)
    wav=3*np.sin(X/37+.6)+1.5*np.sin(X/13)
    ramp(I,np.ones((H,W),bool),(Y+wav)/150*5.6+.8+1.1*np.exp(-(dF/95)**2)*(.35+.65*fs)-.54*ss(150,0,X)-night*1.35,SKY,.55)
    for x,y,r,ph,k in ST:
        off=ez(0,1,(ez(1.2,5.6,t)*2.1-math.hypot(x-CX,y*1.3)/220*1.3-k*.35)/.16)
        if off>.5 or sin(t*(2.3+2*k)+ph)>.93: continue
        px(I,x,y,"#BED2F0" if r>.88 else "#9C86CC" if r>.5 else "#544280")
        if r>.965 and off<.15: [px(I,x+a,y+b,"#6C579C") for a,b in((1,0),(-1,0),(0,1),(0,-1))]
    for x,y,C_,m,sp in CL:
        x=int((x+t*sp*1.6+100)%(W+200)-100)
        h,w=m.shape; a,b=max(0,-x),min(w,W-x)
        if a<b: v=m[:,a:b]&(BAY[:h,a:b]+.5>night*.75); I[y:y+h,x+a:x+b][v]=C_[:,a:b][v]
    so=round(-pan*.3); fx=X[0]-so; far=142+6*np.sin(fx/29+1)+3*np.sin(fx/11); m=Y>far[None]; I[m]=hx("#2A1E36" if night<.6 else "#1C1526"); I[edge(m,0,1)]=hx("#543652" if night<.35 else "#3A2842" if night<.8 else "#281F36")
    vis=t>1.25; cx=CX+(P["cx"]-300)/1.5
    if vis:
        U,V=field(t,P); dx0,dy0=int(round(cx-CX)),int(round(my)); BB=np.roll(BAY,(dy0%4,dx0%4),(0,1))        # pola titik ikut badan, jadi tidak berkedip
        for j in range(40):          # asap lepas dari ujung jubah: gumpal kecil naik dan mengecil
            q=t*(.22+.18*SM[j][2])+SM[j][0]; c=q%1; s_=SM[j][1]*2-1; x=cx+s_*74*(.5+.5*P["o"])+math.copysign(1,s_)*c*9+2*sin(c*6+j)-P["lag"]; y=my+134+SM[j][3]*14-c*(14+12*P["drag"]); r=3.4*(1-c)**.7*min(1,c*6)+.2
            if t<1.6 or r<.7: continue
            i0,i1,j0,j1=max(0,int(y-5)),min(H,int(y+6)),max(0,int(x-5)),min(W,int(x+6))
            if i0<i1 and j0<j1: g=np.hypot(X[i0:i1,j0:j1]-x,(Y[i0:i1,j0:j1]-y)*1.15)<r; I[i0:i1,j0:j1][g]=hx("#211A2E" if c<.5 else "#2A2140")
        hw=half(V)+1.1*np.sin(V*.32)*ss(50,90,V)+1.5*np.sign(U-CX)*np.sin(V*.17+1)*ss(60,100,V)
        tat=V-(130+7*np.sin(U*.21)+5*np.sin(U*.47+1)+4*np.sin(U*.093)); body=(np.abs(U-CX)<hw)&(V>12)&(tat<0); u=(U-CX)/np.maximum(hw,1)
        w0=.030*np.sin(V*.11+t*.9)+.018*np.sin(V*.27+2-t*1.6); k=np.zeros((H,W),int)
        for i,f in enumerate(F): k+=(u>f+w0*cos(i*2.1)).astype(int)
        q=np.clip((u-w0-E0[k])/(E1-E0)[k],0,1); q=np.where(U<CX,q,1-q); fold=np.where(q>.80,1.0,np.where(q>.42,.35,np.where(q<.16,-.8,-.15)))
        near=e_(-(my/42)**2)*fk; tilt=1+.12*np.tanh((X-CX)/24)*sin(t*6.3)
        amb=1.75+fold*.75-.9*ss(60,130,V)+.3*ss(60,20,V)+.5*eat*ss(70,40,V); warm=near*tilt/(1+(dF/27)**2.2)*(4.6+fold*2.0)*ss(40,62,V)
        ramp(I,body,amb,CLO,.18,BB); ramp(I,body&(warm>1.0),warm-.35,WRM,.30,BB)
        fr=((U-CX)/23.5)**2+((V-36)/24)**2; fa=((U-CX)/12.5)**2+((V-35)/16.5)**2<1; lip=(((U-CX)/15.5)**2+((V-35.5)/19.5)**2<1)&~fa; z=(U-CX)/23
        ramp(I,(fr<1)&body&~lip&~fa,1.9+.9*(z<-.35)-.9*(z>.45),CLO,.3,BB)
        I[fa]=hx("#060409"); I[lip]=hx("#211A2E"); I[lip&(V<24)]=hx("#473A60")
        if near>.25: I[lip&(V>44)]=hx("#4A2A2C")
        if near>.55: I[lip&(V>50)]=hx("#6A3426")
        I[smp(CREASE,U,V)&body&~fa&~lip]=hx("#15101E")
        for s in(-1,1):
            t_=(U-CX)*s; sl=smp(SL[s],U,V); lw=1.9+.9*np.sin(t_*.52-(V-70)*.20+.5*np.sin(V*.09))-1.0*ss(48,60,t_); ramp(I,sl,np.round(lw*1.3)/1.3-.35*(1-near),CLO,.15,BB)
            wl=near*tilt/(1+(dF/30)**2.4)*(5.6+.8*np.sign(np.sin(t_*.55-(V-70)*.22))); ramp(I,sl&(wl>1.5),wl-.6,WRM,.25,BB)
            I[edge(sl,-s,0)&(V<122)]=hx("#0E0A14"); I[sl&~np.roll(sl,(1,0),(0,1))&(V<90)]=hx("#473A60")
            cu=((t_-29)/5.2)**2+((V-109)/9.5)**2<1; cr=(((t_-29)/6.6)**2+((V-109)/11.2)**2<1)&~cu; I[cr]=hx("#96461E" if near>.5 else "#4A2A2C" if near>.2 else "#322944"); I[cr&(t_>31)]=hx("#4A2A2C" if near>.5 else "#211A2E"); I[cu]=hx("#060409")
        rim=(edge(body,1,0)&(U<CX))|(edge(body,-1,0)&(U>CX))|(edge(body,0,1)&(V<110)); I[rim&(V<118)]=hx("#766896"); I[rim&(V<46)]=hx("#9C86CC"); I[rim&(V>=96)&(V<126)]=hx("#473A60")
        if turn>.3: I[edge(body,1,0)&(U<CX)&(V>50)&(V<122)]=hx("#7A3A2A")
        n=NOISE[(np.floor(V/2).astype(int)+200)%200,(np.floor(U/2).astype(int)+200)%200]; I[body&(n<ss(-9,0,tat)*.5)]=hx("#322944"); fringe=(np.abs(u)<1.04)&(tat>0)&(tat<8)&(V>112)&(n<.45*(1-tat/8)); I[fringe]=hx("#211A2E")
        if eyes>.08:
            ex,ey=fwd(U,V,CX,35.5,cx+P["hx"]/1.5,35+my+P["hy"]/1.5); ex,ey=math.floor(ex+.5),math.floor(ey); gz=-1 if turn>.5 else 0
            for s in(-1,1):
                E=((3,0,"#FFC4AA" if gz==0 or s>0 else "#FF3A2E"),(4,0,"#FFC4AA" if gz else "#FF3A2E"),(5,0,"#FF3A2E"),(6,0,"#C02A28")) if eyes<.55 else ((3,1,"#FF3A2E"),(4,1,"#FFC4AA"),(5,0,"#FF3A2E"),(6,0,"#FF3A2E"),(7,-1,"#C02A28"),(4,2,"#C02A28"),(5,1,"#FF3A2E"),(6,1,"#C02A28"),(3,0,"#7A1E22"),(4,0,"#FF3A2E"),(5,-1,"#7A1E22"))
                for a,b,c in E: px(I,ex+gz+s*a-(s<0),ey+b,c)
    # bukit
    ramp(I,HILL,np.clip(3.6*fk*HL*(1-HD/15),0,4),["#110C18","#21141E","#3A1F22","#5E3024","#96461E"],.5)
    lit=HL*fs; I[HE]=hx("#2A1E36"); I[HE&(lit>.12)]=hx("#6A3426"); I[HE&(lit>.45)]=hx("#FF8A3D")
    for x,r in GR: g=abs(x-CX); px(I,x+(1 if wind*sin(t*4+x*.15)>.45 else 0),hy[x]-1,"#1C1424" if g>=48 or fs<.35 else "#96461E" if g<30 else "#4A2A2C")
    for n_,(x,h) in enumerate(TREES):
        b=int(hy[min(W-1,x)])+1; bend=wind*(1 if x<CX else -1)*(-.9 if t<6.8 else 1)*(1.0+.8*sin(t*4.4+x*.3))
        for i in range(h):
            wd=int((i%4)*.5+i*.28); o=math.floor(bend*((h-i)/h)**1.4+.5)
            for a in range(-wd,wd+1): px(I,x+a+o,b-h+i,"#110C18" if a<=0 or x>CX else "#241A2E")
    blend(I,HOUD,HOU,1-eat**1.6)
    for r,i in enumerate(sorted(range(len(WIN)),key=lambda i:abs(WIN[i][0]-CX))):
        x,y=WIN[i]; t0=7.7+r*.24
        if t<t0 and not(t>t0-.4 and sin(t*55+i)>.1):
            for dx in(0,1): px(I,x+dx,y,"#FFCC66"); px(I,x+dx,y+1,"#FF8A3D"); px(I,x+dx,y+3,"#4A2A2C")
        elif t0<=t<t0+.55:           # sisa cahaya terlepas naik dan tersedot
            e=(t-t0)/.55; px(I,x+(CX-x)*e*.22,y-e*16,"#FFCC66" if e<.4 else "#FF8A3D" if e<.75 else "#96461E"); px(I,x,y+1,"#96461E" if e<.3 else "#0A0710")
    blend(I,TD,TL,(1-eat**1.6)*1.1)
    mx,my_=cx+P["hx"]/1.5*.8,56+my+P["hy"]/1.5
    # api tiga nada, tertarik ke atas
    if fk>.03:
        h=(11+10*pull*(1-.4*eat)+1.6*sin(t*8.3))*fs**.6; uu=(105.2-Y)/max(h,1); uc=np.clip(uu,0,1.1); lean=5.5*gust*sin(t*9)+1.1*sin(t*3.1)
        wob=lean*uc**1.6+(1.3*np.sin(Y*.6+t*9.5)+.7*np.sin(Y*1.2+t*15))*uc; wd=4.3*fs**.45*(1-.2*pull)*np.sqrt(np.clip(uu*3.2+.3,0,1))*np.clip(1-uu,0,1)**.7; q=np.abs(X-CX-wob); ok=uu>-.02
        I[(q<wd)&ok]=hx("#FF8A3D"); I[(q<wd*.62)&ok&(uu<.72)]=hx("#FFCC66"); I[(q<wd*.34)&ok&(uu<.42)]=hx("#FFF0C8")
        if h>5:                       # lidah api lepas
            c=(t*1.9)%1; px(I,CX+lean*.6+2*sin(t*5),105-h-c*5,"#FF8A3D" if c<.6 else "#96461E")
    if vis:
        for s in(-1,1):
            ux,uy=fwd(U,V,CX+s*29,109,cx+s*29*(.56+.44*P["o"]),109+my); B,(hx_,hy_)=hand(t,P,s,300+(ux-CX)*1.5,uy*1.5)
            warmth=near/(1+(math.hypot(hx_-CX,hy_-FY)/24)**2)
            for x,y in curve(B[0],14):
                for dy,c in((-1,"#D6CCB6"),(0,"#988C78"),(1,"#5C5248")): px(I,x,y+dy,c)
            for dx in(-1,0,1):
                for dy in(-1,0,1): px(I,hx_+dx,hy_+dy,"#D6CCB6" if dy<1 else "#988C78")
            for c in B[1:]:
                c=curve(c,12); n=len(c)
                for x,y in c: px(I,x,y+1,"#4A2A2C" if warmth>.3 else "#15101E")
                for x,y in c[:int(n*.6*ez(.2,.8,P["rl"] if s<0 else P["rr"]))]: px(I,x,y-1,"#988C78")
                for i,(x,y) in enumerate(c): px(I,x,y,"#D6CCB6" if i<n*.5 or warmth<.18 else "#FFCC66" if i<n*.8 and warmth>.3 else "#FF8A3D" if warmth>.3 else "#988C78")
    if t>7.0:
        for p0,sp,sx,ph,k in EM:
            q=(t-7.1)*.70*sp+p0
            if q<1: continue
            c=q%1
            if 7.1+(q-c-p0)/(.70*sp)>10.1: continue
            for j in((2,1,0) if k>.45 else (0,)):
                d=max(0,c-j*.022); e=d**1.5; w=(10*(1-e)**1.2*min(1,.35+d*4)+.8)*(.5+.5*abs(sx)); an=d*9+ph+t*1.1
                x=CX+(mx-CX)*e+sin(an)*w; y=100+(my_-100)*e+cos(an)*w*.16
                px(I,x,y,("#FFF0C8" if e<.12 else "#FFCC66" if e<.42 else "#FF8A3D" if e<.75 else "#C8402A") if j==0 else "#96461E" if j==1 else "#6A3426")
    if 5.2<t<7.2:                     # debu terlempar saat mendarat
        for a,b,c,d in DU:
            q=(t-5.3-.25*c)/(.7+.7*d)
            if 0<q<1:
                s=1 if a>.5 else -1; x=CX+s*(16+abs(a-.5)*90+46*(1-(1-q)**2)*(.4+b)); xi=int(min(W-1,max(0,x))); y=hy[xi]-1-sin(q*math.pi)*(3+9*c); r=2 if q<.5 and d>.5 else 1
                for i in range(r):
                    for j in range(r): px(I,x+i,y+j,"#6A4058" if q<.35 else "#4A3462" if q<.7 else "#322944")
    # ---------- depan
    fo_=round(-pan*1.3); fxx=X[0]-fo_; fy=np.interp(fxx,[-20,30,74,96,124,170,320],[151,150,151,153,160,170,190])+.6*np.sin(fxx*1.1); fo=Y>fy[None]
    la=(1+.08*sin(t*9)+.05*sin(t*17.3))*(1-.35*gust); bk=ez(5.2,5.9,t); ste=ez(11.9,12.9,t); rais=ez(11.9,12.8,t)+spr(t,12.7,.15); hide=ez(6.0,7.3,t)
    gx=46+fo_+round(-3*bk+8*ste); stp=round(abs(sin(t*7))*1.4*sin(math.pi*ste)+abs(sin(t*9))*1.2*sin(math.pi*bk)); gy=93-stp
    ri=round(6*rais); ta=-.06*bk*(1-ste)+.02*sin(t*1.6); tx=round(ta*30); lsw=sin(t*2.5)*(.5+wind*.7)+2.4*gust*sin(t*9)*-1+3*spr(t,12.0,.5,5,1.2); LX,LY=gx+52+tx+round(lsw),gy+29-ri
    lx=la*(1+.45*rais); dl=np.hypot(X-LX,Y-fy[None]); fe=edge(fo,0,1)
    I[fo]=hx("#0B0810"); ramp(I,fo&(dl<44),2.6*lx*np.exp(-(dl/(17+5*rais))**2)-HD*0-(Y-fy[None])*.22,["#0B0810","#21141E","#3A1F22","#5E3024"],.5)
    I[fe]=hx("#21182C"); I[fe&(dl<30*lx)]=hx("#6A3426"); I[fe&(dl<14*lx)]=hx("#C8632A")
    mx0=28+fo_+round(13*hide-4*bk*(1-hide)); hop=round(abs(sin(t*9))*1.5*sin(math.pi*hide))
    a,pd=warp(MG,t,min(wind,1.3),2.1,-.10*bk*(1-hide)+.06*hide,15,sin(t*2.3+1),8); put(I,a,mx0-pd,137-hop,.62,LX,LY,lx,1)
    a,pd=warp(GB,t,min(wind,1.4),0,-.05*bk*(1-ste)+.05*ste,59,sin(t*1.9),36); put(I,a,gx-pd,gy,.52,LX,LY,lx,4,43)
    put(I,GS,gx+tx,gy-ri,.52,LX,LY,lx,4)
    if ri>0:                          # lengan ikut terangkat
        for i in range(8): 
            for d in range(4): px(I,gx+42+i,gy+45+d-round(ri*i/8),("#544280","#342852","#342852","#1A1420")[d])
    put(I,GL,gx+tx+round(lsw),gy-ri,.7,LX,LY,lx,99)
    K={"o":"#FF8A3D","y":"#FFCC66","w":"#FFF0C8"}
    for b,row in enumerate(("yyy","yww","www","oyo")):
        for a_,c in enumerate(row): px(I,LX-1+a_,LY-1+b,K[c])
    gl=np.hypot(X-.5-LX,Y-.5-LY); r=12*lx; m=((gl<r)&(gl>6)&(BAY>.30)&~fo); I[m]=np.minimum(255,I[m].astype(int)+(46,22,8)); m=(gl<6.5)&(gl>4.2)&(BAY>0); I[m]=np.minimum(255,I[m].astype(int)+(70,34,12))
    # kamera: bergetar saat mendarat
    sk=2.4*e_(-max(0,t-5.35)*4.5)*(t>5.35); sx_,sy_=round(sk*sin(t*41)*.6),round(sk*sin(t*53))
    if sx_ or sy_: I=I[np.clip(np.arange(H)+sy_,0,H-1)][:,np.clip(np.arange(W)+sx_,0,W-1)]
    I=I.copy(); I[:8]=hx("#060409"); I[162:]=hx("#060409")
    for a,b,s in[(1.0,4.9,"Malam itu, sesuatu turun dari langit."),(7.4,11.6,"Ia lapar, dan ia memakan cahaya.")]:
        al=min(ez(a,a+.5,t),1-ez(b-.4,b,t))
        if al>.12: text(I,s,166,al)
    fade=round(min(ez(0,.8,t),1-ez(DUR-.7,DUR-.05,t))*8)/8
    if fade<1: I=(I*fade).astype(np.uint8)
    return Image.fromarray(I)
def job(i): frame(i/FPS).save(f"{sys.argv[2]}/p{i:04d}.png"); return i
if __name__=="__main__":
    if sys.argv[1]=="still":
        ts=[float(x) for x in sys.argv[2:]]; Z=Image.new("RGB",(1920,540*((len(ts)+1)//2)))
        for i,x in enumerate(ts): Z.paste(frame(x).resize((960,540),0),(i%2*960,i//2*540))
        Z.save("ps.png")
    else:
        from multiprocessing import Pool
        os.makedirs(sys.argv[2],exist_ok=True)
        with Pool(7) as p: print(len(p.map(job,range(int(DUR*FPS)),chunksize=8)))
