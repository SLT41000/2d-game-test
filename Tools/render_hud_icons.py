from pathlib import Path
from PIL import Image
root = Path(__file__).resolve().parents[1] / 'Assets/Emberwatch/Resources/Emberwatch'
for name, rows, base in [('hud-heart',['........','.##.##..','#######.','#######.','.#####..','..###...','...#....','........'],'#ff999b'),('hud-ember',['....#...','...##...','..###.#.','.######.','.###o##.','.##ooo#.','..#oo#..','...##...'],'#ffb750')]:
    im=Image.new('RGBA',(8,8)); p=im.load(); assert p is not None
    from PIL import ImageColor
    for y,row in enumerate(rows):
        for x,c in enumerate(row):
            if c!='.': p[x,y]=ImageColor.getcolor('#ffead0' if c=='o' else base,'RGBA')
    im.resize((32,32),Image.Resampling.NEAREST).save(root/(name+'.png'))
