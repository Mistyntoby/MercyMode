"""
Everybody in The Hoard (DarkWorld/Foes/Hoard/*.png), in the player's own pixels: one of theirs is 1.5 map pixels, saved at 3x.
Calm, calm, riled, riled. Riled is the same stance: the face, one arm and one prop change, and the feet stay put.

  python3 tools/art/hoard_cast.py [preview.png]
"""
import os, sys
from darkart import *
from small import Draw, K

OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Foes/Hoard')
TAN, COP, SIL, HAT = ('#dcae68', '#a06a48'), ('#f08c50', '#a84c30'), ('#eef2ff', '#a4b0d8'), ('#54407c', '#30244c')
BLU, PIN, GOL = ('#5470d8', '#33438c'), ('#ff9cb0', '#d0607c'), ('#ffcc48', '#b07028')
RED, GLA, CRK, SKI = ('#f04058', '#9c1c44'), ('#d0f0f8', '#78a8d8'), ('#e0b070', '#a06a40'), ('#ffb8a8', '#d8786c')
GRE, BRA = ('#30a080', '#18584c'), ('#d8b048', '#8c6428')
PUR, WOO, WHI = ('#9050bc', '#4c2878'), ('#c47c44', '#7c4030'), ('#ffffff', '#c0b0d8')


def disc(p, x, y, a, b, col, line=K):
    """Round, or nearly."""
    q = Pix(p.p.w, p.p.h)
    for j in range(q.h):
        for i in range(q.w):
            if ((i + .5 - x) / a) ** 2 + ((j + .5 - y) / b) ** 2 <= 1:
                q.dot(i, j, col)
    if line:
        q.outline(line)
    p.p.im.alpha_composite(q.im)


def shaded(p, x, y, a, b, mat, by=(-1.6, -1.2), line=K):
    """The same with its shade low on the right, in one piece."""
    q = Pix(p.p.w, p.p.h)
    for j in range(q.h):
        for i in range(q.w):
            if ((i + .5 - x) / a) ** 2 + ((j + .5 - y) / b) ** 2 <= 1:
                q.dot(i, j, mat[0] if ((i + .5 - x - by[0]) / a) ** 2 + ((j + .5 - y - by[1]) / b) ** 2 <= 1 else mat[1])
    if line:
        q.outline(line)
    p.p.im.alpha_composite(q.im)


def art(p, x, y, rows, /, **pal):
    p.p.art(x, y, rows, dict(k=K, w='#ffffff', **pal))


def tint(p, *mats):
    """The line round the outside takes the darkest tone of what it goes round. mats: (line, the tones it belongs to...)"""
    im = p.p.im; src = im.copy(); w, h = im.size; rgb = lambda c: tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) + (255,); k = rgb(K)
    of = {rgb(c): rgb(m[0]) for m in mats for c in m[1:]}
    at = lambda x, y: src.getpixel((x, y)) if 0 <= x < w and 0 <= y < h else (0, 0, 0, 0)
    for y in range(h):
        for x in range(w):
            if at(x, y)[:3] != k[:3] or not at(x, y)[3]:
                continue
            near = [at(x + a, y + b) for a, b in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, 1), (1, -1), (-1, -1))]
            if not any(q[3] == 0 for q in near[:4]):
                continue
            hits = [of[q] for q in near if q in of]
            if hits:
                im.putpixel((x, y), max(hits, key=hits.count))


def silver(f):
    """Mr. Silver: a silver coin on top, ninety-eight coppers underneath, one coat."""
    riled, u = f >= 2, f % 2
    p = Draw(28, 40); y = 0 if riled else u
    # what he stands on
    for x in (8, 16):
        for i in range(3):
            p.box(x - i % 2, 32 + i * 2, 7, 2, K); p.box(x - i % 2, 32 + i * 2, 6, 1, COP[0])
        p.box(x - 1, 37, 8, 1, K)
    # neck: more of them
    p.box(9, 17 + y, 9, 4, K); p.box(10, 17 + y, 7, 1, COP[0]); p.box(10, 19 + y, 7, 1, COP[1])
    # the coat
    p.shape([(8, 20 + y), (12, 18 + y), (15, 21 + y), (17, 18 + y), (21, 20 + y), (22, 25), (22, 33), (15, 32), (14, 34), (5, 33), (6, 25)], TAN[0])
    p.fill([(18, 21 + y), (21, 20 + y), (22, 25), (22, 33), (18, 33), (19, 27)], TAN[1]); p.path([(12, 19 + y), (14, 23 + y)], TAN[1]); p.path([(17, 19 + y), (15, 23 + y)], K)
    if riled:
        # it's come open, and they're all awake
        p.shape([(13, 22), (16, 22), (19, 27), (19, 33), (11, 33), (11, 27)], K, line=None)
        for x, yy in ((13, 23), (15, 26 - u), (13, 28 + u), (16, 30), (12, 31)):
            p.box(x, yy, 3, 2, COP[0]); p.dots('#ffffff', (x, yy), (x + 2, yy))
    else:
        p.path([(15, 24), (14, 28), (14, 33)], TAN[1]); p.dots(K, (11, 26))
        # one of them would like to see
        p.box(14, 28, 4, 3, K); p.box(15, 28, 3, 2, COP[0]); p.dots('#ffffff', (15, 28 + u)); p.dots('#ffffff', (17, 28 + u))
    # arms: one in its pocket; the other holds on to the hat, or lets it go
    p.limb([(20, 22 + y), (23, 25), (23, 28)], 4, 3.4, (TAN[1], TAN[1])); p.box(21, 30, 5, 4, K); p.box(22, 30, 3, 1, COP[0]); p.box(22, 32, 3, 1, COP[0])
    if not riled:
        p.limb([(8, 22 + y), (5, 25), (5, 28)], 4, 3.2, TAN); p.box(3, 30, 5, 4, K); p.box(4, 30, 3, 1, COP[0]); p.box(4, 32, 3, 1, COP[0])
    else:
        p.limb([(8, 22), (5, 26), (8, 28)], 4, 3.2, TAN)
        p.box(7, 26, 5, 5, K); p.box(8, 27, 3, 1, COP[0]); p.box(8, 29, 3, 1, COP[0])
    # (his head's a size too big for the coat, which is two lower)
    im = p.p.im.copy(); p.p.im.paste((0, 0, 0, 0), (0, 0, p.w, p.h)); p.p.im.alpha_composite(im, (0, 2))
    # the coin he is, turned a little: its edge is the back of his head. Three marks: two eyes, a smirk with a copper tooth
    cy = 13 + y
    disc(p, 12, cy, 7, 7.4, SIL[0]); disc(p, 15.5, cy, 7, 7.4, SIL[1]); disc(p, 12, cy, 7, 7.4, SIL[0], None)
    p.path([(18, 9 + y), (19, 12 + y), (19, 15 + y), (17, 18 + y)], '#6a76a8')
    for yy in (11, 14, 17): p.box(20, yy + y, 2, 1, '#6a76a8')
    if riled:
        art(p, 6, 10, ['kk..kkk...', 'ckk.ckkk..', '..........', '..........', '.kkkkkkk..', '.wkckwkw..', '.kkkkkkk..'], c=COP[0])
    else:
        art(p, 6, 10 + y, ['kk..kkk...', 'wk..wkk...', 'wk..wkk...', '..........', '.......k..', 'kkkkkckk..', '.....c....'], c=COP[0])
    h = -u if riled else y
    p.slab(8, 1 + h, 12, 7, HAT[0]); p.box(16, 2 + h, 3, 3, HAT[1]); p.box(9, 5 + h, 10, 1, COP[0]); p.slab(4, 6 + h, 20, 3, HAT[0]); p.box(12, 7 + h, 11, 1, HAT[1])
    return p


# four steps for a big material, two or three for a small one, and the light comes from the upper left
GUARD = {'1': '#f0baba', '2': '#e892a1', '3': '#c25e78', '4': '#843452', 'a': '#6c84bc', 'b': '#566ca6', 'c': '#425488', 'n': '#2c345c',
         'y': '#dcb868', 'g': '#c89a4c', 'e': '#946438', 'u': '#986c48', 'o': '#805030', 'r': '#54341f'}

CAP = [
    '..............k....',
    '......kkkkkkkkbk...',
    '.....kaaabbbnbck...',
    '.....kabygbbcnck.k.',
    '.....kabgebbcncck2k',
    '....kabbbbbccnnck2k',
    '...knccnkkkkkkkk12k',
    '...kkkkkkkkkkkkk32k']
CALM = [
    '....k33333333kk323k',
    '...k21112222k2323k.',
    '...kk12kk2kkkk3kkk.',
    '..k12k1wk2wwkkk3kk.',
    '.k1122kwk2wwkk33kk.',
    'k124242k1112223 3k.',
    'k224243k2222233 4k.',
    '.k2233k2kkkk334k...',
    '..k33k322223k4k....',
    '...kk.kk4334kk.....',
    '........kkkk.......']
RILED = [
    '....k33k3333kkk323k',
    '...k211kk22kkk2323k',
    '...kk12wkkkkww3kkk.',
    '..k12k1wk22kkwk3k..',
    '.k1122k1112222 33k.',
    'k124242k2222233 4k.',
    'k224243kkkkkkk34k..',
    '.k2233kwkkwkk34k...',
    '..k33k3kkkkk44k....',
    '...kk.kk4334kk.....',
    '........kkkk.......']


def snout(f):
    """Sgt. Snout: a piggy bank on duty. A big head and a round back with a coin half in; cap, jacket with a strap and a pocket, belt, keys, boots."""
    riled, u = f >= 2, f % 2
    p = Draw(33, 35); h = 0 if riled or not u else 1
    # short trousers and boots, and they stay where they are
    art(p, 11, 26, ['kbccnkkccnk', 'kbcnk.kcnnk', 'kuork.korkk', 'kooorkoorrk', 'kkkkkkkkkkk'], **GUARD)
    art(p, 23, 19 + h, ['.23', '..3', '.3.'], **GUARD)
    # what there is to guard
    art(p, 18, 10 + h - (u if riled else 0), ['.kkk.', 'kyywk', 'kygek', 'kggek', 'kgeek'], **GUARD)
    # a round back behind a big head, and a belly under it
    art(p, 9, 14 + h, [
        '.......kkkkkk..',
        '......kuokkkbk.',
        '.....kauobbbck.',
        '....kabuobbbcck',
        '...kaabuoaaaabk',
        '..kaabbuobgebck',
        '.kabcbbuonnnnnk',
        '.kacbbbuobbbbck',
        'kabcbbbuobbbcnk',
        'kabbbbbuobcccnk',
        'kabbbbcorbccnnk',
        'kroygeorrrrrrrk',
        '.kkkkkkkkkkkkk.'], **GUARD)
    # the keys: a ring, and the big one on it
    art(p, 19 + (u if riled else 0), 24 + h, ['.kygk.', 'kykkek', '.kgek.', '.kgkk.', '.kgek.', '.kgkk.', '..kk..'], **GUARD)
    # the head's the biggest thing about a pig, and it goes first: out over the chest
    art(p, 0, 1 + h, CAP + [r.replace(' ', '') for r in (RILED if riled else CALM)], **GUARD)
    # the near arm, hung from one spot, the top front corner of the coat, and as long either way: down with the lamp by the boots, or out ahead
    # with it. The lamp first: the fingers go over its handle
    if riled:
        art(p, 4, 22, ['.kkkk.', 'ke..ek', 'e....e', 'kggggk', 'kggwek', 'kggwek', 'kggeek', 'kkkkkk'], **GUARD)
        art(p, 5, 17, ['.........aabb.', '........aabbbb', '........abbbbc', '.......abbbbbc', '.kkkuaabbbbccn', 'k122ubbbbbccn.', 'k233ubbbccn...', '.k3konnnn.....'], **GUARD)
    else:
        art(p, 8, 23, ['.kkkk.', 'ke..ek', 'e....e', 'kggggk', 'kggwek', 'kggwek', 'kggeek', 'kkkkkk'], **GUARD)
        art(p, 8, 17 + h, ['.......aabb', '......aabbbb', '......abbbbc', '.....abbbbbc', '....aabbbbcn', '..kuubbbccn.', '.k12oubccn..', '.k133onnn...', '..k3k.......'], **GUARD)
    tint(p, *((line, *(GUARD[c] for c in of)) for line, of in (('#4c1830', '1234'), ('#1a1c3c', 'abcn'), ('#4c3018', 'yge'), ('#301810', 'uor'))))
    return p


def sip(f):
    """Last Sip: the last healing potion there is. It has been warming up for years."""
    riled, u = f >= 2, f % 2
    p = Draw(26, 36); y = 0 if riled else u
    # one foot, glass
    p.slab(10, 28, 7, 6, GLA[0]); p.box(14, 29, 2, 4, GLA[1]); p.shape([(6, 34), (8, 32), (18, 32), (20, 34)], GLA[0]); p.box(14, 33, 5, 1, GLA[1])
    p.limb([(20, 20 + y), (23, 24 + y), (20, 27 + y)], 3.6, 3, (RED[1], RED[1]))
    # the flask: it's two thirds full, and slops
    disc(p, 13, 22.5 + y, 8.4, 8, GLA[0])
    q = Pix(26, 36)
    for j in range(36):
        for i in range(26):
            if ((i + .5 - 13) / 7.4) ** 2 + ((j + .5 - 22.5 - y) / 7) ** 2 <= 1 and j > 18 + y + (1 if i % 7 < 3 else 0) - (2 if riled and (i + u * 3) % 6 < 3 else 0):
                q.dot(i, j, RED[0] if (i - 13) + (j - 22) * .6 < 4 else RED[1])
    p.p.im.alpha_composite(q.im)
    p.path([(20, 20 + y), (20, 24 + y)], GLA[1]); p.dots('#ffffff', (8, 19 + y), (7, 20 + y))
    p.box(13, 23 + y, 5, 5, K); p.box(14, 24 + y, 3, 3, CRK[0]); p.dots(CRK[1], (15, 25 + y))
    # its neck is a collar
    p.slab(8, 13 + y, 10, 4, GLA[0]); p.box(9, 15 + y, 8, 1, GLA[1])
    # head, with the fizz for hair
    p.shape([(7, 8 + y), (8, 6 + y), (16, 6 + y), (17, 10 + y), (15, 13 + y), (9, 13 + y), (7, 11 + y)], SKI[0]); p.fill([(15, 7 + y), (17, 8 + y), (17, 11 + y), (15, 13 + y), (13, 13 + y)], SKI[1])
    up = -1 if riled else 0
    p.shape([(6, 7 + y), (5, 4 + y + up), (8, 5 + y), (8, 2 + y + up), (11, 4 + y), (14, 1 + y + up), (15, 4 + y), (19, 3 + y + up), (18, 6 + y), (20, 8 + y), (17, 10 + y), (16, 7 + y), (11, 8 + y), (9, 7 + y)], RED[0]); p.fill([(15, 5 + y), (18, 5 + y), (18, 9 + y), (16, 7 + y)], RED[1])
    if riled:
        art(p, 7, 7, ['....gggg..', 'k..gwwwwg.', 'kk.gkkkkg.', 'wk.gwkkwg.', '....gggg..', '.kkkkkk...', '.kwwwwk...', '..kkkk....'], g=GLA[1]); disc(p, 11 + u, 1.4, 1.6, 1.5, CRK[0], None)
        p.dots(RED[0], (3, 6 - u), (22, 4 + u), (2, 12 + u))
    else:
        art(p, 7, 8 + y, ['....gggg..', '...gwwwwg.', 'wk.gwkkwg.', 'wk.gwkkwg.', '....gggg..', '..........', '..kkkk....'], g=GLA[1]); p.shape([(10, 3 + y), (10, 1 + y), (13, 1 + y), (13, 3 + y)], CRK[0])
    # hands: on its knees, ready to go; or one fist up by its chin
    if not riled:
        p.limb([(8, 19 + y), (4, 23 + y), (7, 27)], 3.6, 3, RED); p.box(6, 27, 4, 3, K); p.box(7, 27, 2, 2, SKI[0])
    else:
        p.limb([(8, 19), (4, 21), (4, 17 + u)], 3.6, 3, RED); p.box(2, 13 + u, 5, 4, K); p.box(3, 14 + u, 3, 2, SKI[0])
    return p


def turnkey(f):
    """Turnkey: a golden key. They work once."""
    riled, u = f >= 2, f % 2
    p = Draw(26, 40); s = u if riled else 0; y = 0 if riled else u
    # the other end of him, that goes in the door
    p.slab(11, 28, 5, 12, BRA[0]); p.box(14, 29, 1, 10, BRA[1]); p.slab(15, 32, 5, 3, BRA[0]); p.slab(15, 36, 4, 3, BRA[0]); p.dots(BRA[1], (17, 33), (16, 37))
    p.box(15, 33, 1, 1, BRA[0]); p.box(15, 37, 1, 1, BRA[0])
    # coat, far too big
    p.shape([(9, 20 + y), (17, 20 + y), (20, 23 + y), (20, 28), (23, 33), (18, 32), (15, 30), (12, 32), (5, 32), (7, 23 + y)], GRE[0]); p.fill([(16, 21 + y), (20, 23 + y), (20, 28), (23, 33), (18, 32), (16, 30)], GRE[1]); p.path([(13, 23 + y), (12, 31)], GRE[1])
    p.shape([(11, 20 + y), (15, 20 + y), (13, 23 + y)], '#ffffff', line=None); p.dots(BRA[0], (11, 26 + y), (11, 29))
    # the bow: three rings
    for x, yy in ((7.5, 6), (18.5, 6), (13, 4)):
        disc(p, x + s, yy + y, 3.6, 3.5, BRA[0]); p.box(int(x) - (0 if x % 1 else 1) + s, int(yy) - 1 + y, 2, 2, K)
    # a plate for a face, and only two eyes and a mouth on it: all he does is look where it's coming from
    p.slab(7 + s, 8 + y, 13, 12, BRA[0]); p.box(17 + s, 9 + y, 2, 10, BRA[1])
    if riled:
        art(p, 8 + s, 10, ['w...ww....', 'ww.wwww...', 'kw.wkww...', 'ww.wwww...', 'w...ww....', '..........', '.kkkkk....', '.kwwwk....', '.kkkkk....'])
        p.dots('#a8e8ff', (4, 10 + u), (22, 11 - u), (4, 9 + u))
    else:
        art(p, 8 + s, 10 + y, ['w...ww....', 'ww.wwww...', 'kw.kkww...', 'kw.kkww...', 'w...ww....', '..........', '..kkk.....', '.....k....']); p.dots('#a8e8ff', (21, 11 + u), (21, 12 + u))
    # both hands where they can't touch anything; when it gets bad, one's in front of the teeth he hasn't got
    p.limb([(18, 23 + y), (20, 27 + y), (15, 27 + y)], 3.6, 3, GRE); p.shape([(12, 26 + y), (14, 25 + y), (14, 28 + y), (12, 28 + y)], BRA[0])
    if riled:
        p.limb([(8, 23), (4, 26), (3, 22)], 3.6, 3, GRE); p.shape([(2, 20 - u), (2, 17 - u), (5, 17 - u), (5, 20 - u)], BRA[0]); p.dots(K, (3, 17 - u))
    else:
        p.limb([(8, 23 + y), (5, 26 + y), (9, 25 + y)], 3.6, 3, GRE); p.shape([(9, 25 + y), (9, 23 + y), (11, 23 + y), (11, 26 + y)], BRA[0])
    return p


def brimful(f):
    """Mr. Brimful: the richest chest in the dark. Lid for a hat, chest for a belly, and there's nothing in either."""
    riled, u = f >= 2, f % 2
    p = Draw(46, 60); y = 0 if riled else u; up = 3 if riled else 0
    # tails, legs, spats
    p.shape([(32, 34), (38, 44), (41, 52), (34, 50), (30, 48)], PUR[1])
    for x in (14, 26):
        p.shape([(x, 50), (x + 6, 50), (x + 6, 57), (x, 57)], PUR[1]); p.shape([(x - 3, 58), (x - 1, 56), (x + 6, 56), (x + 6, 58)], K); p.box(x, 55, 6, 1, GOL[1])
    # shoulders
    p.shape([(13, 29 + y - up), (20, 26 + y - up), (28, 26 + y - up), (34, 30 + y - up), (36, 40), (32, 46), (12, 42), (11, 35)], PUR[0]); p.fill([(29, 28 + y - up), (34, 30 + y - up), (36, 40), (32, 46), (28, 42)], PUR[1])
    p.fill([(18, 27 + y - up), (24, 27 + y - up), (23, 36), (19, 36)], '#ffffff'); p.path([(17, 28 + y - up), (18, 35)], PUR[1]); p.path([(25, 28 + y - up), (24, 35)], PUR[1])
    # the belly: a chest, and it opens
    p.slab(11, 36, 24, 17, WOO[0]); p.box(29, 37, 5, 15, WOO[1]); p.box(16, 43, 13, 1, WOO[1]); p.box(17, 48, 12, 1, WOO[1])
    for x in (13, 26):
        p.box(x - 1, 36, 5, 17, K); p.box(x, 37, 3, 15, GOL[0]); p.box(x + 2, 37, 1, 15, GOL[1]); p.dots(GOL[1], (x, 41), (x, 48))
    if riled:
        p.box(12, 34, 22, 5, K)
        for x in (13, 18, 24, 30): p.fill([(x, 34), (x + 2, 34), (x + 1, 36)], '#ffffff')
        for x in (15, 21, 27): p.fill([(x, 38), (x + 2, 38), (x + 1, 36)], '#ffffff')
        p.slab(9, 30 - u, 28, 5, GOL[0]); p.box(10, 33 - u, 26, 1, GOL[1]); p.slab(9, 38, 28, 4, GOL[0]); p.box(10, 40, 26, 1, GOL[1])
    else:
        p.slab(9, 34 + y, 28, 5, GOL[0]); p.box(10, 37 + y, 26, 1, GOL[1])
        p.slab(20, 37 + y, 5, 6, GOL[0]); p.box(22, 39 + y, 1, 2, K)
    # his label
    p.box(17, 46, 8, 4, SKI[0]) if riled else p.box(17, 45, 8, 4, SKI[0]); p.box(18, 47, 5, 1, WOO[1])
    # a small chest for a head, its lid open a slit. Three marks: two eyes in there, and the moustache on the wood
    t = y - up
    p.slab(13, 15 + t, 20, 13, WOO[0]); p.box(30, 16 + t, 2, 11, WOO[1]); p.box(14, 16 + t, 18, 4, K); p.box(14, 20 + t, 18, 1, GOL[1])
    # (the same gold edge as the lid and the belly: it's a chest, and not skin)
    p.slab(12, 19 + t, 22, 4, GOL[0]); p.box(13, 21 + t, 20, 1, GOL[1])
    if riled:
        art(p, 15, 17 + t, ['cc...cccc..', '.cc.cccc...', '..c.cc.....'], c='#ff6048')
    else:
        art(p, 15, 17 + t, ['ggg.ggggg..', 'gkg.ggkgg..', 'ggg.ggggg..'], g='#ffe890')
    # what he waxes: two bits of gold wire
    for d in (-1, 1):
        x = 22.5 + d * 4; e = 0 if d < 0 or riled else 3
        p.limb([(x, 25 + t), (x + d * 5, 25.5 + t), (x + d * 9, 23.5 + e + t), (x + d * 9.5, 20.5 + e * 2 + t)], 2.4, 1.6, (GOL[0], GOL[0]))
    p.shape([(20, 28 + t), (20, 30 + t), (22, 29 + t), (24, 30 + t), (24, 28 + t), (22, 28 + t)], GOL[0], line=None)
    # the lid
    h = t - (u if riled else 0)
    p.shape([(11, 13 + h), (12, 7 + h), (16, 4 + h), (28, 4 + h), (33, 7 + h), (35, 13 + h)], WOO[0]); p.fill([(29, 5 + h), (33, 7 + h), (35, 13 + h), (30, 13 + h)], WOO[1]); p.path([(17, 8 + h), (26, 8 + h)], WOO[1])
    for x in (13, 27):
        p.box(x - 1, 5 + h, 5, 8, K); p.box(x, 5 + h, 3, 8, GOL[0]); p.box(x + 2, 6 + h, 1, 7, GOL[1])
    p.slab(8, 12 + h, 30, 4, GOL[0]); p.box(9, 14 + h, 28, 1, GOL[1]); p.slab(20, 11 + h, 5, 6, GOL[0]); p.box(22, 13 + h, 1, 2, K)
    # arms: one hand over the lock; the other says wait, or no
    if riled:
        p.limb([(33, 31), (39, 36), (36, 42)], 5, 4.4, PUR); p.slab(33, 41, 6, 4, PUR[1]); p.shape([(31, 45), (31, 43), (35, 43), (37, 45), (35, 48), (32, 48)], GOL[0])
        p.limb([(13, 31), (8, 36), (6, 31)], 5, 4.4, PUR); p.slab(3, 27 - u, 6, 4, PUR[1]); p.shape([(4, 25 - u), (4, 21 - u), (8, 21 - u), (8, 25 - u)], GOL[0]); p.dots(K, (6, 21 - u), (6, 22 - u))
    else:
        p.limb([(33, 32 + y), (38, 39 + y), (31, 43 + y)], 5, 4.4, PUR); p.slab(26, 40 + y, 4, 6, PUR[1]); p.shape([(20, 42 + y), (21, 41 + y), (25, 41 + y), (25, 45 + y), (21, 45 + y), (20, 44 + y)], GOL[0]); p.dots(GOL[1], (21, 43 + y), (22, 43 + y), (21, 45 + y), (22, 45 + y))
        p.limb([(13, 32 + y), (8, 39 + y), (6, 35 + y)], 5, 4.4, PUR); p.slab(3, 31 + y, 6, 4, PUR[1]); p.shape([(4, 29 + y), (4, 26 + y), (8, 26 + y), (8, 29 + y)], GOL[0]); p.dots(K, (6, 26 + y))
    return p


CAST = dict(Silver=silver, Snout=snout, Sip=sip, Turnkey=turnkey, Brimful=brimful)


def frames(name):
    return [CAST[name](i).p for i in range(4)]


if __name__ == '__main__':
    if len(sys.argv) > 1:
        z = 8; x = 0; out = Image.new('RGB', (1330, 1010), (82, 84, 110))
        for name in CAST:
            fs = frames(name)
            for j, f in enumerate((fs[0], fs[2])):
                im = f.im.resize((f.w * z, f.h * z), 0); out.paste(im, (x, 500 * (j + 1) - im.height), im)
            a, b = (f.im.getbbox() for f in (fs[0], fs[2])); print(name, 'calm %d x %d, riled %d x %d (map px)' % tuple(1.5 * q for q in (a[2] - a[0], a[3] - a[1], b[2] - b[0], b[3] - b[1])), [len(colours(f.im)) for f in fs])
            x += fs[0].w * z + 16
        out.save(sys.argv[1])
    else:
        for name in CAST:
            sheet(frames(name), f'{OUT}/{name}.png', 24)
