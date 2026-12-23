"""
The SAVE point: a star that got caught in a bottle. Every frame is put together from drawn poses, never a turned picture.
One pixel here is one of the player's own (1.5 map pixels in the Dark World, 2 in Terraria). Original art.
  python3 tools/art/save_bottle.py     writes DarkWorld/SaveBottle.png (all the frames, doubled, in the order of
                                       DarkWorld/SaveBottle.cs), and the item and the tile of SavePoints/
"""
import math, os, random
from PIL import Image
FW,FH,CX,BASE=64,62,26,59     # a frame, and where the middle of the bottle's foot is in it
PAL=dict(W=(255,255,240),L=(255,240,150),Y=(255,208,56),O=(240,142,40),D=(186,88,40))
S=dict(
# In the bottle. It sits crooked, one arm lower than the other: it was caught, it isn't a badge
rest="""
...LL......
...LLL.....
...LLLY....
...LLLY..YO
LLLLLYYYYYO
LWWLLYYYYO.
.LWLYYYYO..
..LLYYYYO..
..LYYYYYYO.
..YYYOYYOO.
..YYO..OOD.
..YO....DD.""",
left="""
..LL.......
..LLL....YO
..LLLY.YYYO
...LLYYYYO.
.LLLYYYYO..
LWWLYYYYO..
LWLLYYYYYO.
.LL.YYYYYOD
....YYO.ODD
....YYO....
....YO.....""",
right="""
......LL...
.....LLL...
LL...LLYY..
LWLLLLYYY..
.LWLLYYYYYO
..LLYYYYYYO
..LYYYYYOO.
..LYYYYO...
.LYYYYYO...
.LYOOYYO...
.YO...YOD..
......OD...""",
crouch="""
.....LL......
....LLLY.....
.LLLLLYYYYYO.
LWWLLYYYYYYYO
LLLLYYYYYYYO.
..LYYYYYYYOO.
.LYYYYYYYOOD.
.YYOOO.OODDD.""",
droop="""
...LL......
..LLLL.....
..LLLYYY...
..LLYYYYYO.
.LLLYYYYYOO
LWLYYYYYYOO
LWLYYYYYOOD
LL.YYYYYODD
L..YYOYYO.D
...YO.OYD..
...O...DD..""",
stretch="""
...L...
..LL...
..LLY..
..LLY..
.LLYYYO
LLLYYYO
LWLYYO.
LWLYYO.
.LYYYO.
.LYYYO.
.LYYYOO
.YYOYOD
.YO.ODD""",
hop="""
.....L.....
....LLY....
L...LLY...O
LL.LLLYY.YO
LWLLLYYYYYO
.LWLYYYYYO.
..LLYYYYO..
..LYYYYYO..
..LYYYYYOO.
.LYYOOYYOD.
.YYO...ODD.""",
long="""
...L...
...L...
..LL...
..LLY..
..LLY..
.LLLYO.
.LLYYO.
LLLYYYO
LWLYYYO
LWLYYO.
.LLYYO.
.LYYYO.
.LYYOO.
..YYO..
..YYO..
..YOO..
..OOD..
...D...""",
# Out of it: a size up, there's room
big="""
.....LL........
....LLLL.......
....LLLLY......
....LLLLY....YO
LLLLLLLYYYYYYYO
LWWWLLLYYYYYYO.
.LWWLLYYYYYYO..
..LLLLYYYYYO...
...LLYYYYYYO...
...LYYYYYYYOO..
..LLYYYYYYYYO..
..LYYYOOYYYOOD.
..YYO....OOODD.
..YO.......DD..""",
big2="""
........LL.....
.......LLLL....
.......LLLY....
LLL...LLLYY....
LWWLLLLLYYYY...
.LWWLLLYYYYYYYO
..LLLLYYYYYYYOO
...LLYYYYYYYOO.
...LLYYYYYYO...
...LYYYYYYYO...
..LLYYYYYYYOO..
..LYYYOOYYYOD..
..YYOO...OYOD..
..OO......ODD..""",
cheer="""
.......L.......
......LLL......
LL....LLY....YO
LLL..LLLYY..YYO
LWWLLLLLYYYYYYO
.LWWLLLYYYYYYO.
..LLLLYYYYYYO..
...LLYYYYYYO...
...LYYYYYYYO...
..LLYYYYYYYOO..
..LYYYYYYYYOO..
.LYYYOO.OYYYOD.
.YYOO.....OOOD.
.OO.........DD.""",
turn="""
...LL....
...LLL...
...LLY...
...LLYYO.
.LLLYYYOO
LWLLYYOO.
LWLYYYO..
.LLYYYO..
..LYYYO..
..LYYYOO.
..YYYYOO.
..YYOOOD.
..YO..DD.
..O......""",
edge="""
..L..
.LL..
.LLO.
.LYO.
LLYOO
LWYOO
.LYOO
.LYO.
.LYO.
.YYO.
.YYO.
.YYOD
.YOOD
..OD.""")
S={k:v.strip('\n').split('\n') for k,v in S.items()}
GLASS,GLASS2,INK=(214,240,255),(120,170,220),(18,12,34)
IN=(43,36,84)
WARM=(((132,98,84),(84,62,92)),((152,112,84),(100,74,92)))      # the light it throws on the glass: calm, and with someone near
CORK=dict(A=(246,206,150),C=(222,172,118),D=(164,108,84))
CORKS=dict(
up="""
AAAAAAA
CCCCCDD
CCCCCDD
CCCCCDD
CCCCCDD""",
lean="""
.....AA.
...AACCD
.AACCCCD
ACCCCCDD
.CCCCDD.
.CCDDD..
..DD....""",
side="""
CCCCCA
CCCCCA
CCCCCA
CCCCCA
CCCCDA
DDDDDA
DDDDDA""",
crook="""
....AAA.
.AAACCD.
ACCCCDD.
CCCCCDD.
.CCCDD..
..CDD...""")
CORKS={k:v.strip('\n').split('\n') for k,v in CORKS.items()}
JAR=[4,3,3,5,6,7,8,9,9,9,9,9,9,9,9,9,9,8,7]      # half widths, the lip to the foot
TOP=1-len(JAR)

class F:
    def __init__(s): s.im=Image.new('RGBA',(FW,FH)); s.p=s.im.load(); s.power=1.; s.at=(0,-8)
    def dot(s,x,y,c,a=1.):
        x,y=int(x)+CX,int(y)+BASE
        if 0<=x<FW and 0<=y<FH:
            o=s.p[x,y]
            if a>=1 or o[3]==0: s.p[x,y]=tuple(c)+(round(255*min(1,a)),)
            else: s.p[x,y]=tuple(int(o[i]+(c[i]-o[i])*a) for i in range(3))+(max(o[3],round(255*a)),)

def star(f,pose,cx,cy,line=None,flip=False,white=False):
    rows=S[pose]; w=len(rows[0]); h=len(rows); px={}
    for j,r in enumerate(rows):
        assert len(r)==w,(pose,j,len(r))
        for i,ch in enumerate(r):
            if ch!='.': px[cx-w//2+(w-1-i if flip else i),cy-h//2+j]=PAL['W' if white else ch]
    if line:
        for (x,y) in px:
            for a,b in((1,0),(-1,0),(0,1),(0,-1)):
                if (x+a,y+b) not in px: f.dot(x+a,y+b,line)
    for (x,y),c in px.items(): f.dot(x,y,c)

def spans(): return [(j-len(JAR)+0,w) for j,w in enumerate(JAR)]
def back(f,at,lit):
    """The outline and the inside, a little warm right round the star."""
    sp=dict(spans())
    for y,w in sp.items():
        for x in range(-w,w+1):
            for a,b in((1,0),(-1,0),(0,1)):
                if abs(x+a)>sp.get(y+b,-1): f.dot(x+a,y+b,INK)
    for y,w in sp.items():
        for x in range(-w+1,w):
            d=math.hypot(x-at[0],(y-at[1])*1.03) if at else 99
            f.dot(x,y,WARM[lit][0] if d<6.3 else WARM[lit][1] if d<8.4 else IN)
def glass(f,at,open_=False):
    """The front of it: a pale left edge, one highlight, the right side darker."""
    sp=dict(spans())
    for y,w in sp.items():
        for s in(-1,1):
            c=GLASS if s<0 else GLASS2
            f.dot(s*w,y,c)
            for q in(y-1,y+1):
                if sp.get(q,99)<w:
                    for x in range(sp[q]+1 if q<y else sp[q],w): f.dot(s*x,y,c)
    for x in range(-7,8): f.dot(x,0,GLASS if x<1 else GLASS2); f.dot(x,1,INK)
    for x in range(-4,5):
        f.dot(x,TOP,GLASS if x<2 else GLASS2)
        if open_: f.dot(x,TOP-1,INK)
    if open_:
        for x in range(-2,3): f.dot(x,TOP,(24,20,54))
    for x,y in((-7,-11),(-7,-10),(-7,-9),(-7,-8),(-6,-12)): f.dot(x,y,(255,255,255))
    for x,y in((7,-4),(7,-3),(6,-2)): f.dot(x,y,GLASS2)

def lid(f,x,y,how='up'):
    """The cork: y is its bottom row, how it's turned is a drawing of its own ('-' in front: the other way round)."""
    flip=how[0]=='-'; rows=CORKS[how.strip('-')]; w=len(rows[0]); px={}
    for j,r in enumerate(rows):
        for i,ch in enumerate(r):
            if ch!='.': px[x-w//2+(w-1-i if flip else i),y-len(rows)+1+j]=CORK[ch]
    for (a,b) in px:
        for q,r in((1,0),(-1,0),(0,1),(0,-1)):
            if (a+q,b+r) not in px: f.dot(a+q,b+r,INK)
    for (a,b),c in px.items(): f.dot(a,b,c)

def mote(f,x,y,k):
    """k 0-1: a cross, a dot, gone."""
    x,y=round(x),round(y)
    if k<.35:
        for a,b in((1,0),(-1,0),(0,1),(0,-1)): f.dot(x+a,y+b,PAL['Y'])
        f.dot(x,y,PAL['W'])
    elif k<.75: f.dot(x,y,PAL['L'])
    elif k<1: f.dot(x,y,PAL['O'])
def motes(f,k,n,wide,y0,high,seed=1):
    r=random.Random(seed)
    for _ in range(n):
        a,s,v=r.random(),r.choice((-1,1))*r.uniform(.55,1),r.random(); q=(k+a)%1
        mote(f,s*wide+math.sin((q+v)*6.28)*1.4,y0-q*high,q)

def idle(i,n=32):
    """Nobody near: it hangs there and looks out, one way and then the other, with all of itself."""
    k=i/n; f=F(); y=-8-round(math.sin(k*2*math.pi)*1.)
    f.at=(0,y); f.power=.85+.15*math.sin(k*2*math.pi)
    lid(f,0,CK); back(f,f.at,0); star(f,'left' if 6<=i<13 else 'right' if 19<=i<26 else 'rest',0,y); glass(f,f.at)
    motes(f,k,2,10,-17,13); return f
CK=TOP     # the cork's bottom row when it's in
NEAR=[('rest',0,-8,0),('crouch',0,-5,0),('crouch',0,-5,0),('stretch',0,-10,1),('stretch',0,-10,1),('rest',0,-8,0),('crouch',0,-5,0),('crouch',0,-5,0),
      ('stretch',0,-10,1),('stretch',0,-10,1),('right',0,-8,0),('right',0,-8,0),('hop',0,-9,0),('hop',0,-9,0),('rest',0,-8,0),('hop',0,-9,0),('hop',0,-9,0),('rest',0,-8,0)]
def near(i,n=18):
    p,x,y,bump=NEAR[i]; f=F(); f.at=(x,y); f.power=1.35
    lid(f,0,CK-bump); back(f,f.at,1); star(f,p,x,y); glass(f,f.at)
    motes(f,i/n,4,11,-16,16,3); return f
def away(i,n=12):
    """You've walked off: it sinks, and picks itself up."""
    f=F(); f.at=(0,[-8,-7,-6,-6,-6,-6,-6,-6,-6,-6,-7,-8][i]); f.power=1.2-.05*i
    lid(f,0,CK); back(f,f.at,0); star(f,'left' if i==0 else 'droop' if i<10 else 'rest',*f.at); glass(f,f.at); return f
#      star pose, x, y, flip | cork x, y, how
USE=[('crouch',0,-5,0,0,CK,'up'),('crouch',0,-5,0,0,CK,'up'),('stretch',0,-10,0,0,CK-1,'up'),
     ('long',0,-20,0,3,-32,'lean'),('long',0,-32,0,8,-37,'side'),('big',0,-39,0,12,-39,'side'),('big',0,-41,0,15,-39,'-lean'),
     ('cheer',0,-42,0,17,-37,'up'),('cheer',0,-42,0,19,-33,'lean'),('cheer',0,-42,0,20,-28,'side'),('big',0,-41,0,21,-22,'side'),
     ('turn',0,-41,0,21,-15,'-lean'),('edge',0,-41,0,21,-8,'up'),('turn',0,-41,1,21,-2,'lean'),('big2',0,-41,1,21,-1,'up'),
     ('turn',0,-41,0,20,-6,'lean'),('edge',0,-41,0,18,-12,'side'),('turn',0,-41,1,17,-18,'side'),('big',0,-41,0,15,-24,'-lean'),
     ('cheer',0,-40,0,14,-29,'up'),('big',0,-38,0,12,-32,'lean'),('long',0,-30,0,10,-34,'side'),('long',0,-18,0,7,-34,'-lean'),
     ('crouch',0,-5,0,4,-30,'-lean'),('crouch',0,-5,0,1,-23,'lean'),('rest',0,-8,0,0,CK+1,'crook'),('rest',0,-9,0,0,CK+1,'crook'),
     ('rest',0,-8,0,0,CK+1,'crook'),('rest',0,-8,0,0,CK-1,'up'),('rest',0,-8,0,0,CK,'up')]
def use(i):
    p,x,y,fl,lx,ly,how=USE[i]; f=F(); inside=y>-15; f.at=(x,y); on=i<3 or i>24
    f.power=[1.2,1.2,1.6][i] if i<3 else 2.1 if i<11 else 1.6 if i<24 else 1.2
    if on: lid(f,lx,ly,how)
    back(f,f.at if inside else None,1)
    if inside: star(f,p,x,y)
    elif y>-28: star(f,p,x,y,INK,fl)      # half out: the glass is in front of the rest
    glass(f,f.at,not on)
    if -28<y<=-15:      # what's past the lip is in front of it
        g=F(); star(g,p,x,y,INK,fl)
        for a in range(FW):
            for b in range(BASE+TOP+1):
                if g.p[a,b][3]: f.p[a,b]=g.p[a,b]
    elif not inside: star(f,p,x,y,INK,fl,white=(i==7))
    if not on: lid(f,lx,ly,how)
    if 7<=i<=10:    # rays, in steps
        r0=[10,12,14,16][i-7]; ln=[3,3,2,1][i-7]
        for a in range(8):
            t=a*math.pi/4+math.pi/8
            for q in range(ln): f.dot(round(math.cos(t)*(r0+q)),y+round(math.sin(t)*(r0+q)),PAL['W' if q<2 else 'Y'])
    if 8<=i<=24:
        r=random.Random(5)
        for _ in range(9):
            q=(i-8-r.randint(0,6))/11; sx=r.uniform(-15,15); v=r.uniform(12,30)
            if 0<=q<1: mote(f,sx*(.5+q*.6),-40+q*v,q)
    return f


ICON="""
.....KKKKKK.....
.....KaaaaK.....
.....KcccdK.....
....KgggGGGK....
...KgnnnnnnGK...
..KgnnwLwnnnGK..
.KgnnwLLLwnnnGK.
.KgnwwLLYwYOnGK.
.KgWLLLYYYOwnGK.
.KgWwLWYYOwwnGK.
.KgnwwLYYOwwnGK.
.KgnwLYYYYOwnGK.
.KgnwLYwwODwnGK.
..KgnnwwwwnnGK..
..KgggggGGGGGK..
...KKKKKKKKKK...""".strip('\n').split('\n')
CLIPS=((idle,32),(near,18),(away,12),(use,30)); ACROSS=8

def bake(root):
    frames=[clip(i).im for clip,n in CLIPS for i in range(n)]
    sheet=Image.new('RGBA',(FW*ACROSS,FH*-(-len(frames)//ACROSS)))
    for n,im in enumerate(frames): sheet.paste(im,(n%ACROSS*FW,n//ACROSS*FH))
    sheet.resize((sheet.width*2,sheet.height*2),0).save(os.path.join(root,'DarkWorld/SaveBottle.png'))
    small=dict(PAL,K=INK,a=CORK['A'],c=CORK['C'],d=CORK['D'],g=GLASS,G=GLASS2,n=IN,w=WARM[0][0])
    icon=Image.new('RGBA',(16,16))
    for y,row in enumerate(ICON):
        assert len(row)==16,(y,row)
        for x,ch in enumerate(row):
            if ch!='.': icon.putpixel((x,y),small[ch]+(255,))
    icon=icon.resize((32,32),0); icon.save(os.path.join(root,'SavePoints/SavePoint.png'))
    # The tile is only seen while it's being placed: 2 x 2 with Terraria's gaps
    tile=Image.new('RGBA',(36,36))
    for y in(0,1):
        for x in(0,1): tile.paste(icon.crop((x*16,y*16,x*16+16,y*16+16)),(x*18,y*18))
    tile.save(os.path.join(root,'SavePoints/SavePointTile.png'))

if __name__=='__main__': bake(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..'))
