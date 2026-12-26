"""Generate the instrument masks and line symbols from their geometry."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Hud'
out.mkdir(exist_ok=True,parents=True)
rng=np.random.default_rng(814)
def save(name,alpha):
    a=Image.fromarray(np.uint8(np.clip(alpha*255,0,255)))
    im=Image.new('RGBA',a.size,'white')
    im.putalpha(a)
    im.save(out/(name+'.png'))

y,x=np.mgrid[-1:1:256j,-1:1:256j]
r=np.hypot(x,y)
save('FadeTop',((1-y[:,:4])*.5)**1.85)
save('FadeBottom',((1+y[:,:4])*.5)**1.85)
save('Halo',np.maximum(1-r,0)**2)
save('Ribbon',np.minimum(1,(1-np.abs(x[:4]))*3))
save('Grain',rng.uniform(0,1,(512,1024))**3)
i,j=np.mgrid[0:256,0:512]
save('Grid',((i%24==8)|(j%24==16))*.65+((i%96==8)&(j%96==16))*.35)
save('Hazard',((r<.146)|((r<.74)&(r>.23)&(np.cos(np.arctan2(y,x)*3-np.pi/2)>0))|((r>.88)&(r<.964))).astype(float))

for name in ['Shield','Mic','Notebook','Paper','Reticle','Empty']:
    mask=Image.new('L',(128,128))
    d=ImageDraw.Draw(mask)
    def line(*points,w=9): d.line(points,255,w,joint='curve')
    if name=='Shield':
        line(64,9,108,25,106,65,95,89,64,116,33,89,22,65,20,25,64,9)
        line(41,58,56,74,87,42)
    if name=='Mic':
        d.rounded_rectangle((45,7,83,76),20,outline=255,width=9)
        d.arc((25,18,103,96),0,180,255,9)
        line(64,91,64,115)
        line(42,115,86,115)
    if name=='Notebook':
        d.rounded_rectangle((23,9,106,118),8,outline=255,width=9)
        for k in range(29,114,23): line(10,k,39,k)
        line(49,39,88,39,w=8)
        line(49,56,78,56,w=7)
    if name=='Paper':
        line(25,13,72,13,103,44,103,114,25,114,25,9)
        line(71,13,71,44,103,44)
        line(42,66,85,66,w=8)
        line(42,86,75,86,w=8)
    if name=='Reticle':
        d.ellipse((48,48,80,80),255)
    if name=='Empty':
        line(64,10,110,35,110,90,64,116,18,90,18,35,64,10,w=3)
        line(18,35,64,60,110,35,w=3)
        line(64,60,64,116,w=3)
        line(42,23,87,48,w=3)
    save(name,np.asarray(mask)/255)

