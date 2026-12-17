"""Guru dan murid tampak samping (M5c-2): guru(phi) digambar dari sudut hadap 0 (depan) sampai 90 derajat (samping kanan),
jadi berbalik badan benar-benar berputar, bukan gambar yang digepengkan."""
from cerita_dasar import *
KB=["#281F40","#342852","#544280","#6C579C","#9C86CC"]; K_="#1A1420"
yy,xx=np.mgrid[0:64,0:64].astype(np.float32)+.5
def isi(a,m,c): a[m]=hx(c)+(255,)
def poli_(p):
    im=Image.new("1",(256,256)); ImageDraw.Draw(im).polygon([(x*4,y*4) for x,y in p],fill=1); return np.asarray(im)[2::4,2::4].copy()
def garis(a,m):                                     # garis tepi gelap 1 piksel di luar bentuk
    o=np.zeros_like(m)
    for dx,dy in((1,0),(-1,0),(0,1),(0,-1)): o|=np.roll(m,(dy,dx),(0,1))
    isi(a,o&~m,K_)
YB=[27,28,30,33,37,41,45,51,59]
DEP=[3,5.5,8.5,10,10.5,11.5,13,15,18]               # setengah lebar tampak depan
BLK=[2.5,5,8,9.5,9.5,9,10,12,15.5]; DPN=[4,6.5,9,9.5,8,8,8.5,9,11]   # samping: punggung dan dada dari sumbu
def guru(phi,fase=0.,jalan=0.,condong=0.):
    """Kembalikan sprite 64x64 dan letak (x,y) lentera di dalamnya. Telapak kaki di baris 59."""
    f=math.radians(phi); s,c=sin(f),cos(f); a=np.zeros((64,64,4),np.uint8); g=sin(fase)*jalan
    ayun=np.clip((yy-42)/17,0,1)**1.5; sumbu=30+condong*np.clip((59-yy)/32,0,1)
    L=sumbu-((np.interp(yy,YB,DEP)*(1-s)+np.interp(yy,YB,BLK)*s)+ayun*(1.6*jalan-1.5*g)); R=sumbu+np.interp(yy,YB,DEP)*(1-s)+np.interp(yy,YB,DPN)*s+ayun*1.3*g
    bd=(xx>L)&(xx<R)&(yy>27)&(yy<59)
    if jalan>0:                                     # ujung sepatu bergantian keluar dari balik jubah
        for k in(1,-1):
            q=fase+(0 if k>0 else math.pi); fx=31+9*cos(q)*jalan; naik=max(0,sin(q))*2*jalan
            m=(xx>fx-2.5)&(xx<fx+3.5)&(yy>56.2-naik)&(yy<59-naik); isi(a,m,"#4A2E1F" if k>0 else "#2A1A16")
    u=(xx-L)/np.maximum(R-L,1); sis=s*u+(1-s)*(1-u)  # sisi terang = sisi lentera
    lev=.55+2.1*sis; w=u*(5.2-1.2*s)-.35*s+.18*np.sin(yy*.17)+.16*g*ayun
    lip=np.abs(w-np.round(w)); bw=yy>42; lev=lev-np.where(bw&(lip<.13),1.1,0)+np.where(bw&(np.abs(w-np.round(w)-.22)<.09),.7,0)
    lev=np.where(yy<41,lev+.45*(yy<32),lev); lev=np.where(np.abs(yy-41.3-1.2*np.cos((u-.5)*3))<.7,lev-1.1,lev)
    q=np.clip(np.round(lev),0,4).astype(int)
    for i,k in enumerate(KB): isi(a,bd&(q==i),k)
    # celah jubah depan dan sabuk
    cx=30+condong*.4+9.6*s; hw=5.3*c+.4
    p=bd&(np.abs(xx-cx)<hw)&(yy>44)&(yy<58)
    if hw>1.2: isi(a,p,"#4A2E1F"); isi(a,p&(xx>cx)&(yy>46),"#3A2436"); isi(a,p&((np.abs(yy-52.5)<.6)|(np.abs(yy-57.5)<.6)),"#B48A40")
    # bukaan tudung, wajah, janggut
    ox=30+condong*.8+7.0*s; ow=5.6*c+3.6*s; m=((xx-ox)/ow)**2+((yy-36.5)/6.2)**2<1; m&=(xx<R+.2)
    isi(a,m,"#0E0A14"); kx=ox+1.3*s; mk=(((xx-kx)/(ow-1.1))**2+((yy-37)/4.6)**2<1)&(yy>33)&(xx<R+1.0)
    isi(a,mk,"#B4784E"); isi(a,mk&(yy<34.3),"#9C664C")
    if s>.45: h=poli_([(R[36,0]-1.2,35),(R[36,0]+1.2,37.2),(R[36,0]+1.2,38.2),(R[36,0]-1.2,38.4)]); isi(a,h,"#D29A72")   # hidung
    for e in((-2.5,2.5) if s<.8 else (.9,)):
        ex=kx+e*max(.35,c) if s<.8 else R[35,0]-2.2
        if ex<R[35,0]-.6: isi(a,(np.abs(xx-ex)<.6)&(np.abs(yy-35.5)<.6),"#FFCC66"); isi(a,(np.abs(xx-ex)<1.1)&(np.abs(yy-34)<.6),"#C8C0C8")
    jx=30+condong*.7+7.6*s; jw=4.7*c+3.1*s; ds=1.2*g; ex=jx+1.8*s+ds
    j=poli_([(jx-jw,37.5),(jx+jw+.8*s,38),(jx+jw+.9*s,42),(ex+2.2,47),(ex+.3,51.5-4*s),(ex-2,47),(jx-jw,42)]); isi(a,j,"#ECE4D4")
    isi(a,j&((xx-jx)*(1 if s<.5 else -1)>jw*.45-(yy-38)*.12),"#A8A2B2"); isi(a,j&(np.abs(xx-jx-.3*(yy-38)*s-.8)<.5)&(yy>42),"#C8C0C8"); isi(a,j&(np.abs(yy-39.5)<.6)&(np.abs(xx-jx-1.2*s)<1.3),"#7A4038")
    badan=a[...,3]>0; garis(a,badan)
    # tongkat dari sprite gim: ikut berputar dari sisi kiri badan ke depan, lenteranya selalu di luar
    tx=(15-2*s if s<.75 else 41+5*s)+1.2*g+condong*.5; naik=round(abs(g)*.8); kn=s>.75; q=TK[:,::-1] if kn else TK; d=round(tx)-15; yy_,xx_=np.where(q[...,3]>0); X_=xx_-(49 if kn else 15)+15+d; ok=(X_>=0)&(X_<64)&(yy_-naik>=0)
    a[yy_[ok]-naik,X_[ok]]=q[yy_[ok],xx_[ok]]
    hx_,hy=15+d+(-.2 if kn else .2),45.-naik; sx,sy=30-9*c+3*s,44.5; ar=1 if hx_>sx else -1                         # lengan baju meruncing ke pergelangan
    lg=poli_([(sx-3*ar,sy-3),(hx_-2.2*ar,hy-1.8),(hx_-1.6*ar,hy+3.2),(sx+(hx_-sx)*.5,hy+5.2),(sx-3*ar,sy+5)]); o=np.zeros_like(lg)
    for dx,dy in((1,0),(-1,0),(0,1),(0,-1)): o|=np.roll(lg,(dy,dx),(0,1))
    isi(a,o&~lg&(yy>sy-2),"#281F40"); isi(a,lg,"#544280"); at=lg&~np.roll(lg,1,0); isi(a,at,"#6C579C"); isi(a,lg&~np.roll(lg,-1,0)|lg&(yy>hy+3.2),"#342852")
    hn=(np.abs(xx-hx_)<2)&(np.abs(yy-hy)<2); isi(a,hn,"#D29A72"); isi(a,hn&(yy>hy+.4),"#9C664C")
    return a,(15+d+(4 if kn else -4),29-naik)
_g=np.array(Image.open(A+"Bosses/guru_free_0.png").convert("RGBA")); TK=_g.copy(); _ungu=np.isin((_g[...,0].astype(int)<<16)+(_g[...,1].astype(int)<<8)+_g[...,2],[0x6C579C,0x544280,0x342852,0x281F40])
TK[:,20:]=0; TK[26:,17:]=0; TK[42:,:13]=0; TK[59:]=0; TK[_ungu]=0
for y in range(42,59): TK[y,13:17]=[hx(k)+(255,) for k in("#1A1420","#8C5A36","#6A4028","#1A1420")]
# ---------- murid 16x16: tiga perempat, samping, dan dua langkah
KM={"a":K_,"b":"#544280","c":"#342852","h":"#6C579C","d":"#0E0A14","e":"#FFCC66","k":"#281F40","s":"#4A2E1F"}
def baris(r): 
    a=np.zeros((16,16,4),np.uint8)
    for y,q in enumerate(r):
        for x,k in enumerate(q):
            if k in KM: a[y,x]=hx(KM[k])+(255,)
    return a
KEP=["................","......aaaa......",".....abbbba.....","....abbbbbba....","...acbbbaaaba...","...acbbadddda...","...acbbaddeda...","...acbbadddda...","...acbbbaaaa....","...accbbbbba...."]
M34=baris(["................","......aaaa......",".....abbbba.....","....abbccbba....","....abbaaaaba...","...abbadddddba..","...abbaeddedba..","...abbadddddba..","...acbbaaaabb...","..accbbccbbba...","..acbbcbbbcbba..","..acbbcbbbcbba..",".accbbcbbbbcbca.",".acbbcbbbbbcbca.",".accccccccccccca",".aaaaaaaaaaaaaa."])
MS=baris(KEP+["..accbcbbbba....","..acbbcbbbbba...","..acbcbbbcbba...",".accbcbbbcbbca..",".acccccccccccca.",".aaaaaaaaaaaaaa."])
ML1=baris(KEP+["..accbcbbbba....",".accbbcbbbcba...",".acbbcbbbbcbba..","accbbcbbbbbcbca.","accccacccccccca.","aaaaa.aaassaaaa."])
ML2=baris(KEP+["..accbcbbbba....","..acbbcbbbbba...","..acbcbbbcbba...","..acbcbbbcbba...",".accccccccccca..",".aassaaaaaaaaa.."])
def murid_(phi,fase=None):
    """phi 0 depan, 45 tiga perempat, 90 samping; fase dalam langkah (None = diam)."""
    if phi<25: return None
    if phi<68: return M34
    return MS if fase is None else (MS,ML1,MS,ML2)[int(fase*4)%4]
if __name__=="__main__":
    import sys
    Z=Image.new("RGB",(1920,1010),"#5a4030"); L_=[(_g,0)]+[guru(p) for p in(30,60,90)]+[guru(90,q*math.pi/3,1,1.5) for q in range(1,6)]
    for i,(a,_) in enumerate(L_[:10]): j=Image.fromarray(a).resize((384,384),0); Z.paste(j,(i%5*384,i//5*340-40),j)
    for i,a in enumerate((M34,MS,ML1,ML2)): j=Image.fromarray(a).resize((288,288),0); Z.paste(j,(i*320,710),j)
    Z.save(sys.argv[1])
