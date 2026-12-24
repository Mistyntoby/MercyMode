"""
More of what stands in The Empty House: a big piece shows up once in a whole map, so there have to be a lot of them. Drawn like
the ones in house_things.py (which makes the files of these too): two tones, one hard shadow, one odd thing on each.
"""
import math, random
from small import *


# ---------------------------------------------------------------- the kitchen

def sink():
    """Sunday's plates, up to the tap."""
    p = Draw(38, 44)
    p.limb([(19, 24), (19, 8), (24, 5), (28, 8), (28, 12)], 3, 3, (L, M)); p.slab(15, 10, 4, 3, W); p.dots(W, (28, 15)); p.dots(L, (28, 17))
    for i, (x, w) in enumerate(((3, 12), (4, 11), (2, 12), (4, 10), (3, 11))):
        p.slab(x, 21 - i * 3, w, 4, W if i % 2 else L)
    p.shape([(6, 9), (12, 9), (11, 6), (7, 6)], R, line=RD)
    p.shape([(1, 23), (36, 23), (35, 31), (31, 34), (6, 34), (2, 31)], W, top=X); p.box(3, 28, 31, 2, L); p.box(6, 32, 25, 2, M); p.box(4, 24, 30, 1, X)
    p.slab(7, 34, 24, 9, M); p.box(8, 35, 11, 7, R); p.box(20, 35, 10, 7, R); p.path([(12, 35), (11, 41)], RD); p.path([(24, 35), (25, 41)], RD); p.box(19, 35, 1, 7, K)
    p.shape([(29, 20), (30, 17), (33, 17), (34, 23), (29, 23)], M); p.box(30, 14, 3, 3, L)
    return p


def toaster():
    """As big as an oven, and proud of it."""
    p = Draw(36, 42)
    for x, y in ((8, 2), (19, 5)):
        p.shape([(x, 16), (x, y + 4), (x - 1, y + 2), (x + 1, y), (x + 8, y), (x + 10, y + 2), (x + 9, y + 4), (x + 9, 16)], G, line=GD); p.box(x + 2, y + 3, 5, 7, '#fff0d8')
    p.shape([(2, 29), (2, 18), (5, 13), (10, 11), (26, 11), (31, 13), (33, 18), (33, 29)], L, top=X); p.fill([(27, 12), (31, 14), (33, 18), (33, 29), (27, 29)], M); p.path([(4, 25), (4, 19), (7, 14)], W); p.box(8, 13, 20, 2, K)
    p.box(9, 19, 13, 5, M); p.path([(10, 23), (14, 19)], W); p.path([(13, 23), (17, 19)], W); p.slab(29, 18, 6, 4, R)
    p.slab(0, 28, 36, 4, M); p.slab(3, 31, 5, 10, D); p.slab(27, 31, 5, 10, D); p.box(9, 36, 18, 2, X); p.dots(G, (13, 33), (20, 34), (16, 33))
    return p


def icebox():
    """It hums. It's nearly a tune."""
    p = Draw(28, 48)
    p.shape([(2, 45), (2, 9), (5, 4), (10, 2), (18, 2), (23, 4), (25, 9), (25, 45)], L, top=X); p.fill([(21, 4), (23, 5), (25, 9), (25, 45), (21, 45)], M); p.path([(4, 40), (4, 10), (7, 5)], W)
    p.box(3, 18, 22, 1, K); p.box(3, 19, 22, 1, M); p.slab(18, 11, 4, 6, D); p.slab(18, 21, 4, 9, D)
    p.box(8, 23, 7, 8, W); p.dots(X, (10, 25), (12, 25)); p.box(10, 28, 3, 1, X); p.dots(R, (11, 22)); p.box(7, 9, 5, 3, R); p.dots(RD, (12, 11), (7, 11)); p.path([(6, 35), (9, 34), (13, 35)], M)
    p.box(5, 45, 4, 2, K); p.box(19, 45, 4, 2, K); p.fill([(8, 45), (18, 45), (16, 47), (10, 47)], '#cbbcf0')
    return p


def teacart():
    """The pot's asleep under its cosy."""
    p = Draw(40, 38)
    p.limb([(35, 12), (38, 9), (39, 5)], 2, 2, (L, M))
    p.box(5, 14, 2, 18, M); p.box(31, 14, 2, 18, M); p.slab(2, 12, 34, 4, L); p.slab(3, 25, 32, 4, L)
    p.shape([(8, 12), (8, 6), (11, 2), (16, 1), (20, 4), (21, 12)], R, top=RD); p.path([(12, 2), (11, 11)], RD); p.path([(17, 2), (17, 11)], RD); p.limb([(21, 9), (24, 8), (25, 5)], 3, 2, (M, D)); p.dots(W, (14, 0), (15, 0)); p.dots(K, (12, 7), (13, 7), (16, 7), (17, 7))
    p.shape([(27, 12), (26, 8), (32, 8), (31, 12)], W, line=X); p.shape([(8, 25), (9, 21), (17, 21), (18, 25)], W, line=X); p.fill([(10, 20), (13, 17), (16, 20)], R); p.shape([(22, 25), (22, 18), (29, 18), (29, 25)], M, line=X); p.box(23, 20, 6, 1, L)
    for x in (4, 28):
        p.oval(x, 29, 8, 8, D); p.oval(x + 2, 31, 4, 4, L, line=None)
    return p


# ---------------------------------------------------------------- the larder

def crates():
    """Somebody in there is looking out."""
    p = Draw(34, 44)
    for x, y, w, h in ((1, 25, 31, 18), (5, 9, 23, 17)):
        p.slab(x, y, w, h, M)
        for j in range(y + 2, y + h - 2, 5):
            p.box(x + 2, j, w - 4, 1, L); p.box(x + 2, j + 3, w - 4, 1, D)
        p.box(x + 1, y + 1, 3, h - 2, L); p.box(x + w - 4, y + 1, 3, h - 2, D)
    p.box(11, 33, 10, 3, K); p.dots(W, (13, 34), (17, 34))
    p.shape([(9, 9), (11, 4), (15, 2), (15, 9)], R, line=RD); p.shape([(15, 9), (16, 1), (20, 3), (22, 9)], RD, line=K); p.dots(W, (17, 4)); p.path([(22, 8), (26, 4), (27, 7)], L)
    return p


def preserves():
    """Jars. One of them's kept a spring."""
    p = Draw(36, 40)
    p.slab(1, 2, 34, 36, D); p.box(4, 4, 28, 31, K); p.slab(0, 0, 36, 4, L)
    for y in (14, 25, 35):
        p.box(4, y, 28, 2, L)
    q = random.Random(4)
    for y in (14, 25, 35):
        x = 5
        while x < 29:
            h, col = q.choice((5, 6, 7)), q.choice((R, M, G, RD, M))
            if y != 25 or not 12 < x < 24:
                p.oval(x, y - h, 6, h, col, line=None); p.box(x, y - 3, 6, 3, col); p.box(x + 1, y - h - 1, 4, 2, L); p.box(x + 1, y - h + 2, 1, 2, W)
            x += 7 + q.randrange(2)
    p.shape([(15, 24), (15, 18), (21, 18), (21, 24)], D, line=L); p.path([(17, 23), (20, 22), (17, 20), (20, 19)], W); p.box(15, 16, 7, 1, W); p.slab(0, 36, 36, 4, M)
    return p


def sacks():
    """Flour, flour and not flour."""
    p = Draw(40, 30)
    p.shape([(12, 14), (13, 7), (16, 5), (15, 1), (24, 1), (23, 5), (27, 8), (28, 16)], L, top=X); p.path([(16, 5), (23, 5)], RD); p.fill([(24, 7), (27, 9), (28, 16), (23, 16)], M)
    p.shape([(2, 28), (1, 19), (5, 14), (4, 10), (12, 10), (12, 14), (17, 18), (18, 28)], W, top=X); p.path([(5, 14), (11, 14)], R); p.fill([(13, 15), (17, 19), (18, 28), (13, 28)], L); p.box(6, 20, 6, 1, M); p.box(7, 22, 4, 1, M)
    p.shape([(18, 28), (18, 19), (23, 15), (22, 11), (31, 12), (30, 16), (36, 20), (37, 28)], M, top=X); p.path([(23, 15), (30, 15)], RD); p.fill([(32, 17), (36, 21), (37, 28), (32, 28)], D); p.dots(W, (24, 21), (29, 21)); p.dots(K, (25, 21), (30, 21))
    p.dots(W, (14, 29), (17, 29), (20, 28), (21, 29))
    return p


def cheese():
    """A wheel of it, on its own little table. It's been lived in."""
    p = Draw(36, 34)
    p.slab(5, 22, 5, 11, D); p.slab(26, 22, 5, 11, D); p.slab(1, 19, 34, 5, L); p.box(2, 22, 32, 1, M)
    p.shape([(4, 18), (4, 9), (9, 5), (17, 3), (25, 5), (31, 9), (31, 18)], G, line=GD); p.oval(4, 3, 27, 11, '#fff0d8', line=None); p.fill([(17, 8), (31, 8), (31, 18), (22, 18)], G); p.path([(17, 8), (22, 18)], GD); p.path([(17, 8), (31, 8)], GD)
    p.oval(24, 11, 4, 4, GD, line=None); p.oval(8, 14, 4, 3, GD, line=None); p.oval(11, 6, 4, 2, G, line=None)
    p.shape([(14, 18), (14, 14), (18, 14), (18, 18)], K, line=GD); p.path([(6, 1), (6, 8)], R); p.box(7, 1, 4, 3, R)
    return p


def hams():
    """A rail, and what's hanging on it: two hams and a boot."""
    p = Draw(38, 44)
    p.box(3, 4, 2, 37, M); p.box(33, 4, 2, 37, D); p.slab(0, 40, 9, 4, M); p.slab(29, 40, 9, 4, M); p.slab(1, 2, 36, 4, L)
    for x, top in ((11, 6), (19, 6), (27, 6)):
        p.path([(x, top), (x, 12)], W)
    p.shape([(9, 12), (13, 12), (14, 18), (17, 23), (15, 30), (10, 31), (6, 26), (8, 18)], R); p.fill([(12, 13), (14, 19), (17, 23), (15, 30), (11, 31), (13, 23)], RD); p.box(9, 11, 4, 2, W)
    p.shape([(18, 12), (21, 12), (21, 17), (24, 21), (22, 26), (18, 26), (16, 22), (18, 17)], R); p.fill([(20, 14), (24, 21), (22, 26), (20, 26)], RD); p.box(18, 11, 4, 2, W)
    p.shape([(26, 12), (31, 12), (31, 22), (32, 25), (31, 28), (22, 28), (22, 25), (26, 22)], D); p.box(27, 13, 1, 9, M); p.box(22, 27, 10, 1, X)
    return p


# ---------------------------------------------------------------- the shop

def till():
    """It has rung up NOTHING, and it's very pleased."""
    p = Draw(38, 40)
    p.slab(0, 25, 38, 14, M); p.box(1, 26, 36, 2, L); p.box(4, 30, 12, 7, D); p.box(21, 30, 12, 7, D)
    p.shape([(7, 25), (8, 18), (12, 13), (27, 13), (31, 18), (32, 25)], L, top=X); p.fill([(25, 13), (27, 13), (31, 18), (32, 25), (27, 25)], M)
    p.slab(11, 3, 17, 10, D); p.box(13, 5, 13, 6, K); p.art(14, 6, ['x..x.xxx', 'xx.x.x.x', 'x.xx.x.x', 'x..x.xxx'], {'x': G})
    for y, a in ((16, 13), (19, 12), (22, 11)):
        for x in range(a, a + 15, 4):
            p.box(x, y, 2, 2, W if (x + y) % 3 else R)
    p.limb([(33, 20), (36, 15), (35, 11)], 2, 2, (M, D)); p.oval(33, 8, 4, 4, R)
    return p


def scales():
    """A feather's winning."""
    p = Draw(36, 42)
    p.shape([(9, 40), (11, 35), (25, 35), (27, 40)], M); p.box(12, 36, 11, 1, L); p.box(17, 9, 2, 26, L); p.box(18, 9, 1, 26, M); p.oval(15, 4, 6, 6, G, line=GD)
    p.limb([(4, 15), (18, 11), (32, 7)], 2, 2, (L, M)); p.path([(4, 16), (1, 25)], M); p.path([(4, 16), (9, 25)], M); p.path([(31, 9), (27, 17)], M); p.path([(31, 9), (35, 17)], M)
    p.shape([(1, 25), (10, 25), (8, 28), (3, 28)], L); p.shape([(26, 17), (35, 17), (33, 20), (28, 20)], L)
    p.path([(3, 23), (6, 20), (9, 19)], W); p.dots(W, (5, 22), (8, 21)); p.shape([(28, 16), (28, 12), (33, 12), (33, 16)], D); p.box(30, 10, 2, 2, D)
    return p


def gumballs():
    """One's an eye. It's a good one."""
    p = Draw(24, 46)
    p.shape([(5, 44), (7, 39), (16, 39), (18, 44)], M); p.box(10, 29, 4, 10, M); p.box(12, 29, 2, 10, D); p.slab(4, 20, 16, 11, R); p.box(5, 21, 3, 9, '#efe6ff'); p.slab(9, 23, 7, 5, D); p.dots(G, (12, 25), (13, 25)); p.box(17, 21, 2, 9, RD)
    p.oval(2, 3, 20, 18, D)
    q = random.Random(9)
    for y in range(9, 19, 3):
        for x in range(4, 19, 3):
            if ((x + 1.5 - 12) / 9) ** 2 + ((y + 1 - 12) / 8) ** 2 < .92:
                p.oval(x + (y // 3) % 2, y, 3, 3, q.choice((R, L, M, RD, W)), line=None)
    p.oval(12, 11, 5, 5, W, line=K); p.box(14, 13, 2, 2, K); p.path([(5, 9), (8, 6)], W); p.slab(7, 1, 10, 4, R)
    return p


def mannequin():
    """In last year's coat. It's still for sale. So is the arm."""
    p = Draw(28, 46)
    p.box(12, 34, 3, 8, D); p.shape([(5, 44), (8, 41), (19, 41), (22, 44)], M); p.oval(10, 1, 8, 10, W); p.fill([(15, 2), (17, 5), (17, 9), (14, 10)], L); p.box(12, 10, 4, 3, L)
    p.shape([(5, 17), (9, 13), (13, 15), (18, 13), (22, 16), (21, 24), (24, 35), (4, 36), (7, 25)], R); p.fill([(16, 14), (22, 16), (21, 24), (24, 35), (17, 36)], RD); p.path([(13, 15), (13, 35)], W); p.dots(G, (15, 19), (15, 24), (15, 29)); p.box(6, 24, 15, 2, K)
    p.limb([(6, 18), (3, 23), (4, 29)], 4, 3, (R, RD)); p.oval(2, 29, 4, 4, W); p.box(21, 17, 2, 3, W); p.box(23, 26, 4, 5, W); p.dots(X, (24, 28), (25, 28))
    return p


# ---------------------------------------------------------------- the watch

def bunk():
    """Two beds, one on top. The top one's never been slept in; there's a map of who snores."""
    p = Draw(42, 48)
    p.slab(1, 2, 5, 45, M); p.slab(36, 2, 5, 45, M); p.box(2, 3, 1, 42, L); p.box(37, 3, 1, 42, L)
    for y, col, dark in ((14, L, M), (32, R, RD)):
        p.slab(5, y + 5, 32, 5, D); p.shape([(6, y + 5), (6, y), (12, y - 1), (35, y), (35, y + 5)], col); p.fill([(6, y + 4), (35, y + 4), (35, y + 5), (6, y + 5)], dark); p.shape([(7, y), (8, y - 4), (14, y - 4), (15, y)], W)
        p.path([(20, y), (19, y + 4)], dark); p.path([(28, y), (28, y + 4)], dark)
    p.shape([(21, 31), (23, 27), (29, 26), (33, 31)], R, line=RD)
    for y in (21, 27, 33, 39):
        p.box(31, y, 5, 1, W)
    p.box(31, 20, 1, 25, L); p.box(6, 42, 30, 1, X)
    return p


def weapons():
    """Two pikes, a mop and a gap."""
    p = Draw(36, 48)
    for x, col, dark in ((7, M, D), (14, M, D), (28, L, M)):
        p.box(x, 8, 2, 34, col); p.box(x + 1, 8, 1, 34, dark)
    for x in (8, 15):
        p.shape([(x - 2, 9), (x, 1), (x + 2, 9), (x, 11)], W)
    p.fill([(16, 9), (20, 7), (20, 14), (16, 13)], L)
    p.shape([(24, 10), (25, 4), (28, 2), (32, 4), (34, 10), (31, 9), (29, 12), (27, 9)], W, line=X); p.path([(27, 5), (26, 9)], L); p.path([(30, 5), (31, 8)], L)
    p.slab(1, 19, 34, 4, L); p.slab(1, 38, 34, 9, M); p.box(3, 40, 30, 1, D); p.slab(1, 17, 4, 24, M); p.slab(31, 17, 4, 24, D); p.box(20, 21, 4, 3, X); p.box(20, 25, 5, 4, W); p.dots(X, (21, 26), (23, 27))
    return p


def desk():
    """The watch's book: NOTHING. NOTHING. NOTHING. SPOON."""
    p = Draw(44, 36)
    p.slab(2, 19, 13, 16, M); p.slab(29, 19, 13, 16, M)
    for x in (4, 31):
        p.box(x, 22, 9, 4, D); p.box(x, 28, 9, 4, D); p.dots(L, (x + 4, 24), (x + 4, 30))
    p.box(15, 21, 14, 9, K); p.slab(0, 15, 44, 5, L); p.box(1, 18, 42, 1, M)
    p.shape([(12, 15), (13, 11), (20, 10), (21, 12), (22, 10), (29, 11), (30, 15)], W, line=X); p.path([(21, 12), (21, 14)], X)
    for x in (15, 23):
        p.box(x, 12, 4, 1, M)
    p.box(24, 14, 3, 1, R)
    p.box(5, 7, 1, 8, M); p.slab(3, 13, 6, 3, D); p.shape([(5, 8), (3, 3), (12, 1), (13, 6)], R, line=RD); p.box(10, 7, 3, 2, G)
    p.shape([(35, 15), (35, 11), (39, 11), (39, 15)], D); p.path([(37, 10), (40, 3), (42, 2)], W); p.dots(L, (40, 5), (42, 3))
    return p


# ---------------------------------------------------------------- living rooms

def fireplace():
    """Two china dogs, not on speaking terms."""
    p = Draw(44, 44)
    p.slab(4, 14, 36, 28, M); p.slab(1, 10, 42, 5, L); p.box(2, 13, 40, 1, M)
    for y in (17, 22, 27, 32, 37):
        for x in range(6 + y % 2 * 3, 38, 8):
            p.box(x, y, 5, 1, L if x < 14 else D)
    p.shape([(11, 41), (11, 26), (15, 21), (21, 19), (27, 21), (31, 26), (31, 41)], K, line=X)
    p.fill([(14, 40), (15, 33), (18, 35), (21, 26), (24, 34), (27, 32), (28, 40)], GD); p.fill([(17, 40), (19, 36), (21, 31), (24, 37), (25, 40)], G); p.dots('#fff0d8', (21, 37), (21, 38), (22, 39)); p.box(13, 39, 17, 2, D)
    for x, f in ((6, 1), (31, -1)):
        p.shape([(x, 10), (x + 1, 5), (x + 6, 5), (x + 7, 10)], W, line=X); p.oval(x + 1, 0, 6, 6, W, line=X); p.dots(K, (x + (2 if f > 0 else 5) - f, 3)); p.box(x + (5 if f > 0 else 1), 2, 1, 3, RD)
    p.slab(19, 3, 6, 7, D); p.dots(G, (21, 5), (22, 6)); p.slab(0, 40, 44, 4, D)
    return p


def gramophone():
    """It only knows the one, and it's a waltz."""
    p = Draw(36, 48)
    p.limb([(18, 27), (24, 25), (23, 18), (17, 14)], 3, 5, (G, GD))
    p.shape([(20, 16), (16, 22), (7, 22), (1, 15), (2, 6), (9, 1), (16, 4), (21, 11)], G, line=GD); p.oval(3, 5, 13, 14, GD, line=None); p.oval(6, 8, 8, 9, X, line=None); p.path([(4, 6), (8, 3), (13, 3)], '#fff0d8')
    p.slab(5, 28, 27, 5, L); p.oval(8, 25, 18, 4, X); p.box(15, 26, 4, 1, R); p.slab(6, 32, 25, 12, M); p.box(8, 34, 21, 8, D)
    for x in range(10, 28, 4):
        p.box(x, 35, 1, 6, L)
    p.limb([(30, 36), (34, 36), (34, 39)], 2, 2, (L, M)); p.box(7, 44, 4, 3, K); p.box(26, 44, 4, 3, K)
    return p


def aquarium():
    """A small fish with a big house."""
    p = Draw(40, 38)
    p.slab(5, 24, 5, 13, D); p.slab(30, 24, 5, 13, D); p.path([(9, 33), (31, 33)], M); p.slab(1, 22, 38, 4, M); p.box(2, 23, 36, 1, L)
    p.slab(2, 3, 36, 20, D, top=X); p.box(3, 7, 34, 14, '#6f63b8'); p.box(3, 7, 34, 1, W); p.box(3, 19, 34, 3, L); p.box(4, 4, 1, 17, W)
    p.shape([(22, 19), (22, 13), (24, 11), (26, 13), (26, 15), (29, 15), (29, 12), (31, 9), (33, 12), (33, 19)], R, line=RD); p.box(25, 17, 3, 2, K); p.dots(K, (31, 13)); p.path([(8, 19), (7, 15), (9, 11)], M); p.path([(11, 19), (12, 14)], M)
    p.shape([(13, 12), (15, 10), (18, 10), (20, 12), (18, 14), (15, 14)], G, line=None); p.fill([(20, 12), (22, 10), (22, 14)], GD); p.dots(K, (15, 11)); p.dots(W, (12, 9), (11, 8)); p.slab(1, 1, 38, 3, L)
    return p


def umbrellas():
    """Five of them. It has never rained in here. They're ready."""
    p = Draw(24, 40)
    for pts, col, d in (([(6, 26), (4, 14), (2, 8)], M, D), ([(10, 26), (9, 12), (10, 5)], R, RD), ([(14, 26), (15, 14), (17, 7)], L, M), ([(18, 26), (20, 18), (22, 13)], RD, X)):
        p.limb(pts, 5, 2, (col, d))
    p.path([(2, 7), (1, 4), (3, 2), (5, 4)], G); p.path([(10, 4), (10, 1), (12, 0), (14, 2)], G); p.path([(17, 6), (18, 3), (20, 3), (21, 5)], W)
    p.shape([(3, 24), (20, 24), (18, 38), (5, 38)], M, top=X); p.fill([(15, 24), (20, 24), (18, 38), (14, 38)], D); p.box(4, 26, 15, 1, L); p.path([(6, 32), (9, 30), (12, 32), (15, 30)], W); p.path([(6, 28), (7, 36)], L)
    return p


def fern():
    """It leans toward whoever's talking."""
    p = Draw(34, 42)
    for pts in ([(16, 28), (13, 16), (4, 13), (1, 19)], [(17, 28), (16, 12), (10, 4), (4, 5)], [(17, 28), (19, 12), (24, 3), (30, 4)], [(18, 28), (22, 17), (29, 13), (32, 19)], [(17, 28), (17, 14), (18, 2)], [(16, 28), (11, 22), (5, 24)], [(18, 28), (24, 22), (29, 25)]):
        p.limb(pts, 3, 2, (M, D), line=X)
        for i, (x, y) in enumerate(curve(pts, 5)[4:]):
            p.dots(L if i % 2 else M, (x + 2, y + 1), (x - 1, y - 1), (x, y + 2))
    p.shape([(8, 29), (26, 29), (24, 33), (22, 40), (12, 40), (10, 33)], R, top=RD); p.fill([(20, 29), (26, 29), (24, 33), (22, 40), (18, 40)], RD); p.slab(6, 26, 22, 4, R); p.dots(W, (12, 33), (12, 34), (13, 36))
    return p


def suitcases():
    """Packed. They keep being unpacked again."""
    p = Draw(36, 40)
    p.slab(1, 27, 34, 12, M); p.box(2, 28, 32, 1, L); p.box(7, 28, 3, 10, D); p.box(26, 28, 3, 10, D); p.box(15, 31, 6, 5, W); p.box(16, 33, 4, 1, R)
    p.slab(5, 16, 26, 12, R); p.box(6, 17, 24, 1, W); p.box(25, 17, 5, 10, RD); p.box(10, 17, 2, 10, RD); p.oval(15, 19, 6, 6, G, line=GD)
    p.slab(9, 6, 19, 11, L); p.fill([(22, 7), (27, 7), (27, 15), (22, 15)], M); p.path([(14, 6), (14, 3), (21, 3), (21, 6)], D); p.dots(G, (12, 9), (23, 9)); p.fill([(10, 16), (13, 15), (15, 21), (11, 22)], W); p.box(16, 10, 4, 3, RD)
    return p


def screen():
    """Something's changing behind it. It's been a while."""
    p = Draw(46, 46)
    for i, (x, y) in enumerate(((1, 4), (15, 1), (29, 4))):
        p.shape([(x, y + 2), (x + 13, y + (0 if i != 1 else 2)), (x + 13, 43 - (i == 1) * 2), (x, 43)] if i != 1 else [(x, y + 3), (x + 13, y + 3), (x + 13, 42), (x, 42)], M if i != 1 else L)
        p.box(x + 2, y + 5, 10, 32, W if i != 2 else L); p.box(x + 2, y + 5, 10, 1, L)
    p.path([(3, 34), (6, 25), (5, 18), (9, 14), (17, 12), (21, 15), (28, 13), (34, 18), (39, 16)], M)
    for x, y in ((8, 14), (18, 11), (23, 15), (30, 13), (38, 17), (5, 22)):
        p.dots(R, (x, y), (x + 1, y), (x, y + 1)); p.dots(RD, (x + 1, y + 1))
    p.shape([(16, 4), (17, 1), (23, 0), (25, 3), (24, 12), (21, 9), (18, 13)], R, line=RD); p.path([(20, 3), (20, 9)], RD)
    p.shape([(33, 43), (34, 40), (39, 41), (42, 43)], D); p.box(2, 43, 3, 2, K); p.box(40, 43, 3, 2, K)
    return p


def horse():
    """A rocking horse. It has stopped, looking innocent."""
    p = Draw(40, 38)
    p.limb([(2, 31), (10, 35), (20, 36), (30, 35), (38, 30)], 3, 3, (R, RD))
    p.limb([(12, 23), (10, 33)], 4, 3, (M, D)); p.limb([(27, 23), (30, 33)], 4, 3, (M, D))
    p.shape([(8, 17), (13, 14), (24, 14), (27, 9), (26, 5), (30, 2), (32, 0), (33, 3), (38, 8), (36, 11), (32, 10), (31, 18), (28, 25), (11, 25), (7, 21)], L, top=X); p.fill([(10, 21), (29, 20), (28, 25), (11, 25)], M)
    p.limb([(9, 17), (4, 18), (3, 26)], 4, 2, (R, RD)); p.fill([(24, 13), (24, 6), (28, 2), (29, 6), (27, 14)], R); p.shape([(14, 13), (22, 13), (21, 19), (15, 19)], RD); p.dots(K, (32, 6), (32, 5)); p.path([(33, 10), (29, 15), (22, 14)], G)
    p.dots(W, (12, 17), (13, 20), (25, 20))
    return p


def armchair():
    """It's kept its hands to itself so far."""
    p = Draw(34, 38)
    p.shape([(5, 24), (4, 10), (7, 4), (12, 1), (21, 1), (26, 4), (29, 10), (28, 24)], M, top=X); p.fill([(8, 22), (8, 11), (11, 6), (15, 4), (20, 4), (23, 7), (25, 11), (25, 22)], D)
    for x, y in ((13, 8), (20, 8), (16, 13), (11, 15), (22, 15)):
        p.dots(L, (x, y)); p.dots(X, (x + 1, y + 1))
    p.shape([(8, 27), (9, 21), (24, 21), (25, 27)], R); p.box(9, 25, 16, 2, RD)
    p.shape([(1, 34), (0, 20), (3, 17), (8, 18), (9, 22), (8, 34)], M); p.oval(1, 17, 7, 6, L, line=None); p.shape([(25, 34), (25, 22), (26, 18), (31, 17), (33, 20), (32, 34)], M); p.oval(26, 17, 7, 6, L, line=None); p.slab(8, 27, 18, 8, D)
    p.shape([(23, 17), (32, 16), (33, 24), (30, 23), (27, 25), (24, 23)], W, line=X); p.box(3, 34, 3, 3, K); p.box(27, 34, 3, 3, K)
    return p


def bathtub():
    """Somebody's in there. No: it's only a duck."""
    p = Draw(46, 34)
    p.limb([(40, 16), (41, 6), (37, 3), (34, 6)], 2, 2, (G, GD))
    for x, y, s in ((8, 9, 6), (13, 6, 7), (19, 9, 6), (28, 10, 5), (24, 7, 5)):
        p.oval(x, y, s, s, W, line=X); p.dots(L, (x + s - 2, y + s - 2))
    p.shape([(20, 12), (20, 7), (23, 5), (25, 8), (28, 9), (28, 13)], G, line=GD); p.dots(K, (22, 7)); p.dots(R, (18, 8), (19, 8))
    p.shape([(3, 15), (42, 15), (40, 24), (35, 28), (10, 28), (5, 24)], L, top=X); p.fill([(6, 23), (40, 22), (35, 28), (10, 28)], M); p.slab(1, 12, 44, 5, W); p.box(3, 15, 40, 1, L)
    for x in (9, 33):
        p.shape([(x, 28), (x + 4, 28), (x + 5, 32), (x - 1, 32)], G, line=GD)
    return p


def birdcage():
    """Open. It likes it in there."""
    p = Draw(28, 50)
    p.box(13, 31, 2, 15, M); p.shape([(6, 48), (9, 45), (19, 45), (22, 48)], M); p.box(10, 45, 9, 1, L)
    p.shape([(3, 30), (3, 14), (6, 8), (11, 4), (17, 4), (22, 8), (25, 14), (25, 30)], X, line=L)
    for x in (7, 11, 16, 21):
        p.path([(x, 30), (x, 13), (14, 4)], M)
    p.slab(1, 29, 26, 4, L); p.path([(14, 3), (12, 1), (15, 0)], L); p.path([(8, 24), (20, 24)], G)
    p.shape([(11, 23), (10, 18), (12, 15), (16, 15), (18, 18), (18, 22), (22, 26), (16, 24)], R); p.fill([(15, 18), (18, 19), (18, 22), (15, 23)], RD); p.dots(K, (12, 18)); p.dots(G, (9, 19), (10, 19)); p.path([(25, 15), (27, 14), (27, 26), (25, 28)], L)
    return p


def telescope():
    """Pointed at the ceiling. There's somebody up there doing the same."""
    p = Draw(38, 44)
    for a, b in (((17, 24), (8, 42)), ((19, 24), (29, 42)), ((18, 24), (19, 40))):
        p.limb([a, b], 3, 2, (M, D))
    p.path([(11, 35), (27, 35)], L)
    p.limb([(8, 27), (17, 20)], 5, 5, (L, M)); p.limb([(15, 22), (27, 11)], 8, 8, (M, D)); p.limb([(26, 12), (33, 6)], 11, 11, (L, M)); p.oval(29, 2, 8, 9, X); p.path([(31, 4), (33, 3)], W); p.limb([(17, 19), (19, 22)], 9, 9, (G, GD), line=None); p.box(16, 23, 5, 4, G); p.dots(R, (6, 28), (5, 28))
    return p


def vase():
    """It was dropped once. It's better at being two things now."""
    p = Draw(22, 42)
    p.path([(11, 14), (9, 6), (5, 3)], M); p.path([(11, 14), (12, 3)], M); p.path([(12, 14), (16, 6), (19, 6)], M); p.oval(2, 0, 6, 5, R, line=RD); p.oval(10, 0, 5, 5, W, line=L); p.oval(16, 4, 5, 5, RD, line=K)
    p.shape([(7, 14), (15, 14), (14, 19), (19, 25), (19, 32), (15, 38), (16, 41), (6, 41), (7, 38), (3, 32), (3, 25), (8, 19)], L, top=X); p.fill([(13, 15), (14, 19), (19, 25), (19, 32), (15, 38), (12, 39), (15, 30)], M)
    p.path([(4, 26), (8, 28), (11, 25), (14, 29), (18, 27)], G); p.box(4, 32, 15, 2, RD); p.path([(6, 24), (5, 30)], W); p.box(6, 13, 10, 2, W)
    return p


def bust():
    """OUR FOUNDER, it says. It's a cat."""
    p = Draw(24, 46)
    p.shape([(4, 24), (19, 24), (17, 27), (17, 41), (20, 45), (3, 45), (6, 41), (6, 27)], M); p.box(7, 27, 2, 14, L); p.box(14, 27, 3, 15, D); p.box(4, 43, 15, 1, L); p.box(8, 32, 7, 4, G); p.box(9, 33, 5, 1, GD); p.slab(2, 22, 20, 4, L)
    p.shape([(5, 22), (6, 18), (9, 15), (15, 15), (18, 18), (19, 22)], W); p.shape([(5, 14), (4, 7), (5, 1), (9, 4), (14, 4), (18, 1), (19, 7), (18, 14), (14, 17), (9, 17)], W, top=X); p.fill([(15, 5), (18, 2), (19, 7), (18, 14), (14, 17)], L); p.fill([(15, 16), (18, 18), (19, 22), (15, 22)], L)
    p.box(7, 9, 3, 1, M); p.box(13, 9, 3, 1, M); p.dots(R, (11, 11), (12, 11)); p.path([(9, 14), (11, 13), (14, 14)], M); p.fill([(9, 17), (12, 19), (9, 21)], R); p.fill([(15, 17), (12, 19), (15, 21)], R)
    return p


def dummy():
    """For practice. It's had enough practice."""
    p = Draw(32, 46)
    p.box(15, 24, 3, 18, M); p.box(17, 24, 1, 18, D); p.slab(7, 40, 19, 5, M); p.slab(1, 17, 30, 4, M); p.fill([(1, 16), (5, 17), (4, 23), (0, 22)], G); p.fill([(27, 17), (31, 16), (31, 23), (28, 22)], G)
    p.shape([(9, 15), (22, 14), (24, 20), (22, 31), (10, 32), (8, 21)], L); p.fill([(18, 15), (22, 15), (24, 20), (22, 31), (17, 31)], M); p.path([(11, 19), (20, 28)], RD); p.path([(20, 19), (12, 28)], RD); p.path([(9, 25), (22, 24)], D)
    p.oval(10, 2, 12, 13, W); p.fill([(18, 3), (21, 6), (21, 11), (17, 14)], L); p.dots(K, (12, 7), (14, 9), (14, 7), (12, 9), (17, 7), (19, 9), (19, 7), (17, 9), (13, 8), (18, 8)); p.path([(13, 12), (18, 12)], RD); p.path([(8, 32), (7, 35)], G); p.path([(21, 31), (23, 34)], G); p.path([(13, 2), (12, 0)], G); p.path([(18, 2), (20, 0)], G)
    return p


def loom():
    """A scarf for somebody with no end."""
    p = Draw(40, 44)
    p.slab(2, 3, 5, 39, M); p.slab(33, 3, 5, 39, M); p.box(3, 4, 1, 36, L); p.slab(0, 1, 40, 5, L); p.slab(4, 24, 32, 4, L); p.slab(0, 39, 9, 5, D); p.slab(31, 39, 9, 5, D)
    for x in range(9, 32, 2):
        p.box(x, 6, 1, 18, W if x % 4 == 1 else M)
    for i, col in enumerate((R, RD, R, L, R)):
        p.box(9, 14 + i * 2, 23, 2, col)
    p.shape([(11, 28), (30, 28), (30, 36), (33, 39), (31, 43), (12, 43), (9, 40), (11, 36)], R, line=RD)
    for y in (31, 35, 39):
        p.box(11, y, 19, 1, RD if y != 35 else L)
    p.slab(17, 11, 9, 4, G, line=GD)
    return p


def anvil():
    """On a stump. There's a dent in it the shape of a hat."""
    p = Draw(36, 30)
    p.shape([(9, 28), (10, 18), (26, 18), (27, 28)], RD); p.box(11, 19, 2, 8, R); p.path([(19, 20), (18, 27)], K); p.path([(23, 19), (24, 26)], K)
    p.shape([(12, 18), (14, 14), (13, 12), (6, 11), (1, 8), (2, 6), (31, 6), (33, 8), (29, 11), (24, 12), (23, 14), (25, 18)], M, top=X); p.box(4, 7, 27, 1, W); p.box(8, 8, 22, 1, L); p.fill([(16, 6), (17, 8), (22, 8), (23, 6)], X); p.fill([(20, 12), (24, 12), (23, 14), (25, 18), (20, 18)], D)
    p.limb([(26, 5), (33, 1)], 2, 2, (G, GD)); p.shape([(23, 3), (26, 2), (28, 6), (25, 7)], D)
    return p


def furnace():
    """A mouth, more or less. It's had its tea."""
    p = Draw(36, 46)
    p.slab(12, 0, 11, 14, D); p.box(13, 1, 2, 12, M); p.slab(10, 0, 15, 4, M)
    p.shape([(2, 44), (1, 28), (5, 18), (11, 13), (24, 13), (30, 18), (34, 28), (33, 44)], M, top=X); p.fill([(25, 14), (30, 18), (34, 28), (33, 44), (27, 44), (28, 26)], D)
    for x, y in ((6, 24), (12, 17), (20, 16), (4, 33), (5, 40), (28, 21), (30, 32), (29, 39)):
        p.box(x, y, 4, 2, L if x < 20 else X)
    p.shape([(9, 41), (9, 31), (13, 26), (22, 26), (26, 31), (26, 41)], K, line=X); p.fill([(10, 40), (12, 34), (15, 37), (18, 30), (21, 37), (24, 35), (25, 40)], GD); p.fill([(14, 40), (17, 34), (21, 40)], G)
    for x in (12, 16, 20):
        p.box(x, 26, 2, 3, W)
    p.dots(W, (13, 22), (21, 22), (14, 22), (22, 22))
    return p


def harp():
    """It plays by itself, when it thinks it's by itself."""
    p = Draw(34, 48)
    for i in range(7):
        p.path([(10 + i * 3, 9 - i % 2 + i // 2), (12 + i * 2.6, 39 - i * 3)], W if i % 2 else L)
    p.limb([(7, 42), (6, 24), (7, 6)], 4, 5, (M, D)); p.oval(3, 1, 8, 7, G, line=GD); p.limb([(9, 5), (17, 9), (24, 4), (30, 8)], 4, 4, (M, D)); p.limb([(30, 9), (24, 27), (12, 42)], 4, 8, (R, RD)); p.slab(3, 41, 21, 6, M); p.box(4, 42, 18, 1, L); p.dots(G, (7, 14), (7, 24), (7, 33))
    return p


# ---------------------------------------------------------------- doors, for Mr. Knocks

def door_small():
    """A very small door in a very big frame."""
    p = Draw(28, 44)
    p.shape([(1, 43), (1, 6), (4, 2), (23, 2), (26, 6), (26, 43)], M, top=X); p.box(2, 7, 1, 35, L); p.box(5, 6, 18, 37, D)
    for y in range(9, 26, 5):
        p.box(6 + y % 2 * 2, y, 6, 1, M); p.box(15 + y % 2 * 2, y + 2, 5, 1, X)
    p.shape([(9, 43), (9, 32), (12, 29), (16, 29), (19, 32), (19, 43)], R, line=K); p.box(11, 34, 6, 1, RD); p.box(11, 38, 6, 1, RD); p.dots(G, (17, 37)); p.box(12, 24, 5, 3, W); p.dots(X, (13, 25), (15, 25))
    return p


def door_boards():
    """Nailed shut. From in here."""
    p = Draw(30, 44)
    p.shape([(2, 43), (2, 3), (5, 1), (24, 1), (27, 3), (27, 43)], M, top=X); p.box(3, 4, 1, 38, L); p.box(6, 5, 18, 38, D)
    for x in (11, 17):
        p.box(x, 5, 1, 38, X)
    for a, b in (((0, 12), (29, 17)), ((0, 26), (29, 20)), ((1, 32), (28, 36))):
        p.shape([(a[0] + 1, a[1]), (b[0] - 1, b[1]), (b[0] - 1, b[1] + 4), (a[0] + 1, a[1] + 4)], L if a[1] != 26 else R); p.dots(K, (a[0] + 3, a[1] + 2), (b[0] - 3, b[1] + 2))
    p.dots(G, (22, 29), (22, 30)); p.dots(W, (12, 8), (15, 8))
    return p


def door_half():
    """Only the top's shut. A mat, and a pair of boots."""
    p = Draw(30, 46)
    p.shape([(2, 44), (2, 11), (6, 5), (14, 1), (22, 5), (27, 11), (27, 44)], R, top=RD); p.shape([(6, 44), (6, 12), (9, 8), (14, 5), (20, 8), (23, 12), (23, 44)], K, line=RD)
    p.shape([(6, 25), (6, 12), (9, 8), (14, 5), (20, 8), (23, 12), (23, 25)], L); p.box(14, 7, 1, 18, M); p.oval(10, 11, 9, 9, D); p.path([(14, 11), (14, 19)], L); p.path([(10, 15), (18, 15)], L); p.dots(G, (20, 22), (20, 23))
    p.shape([(9, 43), (9, 37), (12, 37), (12, 41), (14, 43)], M, line=X); p.shape([(16, 43), (16, 37), (19, 37), (19, 41), (21, 43)], D, line=X); p.box(3, 44, 24, 1, GD)
    return p


# ---------------------------------------------------------------- versions: a row is never the same one twice, by its outline

def _seat(p, x, w, y=15, legs=True):
    """The part they all have, so that they're all chairs: a rose seat and two feet."""
    p.shape([(x, y), (x + w - 2, y), (x + w - 1, y + 4), (x - 1, y + 4)], R, line=K); p.box(x, y + 3, w - 1, 1, RD)
    if legs:
        p.box(x, y + 5, 3, 4, D); p.box(x + w - 4, y + 5, 3, 4, D); p.box(x, y + 8, 3, 1, K); p.box(x + w - 4, y + 8, 3, 1, K)


def seat_ladder():
    """Tall, and all rungs. There's a mouse's flag on it."""
    p = Draw(18, 33)
    p.slab(2, 3, 4, 22, M); p.slab(12, 2, 4, 23, M); p.box(3, 4, 1, 19, L); p.oval(2, 0, 4, 5, L); p.oval(12, 0, 4, 4, L)
    for y in (6, 11, 16):
        p.box(6, y, 6, 2, L); p.box(6, y + 2, 6, 1, D)
    p.fill([(15, 3), (17, 4), (15, 6)], R); _seat(p, 2, 15, 24)
    return p


def seat_heart():
    p = Draw(19, 27)
    p.shape([(9, 16), (2, 9), (1, 5), (3, 2), (6, 2), (9, 5), (12, 2), (15, 2), (17, 5), (16, 9)], M, top=X); p.fill([(9, 12), (5, 8), (5, 5), (7, 5), (9, 7), (11, 5), (13, 5), (13, 8)], RD); p.box(8, 13, 3, 5, M); p.path([(3, 5), (4, 3)], L)
    _seat(p, 2, 16, 17, legs=False); p.limb([(4, 22), (2, 25)], 2, 2, (D, D)); p.limb([(14, 22), (16, 25)], 2, 2, (D, D))
    return p


def seat_stool():
    """No back at all. A cushion with tassels makes up for it."""
    p = Draw(21, 17)
    p.limb([(6, 9), (3, 15)], 3, 2, (D, D)); p.limb([(14, 9), (17, 15)], 3, 2, (D, D)); p.box(6, 12, 9, 1, M)
    p.shape([(2, 6), (4, 3), (8, 2), (13, 2), (17, 3), (18, 6), (16, 9), (4, 9)], R, top=RD); p.box(4, 7, 14, 1, RD); p.dots(W, (7, 4), (8, 4)); p.path([(1, 7), (1, 10)], G); p.path([(19, 7), (19, 10)], G)
    return p


def seat_wing():
    """Low and wide, with ears."""
    p = Draw(23, 24)
    p.shape([(1, 18), (1, 9), (0, 5), (3, 2), (6, 5), (11, 3), (16, 5), (19, 2), (22, 5), (21, 9), (21, 18)], L, top=X); p.fill([(6, 15), (6, 7), (11, 5), (16, 7), (16, 15)], M); p.dots(D, (9, 9), (13, 9), (11, 12)); p.fill([(17, 6), (21, 5), (21, 18), (17, 18)], M)
    _seat(p, 5, 13, 14, legs=False); p.slab(1, 16, 5, 6, L); p.slab(17, 16, 5, 6, M); p.box(2, 22, 3, 1, K); p.box(18, 22, 3, 1, K); p.box(6, 19, 11, 2, D)
    return p


def seat_high():
    """A high chair. It's got the best view and it knows."""
    p = Draw(19, 34)
    p.limb([(6, 17), (2, 32)], 3, 2, (M, D)); p.limb([(12, 17), (16, 32)], 3, 2, (M, D)); p.box(5, 25, 9, 1, L)
    p.slab(4, 2, 11, 13, M); p.box(6, 4, 2, 9, X); p.box(11, 4, 2, 9, X); p.dots(L, (5, 3), (5, 4)); _seat(p, 4, 11, 14, legs=False); p.slab(0, 9, 19, 4, L); p.box(3, 7, 4, 2, W); p.dots(R, (13, 9), (14, 9))
    return p


def seat_crook():
    """One leg's short. There's a book under it."""
    p = Draw(20, 29)
    p.shape([(3, 18), (1, 5), (4, 1), (7, 5), (10, 2), (12, 6), (16, 4), (15, 18)], D, top=X); p.fill([(5, 16), (4, 8), (12, 8), (13, 16)], RD); p.dots(G, (4, 3), (10, 4), (15, 6))
    _seat(p, 3, 14, 18, legs=False); p.box(3, 23, 3, 5, D); p.box(13, 23, 3, 2, D); p.slab(10, 25, 9, 4, W); p.box(11, 27, 7, 1, R)
    return p


def post_twist():
    """A bedpost like a stick of rock."""
    p = Draw(19, 50)
    p.shape([(5, 44), (5, 11), (13, 11), (13, 44)], M)
    for y in range(10, 44, 7):
        p.fill([(5, y + 5), (13, y), (13, y + 3), (5, y + 8)], R if y % 2 else L)
    p.fill([(12, 11), (13, 11), (13, 44), (12, 44)], D); p.slab(1, 43, 17, 7, M); p.box(2, 44, 15, 1, L); p.slab(2, 9, 14, 4, M); p.shape([(5, 9), (4, 5), (9, 0), (14, 5), (13, 9)], L, top=X); p.fill([(10, 2), (13, 5), (12, 8), (9, 8)], M)
    return p


def post_draped():
    """Somebody's hung the curtain up on it, and gone."""
    p = Draw(25, 50)
    p.shape([(8, 44), (9, 8), (15, 8), (16, 44)], M); p.box(10, 9, 1, 34, L); p.slab(4, 43, 17, 7, M); p.box(5, 44, 15, 1, L); p.slab(5, 4, 15, 5, L); p.oval(8, 0, 8, 7, L, top=X); p.dots(W, (10, 2), (11, 1)); p.fill([(13, 2), (15, 3), (14, 6), (11, 6)], M)
    p.shape([(5, 9), (19, 9), (18, 20), (22, 30), (23, 40), (14, 38), (15, 26), (9, 20), (4, 24), (2, 17)], R); p.fill([(14, 10), (19, 9), (18, 20), (22, 30), (23, 40), (19, 39), (18, 28), (13, 19)], RD); p.path([(7, 11), (5, 19)], W); p.path([(17, 24), (17, 36)], RD)
    return p


def post_short():
    """The end came off. There's a nest on it."""
    p = Draw(23, 42)
    p.shape([(7, 36), (7, 12), (10, 14), (12, 11), (15, 13), (15, 36)], M); p.box(8, 15, 2, 20, L); p.box(13, 15, 2, 20, D); p.slab(3, 35, 17, 7, M); p.box(4, 36, 15, 1, L); p.slab(5, 26, 13, 4, M)
    p.shape([(1, 8), (21, 8), (18, 13), (4, 13)], GD, line=K); p.path([(0, 7), (6, 9), (13, 8), (22, 10)], G); p.oval(5, 3, 5, 6, W, line=X); p.oval(11, 4, 5, 5, L, line=X); p.path([(8, 16), (11, 22), (9, 25)], X)
    return p


def candle_fat():
    """One, as thick as a tree, in a dish."""
    p = Draw(24, 32)
    p.shape([(1, 26), (22, 26), (19, 31), (4, 31)], M); p.limb([(20, 27), (23, 24), (21, 21)], 2, 2, (L, M)); p.shape([(6, 27), (6, 10), (9, 8), (15, 9), (17, 11), (17, 27)], W, top=X); p.fill([(13, 10), (17, 11), (17, 27), (13, 27)], L); p.shape([(5, 12), (7, 12), (7, 19), (5, 19)], W, line=X)
    p.path([(11, 8), (11, 6)], K); p.shape([(11, 0), (13, 4), (11, 6), (9, 4)], G, line=GD); p.dots('#fff0d8', (11, 4))
    return p


def candle_bent():
    """It fell asleep standing."""
    p = Draw(26, 38)
    p.shape([(5, 36), (7, 33), (14, 33), (16, 36)], M); p.box(10, 18, 2, 16, L); p.oval(8, 24, 6, 5, L); p.slab(5, 16, 12, 4, L); p.limb([(11, 15), (10, 8), (14, 4), (19, 7)], 5, 4, (W, L)); p.path([(20, 8), (21, 10)], K); p.dots(G, (21, 11), (22, 12), (21, 12), (22, 13)); p.dots(R, (22, 14))
    return p


def barrel_side():
    """On its side, with a tap. It's dripping politely."""
    p = Draw(30, 25)
    p.shape([(3, 23), (5, 18), (24, 18), (27, 23)], D); p.oval(3, 2, 22, 19, M); p.oval(6, 5, 16, 13, L, line=X)
    for x in (10, 14, 18):
        p.box(x, 6, 1, 11, M)
    p.slab(12, 13, 5, 3, G, line=GD); p.box(14, 16, 2, 2, GD); p.dots(W, (14, 20), (14, 22)); p.fill([(23, 6), (25, 9), (25, 15), (23, 17)], D)
    return p


def scraps_cart():
    """Monday."""
    p = Draw(44, 28)
    p.shape([(2, 27), (4, 21), (10, 17), (20, 19), (28, 15), (38, 19), (42, 27)], D); p.fill([(6, 23), (11, 18), (18, 20), (12, 27), (4, 27)], M)
    p.oval(24, 4, 15, 15, L); p.oval(28, 8, 7, 7, D); p.path([(31, 5), (31, 17)], M); p.path([(25, 11), (37, 11)], M); p.shape([(10, 18), (8, 7), (17, 5), (18, 18)], R, line=RD); p.path([(12, 8), (13, 17)], RD); p.box(9, 23, 6, 2, W); p.box(30, 23, 5, 2, W); p.dots(G, (21, 24))
    return p


def scraps_stair():
    """Tuesday: three steps of it, with a bite out."""
    p = Draw(42, 32)
    p.shape([(1, 31), (6, 26), (36, 25), (40, 31)], D)
    p.shape([(8, 29), (8, 20), (15, 20), (15, 13), (22, 13), (22, 6), (29, 6), (32, 9), (29, 12), (33, 15), (30, 19), (34, 22), (33, 29)], M, top=X); p.fill([(9, 20), (16, 20), (16, 22), (9, 22)], L); p.fill([(16, 13), (22, 13), (22, 15), (16, 15)], L); p.fill([(23, 6), (29, 6), (29, 8), (23, 8)], L); p.path([(25, 16), (26, 28)], D); p.path([(18, 23), (19, 28)], D); p.path([(3, 27), (6, 21)], L); p.oval(4, 17, 4, 5, W, line=X)
    return p


VERSIONS = dict(Seat1=seat_ladder, Seat2=seat_heart, Seat3=seat_stool, Seat4=seat_wing, Seat5=seat_high, Seat6=seat_crook, Pillar1=post_twist, Pillar2=post_draped, Pillar3=post_short,
                Candles1=candle_fat, Candles2=candle_bent, Barrel1=barrel_side, Leftovers1=scraps_cart, Leftovers2=scraps_stair)


# ---------------------------------------------------------------- on the walls: only lines, mostly

def filled(p, inside, line=L, faint=LINE):
    """What was only drawn, now that there's a wall behind it: something in what its lines go round, and the lines lighter."""
    seen, todo = set(), [(-1, -1)]
    while todo:
        x, y = todo.pop()
        if (x, y) in seen or not (-1 <= x <= p.w and -1 <= y <= p.h) or p.p.on(x, y):
            continue
        seen.add((x, y)); todo += [(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)]
    dye = {c(LINE): c(line), c(FAINT): c(faint)}
    for y in range(p.h):
        for x in range(p.w):
            q = p.p.im.getpixel((x, y))
            if q[3] == 0 and (x, y) not in seen:
                p.p.im.putpixel((x, y), c(inside))
            elif q in dye:
                p.p.im.putpixel((x, y), dye[q])
    return p


SKY = '#1c1542'
INSIDE = dict(Landscape=(SKY,), Fish=(D,), Calendar=(W, M, L), Keys=(D,), Mirror=(M, W, L), Antlers=(D,), Cuckoo=(D,), Plates=(X,), Notice=(X,), Sconce=(D,), Window=(SKY, L, M), Picture=(X,))


def frame(p, w, h):
    p.path([(1, 1), (w - 2, 2), (w - 2, h - 2), (2, h - 2), (1, 1)], LINE); p.path([(3, 4), (w - 5, 4), (w - 5, h - 5), (4, h - 5), (3, 4)], FAINT)


def landscape():
    """A house on a hill. Its light's on."""
    p = Draw(34, 24); frame(p, 34, 24)
    p.path([(5, 17), (12, 13), (20, 11), (28, 15)], LINE); p.path([(16, 11), (16, 8), (18, 6), (21, 8), (21, 11)], LINE); p.dots(G, (18, 9), (19, 9)); p.path([(18, 12), (15, 15), (18, 18)], FAINT); p.dots(LINE, (8, 7), (26, 8))
    return p


def fishplate():
    """The one that got away, and then came back for its coat."""
    p = Draw(38, 22)
    p.path([(4, 3), (33, 2), (36, 11), (32, 19), (5, 20), (1, 11), (4, 3)], LINE)
    p.path([(7, 11), (12, 7), (20, 6), (27, 10), (31, 6), (31, 16), (27, 12), (20, 16), (12, 15), (7, 11)], LINE); p.dots(W, (12, 10)); p.path([(15, 8), (16, 11), (15, 14)], FAINT); p.path([(20, 9), (20, 13)], FAINT); p.path([(24, 10), (24, 12)], FAINT)
    return p


def calendar():
    """It's been the same day since spring."""
    p = Draw(22, 28)
    p.path([(7, 4), (11, 0), (14, 4)], FAINT); p.path([(1, 5), (20, 4), (20, 26), (2, 26), (1, 5)], LINE); p.box(3, 7, 16, 4, D)
    for y in (14, 18, 22):
        for x in (4, 8, 12, 16):
            p.box(x, y, 2, 2, R if (x, y) == (12, 18) else FAINT)
    p.path([(10, 16), (15, 21)], R)
    return p


def keys():
    """One's missing. One was never a key."""
    p = Draw(34, 22)
    p.path([(1, 2), (32, 1), (32, 6), (2, 7), (1, 2)], LINE)
    for x, y in ((5, 10), (12, 11), (27, 10)):
        p.oval(x - 2, y - 1, 5, 5, LINE, line=None); p.dots(X, (x, y + 1)); p.box(x, y + 3, 1, 7, LINE); p.box(x + 1, y + 8, 2, 1, LINE); p.dots(FAINT, (x, y - 3), (x, y - 4))
    p.dots(W, (19, 5)); p.path([(23, 8), (22, 11)], FAINT)
    return p


def roundmirror():
    p = Draw(26, 30)
    p.path([(8, 2), (17, 2), (23, 8), (24, 17), (19, 26), (13, 28), (6, 26), (1, 17), (3, 8), (8, 2)], LINE); p.path([(9, 5), (16, 5), (20, 10), (21, 17), (17, 23), (13, 25), (8, 23), (4, 17), (6, 9), (9, 5)], FAINT); p.path([(8, 15), (13, 9)], LINE); p.path([(11, 19), (17, 12)], LINE); p.dots(W, (13, 0), (12, 1), (14, 1))
    return p


def antlers():
    """There's washing on them."""
    p = Draw(38, 30)
    for f in (lambda x: x, lambda x: 37 - x):
        p.path([(f(17), 18), (f(12), 14), (f(7), 13), (f(3), 5)], LINE); p.path([(f(12), 14), (f(12), 5)], LINE); p.path([(f(7), 13), (f(1), 12)], LINE)
    p.path([(14, 17), (23, 17), (25, 22), (19, 28), (13, 22), (14, 17)], LINE); p.dots(LINE, (17, 21), (21, 21))
    p.shape([(24, 7), (28, 7), (28, 14), (31, 16), (29, 18), (24, 15)], R, line=RD)
    return p


def cuckoo():
    """He's on his break."""
    p = Draw(24, 40)
    p.path([(1, 11), (12, 1), (22, 11), (19, 11), (19, 24), (4, 24), (4, 11), (1, 11)], LINE); p.path([(9, 10), (9, 6), (12, 4), (15, 6), (15, 10), (9, 10)], LINE); p.box(10, 7, 4, 3, X); p.oval(7, 13, 10, 9, X, line=LINE); p.path([(12, 15), (12, 17), (14, 18)], W)
    for x, y in ((8, 34), (15, 30)):
        p.path([(x, 25), (x, y)], FAINT); p.box(x - 1, y, 3, 4, LINE)
    return p


def plates():
    p = Draw(40, 26)
    for x, y, s in ((1, 6, 12), (14, 1, 13), (28, 8, 11)):
        p.oval(x, y, s, s, X, line=LINE); p.oval(x + 3, y + 3, s - 6, s - 6, X, line=FAINT)
    p.path([(34, 9), (32, 13), (35, 18)], LINE); p.dots(R, (20, 6), (20, 8), (19, 7), (21, 7)); p.path([(6, 11), (8, 13)], LINE)
    return p


def notice():
    """LOST: ONE SPOON. LOST: ONE STAIR. LOST: THIS NOTICE'S OTHER HALF."""
    p = Draw(34, 28)
    p.path([(1, 2), (32, 1), (32, 26), (2, 26), (1, 2)], LINE)
    for x, y, w, h in ((4, 5, 9, 11), (15, 4, 8, 9), (25, 6, 6, 9), (14, 15, 11, 9)):
        p.box(x, y, w, h, D); p.dots(R, (x + w // 2, y))
        for j in range(y + 3, y + h - 1, 3):
            p.box(x + 2, j, w - 4, 1, L)
    return p


def sconce():
    """A hand, holding a candle. It's getting tired."""
    p = Draw(18, 34)
    p.path([(9, 18), (9, 32)], LINE); p.path([(5, 28), (13, 28), (14, 32), (4, 32), (5, 28)], LINE); p.path([(5, 24), (4, 19), (6, 17), (12, 17), (14, 19), (13, 24), (5, 24)], LINE); p.path([(6, 20), (13, 20)], FAINT); p.box(7, 9, 4, 8, W); p.box(10, 9, 1, 8, L); p.dots(G, (8, 6), (9, 6), (8, 5), (9, 7), (8, 7), (9, 4)); p.dots('#fff0d8', (8, 6))
    return p


# ---------------------------------------------------------------- far away: one tone off black, each on its own

FW, FH = 132, 176


def giant(f):
    p = Draw(FW, FH)
    f(p, lambda pts, w0, w1=None: p.limb(curve(pts, 8), w0, w1 or w0, (FAR, FAR), line=None), lambda *pts: p.fill(pts, FAR, bend=True), lambda *pts: p.fill(pts, FAR))
    return p


def hole(p, x, y, rx, ry):
    """Looked through."""
    for j in range(-ry, ry + 1):
        for i in range(-rx, rx + 1):
            if (i / (rx + .3)) ** 2 + (j / (ry + .3)) ** 2 <= 1 and 0 <= x + i < p.w and 0 <= y + j < p.h:
                p.p.im.putpixel((x + i, y + j), CLEAR)


def far_pot(p, bar, soft, hard):
    soft((22, 92), (30, 62), (50, 50), (76, 50), (96, 62), (103, 92), (97, 122), (80, 136), (46, 136), (28, 122)); bar([(28, 84), (10, 78), (4, 56), (0, 52)], 14, 8); bar([(98, 72), (120, 66), (126, 90), (112, 112), (98, 112)], 7); hard((44, 50), (48, 40), (78, 40), (82, 50)); p.oval(56, 27, 14, 14, FAR, line=None)
    hard((18, 142), (108, 140), (112, 150), (14, 151)); bar([(24, 150), (18, 190)], 9, 8); bar([(100, 150), (107, 190)], 9, 8); bar([(8, 40), (14, 26), (6, 12)], 4, 2)


def far_boot(p, bar, soft, hard):
    hard((34, 14), (80, 10), (82, 98), (90, 112), (118, 124), (126, 142), (126, 156), (30, 158), (32, 120), (38, 90)); hard((28, 160), (128, 158), (128, 168), (62, 169), (60, 178), (28, 178)); hard((30, 10), (84, 6), (86, 22), (30, 26))
    for y in (52, 70, 88):
        hole(p, 74, y, 3, 3)
    bar([(76, 52), (94, 60), (90, 78)], 2)


def far_key(p, bar, soft, hard):
    bar([(66, 0), (64, 14)], 3); p.oval(34, 12, 62, 60, FAR, line=None); hole(p, 65, 42, 19, 18); hard((59, 70), (72, 70), (70, 168), (61, 168)); hard((70, 128), (92, 126), (92, 138), (82, 139), (82, 146), (96, 146), (96, 160), (70, 162)); hard((54, 78), (77, 78), (75, 86), (56, 86))


def far_umbrella(p, bar, soft, hard):
    soft((2, 74), (12, 44), (36, 22), (63, 14), (90, 22), (112, 44), (121, 74)); bar([(65, 4), (65, 18)], 4)
    for x in (13, 38, 62, 86, 110):
        hole(p, x, 78, 12, 9)
    bar([(65, 40), (66, 140), (72, 158), (86, 158), (91, 146)], 6, 7)


def far_cage(p, bar, soft, hard):
    bar([(66, 0), (66, 20)], 3); bar([(16, 130), (16, 74), (34, 38), (66, 24), (98, 38), (116, 74), (116, 130)], 6); hard((8, 128), (124, 126), (120, 142), (13, 143))
    for x in (36, 52, 80, 96):
        bar([(x, 130), (x, 70), (66, 26)], 3)
    soft((50, 112), (48, 94), (58, 84), (70, 86), (78, 96), (92, 112), (76, 108), (64, 116)); hard((49, 92), (40, 96), (50, 99)); bar([(24, 114), (108, 113)], 3)


def far_cutlery(p, bar, soft, hard):
    for x in (18, 27, 36, 45):
        bar([(x, 12), (x, 52)], 5)
    soft((15, 48), (48, 48), (46, 68), (37, 78), (27, 78), (17, 68)); bar([(32, 74), (30, 130), (32, 190)], 8, 13); p.oval(76, 8, 40, 60, FAR, line=None); hole(p, 91, 30, 5, 14); bar([(96, 64), (98, 130), (95, 190)], 8, 13)


def far_hat(p, bar, soft, hard):
    soft((34, 82), (36, 30), (42, 16), (66, 11), (92, 15), (97, 32), (98, 82)); soft((4, 84), (30, 76), (66, 82), (102, 75), (128, 82), (118, 96), (66, 101), (14, 97)); hard((62, 98), (71, 98), (72, 180), (61, 180)); bar([(66, 118), (46, 108), (40, 116)], 5); bar([(66, 122), (90, 110), (95, 118)], 5)
    for x in range(35, 99):
        hole(p, x, round(72 - abs(x - 66) / 8), 0, 1)


def far_glass(p, bar, soft, hard):
    """An hourglass."""
    hard((14, 12), (118, 10), (116, 24), (17, 25)); hard((14, 164), (118, 163), (120, 178), (12, 178)); bar([(22, 22), (24, 166)], 6); bar([(110, 22), (108, 166)], 6); soft((34, 26), (98, 26), (94, 56), (70, 88), (72, 100), (96, 134), (98, 164), (34, 164), (36, 134), (60, 100), (62, 88), (38, 56)); hole(p, 66, 42, 21, 13); hole(p, 66, 130, 15, 14); bar([(66, 92), (66, 160)], 2)


def cut(f, x, wide):
    """One of two that were drawn on one picture."""
    def one():
        q = Draw(wide, FH); q.p.im.paste(f().p.im.crop((x, 0, x + wide, FH)), (0, 0))
        return q
    return one


# ---------------------------------------------------------------- what's for dinner (small: they go along the table)

def dish(top):
    def one():
        p = Draw(18, 16)
        top(p); p.shape([(1, 12), (16, 12), (14, 14), (3, 14)], W, line=X)
        return p
    return one


def on_soup(p):
    p.shape([(3, 8), (14, 8), (13, 12), (4, 12)], L, line=X); p.box(4, 8, 10, 1, G); p.path([(7, 5), (8, 4), (7, 2)], W); p.path([(11, 5), (10, 3), (11, 2)], W)


def on_peas(p):
    for x, y in ((4, 9), (7, 9), (10, 9), (5, 7), (8, 7), (7, 5)):
        p.oval(x, y, 4, 4, M, line=X); p.dots(L, (x + 1, y + 1))


def on_pie(p):
    p.shape([(3, 11), (3, 8), (6, 5), (11, 5), (14, 8), (14, 11)], G, line=X); p.box(3, 9, 12, 2, GD); p.path([(7, 7), (7, 6)], GD); p.path([(10, 7), (10, 6)], GD)


def on_jelly(p):
    p.shape([(4, 12), (5, 7), (7, 4), (10, 4), (12, 7), (13, 12)], R, line=X); p.fill([(10, 5), (12, 7), (13, 12), (10, 12)], RD); p.oval(7, 1, 3, 3, W, line=X)


def on_ham(p):
    p.shape([(3, 11), (3, 8), (6, 5), (10, 6), (12, 9), (10, 12), (5, 12)], R, line=X); p.fill([(8, 9), (12, 9), (10, 12), (6, 12)], RD); p.limb([(12, 8), (15, 5)], 2, 2, (W, L), line=X); p.dots(W, (5, 7))


def on_cake(p):
    p.shape([(4, 12), (4, 6), (13, 6), (13, 12)], G, line=X); p.box(4, 6, 10, 2, W); p.box(4, 9, 10, 1, R); p.box(8, 2, 1, 4, L); p.dots(W, (8, 1))


DISHES = dict(DishSoup=dish(on_soup), DishPeas=dish(on_peas), DishPie=dish(on_pie), DishJelly=dish(on_jelly), DishHam=dish(on_ham), DishCake=dish(on_cake))


FARS = [lambda f=f: giant(f) for f in (far_pot, far_boot, far_key, far_umbrella, far_cage, far_cutlery, far_hat, far_glass)]
STAND = dict(Sink=sink, Toaster=toaster, Icebox=icebox, TeaCart=teacart, Crates=crates, Preserves=preserves, Sacks=sacks, Cheese=cheese, Hams=hams, Till=till, Scales=scales, Gumballs=gumballs, Mannequin=mannequin,
             Bunk=bunk, Weapons=weapons, Desk=desk, Fireplace=fireplace, Gramophone=gramophone, Aquarium=aquarium, Umbrellas=umbrellas, Fern=fern, Suitcases=suitcases, Screen=screen, Horse=horse, Armchair=armchair,
             Bathtub=bathtub, Birdcage=birdcage, Telescope=telescope, Vase=vase, Bust=bust, Dummy=dummy, Loom=loom, Anvil=anvil, Furnace=furnace, Harp=harp, SmallDoor=door_small, BoardedDoor=door_boards, HalfDoor=door_half, **DISHES)
HANG = dict(Landscape=landscape, Fish=fishplate, Calendar=calendar, Keys=keys, Mirror=roundmirror, Antlers=antlers, Cuckoo=cuckoo, Plates=plates, Notice=notice, Sconce=sconce)
