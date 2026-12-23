"""
Bone Choir's rooms as the game draws them (TheatreSkin in BoneChoir.cs), without the game: to look at a room while it's being made.
"""
import os, sys
from PIL import Image, ImageDraw
import bone_choir_rooms as R
T=20
h=lambda s: tuple(int(s[i:i+2],16) for i in (1,3,5))+(255,)
WALL=dict(paper='#1b2450',print='#222d60',rail='#5a72bd',railD='#34447f',panel='#232e63',groove='#151c40',lip='#3d4f92',skirt='#2b3973',)
BOARDS=dict(Blue=('#5c5880','#4c496d','#666290'),Green=('#5c6a68','#4c5957','#677673'),Pink=('#6b5a78','#5a4b67','#776586'))
WINE=dict(edge='#2c0c1c',trim='#bb8470',trimD='#84504f',band='#561b35',knot='#8a3f56',line='#96475f',fill='#7a2a46',fleck='#6d243e')
def hash_(a,b): return (a*7349+b*9151+a*b*31)%997
H=108
def render(rows,hue,flecks=True):
    by=R.HUES[hue]; pal={}
    for k,v in WALL.items():
        # (A pink wall goes further to violet, away from the carpet)
        t=Image.new('RGBA',(1,1),h(v)); pal[k]=R.turned(t,62 if by==92 else by).getpixel((0,0))
    pal.update(zip(('board','seam','boardL'),map(h,BOARDS[hue]))); pal.update({k:h(v) for k,v in WINE.items()})
    w=max(map(len,rows)); n=len(rows); at=lambda x,y: rows[min(max(y,0),n-1)][min(max(x,0),w-1)]
    plain=lambda c: c=='r' or c.isdigit()
    rug=lambda x,y: (lambda a,b: plain(at(a,b)) or at(a,b) not in '#.' and sum(map(plain,(at(a-1,b),at(a+1,b),at(a,b-1),at(a,b+1))))>1)(x//T,y//T)
    floor=lambda x,y: at(x//T,y//T)!='#'
    im=Image.new('RGBA',(w*T,n*T),(0,0,0,255)); px=im.load()
    # tops of the floor, column by column; a doorway two wide goes by what's beside it
    top=[next((y for y in range(n) if rows[y][x]!='#'),None) for x in range(w)]
    foot=list(top)
    for x in range(1,w-2):
        if top[x] is not None and top[x-1] and top[x]<top[x-1]:
            e=x
            while e<w and top[e] is not None and top[e]<top[x-1]: e+=1
            if e-x<=4:
                for i in range(x,e): foot[i]=top[x-1]
    for x in range(w*T):
        c=x//T
        if foot[c] is None: continue
        f=foot[c]*T
        for y in range(max(0,f-H),f):
            u=f-1-y                      # up from the floor
            if u<4: k='skirt' if u<3 else 'lip'
            elif u<34:
                q=x%44; v=u-4
                k='panel'
                if q in(0,1): k='groove'
                elif q in(5,38) and 5<=v<=24 or v in(5,24) and 5<=q<=38: k='groove'
                elif q==39 and 5<=v<=24 or v==4 and 5<=q<=39: k='lip'
            elif u<37: k='railD' if u==34 else 'rail'
            elif u<42: k='groove' if (x//3)%3==2 else 'railD'
            elif u==42: k='rail'
            elif u<H-5:
                gx=x%34; r=(u-46)//26; gx=(x+(17 if r%2 else 0))%34; gy=(u-46)%26
                b=['..#..','.###.','#.#.#','#####','.#.#.']
                k='print' if 0<=25-gy<5 and gx<5 and b[25-gy][gx]=='#' or (x%17==9 and gy in(3,4,5)) else 'paper'
            else: k='rail' if u==H-3 else 'railD'
            px[x,y]=pal[k]
        # where the wall stops there's a post
        for d in (-1,1):
            e=c+d
            if (e<0 or e>=w): continue
            if foot[e] is None or abs((foot[e] or 0)-foot[c])>0 :
                o=x%T if d<0 else T-1-x%T
                if o<6:
                    for y in range(max(0,f-H),f): px[x,y]=pal['rail' if o==1 else 'groove' if o in(0,5) else 'railD']
    for y in range(n*T):
        for x in range(w*T):
            if not floor(x,y): continue
            if rug(x,y):
                d=next((d for d in range(1,11) if not all(rug(x+a*d,y+b*d) for a in(-1,0,1) for b in(-1,0,1))),11)
                # corners lose a pixel or two
                k='edge' if d==1 else 'trim' if d==2 else 'trimD' if d==3 else 'band' if d<9 else 'line' if d==9 else 'fill'
                if k=='band':
                    s=(x+y if d==6 else x-y)%12
                    m=(x+2*y)%14
                    hz=not(rug(x,y+d) and rug(x,y-d)); s=(x if hz else y)%12
                    if s+abs(d-6)<=2 or s-abs(d-6)>=10: k='knot'
                if k=='fill':
                    cx,cy=x//31,y//27; q=hash_(cx+3,cy+1)
                    if q%5<2:
                        ox,oy=q%19,q%17; b=(['..##','..#.','###.','##..'] if q%2 else ['#..#','####','#..#'])
                        i,j=x%31-ox,y%27-oy
                        if 0<=j<len(b) and 0<=i<4 and b[j][i]=='#': k='fleck'
                px[x,y]=pal[k]
            else:
                r=y//9; off=hash_(r,5)%120; k='board'
                if y%9==8: k='seam'
                elif (x+off)%(97+r*7%31)==0: k='seam'
                elif y%9==0 and hash_((x+off)//(97+r*7%31),r)%3==0: k='boardL'
                px[x,y]=pal[k]
                # the floor's own edge, over nothing
                if not floor(x,y+4): px[x,y]=pal['skirt'] if floor(x,y+1) else pal['groove']
    return im
def half(p): m=Image.open(p).convert('RGBA'); return m.resize((m.width//2,m.height//2),0)
class Room:
    def __init__(s,rows,hue): s.im=render(rows,hue); s.P=f'{R.OUT}/{hue}/'
    def put(s,m,x,b):
        x,y=round(x-m.width/2),round(b-m.height); s.im.paste(m,(x,y),m)
    def hang(s,n,x,b): s.put(half(s.P+n+'.png'),x,b)
    def stand(s,n,x,b,k=0,of=2): m=half(s.P+n+'.png'); w=m.width//of; s.put(m.crop((k*w,0,k*w+w,m.height)),x,b)
    def foe(s,n,x,b,flip=False):
        m=half(f'{R.OUT}/../../Foes/BoneChoir/{n}.png'); m=m.crop((0,0,m.width,m.height//4)); s.put(m.transpose(0) if flip else m,x,b)
    def you(s,x,b): ImageDraw.Draw(s.im).rectangle([x-9,b-38,x+9,b-1],fill=(255,210,60))
    def save(s,p): s.im.convert('RGB').resize((s.im.width*2,s.im.height*2),0).save(p)
