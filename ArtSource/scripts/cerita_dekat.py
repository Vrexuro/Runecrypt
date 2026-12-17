"""Pengambilan dekat untuk adegan 5 dan 6: tudung murid, lentera sang guru, dan bara di dalamnya."""
from cerita_interior import *
KU=["#0E0A14","#151020","#211A36","#2E2448","#42346A","#584690","#7A66B0"]; KH=["#120C16","#211726","#3A2436","#5A3040","#8A4838","#C8703A","#FF9A4A"]
HXC,LXC,LYC=104,214,86
hw=lambda y:np.interp(y,[20,24,30,40,54,70,88,104,116,126,140,165],[2,12,21,31,38,42,44,45,52,66,78,88])
BL=bata(X,Y,24,50); SK=("#5E3C38","#9C664C","#D29A72")
def poli(p,n=10): return mask4_(lambda d:d.polygon([(a*4,b*4) for a,b in curve(p,n)],fill=1))
def mask4_(f):
    im=Image.new("1",(W*4,H*4)); f(ImageDraw.Draw(im)); return np.asarray(im.resize((W,H),Image.BOX if 0 else Image.NEAREST))
def nyala(I,x,y,h,lx,ly,t,k=1.):                    # bara: lidah api yang condong ke (lx,ly)
    P=[(0,0),(lx*.30,-h*.45+ly*.15),(lx*.72,-h*.80+ly*.6),(lx*1.15,-h+ly*1.2)]; c=curve(P,14); n=len(c)
    for col,s in(("#C8632A",1.25),("#FF8A3D",1.),("#FFCC66",.66),("#FFF0C8",.34)):
        for i,(a,b) in enumerate(c):
            u=i/n; r=h*.36*s*math.sqrt(min(1,u*2.2+.55))*(1-u)**.75
            if col!="#C8632A" and u>(.92 if s>.9 else .7 if s>.5 else .42): continue
            cx,cy=x+a+sin(t*10+u*6)*u*1.3,y+b; q=np.hypot(X-cx,Y-cy)<r; I[q]=hx(col)
def lenteraB(I,x,y,k,t,bara=1.,lx=0.,ly=0.):        # x,y = tengah kaca
    d=np.abs(np.hypot((X-x)*1.1,Y-(y-25))-6); I[d<1.3]=hx("#6A6478"); I[(d<.7)&(X<x)]=hx("#8A8098")
    u,v=X-x,Y-y; kaca=(np.abs(u)<np.interp(v,[-15,-8,8,14],[8,12,12,9]))&(v>-15)&(v<14)
    lv=3.4*k*np.exp(-np.hypot(u-2,v-5)/13); ramp(I,kaca,lv+.4,["#14101E","#3A1F22","#6A3426","#B45A26","#FF9A3D"],.6)
    if bara>.05: nyala(I,x,y+9,13*bara,lx,ly,t)
    def kotak(x0,y0,x1,y1,c): I[max(0,int(y+y0)):int(y+y1)+1,max(0,int(x+x0)):int(x+x1)+1]=hx(c)
    for a in(-13,12): 
        for yy in range(-14,14): w=np.interp(yy,[-14,-8,8,13],[8,12,12,9]); px(I,x+(w if a>0 else -w-1),y+yy,"#8A8098" if a<0 and k<.3 else "#C8632A" if k>.4 else "#4A4452"); px(I,x+(w+1 if a>0 else -w-2),y+yy,"#1A1420")
    for yy in range(-14,14): px(I,x-5+abs(yy)*.12,y+yy,"#4A4452" if abs(yy)>9 else "#322E3A")
    for w,y0,y1,c in((5,-23,-21,"#6A6478"),(9,-20,-18,"#4A4452"),(13,-17,-15,"#322E3A"),(13,14,16,"#4A4452"),(10,17,19,"#322E3A")): kotak(-w,y0,w-1,y1,c); kotak(-w,y0,w-1,y0,"#8A8098" if y0<0 else "#C8632A" if k>.4 else "#6A6478")
TELAPAK=[(0,0),(6,3),(14,5),(23,4),(31,-1),(33,-5),(29,-5),(22,-1),(14,-1),(7,-5),(1,-6),(0,0)]
def tangan(I,x,y,L):                                # lengan baju dan telapak menadah, datang dari kiri bawah
    b=poli([(x-50,H+8),(x-34,y+26),(x-16,y+6),(x-4,y-7),(x+6,y-4),(x+9,y+7),(x+2,y+20),(x-8,y+36),(x-16,H+8),(x-50,H+8)]); u=((X-x)+(Y-y)*.6)/26
    ramp(I,b,np.clip(2.0+1.2*np.sin(u*5)+1.9*L*ss(-1.2,.6,u),0,6),KU,.35); I[edge(b,0,1)]=hx("#C8632A" if L>.5 else "#584690"); mn=b&(np.hypot(X-x-6,Y-y-1)<7); I[mn]=hx("#0E0A14")
    p=poli([(x+a+3,y+c) for a,c in TELAPAK]); I[p]=hx(SK[1]); I[edge(p,0,1)]=hx("#FFCC66" if L>.55 else SK[2]); I[edge(p,0,-1)]=hx(SK[0])
    for a,c in((14,2),(22,2)): px(I,x+a+3,y+c,SK[0]); px(I,x+a+4,y+c+1,SK[0])
def dekat(t,ambil=0.,padam=0.):
    """t menerus dari adegan 5 ke 6. ambil: 0 bara di lentera, 1 bara di telapak."""
    I=np.zeros((H,W,3),np.uint8); gn=1+.05*sin(t*9)+.035*sin(t*17); ay=2.5*sin(t*1.5); ly=LYC+ay
    tx,ty=178,112+1.5*sin(t*1.7); q=ambil; bx=LXC+(tx-LXC)*ez(.35,1,q); by=ly+6+(ty-ly-6)*ez(.35,1,q)-30*sin(math.pi*ez(.1,1,q))
    k=(1+.35*ez(.8,1,q))*gn*(1-padam); L=sorot(bx,by,64,1.0*k,2.2); sinari(I,np.ones((H,W),bool),BL*.8,L*.62,np.full((H,W),.15)+.20*np.exp(-X/70))
    nap=sin(t*1.8)*.9; yh=Y-nap; w_=hw(yh); u=(X-HXC)/np.maximum(w_,1); bd=(np.abs(u)<1)&(yh>20)
    tudung=yh<112; lip=((X-HXC-7)/34)**2+((yh-76)/33)**2<1; muka=((X-HXC-8)/28)**2+((yh-77)/27.5)**2<1
    lipit=np.where(tudung,.55*np.sin(np.hypot((X-HXC-7)*1.0,(yh-76)*.95)*.36+.6*np.sin(yh*.05)),.8*np.sin(u*9+np.sin(yh*.06)*1.4+(yh-112)*.02))
    hadap=np.clip(.35+.75*u,0,1.1)*np.clip(1.5-np.hypot(X-bx,Y-by)/135,0,1); lev=1.55+lipit+.5*ss(60,24,yh)-.7*ss(105,125,yh)*(yh<128)
    ramp(I,bd,np.clip(lev,0,6),KU,.4); hl=hadap*k*4.6+lipit*.9*hadap; ramp(I,bd&(hl>1.5),np.clip(hl+.3,0,6),KH,.4)
    g_=lip&~muka; ramp(I,g_,np.clip(1.2+3.6*hadap*k*(X>HXC)+.6*ss(60,40,yh),0,6),KU,.3); hg=hadap*k*4.2*(1-.35*(np.hypot(X-HXC-7,yh-76)<30)); ramp(I,g_&(hg>1.6),np.clip(hg,0,6),KH,.3); I[edge(lip,0,1)&(yh<60)]=hx("#584690"); I[edge(lip,-1,0)&bd&(X>HXC+20)]=hx("#FF9A4A" if k>.5 else "#584690")
    I[muka]=hx("#060409");
    I[edge(bd,-1,0)]=hx("#FF9A4A" if k>.45 else "#584690"); I[edge(bd,1,0)]=hx("#42346A"); I[edge(bd,0,1)&tudung]=hx("#7A66B0")
    m=(np.abs(yh-113-5*(1-u**2))<1.2)&bd; I[m]=hx("#0E0A14")
    kd=1 if abs((t%2.9)-1.6)>.07 else .15; buka=(.62+.38*ez(.7,1,q))*kd; gz=2*(1-ez(.55,.9,q))-1
    for s in(-1,1):                                  # mata kuning murid, bentuk sama dengan sprite
        ex,ey=HXC+9+s*11+gz*1.5,77+nap+(1.5*ez(.5,1,q)); hh=5.5*buka; e=(np.abs(X-ex)<4)&(np.abs(Y-ey)<hh); I[e]=hx("#FFCC66"); I[e&(X>ex+.5)&(Y<ey)]=hx("#FFF0C8"); I[e&(Y>ey+hh*.45)]=hx("#FF8A3D")
        if buka>.5: a=(np.hypot(X-ex,Y-ey)<9)&~e&muka&(BAY>.22); I[a]=hx("#3A2430")
    lenteraB(I,LXC,ly,(1-ez(.1,.5,q))*gn*.9+.12,t,1-ez(.05,.25,q),9*(1-ez(0,.12,q)),7*(1-ez(0,.12,q)))
    if q<.1:                                         # percikan ikut condong ke arah makam
        for j in range(7): c=(t*.7+j/7)%1; px(I,LXC+8+c*46,ly+6+c*c*34+3*sin(j*2+c*5),"#FFCC66" if c<.35 else "#FF8A3D" if c<.7 else "#96461E")
    if q>0:
        n=ez(0,.4,q); tangan(I,158-60*(1-n),ty+10+50*(1-n),ez(.4,1,q))
        if q>.05: nyala(I,bx,by+5,(10+5*ez(.7,1,q)),-3*sin(math.pi*q)+1.5*sin(t*2),0,t); halo(I,bx,by-3,26+6*q,.9)
    else: halo(I,LXC+2,ly+2,22,.8)
    return I
