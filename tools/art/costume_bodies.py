"""
Who a room's object turns into, for the enemies the game makes by itself (DarkWorld/Chapters/Costume.cs). Three somebodies,
each with a place for the object: on a porter's back, on a dandy's head, in a warden's hands. Written as text, a letter a pixel, to
DarkWorld/Foes/Bodies.txt, so that the game can dye the coat and put any object in, a modded one too.
"""
import os, sys
from darkart import *

LIN = ('#ffffff', '#ffffff', '#b9b4e0')
BLACK = (INK, INK, INK)
HAND = ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']
blob = lambda pts: lambda q: q.poly(curve(pts + [pts[0]], 6), '#ffffff')
bent = lambda pts, wide, end=None: lambda q: limb(q, pts, wide, '#ffffff', end)
poly = lambda pts: lambda q: q.poly(pts, '#ffffff')

# Colours standing in for the coat's, the scarf's and so on: the letters the game knows them by
COAT, SCARF, SHOE = ('#010101', '#020202', '#030303'), ('#040404', '#040404', '#050505'), ('#060606', '#060606', '#070707')
LETTERS = {'#010101': 'L', '#020202': 'M', '#030303': 'D', '#040404': 'A', '#050505': 'a', '#060606': 'B', '#070707': 'b',
           '#ffffff': 'W', '#b9b4e0': 'S', INK: 'K', '#080808': 'E', '#090909': 'T'}
EYE, TOOTH = '#080808', '#090909'
W, H = 58, 60


def face(p, x, y, riled, grin=True):
    """Two lights in the dark, looking left."""
    if riled:
        p.art(x, y, ['e....e', 'ee..ee'], {'e': EYE})
        if grin:
            p.art(x, y + 4, ['tttttt', 't.tt.t'], {'t': TOOTH})
    else:
        p.art(x, y, ['e...e', 'e...e', 'e...e'], {'e': EYE})


def porter(f):
    """Bent double under it. When he's cross it's over his head, and then it's yours."""
    riled, u = f >= 2, f % 2
    back, p = Pix(W, H), Pix(W, H)
    if riled:
        layer(back, bent([(36, 32), (45, 28), (42, 20 + u)], 5, 4), COAT)
        layer(p, bent([(34, 42), (42, 47), (45, 54)], 6, 4), COAT); layer(p, rows(40, 54, ['..aaaa', 'aaaaaa', 'aaaaaa']), SHOE)
        layer(p, bent([(29, 42), (22, 47), (20, 54)], 6, 4), COAT); layer(p, rows(12, 54, ['...aaaaaa', 'aaaaaaaaa', 'aaaaaaaaa']), SHOE)
        layer(p, blob([(25, 31), (32, 27), (40, 31), (41, 40), (35, 46), (27, 45), (23, 38)]), COAT)
        layer(p, blob([(16, 28), (21, 24), (29, 24), (33, 29), (31, 36), (24, 38), (17, 35)]), BLACK)
        face(p, 18, 28, True)
        layer(p, rows(24, 37, ['..aaaaaaaa', 'aaaaaaaaaa', '.aaaaaaa..']), SCARF)
        layer(p, bent([(38, 38), (46, 38 + u), (52, 35 - u)], 4, 2), SCARF)
        layer(p, bent([(27, 40), (12, 38), (13, 22 + u)], 5, 4), COAT)
        for x in (11, 39):
            layer(p, rows(x, 18 + u, HAND), LIN)
        return back, p, (28, 19 + u)
    layer(p, bent([(41, 42), (47, 47), (45, 54)], 6, 4), COAT); layer(p, rows(39, 54, ['...aaaaaa', 'aaaaaaaaa', 'aaaaaaaaa']), SHOE)
    layer(p, bent([(30, 43), (23, 47), (24, 54)], 6, 4), COAT); layer(p, rows(17, 54, ['...aaaaaa', 'aaaaaaaaa', 'aaaaaaaaa']), SHOE)
    layer(p, blob([(23, 32 + u), (33, 30 + u), (45, 31 + u), (50, 38 + u), (47, 45), (37, 47), (27, 44)]), COAT)
    layer(p, blob([(9, 35 + u), (14, 31 + u), (22, 31 + u), (27, 36 + u), (24, 43 + u), (16, 45 + u), (10, 41 + u)]), BLACK)
    face(p, 12, 36 + u, False)
    layer(p, rows(22, 42 + u, ['aaaaaaaa.', 'aaaaaaaaa', '.aaaaaa..']), SCARF); layer(p, bent([(28, 45 + u), (30, 50), (27, 53 + u)], 3, 2), SCARF)
    # a hand back up to steady it
    layer(p, bent([(40, 40 + u), (52, 40 + u), (52, 30 + u)], 5, 4), COAT); layer(p, rows(49, 26 + u, HAND), LIN)
    layer(p, bent([(28, 36 + u), (22, 33 + u), (20, 29 + u)], 5, 4), COAT); layer(p, rows(17, 25 + u, HAND), LIN)
    return back, p, (35, 31 + u)


def dandy(f):
    """It's his hat. He's very pleased with it."""
    riled, u = f >= 2, f % 2
    back, p = Pix(W, H), Pix(W, H)
    if riled:
        layer(p, bent([(35, 40), (45, 44), (51, 53)], 5, 3), LIN); layer(p, rows(47, 53, ['..aaaa', '.aaaaa', 'aaaaaa']), SHOE)
        layer(p, bent([(30, 40), (22, 44), (21, 54)], 5, 3), LIN); layer(p, rows(12, 54, ['....aaaaa', '.aaaaaaaa', 'aaaaaaaaa']), SHOE)
        layer(p, poly([(27, 27), (35, 26), (41, 33), (54, 33 + 2 * u), (48, 38), (55, 43 - u), (43, 43), (34, 45), (28, 41)]), COAT)
        layer(p, bent([(33, 30), (43, 25 + u), (47, 17 + u)], 5, 4), COAT); layer(p, rows(45, 12 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        layer(p, blob([(17, 18 + u), (22, 15 + u), (30, 15 + u), (34, 20 + u), (32, 27 + u), (25, 29 + u), (18, 26 + u)]), BLACK)
        face(p, 19, 20 + u, True)
        layer(p, rows(25, 28 + u, ['.aa.aa.aa', 'aaaaaaaaa', '.aa.aa.aa']), SCARF)
        layer(p, bent([(29, 33 + u), (17, 38 + u), (8, 32 + u)], 5, 4), COAT); layer(p, rows(4, 26 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        return back, p, (26, 18 + u)
    for a, b in (((33, 43), (39, 54)), ((29, 43), (24, 54))):
        layer(p, bent([a, ((a[0] + b[0]) // 2 + 1, 48), b], 4, 3), LIN)
        layer(p, rows(b[0] - 7, 54, ['.....aaaa', '.aaaaaaaa', 'aaaaaaaaa']), SHOE)
    # a coat with a waist to it, and tails
    layer(p, poly([(26, 27 + u), (35, 27 + u), (37, 34), (42, 41), (48, 47 + u), (40, 46), (36, 49), (32, 44), (25, 44), (27, 35)]), COAT)
    layer(p, bent([(35, 30 + u), (44, 34 + u), (37, 39 + u)], 5, 4), COAT); layer(p, rows(34, 36 + u, HAND), LIN)
    layer(p, blob([(18, 18 + u), (23, 14 + u), (31, 14 + u), (35, 19 + u), (33, 26 + u), (26, 28 + u), (19, 25 + u)]), BLACK)
    face(p, 21, 20 + u, False, False)
    layer(p, rows(25, 27 + u, ['.aa.aa.aa', 'aaaaaaaaa', '.aa.aa.aa']), SCARF)
    # tipping it to you
    layer(p, bent([(27, 32 + u), (15, 33 + u), (12, 21 + u)], 5, 4), COAT); layer(p, rows(10, 16 + u, HAND), LIN)
    return back, p, (27, 18 + u)


def warden(f):
    """Nobody much, in a big hooded cape. It's holding on to the one thing it was left with."""
    riled, u = f >= 2, f % 2
    back, p = Pix(W, H), Pix(W, H)
    if riled:
        layer(p, poly([(26, 22), (37, 18), (45, 24), (57, 20 + 2 * u), (51, 30), (57, 38 - u), (49, 40), (52, 52 + u), (43, 47), (36, 56), (32, 46), (24, 50 - u), (27, 36)]), COAT)
        layer(p, blob([(20, 19), (27, 11), (37, 11), (43, 19), (41, 29), (31, 33), (22, 29)]), COAT)
        layer(p, blob([(18, 20), (23, 15), (31, 16), (34, 22), (31, 29), (24, 31), (19, 27)]), BLACK); face(p, 19, 20, True)
        layer(p, rows(27, 31, ['.aaaaaaaa.', 'aaaaaaaaaa']), SCARF)
        layer(p, bent([(30, 36), (20, 40 + u), (13, 33 + u)], 7, 5), COAT); layer(p, rows(10, 29 + u, HAND), LIN)
        layer(back, bent([(24, 34), (14, 30), (7, 32 + u)], 6, 5), COAT); layer(back, rows(4, 29 + u, HAND), LIN)
        return back, p, (11, 32 + u)
    layer(p, poly([(26, 24 + u), (38, 22 + u), (46, 32), (50, 43), (56, 52 + u), (47, 50), (42, 56 - u), (36, 50), (29, 53 + u), (25, 45), (23, 34)]), COAT)
    layer(p, blob([(21, 20 + u), (28, 11 + u), (36, 9 + u), (46, 13 + u), (43, 24 + u), (40, 31 + u), (30, 33 + u), (22, 30 + u)]), COAT)
    layer(p, blob([(19, 21 + u), (24, 16 + u), (31, 17 + u), (34, 23 + u), (31, 30 + u), (24, 31 + u), (19, 28 + u)]), BLACK); face(p, 21, 22 + u, False)
    layer(p, rows(26, 31 + u, ['.aaaaaaaa.', 'aaaaaaaaaa']), SCARF)
    layer(p, bent([(33, 36 + u), (25, 43 + u), (15, 41 + u)], 7, 5), COAT); layer(p, rows(12, 39 + u, HAND), LIN)
    layer(back, bent([(27, 36), (18, 38 + u), (10, 40 + u)], 6, 5), COAT); layer(back, rows(6, 40 + u, HAND), LIN)
    return back, p, (11, 42 + u)


def strider(f):
    """For a creature that has a head of its own: a long coat, walking like it owns the place."""
    riled, u = f >= 2, f % 2
    back, p = Pix(W, H), Pix(W, H)
    if riled:
        layer(back, bent([(34, 29), (44, 24 + u), (47, 15 + u)], 5, 4), COAT); layer(back, rows(45, 10 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        layer(p, bent([(35, 41), (45, 45), (51, 53)], 5, 3), LIN); layer(p, rows(47, 53, ['..aaaa', '.aaaaa', 'aaaaaa']), SHOE)
        layer(p, bent([(30, 41), (21, 45), (21, 54)], 5, 3), LIN); layer(p, rows(12, 54, ['....aaaaa', '.aaaaaaaa', 'aaaaaaaaa']), SHOE)
        layer(p, poly([(24, 27), (34, 26), (41, 33), (55, 32 + 2 * u), (49, 38), (56, 44 - u), (43, 44), (34, 46), (27, 42)]), COAT)
        layer(p, bent([(28, 32 + u), (16, 38 + u), (7, 33 + u)], 6, 4), COAT); layer(p, rows(3, 27 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        layer(p, rows(20, 26 + u, ['.aaaaaaaaaa.', 'aaaaaaaaaaaa', '.aaaaaaaaaa.']), SCARF); layer(p, bent([(31, 28 + u), (40, 25 + u), (48, 28 - u)], 4, 2), SCARF)
        return back, p, (24, 28 + u)
    layer(back, bent([(33, 31 + u), (43, 35 + u), (40, 42 + u)], 5, 4), COAT); layer(back, rows(37, 41 + u, HAND), LIN)
    for a, k, b in (((33, 43), (40, 48), (42, 54)), ((29, 43), (24, 48), (22, 54))):
        layer(p, bent([a, k, b], 5, 3), LIN)
        layer(p, rows(b[0] - 7, 54, ['.....aaaa', '.aaaaaaaa', 'aaaaaaaaa']), SHOE)
    layer(p, poly([(24, 27 + u), (35, 27 + u), (38, 35), (43, 42), (50, 49 + u), (41, 47), (37, 51), (32, 45), (24, 46), (26, 36)]), COAT)
    layer(p, rows(23, 26 + u, ['.aaaaaaaaaa.', 'aaaaaaaaaaaa', '.aaaaaaaaaa.']), SCARF); layer(p, bent([(33, 29 + u), (38, 34 + u), (36, 41 + u)], 4, 2), SCARF)
    layer(p, bent([(28, 32 + u), (20, 38 + u), (12, 35 + u)], 6, 4), COAT); layer(p, rows(8, 32 + u, HAND), LIN)
    return back, p, (28, 28 + u)


def drifter(f):
    """The same for one that never needed legs."""
    riled, u = f >= 2, f % 2
    back, p = Pix(W, H), Pix(W, H)
    if riled:
        layer(back, bent([(34, 28), (44, 23 + u), (48, 14 + u)], 6, 5), COAT); layer(back, rows(46, 9 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        layer(p, poly([(23, 25), (34, 24), (43, 28), (56, 26 + 2 * u), (50, 33), (57, 40 - u), (48, 41), (52, 51 + u), (41, 46), (35, 54), (31, 45), (24, 47 - u), (26, 36)]), COAT)
        layer(p, bent([(28, 31 + u), (16, 36 + u), (8, 30 + u)], 7, 5), COAT); layer(p, rows(4, 24 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), LIN)
        layer(p, rows(20, 24 + u, ['.aaaaaaaaaa.', 'aaaaaaaaaaaa', '.aaaaaaaaaa.']), SCARF)
        return back, p, (25, 26 + u)
    layer(p, poly([(24, 25 + u), (36, 25 + u), (43, 34), (46, 43), (54, 52 + u), (45, 50), (40, 56 - u), (34, 49), (28, 52 + u), (25, 44), (22, 34)]), COAT)
    layer(p, bent([(34, 32 + u), (40, 38 + u), (28, 41 + u)], 6, 5), COAT); layer(p, bent([(26, 32 + u), (18, 38 + u), (22, 42 + u)], 6, 5), COAT)
    for x in (20, 25):
        layer(p, rows(x, 40 + u, HAND), LIN)
    layer(p, rows(23, 24 + u, ['.aaaaaaaaaaa.', 'aaaaaaaaaaaaa', '.aaaaaaaaaaa.']), SCARF)
    return back, p, (28, 26 + u)


ALL = dict(Porter=porter, Dandy=dandy, Warden=warden, Strider=strider, Drifter=drifter)
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Bodies.txt')


def text(p):
    out = []
    for y in range(p.h):
        r = ''
        for x in range(p.w):
            q = p.im.getpixel((x, y))
            r += '.' if q[3] == 0 else LETTERS['#%02x%02x%02x' % q[:3]]
        out.append(r)
    return out


if __name__ == '__main__':
    with open(OUT, 'w', newline='\n') as o:
        for name, draw in ALL.items():
            for f in range(4):
                back, front, (x, y) = draw(f)
                o.write(f'{name} {f} {x} {y}\n')
                for a, b in zip(text(back), text(front)):
                    o.write(f'{a} {b}\n')
