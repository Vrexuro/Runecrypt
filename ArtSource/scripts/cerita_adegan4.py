"""Adegan 4 (guru pergi): sang guru menyuruh murid tinggal, lalu menuruni tangga sampai cahaya lenteranya hilang."""
from cerita_tangga import *
from cerita_samping import guru, murid_
DUR=9.0
SOUNDS=[(0,"Music/crypt_strings.ogg",.7,9,1.5,2.5),(7.0,"sfx_snuff_hiss.wav",.5),(7.2,"sfx_heartbeat.wav",.6)]
GD=spr_("Bosses/guru_free_0"); MD=spr_("Prototype/mage_0"); MD[4:11,12:]=np.where(MD[4:11,12:,:1]>150,0,MD[4:11,12:])
xx,yy=np.meshgrid(np.arange(64),np.arange(64)); TG=GD.copy()                     # telapak terangkat: api kecil di tangannya dilepas
TG[(xx>=44)&(yy<42)&(GD[...,0]>200)&(yy>30)&(xx>46)]=0
KAKI=int(np.where(GD[...,3].any(1))[0].max())+1; ML=int(np.where(MD[...,3].any(1))[0].max())+1
TB=TG.copy(); TB[(xx>=43)&(yy>=32)&(yy<=46)]=0
TURN=[(2.95,16),(3.08,34),(3.22,64),(3.36,78),(3.5,90)]   # berbalik: pose kunci (detik, sudut hadap)
JL=3.85                                             # mulai melangkah, setelah berdiri menghadap tangga sesaat
def sudut(t): return max([p for a,p in TURN if t>=a],default=0)
def lentera(I,x,y,k,t,miring=0.):                   # lentera pada tongkat
    if k<=.02: return
    K={"o":"#FF8A3D","y":"#FFCC66","w":"#FFF0C8"}
    for b,row in enumerate(("yyy","yww","www","oyo")):
        for a_,c in enumerate(row): px(I,x-1+a_,y-1+b,K[c] if k>.5 else "#FF8A3D" if c!="o" else "#96461E")
def murid(I,x,y,t,L,sisi=1,duduk=0):
    a=MD[(np.arange(13)/13*16).astype(int)] if duduk else MD
    h=int(np.where(a[...,3].any(1))[0].max())+1; tempel(I,a,x,y-h,.40+.55*min(1,L),"#C8632A" if L>.3 else "#544A78",sisi,1)
def cahaya(LX,LY,k,t,r=40): return sorot(LX,LY,r*(.55+.45*k),1.25*k*(1+.05*sin(t*9)+.04*sin(t*17)),2.3)
def jalan(t):                                       # kaki guru: tunggu, berputar, turun tangga
    q=max(0,t-JL); return 118+42*(q-.25*(1-e_(-q/.25)))
def tinggi(x):                                      # telapak mengikuti anak tangga dengan ayunan halus
    if x<X0: return LT0
    u=(x-X0)/UX; i=math.floor(u); f=u-i; return LT0+UY*(i+ez(.15,.75,f))
def frame(t):
    I=np.zeros((H,W,3),np.uint8); gx=jalan(t); fy=tinggi(gx); phi=sudut(t); lk=ez(JL,JL+.35,t); fs=(gx-118)/32*2*math.pi; ang=ez(.7,1.15,t)*(1-ez(2.4,2.8,t))
    bob=abs(sin(fs/2))*1.2*lk
    if phi: GA,(lx_,ly_)=guru(phi,fs,lk,1.5*ez(3.1,3.5,t)); HX,HY=round(gx-32)+lx_,round(fy-59-bob)+ly_
    else: HX,HY=gx-22,fy-KAKI+29
    LX,LY=gx-22+42*ez(2.95,3.5,t),HY                 # sinarnya bergeser halus walau pose berganti per langkah
    k=1-ez(5.4,7.3,t); L=cahaya(LX,LY,k,t); malam=1.1
    latar(I,t,L,malam); debu(I,t,LX,LY,52,k)
    # murid: melangkah ingin ikut, lalu berhenti
    mj=62+6*ez(.2,.9,t)-3*ez(1.1,1.5,t)+14*ez(4.3,5.2,t); hop=abs(sin(t*8))*1.5*(1 if .2<t<.9 or 4.3<t<5.2 else 0); dM=math.hypot(LX-mj-8,LY-104)
    gerak=hop>0 or .2<t<.9 or 4.3<t<5.2; tempel(I,murid_(90,(mj/10)%1) if gerak else murid_(45),mj,LT0-ML-round(hop),.42+.5*k/(1+(dM/46)**2),"#C8632A" if k/(1+(dM/46)**2)>.25 else "#544A78",1 if dM and k/(1+(dM/46)**2)>.25 else -1,1)
    # guru
    if gx<W+30:
        br=1 if sin(t*1.9)>.35 and t<3 else 0
        if not phi:
            a=(TB if ang>.02 else TG).copy()
            if br: a[21:36]=a[20:35].copy()
            x0,y0=round(gx-32),round(fy-KAKI); tempel(I,a,x0,y0,.92)
            if ang>.02:                             # lengan bebas terangkat, telapak terbuka: "tunggu di sini"
                n=round(8*ang)
                for q in range(n+7):
                    u=q/(n+6); ax,ay=x0+40+round(7*u),y0+46-round((n+5)*u)
                    m_=8-round(2*u)
                    for d in range(m_): px(I,ax+d,ay,"#6C579C" if d==0 else "#1A1420" if d==m_-1 else "#342852" if d>m_-4 else "#544280")
                hx0,hy0=x0+48,y0+39-n
                for yy_,row in enumerate((" s s ","sssss","ssssd"," ssd ")):
                    for xx_,c in enumerate(row):
                        if c!=" ": px(I,hx0+xx_,hy0-3+yy_,"#D29A72" if c=="s" else "#9C664C")
        else:
            tempel(I,GA,round(gx-32),round(fy-59-bob),.10+.82*k**.6,"#C8632A" if k>.25 else None,1,1)
    if k>.02 and LX<W+8:
        lentera(I,round(HX),round(HY),k,t); halo(I,HX,HY,15*k+2,k)
    return selesai(I,ez(0,.6,t),1-ez(DUR-.5,DUR-.05,t))
