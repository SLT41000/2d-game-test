"""Original Ashen Causeway scenery. Rebuild with Pillow; no external artwork."""
from PIL import Image,ImageDraw
from pathlib import Path
import random,math,re,uuid
root=Path(__file__).resolve().parents[1]/'Assets/Emberwatch/Resources/Emberwatch'
def canvas(w,h):
 global im,d
 im=Image.new('RGBA',(w,h)); d=ImageDraw.Draw(im)
def save(name):
 # A shared weathered-indigo material ramp. Detail falls away with depth.
 if name=='story-wharves':
  for x in (48,198,410,731,882):
   for k in range(4,39,6): d.line((x+k,67,x+k,90),fill='#444e60')
   for k in range(2,27,6): d.line((x+8+k,55,x+k,62),fill='#586175')
   d.line((x-2,64,x+41,64),fill='#697182'); d.rectangle((x+28,72,x+34,78),fill='#384657'); d.line((x+31,72,x+31,78),fill='#566072')
  for x in (115,345,629,816):
   for y in (48,62,81): d.line((x-1,y,x+5,y+1),fill='#747887')
   d.line((x+3,46,x+38,28),fill='#737887'); d.ellipse((x+36,25,x+42,31),outline='#3c495b')
 if name=='story-boat':
  d.polygon([(38,10),(42,16),(50,22),(59,28),(69,32),(58,34),(40,34)],fill='#aaa09c',outline='#566071')
  d.polygon([(40,14),(43,21),(49,26),(56,30),(42,29)],fill='#8b8991'); d.line((41,31,55,32,65,31),fill='#c0b1a1')
  d.polygon([(46,22),(50,25),(48,28),(44,25)],fill='#757786');d.line((45,24,47,26),fill='#b2a59c')
  d.line((22,44,41,46,69,46,82,42),fill='#5d6371');d.line((27,47,47,48,73,47),fill='#485366');d.line((43,32,57,32,60,34),fill='#a39791')
  for x in (29,37,65,74): d.line((x,42,x+1,45),fill='#454858')
  d.line((32,39,35,26,36,13),fill='#656879');d.line((33,36,36,36),fill='#85828a'); d.line((34,33,36,33),fill='#85828a')
 p=root/(name+'.png'); im.save(p); meta=Path(str(p)+'.meta')
 if not meta.exists(): meta.write_text(re.sub(r'(?m)^guid: .*','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'emberwatch/scenery/'+name).hex,(root/'bay.png.meta').read_text()))
r=random.Random(414); canvas(640,480)
# Dithered twilight and an offshore bank of fog lit from beyond the bay.
stops=[(0,(18,27,51)),(95,(44,51,82)),(200,(103,86,111)),(292,(181,135,142)),(323,(99,113,135)),(380,(48,76,98)),(479,(20,41,64))]; px=im.load(); assert px is not None
for y in range(480):
 a,b=next((a,b) for a,b in zip(stops,stops[1:]) if a[0]<=y<=b[0]); t=(y-a[0])/(b[0]-a[0]); col=[a[1][k]*(1-t)+b[1][k]*t for k in range(3)]
 for x in range(640): px[x,y]=tuple(int(v+((x%2)^(y%2))*.8) for v in col)+(255,)
for _ in range(170):
 x=r.randrange(640);y=r.randrange(174);d.point((x,y),fill='#9293ac')
d.ellipse((390,116,432,158),fill='#dcc4bb');d.ellipse((401,113,430,141),fill='#cec0be')
for x,y,w in [(355,138,60),(399,141,54),(104,168,79),(211,156,47),(445,156,62)]:
 d.polygon([(x,y+2),(x+9,y),(x+w//2,y),(x+w//2+4,y-1),(x+w,y),(x+w-8,y+2)],fill='#82758b')
for n,c,base,amp in [(0,'#776f8b',254,25),(1,'#696c84',272,19),(2,'#57677c',291,15)]:
 pts=[(x,int(base+amp*math.sin(x*.016+n)+8*math.sin(x*.044+n))) for x in range(-4,646,4)];d.polygon(pts+[(644,309),(-4,309)],fill=c)
for _ in range(750):
 x=r.randrange(640);y=r.randrange(311,480);d.line((x,y,x+r.randrange(2,20),y),fill=r.choice(['#597689','#657e90','#657d90']) if y<355 else '#395c72')
save('story-sky');canvas(960,128)
# Empty tidal wharves: crane, sagging lines and roofed net sheds.
for x in range(0,960,8):
 y=93+r.randrange(-2,3);d.rectangle((x,y,x+9,98),fill='#485568')
 if x%24==0:d.rectangle((x,98,x+2,123),fill='#465467')
for x in [48,198,410,731,882]:
 d.rectangle((x,64,x+40,93),fill='#495569');d.polygon([(x-5,65),(x+9,53),(x+30,53),(x+46,65)],fill='#424e62');d.rectangle((x+14,72,x+22,93),fill='#34465b');d.line((x+2,69,x+38,69),fill='#657080')
for x in [115,345,629,816]:
 d.rectangle((x,44,x+4,95),fill='#465269');d.line((x+2,48,x+41,27),fill='#465269',width=4);d.line((x+3,66,x+35,31),fill='#536175',width=2);d.line((x+40,28,x+40,59),fill='#526177');d.arc((x+37,56,x+44,65),0,175,fill='#526177');d.line((x+1,45,x-22,92),fill='#637082')
save('story-wharves');canvas(96,56)
# A waiting fishing boat, with patched canvas and an unlit cabin.
d.polygon([(7,39),(21,42),(80,41),(91,36),(80,49),(25,50)],fill='#263e51');d.line((12,40,80,42,89,38),fill='#839196',width=2);d.rectangle((42,32,58,40),fill='#445969');d.rectangle((46,34,51,38),fill='#263e51');d.line((37,8,37,42),fill='#344b60',width=2);d.polygon([(39,11),(40,33),(64,33)],fill='#859097');d.polygon([(41,21),(43,28),(48,28)],fill='#657583');d.line((35,12,17,39),fill='#627382');d.line((38,10,72,41),fill='#637686');d.line((22,53,79,53),fill='#516e7e');save('story-boat');canvas(16,16);d.ellipse((1,1,14,14),fill=(255,182,87,30));d.ellipse((4,4,11,11),fill=(255,186,101,90));d.rectangle((7,6,9,9),fill='#ffdb92');save('story-lamp');canvas(448,48)
for x in range(-8,448,5):
 h=int(6+18*(1+math.sin(x*.039))/2)+r.randrange(9);d.polygon([(x-5,48),(x-9,48-h),(x+5,48)],fill=r.choice(['#142938','#193042','#1b3343']));
 if x%3==0:d.line((x,48,x+5,43-h),fill='#20394a',width=2);d.line((x+5,43-h,x+6,38-h),fill='#263b48',width=2)
save('story-reeds')
