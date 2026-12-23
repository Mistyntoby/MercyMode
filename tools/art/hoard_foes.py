"""The people of The Hoard (DarkWorld/Foes/Hoard/*.png). The look is the one of house_foes.py's chair and slime."""
import math, os, sys
from darkart import *

WOOD = ('#d68a4e', '#9c5a32', '#643420')
GOLD = ('#ffe27a', '#f2a922', '#a8621c')
COPPER = ('#f09a62', '#c4623a', '#7c3426')
SILVER = ('#ffffff', '#b8c0dc', '#6c7098')
BLACK = ('#2a1c40', INK, INK)
LIN = ('#ffffff', '#ffffff', '#b8b0dc')
SUIT = ('#3cc08c', '#1c8468', '#12504c')
TAN = ('#f0cc8c', '#c89a5a', '#86603c')
RED = '#ff4a5e'


def blob(pts, k=6): return lambda q: q.poly(curve(pts + [pts[0]], k), '#ffffff')
def tube(pts, w, e=None): return lambda q: limb(q, pts, w, '#ffffff', e)
def poly(pts): return lambda q: q.poly(pts, '#ffffff')
def glove(p, x, y): layer(p, rows(x, y, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)


def turned(pts, at, deg):
    """Points turned round one of them, for a body that leans."""
    a = math.radians(deg); s, k = math.sin(a), math.cos(a)
    return [(at[0] + (x - at[0]) * k - (y - at[1]) * s, at[1] + (x - at[0]) * s + (y - at[1]) * k) for x, y in pts]


def topper(p, x, y):
    layer(p, rows(x + 2, y, ['aaaaaaa'] * 6), BLACK); p.rect(x + 2, y + 4, 7, 2, RED); layer(p, rows(x, y + 6, ['aaaaaaaaaaa', '.aaaaaaaaa.']), BLACK)


def brimful(riled, k=0):
    """
    A fat banker with a chest for a belly and its lid for a hood: nothing under it but the dark. Riled, the hood is a jaw.
    The key somebody left is still in his back.
    """
    p = Pix(70, 72)
    lean = 6 if riled else -7
    hip = (38, 50)
    at = lambda *pts: turned(list(pts), hip, lean)
    # the key, in his back
    a, b = at((53, 42), (62, 41))
    layer(p, tube([a, b], 3), GOLD)
    x, y = int(b[0]), int(b[1])
    layer(p, rows(x - 1, y - 4, ['..aaaa..', '.aa..aa.', 'aa....aa', 'aa....aa', '.aa..aa.', '..aaaa..']), GOLD)
    # legs, thin ones, on tiptoe
    layer(p, tube([(44, 50), (50, 57), (46, 66)], 4, 3), SUIT); layer(p, rows(39, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
    if riled:
        layer(p, tube([(32, 51), (21, 54), (23, 66)], 5, 3), SUIT); layer(p, rows(16, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
        layer(p, tube([*at((26, 48)), (14, 58), (7, 52 + k)], 4, 3), SUIT); glove(p, 3, 48 + k)
        # the jaw: dark, and teeth
        layer(p, poly(at((20, 39), (15, 18), (46, 10), (54, 38))), BLACK)
    else:
        layer(p, tube([(33, 51), (39, 58), (31, 66)], 5, 3), SUIT); layer(p, rows(24, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
        # the lid, up behind him and over his head
        layer(p, poly(at((55, 38), (59, 26), (57, 12), (48, 3), (36, 0), (24, 3), (19, 11), (25, 13), (34, 11), (43, 15), (47, 25), (46, 38))), WOOD)
        for q in (((23, 4), (25, 12)), ((40, 1), (37, 11)), ((57, 12), (46, 20))):
            layer(p, tube(at(*q), 3), GOLD, False)
        # him
        layer(p, blob(at((22, 20), (27, 15), (36, 15), (43, 20), (44, 30), (40, 38), (26, 38), (22, 31), (20, 26))), BLACK)
        x, y = [int(v) for v in at((23, 22))[0]]
        p.art(x, y, ['eeee..eeee', '.ee....ee.', '..........', '..........', '.e......e.', '..eeeeee..'], {'e': GOLD[0]})
        layer(p, rows(x + 5, y - 2, ['.aaaa.', 'a....a', 'a....a', '.aaaa.']), GOLD, False)
        layer(p, tube([(x + 11, y + 1), (x + 13, y + 6), (x + 12, y + 12)], 1), GOLD, False)
    # the box: he's big, and it bulges
    layer(p, poly(at((19, 38), (55, 38), (56, 46), (50, 56), (25, 56), (18, 46))), WOOD)
    for x, d in ((25, 2), (46, -2)):
        layer(p, poly(at((x, 38), (x + 3, 38), (x + 3 + d, 56), (x + d, 56))), GOLD, False)
    layer(p, poly(at((17, 36), (57, 36), (57, 40), (17, 40))), GOLD)
    if riled:
        layer(p, poly(at((54, 37), (49, 25), (33, 13), (14, 11), (17, 3), (35, 1), (53, 9), (62, 24), (60, 37))), WOOD)
        for q in (((17, 12), (19, 3)), ((39, 16), (44, 4)), ((52, 27), (61, 20))):
            layer(p, tube(at(*q), 3), GOLD, False)
        for i in range(5):
            (x, y), = at((21 + i * 7, 33)); p.art(int(x), int(y), ['.w..', '.ww.', 'wwww', 'wwww'], {'w': '#ffffff'})
        for i, dy in enumerate((0, 1, 4, 9)):
            (x, y), = at((17 + i * 7, 13 + dy)); p.art(int(x), int(y), ['wwww', 'wwww', '.ww.', '..w.'], {'w': '#ffffff'})
        x, y = [int(v) for v in at((23, 23))[0]]
        p.art(x, y, ['rr.......rr', 'rrr.....rrr', '.rrr...rrr.', '..rr...rr..'], {'r': RED})
        layer(p, tube([*at((22, 48)), (13, 44), (6, 33 - k)], 5, 3), SUIT); glove(p, 3, 29 - k)
    else:
        # a collar over the rim; one hand on his cane, one holding himself shut
        x, y = [int(v) for v in at((23, 34))[0]]
        layer(p, rows(x, y, ['.aa.aa.aa.aa.aa.', 'aaaaaaaaaaaaaaaa', '.aa.aa.aa.aa.aa.']), LIN)
        layer(p, tube([*at((52, 44)), (48, 58), (36, 51)], 5, 3), SUIT); glove(p, 31, 47)
        layer(p, tube([*at((21, 45)), (13, 48), (9, 41 + k)], 4, 3), SUIT)
        layer(p, rows(6, 42 + k, ['aa'] * (27 - k)), GOLD); glove(p, 5, 39 + k)
    # his hat, with room above for it; it comes off when he gapes
    q = Pix(p.w + 2, p.h + 8)
    if riled:
        topper(q, 54, 2 - k)
    q.paste(p, 0, 8)
    if not riled:
        topper(q, 21, 0)
    return q


def coin(p, x, y, mat=COPPER, w=11):
    x, y = int(round(x)), int(round(y))
    layer(p, rows(x - w // 2, y, ['a' * w, 'a' * w]), mat)


def trilby(p, x, y):
    layer(p, poly([(x + 5, y + 2), (x + 7, y - 5), (x + 15, y - 3), (x + 16, y + 4)]), BLACK)
    layer(p, tube([(x + 1, y + 2), (x + 10, y + 3), (x + 21, y + 6)], 2), BLACK)


def silver(riled, k=0):
    """Ninety-nine coppers, a coat, and one of them painted. They've nearly got the hang of standing."""
    p = Pix(54, 76)
    s = -k
    # legs: two stacks, one shorter, on tiptoe
    for i in range(5):
        coin(p, 30 + (1, 0, 1, 2, 2)[i], 71 - i * 3, w=9)
    for i in range(4):
        coin(p, 17 + (0, 1, 1, 2)[i], (68 if riled else 71) - i * 3, w=9)
    # far arm
    if riled:
        layer(p, tube([(31, 41), (40, 38), (44, 29)], 5, 4), TAN); coin(p, 44, 25 + k, w=5); coin(p, 45, 22 + k, w=5)
    # the coat, blown about, the body bending under it
    layer(p, blob([(18, 38), (29, 36), (36, 43), (37, 52), (42, 61), (34, 60), (30, 64), (23, 60), (14, 63), (15, 53), (14, 45)]), TAN)
    if riled:
        layer(p, blob([(20, 40), (27, 39), (28, 48), (30, 59), (24, 58), (18, 60), (18, 49)]), BLACK)
        for i in range(5):
            coin(p, 23 + (0, 1, 1, 0, 0)[i], 42 + i * 4, w=7)
        for x, y in ((22, 43), (22, 47), (22, 55)): p.art(x, y, ['r.r'], {'r': RED})
    else:
        layer(p, tube([(24, 40), (25, 50), (23, 60)], 1), (TAN[2],) * 3, False)
        layer(p, rows(15, 50, ['a' * 21, 'a' * 21]), (TAN[2],) * 3, False); p.rect(23, 49, 4, 4, GOLD[1])
        for y in (44, 56): p.rect(27, y, 2, 2, GOLD[0])
    # neck: more of them, sliding out to the left
    for i, dx in enumerate((23, 21, 18, 16, 15)):
        coin(p, dx + s, 35 - i * 3, w=9)
    layer(p, poly([(16, 40), (14, 33), (22, 39), (31, 32), (32, 40), (24, 43)]), TAN)
    # the head: the painted one, with its rim, and the paint coming off
    x, y = 5 + s, 6
    layer(p, rows(x, y, ['.....aaaaaa.....', '...aaaaaaaaaa...', '..aaaaaaaaaaaa..', '.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.'] + ['a' * 16] * 6 + ['.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.', '..aaaaaaaaaaaa..', '...aaaaaaaaaa...', '.....aaaaaa.....']), SILVER)
    p.art(x + 2, y + 2, ['....dddd....', '..dd........', '.d..........', '.d..........', 'd...........', 'd...........', 'd...........', 'd...........', '.d........cc', '.d.......ccc', '..dd...cccc.', '....dddcc...'], {'d': SILVER[2], 'c': COPPER[1]})
    if riled: p.art(x + 4, y + 6, ['k.....k', 'kk...kk', '.k...k.', '.......', '.kkkkk.', '.wkwkw.', '.kkkkk.'], {'k': INK, 'w': '#ffffff'})
    else: p.art(x + 4, y + 6, ['kk...kk', '.k...k.', '.......', '.......', '.kkkk..', '.....k.'], {'k': INK})
    if not riled:
        trilby(p, x, y)
    # near arm
    if riled:
        layer(p, tube([(18, 42), (9, 45), (4, 38)], 5, 4), TAN); coin(p, 4, 34 - k, w=5); coin(p, 4, 31 - k, w=5)
    else:
        layer(p, tube([(18, 43), (9, 49), (6, 42)], 5, 4), TAN); coin(p, 6, 38, w=5)
        layer(p, tube([(33, 42), (43, 34), (31, 18)], 5, 4), TAN); coin(p, 28, 14, w=5)
    q = Pix(p.w, p.h + 6)
    if riled:
        trilby(q, x + 1, y + 3 - k)
    q.paste(p, 0, 6)
    return q


HERE = os.path.dirname(os.path.abspath(__file__))
CAST = {'Brimful': brimful, 'Silver': silver}


def frames(f):
    """The four of its sheet, without the empty edge they share. Battles draw up to 78 high at full size."""
    four = [f(False), f(False, 1), f(True), f(True, 1)]
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    out = []
    for q in four:
        n = Pix(box[2] - box[0], box[3] - box[1]); n.im = q.im.crop(box); out.append(n)
    assert out[0].h <= 78 and out[0].w <= 76, (f.__name__, out[0].w, out[0].h)
    return out


def look(path, zoom=5):
    """Calm and riled side by side."""
    w = sum(f(False).w * zoom * 2 + 60 for f in CAST.values()); h = max(f(False).h for f in CAST.values()) * zoom + 40
    out = Image.new('RGBA', (w, h), (60, 50, 90, 255)); x = 20
    for name, f in CAST.items():
        for r in (False, True):
            q = f(r); print(name, r, len(colours(q.im)))
            out.alpha_composite(q.im.resize((q.w * zoom, q.h * zoom), 0), (x, h - 20 - q.h * zoom)); x += q.w * zoom + 20
    out.save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        look(sys.argv[1])
