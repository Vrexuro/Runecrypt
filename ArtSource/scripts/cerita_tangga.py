"""Latar adegan 4-6: ambang makam dilihat dari samping. Gerbang di kiri (langit malam), tangga turun ke kanan."""
from cerita_interior import *
LT0,UX,UY,X0=112,16,8,150                          # lantai atas, lebar dan tinggi anak tangga, awal tangga
def lantai(x): return LT0 if x<X0 else LT0+UY*(int((x-X0)//UX)+1)
TN=np.array([lantai(x) for x in range(W)],float)
LGT=np.where(X[0]<X0,38,38+(X[0]-X0)*.36)+1.5*np.round(1.5*np.sin(X[0]/13))
PADAT=Y>TN[None]; ATAP=Y<LGT[None]; GB_=((X-26)/21)**2+((Y-60)/24)**2
GERB=((GB_<1)|((np.abs(X-26)<21)&(Y>60)))&~PADAT; BING=((((X-26)/27)**2+((Y-60)/31)**2<1)|((np.abs(X-26)<27)&(Y>60)))&~GERB&~PADAT
DD=bata(X,Y,10,21); DP=bata(X+5,Y+3,UY,24)*.8; DA=batu(X,Y)
g=np.arctan2(Y-60,X-26); DB=np.where(Y<60,.75-.5*(np.abs((g*4.2)%1-.5)>.42),.7-.5*((Y%9)<1))
for x in(88,232):                                   # tiang dinding
    s=np.s_[:,x:x+13]; u=np.arange(13); DD[s]=(.40+.36*np.sin(u/12*math.pi)-.2*(u%4==0))[None]; DD[40:44,x-2:x+15]=.8
    DD[int(TN[x])-5:int(TN[x]),x-2:x+15]=.75
TEPI=edge(PADAT,0,1)|(edge(PADAT,1,0)&(X>X0)); TEBAL=PADAT&(Y<TN[None]+3)
BIN4=[(8,66),(15,52),(23,74),(33,47),(40,63),(30,88),(12,92),(41,84)]
def latar(I,t,L,malam=1.):
    """L = peta cahaya hangat. malam = kuat sinar bulan dari gerbang."""
    Nb=malam*(.10+.62*np.exp(-np.clip(X-34,0,None)/58)*np.clip(1.15-np.abs(Y-92)/95,.2,1)); D=~PADAT&~ATAP&~GERB
    sinari(I,D,DD*.9,L,Nb*.8); sinari(I,PADAT,DP*.75,L*.42,Nb*.42); sinari(I,ATAP,DA,L*.6,Nb*.55); sinari(I,BING,DB,L*1.1,Nb*1.15)
    sinari(I,TEBAL,np.full((H,W),.62),L*.8,Nb*.8); sinari(I,TEPI,np.full((H,W),1.),L*1.35,Nb*1.25)
    ramp(I,GERB,(Y-35)/80*3.4*malam+.3,["#08060E","#15101E","#1F1830","#281F40","#342852"],.6)
    for i,(x,y) in enumerate(BIN4):
        if sin(t*2.2+i*2)<.85 and malam>.4: px(I,x,y,"#9C86CC" if i%3 else "#BED2F0")
    b=GERB&(Y>100+3*np.sin(X/6)); I[b]=hx("#0E0B15")
    ber=(np.abs(X-26-(Y-TN[None])*1.3)<19)&PADAT&(Y<TN[None]+3); ramp(I,ber,np.full((H,W),3.6*malam)+0*Y,NR,.5) if malam>.3 else None
rp=random.Random(5); DB4=[tuple(rp.random() for _ in range(4)) for _ in range(26)]
def debu(I,t,LX,LY,r,k,c="#8A4A2C"):                # butir debu yang terlihat hanya dalam cahaya
    for a,b,v,ph in DB4:
        x=(a*W+t*(3+4*v)+6*sin(t*.7+ph*6))%W; y=30+b*100+5*sin(t*.9+ph*9); d=math.hypot(x-LX,y-LY)
        if d<r*k and not PADAT[int(min(H-1,y)),int(x)%W]: px(I,x,y,c if d>r*k*.5 else "#FFCC66")
