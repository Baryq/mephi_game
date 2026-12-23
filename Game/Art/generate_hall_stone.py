from PIL import Image,ImageFilter
import numpy as np
from pathlib import Path
out=Path(__file__).resolve().parents[1]/"Assets/Resources/Surfaces"
rng=np.random.default_rng(59)
n=1024
y,x=np.mgrid[0:1:complex(n),0:1:complex(n)]
def noise(size):
    a=Image.fromarray(np.uint8(rng.random((size,size))*255))
    return np.asarray(a.resize((n,n),Image.Resampling.BICUBIC)).astype(float)/255-.5
n1=noise(12); n2=noise(38); n3=noise(95)
phase=2*np.pi*(x*4+y*3+n1*1.1+n2*.26)
vein=np.maximum(0,1-np.abs(np.sin(phase))*14)**2
cloud=n1*13+n2*6+n3*3+rng.normal(0,1.3,(n,n))
base=np.stack([204+cloud-vein*19,194+cloud-vein*21,170+cloud-vein*23],axis=-1)
Image.fromarray(np.uint8(np.clip(base,0,255))).save(out/"mefi_hall_stone_color.jpg",quality=95)
tiles=base.copy()
shades=rng.uniform(-7,7,(8,8))
ix=np.minimum(7,(x*8).astype(int)); iy=np.minimum(7,(y*8).astype(int))
tiles+=shades[iy,ix,None]
seam=((x*8)%1<.014)|((y*8)%1<.014)
tiles[seam]*=.76
Image.fromarray(np.uint8(np.clip(tiles,0,255))).save(out/"mefi_hall_floor_color.jpg",quality=95)
