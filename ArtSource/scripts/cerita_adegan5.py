"""Adegan 5 (lentera pulang): murid menunggu dalam gelap, lalu lentera sang guru melayang naik sendirian."""
from cerita_tangga import *
from cerita_adegan4 import murid, cahaya, lentera
import cerita_dekat as D
DUR=8.0; DEKAT=5.9
SOUNDS=[(0,"sfx_heartbeat.wav",.5),(1.3,"sfx_heartbeat.wav",.5),(2.6,"sfx_spirit_rise.wav",.55),(3.0,"Music/dawn_main.ogg",.45,9.5,2.5,1.5)]
LN=spr_("Bosses/lantern_0")
JL_=curve([(330,186),(292,160),(246,132),(206,118),(168,98),(138,88)],20)
def frame(t):
    if t>=DEKAT: return selesai(D.dekat(t-DEKAT),ez(DEKAT,DEKAT+.25,t))
    I=np.zeros((H,W,3),np.uint8); u=ez(2.5,5.6,t); i=u*(len(JL_)-1); x,y=JL_[int(i)]; LX,LY=x+1.5*sin(t*2),y+3*sin(t*2.6); k=.35+.45*u; k*=ez(2.4,2.9,t)
    L=cahaya(LX,LY,k,t,36); latar(I,t,L,1.1); debu(I,t,LX,LY,46,k)
    lm=k/(1+(math.hypot(LX-112,LY-104)/44)**2); bangun=t>4.5; ny=1 if not bangun and sin(t*1.6)>.5 else 0
    murid(I,102,LT0-(round(abs(sin((t-4.5)*9))*2) if 4.5<t<4.85 else 0)+ny*0,t,lm*1.6,1 if lm>.2 else -1,0 if bangun else 1)
    if k>.03:
        tempel(I,LN,round(LX)-4,round(LY)-4,.75+.3*k); halo(I,LX,LY,13*k+5,k)
        for j in range(6): c=(t*.8+j/6)%1; px(I,LX+c*13,LY+2+c*c*10,"#FF8A3D" if c<.5 else "#96461E")
    return selesai(I,ez(0,.6,t),1-ez(DEKAT-.2,DEKAT-.02,t))
