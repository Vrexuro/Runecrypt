"""Adegan 6 (murid masuk): murid mengambil bara, menuruni tangga, lalu judul RUNECRYPT."""
from cerita_tangga import *
from cerita_adegan4 import cahaya, tinggi
from cerita_samping import murid_
from cerita_adegan5 import DUR as D5, DEKAT
import cerita_dekat as D, json
DUR=9.0; TURUN,JUDUL=3.5,6.1
SOUNDS=[(.2,"sfx_ember_pickup.wav",.7),(1.9,"sfx_torch_ignite.wav",.7),(0,"Music/title_main.ogg",.75,9,2.5,.8),(6.15,"sfx_furnace.wav",.6)]
BT=np.array(Image.open(A+"Fonts/Batu.png").convert("RGBA")); BG={c["code"]:c for c in json.load(open(A+"Fonts/Batu.json"))["glyphs"]}
def huruf(s,k):
    w=sum(BG[ord(c)]["advance"]+1 for c in s); h=max(BG[ord(c)]["h"] for c in s); m=np.zeros((h,w),bool); x=0
    for c in s:
        q=BG[ord(c)]; a=BT[q["y"]:q["y"]+q["h"],q["x"]:q["x"]+q["w"],0]>120; m[:q["h"],x+q["minX"]+1:x+q["minX"]+1+q["w"]]|=a[:,:w-x]; x+=q["advance"]+1
    return np.kron(m,np.ones((k,k),bool))
JD=huruf("RUNECRYPT",4); v_=np.where(JD.any(0))[0]; JD=JD[JD.any(1)][:,v_[0]:v_[-1]+1]; JH,JW=JD.shape; JX,JY=(W-JW)//2,58
rp=random.Random(7); PR=[tuple(rp.random() for _ in range(4)) for _ in range(46)]
def judul(t):
    u=t-JUDUL; I=np.zeros((H,W,3),np.uint8); n=ez(.05,1.0,u); gn=1+.05*sin(t*9)+.03*sin(t*19); bx,by=160,122
    L=sorot(bx,by,62,.62*n*gn,2.1); sinari(I,np.ones((H,W),bool),D.BL*.55,L)
    M=np.zeros((H,W),bool); M[JY:JY+JH,JX:JX+JW]=JD; d=np.hypot(X-bx,(Y-by)*1.25); buka=(u-.35)*190    # cahaya bara menjalar menyalakan huruf
    by_=np.any([np.roll(M,v,(0,1)) for v in((3,0),(2,0),(0,2),(0,-2),(-2,0),(3,2),(3,-2))],0)&~M; I[by_]=hx("#060409"); nyl=M&(d<buka); v=(Y-JY)/JH; I[M]=hx("#1A1420")
    ramp(I,nyl,np.clip(4.6-2.2*(1-v)+.5*sin(t*3)*0-np.clip(1-(buka-d)/26,0,1)*1.5,0,5),["#4A2A2C","#96461E","#C8632A","#FF8A3D","#FFCC66","#FFE8A8"],.4); I[edge(M,0,1)&nyl]=hx("#FFF0C8"); I[edge(M,0,-1)&nyl]=hx("#96461E")
    for a,b,c,f in PR:
        q=(u*(.25+.3*c)+f)%1
        if u*(.25+.3*c)+f>1: px(I,bx+(a-.5)*170*(.3+q)+4*sin(q*8+f*6),by+18-q*100*(.5+b),"#FFCC66" if q<.3 else "#FF8A3D" if q<.6 else "#96461E")
    D.nyala(I,bx,by+7,15*n+.5,2*sin(t*2.3),0,t); halo(I,bx,by,30*n,.8*n); return I
def frame(t):
    if t<TURUN: return selesai(D.dekat(t+D5-DEKAT,float(np.clip((t-.25)/2.0,0,1))),1,1-ez(TURUN-.25,TURUN-.03,t))
    if t>=JUDUL: return selesai(judul(t),1,1-ez(DUR-.5,DUR-.05,t))
    u=t-TURUN; I=np.zeros((H,W,3),np.uint8); q=max(0,u-.45); x=112+54*(q-.15*(1-e_(-q/.15))); fy=tinggi(x+8); fs=(x-112)/16; hop=abs(sin(fs*2*math.pi))*1.3; LX,LY=x+16,fy-12-hop; k=.85*(1-ez(1.7,2.45,u)); L=cahaya(LX,LY,k,t,36)
    latar(I,t,L,1.1*(1-ez(1.6,2.4,u))); debu(I,t,LX,LY,48,k); a=murid_(45 if u<.3 else 90,fs%1 if q>0 else None); tempel(I,a,round(x),round(fy-15-hop),.10+.85*k,"#C8632A" if k>.25 else None,1,1)
    if k>.1:                                        # lengan terulur menyangga bara
        for dx,dy,c in((11,-1,"#544280"),(12,-1,"#544280"),(13,-1,"#544280"),(12,0,"#342852"),(13,0,"#342852"),(14,-1,"#D29A72"),(15,-1,"#D29A72")): px(I,round(x)+dx,round(LY)+4+dy,c)
    if k>.03: api(I,LX,LY+2,6*min(1,k*1.4),t); halo(I,LX,LY,15*k,k)
    return selesai(I,ez(0,.25,u))
