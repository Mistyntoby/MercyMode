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


# what everybody's made of: light, itself, shade, its own line. The light's never far from the thing itself: nothing here shines but metal
RAMPS = dict(
    tan=('#ccaa78', '#b89260', '#90694a', '#5c4032'), cop=('#dc9468', '#cc7c50', '#984c38', '#5c2c2c'), sil=('#dce2f0', '#c8cee2', '#98a4c4', '#4c5478'),
    hat=('#66528e', '#54407c', '#3a2c5c', '#221a3c'), bra=('#d4b468', '#c4a050', '#947040', '#4e3828'), gre=('#5c9c84', '#44846e', '#2e6656', '#18383a'),
    red=('#dc6870', '#c84858', '#983048', '#54182c'), gla=('#d0e4ea', '#b4d0dc', '#88a4c0', '#40587c'), ski=('#f0c4b4', '#e4ac9c', '#bc7868', '#5c2c34'),
    crk=('#d4ac7c', '#c09464', '#90644a', '#54382c'), pur=('#8a64a8', '#74509a', '#563c7c', '#2c1e48'), gol=('#e0bc6c', '#cc9c48', '#98683a', '#583820'),
    woo=('#bc8458', '#a46c46', '#7c4c38', '#442428'))


def soften(p, *mats):
    """Two flat tones into four: mats are (main, shade, a ramp). Lighter along the upper left of a thing, one step darker along its lower right."""
    im = p.p.im; src = im.copy(); w, h = im.size; rgb = lambda c: tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) + (255,)
    at = lambda x, y: src.getpixel((x, y)) if 0 <= x < w and 0 <= y < h else (0, 0, 0, 0)
    ink = lambda q: q[3] == 0 or q == rgb(K)
    for main, shade, name in mats:
        r = [rgb(c) for c in RAMPS[name]]
        for y in range(h):
            for x in range(w):
                q = at(x, y)
                if q == rgb(main):
                    im.putpixel((x, y), r[0] if ink(at(x, y - 1)) or ink(at(x - 1, y)) and not ink(at(x + 1, y)) else r[1])
                elif q == rgb(shade):
                    im.putpixel((x, y), r[2])


def own_lines(p, *names):
    """Every outside line in the dark of what it goes round."""
    tint(p, *((RAMPS[n][3], *RAMPS[n]) for n in names))


def cloth(**mats):
    """Letters for the grids: a=('tan', 'abcn') gives that ramp those letters."""
    return {ch: RAMPS[name][i] for name, letters in mats.items() for i, ch in enumerate(letters)}


def onto(p, q, dy=0):
    p.p.im.alpha_composite(q.p.im, (0, dy))


def mass(p, draw, name):
    """A body and its arms as one thing, one line round the lot: light where it faces up and left, dark underneath."""
    q = Draw(p.w, p.h); draw(q); on = lambda x, y: 0 <= x < p.w and 0 <= y < p.h and q.p.im.getpixel((x, y))[3] > 0
    r = RAMPS[name]; out = Pix(p.w, p.h)
    for y in range(p.h):
        for x in range(p.w):
            if on(x, y):
                low = not on(x + 1, y + 1) or not on(x, y + 1); near = not on(x + 2, y + 1) or not on(x + 1, y + 2)
                out.dot(x, y, r[2] if low or near else r[0] if not on(x - 1, y - 1) or not on(x, y - 1) else r[1])
    out.outline(K); p.p.im.alpha_composite(out.im)


def silver(f):
    """Mr. Silver: a silver coin on top, ninety-eight coppers underneath, one coat."""
    riled, u = f >= 2, f % 2; y = 0 if riled else u
    p = Draw(28, 36); of = cloth(tan='abcn', cop='xord')
    # what he stands on, and it isn't feet
    art(p, 7, 28, ['kooooordkoooord', 'krrrrrddkrrrrdd', '.kooooordkooood', '.krrrrrdkrrrrrd', '.kkkkkkkkkkkkkk'], **of)
    if riled:
        # it's come open, and they're all awake
        art(p, 2, 17, [r.replace('wow' if u == n % 2 else '---', 'ooo') for n, r in enumerate([
            '.....kaaooooorrbck.....',
            '....kaabbkoorrkbbcck...',
            '...kaabbbckkkkkkcbbcck.',
            '..kaabbbcckookkkcbbcnk.',
            '..kabbbcnckwowkkcbbcnck',
            '..kabbbcnckkkwowkcbcnck',
            '..kabbbbccnkkookkcbcnck',
            '..kcbbbbbbkookwowcbcnck',
            '...kccbbbbkookookcbkook',
            '....kknnnnkrrkwowcbkrrk',
            '....kabbbcnkkkookcbkook',
            '....kcccccnkkkkkkcnkkkk',
            '....kkkkkkkkkkkkkkk....'])], u=RAMPS['tan'][2], **of)
    else:
        art(p, 2, 17 + y, [
            '.....kaaooooorrbck.....',
            '....kaabbnoorrnbbcck...',
            '...kaabbbbnrrnbbbbcck..',
            '..kaabbbbbbnnbbbbbcnck.',
            '..kabbbcbbbnbbbbbccnck.',
            '..kabbbcnbbncbbbbccnck.',
            '..kabbbcnbbnkkkkbccnck.',
            '..kabbccnbbnkwowbccnck.',
            '..kabbcnbbbnkoorbccnck.',
            '..kkooknbbbncccccckook.',
            '...krrknbbbncbbbcckrrk.',
            '...kooknccccnccccckook.',
            '...kkkkkkkkkkkkkkkkkkk.'], **of)
    # the coin he is, turned a little: its edge is the back of his head. Three marks: two eyes, a smirk with a copper tooth
    q = Draw(28, 36); cy = 12
    disc(q, 12, cy, 7, 7.4, SIL[0]); disc(q, 15.5, cy, 7, 7.4, SIL[1]); disc(q, 12, cy, 7, 7.4, SIL[0], None)
    soften(q, (*SIL, 'sil'))
    q.path([(18, 8), (19, 11), (19, 14), (17, 17)], '#6c789c')
    for yy in (10, 13, 16): q.box(20, yy, 2, 1, '#6c789c')
    if riled:
        art(q, 6, 9, ['kk..kkk...', 'ckk.ckkk..', '..........', '..........', '.kkkkkkk..', '.wkckwkw..', '.kkkkkkk..'], c=RAMPS['cop'][1])
    else:
        art(q, 6, 9, ['kk..kkk...', 'wk..wkk...', 'wk..wkk...', '..........', '.......k..', 'kkkkkckk..', '.....c....'], c=RAMPS['cop'][1])
    onto(p, q, y); q = Draw(28, 36)
    q.slab(8, 1, 12, 7, HAT[0]); q.box(16, 2, 3, 3, HAT[1]); q.slab(4, 6, 20, 3, HAT[0]); q.box(12, 7, 11, 1, HAT[1]); soften(q, (*HAT, 'hat'))
    q.box(9, 5, 10, 1, RAMPS['cop'][1]); q.box(15, 5, 4, 1, RAMPS['cop'][2])
    onto(p, q, -1 + y)
    own_lines(p, 'tan', 'cop', 'sil', 'hat')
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
        art(p, 5, 17, ['.........aa...', '........aabbbc', '........abbbbcn', '.......abbbbbcn', '.kkkuaabbbbccn', 'k122ubbbbbccn.', 'k233ubbbccn...', '.k3konnnn.....'], **GUARD)
    else:
        art(p, 8, 23, ['.kkkk.', 'ke..ek', 'e....e', 'kggggk', 'kggwek', 'kggwek', 'kggeek', 'kkkkkk'], **GUARD)
        art(p, 8, 17 + h, ['.......aa..', '......aabbbc', '......abbbbcn', '.....abbbbbcn', '....aabbbbcn', '..kuubbbccn.', '.k12oubccn..', '.k133onnn...', '..k3k.......'], **GUARD)
    tint(p, *((line, *(GUARD[c] for c in of)) for line, of in (('#4c1830', '1234'), ('#1a1c3c', 'abcn'), ('#4c3018', 'yge'), ('#301810', 'uor'))))
    return p


def sip(f):
    """Last Sip: the last healing potion there is. It has been warming up for years."""
    riled, u = f >= 2, f % 2; y = 0 if riled else u
    p = Draw(26, 35); of = cloth(red='abcn', gla='ghij', crk='yozq', ski='sSt')
    # one foot, glass; a flask two thirds full, and its arms are what's in it
    art(p, 7, 28, ['...kghik....', '.kkghhiikk..', 'kghhhhhhiiik', 'kkkkkkkkkkkk'], **of)
    if riled:
        art(p, 2, 16, [
            '....kkghhhhhhhhikk....',
            '.kkkgghghhhghhhhiikk..',
            'kaabggaahhabbhhabbcik.',
            'kabbaabbbabbbbabbbcchk',
            'kabbbbbbbbbbbbbbbccnck',
            '.kcbbbbbkkkkkbbbccnnck',
            '..kcccckkyyokbbbccnbck',
            '..kknnnnkozokbbbccncck',
            '...kgabbkkkkkbbccckck.',
            '....kgabbbbbbbccchkk..',
            '.....kkgabbbccchkk....',
            '.......kkkkkkkkk......'], **of)
        # a fist up by its chin
        art(p, 0, 12 + u, ['.kkk.', 'ksSSk', 'ksStk', 'kSttk', '.abc.', '.abc.'][:6 - u], **of)
    else:
        art(p, 2, 16 + y, [
            '....kkghhhhhhhhikk....',
            '...kgghghhhghhhhiikk..',
            '..kaaaaahhabbhhabbcik.',
            '.kaabbbbbabbbbabbbcchk',
            'kaabbcbbbbbbbbbbbccnck',
            'kabbcnbbkkkkkbbbbccnck',
            'kabbcnbbkyyokbbbccnbck',
            'kabbccnbkozokbbbccncck',
            '.kabbcctkkkkkbbccckck.',
            '..kkbsSSkbbbbbccchkk..',
            '....kSttkabbccchkk....',
            '.....kkkkkkkkkkk......'], **of)
    # its neck is a collar
    q = Draw(26, 35)
    q.slab(8, 13, 10, 4, GLA[0]); q.box(9, 15, 8, 1, GLA[1])
    # head, with the fizz for hair
    q.shape([(7, 8), (8, 6), (16, 6), (17, 10), (15, 13), (9, 13), (7, 11)], SKI[0]); q.fill([(15, 7), (17, 8), (17, 11), (15, 13), (13, 13)], SKI[1])
    up = -1 if riled else 0
    q.shape([(6, 7), (5, 4 + up), (8, 5), (8, 2 + up), (11, 4), (14, 1 + up), (15, 4), (19, 3 + up), (18, 6), (20, 8), (17, 10), (16, 7), (11, 8), (9, 7)], RED[0]); q.fill([(15, 5), (18, 5), (18, 9), (16, 7)], RED[1])
    if not riled: q.shape([(10, 3), (10, 1), (13, 1), (13, 3)], CRK[0])
    soften(q, (*RED, 'red'), (*GLA, 'gla'), (*SKI, 'ski'), (*CRK, 'crk'))
    rim = RAMPS['gla'][2]
    if riled:
        art(q, 7, 7, ['....gggg..', 'k..gwwwwg.', 'kk.gkkkkg.', 'wk.gwkkwg.', '....gggg..', '.kkkkkk...', '.kwwwwk...', '..kkkk....'], g=rim); disc(q, 11 + u, 1.4, 1.6, 1.5, RAMPS['crk'][1], None)
        [q.box(x, yy, 2, 2, '#e8525c') for x, yy in ((3, 6 - u), (22, 2 + u), (1, 3 + u))]
    else:
        art(q, 7, 8, ['....gggg..', '...gwwwwg.', 'wk.gwkkwg.', 'wk.gwkkwg.', '....gggg..', '..........', '..kkkk....'], g=rim)
    onto(p, q, y)
    own_lines(p, 'red', 'gla', 'ski', 'crk')
    return p


# yellow for the key he is, and something older for his face
BOW, PLATE = ('#f0d470', '#dcb848', '#a88030', '#54401c'), ('#ccc08c', '#b4a670', '#867a50', '#403a2c')


def turnkey(f):
    """Turnkey: a golden key. They work once."""
    riled, u = f >= 2, f % 2; s = u if riled else 0; y = 0 if riled else u
    p = Draw(27, 36); of = dict(cloth(gre='abcn'), **dict(zip('YOZ', BOW)), **dict(zip('yoz', PLATE)))
    # the other end of him, that goes in the door
    art(p, 10, 28, ['kYOZk....', 'kYOZkkkk.', 'kYOOOOOZk', 'kYOZkkZZk', 'kYOZkkkk.', 'kYOOOOZk.', '.kkkkkkk.'], **of)
    if riled:
        art(p, 2, 19, [
            '......kabwwwwbbck.....',
            '.....kaabbwwbbbbck....',
            'kaakkaabbbbkbbbbcck...',
            'kabaabbbbbbbbbbbbcck..',
            'kabbbbbcbbbkbbbbccck..',
            '.kcbbccnbbbbbbcbbcnk..',
            '..kccnnbbbbkbbcnccnk..',
            '...kkkbbbbbbbbccnnkk..',
            '...kabbbcbbkbbbbcccnk.',
            '..kabbbccbbbcbbbbcccnk',
            '..kkkkkkkkkkkkkkkkkkk.'], **of)
        # a hand in front of the teeth he hasn't got
        art(p, 1, 16 - u, ['.kkkk.', 'kyykok', 'kyooozk', 'kooozk', '.aabc.', '.aabc.'], **of)
    else:
        # both hands where they can't touch anything
        art(p, 2, 19 + y, [
            '......kabwwwwbbck.....',
            '.....kaabbwwbbbbck....',
            '....kaabbbbkbbbbbck...',
            '...kaabbbbbbbbbbbbck..',
            '..kaabbckkbbkkbbcbcck.',
            '..kabbbkyokkyokbcnccnk',
            '..kabbbkyozkyozkcnccnk',
            '..kcbbbkoozkoozkbccnk.',
            '...kccccnkkckknccnnk..',
            '...kabbbcbbkbbbbcccnk.',
            '..kabbbccbbbcbbbbcccnk',
            '..kkkkkkkkkkkkkkkkkkk.'][:11 - y] + ['..kkkkkkkkkkkkkkkkkkk.'], **of)
    q = Draw(27, 36)
    # the bow: one ring of flat yellow brass, and through it there's whatever's behind him
    for yy in range(14):
        for x in range(-1, 20):
            far = ((x - 9) / 6.7) ** 2 + ((yy - 8) / 5.7) ** 2; hole = ((x - 9) / 3.4) ** 2 + ((yy - 8) / 2.7) ** 2
            # (Three knobs on it, as the old ones have)
            knob = min((x - a) ** 2 + (yy - b) ** 2 for a, b in ((9, 2), (1.5, 8), (16.5, 8)))
            if (far <= 1 or knob <= 5.3) and hole > 1:
                edge = far > .7 and knob > 2.4 or hole < 1.8
                q.box(4 + s + x, yy, 1, 1, BOW[3] if edge else BOW[0] if yy < 4 and x < 13 or x < 4 and yy < 8 else BOW[2] if x > 14 or yy > 11 else BOW[1])
    # a collar, as keys have, and a plate for a face in an older metal. Two small eyes and a line: all he does is look away from it
    q.slab(9 + s, 11, 9, 3, BOW[1], line=BOW[3]); q.slab(7 + s, 13, 13, 8, PLATE[1], line=PLATE[3]); q.box(8 + s, 14, 10, 1, PLATE[0]); q.box(17 + s, 14, 2, 6, PLATE[2])
    if riled:
        # (brows up in the middle, and a mouth that won't keep still)
        q.box(9 + s, 15, 1, 3, K); q.box(15 + s, 15, 1, 3, K); q.dots(PLATE[3], (8 + s, 15), (9 + s, 14), (10 + s, 14), (14 + s, 14), (15 + s, 14), (16 + s, 15))
        q.dots(K, (10 + s, 19), (11 + s, 18), (12 + s, 18 + u), (13 + s, 18), (14 + s, 19))
        q.dots('#a8d0e0', (4, 14 + u), (22, 15 - u), (4, 13 + u))
    else:
        q.box(9, 15, 1, 2, K); q.box(13, 15, 1, 2, K); q.box(9, 14, 2, 1, PLATE[2]); q.box(13, 14, 2, 1, PLATE[2]); q.dots(K, (10, 19), (11, 19), (12, 18), (13, 18)); q.dots('#a8d0e0', (21, 14), (21, 15))
    onto(p, q, y)
    own_lines(p, 'gre'); tint(p, (BOW[3], *BOW), (PLATE[3], *PLATE))
    return p


def brimful(f, pose=None):
    """Mr. Brimful: the richest chest in the dark. Lid for a hat, chest for a belly, and there's nothing in either.
    At the front doors he's got a hand on each bar ('hold'), or both on his knees ('puff')."""
    riled, u = f >= 2 and not pose, f % 2
    p = Draw(44, 53); y = 0 if riled else u; up = 2 if riled else 0; of = cloth(pur='abcn', gol='yozq', woo='gGhi')
    # tails, legs, shoes
    p.shape([(31, 32), (36, 41), (39, 47), (33, 46), (30, 44)], RAMPS['pur'][2])
    for x in (14, 25):
        art(p, x - 3, 46, ['...kbbbck', '...kzoozk', '.kkuuuuuk', 'kuuvvvvvk', 'kkkkkkkkk'], u='#40364c', v='#2c2438', **of)
    # a coat with both arms growing out of it, to the elbow
    def coat(q):
        q.fill([(15, 25 - up), (29, 25 - up), (34, 28 - up), (36, 36), (33, 42), (11, 42), (9, 36), (10, 28 - up)], '#ffffff')
        near, far = dict(hold=([(13, 28), (6, 24), (4, 11)], [(32, 28), (38, 30), (40, 27)]), puff=([(13, 29), (6, 34), (9, 40)], [(32, 29), (39, 34), (36, 40)])).get(
            pose, ([(13, 28 - up), (7, 34), (5, 32)], [(32, 28 - up), (38, 34), (37, 37)]))
        q.limb(near, 5.4, 5, ('#ffffff', '#ffffff'), None)
        q.limb(far, 5.4, 5, ('#ffffff', '#ffffff'), None)
    mass(p, coat, 'pur')
    q = Draw(44, 53)
    q.fill([(18, 25 - up), (25, 25 - up), (24, 34), (19, 34)], '#e4dcd8'); q.box(23, 26 - up, 2, 8, '#b8acb8'); q.path([(17, 26 - up), (18, 34)], RAMPS['pur'][2]); q.path([(26, 26 - up), (25, 34)], RAMPS['pur'][2]); onto(p, q)
    # where the near arm lies over the coat: one dark step under it, armpit to elbow
    if pose != 'hold':
        p.path([(13, 31 - up), (11, 34), (10, 36)], RAMPS['pur'][3])
        p.path([(32, 31 - up), (33, 34)], RAMPS['pur'][3])
    # the belly: a chest, and it opens
    q = Draw(44, 53)
    q.slab(11, 33, 23, 14, WOO[0]); q.box(28, 34, 5, 12, WOO[1]); q.box(16, 40, 12, 1, WOO[1]); q.box(17, 44, 11, 1, WOO[1])
    for x in (13, 26):
        q.box(x - 1, 33, 5, 14, K); q.box(x, 34, 3, 12, GOL[0]); q.box(x + 2, 34, 1, 12, GOL[1])
    if riled:
        q.box(12, 31, 21, 5, K)
        for x in (13, 18, 24, 29): q.fill([(x, 31), (x + 2, 31), (x + 1, 33)], '#e8e0d4')
        for x in (15, 21, 26): q.fill([(x, 35), (x + 2, 35), (x + 1, 33)], '#e8e0d4')
        q.slab(9, 27 - u, 27, 5, GOL[0]); q.box(10, 30 - u, 25, 1, GOL[1]); q.slab(9, 35, 27, 4, GOL[0]); q.box(10, 37, 25, 1, GOL[1])
    else:
        q.slab(9, 31, 27, 5, GOL[0]); q.box(10, 34, 25, 1, GOL[1])
    # his label
    q.box(17, 41, 8, 3, '#d8c4a4'); q.box(18, 42, 5, 1, WOO[1])
    soften(q, (*WOO, 'woo'), (*GOL, 'gol')); onto(p, q)
    # a small chest for a head, its lid open a slit. Three marks: two eyes in there, and the moustache on the wood
    q = Draw(44, 53)
    q.slab(13, 12, 20, 13, WOO[0]); q.box(30, 13, 2, 11, WOO[1]); q.box(14, 13, 18, 4, K); q.box(14, 17, 18, 1, GOL[1])
    # (the same gold edge as the lid and the belly: it's a chest, and not skin)
    q.slab(12, 16, 22, 4, GOL[0]); q.box(13, 18, 20, 1, GOL[1])
    # what he waxes: two bits of gold wire
    for d in (-1, 1):
        x = 22.5 + d * 4; e = 0 if d < 0 or riled else 3
        q.limb([(x, 22), (x + d * 5, 22.5), (x + d * 9, 20.5 + e), (x + d * 9.5, 17.5 + e * 2)], 2.4, 1.6, (GOL[0], GOL[0]))
    # the lid
    h = -u if riled else -2 * u if pose == 'puff' else 0
    q.shape([(11, 10 + h), (12, 4 + h), (16, 1 + h), (28, 1 + h), (33, 4 + h), (35, 10 + h)], WOO[0]); q.fill([(29, 2 + h), (33, 4 + h), (35, 10 + h), (30, 10 + h)], WOO[1]); q.path([(17, 5 + h), (26, 5 + h)], WOO[1])
    for x in (14, 27):
        q.box(x - 1, 2 + h, 5, 8, K); q.box(x, 2 + h, 3, 8, GOL[0]); q.box(x + 2, 3 + h, 1, 7, GOL[1])
    q.slab(8, 9 + h, 30, 4, GOL[0]); q.box(9, 11 + h, 28, 1, GOL[1]); q.slab(20, 8 + h, 5, 6, GOL[0]); q.box(22, 10 + h, 1, 2, K)
    soften(q, (*WOO, 'woo'), (*GOL, 'gol'))
    if pose == 'puff':
        # (shut, and there's air coming out)
        art(q, 15, 14, ['...........', 'ggg.ggggg..', '...........'], g='#f0dc94')
    elif pose == 'hold':
        art(q, 15, 14, ['ggg.ggggg..', 'ggk.gggkg..', 'ggg.ggggg..'], g='#f0dc94')
    elif riled:
        art(q, 15, 14, ['cc....cccc.', '.cc..ccc...', '..c..c.....'], c='#e06450')
    else:
        art(q, 15, 14, ['ggg.ggggg..', 'gkg.ggkgg..', 'ggg.ggggg..'], g='#f0dc94')
    onto(p, q, 1 + y - (1 if riled else 0) + (2 if pose == 'puff' else 0))
    # hands: one over the lock; the other says wait, or no
    if pose == 'hold':
        for x, z in ((1, 4), (37, 22)): art(p, x, z, ['.kkkkk.', 'kyokokk', 'kyokokk', 'kozkzkk', '.kkkkk.'], **of)
    elif pose == 'puff':
        for x in (6, 32): art(p, x, 39, ['.kkkkk.', 'kyoooz.k'[:7], 'kyookzk', 'kkkkkk.'], **of)
    elif riled:
        art(p, 2, 24 - u, ['.kkkkk.', 'kyokyok', 'kyooook', 'kyooozk', 'kkkkkkk', '.aabbc.', '.aabbc.', '.aabbc.', '.aabbc.'][:9], **of)
        art(p, 33, 38, ['.kabbck', 'kkkkkkk', 'kyoozk.', 'kyoozk.', 'kozzk..', '.kkk...'], **of)
    else:
        art(p, 2, 25 + y, ['.kkkkk.', 'kyokyok', 'kyooook', 'kyooozk', 'kkkkkkk', '.aabbc.', '.aabbc.'], **of)
        art(p, 20, 35 + y, ['.kkkkkk..........', 'kyyookkkkkkkkkkbb', 'kyoookcaabbbbbbbc', 'kookokcabbbbbbbck', 'kozzokcccccccckk.', '.kkkkkkkkkkkkk...'], **of)
    own_lines(p, 'pur', 'gol', 'woo')
    return p


CAST = dict(Silver=silver, Snout=snout, Sip=sip, Turnkey=turnkey, Brimful=brimful,
            BrimfulDoors=lambda f: brimful(f, 'hold' if f < 2 else 'puff'))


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
