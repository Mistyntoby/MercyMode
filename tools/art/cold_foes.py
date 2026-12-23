"""
Cold Storage's people. Same hand as the house's: see darkart.py for the rules and house_foes.py for how it goes.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Cold')
# light, mid, dark
ICE = ('#e6fbff', '#86d2f4', '#4a7fd0')
STEEL = ('#c9d3ee', '#8792bd', '#525a8c')
PLUM = ('#b48cff', '#7446d8', '#43248f')
SNOW = ('#ffffff', '#dfeaff', '#93a8e0')
LINEN = ('#ffffff', ICE[0], STEEL[0])
PUDDLE = (SNOW[1], ICE[1], SNOW[2])
RED = ('#ff6a78', '#e02f4e', '#8e1c4a')
WOOD = ('#b07a5a', '#7a4a3c', '#4c2c34')
ORANGE = ('#ffb04a', '#ff8a2a', WOOD[0])
CARROT = (ORANGE[1],) * 3
BLACK = (INK, INK, INK)
EYE, MAD, WHITE = '#ffe27a', '#ff4a5e', '#ffffff'


def L(pts, wide, end=None):
    return lambda q: limb(q, pts, wide, '#ffffff', end)


class Low(Pix):
    """Everything drawn on it ends up <by> pixels lower: room over somebody's head without counting it all again."""
    def __init__(self, w, h, by):
        super().__init__(w, h)
        self.by = by

    def dot(self, x, y, col):
        super().dot(x, y + self.by, col)

    def line(self, pts, col, width=1):
        super().line([(x, y + self.by) for x, y in pts], col, width)

    def rect(self, x, y, w, h, col):
        super().rect(x, y + self.by, w, h, col)


def layer(p, draw, mat, line=True, plain=layer):
    if not isinstance(p, Low):
        return plain(p, draw, mat, line)

    def lower(q):
        for name in ('poly', 'line'):
            was = getattr(q, name)
            setattr(q, name, lambda pts, *a, was=was: was([(x, y + p.by) for x, y in pts], *a))
        dot = q.dot
        q.dot = lambda x, y, col: dot(x, y + p.by, col)
        draw(q)
        q.dot = dot
    plain(p, lower, mat, line)


def poly(pts):
    return lambda q: q.poly(pts, '#ffffff')


def blob(pts, k=6):
    return lambda q: q.poly(curve(pts + [pts[0]], k), '#ffffff')


# ------------------------------------------------------------------ the ice machine: she carries it like a snail does its
# house, bent double under it, with a bucket on her hip and one hand up: that's close enough
def keepsake(f):
    riled, u = f >= 2, f % 2
    p = Low(68, 76, 8)
    up = -5 if riled else 0
    # skirts, frozen stiff: the hem's all icicles
    hem = [(18, 58), (20, 65), (23, 59), (27, 67), (31, 60), (35, 66), (39, 60), (44, 67), (48, 59), (52, 64), (55, 56)]
    layer(p, poly([(30, 38), (48, 38), (52, 48)] + hem[::-1] + [(24, 48)]), PLUM)
    for x, y in ((29, 57), (39, 58), (47, 57)):
        p.line([(x + 3, 46), (x, y)], PLUM[2])
    layer(p, poly([(17, 56), (55, 54), (55, 57)] + hem[::-1][1:-1] + [(17, 59)]), ICE)
    # the machine
    b = u
    layer(p, poly([(38, 14 + b), (58, 9 + b), (65, 40 + b), (45, 46 + b)]), STEEL)
    layer(p, poly([(41, 18 + b), (56, 14 + b), (59, 26 + b), (44, 30 + b)]), BLACK)
    for i in range(3):
        p.line([(43 + i, 20 + i * 4 + b), (55 + i, 17 + i * 4 + b)], STEEL[2])
    layer(p, poly([(46, 34 + b), (60, 30 + b), (61, 37 + b), (47, 41 + b)]), BLACK)
    for x, y in ((48, 36), (53, 35), (57, 34)):
        layer(p, rows(x, y - (x == 53) * 2 + b, ['aaaa'] * 4), ICE)
    if riled:
        # its lid's blown open
        layer(p, poly([(38, 13 + b), (57, 8 + b), (66, 0 + b), (63, 0 + b), (55, 4 + b), (37, 9 + b)]), STEEL)
        for x, y in ((45, 2 - u), (54, -5 + u), (39, -4 + u)):
            layer(p, rows(x, y, ['aaaa'] * 4), ICE)
    else:
        layer(p, poly([(36, 12 + b), (58, 6 + b), (59, 9 + b), (37, 15 + b)]), STEEL)
    # her back and her long neck
    layer(p, blob([(30, 41), (29, 32), (31, 24), (37, 22), (43, 28), (45, 36), (46, 42)]), PLUM)
    layer(p, L([(34, 26), (27, 22 + up // 2), (20, 18 + up + u)], 6, 4), ICE)
    layer(p, blob([(29, 27), (28, 21), (34, 18), (39, 23), (36, 28)]), LINEN)
    # head, and hair done up in icicles
    hy = 7 + up + u
    layer(p, poly([(20, hy + 1), (29, hy - 7), (28, hy), (35, hy + 1), (28, hy + 4), (20, hy + 6)]), ICE)
    layer(p, blob([(20, hy), (22, hy - 5), (28, hy - 5), (30, hy), (28, hy + 5), (22, hy + 5)]), ICE)
    p.line([(23, hy + 1), (25, hy - 2), (27, hy)], ICE[2])
    layer(p, blob([(8, hy + 4), (13, hy), (20, hy + 1), (24, hy + 6), (22, hy + 13), (15, hy + 15), (9, hy + 11)]), BLACK)
    layer(p, poly([(7, hy + 4), (12, hy - 1), (21, hy), (25, hy + 6), (20, hy + 4), (18, hy + 7), (15, hy + 3), (12, hy + 6), (11, hy + 3)]), ICE)
    if riled:
        p.art(10, hy + 7, ['r....r', 'rr..rr'], {'r': MAD}); p.art(10, hy + 10, ['wwwwww', 'w.ww.w'], {'w': WHITE})
    else:
        p.art(10, hy + 7, ['eee.eee', '.e...e.', '.......', '.eee...'], {'e': EYE})
    # the bucket, and who's in it
    y = 42 + u
    layer(p, rows(22, y - 5, ['aa.......', 'aaaaa....', '.aaaaaaa.', '...aaaaaa', '.....aaaa']), CARROT)
    layer(p, poly([(20, y), (36, y), (34, y + 12), (23, y + 12)]), STEEL)
    p.rect(21, y, 15, 2, ICE[1]); p.rect(23, y + 5, 2, 3, INK); p.rect(28, y + 5, 2, 3, INK)
    layer(p, L([(39, 30), (47, 41), (44, 52), (36, 53)], 6, 4), PLUM)
    layer(p, rows(31, 50 + u, ['.aaa', 'aaaa', 'aaaa', '.aaa']), LINEN)
    # the other hand
    if riled:
        layer(p, rows(3, 18 + u, ['aaaaa'] * 5), ICE)
        layer(p, L([(9, 32), (1, 28), (1, 21 + u)], 2), STEEL); layer(p, L([(9, 31), (11, 26), (10, 20 + u)], 2), STEEL)
        layer(p, L([(31, 27), (23, 33), (14, 32)], 6, 4), PLUM)
        layer(p, rows(7, 29, ['.aaaa', 'aaaaa', 'aaaaa', '.aaa.']), LINEN)
    else:
        layer(p, L([(31, 27), (22, 32), (11, 30 + u)], 6, 4), PLUM)
        layer(p, rows(5, 23 + u, ['a.a.a.', 'a.a.a.', 'aaaaa.', 'aaaaaa', 'aaaaaa', '.aaaa.']), LINEN)
    return p


# ------------------------------------------------------------------ the snowman: he used to be in the Frost Legion. He leans
# away from everything, under an umbrella, indoors
def drifton(f):
    riled, u = f >= 2, f % 2
    p, q = Pix(56, 64), Pix(56, 54)
    # what's run off him already
    layer(q, blob([(6, 51), (15, 48), (36, 48), (45, 51), (34, 53), (15, 53)]), PUDDLE)
    # three balls, each further back than the one below
    layer(q, blob([(11, 43), (14, 35), (23, 32), (32, 36), (35, 44), (31, 51), (15, 51)]), SNOW)
    mx = 23 if riled else 21
    layer(q, blob([(mx, 30 + u), (mx + 3, 24 + u), (mx + 10, 22 + u), (mx + 17, 26 + u), (mx + 17, 33 + u), (mx + 11, 37 + u), (mx + 3, 36 + u)]), SNOW)
    for y in (28, 32):
        q.rect(mx + 5, y + u, 2, 2, INK)
    hx, hy = (21, 8 + u) if riled else (29, 9 + u)
    layer(q, blob([(hx, hy + 8), (hx + 2, hy + 2), (hx + 8, hy), (hx + 14, hy + 3), (hx + 15, hy + 9), (hx + 11, hy + 14), (hx + 4, hy + 14)]), SNOW)
    layer(q, rows(hx + 1, hy + 13, ['.aaaaaaaaaaaa', 'aaaaaaaaaaaaa', '.aaaaaaaaaaa.']), RED)
    layer(q, poly([(hx + 10, hy + 15), (hx + 19, hy + 18 - u * 2), (hx + 22, hy + 24 - u * 3), (hx + 17, hy + 22 - u), (hx + 12, hy + 19)]), RED)
    if riled:
        q.art(hx + 2, hy + 3, ['kk....kk', '.kk..kk.', '.kk..kk.'], {'k': INK}); q.art(hx + 3, hy + 10, ['k.k.k.k', '.k.k.k.'], {'k': INK})
    else:
        # one eye open, to check on you; his mouth's a wobble
        q.art(hx + 2, hy + 5, ['......kk', 'kkk..kkk', '.....kkk', '......kk'], {'k': INK}); q.art(hx + 3, hy + 11, ['.k.k.', 'k.k.k'], {'k': INK})
        q.rect(hx + 8, hy + 6, 1, 1, WHITE)
    layer(q, rows(hx - 6, hy + 7, ['....aaaa', 'aaaaaaaa', '..aaaaaa']), ORANGE)
    p.paste(q, 0, 10)
    if riled:
        # shut, and held like a sword he's never used
        layer(p, L([(38, 38 + u), (47, 34), (49, 23 - u)], 3, 2), WOOD)
        layer(p, L([(48, 25 - u), (52, 21 - u)], 2), WOOD)
        layer(p, blob([(43, 19 - u), (45, 13 - u), (50, 12 - u), (54, 17 - u), (51, 22 - u), (46, 23 - u)]), SNOW)
        layer(p, L([(11, 36), (14, 44)], 2), WOOD)
        layer(p, poly([(7, 36), (13, 34), (9, 14), (3, 4), (3, 17)]), RED)
        p.line([(4, 9), (9, 33)], RED[2]); layer(p, rows(2, 1, ['aa', 'aa', 'aa', '.a']), WOOD)
        layer(p, L([(26, 38 + u), (18, 43), (11, 38)], 3, 2), WOOD)
    else:
        # tilted at you like a shield, both hands on it
        layer(p, L([(16, 14), (25, 42)], 2), WOOD); layer(p, L([(25, 42), (24, 46), (21, 45)], 2), WOOD)
        layer(p, poly([(1, 24), (2, 15), (6, 8), (13, 3), (22, 1), (31, 3), (38, 8), (30, 9), (27, 13), (20, 13), (16, 18), (10, 18), (7, 23)]), RED)
        p.line([(13, 4), (10, 17)], RED[2]); p.line([(14, 4), (26, 12)], RED[2])
        layer(p, L([(13, 3), (11, 0)], 2), WOOD)
        layer(p, L([(38, 40 + u), (33, 46), (25, 39)], 3, 2), WOOD); layer(p, L([(25, 38 + u), (17, 38), (21, 33)], 3, 2), WOOD)
    return p


ALL = {'Keepsake': keepsake, 'Drifton': drifton}


def show(path, zoom=5):
    """Calm and riled, side by side, the way nick gets to see them."""
    o = Image.new('RGBA', (sum(2 * (fn(0).w * zoom + 20) for fn in ALL.values()) + 20, 78 * zoom + 20), (60, 50, 90, 255))
    x = 20
    for fn in ALL.values():
        for k in (0, 2):
            q = fn(k)
            print(fn.__name__, k, len(colours(q.im)))
            o.alpha_composite(q.im.resize((q.w * zoom, q.h * zoom), 0), (x, 78 * zoom + 10 - q.h * zoom))
            x += q.w * zoom + 20
    o.save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        show(sys.argv[1])
    else:
        os.makedirs(OUT, exist_ok=True)
        for name, fn in ALL.items():
            sheet([fn(f) for f in range(4)], os.path.join(OUT, name + '.png'))
