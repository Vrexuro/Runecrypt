"""Alat gambar bagian dalam makam untuk cerita pembuka: batu bata, cahaya bertingkat, dan asap pemakan cahaya."""
from cerita_dasar import *
WR=["#0B0810","#150E17","#21141E","#3A1F22","#5E3024","#8A4A2C","#C8632A"]   # terkena api
NR=["#0B0810","#0E0B15","#14101E","#1D182C","#2A2340","#3B3258","#544A78"]   # terkena cahaya malam
BONE=("#D6CCB6","#988C78")
def spr_(p): return np.array(Image.open(A+p+".png").convert("RGBA"))
def acak(a,b): return NOISE[(a.astype(int)*7+13)%200,(b.astype(int)*13+a.astype(int)*31)%200]
def bata(Xw,Yw,rh=9,bw=19):                    # tinggi permukaan bata 0..1; siar gelap, tepi atas terang
    r=np.floor(Yw/rh); xo=Xw+(r%2)*bw/2+np.floor(acak(r,r*0)*7); b=np.floor(xo/bw); u=xo-b*bw; v=Yw-r*rh; h=acak(r,b)
    m=.50+(h-.5)*.36; m=np.where(v<2,m+.18,m); m=np.where(v>=rh-1,m-.12,m); m=np.where((v<1)|(u<1),.08,m)
    return np.where((acak(np.floor(Yw),np.floor(Xw))>.965)&(m>.2),m-.2,m)
def batu(Xw,Yw):                               # batuan alam, gumpal besar
    n=lambda s:np.sin(Xw/s+1.3*np.sin(Yw/s*1.1))+np.sin(Yw/s*1.3+np.sin(Xw/s*.7)*1.7)
    return np.clip(.30+.09*n(9.)+.06*n(4.1),0,1)
def sinari(I,mask,m,hangat,malam=None,B=BAY,dith=.55):   # warna bertingkat dari permukaan x cahaya; yang lebih terang menang
    lw=hangat*(.30+m)*6.2; ramp(I,mask,np.clip(lw,0,6),WR,dith,B)
    if malam is not None:
        lb=malam*(.30+m)*6.2; k=mask&(lb>lw); ramp(I,k,np.clip(lb,0,6),NR,dith,B)
def sorot(x,y,r,k=1.,p=2.0): return k/(1+(np.hypot(X-x,Y-y)/r)**p)
def halo(I,x,y,r,k,c=(46,22,8)):               # cincin pendar dua tahap di sekitar api
    d=np.hypot(X-.5-x,Y-.5-y); a=(d<r)&(d>r*.55)&(BAY>.5-k*.45); I[a]=np.minimum(255,I[a].astype(int)+c); a=(d<=r*.55)&(BAY>.1-k*.5); I[a]=np.minimum(255,I[a].astype(int)+tuple(int(v*1.5) for v in c))
def api(I,x,y,h,t,ph=0.):                      # lidah api kecil, tiga nada
    if h<.8: return
    for yy in range(int(h)+1):
        u=yy/h; w=(h*.30)*math.sqrt(min(1,u*3+.35))*(1-u)**.8; o=1.2*u*sin(t*9+ph+yy*.5)
        for xx in range(-4,5):
            q=abs(xx-o)
            if q<=w: px(I,x+xx,y-yy,"#FFF0C8" if q<w*.4 and u<.4 else "#FFCC66" if q<w*.75 and u<.75 else "#FF8A3D")
def tempel(I,a,x0,y0,terang=1.,tepi=None,sisi=1,k=0.):   # sprite gim diterangi; tepi = warna rim di sisi sumber cahaya
    h,w=a.shape[:2]; vis=a[...,3]>0; yy,xx=np.mgrid[0:h,0:w]; gx,gy=xx+int(x0),yy+int(y0); ok=vis&(gx>=0)&(gx<W)&(gy>=0)&(gy<H)
    c=np.clip(a[...,:3]*(round(terang*8)/8)*np.array([1.05,.97,1.0]),0,255).astype(np.uint8)
    if tepi and k>.1: r=vis&~np.roll(vis,-sisi,1); c[r]=hx(tepi)
    I[gy[ok],gx[ok]]=c[ok]
def asap(I,P,rapat=1.):             # gumpalan menyatu: inti hitam, tepi lembayung, garis rim
    f=np.zeros((H,W),np.float32)
    for x,y,r in P:
        if r<.6: continue
        i0,i1,j0,j1=max(0,int(y-r*1.1)),min(H,int(y+r*1.1)+1),max(0,int(x-r*1.1)),min(W,int(x+r*1.1)+1)
        if i0<i1 and j0<j1: q=np.clip(1-((X[i0:i1,j0:j1]-x)**2+(Y[i0:i1,j0:j1]-y)**2)/(r*r*1.1),0,1); f[i0:i1,j0:j1]+=q*q*rapat
    b=f>.16
    if not b.any(): return b
    gy=f-np.roll(f,-3,0); I[b]=hx("#0B0810"); m=b&(f<.95); I[m]=hx("#15101E"); m=b&(f<.42)&(gy<.10); I[m]=hx("#211A2E"); m=b&(f<.50)&(gy<-.10); I[m]=hx("#322944")
    e=edge(b,0,1)|edge(b,1,0); I[e]=hx("#473A60"); I[edge(b,0,1)&edge(b,1,0)]=hx("#766896"); return b
def mata(I,x,y,k,d=3):                         # mata merah yang sama dengan Sang Pemadam
    if k<.15: return
    for s in(-1,1):
        for a,b,c in(((3,0,"#FF3A2E"),(4,0,"#C02A28")) if k<.6 else ((d,0,"#FFC4AA"),(d+1,0,"#FF3A2E"),(d+2,-1,"#FF3A2E"),(d,1,"#C02A28"),(d+1,1,"#C02A28"))): px(I,x+s*a-(s<0),y+b,c)
