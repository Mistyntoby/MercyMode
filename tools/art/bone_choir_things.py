"""
The big things in Bone Choir's rooms, in the player's own pixels (1.5 map pixels each, saved at 3x):
DarkWorld/Tiles/BoneChoir/<Blue, Green, Pink>/*.png. Drawn in blue; the other two Dungeons are the same with the cold
colours turned. What's wine red or bone stays.
  python3 -B tools/art/bone_choir_things.py [preview.png [Name,Name]]
"""
import colorsys, math, os, sys
from darkart import *
from small import Draw
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../DarkWorld/Tiles/BoneChoir')
HUES = dict(Blue=0, Green=-66, Pink=92)
W, L, M, D, X, K = '#e4ebff', '#93a9ee', '#6079cc', '#3c4f96', '#252f66', '#0e1128'
R, RM, RD = '#cf5a78', '#9a3654', '#652040'
# (Plush: next to the wall's own colour, and it turns with it. Wine red is for doors and curtains, one a room.)
P, PM, PD = '#a99bec', '#7f70cf', '#544a9c'
G, GD = '#e8bd78', '#96683f'
B, BS = '#f2e8d2', '#b3a08e'


def turned(im, by):
    """The same picture in another Dungeon: cold colours go round, what's warm and the bones stay."""
    if not by:
        return im
    im = im.copy(); px = im.load(); done = {}
    for y in range(im.height):
        for x in range(im.width):
            q = px[x, y]
            if q[3] and q not in done:
                h, l, s = colorsys.rgb_to_hls(*(v / 255 for v in q[:3]))
                deg = h * 360
                if 190 < deg < 275 and l < .97:
                    # (Green is brighter than blue at the same lightness)
                    r, g, b = colorsys.hls_to_rgb((deg + by) % 360 / 360, l * (.93 if by < 0 else 1), s * (.62 if by < 0 else .74))
                    done[q] = (round(r * 255), round(g * 255), round(b * 255), 255)
                else:
                    done[q] = q
            if q[3]:
                px[x, y] = done[q]
    return im


def skull(p, x, y, s=0):
    """Nine wide; s=1: seven."""
    w = 7 if s else 9
    p.shape([(x + 1, y + 5), (x, y + 3), (x + 1, y + 1), (x + w - 2, y + 1), (x + w - 1, y + 3), (x + w - 2, y + 5), (x + w - 3, y + 7), (x + 2, y + 7)], B, line=K)
    e = 1 if s else 2
    p.box(x + 2, y + 3, e, 2, K); p.box(x + w - 2 - e, y + 3, e, 2, K); p.dots(K, (x + 3, y + 7), (x + w - 4, y + 7)); p.dots(BS, (x + w - 2, y + 4))


def stagedoor(open_):
    """Two padded leaves in a frame with somebody over it."""
    p = Draw(50, 54)
    p.shape([(1, 53), (1, 16), (6, 9), (14, 5), (35, 5), (43, 9), (48, 16), (48, 53)], M, line=K, top=X)
    p.path([(3, 52), (3, 17), (8, 11), (15, 7), (34, 7), (41, 11)], L)
    p.shape([(7, 53), (7, 19), (11, 14), (17, 11), (32, 11), (38, 14), (42, 19), (42, 53)], K if open_ else RM, line=K)
    if open_:
        p.fill([(17, 53), (20, 24), (29, 24), (32, 53)], '#1a1430'); p.fill([(20, 53), (22, 34), (27, 34), (29, 53)], '#33233f')
        p.shape([(7, 53), (7, 18), (12, 14), (12, 51)], RM, line=K); p.shape([(42, 53), (42, 18), (37, 14), (37, 51)], RD, line=K)
    else:
        p.fill([(25, 12), (32, 12), (38, 15), (41, 19), (41, 52), (25, 52)], RD); p.box(24, 11, 1, 42, K)
        for y in range(18, 50, 7):
            for x in (12, 18): p.dots(G, (x + (y // 7 % 2) * 2, y))
            for x in (29, 35): p.dots(GD, (x + (y // 7 % 2) * 2, y))
        for x0 in (9, 27): p.path([(x0 + 1, 20), (x0 + 12, 20)], R if x0 < 20 else RM)
        p.box(20, 31, 2, 7, G); p.box(27, 31, 2, 7, GD)
    skull(p, 20, 0); return p


def sidedoor(open_):
    p = Draw(28, 44)
    p.shape([(1, 43), (1, 11), (5, 6), (10, 4), (17, 4), (22, 6), (26, 11), (26, 43)], M, line=K, top=X); p.path([(3, 42), (3, 12), (6, 8), (11, 6), (16, 6)], L)
    p.shape([(6, 43), (6, 14), (9, 10), (18, 10), (21, 14), (21, 43)], K if open_ else D, line=K)
    if open_:
        p.fill([(10, 43), (12, 24), (15, 24), (18, 43)], '#2a2040'); p.shape([(6, 43), (6, 13), (9, 11), (9, 41)], D, line=K)
    else:
        p.shape([(9, 15), (18, 15), (18, 24), (9, 24)], X, line=None); p.box(13, 15, 1, 10, D); p.shape([(9, 28), (18, 28), (18, 39), (9, 39)], M, line=None); p.dots(G, (19, 27), (19, 28))
    return p


def cloakroom():
    """Forty coats and nobody to fetch them. One hanger has got more than a coat on it."""
    p = Draw(50, 44)
    p.box(3, 9, 44, 24, '#10142e')
    p.path([(2, 8), (47, 8)], L); p.path([(2, 9), (47, 9)], D); p.shape([(1, 5), (3, 5), (3, 33), (1, 33)], M); p.shape([(46, 5), (48, 5), (48, 33), (46, 33)], M)
    for x, w, h, a, b in ((5, 8, 21, RM, RD), (12, 7, 17, D, X), (27, 9, 22, M, D), (35, 8, 18, PM, PD)):
        p.path([(x + w // 2, 9), (x + w // 2, 11)], G); p.shape([(x + w // 2 - 1, 11), (x + w // 2 + 1, 11), (x + w, 14), (x + w, 11 + h), (x, 11 + h), (x, 14)], a, line=K); p.fill([(x + w // 2 + 1, 13), (x + w, 15), (x + w, 10 + h), (x + w // 2 + 1, 10 + h)], b)
    # the ribs
    p.path([(22, 9), (22, 11)], G); p.path([(18, 13), (22, 11), (26, 13)], B); p.box(22, 13, 1, 13, BS)
    for i, w in enumerate((4, 4, 4, 3)): p.box(22 - w, 15 + i * 3, w * 2 + 1, 1, B); p.dots(BS, (22 - w, 16 + i * 3), (22 + w, 16 + i * 3))
    p.slab(0, 29, 50, 4, L); p.box(1, 31, 48, 1, M); p.slab(2, 32, 46, 12, M); p.box(3, 33, 44, 1, X)
    for x in (5, 20, 35): p.slab(x, 35, 11, 7, D, line=X)
    p.shape([(31, 28), (32, 25), (35, 24), (38, 25), (39, 28)], G, line=K); p.box(35, 22, 1, 2, GD); p.slab(9, 26, 9, 4, W)
    return p


def settee():
    """Plush. Two feet stick out from under it."""
    p = Draw(44, 27)
    p.shape([(3, 18), (4, 9), (9, 5), (16, 6), (22, 3), (28, 6), (35, 5), (40, 9), (41, 18)], PM, line=K, top=K); p.path([(5, 9), (9, 7), (16, 8), (22, 5), (28, 8), (35, 7), (39, 10)], G)
    for x in (12, 22, 32): p.dots(PD, (x, 12), (x - 5, 15), (x + 5, 15))
    p.shape([(5, 16), (39, 16), (39, 21), (5, 21)], P, line=K); p.box(6, 20, 33, 1, PM)
    p.shape([(1, 22), (0, 13), (3, 11), (6, 13), (6, 22)], PM, line=K); p.shape([(38, 22), (38, 13), (41, 11), (43, 13), (43, 22)], PD, line=K); p.path([(2, 13), (4, 12)], P)
    p.box(3, 22, 38, 2, GD); p.box(4, 24, 2, 3, G); p.box(38, 24, 2, 3, GD)
    p.shape([(16, 26), (17, 23), (20, 24), (20, 26)], K, line=None); p.shape([(23, 26), (24, 23), (27, 24), (27, 26)], K, line=None); p.dots(B, (18, 23), (25, 23))
    return p


def chandelier():
    p = Draw(48, 30)
    p.path([(24, 0), (24, 12)], D); p.dots(L, (24, 1), (24, 4), (24, 7))
    for side in (-1, 1):
        p.path([(24, 22), (24 + side * 8, 24), (24 + side * 13, 21), (24 + side * 13, 17)], M, bend=True); p.path([(24, 19), (24 + side * 12, 21), (24 + side * 20, 18), (24 + side * 21, 13)], L, bend=True)
        for x, y in ((13, 16), (21, 12)):
            cx = 24 + side * x; p.box(cx - 2, y, 5, 1, L); p.box(cx - 1, y - 4, 2, 4, B); p.box(cx, y - 6, 1, 2, G); p.dots('#fff3d0', (cx, y - 6))
    p.shape([(21, 13), (27, 13), (28, 18), (26, 24), (22, 24), (20, 18)], M, line=K, top=X); p.path([(22, 14), (22, 21)], L); p.dots(L, (24, 26), (24, 28), (11, 24), (37, 24))
    return p


def poster():
    p = Draw(18, 23)
    p.shape([(1, 1), (16, 2), (16, 21), (11, 20), (1, 21)], '#d8cfe6', line=K); skull(p, 4, 4); p.box(4, 14, 9, 1, RM); p.box(4, 16, 7, 1, M); p.box(4, 18, 5, 1, M); p.path([(14, 3), (3, 12)], R)
    return p


def far():
    """The house, empty: only the tops of the seats, row over row, and only just."""
    p = Draw(320, 190)
    for i, (y, w, col) in enumerate(((56, 19, '#0e1226'), (92, 25, '#1e2550'), (136, 32, '#161b3a'))):
        x = -(i % 2) * w / 2
        while x < 330:
            m = x + w / 2; r = w * .42
            p.path([(m - r, y + w * .55), (m - r, y + 3), (m - r + 1, y + 1), (m - r + 3, y), (m + r - 3, y), (m + r - 1, y + 1), (m + r, y + 3), (m + r, y + w * .55)], col); x += w
    return p


def far_pipes():
    """An organ the size of a street, a long way off: pipes in bunches, and only just."""
    p = Draw(320, 190); x = 6
    for bunch, (at, col) in enumerate(((96, '#161b3a'), (58, '#1e2550'), (78, '#161b3a'))):
        for i in range(4):
            w = 11; top = at + abs(i - 2) * 9; foot = 150 + (bunch % 2) * 8
            p.path([(x, foot), (x, top + 2), (x + 2, top), (x + w - 3, top), (x + w - 1, top + 2), (x + w - 1, foot)], col)
            p.path([(x, foot), (x + 3, foot + 12), (x + 5, foot + 12), (x + w - 1, foot)], '#131731')
            x += w + 2
        x += 54
    return p


def far_boxes():
    """The boxes up the side of the house, curtains and all, with nobody in them."""
    p = Draw(320, 190)
    for row, (y, w, col, dim) in enumerate(((56, 62, '#161b3a', '#0e1226'), (128, 80, '#1e2550', '#0e1226'))):
        x = 4 - (row % 2) * w // 2
        while x < 320:
            h = w * .62; m = x + w / 2; r = w * .36
            p.path([(m - r, y + h - 8), (m - r, y + 8), (m - r + 3, y + 3), (m - r + 8, y), (m + r - 8, y), (m + r - 3, y + 3), (m + r, y + 8), (m + r, y + h - 8)], col)
            for d in (-1, 1): p.path([(m + d * 3, y + 1), (m + d * r * .6, y + h * .35), (m + d * (r - 1), y + h * .45)], dim)
            p.path([(x + 1, y + h - 7), (x + w - 2, y + h - 7)], col); p.path([(x + 1, y + h - 6), (x + 5, y + h), (x + 10, y + h + 3), (x + w - 11, y + h + 3), (x + w - 6, y + h), (x + w - 2, y + h - 6)], dim); x += w
    return p


def rug():
    """In front of the stage door, worn where the queue was."""
    p = Draw(74, 24)
    p.shape([(1, 1), (72, 1), (72, 22), (1, 22)], PD, line=D); p.path([(4, 3), (69, 3), (69, 20), (4, 20), (4, 3)], PM)
    p.shape([(33, 7), (40, 7), (43, 10), (41, 14), (39, 16), (34, 16), (32, 14), (30, 10)], PM, line=None); p.box(33, 10, 2, 3, PD); p.box(38, 10, 2, 3, PD); p.box(35, 15, 1, 2, PD); p.box(38, 15, 1, 2, PD)
    for d in (-1, 1): p.path([(36 + d * 11, 14), (36 + d * 18, 9), (36 + d * 25, 9)], PM); p.path([(36 + d * 11, 15), (36 + d * 19, 12), (36 + d * 23, 12)], PM)
    return p


def alcove(who):
    """A niche with one of the choir in it: a hood with a songbook, nobody (a hat on a stool), or somebody asleep on their feet."""
    p = Draw(30, 44)
    p.shape([(1, 43), (1, 14), (4, 8), (9, 4), (20, 4), (25, 8), (28, 14), (28, 43)], M, line=K, top=X); p.path([(3, 42), (3, 15), (6, 9), (10, 6), (19, 6)], L)
    p.fill([(6, 43), (6, 16), (9, 11), (12, 9), (17, 9), (20, 11), (23, 16), (23, 43)], K)
    if who == 0:
        p.shape([(9, 42), (9, 24), (10, 18), (12, 15), (16, 15), (18, 18), (19, 24), (20, 42)], PM, line=None); p.fill([(17, 17), (18, 18), (19, 24), (20, 42), (16, 42)], PD); p.box(13, 19, 3, 4, K); p.dots(G, (13, 21), (15, 21))
        p.shape([(9, 28), (14, 29), (19, 28), (19, 33), (14, 34), (9, 33)], B, line=K); p.box(14, 29, 1, 5, BS)
    elif who == 1:
        p.slab(9, 36, 12, 3, L); p.box(10, 39, 2, 4, M); p.box(18, 39, 2, 4, M); p.box(9, 35, 12, 1, P); p.box(11, 30, 8, 5, D); p.box(11, 33, 8, 1, P)
    elif who == 7:
        # drawn its curtain; the feet still show
        p.fill([(7, 38), (7, 16), (10, 11), (19, 11), (22, 16), (22, 38)], RM); p.fill([(18, 11), (22, 16), (22, 38), (18, 38)], RD)
        for x in (10, 14): p.path([(x, 13), (x, 37)], RD); p.path([(x + 1, 14), (x + 1, 36)], R)
        p.box(7, 13, 16, 1, G); p.box(11, 38, 1, 4, B); p.box(16, 38, 1, 4, BS); p.box(9, 42, 3, 1, B); p.box(16, 42, 3, 1, BS)
    elif who == 8:
        # sat down in there, with its knees up and its chin on them
        skull(p, 10, 25); p.path([(9, 42), (9, 35), (13, 41)], B); p.path([(20, 42), (20, 35), (16, 41)], BS); p.path([(8, 36), (14, 34), (21, 36)], B); p.box(7, 42, 4, 1, B); p.box(19, 42, 4, 1, BS)
    elif who == 5:
        # gone, and it's left its shoes
        for x in (9, 16): p.shape([(x, 42), (x, 39), (x + 2, 38), (x + 2, 40), (x + 4, 41), (x + 4, 42)], RM, line=None); p.dots(R, (x, 39))
        p.path([(18, 15), (18, 21)], G); p.shape([(14, 21), (21, 21), (21, 26), (14, 26)], B, line=None); p.path([(15, 23), (19, 23)], M)
    else:
        # 2 asleep on its feet, 3 with its arms folded and a hat, 4 holding its own head, 6 with its back to everybody
        if who == 4: skull(p, 16, 26, 1); p.box(13, 22, 3, 1, B)
        elif who == 6: p.shape([(11, 22), (11, 17), (13, 15), (17, 15), (19, 17), (19, 22)], B, line=None); p.fill([(17, 15), (19, 17), (19, 22), (17, 22)], BS)
        else: skull(p, 11, 15, 1)
        if who == 3: p.box(9, 14, 12, 1, RM); p.box(11, 10, 8, 4, RM); p.box(11, 13, 8, 1, G)
        p.box(14, 23, 1, 10, BS)
        for i, w in enumerate((4, 4, 3)): p.box(14 - w, 24 + i * 3, w * 2 + 1, 1, B if who != 6 else BS)
        p.box(12, 33, 5, 2, B); p.box(12, 35, 1, 7, B); p.box(16, 35, 1, 7, BS); p.box(11, 42, 2, 1, B); p.box(16, 42, 2, 1, BS)
        if who == 3: p.path([(9, 24), (9, 28), (16, 29)], B); p.path([(19, 24), (19, 29), (12, 30)], BS)
        elif who == 4: p.path([(9, 24), (8, 30), (10, 34)], B); p.path([(19, 24), (21, 33), (17, 34)], BS)
        elif who == 6: p.path([(9, 24), (9, 34)], B); p.path([(19, 24), (19, 34)], BS)
        else: p.path([(9, 24), (9, 29), (12, 32)], B); p.path([(19, 24), (19, 29), (17, 32)], BS)
    return p


def bar():
    p = Draw(72, 27)
    p.shape([(3, 26), (3, 11), (68, 11), (68, 26)], PM, line=K)
    for x in range(8, 60, 11): p.path([(x, 13), (x + 5, 18), (x, 23)], PD); p.path([(x + 5, 18), (x + 10, 13)], PD); p.path([(x + 5, 18), (x + 10, 23)], PD); p.dots(G, (x + 5, 18))
    p.box(4, 25, 64, 1, GD); p.slab(0, 7, 72, 5, L); p.box(1, 10, 70, 1, M)
    # an empty glass, a card, a bowl of teeth
    p.box(12, 2, 4, 3, W); p.box(13, 5, 2, 2, L); p.slab(28, 3, 10, 5, B); p.box(30, 5, 5, 1, PM); p.shape([(50, 5), (58, 5), (56, 8), (52, 8)], M, line=K); p.box(51, 3, 6, 2, B); p.dots(K, (53, 4), (55, 4))
    return p


def barback():
    p = Draw(68, 32)
    p.shape([(1, 1), (66, 1), (66, 30), (1, 30)], M, line=K, top=X); p.box(4, 4, 60, 24, '#10142e'); p.box(3, 15, 62, 2, L); p.box(3, 28, 62, 2, L); p.path([(2, 2), (65, 2)], L)
    for i, x in enumerate((6, 12, 24, 41, 47, 58)):
        h = 5 + i * 5 % 4; col = (PM, L, G, P, M, L)[i]; p.box(x, 15 - h, 4, h, col); p.box(x + 1, 13 - h, 2, 2, col); p.box(x, 12, 4, 1, W)
    for i, x in enumerate((7, 19, 26, 39, 53, 59)):
        h = 5 + i * 3 % 4; col = (L, G, M, PM, L, P)[i]; p.box(x, 28 - h, 4, h, col); p.box(x + 1, 26 - h, 2, 2, col)
    for x, y in ((16, 7), (50, 7), (11, 20), (45, 20)): skull(p, x, y, 1)
    return p


def bigpipe(n, sings):
    """A pipe with a mouth. It knows one note."""
    h = (22, 30, 38)[n]; p = Draw(20, 42); y = 41 - h
    p.slab(1, 36, 18, 6, D, top=X); p.box(3, 37, 14, 1, M)
    p.shape([(5, 36), (5, y + 3), (14, y + 3), (14, 36)], L if sings else M, line=K); p.box(6, y + 4, 2, 32 - y, W if sings else L); p.box(13, y + 4, 2, 32 - y, M if sings else D)
    p.shape([(4, y + 4), (4, y + 1), (15, y + 1), (15, y + 4)], L, line=K); p.box(7, y + 2, 6, 1, K)
    if sings:
        p.fill([(6, 25), (13, 25), (12, 32), (7, 32)], K); p.box(8, 30, 4, 2, R); p.box(7, 25, 6, 1, B)
    else:
        p.fill([(6, 27), (13, 27), (11, 31), (8, 31)], K)
    return p


def candles(n):
    if n:
        # one fat one that's run down all over its stand
        p = Draw(18, 28); p.box(7, 18, 4, 7, K); p.box(8, 18, 2, 7, L); p.shape([(4, 26), (6, 24), (11, 24), (13, 26)], M, line=K); p.shape([(2, 16), (15, 16), (13, 19), (4, 19)], M, line=K)
        p.shape([(5, 16), (5, 8), (7, 6), (11, 7), (12, 16), (14, 17), (14, 21), (12, 18), (6, 18), (4, 20), (4, 16)], B, line=K); p.fill([(10, 8), (12, 9), (12, 16), (10, 16)], BS); p.box(8, 1, 2, 5, G); p.box(8, 3, 1, 2, '#fff3d0'); return p
    p = Draw(18, 28)
    for x, y in ((3, 10), (8, 6), (14, 11)): p.box(x - 1, y - 2, 4, 6, K); p.box(x, y - 1, 2, 5, B); p.box(x, y - 4, 1, 3, G); p.dots('#fff3d0', (x, y - 3))
    p.shape([(2, 13), (15, 13), (13, 16), (10, 17), (7, 17), (4, 16)], M, line=K); p.path([(3, 13), (14, 13)], L)
    p.box(7, 17, 4, 8, K); p.box(8, 17, 2, 8, L); p.shape([(4, 26), (6, 24), (11, 24), (13, 26)], M, line=K)
    return p


def case(open_):
    p = Draw(24, 20)
    if open_:
        p.shape([(2, 10), (3, 4), (8, 2), (12, 4), (16, 2), (20, 4), (21, 10)], PM, line=K, top=X); p.path([(5, 8), (18, 8)], PD)
    p.shape([(1, 18), (1, 11), (22, 11), (22, 18)], M, line=K); p.box(2, 11, 20, 1, L)
    if open_: p.box(3, 11, 18, 3, K)
    else: p.shape([(2, 11), (3, 8), (8, 7), (12, 8), (16, 7), (20, 8), (21, 11)], L, line=K); p.box(10, 4, 4, 1, K); p.dots(K, (9, 5), (14, 5))
    p.box(6, 13, 2, 2, G); p.box(16, 13, 2, 2, G)
    return p


def closet(n):
    """The practice rooms' doors: somebody's in, nobody's to come in, and one that didn't survive the high C."""
    p = Draw(28, 43); t = n
    p.shape([(1, 42), (1, 3), (25, 1 + t), (26, 42)], M, line=K, top=X); p.path([(3, 41), (3, 5), (23, 3 + t)], L)
    if n < 2:
        p.shape([(6, 42), (6, 7), (22, 6 + t), (22, 42)], D, line=K); p.shape([(9, 27), (19, 27), (19, 38), (9, 38)], X, line=None); p.box(20, 25, 2, 2, G)
    if n == 0:
        p.slab(8, 9, 12, 14, G, line=K); p.fill([(10, 21), (11, 16), (13, 14), (15, 14), (17, 16), (18, 21)], K); p.dots(G, (13, 17), (15, 17))
    elif n == 1:
        p.shape([(9, 13), (18, 11), (19, 21), (10, 22)], B, line=K); p.path([(11, 15), (16, 14)], RM); p.path([(11, 18), (17, 17)], RM); p.box(8, 41, 13, 1, G)
    else:
        p.fill([(6, 42), (6, 7), (22, 7), (22, 42)], K); p.shape([(10, 41), (13, 12), (23, 15), (21, 42)], D, line=K, top=M); p.shape([(14, 18), (20, 19), (19, 27), (13, 26)], X, line=None); p.box(12, 28, 2, 2, G)
    return p


def crate():
    """Tuning forks, all in one crate, all humming."""
    p = Draw(24, 24)
    for x, y in ((3, 3), (10, 0), (17, 3)):
        p.box(x, y, 1, 6, W); p.box(x + 4, y, 1, 6, L); p.box(x, y + 6, 5, 1, W); p.box(x + 2, y + 7, 1, 5, L)
    p.slab(1, 10, 22, 14, M); p.box(2, 11, 20, 2, L); p.box(2, 17, 20, 1, X); p.box(4, 13, 2, 10, D); p.box(18, 13, 2, 10, D); p.box(9, 15, 6, 5, B); p.dots(K, (11, 17), (12, 18))
    return p


def desk():
    p = Draw(46, 32)
    p.shape([(3, 31), (3, 17), (42, 17), (42, 31)], D, line=K); p.box(13, 24, 20, 8, K); p.slab(5, 19, 8, 6, M, line=X); p.slab(33, 19, 8, 6, M, line=X); p.dots(G, (9, 22), (37, 22))
    p.slab(0, 13, 46, 5, L); p.box(1, 16, 44, 1, M)
    for i, (x, w, col) in enumerate(((3, 12, PM), (4, 11, M), (3, 10, G))): p.slab(x, 10 - i * 3, w, 4, col); p.box(x + w - 3, 11 - i * 3, 2, 2, B)
    p.shape([(20, 12), (28, 11), (28, 14), (20, 15)], B, line=K)
    p.box(38, 8, 1, 5, G); p.shape([(34, 7), (36, 1), (41, 1), (43, 7)], P, line=K); p.path([(35, 7), (42, 7)], G); p.box(36, 13, 5, 1, GD)
    return p


def drape(right):
    p = Draw(32, 56)
    p.shape([(0, 0), (30, 0), (28, 12), (22, 25), (15, 33), (18, 42), (19, 54), (0, 54)], RM, line=K)
    p.fill([(24, 1), (29, 1), (27, 12), (21, 25), (15, 32), (20, 16)], RD)
    for x0, x1, x2, col in ((5, 4, 5, RD), (12, 8, 10, RD), (2, 2, 2, R), (16, 11, 14, R)): p.path([(x0, 1), (x0, 12), (x1, 33)], col); p.path([(x1, 36), (x2, 53)], col)
    p.slab(0, 32, 18, 4, G); p.box(1, 34, 15, 1, GD); p.shape([(16, 36), (18, 36), (19, 43), (15, 43)], G, line=K); p.box(16, 41, 3, 2, GD)
    if right: p.p.im = p.p.im.transpose(0)
    return p


def flowers(n):
    """0 roses in a jug, 1 gone over, 2 tipped out, 3 one tall lily, 4 folded out of sheet music."""
    p = Draw(28, 32)
    def bloom(x, y, a, b): p.shape([(x - 2, y - 2), (x + 2, y - 2), (x + 3, y), (x + 2, y + 2), (x - 2, y + 2), (x - 3, y)], a, line=K); p.path([(x - 1, y), (x + 1, y)], b); p.dots(b, (x + 1, y - 1))
    stem = '#3a7a6a'
    if n == 0:
        for x in (9, 13, 17): p.path([(x, 10), (13, 20)], stem)
        for x, y, a, b in ((6, 10, R, RD), (13, 6, B, BS), (19, 10, R, RD), (9, 15, B, BS), (16, 15, RM, RD)): bloom(x, y, a, b)
        p.shape([(10, 19), (16, 19), (19, 24), (17, 30), (9, 30), (7, 24)], L, line=K); p.fill([(15, 19), (19, 24), (17, 30), (14, 30)], M); p.shape([(15, 21), (22, 20), (22, 24), (15, 25)], B, line=K)
    elif n == 1:
        for x, e in ((5, 17), (9, 11), (21, 16)): p.path([(13, 21), (13, 14), ((13 + x) // 2, 9), (x, e)], GD)
        bloom(5, 18, RD, K); bloom(8, 12, '#94687a', RD); bloom(21, 17, RD, K); p.dots(RD, (4, 29), (8, 30), (22, 30), (24, 28), (19, 30))
        p.shape([(9, 20), (17, 20), (16, 30), (10, 30)], PM, line=K); p.fill([(15, 21), (17, 21), (16, 30), (14, 30)], PD); p.box(9, 23, 8, 1, G)
    elif n == 2:
        p.shape([(15, 21), (22, 20), (26, 23), (26, 28), (22, 30), (15, 29)], L, line=K); p.fill([(15, 27), (26, 26), (22, 30), (16, 29)], M); p.box(14, 21, 2, 9, K)
        for x, y in ((3, 24), (6, 28), (8, 23)): p.path([(14, 25), (x, y)], stem)
        bloom(4, 23, P, PM); bloom(5, 29, B, BS); bloom(9, 20, P, PM); p.path([(0, 31), (13, 31)], M)
    elif n == 3:
        p.path([(13, 24), (13, 9)], stem); p.shape([(13, 18), (18, 13), (17, 17), (14, 20)], stem, line=K); p.shape([(13, 9), (8, 5), (7, 1), (11, 3), (14, 0), (15, 3), (20, 2), (18, 6)], W, line=K); p.path([(13, 7), (14, 3)], G); p.dots(M, (10, 5), (17, 4))
        p.shape([(11, 21), (15, 21), (16, 30), (10, 30)], D, line=K); p.path([(11, 23), (11, 29)], M)
    else:
        for x in (8, 13, 18): p.path([(x, 11), (13, 21)], M)
        for x, y in ((7, 11), (13, 7), (19, 11)): p.shape([(x, y + 3), (x - 4, y), (x - 1, y - 1), (x, y - 4), (x + 1, y - 1), (x + 4, y)], B, line=K); p.dots(M, (x - 1, y), (x + 1, y + 1)); p.dots(BS, (x, y + 1))
        p.shape([(8, 20), (18, 20), (17, 30), (9, 30)], RM, line=K); p.fill([(15, 21), (18, 21), (17, 30), (14, 30)], RD); p.box(9, 25, 8, 1, G)
    return p


def footlights():
    p = Draw(64, 8)
    p.box(0, 5, 64, 3, D); p.box(0, 5, 64, 1, M)
    for i, x in enumerate(range(3, 58, 11)): p.shape([(x, 5), (x, 2), (x + 2, 1), (x + 5, 1), (x + 7, 2), (x + 7, 5)], M, line=K); p.box(x + 2, 3, 4, 2, D if i == 3 else G)
    return p


def ladder():
    p = Draw(20, 46)
    for i in range(7):
        y = 5 + i * 6
        if i != 3: p.box(9 - i, y, 9, 1, L); p.box(9 - i, y + 1, 9, 1, D)
    for a, b, col in (((3, 45), (9, 0), L), ((12, 45), (18, 0), M)): p.path([a, b], col); p.path([(a[0] - 1, a[1]), (b[0] - 1, b[1])], K); p.path([(a[0] + 1, a[1]), (b[0] + 1, b[1])], col)
    p.path([(2, 24), (6, 22), (5, 30)], R); return p


def lamp(on):
    p = Draw(11, 18)
    p.box(5, 0, 1, 4, M); p.shape([(3, 4), (7, 4), (9, 7), (9, 12), (7, 15), (3, 15), (1, 12), (1, 7)], M if on else X, line=K, top=K); p.box(3, 7, 5, 6, G if on else '#10142e')
    if on: p.fill([(5, 8), (6, 10), (5, 12), (4, 10)], '#fff3d0')
    p.box(4, 16, 3, 1, D); return p


def lastdoor(open_):
    """A face, asleep. Its mouth is where the keyhole would be."""
    p = Draw(60, 56)
    p.shape([(1, 55), (1, 24), (5, 14), (13, 6), (24, 2), (35, 2), (46, 6), (54, 14), (58, 24), (58, 55)], M, line=K, top=X); p.path([(3, 54), (3, 25), (7, 15), (14, 8), (24, 4), (34, 4)], L)
    p.shape([(10, 55), (10, 26), (14, 18), (20, 12), (26, 10), (33, 10), (39, 12), (45, 18), (49, 26), (49, 55)], K if open_ else D, line=K)
    for y in (26, 29, 43, 46): p.box(0, y, 9, 1, B); p.box(51, y, 9, 1, BS)
    if open_: p.fill([(20, 55), (25, 34), (34, 34), (39, 55)], '#1c1634'); p.fill([(24, 55), (28, 42), (31, 42), (35, 55)], '#33233f')
    else:
        for x in (15, 34): p.shape([(x, 27), (x + 2, 23), (x + 8, 23), (x + 10, 27), (x + 8, 30), (x + 2, 30)], M, line=X); p.path([(x, 28), (x + 3, 30), (x + 7, 30), (x + 10, 28)], K)
        p.fill([(29, 32), (31, 36), (28, 36)], X); p.path([(17, 43), (20, 42), (39, 42), (42, 43)], K)
        for i, x in enumerate(range(20, 40, 4)): p.box(x, 40, 3, 5, K if i == 2 else L)
        p.path([(22, 50), (37, 50)], X)
    return p


def lectern(n):
    if n == 1:
        # a wire one, and it has let go of its pages
        p = Draw(24, 30); p.box(10, 12, 3, 13, K); p.box(11, 12, 1, 13, M)
        for x in (4, 18): p.path([(11, 23), (x, 28)], M)
        p.shape([(3, 4), (19, 2), (20, 11), (4, 13)], D, line=K)
        for x in (7, 11, 15): p.path([(x, 4), (x + 1, 11)], M)
        p.shape([(5, 1), (13, 0), (14, 8), (6, 9)], B, line=K); p.path([(7, 3), (11, 3)], M); p.path([(8, 6), (12, 5)], M); p.shape([(14, 24), (21, 22), (23, 26), (16, 28)], B, line=K); p.path([(17, 25), (20, 24)], M); return p
    if n == 2:
        # a board on an easel, with everything crossed out
        p = Draw(28, 36); p.path([(6, 34), (11, 1)], GD); p.path([(21, 34), (16, 1)], GD); p.path([(7, 34), (12, 1)], G); p.slab(1, 5, 26, 20, GD); p.slab(3, 7, 22, 16, X); p.box(2, 25, 24, 2, G)
        for y, w in ((10, 14), (14, 11), (18, 15)): p.path([(6, y), (6 + w, y)], L); p.path([(5, y + 1), (8 + w, y - 1)], R if y == 14 else M)
        return p
    p = Draw(20, 26)
    p.box(8, 13, 4, 10, K); p.box(9, 13, 2, 10, L); p.shape([(4, 25), (8, 22), (11, 22), (15, 25)], M, line=K)
    p.shape([(1, 3), (9, 4), (17, 2), (18, 11), (10, 13), (2, 12)], B, line=K); p.path([(9, 4), (10, 12)], BS)
    for y in (6, 9): p.path([(3, y), (7, y)], M); p.path([(12, y), (16, y - 1)], M)
    p.path([(2, 13), (10, 14), (18, 12)], L); return p


def minipipe(n):
    h = (7, 11, 15)[n]; p = Draw(9, 17)
    p.shape([(2, 15), (2, 16 - h), (6, 16 - h), (6, 15)], L, line=K); p.box(5, 17 - h, 2, h - 2, M); p.box(1, 16 - h, 7, 1, W); p.box(3, 12, 3, 2, K); return p


def moon():
    """The one in the wings, off its hook."""
    p = Draw(30, 46)
    p.path([(8, 0), (8, 14)], D); p.path([(20, 0), (20, 14)], D)
    p.shape([(8, 13), (16, 12), (24, 18), (26, 27), (22, 37), (13, 42), (4, 40), (1, 36), (8, 36), (14, 30), (14, 22)], B, line=K); p.fill([(20, 15), (24, 18), (26, 27), (22, 37), (13, 42), (18, 34), (21, 26)], BS)
    p.path([(16, 22), (18, 22)], K); p.path([(14, 33), (17, 32)], K); return p


def note():
    p = Draw(6, 8); p.box(1, 5, 3, 2, B); p.box(3, 1, 1, 5, B); p.dots(B, (4, 1), (4, 2)); return p


def organ():
    p = Draw(100, 52)
    hs = (22, 27, 31, 35, 37, 34, 30, 27, 30, 34, 37, 35, 31, 27, 22)
    for i, h in enumerate(hs):
        x = 5 + i * 6; y = 40 - h
        p.shape([(x, 40), (x, y + 2), (x + 4, y + 2), (x + 4, 40)], M, line=K); p.box(x + 1, y + 3, 1, 37 - y, L); p.shape([(x, y + 2), (x, y), (x + 4, y), (x + 4, y + 2)], L, line=K); p.box(x + 1, y + 1, 3, 1, K)
        p.fill([(x + 1, 29 + i % 2 * 2), (x + 4, 29 + i % 2 * 2), (x + 3, 33 + i % 2 * 2), (x + 2, 33 + i % 2 * 2)], K)
    for x0, x1, y in ((3, 36, 23), (33, 66, 20), (63, 96, 23)):
        p.box(x0, y, x1 - x0, 4, K); p.box(x0 + 1, y + 1, x1 - x0 - 2, 2, B)
        for x in (x0, x1 - 3): p.box(x, y - 1, 3, 2, B); p.box(x, y + 3, 3, 2, B)
    p.slab(0, 38, 100, 14, D); p.box(1, 39, 98, 1, M); p.slab(28, 41, 44, 6, K, line=X); p.box(30, 42, 40, 3, B)
    for i, x in enumerate(range(33, 69, 4)):
        if i % 7 not in (2, 6): p.box(x, 42, 1, 2, K)
    for x in (8, 78): p.slab(x, 42, 14, 7, X, line=K); p.box(x + 5, 45, 4, 1, G)
    for x in (24, 75): p.box(x, 33, 2, 5, B); p.box(x, 31, 1, 2, G)
    return p


def pages():
    p = Draw(20, 18)
    for x, y, w, col in ((2, 13, 15, PM), (3, 10, 14, B), (1, 7, 15, M)): p.slab(x, y, w + 1, 5, col); p.box(x + w - 3, y + 1, 2, 3, B)
    p.shape([(3, 5), (11, 1), (17, 4), (9, 8)], B, line=K); p.path([(7, 5), (11, 3)], M); return p


def pipe(n):
    if n == 2:
        # a fat one with its lid off and somebody in it
        p = Draw(18, 24); p.shape([(2, 22), (2, 6), (15, 6), (15, 22)], D, line=K); p.box(3, 7, 3, 15, M); p.box(3, 7, 1, 15, L); p.slab(0, 4, 18, 4, M); p.box(1, 5, 16, 1, L); p.box(4, 5, 10, 2, K)
        p.shape([(5, 6), (5, 2), (7, 0), (11, 0), (13, 2), (13, 6)], B, line=K); p.box(7, 3, 2, 2, K); p.box(10, 3, 2, 2, K); p.path([(12, 1), (13, 5)], BS); p.box(8, 13, 5, 2, K); return p
    if n:
        # short, dented, and leaning
        p = Draw(18, 26); p.shape([(6, 24), (3, 13), (5, 9), (4, 3), (12, 2), (13, 8), (12, 13), (15, 23)], M, line=K); p.path([(6, 5), (7, 10), (5, 14), (7, 22)], L); p.path([(12, 4), (12, 9), (11, 13), (14, 22)], D); p.shape([(2, 4), (3, 1), (12, 0), (13, 3)], L, line=K); p.box(5, 1, 5, 1, K)
        p.fill([(6, 15), (11, 14), (11, 18), (8, 19)], K); p.shape([(4, 11), (13, 10), (13, 12), (4, 13)], RM, line=None); return p
    p = Draw(16, 32)
    p.shape([(3, 30), (3, 4), (12, 4), (12, 30)], M, line=K); p.box(4, 5, 2, 25, L); p.box(11, 5, 2, 25, D); p.shape([(2, 4), (2, 1), (13, 1), (13, 4)], L, line=K); p.box(5, 2, 6, 1, K)
    p.fill([(4, 17), (11, 17), (9, 22), (6, 22)], K); p.path([(3, 26), (12, 26), (15, 23)], R); return p


def portrait(n):
    if n > 2: return frame(n)
    """The conductor, whoever it was that year."""
    w, h = ((22, 28), (28, 20), (18, 23))[n]; p = Draw(w, h)
    p.slab(0, 0, w, h, G if n != 2 else GD); p.box(1, h - 2, w - 2, 1, GD); p.slab(3, 3, w - 6, h - 6, X, line=K)
    if n == 0:
        p.fill([(5, 23), (7, 18), (14, 18), (16, 23)], K); p.box(10, 19, 2, 3, B); skull(p, 6, 8); p.path([(6, 9), (8, 7), (14, 7), (15, 10)], W)
    elif n == 1:
        p.fill([(4, 15), (7, 12), (20, 12), (23, 15)], K); skull(p, 9, 4); p.path([(9, 5), (11, 3), (16, 3), (18, 6)], W); p.path([(20, 12), (23, 5)], B)
    else:
        p.box(4, 4, 10, 15, D); p.path([(4, 4), (13, 18)], X); p.path([(13, 4), (4, 18)], X); p.slab(5, 9, 8, 5, B, line=K); p.box(7, 11, 4, 1, RM)
    return p


def frame(n):
    """What else hangs between the conductors."""
    if n == 3:      # somebody took it, and the wall's remembered
        p = Draw(20, 25); p.box(1, 1, 18, 23, X); p.path([(9, 1), (10, 3), (11, 1)], G); p.path([(3, 22), (3, 3), (16, 3)], D); return p
    if n == 4:      # the wig, on its own
        p = Draw(24, 24); p.slab(0, 0, 24, 24, G); p.slab(3, 3, 18, 18, RD); p.shape([(7, 15), (6, 9), (9, 6), (14, 6), (17, 9), (18, 15), (15, 13), (14, 9), (10, 9), (9, 13)], W, line=K); p.dots(M, (8, 11), (16, 11), (12, 7)); return p
    if n == 5:      # all forty of them, very small
        p = Draw(36, 20); p.slab(0, 0, 36, 20, GD); p.slab(2, 2, 32, 16, X)
        for y in (5, 9, 13):
            for x in range(5 + (y == 9) * 2, 31, 4): p.box(x, y, 2, 2, B if (x * y) % 7 else BS); p.dots(PM if x % 3 else RM, (x, y + 2), (x + 1, y + 2))
        return p
    if n == 6:      # cut out of it with a knife
        p = Draw(22, 28); p.slab(0, 0, 22, 28, G); p.slab(3, 3, 16, 22, D); p.fill([(7, 23), (6, 14), (8, 8), (13, 8), (15, 14), (15, 23)], K); p.shape([(13, 16), (19, 20), (17, 27), (13, 23)], B, line=K); p.path([(6, 13), (4, 10)], K); return p
    if n == 7:      # an oval, and he's looking away
        p = Draw(22, 26); p.oval(1, 1, 20, 24, G); p.oval(3, 3, 16, 20, PD); p.fill([(6, 20), (8, 16), (14, 16), (16, 20), (12, 22), (9, 22)], K); p.shape([(8, 13), (7, 9), (9, 6), (13, 6), (15, 9), (14, 13)], W, line=K); p.path([(9, 14), (13, 14)], M); p.dots(M, (10, 9), (12, 11)); return p
    # the theatre, when it was open
    p = Draw(30, 22); p.slab(0, 0, 30, 22, GD); p.slab(2, 2, 26, 18, PM); p.shape([(6, 18), (6, 10), (15, 5), (24, 10), (24, 18)], M, line=K)
    for x in (9, 14, 19): p.box(x, 12, 2, 5, G)
    p.dots(W, (6, 5), (22, 5), (25, 8)); return p


def column(n):
    """Somebody holding the ceiling up. The other one's stopped."""
    p = Draw(26, 62); p.slab(1, 53, 24, 8, M); p.box(2, 54, 22, 1, L); p.shape([(4, 53), (5, 40), (20, 40), (21, 53)], D, line=K)
    for x in (8, 12, 16): p.path([(x, 42), (x - (x < 12) + (x > 12), 51)], M)
    p.box(11, 22, 3, 18, K); p.box(12, 22, 1, 18, B)
    for i, w in enumerate((7, 7, 6, 4)): p.box(12 - w, 23 + i * 3, w * 2 + 1, 2, B); p.box(12 + w // 2, 23 + i * 3, w // 2 + 1, 2, BS); p.box(12 - w, 25 + i * 3, w * 2 + 1, 1, K)
    p.shape([(8, 36), (16, 36), (18, 40), (7, 40)], B, line=K); skull(p, 8, 12)
    if n == 0:
        p.slab(1, 0, 24, 6, L); p.box(2, 4, 22, 1, M)
        for a, b in (((5, 24), (2, 7)), ((19, 24), (23, 7))): q = ((a[0] + b[0]) // 2 + (-2 if a[0] < 12 else 2), 15); p.path([a, q, b], K); p.path([(a[0], a[1] - 1), (q[0] + (1 if a[0] < 12 else -1), q[1]), (b[0] + (1 if a[0] < 12 else -1), b[1])], B)
    else:
        p.path([(5, 24), (2, 31), (7, 36)], B); p.path([(19, 24), (23, 30), (18, 35)], BS); p.shape([(2, 5), (9, 1), (23, 4), (22, 9), (8, 7)], L, line=K)
    return p


def ropes():
    """Where the ropes are tied off."""
    p = Draw(44, 44)
    for i, x in enumerate((6, 13, 20, 27, 35)):
        p.path([(x, 0), (x, 30)], GD if i != 3 else G); p.path([(x + 1, 0), (x + 1, 30)], G if i != 3 else B)
        if i in (1, 4): p.shape([(x - 2, 31), (x + 3, 31), (x + 4, 40), (x - 1, 42), (x - 3, 38)], GD, line=K); p.path([(x - 1, 34), (x + 2, 34)], G)
    p.slab(1, 24, 42, 5, M); p.box(2, 25, 40, 1, L)
    for x in (6, 13, 20, 27, 35): p.box(x, 21, 2, 11, K); p.box(x, 22, 1, 9, B)
    return p


def podium():
    """His box, from above and a long way off."""
    p = Draw(60, 14); p.shape([(6, 4), (53, 4), (58, 8), (52, 12), (7, 12), (1, 8)], D, line=K); p.path([(6, 5), (53, 5)], M)
    for x in (8, 17, 26, 35, 44): p.box(x, 8, 4, 2, G); p.dots('#fff3d0', (x + 1, 8))
    return p


def rail(n):
    """0 as it was, 1 with one kicked out, 2 with a shawl over it, 3 with somebody's hands."""
    p = Draw(80, 20)
    for i, x in enumerate(range(4, 80, 10)):
        if n == 1 and i == 5: p.path([(x - 2, 16), (x + 7, 12)], M); continue
        p.shape([(x, 7), (x + 2, 7), (x + 1, 10), (x + 3, 14), (x + 2, 17), (x, 17), (x - 1, 14), (x + 1, 10)], M if not (n == 1 and i == 2) else GD, line=K); p.dots(L if not (n == 1 and i == 2) else G, (x, 14), (x, 9))
    p.box(0, 4, 80, 4, K); p.box(0, 5, 80, 1, L); p.box(0, 6, 80, 1, M); p.box(0, 17, 80, 3, K); p.box(0, 18, 80, 1, M)
    if n == 2: p.shape([(22, 4), (45, 4), (46, 12), (42, 14), (38, 12), (34, 16), (30, 13), (25, 15), (21, 11)], RM, line=K); p.path([(24, 5), (43, 5)], R); p.fill([(38, 6), (45, 6), (45, 11), (41, 12)], RD); p.dots(G, (25, 14), (34, 15), (42, 13))
    if n == 4: p.shape([(50, 3), (53, 0), (56, 3), (59, 0), (62, 3), (62, 5), (50, 5)], G, line=K); p.dots(X, (53, 1), (59, 1)); p.path([(62, 4), (66, 9), (64, 13)], GD); p.box(2, 4, 76, 1, RM); p.box(2, 5, 76, 1, R)
    if n == 3:
        for x in (30, 45):
            p.shape([(x, 3), (x + 6, 3), (x + 6, 6), (x, 6)], B, line=K)
            for i in (0, 2, 4, 6): p.box(x + i, 6, 1, 4, B if i < 4 else BS)
    return p


def ribs(down):
    p = Draw(16, 20)
    if down: p.box(2, 17, 11, 2, K); p.box(3, 17, 9, 1, BS); return p
    p.shape([(6, 18), (6, 3), (9, 3), (9, 18)], BS, line=K)
    for y in (4, 8, 12):
        p.path([(7, y), (3, y), (1, y + 2), (2, y + 4)], K); p.path([(8, y), (12, y), (14, y + 2), (13, y + 4)], K)
        p.path([(7, y - 1), (3, y - 1), (1, y + 1), (2, y + 3)], B); p.path([(8, y - 1), (12, y - 1), (14, y + 1), (13, y + 3)], B)
    p.box(4, 18, 8, 1, B); return p


def sandbag():
    p = Draw(18, 38)
    p.path([(8, 0), (8, 18)], M); p.path([(9, 0), (9, 18)], X)
    p.shape([(6, 17), (11, 17), (10, 20), (15, 23), (16, 31), (14, 36), (3, 36), (1, 31), (2, 23), (7, 20)], BS, line=K); p.fill([(11, 21), (15, 23), (16, 31), (14, 36), (10, 36), (13, 29)], '#7d6d68'); p.box(7, 20, 4, 1, K); p.box(5, 27, 6, 5, B); p.box(6, 28, 4, 1, K); p.box(6, 30, 2, 1, K); return p


def screen():
    p = Draw(44, 36)
    for i, (x, t) in enumerate(((1, 5), (15, 3), (29, 5))):
        p.shape([(x, 34), (x, t + 2), (x + 4, t), (x + 9, t), (x + 13, t + 2), (x + 13, 34)], (M, D, M)[i], line=K); p.shape([(x + 3, 30), (x + 3, t + 5), (x + 10, t + 5), (x + 10, 30)], PD, line=None); p.path([(x + 1, 33), (x + 1, t + 3)], L)
    # her gown, over the top of it
    p.shape([(16, 1), (24, 1), (26, 6), (24, 10), (27, 20), (20, 22), (13, 20), (17, 10), (15, 6)], '#9a4ee6', line=K); p.fill([(22, 2), (24, 1), (26, 6), (24, 10), (27, 20), (21, 21)], '#5a2a9c'); p.dots(G, (18, 13), (20, 17), (17, 18))
    return p


def seat(p, x, how):
    """
    One seat of the stalls, 17 wide and 28 tall. They've all turned round to see who came in.
    how: '-' as it was, 'b' with its carving knocked off, 'w' a kitchen chair somebody put there instead, 'u' folded up, 'r' ripped, 'c' with a coat over it, 's' with somebody asleep on it, 'p' with a programme, 'x' gone.
    """
    # the iron feet are always there
    for a, d in ((x + 1, 1), (x + 14, -1)): p.box(a, 21, 2, 6, K); p.box(a + (d < 0), 21, 1, 5, D); p.box(a - (d > 0), 26, 4, 2, K); p.box(a, 26, 2, 1, D)
    if how == 'w':
        for a in (x + 4, x + 11): p.box(a - 1, 5, 4, 14, K); p.box(a, 6, 2, 13, GD); p.box(a, 6, 1, 11, G)
        for b in (7, 12): p.slab(x + 4, b, 10, 4, GD); p.box(x + 5, b + 1, 8, 1, G)
        p.shape([(x + 4, 17), (x + 13, 17), (x + 15, 21), (x + 2, 21)], G, line=K); p.box(x + 3, 21, 12, 1, GD)
        return
    if how == 'x':
        p.box(x + 3, 24, 11, 1, D); p.dots(L, (x + 5, 23), (x + 11, 23)); p.path([(x + 6, 23), (x + 7, 20), (x + 9, 21)], L); return
    # a carved top, a back that narrows at the waist
    p.shape([(x + 3, 17), (x + 2, 11), (x + 1, 6), (x + 3, 4), (x + 13, 4), (x + 15, 6), (x + 14, 11), (x + 13, 17)], G if how != 'r' else GD, line=K)
    if how in 'bru': p.path([(x + 5, 3), (x + 7, 3)], K); p.dots(GD, (x + 6, 4), (x + 10, 4), (x + 14, 7)); p.dots(K, (x + 12, 4), (x + 13, 4), (x + 13, 5))
    else: p.shape([(x + 5, 4), (x + 6, 2), (x + 8, 0), (x + 10, 2), (x + 11, 4)], G, line=K); p.dots(GD, (x + 8, 2), (x + 10, 3), (x + 14, 7), (x + 13, 12)); p.dots(R, (x + 8, 3))
    p.fill([(x + 4, 16), (x + 4, 11), (x + 3, 7), (x + 5, 6), (x + 11, 6), (x + 13, 7), (x + 12, 11), (x + 12, 16)], PM); p.fill([(x + 10, 6), (x + 13, 7), (x + 12, 11), (x + 12, 16), (x + 10, 16)], PD); p.path([(x + 5, 7), (x + 8, 7)], P)
    for a, b in ((6, 9), (10, 9), (8, 12)): p.dots(PD if a < 10 else X, (x + a, b))
    if how == 'r':
        p.shape([(x + 5, 8), (x + 9, 7), (x + 7, 10), (x + 10, 13), (x + 6, 12)], B, line=None); p.path([(x + 8, 11), (x + 11, 10), (x + 10, 8)], L); p.dots(BS, (x + 7, 9))
    # arms, scrolled
    for a in (x - 1, x + 13): p.shape([(a, 22), (a, 13), (a + 1, 11), (a + 3, 11), (a + 4, 13), (a + 3, 15), (a + 3, 22)], M, line=K); p.dots(L, (a + 1, 12), (a + 2, 12), (a + 1, 15)); p.dots(D, (a + 2, 14))
    if how == 'u':
        p.shape([(x + 4, 22), (x + 4, 12), (x + 12, 12), (x + 12, 22)], PD, line=K); p.box(x + 5, 13, 7, 1, PM); p.box(x + 7, 16, 3, 3, B); p.dots(K, (x + 8, 17))
    else:
        # the cushion, from a little above, and its front
        p.shape([(x + 4, 16), (x + 12, 16), (x + 13, 20), (x + 3, 20)], P, line=K); p.path([(x + 5, 17), (x + 9, 17)], '#d3caff'); p.shape([(x + 3, 20), (x + 13, 20), (x + 13, 23), (x + 3, 23)], PM, line=K); p.path([(x + 4, 23), (x + 12, 23)], G)
    if how == 'c':
        p.shape([(x + 1, 3), (x + 9, 2), (x + 13, 5), (x + 12, 13), (x + 14, 24), (x + 6, 25), (x + 7, 13), (x + 2, 10)], RM, line=K); p.fill([(x + 10, 4), (x + 13, 5), (x + 12, 13), (x + 14, 24), (x + 11, 24)], RD); p.path([(x + 8, 4), (x + 8, 20)], R); p.dots(G, (x + 9, 9), (x + 9, 14))
    elif how == 's':
        p.shape([(x + 2, 22), (x + 3, 14), (x + 6, 12), (x + 11, 12), (x + 13, 15), (x + 14, 22)], M, line=K); p.path([(x + 4, 16), (x + 9, 16)], L); p.path([(x + 5, 20), (x + 12, 20)], L); p.fill([(x + 11, 14), (x + 13, 15), (x + 14, 22), (x + 11, 22)], D)
        skull(p, x + 2, 5); p.box(x + 4, 8, 7, 2, B); p.path([(x + 4, 9), (x + 5, 9)], K); p.path([(x + 8, 9), (x + 9, 9)], K)
    elif how == 'p':
        p.shape([(x + 5, 19), (x + 6, 13), (x + 12, 14), (x + 11, 20)], B, line=K); p.path([(x + 8, 15), (x + 10, 15)], RM); p.path([(x + 7, 17), (x + 10, 18)], M)


ROWS = ('-ub', 'cbw', 'bs', 'u-x', 'wr-', 'bwx', 's-c', 'r-', 'b-p')


def seats(n):
    """A row: never the same as the one beside it, and never quite even."""
    p = Draw(54, 28); x = 2
    for i, how in enumerate(ROWS[n]): seat(p, x, how); x += 17 + (i + n) % 2
    q = Draw(p.p.im.getbbox()[2], 28); q.p.im.paste(p.p.im, (0, 0)); return q


def shelves(n):
    p = Draw(46, 42)
    p.shape([(1, 41), (1, 4), (44, 4), (44, 41)], M, line=K); p.box(4, 7, 38, 32, '#10142e'); p.slab(0, 1, 46, 5, L); p.box(1, 4, 44, 1, M)
    for row, y in enumerate((17, 28, 39)):
        p.box(3, y, 40, 2, M); p.box(3, y, 40, 1, L); x = 4; i = row * 5 + n * 3
        while x < 40:
            i += 1; q = i * 7 % 11
            if q == 3:
                if x < 33: skull(p, x, y - 8, 1)
                x += 8; continue
            if q == 5: x += 4; continue
            w = 3 + (q % 3 == 0); h = 6 + q % 4
            if x + w > 41: break
            col, dk = ((PM, PD), (L, M), (G, GD), (M, D))[q % 4]
            p.box(x, y - h, w, h, col); p.box(x + w - 1, y - h, 1, h, dk); p.box(x, y - h + 2, w - 1, 1, B if q % 2 else dk); x += w
    p.box(3, 41, 40, 1, X); return p


def sign():
    p = Draw(54, 28)
    p.path([(8, 0), (8, 5)], D); p.path([(45, 0), (45, 5)], D); p.slab(0, 4, 54, 24, G); p.box(1, 26, 52, 1, GD); p.slab(3, 7, 48, 18, X, line=K)
    for x in (18, 34): p.path([(x, 14), (x + 2, 16), (x, 18)], L)
    return p


def singer(n):
    """n % 3: 0 and 1 with its mouth open, 2 shut. n // 3: what it's been put on; the skulls themselves are all alike."""
    p = Draw(18, 27); on = n // 3; n %= 3; o = (4, 3, 0)[n]; y = (0, 1, 5)[n]; lip = y + 11 - (2 if o else 0); C = '#c9b8a0'
    if on == 0:      # a column's top
        p.slab(1, 17, 16, 4, L); p.box(2, 19, 14, 1, M); p.shape([(4, 21), (13, 21), (12, 26), (5, 26)], M, line=K); p.path([(7, 21), (7, 25)], D); p.path([(10, 21), (10, 25)], D)
    elif on == 1:    # a flowerpot
        p.slab(2, 17, 14, 4, GD); p.box(3, 18, 12, 1, G); p.shape([(3, 21), (14, 21), (12, 26), (5, 26)], GD, line=K); p.path([(5, 22), (6, 25)], G)
    elif on == 2:    # three hymn books
        for a, w, col, dk, b in ((1, 15, PM, PD, 23), (3, 13, RM, RD, 20), (2, 14, M, D, 17)): p.slab(a, b, w, 4, col); p.box(a + w - 3, b + 1, 2, 2, B); p.box(a + 1, b + 2, w - 4, 1, dk)
    elif on == 3:    # a hatbox
        p.shape([(3, 20), (14, 20), (14, 26), (3, 26)], P, line=K); p.slab(1, 17, 16, 4, PM); p.box(2, 18, 14, 1, P); p.box(8, 20, 2, 6, G); p.box(8, 17, 2, 3, G)
    elif on == 4:    # a drum
        p.shape([(2, 18), (15, 18), (15, 26), (2, 26)], M, line=K); p.box(2, 17, 14, 2, B); p.box(2, 25, 14, 1, B); p.path([(3, 20), (6, 24), (9, 20), (12, 24), (15, 20)], G)
    else:            # a bucket, upside down
        p.shape([(4, 18), (13, 18), (15, 26), (2, 26)], L, line=K); p.fill([(11, 18), (13, 18), (15, 26), (11, 26)], M); p.box(2, 25, 14, 1, D); p.path([(5, 20), (5, 23)], W)
    if o: p.shape([(4, 13), (13, 13), (13, 15), (11, 17), (6, 17), (4, 15)], BS, line=K); p.box(5, y + 9, 8, 6 - y, K); p.box(6, 15, 6, 1, B)
    p.shape([(2, y + 7), (2, y + 3), (4, y + 1), (12, y + 1), (15, y + 3), (15, y + 7), (13, y + 9), (12, lip), (5, lip), (4, y + 9)], B, line=K)
    # a darker cap, and a shadow at the temple that runs down to the jaw
    p.fill([(4, y + 1), (12, y + 1), (14, y + 3), (10, y + 3), (8, y + 2), (6, y + 3), (4, y + 2)], C); p.fill([(13, y + 2), (15, y + 3), (15, y + 7), (13, y + 9), (12, lip), (13, y + 6)], BS); p.path([(4, y + 9), (6, y + 8)], C)
    if o:
        p.box(4, y + 4, 3, 4, K); p.box(9, y + 4, 4, 4, K); p.dots(G, (5, y + 6), (10, y + 6))
        for x in (6, 9, 12): p.dots(K, (x, y + 9))
    else:
        p.path([(4, y + 6), (6, y + 6)], K); p.path([(9, y + 6), (12, y + 6)], K); p.path([(5, y + 10), (12, y + 10)], K); p.dots(K, (7, y + 9), (10, y + 9))
    p.dots(K, (7, y + 7)); return p


def stool(n):
    if n:
        # a tall one, with a hat keeping it
        p = Draw(14, 24); p.path([(3, 22), (5, 13)], M); p.path([(10, 22), (8, 13)], D); p.path([(4, 18), (9, 18)], D); p.slab(1, 10, 12, 4, GD); p.box(2, 11, 10, 1, G)
        p.box(0, 8, 14, 3, K); p.box(1, 9, 12, 1, P); p.shape([(4, 8), (4, 2), (9, 2), (9, 8)], PM, line=K); p.box(4, 7, 6, 1, R); return p
    p = Draw(14, 13); p.box(2, 6, 1, 6, M); p.box(11, 6, 1, 6, D); p.box(6, 6, 2, 5, D); p.path([(3, 9), (10, 9)], D); p.shape([(1, 6), (0, 4), (2, 2), (11, 2), (13, 4), (12, 6)], PM, line=K); p.path([(3, 2), (9, 2)], P); return p


def vanity():
    p = Draw(44, 46)
    p.shape([(8, 30), (8, 9), (12, 3), (18, 1), (25, 1), (31, 3), (35, 9), (35, 30)], G, line=K); p.shape([(12, 28), (12, 10), (15, 6), (19, 4), (24, 4), (28, 6), (31, 10), (31, 28)], X, line=K); p.path([(15, 14), (20, 8)], M); p.path([(16, 18), (24, 9)], M)
    for x, y in ((9, 13), (9, 20), (34, 13), (34, 20), (14, 4), (29, 4)): p.box(x, y, 2, 2, '#fff3d0')
    p.shape([(25, 18), (31, 17), (31, 23), (26, 24)], B, line=K)
    p.shape([(3, 45), (3, 32), (40, 32), (40, 45)], D, line=K); p.box(15, 36, 14, 10, K); p.slab(5, 34, 10, 6, M, line=X); p.slab(29, 34, 10, 6, M, line=X); p.dots(G, (10, 37), (34, 37)); p.slab(0, 28, 44, 5, L); p.box(1, 31, 42, 1, M)
    p.box(6, 24, 3, 4, P); p.box(7, 22, 1, 2, G); p.box(12, 26, 4, 2, PM); p.shape([(17, 28), (18, 25), (21, 25), (22, 28)], '#9a4ee6', line=K); return p


def coffin():
    """Velvet, and a metronome lying on it. It hasn't stopped."""
    p = Draw(44, 28)
    p.shape([(1, 26), (0, 14), (43, 14), (42, 26)], M, line=K); p.box(2, 15, 40, 1, L); p.path([(3, 24), (40, 24)], X)
    for x in (8, 21, 34): p.box(x, 18, 3, 2, G); p.box(x, 20, 3, 1, GD)
    p.shape([(2, 14), (4, 8), (39, 8), (41, 14)], RM, line=K); p.path([(5, 9), (38, 9)], R)
    p.shape([(16, 12), (20, 1), (23, 1), (27, 12)], G, line=K); p.fill([(20, 3), (23, 3), (25, 10), (18, 10)], K); p.path([(22, 10), (25, 1)], B); p.box(24, 3, 2, 2, B); p.box(17, 11, 10, 1, GD); return p


def bearers():
    """Two of them and a box, coming through."""
    p = Draw(50, 36)
    for x in (6, 37):
        p.box(x + 1, 28, 2, 6, B); p.box(x + 6, 28, 2, 6, BS); p.box(x - 1, 33, 4, 2, K); p.box(x + 4, 33, 4, 2, K); p.shape([(x - 1, 29), (x, 20), (x + 8, 20), (x + 9, 29)], X, line=K); p.box(x + 4, 22, 1, 6, G)
        skull(p, x, 11)
    p.shape([(1, 11), (3, 3), (46, 3), (48, 11)], M, line=K); p.path([(4, 4), (45, 4)], L); p.box(2, 10, 46, 1, X)
    for x in (12, 24, 35): p.box(x, 7, 3, 2, G)
    return p


def poster1():
    p = Draw(24, 19); p.shape([(1, 2), (22, 1), (22, 17), (12, 16), (1, 17)], '#d8cfe6', line=K); skull(p, 3, 4, 1); p.box(12, 5, 8, 1, '#9a4ee6'); p.box(12, 8, 6, 1, M); p.box(12, 11, 7, 1, M); return p


def barman(f):
    """Behind the bar since before there was one. Polishing."""
    p = Draw(28, 30); y = f % 2
    p.shape([(4, 29), (5, 18 + y), (9, 15 + y), (18, 15 + y), (22, 18 + y), (23, 29)], X, line=K); p.fill([(10, 16 + y), (17, 16 + y), (15, 29), (12, 29)], B); p.shape([(10, 16 + y), (13, 17 + y), (17, 16 + y), (17, 19 + y), (13, 18 + y), (10, 19 + y)], RM, line=K)
    p.shape([(7, 11 + y), (7, 5 + y), (9, 3 + y), (17, 3 + y), (19, 5 + y), (19, 11 + y), (17, 14 + y), (9, 14 + y)], B, line=K); p.fill([(17, 3 + y), (19, 5 + y), (19, 11 + y), (17, 13 + y)], BS)
    p.box(8, 6 + y, 3, 3, K); p.box(13, 6 + y, 3, 3, K); p.dots(K, (11, 10 + y), (9, 12 + y), (11, 12 + y), (13, 12 + y), (15, 12 + y)); p.path([(8, 4 + y), (11, 2 + y), (17, 2 + y)], L)
    p.shape([(9, 25), (9, 21), (14, 21), (13, 25)], W, line=K); p.limb([(21, 20 + y), (21, 25), (15, 24 - y)], 3, 2.6, (D, X)); p.shape([(12, 23 - y), (15, 22 - y), (16, 25 - y), (13, 25 - y)], B, line=K); p.limb([(6, 20 + y), (6, 25), (9, 24)], 3, 2.6, (D, X)); return p


def side(*ps):
    """Several of a kind in one picture."""
    two = Pix(sum(q.p.w for q in ps), ps[0].p.h); x = 0
    for q in ps: two.paste(q.p, x); x += q.p.w
    s = Draw(1, 1); s.p = two; return s


DOORS = dict(StageDoor=stagedoor, SideDoor=sidedoor, LastDoor=lastdoor)
def lostshelf():
    """Lost property, a hole each: hats, an umbrella, one left ear, a glove, a wig."""
    p = Draw(46, 44)
    p.shape([(1, 43), (1, 3), (44, 3), (44, 43)], M, line=K); p.slab(0, 0, 46, 5, L); p.box(1, 3, 44, 1, M)
    for j in range(3):
        for i in range(3): p.box(4 + i * 13, 7 + j * 12, 12, 10, '#10142e'); p.box(4 + i * 13, 17 + j * 12, 12, 1, L)
    p.shape([(6, 16), (8, 15), (8, 10), (13, 10), (13, 15), (15, 16)], PM, line=K); p.box(8, 14, 6, 1, G)
    p.shape([(21, 11), (24, 10), (26, 12), (25, 15), (23, 16), (22, 14)], B, line=K); p.dots(BS, (24, 13))
    p.path([(40, 8), (33, 15)], RM); p.path([(41, 9), (34, 16)], RD); p.dots(G, (32, 15), (32, 16))
    p.shape([(6, 28), (6, 24), (9, 21), (12, 24), (13, 28)], P, line=K); p.dots(PD, (9, 24), (10, 26), (8, 27))
    skull(p, 31, 20, 1); p.box(18, 26, 9, 2, G); p.box(20, 24, 5, 2, G); p.box(20, 25, 5, 1, RM)
    p.box(6, 37, 7, 3, B); p.dots(B, (7, 36), (9, 35), (11, 36), (13, 37)); p.box(19, 33, 2, 7, L); p.box(23, 33, 2, 7, L); p.box(18, 39, 4, 1, M); p.box(23, 39, 4, 1, M)
    p.shape([(32, 40), (31, 36), (33, 33), (37, 33), (39, 36), (38, 40)], PM, line=K); p.box(34, 32, 2, 1, G); return p


def suitcases():
    p = Draw(30, 30)
    p.slab(1, 19, 28, 11, PM); p.box(2, 20, 26, 1, P); p.box(6, 20, 2, 9, G); p.box(22, 20, 2, 9, G); p.box(13, 23, 5, 3, B)
    p.slab(4, 10, 21, 10, M); p.box(5, 11, 19, 1, L); p.box(9, 13, 4, 4, B); p.dots(RM, (10, 14), (11, 15)); p.box(17, 14, 3, 1, G)
    p.slab(8, 4, 14, 7, GD); p.box(9, 5, 12, 1, G); p.box(13, 2, 4, 1, K); p.dots(K, (12, 3), (17, 3)); return p


def spotlight():
    """On three legs, looking down at whatever's in front of it."""
    p = Draw(30, 44)
    for x in (6, 14, 22): p.path([(15, 22), (x, 42)], K); p.path([(14, 22), (x - 1, 42)], L if x < 15 else M)
    p.box(13, 18, 4, 5, K); p.box(14, 18, 2, 5, L)
    p.shape([(3, 12), (20, 2), (26, 10), (24, 15), (9, 22)], M, line=K, top=X); p.path([(6, 12), (19, 4)], L); p.shape([(2, 12), (5, 10), (11, 21), (8, 23)], G, line=K); p.path([(4, 13), (8, 20)], '#fff3d0'); p.path([(20, 5), (23, 13)], X); return p


def metronome():
    """As tall as you are. It has never stopped."""
    p = Draw(28, 44)
    p.shape([(9, 2), (18, 2), (24, 38), (3, 38)], PM, line=K, top=X); p.fill([(16, 3), (18, 3), (24, 38), (20, 38)], PD); p.shape([(10, 6), (15, 6), (18, 28), (7, 28)], '#10142e', line=X)
    for y in range(9, 28, 4): p.box(12, y, 2, 1, M)
    p.path([(13, 28), (18, 4)], B); p.slab(14, 10, 6, 5, G); p.box(5, 31, 17, 1, P); p.box(12, 33, 3, 3, G); p.slab(1, 38, 26, 5, M); p.box(2, 39, 24, 1, L); return p


def boxchair(n):
    if n:
        # pushed back, with a fur left on it
        p = Draw(22, 32); p.shape([(5, 18), (3, 5), (6, 1), (11, 1), (14, 4), (16, 18)], GD, line=K); p.shape([(7, 17), (5, 6), (7, 3), (10, 3), (12, 6), (14, 17)], RD, line=None); p.shape([(3, 18), (18, 18), (18, 22), (3, 22)], RM, line=K); p.box(4, 18, 14, 1, R); p.box(4, 22, 2, 9, GD); p.box(15, 22, 2, 9, G)
        p.shape([(2, 4), (7, 2), (13, 5), (18, 12), (17, 24), (13, 25), (13, 14), (8, 9), (3, 9)], W, line=K); p.path([(5, 7), (10, 9), (15, 15), (15, 23)], M); return p
    p = Draw(18, 32)
    p.shape([(3, 18), (3, 6), (6, 2), (11, 2), (14, 6), (14, 18)], G, line=K); p.shape([(5, 17), (5, 7), (7, 4), (10, 4), (12, 7), (12, 17)], RM, line=None); p.path([(6, 8), (8, 5)], R)
    p.shape([(1, 18), (16, 18), (16, 22), (1, 22)], RM, line=K); p.box(2, 18, 14, 1, R); p.box(2, 22, 2, 9, G); p.box(13, 22, 2, 9, GD); p.box(5, 23, 1, 6, GD); p.box(11, 23, 1, 6, GD); return p


def table():
    """For two. One of them's still holding the glass."""
    p = Draw(34, 28)
    p.box(16, 14, 3, 11, K); p.box(16, 14, 2, 11, L); p.shape([(10, 26), (13, 24), (21, 24), (24, 26)], M, line=K)
    p.shape([(1, 13), (5, 10), (28, 10), (32, 13), (28, 16), (5, 16)], PM, line=K); p.path([(5, 11), (27, 11)], P); p.path([(4, 15), (28, 15)], PD)
    p.box(9, 5, 4, 3, W); p.box(10, 8, 2, 3, L); p.box(9, 11, 4, 1, L); p.shape([(20, 11), (20, 4), (22, 2), (22, 0), (24, 0), (24, 2), (26, 4), (26, 11)], M, line=K); p.box(21, 6, 4, 3, B); p.path([(6, 9), (9, 7)], B); p.dots(B, (5, 10), (6, 10)); return p


def wreath(n):
    """On an easel, with a ribbon."""
    p = Draw(24, 38)
    for x0, x1 in ((9, 3), (14, 20)): p.path([(x0, 6), (x1, 36)], GD); p.path([(x0 + 1, 6), (x1 + 1, 36)], K)
    leaf, dk = ('#3a7a6a', '#24564f')
    p.shape([(7, 4), (11, 2), (15, 4), (19, 9), (19, 14), (15, 19), (8, 19), (4, 14), (4, 9)], leaf, line=K); p.path([(6, 15), (9, 18), (15, 18), (18, 14)], dk); p.shape([(9, 9), (11, 8), (14, 9), (14, 13), (11, 14), (9, 13)], '#10142e', line=K)
    for x, y in ((6, 9), (9, 4), (15, 5), (17, 11), (14, 17), (7, 15)): p.box(x, y, 2, 2, (R, B, P)[n]); p.dots((RD, BS, PD)[n], (x + 1, y + 1))
    p.shape([(5, 20), (18, 18), (19, 22), (6, 24)], B, line=K); p.path([(8, 22), (10 + n * 2, 21)], (RM, D, PD)[n]); return p


def mops():
    """Two mops in a bucket. One has been given a hat."""
    p = Draw(24, 42)
    p.path([(8, 12), (11, 34)], GD); p.path([(9, 12), (12, 34)], K); p.path([(17, 8), (14, 34)], G); p.path([(18, 8), (15, 34)], K)
    for x, y in ((8, 11), (17, 8)):
        p.shape([(x - 4, y + 5), (x - 4, y), (x - 1, y - 3), (x + 2, y - 3), (x + 4, y), (x + 5, y + 6), (x + 2, y + 4), (x, y + 7), (x - 2, y + 4)], W, line=K); p.path([(x + 2, y - 1), (x + 3, y + 3)], L); p.path([(x - 1, y - 1), (x - 1, y + 4)], L)
    p.shape([(4, 8), (5, 7), (5, 3), (10, 3), (10, 7), (12, 8)], PM, line=K); p.box(5, 7, 6, 1, G)
    p.shape([(4, 40), (2, 29), (21, 29), (19, 40)], M, line=K); p.box(3, 29, 18, 2, L); p.path([(16, 32), (15, 39)], D); return p


def bigfork():
    """An A, standing on its own foot."""
    p = Draw(18, 40)
    p.shape([(3, 2), (6, 2), (6, 17), (8, 20), (10, 20), (12, 17), (12, 2), (15, 2), (15, 19), (11, 24), (11, 33), (7, 33), (7, 24), (3, 19)], L, line=K); p.path([(4, 3), (4, 18), (8, 23), (8, 32)], W); p.path([(14, 3), (14, 18)], M)
    p.shape([(2, 38), (5, 34), (13, 34), (16, 38)], M, line=K); p.path([(6, 35), (12, 35)], L); return p


def banner():
    """Black, for him. The notes hang upside down."""
    p = Draw(24, 48)
    p.slab(0, 0, 24, 3, GD); p.shape([(3, 3), (20, 3), (20, 45), (12, 38), (3, 45)], '#1d1838', line=K); p.path([(5, 4), (5, 40)], PD); p.path([(18, 4), (18, 40)], PD)
    p.shape([(10, 15), (10, 9), (14, 9), (14, 15)], '#1d1838', line=None); p.box(9, 12, 1, 12, B); p.box(9, 10, 4, 3, B); p.box(15, 14, 1, 12, B); p.box(15, 12, 3, 3, B); p.path([(9, 24), (15, 26)], B); p.path([(9, 25), (15, 27)], BS); return p


def washing():
    """Page one, page one and page one, pegged up to dry."""
    p = Draw(112, 34)
    ys = [2 + round(5 * (1 - ((x - 55) / 55) ** 2)) for x in range(112)]
    for x, y in enumerate(ys): p.box(x, y, 1, 1, BS)
    p.box(0, 0, 3, 4, GD); p.box(109, 0, 3, 4, GD)
    for i, (x, w, h) in enumerate(((7, 13, 17), (25, 13, 19), (43, 13, 16), (74, 13, 19), (92, 12, 16))):
        y = ys[x + 6]; tilt = i % 2
        p.shape([(x, y + tilt), (x + w, y + 1 - tilt), (x + w + (1 if tilt else -1), y + h), (x + (1 if tilt else -1), y + h + tilt)], B, line=K)
        for j in range(4, h - 2, 4): p.path([(x + 3, y + j), (x + w - 3, y + j)], M); p.box(x + 3 + (j + i * 3) % 7, y + j - 2, 2, 2, D)
        p.box(x + 3, y - 1, 1, 3, G); p.box(x + w - 3, y - 1, 1, 3, G)
    # one got away
    p.box(61, 7, 1, 3, G); p.shape([(60, 24), (68, 21), (71, 29), (63, 32)], B, line=K); p.path([(63, 25), (67, 24)], M); return p


def greatportrait():
    """The conductor, by the conductor. It's hung a little too low, so that it looks at you."""
    p = Draw(74, 46)
    p.slab(0, 0, 74, 46, G); p.box(1, 43, 72, 2, GD); p.slab(4, 4, 66, 38, X, line=K); p.fill([(6, 40), (12, 26), (26, 21), (48, 21), (61, 27), (67, 40)], D)
    p.fill([(18, 40), (22, 32), (32, 28), (44, 28), (54, 33), (58, 40)], K); p.fill([(34, 29), (41, 29), (38, 40)], B); p.box(33, 28, 9, 3, RM)
    p.fill([(46, 9), (60, 6), (56, 12), (64, 14), (56, 18), (60, 24), (48, 22)], W); p.fill([(47, 15), (56, 17), (59, 23), (48, 22)], L)
    p.shape([(25, 17), (24, 11), (28, 7), (43, 7), (48, 11), (48, 18), (44, 22), (43, 27), (29, 27), (28, 22)], B, line=K); p.fill([(45, 9), (48, 11), (48, 18), (44, 22), (43, 26), (41, 26), (42, 20)], BS)
    p.box(26, 12, 5, 6, K); p.box(35, 12, 7, 6, K); p.box(27, 14, 2, 2, G); p.box(36, 14, 2, 2, G); p.box(31, 18, 2, 2, K); p.box(29, 23, 12, 1, K)
    for x in range(31, 41, 3): p.box(x, 23, 1, 4, K)
    p.path([(14, 36), (10, 14)], W); p.shape([(11, 33), (16, 33), (17, 38), (11, 38)], B, line=K); p.slab(28, 41, 18, 5, GD); p.box(31, 43, 12, 1, K); return p


def bench():
    """Waiting to be called in. The one in the middle has been waiting longest."""
    p = Draw(46, 34)
    p.slab(1, 14, 44, 5, M); p.box(3, 19, 2, 6, D); p.box(41, 19, 2, 6, D)
    for x, col, dk, dy in ((8, PM, PD, 0), (20, D, X, 3), (32, L, M, 1)):
        p.shape([(x - 3, 25), (x - 3, 12 + dy), (x, 10 + dy), (x + 6, 10 + dy), (x + 9, 12 + dy), (x + 9, 25)], col, line=K); p.path([(x + 7, 13 + dy), (x + 7, 24)], dk); skull(p, x - 1, 3 + dy)
        p.box(x - 1, 28, 2, 4, B); p.box(x + 5, 28, 2, 4, B); p.box(x - 2, 31, 3, 2, K); p.box(x + 4, 31, 3, 2, K)
    p.box(18, 4, 9, 1, G); p.box(20, 1, 5, 3, G); p.path([(24, 9), (26, 14)], W); p.slab(1, 24, 44, 5, L); p.box(2, 27, 42, 1, M); p.box(3, 28, 2, 6, D); p.box(41, 28, 2, 6, D); return p


def pagehill():
    """Every copy of page one there's ever been, in one heap taller than you are."""
    p = Draw(62, 46)
    p.shape([(1, 44), (3, 37), (8, 34), (10, 26), (17, 22), (20, 13), (27, 9), (31, 3), (38, 7), (42, 15), (48, 19), (50, 28), (56, 33), (60, 44)], L, line=K)
    p.fill([(38, 8), (42, 15), (48, 19), (50, 28), (56, 33), (59, 43), (40, 43), (43, 32), (37, 24), (39, 15)], M); p.fill([(4, 43), (58, 43), (57, 39), (40, 41), (22, 39), (5, 41)], D)
    # the sheets that lie on top of it, each its own way
    for a, b, w, h, t, col in ((25, 6, 11, 7, 3, B), (15, 17, 12, 7, -3, W), (31, 17, 12, 7, 2, B), (7, 29, 13, 7, 3, B), (23, 27, 13, 8, -3, W), (41, 27, 12, 7, 3, BS), (14, 36, 13, 7, -2, W), (33, 36, 13, 7, 2, B), (48, 36, 10, 6, -2, BS)):
        p.shape([(a, b + max(t, 0)), (a + w, b + max(-t, 0)), (a + w, b + h - max(t, 0)), (a, b + h - max(-t, 0))], col, line=K)
        p.path([(a + 2, b + 2 + max(t, 0) // 2 + 1), (a + w - 3, b + 2 + max(-t, 0) // 2)], M)
        if w > 11: p.dots(D, (a + 4, b + h // 2 + 1), (a + 7, b + h // 2 + 1))
    # and somebody who was under it
    p.box(44, 18, 2, 4, B); p.box(43, 12, 5, 6, K); p.box(44, 13, 3, 4, B); p.dots(B, (43, 11), (45, 10), (47, 11)); p.dots(K, (45, 12)); return p


def basin():
    """The fountain's foot: a lip of old piano keys, curved round the light."""
    p = Draw(100, 22)
    p.shape([(1, 5), (6, 11), (18, 16), (36, 19), (63, 19), (81, 16), (93, 11), (98, 5), (90, 3), (80, 7), (62, 11), (37, 11), (19, 7), (9, 3)], B, line=K)
    for i in range(1, 16):
        x = 5 + i * 5.7; y = lambda e: e - ((x - 49.5) / 49.5) ** 2 * 13
        p.path([(x, y(12)), (x + (x - 50) * -.03, y(19))], BS if i % 2 else K)
        if i % 7 not in (2, 6): p.path([(x + 2, y(12)), (x + 2, y(15))], K); p.path([(x + 3, y(12)), (x + 3, y(15))], K)
    return p


def ribarch(right):
    """Ribs as tall as a house, leaning in to the light."""
    from PIL import ImageOps
    p = Draw(60, 118)
    for x, top, reach, col, dk in ((26, 34, 24, D, X), (14, 18, 34, M, D), (3, 2, 46, L, M)):
        def bend(*q): return [tuple(round(sum(c * v[k] for c, v in zip(((1 - t) ** 3, 3 * t * (1 - t) ** 2, 3 * t * t * (1 - t), t ** 3), q))) for k in (0, 1)) for t in (i / 14 for i in range(15))]
        out = bend((x, 116), (x - 4, top + 50), (x + 1, top + 8), (x + reach, top)); ins = bend((x + 8, 116), (x + 4, top + 56), (x + 13, top + 20), (x + reach + 1, top + 4))
        p.shape(out + ins[::-1], col, line=K); p.path([(a - 2, b) for a, b in ins[:-4]], dk); p.path([(a + 2, b) for a, b in out[1:9]], W if col == L else L if col == M else M)
    if right: p.p.im = ImageOps.mirror(p.p.im)
    return p


# ---- the two ends: a curtain call and a wake
def vigil(n):
    """What the box goes by. Three kinds of stand; out, low, or up."""
    kind, how = divmod(n, 3); p = Draw(22, 40)
    top = (15, 18, 16)[kind]
    if kind == 0:      # a bone on a foot
        p.box(9, top + 6, 4, 13, K); p.box(10, top + 6, 2, 13, B); p.box(12, top + 7, 1, 11, BS); p.shape([(5, 38), (7, 35), (14, 35), (16, 38)], M, line=K); p.path([(7, 36), (13, 36)], L)
    elif kind == 1:    # a skull with one on its head
        skull(p, 5, 26); p.shape([(4, 38), (6, 36), (15, 36), (17, 38)], PM, line=K); p.path([(6, 37), (14, 37)], P)
    else:              # three legs, bent
        for a in ((11, 24), (4, 37)), ((11, 24), (17, 37)), ((11, 24), (11, 38)): p.path(a, K); p.path([(x - 1, y) for x, y in a], GD)
        p.shape([(8, 22), (14, 22), (13, 26), (9, 26)], G, line=K)
    p.shape([(5, top + 5), (16, top + 5), (14, top + 8), (7, top + 8)], M, line=K); p.path([(6, top + 5), (15, top + 5)], L)
    p.shape([(8, top), (13, top - 1), (13, top + 5), (8, top + 5)], B, line=K); p.box(12, top, 2, 5, BS); p.box(8, top + 3, 1, 3, B); p.box(10, top - 3, 1, 3, K)
    if how == 0: p.dots(M, (10, top - 4)); return p
    if how == 1:
        p.shape([(9, top - 2), (9, top - 4), (10, top - 5), (12, top - 4), (12, top - 2)], G, line=None); p.box(10, top - 3, 1, 2, '#fff3d0'); return p
    y = top - 2
    p.shape([(8, y), (6, y - 4), (7, y - 8), (9, y - 6), (11, y - 12), (13, y - 7), (15, y - 5), (14, y - 1), (12, y)], RM, line=None)
    p.fill([(9, y), (8, y - 4), (9, y - 5), (11, y - 9), (13, y - 4), (12, y)], G); p.fill([(10, y), (10, y - 3), (11, y - 5), (12, y - 2), (11, y)], '#fff3d0'); return p


def emptyseat():
    """Tipped a little, as if somebody had just got up."""
    p = Draw(22, 28)
    p.shape([(5, 15), (3, 3), (6, 1), (13, 1), (15, 4), (15, 15)], PM, line=K); p.shape([(6, 13), (5, 5), (7, 3), (12, 3), (13, 5), (13, 13)], D, line=None); p.path([(6, 11), (6, 5), (8, 4)], M)
    p.shape([(4, 15), (16, 15), (18, 19), (3, 19)], P, line=K); p.path([(5, 16), (15, 16)], W)
    for x, y in ((4, 26), (16, 26), (8, 24), (13, 24)): p.box(x, 20, 2, y - 19, K); p.box(x, 20, 1, y - 20, GD)
    p.shape([(6, 17), (11, 14), (13, 16), (8, 19)], B, line=K); p.dots(M, (9, 17), (10, 16)); return p


def coffin2():
    """The box with its lid leaning on it, and room in the velvet."""
    p = Draw(46, 32)
    p.shape([(30, 6), (43, 1), (45, 4), (44, 27), (38, 29)], PM, line=K); p.path([(32, 7), (42, 3)], P); p.box(38, 10, 2, 9, G); p.box(36, 12, 6, 2, G)
    p.shape([(1, 30), (0, 17), (39, 17), (40, 30)], M, line=K); p.box(2, 18, 37, 1, L); p.path([(3, 28), (38, 28)], X)
    for x in (7, 19, 31): p.box(x, 22, 3, 2, G); p.box(x, 24, 3, 1, GD)
    p.shape([(2, 17), (5, 9), (35, 9), (38, 17)], RM, line=K); p.shape([(6, 16), (8, 11), (32, 11), (34, 16)], RD, line=None); p.path([(6, 10), (34, 10)], R)
    for x in (10, 16, 24, 30): p.dots(R, (x, 13)); p.path([(x, 14), (x - 1, 16)], K)
    return p


def ticker(n):
    """What's in it, sitting up, and which way its arm is."""
    p = Draw(24, 26); x = (4, 11, 18)[n]
    p.path([(11, 19), (x, 2 if n == 1 else 5)], K); p.path([(12, 19), (x + 1, 2 if n == 1 else 5)], B); p.path([(13, 19), (x + 2, 2 if n == 1 else 5)], K)
    p.shape([(5, 24), (9, 10), (14, 10), (18, 24)], '#bb6f4c', line=K); p.fill([(15, 12), (18, 24), (15, 24)], '#8c4a40'); p.path([(9, 11), (6, 22)], '#e39b63'); p.shape([(9, 21), (10, 13), (13, 13), (14, 21)], '#1c1430', line=None)
    for y in (14, 17, 20): p.box(11, y, 2, 1, G)
    mx, my = ((x + 12) // 2, 9) if n != 1 else (12, 7)
    p.shape([(mx - 2, my - 2), (mx + 2, my - 2), (mx + 2, my + 2), (mx - 2, my + 2)], '#8793b6', line=K); p.dots('#fffbec', (mx - 1, my - 1)); return p


def swag():
    """The bottom of the curtain, gone up."""
    p = Draw(150, 34)
    p.box(0, 0, 150, 5, RD); p.box(0, 4, 150, 1, K)
    for i in range(5):
        x = 1 + i * 30; deep = (24, 27, 22, 26, 23)[i]
        p.shape([(x, 4), (x + 28, 4), (x + 25, deep - 6), (x + 19, deep), (x + 9, deep), (x + 3, deep - 6)], RM, line=K)
        for k in range(3): p.path([(x + 4 + k * 3, 5), (x + 7 + k * 3, deep - 9 + k * 3), (x + 15, deep - 2)], (R, RD, RD)[k])
        p.path([(x + 4, deep - 5), (x + 10, deep - 1), (x + 18, deep - 1), (x + 24, deep - 5)], G)
        for k in range(5): p.box(x + 8 + k * 3, deep, 1, 3 - k % 2, GD)
    for x in (31, 61, 91, 121): p.box(x - 1, 5, 2, 20 + x % 5, G); p.shape([(x - 3, 24 + x % 5), (x + 2, 24 + x % 5), (x + 3, 30), (x - 4, 30)], G, line=K); p.box(x - 1, 27, 1, 3, GD)
    return p


def roses():
    """Thrown, and one shoe."""
    p = Draw(74, 26); stem = '#3a7a6a'
    for x, y, tx, ty, a, b in ((8, 14, 20, 20, R, RD), (24, 8, 33, 16, W, L), (36, 19, 26, 23, R, RD), (52, 9, 44, 17, B, BS), (66, 17, 55, 21, R, RD), (45, 22, 58, 23, RM, RD)):
        p.path([(x, y), (tx, ty)], K); p.path([(x, y + 1), (tx, ty + 1)], stem); p.dots(stem, ((x + tx) // 2, (y + ty) // 2 - 1))
        p.shape([(x - 3, y - 1), (x - 1, y - 3), (x + 2, y - 3), (x + 4, y), (x + 2, y + 3), (x - 2, y + 3)], a, line=K); p.path([(x - 1, y), (x + 1, y - 1), (x + 2, y + 1), (x, y + 2)], b); p.dots(b, (x, y))
    p.shape([(12, 6), (15, 4), (17, 8), (21, 9), (22, 11), (12, 11)], X, line=K); p.path([(13, 7), (16, 9)], M); return p


def bunting():
    """Black, for the funeral, with whatever else they could find."""
    p = Draw(180, 28); y = lambda x: 3 + 12 * (1 - ((x % 90 - 45) / 45) ** 2)
    for x in range(180): p.dots(L, (x, y(x)))
    for i, x in enumerate(range(5, 172, 14)):
        t = int(y(x + 4)); a, b = ((X, K), (R, RD), (X, K), (P, PD), (B, BS), (X, K), (G, GD))[i % 7]
        p.shape([(x, t + 1), (x + 8, t + 1), (x + 4, t + 11 - i % 3)], a, line=K); p.path([(x + 7, t + 2), (x + 4, t + 9 - i % 3)], b)
        if a == B: p.dots(K, (x + 3, t + 3), (x + 5, t + 3))
    return p


def buffet():
    """A cloth to the floor, and on it more than anybody down here can keep in."""
    p = Draw(72, 44)
    p.shape([(3, 22), (68, 22), (70, 42), (66, 40), (60, 42), (52, 40), (44, 42), (35, 40), (27, 42), (18, 40), (10, 42), (5, 40), (1, 42)], L, line=K)
    for x in (12, 27, 41, 56): p.path([(x, 25), (x - 2, 39)], M); p.path([(x + 1, 25), (x, 39)], W)
    p.shape([(1, 19), (4, 16), (67, 16), (70, 19), (68, 23), (3, 23)], W, line=K); p.path([(4, 22), (67, 22)], L)
    # coffins, the kind with a filling
    p.shape([(3, 18), (24, 18), (21, 21), (6, 21)], G, line=K); p.path([(5, 18), (22, 18)], '#fff3d0')
    for x, h in ((5, 13), (12, 13), (18, 13), (9, 8), (15, 8)):
        p.shape([(x, h), (x + 1, h - 2), (x + 4, h - 2), (x + 5, h), (x + 4, h + 4), (x + 1, h + 4)], B, line=K); p.path([(x + 1, h + 1), (x + 4, h + 1)], RM); p.dots(BS, (x + 4, h + 3))
    # a jelly with somebody's teeth in it
    p.shape([(28, 19), (43, 19), (41, 21), (30, 21)], M, line=K); p.shape([(30, 18), (31, 9), (33, 7), (38, 7), (40, 9), (41, 18)], '#3a7a6a', line=K); p.path([(32, 16), (33, 9), (35, 8)], '#8adcc0'); p.box(33, 12, 5, 1, W); p.box(33, 14, 5, 1, W); p.dots('#24564f', (39, 11), (40, 15), (39, 16))
    # a bowl with a ladle, and glasses
    p.shape([(46, 11), (62, 11), (60, 17), (56, 19), (52, 19), (48, 17)], PM, line=K); p.box(47, 11, 15, 2, RM); p.path([(48, 14), (51, 17)], P); p.path([(58, 11), (63, 3)], K); p.path([(57, 11), (62, 3)], G); p.oval(50, 9, 4, 3, G)
    p.box(65, 12, 3, 4, W); p.box(66, 16, 1, 3, L); p.box(64, 19, 5, 1, L); p.box(65, 13, 3, 2, R); return p


def cake():
    """Three floors and a very small tombstone."""
    p = Draw(30, 46)
    p.box(12, 34, 5, 7, K); p.box(13, 34, 2, 7, L); p.shape([(5, 44), (8, 41), (20, 41), (23, 44)], M, line=K); p.shape([(1, 33), (28, 33), (25, 36), (4, 36)], G, line=K); p.path([(3, 33), (26, 33)], '#fff3d0')
    for x0, x1, y, c1, c2 in ((3, 25, 24, B, BS), (6, 22, 16, R, RD), (9, 19, 9, B, BS)):
        p.slab(x0, y, x1 - x0 + 1, 10, c1); p.box(x1 - 3, y + 1, 3, 8, c2)
        for i, x in enumerate(range(x0 + 1, x1 - 1, 3)): p.box(x, y + 1, 3, 2 + i % 2, W)
    # one piece gone, down there
    p.shape([(5, 27), (11, 26), (11, 33), (5, 33)], RD, line=K); p.path([(6, 30), (10, 30)], W)
    p.shape([(11, 9), (11, 3), (13, 1), (16, 1), (18, 3), (18, 9)], L, line=K); p.path([(12, 8), (12, 4)], W); p.box(14, 3, 1, 5, D); p.box(13, 4, 3, 1, D)
    for x, y in ((5, 21), (22, 13), (24, 21)): p.box(x, y, 1, 3, R); p.dots(G, (x, y - 1))
    return p


PIECES = dict(Column0=lambda: column(0), Column1=lambda: column(1), Ropes=ropes, Podium=podium, PageHill=pagehill, Basin=basin, RibArch0=lambda: ribarch(False), RibArch1=lambda: ribarch(True), Cloakroom=cloakroom, Settee=settee, Chandelier=chandelier, Poster0=poster, Poster1=poster1, Far0=far, Far1=far_pipes, Far2=far_boxes, Rug=rug, Bar=bar, BarBack=barback, Crate=crate, Desk=desk, DrapeLeft=lambda: drape(0), DrapeRight=lambda: drape(1),
              Footlights=footlights, Ladder=ladder, Moon=moon, Note=note, Organ=organ, Pages=pages, Sandbag=sandbag, Screen=screen, Sign=sign, Vanity=vanity,
              Coffin=coffin, LostShelf=lostshelf, Suitcases=suitcases, Spotlight=spotlight, Metronome=metronome, Table=table, Mops=mops, BigFork=bigfork, Banner=banner, Washing=washing, GreatPortrait=greatportrait, Bench=bench, Bearers=bearers, Case=lambda: side(case(0), case(1)), Lamp=lambda: side(lamp(0), lamp(1)), Ribs=lambda: side(ribs(0), ribs(1)), MiniPipes=lambda: side(*map(minipipe, range(3))), Singers=lambda: side(*map(singer, range(18))),
              Vigil=lambda: side(*map(vigil, range(9))), EmptySeat=emptyseat, Coffin2=coffin2, Ticker=lambda: side(*map(ticker, range(3))), Swag=swag, Roses=roses, Bunting=bunting, Buffet=buffet, Cake=cake)
for n in range(3):
    PIECES.update({f'Wreath{n}': lambda n=n: wreath(n), f'BigPipe{n}': lambda n=n: side(bigpipe(n, 0), bigpipe(n, 1)), f'Closet{n}': lambda n=n: closet(n)})
for name, fn, many in (('Alcove', alcove, 9), ('Portrait', portrait, 9), ('Rail', rail, 5), ('Flowers', flowers, 5), ('Stool', stool, 2), ('Candles', candles, 2), ('Pipe', pipe, 3), ('BoxChair', boxchair, 2), ('Lectern', lectern, 3)):
    for n in range(many): PIECES[f'{name}{n}'] = lambda n=n, fn=fn: fn(n)
for n in range(len(ROWS)): PIECES[f'Row{n}'] = lambda n=n: seats(n)
for n in range(2): PIECES[f'Shelves{n}'] = lambda n=n: shelves(n)


def make():
    art = {}
    for n, f in DOORS.items():
        a, b = f(False).p, f(True).p; two = Pix(a.w * 2, a.h); two.paste(a); two.paste(b, a.w); art[n] = two
    for n, f in PIECES.items(): art[n] = f().p
    return art


if __name__ == '__main__':
    art = make()
    for hue, by in HUES.items():
        for n, p in art.items(): turned(p.im, by).resize((p.w * 3, p.h * 3), 0).save(f'{OUT}/{hue}/{n}.png')
    # (He's drawn like the people, four under each other, and in one colour)
    four = Image.new('RGBA', (28, 120)); [four.paste(barman(f).p.im, (0, f * 30)) for f in range(4)]; four.resize((84, 360), 0).save(f'{OUT}/Blue/Barman.png'); art['Barman'] = barman(0).p
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (240, 330), c('#4d4a70')); x = y = 3; tall = 0
        for n in (sys.argv[2].split(',') if len(sys.argv) > 2 else [n for n in art if not n.startswith('Far')]):
            im = art[n].im
            if x + im.width > 238: x, y, tall = 3, y + tall + 4, 0
            out.alpha_composite(im, (x, y)); x += im.width + 4; tall = max(tall, im.height)
        out.resize((1440, 1980), 0).save(sys.argv[1])
