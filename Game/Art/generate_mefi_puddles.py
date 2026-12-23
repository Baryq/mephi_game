from PIL import Image,ImageFilter
import numpy as np
from pathlib import Path
rng=np.random.default_rng(42)
n=512
y,x=np.mgrid[-1:1:complex(n),-1:1:complex(n)]
noise=np.asarray(Image.fromarray(np.uint8(rng.random((64,64))*255)).resize((n,n),Image.Resampling.BICUBIC))/255
r=np.sqrt(x*x+y*y)
a=np.clip((.87+noise*.15-r)*15,0,1)*.55
v=np.zeros((n,n,4),dtype=np.uint8)
v[:,:,:3]=[37,47,51]
v[:,:,3]=np.uint8(a*255)
Image.fromarray(v).save(Path(__file__).resolve().parents[1]/"Assets/Resources/Surfaces/mefi_puddle_color.png")
