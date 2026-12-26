from pathlib import Path
import math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFont

out=Path(__file__).resolve().parents[2]/'Assets/Resources/Props/Textures'
out.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(42)
random.seed(42)
S=512
yy,xx=np.mgrid[0:S,0:S]

def surface(name,base,pattern):
    noise=rng.normal(0,1,(S,S))
    if pattern=='grip':
        h=(np.cos((xx+yy)*2*math.pi/16)*np.cos((xx-yy)*2*math.pi/16))*.7+noise*.11
    elif pattern=='metal':
        h=rng.normal(0,.35,(S,1))+noise*.12
    else:
        h=noise*.17
    rgb=np.clip(np.array(base)[None,None,:]+h[:,:,None]*8,0,255).astype('uint8')
    im=Image.fromarray(rgb); d=ImageDraw.Draw(im)
    if pattern!='grip':
        for i in range(160 if pattern=='paint' else 90):
            x=random.randrange(S); y=random.randrange(S)
            c=(132,126,108) if pattern=='paint' else tuple(min(255,v+15) for v in base)
            d.line((x,y,x+random.randrange(1,9),y+random.choice((-1,0,1))),fill=c,width=1)
    im.save(out/(name+'.png'))
    gy,gx=np.gradient(h)
    n=np.stack((-gx*1.1,gy*1.1,np.ones_like(h)),axis=2)
    n/=np.linalg.norm(n,axis=2)[:,:,None]
    Image.fromarray(np.uint8(np.clip((n*.5+.5)*255,0,255))).save(out/(name+'_Normal.png'))

surface('Rubber',(30,37,39),'grip')
surface('Paint',(205,146,38),'paint')
surface('Steel',(139,150,151),'metal')
surface('Body',(48,62,64),'metal')

def font(size,bold=False):
    p=Path('C:/Windows/Fonts')/('consolab.ttf' if bold else 'consola.ttf')
    return ImageFont.truetype(str(p),size)

im=Image.new('RGB',(1024,512),(22,49,56)); d=ImageDraw.Draw(im)
d.rectangle((0,18,1024,32),fill=(222,162,55)); d.rectangle((0,478,1024,493),fill=(222,162,55))
d.rectangle((280,69,744,445),outline=(93,125,124),width=3)
d.text((312,78),'VOLTA',font=font(76,True),fill=(239,223,174))
d.text((315,170),'INDUSTRIAL  /  D90',font=font(26,True),fill=(198,207,186))
d.line((313,218,710,218),fill=(222,162,55),width=4)
d.text((315,233),'1.5 V   PRIMARY CELL',font=font(28,True),fill=(239,223,174))
d.text((315,279),'ALKALINE  •  LR20',font=font(25),fill=(198,207,186))
d.text((315,320),'LOT  08-26',font=font(23),fill=(198,207,186))
for i in range(31):
    x=318+i*7
    d.rectangle((x,366,x+random.choice((1,2,3)),416),fill=(198,207,186))
d.text((86,205),'+',font=font(75,True),fill=(239,223,174))
d.text((854,205),'−',font=font(75,True),fill=(239,223,174))
im.save(out/'CellLabel.png')

# Worn amber enamel on the inspection lamp. The seam faces down in the hand.
def worn(im,seed):
    noise=np.random.default_rng(seed)
    d=ImageDraw.Draw(im)
    for i in range(1100):
        x,y=noise.integers((im.width,im.height))
        length=int(noise.exponential(5))
        d.line((x,y,x+length,y+int(noise.normal(0,2))),fill=(62,58,45) if i%2 else (219,185,118),width=1)
    return Image.fromarray(np.uint8(np.clip(np.array(im)+noise.normal(0,6,(im.height,im.width,1)),0,255)))

im=Image.new('RGB',(1024,256),(204,133,33)); d=ImageDraw.Draw(im)
for j in range(0,1024,512):
    for x in range(j+5,j+146,34):
        d.polygon([(x,25),(x+18,25),(x-25,102),(x-43,102)],fill=(33,36,32))
    d.text((j+164,18),'ЛУЧ  04',font=font(69,True),fill=(34,33,28))
    d.text((j+43,118),'МИФИ   /   ИНВ. 0271',font=font(35,True),fill=(38,38,34))
    d.line((j+36,176,j+468,176),fill=(45,43,33),width=7)
    d.text((j+197,182),'ОТК    6 В',font=font(33,True),fill=(55,48,37))
worn(im,39).save(out/'TorchLabel.png')

# Rubberised woven fabric with a reflective hem and sewn seams.
u,v=xx/S,yy/S
r=np.random.default_rng(16)
weave=np.sin(2*math.pi*(xx+yy)/6)+np.sin(2*math.pi*(xx-yy)/6)
dye=r.normal(0,4,(S,S))+weave*2.7+6*np.cos(2*math.pi*12*u)*v
cloth=np.zeros((S,S,3))+[169,117,43]
cloth[(v>.897)&(v<.945)]=[225,216,157]
cloth[(v>.85)&(v<.874)]=[47,49,43]
cloth[(v<.03)|(v>.98)]=[58,55,43]
for row in [32,428,451,490]:
    cloth[row:row+2,xx[0]%9<6]=[92,70,42]
Image.fromarray(np.uint8(np.clip(cloth+dye[:,:,None],0,255))).save(out/'Oilskin.png')
dy,dx=np.gradient(weave*.12+dye*.007)
n=np.stack([-dx,dy,np.ones_like(dy)],axis=2)
n/=np.linalg.norm(n,axis=2,keepdims=True)
Image.fromarray(np.uint8((n*.5+.5)*255)).save(out/'Oilskin_Normal.png')
