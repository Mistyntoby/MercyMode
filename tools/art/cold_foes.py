"""
Cold Storage's people. Same hand as the house's: see darkart.py for the rules and house_foes.py for how it goes.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Cold')
# light, mid, dark
ICE = ('#e6fbff', '#86d2f4', '#4a7fd0')
STEEL = ('#c9d3ee', '#8792bd', '#525a8c')
ROSE = ('#ff9ad2', '#dc3f98', '#7d2070')
SNOW = ('#ffffff', '#dfeaff', '#93a8e0')
PUDDLE = (SNOW[1], ICE[1], SNOW[2])
RED = ('#ff6a78', '#e02f4e', '#8e1c4a')
WOOD = ('#b07a5a', '#7a4a3c', '#4c2c34')
ORANGE = ('#ffb04a', '#ff8a2a', WOOD[0])
CARROT = (ORANGE[1],) * 3
BLACK = (INK, INK, INK)
NAVY = ('#6a7cc8', '#36407c', '#1e2250')
FUR = ('#ffdca8', '#ec9a5c', '#a4523e')
BONE = ('#fff2d6', '#dcc6a4', '#94745e')
BEARD = ('#ffb85e', '#e0702a', '#8c3420')
WHITE = '#ffffff'


def L(pts, wide, end=None):
    return lambda q: limb(q, pts, wide, '#ffffff', end)


def poly(pts):
    return lambda q: q.poly(pts, '#ffffff')


def blob(pts, k=6):
    return lambda q: q.poly(curve(pts + [pts[0]], k), '#ffffff')


def hand(p, x, y, mat=SNOW):
    layer(p, rows(x, y, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), mat)


def bucket(p, x, y):
    layer(p, rows(x + 1, y - 5, ['aa.......', 'aaaaa....', '.aaaaaaa.', '...aaaaaa', '.....aaaa']), CARROT)
    layer(p, poly([(x, y), (x + 14, y), (x + 12, y + 11), (x + 2, y + 11)]), STEEL)
    p.rect(x + 1, y, 13, 1, WHITE); p.rect(x + 3, y + 4, 2, 3, INK); p.rect(x + 8, y + 4, 2, 3, INK)


# ------------------------------------------------------------------ the ice machine and her lady: Miss Keepsake doesn't walk
# among people, she's carried. It sulks along on its knuckles, she sits on the lid with him in her lap
def keepsake(f):
    riled, u = f >= 2, f % 2
    p = Pix(76, 78)
    up = -2 if riled else 0
    # its far arm
    layer(p, L([(62, 48), (70, 58), (68, 73)], 8, 7), ICE); layer(p, blob([(60, 73), (65, 68), (73, 69), (74, 76), (61, 76)]), ICE)
    layer(p, poly([(13, 42), (64, 37), (66, 73), (17, 76)]), STEEL)
    for x in (22, 51):
        layer(p, rows(x, 74, ['aaaaaaaa'] * 3), (STEEL[2],) * 3)
    for i in range(3):
        p.line([(50, 63 + i * 4), (61, 62 + i * 4)], INK)
    if riled:
        # blown open: two eyes in the dark behind the ice
        layer(p, poly([(12, 40), (64, 34), (65, 57), (15, 62)]), BLACK)
        p.art(22, 46 - u, ['rr......', 'rrrr....', 'rwwrrr..', '.rrrrrrr'], {'r': ROSE[1], 'w': WHITE})
        p.art(41, 44 - u, ['......rr', '....rrrr', '..rrrwwr', 'rrrrrrr.'], {'r': ROSE[1], 'w': WHITE})
        for x, y in ((17, 56), (24, 54), (31, 56), (38, 53), (45, 55), (52, 52), (58, 53)):
            layer(p, rows(x, y - u, ['aaaaa'] * 5), ICE)
    else:
        layer(p, poly([(17, 59), (46, 56), (46, 66), (18, 69)]), BLACK)
        for x, y in ((21, 62), (27, 60), (33, 61), (39, 58)):
            layer(p, rows(x, y, ['aaaaa'] * 5), ICE)
        for x, y in ((20, 49), (38, 47)):
            p.rect(x, y, 10, 6, INK); p.rect(x + 1, y + 2, 8, 3, WHITE); p.rect(x + 2, y + 2, 3, 3, INK)
    # the lid's its brow
    layer(p, poly([(8, 38 + up), (66, 32 + up), (69, 40 + up), (10, 47 + up)]), STEEL)
    for x in (13, 33, 52, 60):
        y = 46 + up - (x - 10) // 9
        layer(p, poly([(x, y), (x + 4, y - 1), (x + 2, y + 5)]), ICE)
    # her, side-saddle
    y = up + u
    layer(p, blob([(30, 34 + y), (33, 28 + y), (42, 25 + y), (50, 29 + y), (52, 35 + y)]), ROSE)
    layer(p, L([(42, 31 + y), (29, 31 + y), (23, 41 + y)], 6, 4), ROSE); layer(p, rows(17, 40 + y, ['...aaa', '.aaaaa', 'aaaaaa']), SNOW)
    hy = (9 if riled else 11) + u
    layer(p, poly([(38, hy + 11), (48, hy + 11), (50, 31 + y), (39, 32 + y)]), ROSE)
    layer(p, blob([(34, hy + 13), (39, hy + 10), (48, hy + 10), (52, hy + 14), (46, hy + 17), (39, hy + 17)]), SNOW)
    if riled:
        # tongs, for touching people with
        layer(p, rows(6, 11 + u, ['aaaa'] * 4), ICE)
        layer(p, L([(17, 20 + u), (9, 19 + u), (5, 15 + u)], 2), STEEL); layer(p, L([(17, 19 + u), (14, 12 + u), (8, 9 + u)], 2), STEEL)
        layer(p, L([(40, hy + 15), (28, hy + 17), (18, 20 + u)], 5, 4), ROSE); hand(p, 15, 18 + u)
        bucket(p, 48, 23 + y); layer(p, L([(48, hy + 15), (59, hy + 16), (61, 27 + y)], 5, 4), ROSE); hand(p, 59, 26 + y)
    else:
        bucket(p, 26, 22 + y); layer(p, L([(48, hy + 15), (50, 28 + y), (41, 29 + y)], 5, 4), ROSE); hand(p, 37, 27 + y)
    # snow, whipped up into a hairdo, and an ice-blue face under it
    hx = 32 if riled else 34
    for dx, dy, w, h in ((12, -10, 5, 5), (8, -9, 10, 6), (4, -7, 15, 7), (0, -4, 19, 8)):
        layer(p, blob([(hx + dx, hy + dy + h * .6), (hx + dx + w * .3, hy + dy), (hx + dx + w * .8, hy + dy + h * .1), (hx + dx + w, hy + dy + h * .6), (hx + dx + w * .5, hy + dy + h)]), SNOW)
    layer(p, blob([(hx, hy + 4), (hx + 2, hy), (hx + 12, hy), (hx + 14, hy + 5), (hx + 12, hy + 10), (hx + 6, hy + 13), (hx + 1, hy + 10)]), ICE)
    layer(p, blob([(hx + 11, hy + 1), (hx + 16, hy - 1), (hx + 18, hy + 4), (hx + 15, hy + 9), (hx + 12, hy + 6)]), SNOW)
    layer(p, rows(hx - 1, hy - 3, ['..aaaaaaaaaaa', '.aaaaaaaaaaaa', 'aaaa.aaaa.aa.', '.aa...aa.....']), SNOW)
    if riled:
        p.art(hx + 1, hy + 3, ['kk....kk', '.kk..kk.', '.rr..rr.'], {'k': INK, 'r': ROSE[1]})
        p.art(hx + 2, hy + 7, ['kkkkkk', 'wkwwkw', 'kkkkkk'], {'k': INK, 'w': WHITE})
    else:
        p.art(hx + 1, hy + 4, ['kkk..kkk', '.kk...kk', '.kk...kk'], {'k': INK}); p.art(hx + 3, hy + 9, ['rrr'], {'r': ROSE[1]})
    # its near arm
    if riled:
        layer(p, L([(16, 50), (5, 48), (6, 36 + u)], 8, 7), ICE); layer(p, blob([(1, 35 + u), (2, 28 + u), (10, 27 + u), (13, 33 + u), (9, 38 + u), (3, 38 + u)]), ICE)
        for i in (4, 6, 9):
            p.line([(i, 30 + u), (i, 33 + u)], ICE[2])
    else:
        layer(p, L([(15, 50), (7, 58), (9, 72)], 8, 7), ICE); layer(p, blob([(1, 73), (4, 67), (13, 68), (16, 76), (2, 76)]), ICE)
    return p


# ------------------------------------------------------------------ the penguin on the door: up on his toes with the thermometer
# in your face, and off along the floor on his belly when it's bad news
def tagsby(f):
    riled, u = f >= 2, f % 2
    p = Pix(62, 52)

    def thermometer(x, y, tip):
        layer(p, L([(x, y), tip], 4), SNOW); p.line([(x, y), ((x + tip[0]) // 2, (y + tip[1]) // 2)] if not riled else [(x, y), tip], RED[1])
        layer(p, blob([(tip[0] - 3, tip[1]), (tip[0], tip[1] - 3), (tip[0] + 3, tip[1]), (tip[0], tip[1] + 3)]), RED)

    def cap(x, y):
        layer(p, poly([(x + 2, y + 5), (x + 1, y), (x + 8, y - 3), (x + 17, y), (x + 15, y + 6)]), RED)
        layer(p, rows(x - 4, y + 4, ['.aaaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaaaa', 'aaaaaaa...........']), NAVY)
        p.rect(x + 6, y, 3, 3, ORANGE[0])
    if riled:
        for a in ([(58, 47), (61, 47)], [(53, 50), (61, 50)]):
            p.line(a, ICE[1])
        layer(p, L([(47, 38), (56, 33 - u)], 5, 4), ORANGE); layer(p, L([(48, 42), (58, 41 + u)], 5, 4), ORANGE)
        layer(p, blob([(14, 36 + u), (24, 28 + u), (38, 27), (50, 34), (53, 40), (46, 47), (22, 48)]), NAVY)
        layer(p, blob([(14, 41 + u), (26, 40), (42, 43), (45, 47), (30, 49), (18, 48)]), SNOW)
        layer(p, poly([(32, 32), (42, 30), (53, 17 - u * 2), (56, 20 - u * 2), (47, 36)]), NAVY)
        layer(p, blob([(12, 33 + u), (13, 24 + u), (20, 20 + u), (28, 23 + u), (31, 31 + u), (27, 39 + u), (17, 40 + u)]), NAVY)
        layer(p, blob([(12, 32 + u), (14, 27 + u), (20, 27 + u), (24, 32 + u), (21, 38 + u), (15, 38 + u)]), SNOW)
        p.art(13, 29 + u, ['kk...kk', '.kk.kk.', '.rr.rr.'], {'k': INK, 'r': RED[1]})
        layer(p, rows(6, 32 + u, ['.....aaaa', '..aaaaaaa', 'aaaaaaaaa']), ORANGE); layer(p, rows(8, 37 + u, ['aaaaaaa', '.aaaaaa']), ORANGE)
        cap(14, 18 + u)
        thermometer(23, 45, (4, 44 + u)); layer(p, L([(30, 40), (25, 45), (18, 45)], 6, 4), NAVY)
    else:
        layer(p, rows(22, 47, ['...aaaaaa', '.aaaaaaaa', 'aaaaaaaaa']), ORANGE); layer(p, rows(36, 45, ['...aaaaa', '.aaaaaaa', 'aaaaaa..']), ORANGE)
        # a coat tail of a tail, and the board he writes it all down on
        layer(p, poly([(42, 34), (54, 44), (45, 45), (38, 42)]), NAVY)
        layer(p, blob([(22, 40), (19, 30), (24, 20), (34, 17), (43, 25), (47, 36), (43, 45), (32, 48), (25, 46)]), NAVY)
        layer(p, blob([(21, 39), (19, 30), (24, 23), (31, 26), (35, 37), (32, 46), (25, 45)]), SNOW)
        layer(p, blob([(13, 14 + u), (15, 7 + u), (22, 4 + u), (31, 7 + u), (34, 14 + u), (30, 22 + u), (18, 22 + u)]), NAVY)
        layer(p, blob([(13, 14 + u), (16, 9 + u), (22, 10 + u), (26, 15 + u), (22, 21 + u), (16, 20 + u)]), SNOW)
        p.art(14, 12 + u, ['kkk.kkk', '.kk..kk', '.kk..kk'], {'k': INK})
        layer(p, rows(7, 14 + u, ['.....aaaa', '..aaaaaaa', 'aaaaaaaaa', '..aaaaaa.']), ORANGE)
        cap(15, 3 + u)
        # his whistle
        p.line([(23, 23), (26, 29), (31, 24)], RED[1]); p.rect(25, 29, 3, 3, ORANGE[0])
        thermometer(12, 30, (4, 21 + u)); layer(p, L([(26, 28), (21, 34), (13, 31)], 6, 4), NAVY)
        layer(p, poly([(47, 26 + u), (57, 24 + u), (59, 37 + u), (49, 39 + u)]), WOOD); layer(p, poly([(49, 28 + u), (56, 27 + u), (57, 35 + u), (50, 36 + u)]), SNOW)
        p.line([(51, 30 + u), (55, 30 + u)], INK); p.line([(51, 33 + u), (54, 33 + u)], INK)
        layer(p, L([(38, 25), (45, 30), (47, 35 + u)], 6, 4), NAVY)
    return p


def tufts(cx, cy, rx, ry, n, deep, turn=0.0):
    """Fur: a ball whose edge is all tufts."""
    from math import cos, sin, pi
    out = []
    for i in range(n * 2):
        a, k = (i + turn) * pi / n, 1 if i % 2 else deep
        out.append((cx + cos(a) * rx * k, cy + sin(a) * ry * k))
    return poly(out)


# ------------------------------------------------------------------ the flinx: the warmest thing in the building, holding on to
# herself so she doesn't hold on to you
def flinka(f):
    riled, u = f >= 2, f % 2
    p = Pix(64, 58)
    cx, cy = (33, 28 + u) if riled else (35, 27 + u)
    if riled:
        layer(p, L([(40, 40), (49, 46), (57, 42 - u)], 5, 4), FUR); layer(p, rows(54, 38 - u, ['.aaa', 'aaaa', 'aaaa', 'aaaa', 'aaa.', 'aa..']), WOOD)
        layer(p, L([(29, 42), (25, 49), (18, 52)], 5, 4), FUR); layer(p, rows(12, 50, ['....aaaa', '.aaaaaaa', 'aaaaaaaa', 'aaaaaaaa']), WOOD)
        layer(p, L([(48, 27), (56, 19), (57, 10 - u)], 7, 5), FUR)
    else:
        # knees together, toes in
        layer(p, L([(31, 42), (33, 48), (29, 53)], 5, 4), FUR); layer(p, L([(40, 42), (37, 48), (41, 53)], 5, 4), FUR)
        layer(p, rows(22, 52, ['...aaaaaa', '.aaaaaaaa', 'aaaaaaaaa', 'aaaaaaaaa']), WOOD); layer(p, rows(37, 53, ['aaaaaaa..', 'aaaaaaaa.', 'aaaaaaaaa', 'aaaaaaaaa']), WOOD)
    # ears, back when she's sorry
    ears = (((26, 14), (19, 6), (15, 2 + u)), ((40, 13), (45, 5), (51, 1 + u))) if riled else (((40, 13), (50, 12), (57, 20 + u)), ((34, 11), (42, 5), (51, 6 + u)))
    for e in ears:
        layer(p, L(list(e), 7, 5), FUR); p.line([e[1], e[2]], FUR[2])
    layer(p, tufts(cx, cy, 20, 18, 13, .86, u * .5), FUR)
    layer(p, tufts(cx - 4, cy - 3, 13, 11, 9, .9), SNOW)
    fx, fy = cx - 13, cy - 8
    if riled:
        p.art(fx + 3, fy - 2, ['.kk....kk.', 'kwwk..kwwk', 'kkwk..kkwk', '.kk....kk.'], {'k': INK, 'w': WHITE})
        layer(p, blob([(fx + 2, fy + 9), (fx + 8, fy + 8), (fx + 14, fy + 9), (fx + 12, fy + 14), (fx + 7, fy + 16), (fx + 3, fy + 14)]), BLACK); p.rect(fx + 5, fy + 13, 6, 2, ROSE[1])
        p.rect(fx + 4, fy + 9, 8, 1, WHITE)
    else:
        # looking at you sideways, mouth shut tight
        p.art(fx + 3, fy - 1, ['kkk...kkk', 'kkw...kkw', 'kkk...kkk'], {'k': INK, 'w': WHITE}); p.art(fx + 2, fy - 3, ['.kk....kk.', 'k........k'], {'k': INK})
        p.art(fx + 4, fy + 11, ['k.k.k', '.k.k.'], {'k': INK})
    layer(p, blob([(fx - 1, fy + 5), (fx + 3, fy + 3), (fx + 8, fy + 4), (fx + 9, fy + 7), (fx + 4, fy + 9), (fx, fy + 8)]), ROSE)
    if riled:
        # incoming
        layer(p, L([(22, 34), (11, 29), (5, 17 + u)], 7, 5), FUR)
        layer(p, blob([(1, 14 + u), (3, 8 + u), (9, 9 + u), (10, 16 + u), (5, 19 + u)]), RED); layer(p, blob([(53, 9 - u), (55, 3 - u), (61, 4 - u), (62, 10 - u), (57, 13 - u)]), RED)
    else:
        # both arms round herself, mittens on
        layer(p, L([(52, 26 + u), (54, 36 + u), (40, 39 + u), (27, 36 + u)], 7, 5), FUR); layer(p, blob([(20, 36 + u), (22, 31 + u), (28, 32 + u), (30, 37 + u), (25, 40 + u)]), RED)
        layer(p, L([(17, 28 + u), (14, 36 + u), (24, 42 + u), (39, 41 + u)], 7, 5), FUR); layer(p, blob([(37, 41 + u), (39, 36 + u), (46, 36 + u), (47, 42 + u), (42, 45 + u)]), RED)
    return p


# ------------------------------------------------------------------ the viking: froze in the middle of a charge, so he's half a
# statue of himself. When it lets go he remembers where he was
def halfdan(f):
    riled, u = f >= 2, f % 2
    p = Pix(76, 70)
    by = u if riled else 0

    iron, beard, bone = (ICE[0],) + STEEL[1:], (ORANGE[0], '#e0702a', WOOD[1]), BONE[:2] + (WOOD[0],)

    def axe(a, b, k):
        layer(p, L([a, b], 3), WOOD)
        x, y = b
        layer(p, poly([(x - k, y - 3), (x + 3 * k, y - 3), (x + 7 * k, y - 7), (x + 9 * k, y), (x + 7 * k, y + 7), (x + 3 * k, y + 3), (x - k, y + 3)]), iron)
    # legs: a great stride
    layer(p, L([(45, 44), (55, 51), (66, 61)], 6, 4), bone); layer(p, poly([(62, 58), (68, 57), (74, 66), (64, 68)]), WOOD)
    layer(p, L([(38, 45), (25, 48), (25, 61)], 6, 4), bone); layer(p, rows(16, 61, ['.....aaaaaa', '..aaaaaaaaa', 'aaaaaaaaaaa', 'aaaaaaaaaaa', 'aaaaaaaaaaa']), WOOD)
    if riled:
        layer(p, L([(50, 28), (61, 27), (68, 17 + u)], 5, 4), bone); hand(p, 66, 14 + u, bone)
    else:
        axe((52, 24), (64, 10), 1); layer(p, L([(45, 28), (56, 30), (54, 20)], 5, 4), bone); hand(p, 52, 17, bone)
    # ribs, what's left of a tunic, a belt
    layer(p, poly([(31, 27 + by), (46, 23 + by), (52, 38), (49, 49), (56, 54), (44, 52), (40, 56), (36, 51), (30, 52), (33, 42)]), RED)
    layer(p, poly([(32, 39), (52, 37), (51, 42), (32, 44)]), WOOD); p.rect(37, 40, 4, 3, ORANGE[0]); p.line([(39, 45), (38, 51)], RED[2])
    layer(p, tufts(48, 27 + by, 10, 7, 9, .75), WOOD)
    # head: skull, helmet, and a beard that kept growing
    hx, hy = (20, 13 + by) if riled else (24, 12)
    layer(p, blob([(hx, hy + 6), (hx + 2, hy), (hx + 10, hy - 2), (hx + 17, hy + 2), (hx + 17, hy + 9), (hx + 11, hy + 13), (hx + 3, hy + 12)]), bone)
    p.rect(hx + 2, hy + 3, 5, 5, INK); p.rect(hx + 9, hy + 3, 5, 5, INK)
    p.rect(hx + 3, hy + 5, 2, 2, RED[0] if riled else ICE[1]); p.rect(hx + 10, hy + 5, 2, 2, RED[0] if riled else ICE[1])
    if riled:
        layer(p, blob([(hx + 1, hy + 10), (hx + 7, hy + 9), (hx + 14, hy + 10), (hx + 13, hy + 18), (hx + 7, hy + 21), (hx + 2, hy + 18)]), BLACK)
        p.art(hx + 2, hy + 10, ['wwkwwkwwkww', 'wwkwwkwwkww'], {'w': WHITE, 'k': INK})
        layer(p, poly([(hx + 15, hy + 7), (hx + 18, hy + 9), (hx + 17, hy + 20), (hx + 9, hy + 31), (hx + 9, hy + 26), (hx + 1, hy + 30), (hx + 4, hy + 24), (hx - 4, hy + 22), (hx + 1, hy + 18), (hx + 7, hy + 21), (hx + 13, hy + 17)]), beard)
    else:
        layer(p, poly([(hx, hy + 9), (hx + 7, hy + 9), (hx + 15, hy + 7), (hx + 18, hy + 14), (hx + 13, hy + 21), (hx + 12, hy + 29), (hx + 7, hy + 24), (hx + 2, hy + 31), (hx + 1, hy + 23), (hx - 4, hy + 24), (hx - 1, hy + 16)]), beard)
        layer(p, blob([(hx + 2, hy + 12), (hx + 6, hy + 11), (hx + 10, hy + 12), (hx + 9, hy + 18), (hx + 5, hy + 19), (hx + 2, hy + 17)]), BLACK); p.rect(hx + 4, hy + 12, 4, 2, WHITE)
        layer(p, poly([(hx - 1, hy + 7), (hx + 2, hy + 8), (hx, hy + 15)]), ICE)
    layer(p, poly([(hx - 1, hy + 1), (hx + 1, hy - 5), (hx + 8, hy - 9), (hx + 16, hy - 5), (hx + 18, hy + 1)]), iron)
    layer(p, rows(hx - 2, hy - 1, ['.aaaaaaaaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaaaaaaaa.']), beard)
    layer(p, L([(hx + 1, hy - 3), (hx - 6, hy - 3), (hx - 8, hy - 10)], 5, 2), bone); layer(p, L([(hx + 16, hy - 4), (hx + 22, hy - 4), (hx + 23, hy - 10)], 5, 2), bone)
    if riled:
        axe((17, 45), (10, 24 + u * 2), -1); layer(p, L([(44, 31), (32, 45), (18, 41)], 5, 4), bone); hand(p, 13, 38, bone)
        for x, y in ((60, 40 - u), (67, 47 + u), (70, 32 + u), (4, 50 - u), (11, 56 + u)):
            layer(p, rows(x, y, ['..aa', '.aaa', 'aaaa', 'aaa.']), ICE)
    else:
        # the shield he can't get his beard off, and the ice up to his middle
        layer(p, blob([(8, 38), (11, 29), (19, 26), (27, 30), (30, 39), (26, 47), (18, 50), (11, 46)]), WOOD)
        layer(p, blob([(12, 38), (14, 32), (19, 30), (25, 33), (26, 39), (23, 44), (18, 46), (14, 43)]), RED)
        layer(p, blob([(16, 38), (19, 35), (22, 38), (19, 41)]), iron)
        layer(p, poly([(hx - 2, 33), (hx + 6, 32), (hx + 2, 41), (hx, 37), (hx - 4, 42)]), beard)
        q = Pix(p.w, p.h)
        # (see-through, so it's lines and corners and not a slab)
        layer(q, poly([(34, 60), (37, 47), (43, 50), (49, 40), (56, 44), (62, 35), (74, 49), (75, 68), (35, 68)]), ICE)
        ice = q.im.load()
        for y in range(p.h):
            for x in range(p.w):
                if ice[x, y] == c(ICE[1]) and p.on(x, y) and p.im.getpixel((x, y)) != c(INK):
                    q.im.putpixel((x, y), c(ICE[2]))
                elif ice[x, y] == c(ICE[1]) and p.on(x, y):
                    q.im.putpixel((x, y), c(INK))
        p.paste(q)
        p.line([(66, 44), (70, 49)], WHITE); p.line([(66, 48), (68, 50)], WHITE); p.line([(43, 55), (40, 60)], WHITE)
        if u:
            p.rect(37, 64, 1, 2, WHITE)
    return p


# ------------------------------------------------------------------ Lumpkin, afterwards: poured out, packed up again, stirred
def lumpkin(f):
    u = f % 2
    p = Pix(52, 50)
    layer(p, blob([(8, 47), (16, 44), (34, 44), (43, 47), (33, 49), (16, 49)]), PUDDLE)
    layer(p, blob([(12, 38), (16, 31), (26, 29), (36, 32), (39, 40), (34, 47), (16, 47)]), SNOW)
    # which way he was stirred
    p.line([(18, 38), (22, 34), (30, 35), (32, 40), (27, 43), (22, 41), (25, 38)], SNOW[2])
    layer(p, L([(33, 34), (43, 28), (48, 18 + u)], 3, 2), WOOD); layer(p, L([(45, 24), (50, 25 + u)], 2), WOOD)
    hy = 13 + u
    layer(p, blob([(14, hy + 9), (16, hy + 3), (24, hy), (33, hy + 3), (35, hy + 10), (31, hy + 17), (18, hy + 17)]), SNOW)
    p.art(19, hy + 6, ['kk....kk', 'kk....kk', 'kk....kk'], {'k': INK})
    # his nose went back in wherever there was room
    layer(p, rows(9, hy + 7, ['aa.......', 'aaaaaa...', '.aaaaaaaa', '...aaaaaa']), CARROT)
    p.art(18, hy + 12, ['k.......k', 'kkkkkkkkk', '.krrrrrk.', '..kkkkk..'], {'k': INK, 'r': ROSE[1]})
    layer(p, L([(17, 34), (8, 29), (3, 19 + u)], 3, 2), WOOD); layer(p, L([(6, 25), (1, 26 + u)], 2), WOOD)
    # her best hat
    layer(p, poly([(20, hy - 1), (17, hy - 11), (31, hy - 13), (32, hy)]), NAVY); p.line([(19, hy - 3), (32, hy - 3)], ROSE[1], 2)
    layer(p, poly([(13, hy + 1), (37, hy - 2), (38, hy + 1), (14, hy + 4)]), NAVY)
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


ALL = {'Keepsake': keepsake, 'Tagsby': tagsby, 'Flinka': flinka, 'Drifton': drifton, 'Halfdan': halfdan, 'Lumpkin': lumpkin}


def show(path, zoom=5, across=3):
    """Calm and riled, side by side, three of them to a row."""
    fns = list(ALL.values())
    lines = [fns[i:i + across] for i in range(0, len(fns), across)]
    o = Image.new('RGBA', (max(sum(2 * fn(0).w * zoom + 40 for fn in li) for li in lines) + 20, len(lines) * (80 * zoom + 10)), (60, 50, 90, 255))
    for i, li in enumerate(lines):
        x = 20
        for fn in li:
            for k in (0, 2):
                q = fn(k)
                print(fn.__name__, k, len(colours(q.im)))
                o.alpha_composite(q.im.resize((q.w * zoom, q.h * zoom), 0), (x, (i + 1) * (80 * zoom + 10) - 10 - q.h * zoom))
                x += q.w * zoom + 20
    o.save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        show(sys.argv[1])
    else:
        os.makedirs(OUT, exist_ok=True)
        for name, fn in ALL.items():
            sheet([fn(f) for f in range(4)], os.path.join(OUT, name + '.png'), 17)
