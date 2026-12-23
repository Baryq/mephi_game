from PIL import Image,ImageDraw,ImageFilter
import numpy as np
from pathlib import Path
import random, math
out=Path(__file__).resolve().parents[1]/"Assets/Resources/Surfaces"
out.mkdir(parents=True,exist_ok=True)
rng=random.Random(921)
npr=np.random.default_rng(921)
N=1024
def grain(im,amount):
    a=np.asarray(im).astype(float)
    a+=npr.normal(0,amount,(N,N,1))
    return Image.fromarray(np.uint8(np.clip(a,0,255)))
def save(im,name):
    im.save(out/(name+"_color.jpg"),quality=94)
def normal(im,name):
    a=np.asarray(im.convert("L")).astype(float)/255
    dx=(np.roll(a,1,1)-np.roll(a,-1,1))*2
    dy=(np.roll(a,1,0)-np.roll(a,-1,0))*2
    v=np.stack((dx,dy,np.ones_like(a)),axis=2)
    v/=np.linalg.norm(v,axis=2,keepdims=True)
    Image.fromarray(np.uint8(np.clip((v*.5+.5)*255,0,255))).save(out/(name+"_normal.jpg"),quality=93)
im=Image.new("RGB",(N,N),(119,108,91)); d=ImageDraw.Draw(im)
bw,bh=128,32
for y in range(32):
    for x in range(-1,9):
        xx=x*bw+(bw//2 if y%2 else 0); yy=y*bh
        shade=rng.randint(-18,18)
        c=(max(0,170+shade),max(0,143+shade),max(0,111+shade))
        d.rectangle((xx+2,yy+2,xx+bw-2,yy+bh-2),fill=c)
        d.line((xx+3,yy+3,xx+bw-3,yy+3),fill=tuple(min(255,v+12) for v in c),width=2)
im=grain(im,5); save(im,"mefi_brick"); normal(im,"mefi_brick")
im=Image.new("RGB",(N,N),(118,109,91)); d=ImageDraw.Draw(im)
palette=[(182,170,140),(204,195,170),(170,164,144),(214,203,177),(159,151,131),(192,176,145),(146,148,136)]
for ty in range(8):
    for tx in range(8):
        x,y=tx*128,ty*128
        # Each square contains irregular stone fragments, separated by mortar.
        grid={}
        for j in range(5):
            for i in range(5):
                grid[i,j]=(x+i*32+(rng.randint(-10,10) if 0<i<4 else 0),y+j*32+(rng.randint(-10,10) if 0<j<4 else 0))
        for j in range(4):
            for i in range(4):
                a,b,c,e=grid[i,j],grid[i+1,j],grid[i+1,j+1],grid[i,j+1]
                for poly in ((a,b,c),(a,c,e)) if rng.random()<.58 else ((a,b,c,e),):
                    cx=sum(p[0] for p in poly)/len(poly); cy=sum(p[1] for p in poly)/len(poly)
                    inset=[(cx+(px-cx)*.95,cy+(py-cy)*.95) for px,py in poly]
                    d.polygon(inset,fill=rng.choice(palette))
        d.rectangle((x,y,x+127,y+127),outline=(119,110,93),width=2)
im=grain(im,4); save(im,"mefi_mosaic"); normal(im,"mefi_mosaic")
im=Image.new("RGB",(N,N),(42,55,32)); d=ImageDraw.Draw(im)
for _ in range(85000):
    x=rng.randrange(N); y=rng.randrange(N); s=rng.randint(2,7)
    c=rng.choice([(49,70,37),(60,80,40),(74,91,48),(38,58,33),(83,96,55)])
    d.ellipse((x-s,y-s//2,x+s,y+s//2),fill=c)
im=grain(im,3); save(im,"mefi_leaves")
im=Image.new("RGB",(N,N),(68,70,68))
a=np.asarray(im).astype(float)
a+=npr.normal(0,8,(N,N,1))
im=Image.fromarray(np.uint8(np.clip(a,0,255)))
save(im,"mefi_asphalt"); normal(im,"mefi_asphalt")
