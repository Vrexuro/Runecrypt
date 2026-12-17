"""Merender cerita pembuka (M5c-2) menjadi satu MP4.
  python make_cerita.py KELUARAN.mp4 [--pratinjau] [--adegan 3]   render; --pratinjau menggambar teks untuk diperiksa
  python make_cerita.py --still GAMBAR.png T..  [--adegan 3]       lembar gambar diam
Tiap modul adegan punya DUR, frame(t), dan SOUNDS = [(detik, file, gain[, panjang, masuk, keluar])]."""
import sys, json, subprocess, importlib
from multiprocessing import Pool
import numpy as np
from PIL import Image
from cerita_dasar import A, W, H, FPS, hx, ez

ADEGAN=["cerita_adegan12","cerita_adegan3","cerita_adegan4","cerita_adegan5","cerita_adegan6"]
# Sama dengan Data/Story/Cerita_Pyromancer.asset (diisi M5cStoryBuilder).
TEKS=[(1.0,4.9,"Malam itu, sesuatu turun dari langit."),(7.4,11.6,"Ia lapar, dan ia memakan cahaya."),
 (15.2,18.4,"Di dasar Runecrypt ada api yang lebih tua."),(18.8,21.4,"Ia turun mencarinya."),(23.0,26.0,"Guruku turun menghadapinya."),
 (27.4,30.2,"Ia tidak kembali."),(33.0,37.6,"Hanya lenteranya yang pulang, membawa satu bara."),(40.0,43.8,"Kalau bara ini padam, tidak ada lagi cahaya.")]
AUDIO=A.replace("/Art/","/Audio/"); SR=48000

def daftar(pilih=None):
    m=[importlib.import_module(n) for n in ADEGAN if pilih is None or n==f"cerita_adegan{pilih}"]; t=0; o=[]
    for x in m: o.append((x,round(t*FPS))); t+=x.DUR
    return o,round(t*FPS)
FT=np.array(Image.open(A+"Fonts/Lilin.png").convert("RGBA")); FG={c["code"]:c for c in json.load(open(A+"Fonts/Lilin.json"))["glyphs"]}
def tulis(I,s,y,al):
    x=(W-sum(FG[ord(c)]["advance"] for c in s))//2
    for c in s:
        q=FG[ord(c)]
        for j in range(q["h"]):
            for i in range(q["w"]):
                v=FT[q["y"]+j,q["x"]+i]
                if v[3]>127: I[y+j,x+max(0,q["minX"])+i]=(v[:3]*al+np.array(hx("#060409"))*(1-al)).astype(np.uint8)
        x+=q["advance"]
def gambar(a):
    i,pilih,teks=a; m,_=daftar(pilih); x,i0=[v for v in m if v[1]<=i][-1]; I=np.asarray(x.frame((i-i0)/FPS)).copy()
    if teks:
        for a_,b,s in TEKS:
            if a_<=i/FPS<b: tulis(I,s,166,1)
    return I
def baca(f):
    b=subprocess.run(["ffmpeg","-v","error","-i",AUDIO+f,"-f","f32le","-ac","2","-ar",str(SR),"-"],capture_output=True,check=True).stdout
    return np.frombuffer(b,np.float32).reshape(-1,2).copy()
def suara(pilih,n):
    N=int(n/FPS*SR); o=np.zeros((N,2),np.float32)
    S=[(0,"amb_crypt_loop.wav",.5,n/FPS,1,1.5)]+[(i0/FPS+s[0],)+tuple(s[1:]) for x,i0 in daftar(pilih)[0] for s in x.SOUNDS]
    for t,f,g,*r in S:
        d=baca(f)
        if r:
            L=int(r[0]*SR); d=np.tile(d,(L//len(d)+1,1))[:L]; u=np.arange(L)/SR
            d*=(np.clip(u/max(r[1],.01),0,1)*np.clip((r[0]-u)/max(r[2],.01),0,1))[:,None]
        a=int(t*SR); m=min(len(d),N-a)
        if m>0: o[a:a+m]+=d[:m]*g
    o*=.14/max(1e-6,float(np.sqrt((o**2).mean()))); o=np.tanh(o*1.2)*.8; e=np.clip((N-np.arange(N))/SR/.3,0,1)[:,None]; return (o*e).astype(np.float32)      # puncak di bawah -1 dB
def main():
    a=sys.argv[1:]; pilih=None; teks="--pratinjau" in a
    if teks: a.remove("--pratinjau")
    if "--adegan" in a: k=a.index("--adegan"); pilih=a[k+1]; del a[k:k+2]
    _,n=daftar(pilih)
    if a[0]=="--still":
        ts=[float(x) for x in a[2:]]; Z=Image.new("RGB",(1920,540*((len(ts)+1)//2)))
        for i,x in enumerate(ts): Z.paste(Image.fromarray(gambar((round(x*FPS),pilih,teks))).resize((960,540),0),(i%2*960,i//2*540))
        Z.save(a[1]); return
    raw=a[0]+".f32"; suara(pilih,n).tofile(raw)
    p=subprocess.Popen(["ffmpeg","-v","error","-y","-f","rawvideo","-pix_fmt","rgb24","-s",f"{W}x{H}","-r",str(FPS),"-i","-","-f","f32le","-ar",str(SR),"-ac","2","-i",raw,
        "-vf","scale=1920:1080:flags=neighbor:out_color_matrix=bt709:out_range=tv,format=yuv420p,setparams=color_primaries=bt709:color_trc=bt709:colorspace=bt709:range=tv","-colorspace","bt709","-color_primaries","bt709","-color_trc","bt709",
        "-c:v","libx264","-crf","14","-preset","slow","-g","60","-c:a","aac","-b:a","192k","-movflags","+faststart",a[0]],stdin=subprocess.PIPE)
    with Pool(7) as q:
        for f in q.imap(gambar,[(i,pilih,teks) for i in range(n)],chunksize=8): p.stdin.write(f.tobytes())
    p.stdin.close(); assert p.wait()==0,"ffmpeg gagal"
    __import__("os").remove(raw); print(a[0],n,"frame",n/FPS,"dtk")
if __name__=="__main__": main()
