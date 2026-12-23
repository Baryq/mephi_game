from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
out=Path(__file__).resolve().parents[1]/"Assets/Resources/Surfaces"
fontpath="C:/Windows/Fonts/arialbd.ttf"
def font(n): return ImageFont.truetype(fontpath,n)
im=Image.new("RGB",(512,768),(232,223,199)); d=ImageDraw.Draw(im)
d.rectangle((0,0,512,112),fill=(34,65,112))
d.text((20,12),"ПОБЕДА!",font=font(54),fill=(246,235,207))
d.text((20,69),"70 ЛЕТ",font=font(32),fill=(235,201,146))
d.text((22,128),"МИФИСТСКИЙ ПОЛК",font=font(23),fill=(35,65,109))
for i in range(6):
    y=175+i*83
    d.rectangle((22,y,142,y+70),fill=(115+i*4,107+i*4,92+i*3))
    d.ellipse((63,y+8,98,y+43),fill=(167,153,126))
    d.polygon([(43,y+68),(56,y+42),(105,y+42),(124,y+68)],fill=(74,76,68))
    for j in range(4):
        d.rectangle((156,y+8+j*14,480-(j%3)*26,y+11+j*14),fill=(104,100,86))
d.rectangle((0,699,512,768),fill=(143,40,33))
d.text((20,715),"9 МАЯ",font=font(32),fill=(247,230,197))
im.save(out/"mefi_notice_color.jpg",quality=95)
im=Image.new("RGB",(768,512),(133,94,63)); d=ImageDraw.Draw(im)
for y in range(0,512,18):
    for x in range(0,768,18):
        c=((x*7+y*3)%17)-8
        d.rectangle((x+1,y+1,x+16,y+16),fill=(136+c,96+c,65+c))
d.polygon([(40,490),(170,346),(261,298),(249,210),(306,130),(435,102),(502,144),(545,206),(594,251),(548,272),(550,316),(508,330),(489,391),(605,490)],fill=(178,132,88))
d.line([(249,210),(306,130),(435,102),(502,144),(545,206),(594,251),(548,272),(550,316),(508,330),(489,391)],fill=(75,54,42),width=7)
for a in (0,60,120):
    layer=Image.new("RGBA",im.size); ld=ImageDraw.Draw(layer)
    ld.ellipse((110,90,360,172),outline=(218,190,144),width=4)
    layer=layer.rotate(a,center=(235,131),resample=Image.Resampling.BICUBIC)
    im=Image.alpha_composite(im.convert("RGBA"),layer).convert("RGB")
d=ImageDraw.Draw(im); d.ellipse((222,118,248,144),fill=(158,42,30))
im.save(out/"mefi_mural_color.jpg",quality=95)

# Stylized gallery for the hall walls.
import random
rng=random.Random(67)
im=Image.new("RGB",(1024,512),(87,42,29)); d=ImageDraw.Draw(im)
d.rectangle((7,7,1016,504),outline=(172,112,64),width=12)
d.text((512,36),"НАУЧНЫЕ ШКОЛЫ МИФИ",font=font(32),anchor="mm",fill=(224,187,115))
for j in range(2):
    for i in range(5):
        x=30+i*194; y=66+j*216
        d.rectangle((x,y,x+170,y+193),fill=(209,187,143),outline=(126,94,58),width=3)
        d.rectangle((x+15,y+12,x+155,y+151),fill=(221,214,190))
        cx=x+85; cy=y+63
        d.ellipse((cx-37,cy-41,cx+37,cy+43),fill=(164,158,143),outline=(82,79,71),width=2)
        d.polygon([(cx-60,y+148),(cx-41,cy+40),(cx-15,cy+29),(cx+15,cy+29),(cx+42,cy+40),(cx+60,y+148)],fill=(91,91,85))
        d.polygon([(cx-17,cy+32),(cx,cy+63),(cx+17,cy+32)],fill=(207,201,181))
        for k in range(14):
            xx=cx-32+k*5
            d.line((xx,cy-29+rng.randrange(-5,5),xx+4,cy-23+rng.randrange(-4,4)),fill=(98,95,84),width=1)
        for dx in (-15,15):
            d.line((cx+dx-7,cy-4,cx+dx+6,cy-3),fill=(72,70,62),width=3)
        d.line((cx,cy-1,cx-3,cy+12,cx+4,cy+13),fill=(93,89,77),width=2)
        d.line((cx-9,cy+23,cx+9,cy+23),fill=(84,79,69),width=2)
        d.text((cx,y+171),"Научная школа",font=font(14),anchor="mm",fill=(67,56,40))
im.save(out/"mefi_gallery_color.jpg",quality=94)
