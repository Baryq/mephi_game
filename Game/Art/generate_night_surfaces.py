"""Generate repeatable colour/relief pairs for the campus from the photo references.
Tile faces repeat in both directions. The rain-streaked glazing spans a single bay.
"""
from pathlib import Path
import numpy as np
from PIL import Image

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Surfaces'
rng=np.random.default_rng(815)
size=1024
y,x=np.mgrid[:size,:size]
u,v=x/size,y/size

def noise(cols,rows=None):
    rows=rows or cols
    z=rng.standard_normal((rows,cols))
    a,b=u*cols,v*rows
    i,j=a.astype(int),b.astype(int)
    a-=i; b-=j
    a*=a*(3-2*a); b*=b*(3-2*b)
    return ((1-a)*z[j,i]+a*z[j,(i+1)%cols])*(1-b)+((1-a)*z[(j+1)%rows,i]+a*z[(j+1)%rows,(i+1)%cols])*b

def emit(name,rgb,height=None):
    def save(kind,a):
        Image.fromarray(np.uint8(np.clip(a,0,255))).save(out/('night_'+name+'_'+kind+'.jpg'),quality=94)
    save('color',rgb)
    if height is not None:
        dx=np.roll(height,1,1)-np.roll(height,-1,1)
        dy=np.roll(height,-1,0)-np.roll(height,1,0)
        n=np.stack((dx,dy,np.ones_like(dx)),axis=-1)
        n/=np.linalg.norm(n,axis=2,keepdims=True)
        save('normal',127.5*(1+n))

def edge(coord,period):
    return np.abs(((coord+period/2)%period)-period/2)

dust=noise(7)+noise(24)*.56+noise(72)*.32
grain=rng.normal(size=x.shape)
# Grey porcelain stoneware in a half-running bond. One repeat covers 4 by 3 metres.
row=y//128
sx=(x+64*(row%2))%size
tones=np.array([[164,158,143],[184,178,162],[137,137,129],[191,185,173],[161,156,146],[153,151,140]])
tiles=tones[rng.integers(len(tones),size=(8,8))[row,sx//128]]
seam=np.minimum(edge(sx,128),edge(y,128))+.18*grain
rim=np.clip((seam-.62)/1.9,0,1)
vein=np.maximum(0,noise(7,28)+noise(18,70)*.37-1.6)
sheen=dust*5+grain*3-14*vein+noise(47,232)*3
emit('stone',tiles*rim[...,None]+(1-rim[...,None])*[73,70,62]+sheen[...,None],
     .5*rim+grain*.015+vein*.08)

# Suspended ceiling, perforations, oxide stains and exposed aluminium T profile.
joint=np.minimum(edge(x,128),edge(y,128))
holes=(noise(153,213)>1.65)
fibre=rng.normal(0,3,size=(8,8))[y//128,x//128]+dust*2+grain*4-holes*41
stain=np.maximum(0,noise(5)+dust*.45-1.35)
tile=([202,201,194]+fibre[...,None]-stain[...,None]*[12,19,23])
bar=np.where(joint<1.6,171,101)+grain*3
emit('ceiling',np.where((joint<3.25)[...,None],bar[...,None]+[0,2,1],tile),
     np.where(joint<2,.52,np.where(joint<=3,0,.24))+grain*.022-holes*.1)

# Light buff brick, irregular recessed mortar, salt bloom and vertical runoff.
pitch=32
row=y//pitch
sx=(x+64*(row%2))%size
base=rng.normal(0,11,size=(32,8))[row,sx//128]
pore=noise(320)
d=np.minimum(edge(sx,128),edge(y,pitch))+pore*.6+grain*.25
mask=np.clip((d-.7)/2.1,0,1)
wash=np.maximum(0,noise(46,4)+noise(84,5)*.51-.6)
lime=np.maximum(0,dust-.7)
face=[181,153,119]+(base+grain*5+pore*6+dust*5-wash*8)[...,None]+lime[...,None]*[6,10,14]
emit('brick',face*mask[...,None]+([113,106,94]+(grain*5)[...,None])*(1-mask[...,None]),
     mask*(.67+noise(30,60)*.035+grain*.024+pore*.05))

# Narrow ridges of rainwater on the outside of the pane and dark blind slats behind it.
runoff=np.maximum(0,noise(142,7)+.37*noise(244,11)-1.0)
light=np.clip(1.13-v*.98+.12*dust,0,1)
dirt=np.exp(-np.minimum.reduce([u,v,1-u,1-v])*22)
glazing=[36,46,53]+light[...,None]*[44,67,81]
glazing+=(runoff*9+grain*2+np.cos(v*37*np.pi)*4-dirt*17)[...,None]
emit('glass',glazing)

