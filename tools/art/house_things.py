"""
The things in The Empty House's rooms (DarkWorld/Tiles/House/*.png), in the player's own pixels (small.py).

How it's drawn: two tones to a material, a shadow is one hard shape; nothing is ruler straight or the same on both sides;
one thing on or in each piece, and no more; violet and dusty rose, with one small warm spot. Sizes: a bed is a bed to somebody the
player's size, and nothing's over 50 pixels tall.

Each piece that stands in a room is two pictures side by side: as it is when the real room has one, and only its lines when
it doesn't.

  python3 tools/art/house_things.py [preview.png]
"""
import math, os, random, sys
from small import *
from house_more import FARS, HANG, INSIDE, filled, STAND, VERSIONS, cut, hole

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../DarkWorld/Tiles/House')


def bed():
    p = Draw(28, 42)
    p.shape([(3, 18), (3, 8), (6, 5), (10, 3), (17, 3), (21, 5), (24, 8), (24, 18)], M, top=X)
    p.fill([(6, 18), (6, 10), (9, 7), (18, 7), (21, 10), (21, 18)], D); p.path([(6, 7), (10, 5), (17, 5), (21, 7)], L)
    p.dots(X, (11, 9), (16, 9), (13, 10), (14, 10))
    p.slab(1, 5, 5, 16, M); p.slab(22, 6, 5, 15, M); p.box(2, 6, 3, 1, L); p.box(23, 7, 3, 1, L)
    p.slab(2, 15, 24, 22, L)
    p.shape([(6, 13), (9, 12), (18, 12), (21, 13), (21, 18), (18, 19), (9, 19), (6, 18)], W, top=D); p.box(8, 17, 11, 1, L); p.box(13, 15, 2, 1, R)
    for i, (y, h, col) in enumerate(((21, 3, R), (24, 2, M), (26, 2, L), (28, 3, R), (31, 2, M))):
        for x in range(3, 25):
            p.box(x, y + (1 if 7 < x < 15 else 0), 1, h, col)
    p.path([(8, 23), (7, 27), (8, 31)], RD); p.path([(20, 27), (21, 32)], D)
    p.shape([(17, 20), (24, 20), (24, 26)], W, line=None)
    p.shape([(3, 40), (3, 35), (8, 33), (19, 33), (24, 35), (24, 40)], M, top=D); p.box(8, 36, 12, 2, D); p.path([(5, 35), (9, 34), (18, 34), (22, 35)], L)
    p.slab(1, 31, 5, 11, M); p.slab(22, 32, 5, 10, M); p.box(2, 32, 3, 1, L); p.box(23, 33, 3, 1, L)
    return p


def clock():
    p = Draw(24, 48)
    p.shape([(3, 18), (3, 7), (7, 5), (9, 2), (11, 1), (13, 2), (15, 5), (20, 7), (20, 18)], M, top=X); p.path([(5, 7), (8, 6), (10, 3)], L); p.dots(W, (11, 2))
    p.shape([(11, 7), (15, 8), (17, 11), (15, 15), (11, 16), (7, 15), (6, 11), (8, 8)], G, line=X); p.shape([(11, 9), (14, 10), (15, 12), (13, 14), (10, 14), (8, 12), (9, 10)], X, line=None)
    p.dots(L, (11, 11), (13, 13)); p.dots(GD, (15, 13), (9, 15))
    p.slab(1, 17, 21, 4, L); p.box(3, 19, 17, 1, M)
    p.shape([(4, 21), (18, 21), (17, 24), (17, 37), (19, 39), (3, 39), (5, 37), (5, 24)], M); p.box(6, 22, 1, 15, L)
    p.box(8, 23, 8, 14, K); p.path([(10, 23), (10, 30)], GD); p.path([(13, 23), (14, 27), (13, 32)], GD); p.box(9, 29, 2, 3, G); p.box(12, 31, 3, 3, G); p.dots(GD, (14, 33), (10, 31))
    p.shape([(16, 23), (21, 25), (21, 38), (16, 36)], L); p.fill([(18, 26), (20, 27), (20, 35), (18, 34)], D)
    p.slab(1, 38, 20, 9, M); p.box(2, 39, 18, 1, L); p.box(5, 42, 12, 2, D); p.box(5, 46, 12, 1, K)
    return p


def bookcase():
    p = Draw(28, 40)
    p.slab(2, 6, 24, 32, M); p.box(3, 7, 1, 29, L)
    p.slab(0, 4, 28, 5, L); p.box(2, 7, 23, 1, M)
    for y in (10, 19, 28):
        p.box(5, y, 18, 8, K); p.box(5, y, 18, 1, X)
    p.box(4, 17, 20, 1, L); p.box(4, 26, 20, 1, L)
    for x, w, h, col, y in ((5, 2, 6, L, 17), (7, 3, 5, R, 17), (10, 2, 6, M, 17), (13, 2, 5, W, 17), (5, 3, 5, M, 26), (8, 2, 6, W, 26), (19, 2, 5, RD, 26), (21, 2, 6, L, 26), (5, 2, 6, RD, 35), (7, 3, 6, D, 35), (10, 2, 5, L, 35)):
        p.box(x, y - h, w, h, col); p.box(x, y - h + 1, w, 1, D if col != D else M)
    p.fill([(16, 16), (19, 11), (21, 12), (18, 16)], L); p.path([(15, 34), (18, 30)], R)
    p.shape([(13, 21), (16, 21), (16, 24), (13, 24)], W, line=None); p.dots(K, (13, 23), (16, 23)); p.dots(W, (14, 25), (15, 25))
    p.shape([(19, 31), (21, 31), (22, 34), (18, 34)], R, line=K); p.dots(W, (19, 32), (20, 29))
    p.slab(0, 35, 28, 5, M); p.box(1, 36, 26, 1, L)
    p.slab(3, 1, 11, 4, W); p.box(4, 3, 9, 1, L); p.box(11, 2, 1, 2, RD)
    p.shape([(20, 5), (20, 3), (24, 3), (24, 5)], RD); p.path([(21, 2), (19, 0)], M); p.path([(23, 2), (25, 1), (26, 3)], M)
    return p


def chest():
    p = Draw(32, 26)
    p.shape([(3, 14), (3, 9), (6, 5), (10, 4), (21, 4), (25, 5), (28, 9), (28, 14)], M, top=D); p.path([(6, 7), (11, 6), (20, 6), (25, 7)], L)
    p.slab(2, 13, 28, 12, M); p.box(3, 14, 26, 1, K); p.box(9, 18, 13, 1, D); p.box(9, 22, 12, 1, D); p.box(3, 23, 26, 1, D)
    for x in (4, 23):
        p.shape([(x, 24), (x, 8), (x + 1, 6), (x + 3, 6), (x + 4, 8), (x + 4, 24)], L, line=X); p.dots(D, (x + 2, 10), (x + 2, 17), (x + 2, 22))
    p.shape([(9, 14), (13, 14), (13, 20), (11, 18), (9, 20)], R, line=RD)
    p.shape([(14, 12), (19, 11), (20, 17), (17, 21), (14, 18)], W, line=X); p.box(16, 14, 2, 3, K); p.dots(K, (16, 17))
    p.shape([(12, 4), (12, 1), (15, 0), (18, 1), (19, 4)], L, line=X); p.box(14, 2, 2, 2, K)
    p.path([(30, 8), (28, 23)], W); p.box(28, 10, 4, 1, RD); p.box(30, 6, 1, 3, R)
    return p


def bench():
    p = Draw(38, 30)
    p.slab(3, 16, 6, 13, D); p.slab(28, 16, 6, 13, D); p.box(9, 18, 19, 10, K); p.box(9, 23, 19, 2, X)
    p.slab(0, 12, 37, 6, L); p.box(1, 15, 35, 2, M); p.box(8, 16, 7, 1, D); p.box(24, 16, 5, 1, D)
    p.shape([(4, 3), (17, 3), (17, 5), (13, 6), (12, 9), (14, 12), (6, 12), (8, 9), (7, 6), (3, 5)], M, top=X); p.box(4, 2, 14, 2, W); p.box(8, 7, 1, 3, L)
    p.path([(22, 11), (30, 5)], RD); p.path([(22, 12), (30, 6)], K); p.shape([(28, 2), (32, 3), (33, 7), (30, 8), (28, 5)], M); p.dots(L, (29, 3), (30, 3))
    p.shape([(20, 11), (22, 9), (25, 11)], R, line=RD)
    return p


def pot():
    p = Draw(20, 30)
    p.path([(10, 15), (10, 22)], D); p.shape([(9, 20), (4, 16), (2, 17), (4, 20)], M, line=X); p.shape([(11, 20), (15, 15), (18, 16), (15, 20)], M, line=X); p.path([(12, 19), (16, 17)], L)
    for a in range(9):
        x, y = 10 + 7 * math.cos(a * .698 + .2), 8 + 6.3 * math.sin(a * .698 + .2)
        p.shape([(x - 2, y - 1), (x, y - 2), (x + 2, y - 1), (x + 2, y + 1), (x, y + 2), (x - 2, y + 1)], R if a % 4 else RD, line=None)
    for a in range(9):
        x, y = 10 + 5.6 * math.cos(a * .698 + .55), 8 + 5 * math.sin(a * .698 + .55)
        p.dots(RD, (round(x), round(y)))
    p.shape([(6, 6), (9, 3), (12, 3), (15, 6), (15, 10), (12, 13), (8, 12), (5, 10)], D, line=X); p.dots(M, (8, 6), (11, 5), (9, 9), (12, 8), (7, 10), (11, 11))
    p.shape([(4, 23), (16, 23), (14, 29), (6, 29)], M); p.slab(2, 20, 16, 4, L); p.box(3, 22, 14, 1, M); p.fill([(12, 25), (15, 24), (13, 29), (11, 29)], D)
    return p


def rug():
    p = Draw(46, 26)
    p.box(1, 1, 44, 24, D); p.box(3, 3, 40, 20, X); p.box(4, 4, 38, 18, D)
    p.fill([(14, 13), (23, 6), (32, 13)], L); p.box(17, 13, 13, 7, L); p.box(28, 7, 2, 4, L); p.fill([(16, 13), (23, 8), (30, 13)], M); p.box(17, 13, 13, 7, M)
    p.box(22, 16, 3, 4, X); p.dots(X, (19, 15), (20, 15), (26, 15), (27, 15))
    for x in (7, 36):
        p.box(x, 12, 3, 3, L); p.box(x + 1, 13, 1, 1, D); p.box(x + (3 if x < 20 else -3), 13, 3, 1, L)
    for x in range(1, 45, 4):
        p.dots(D, (x + x % 3, 0), (x + (x + 1) % 3, 25))
    return p


def window():
    """Only lines, and a moon that's too close."""
    p = Draw(46, 42)
    p.path([(8, 6), (37, 5), (38, 34), (8, 35), (8, 6)], LINE); p.path([(5, 37), (42, 36)], LINE); p.path([(6, 39), (25, 39)], FAINT); p.path([(31, 38), (41, 38)], LINE)
    p.path([(23, 6), (23, 13)], FAINT); p.path([(23, 21), (24, 34)], LINE); p.path([(9, 21), (18, 21)], LINE); p.path([(30, 20), (37, 20)], FAINT)
    p.shape([(27, 8), (32, 9), (35, 13), (34, 18), (30, 21), (25, 20), (22, 16), (23, 11)], '#cbbcf0', line=None); p.fill([(33, 10), (35, 13), (34, 18), (30, 21), (26, 20), (31, 17)], '#9d8ad6')
    p.dots('#a997df', (26, 12), (27, 12), (25, 16), (29, 15))
    p.path([(13, 34), (14, 28), (13, 23), (15, 18), (18, 15)], D); p.path([(14, 34), (15, 28), (14, 23)], D); p.path([(14, 24), (11, 20), (11, 17)], D); p.path([(15, 20), (18, 20), (20, 18)], D); p.path([(18, 15), (17, 12)], D); p.path([(18, 15), (21, 14)], D); p.path([(11, 17), (10, 15)], D); p.path([(20, 18), (22, 19)], D)
    p.shape([(16, 26), (20, 25), (22, 27), (19, 29)], X, line=None)
    p.path([(3, 3), (12, 2), (24, 3), (36, 1), (43, 3)], LINE)
    for x, side in ((5, 1), (39, -1)):
        p.fill([(x - 2, 4), (x + 4 + side, 4), (x + 1 + side, 13), (x + 2 - side, 24), (x - 2, 25)], X); p.path([(x - 2, 4), (x - 1, 14), (x - 2, 25)], LINE); p.path([(x + 4, 4), (x + 1, 13), (x + 2, 24)], D)
    return p


def shelf():
    p = Draw(36, 24)
    p.slab(1, 10, 33, 3, L); p.box(2, 11, 31, 1, M); p.slab(3, 21, 31, 3, L); p.box(4, 22, 29, 1, M)
    p.shape([(3, 9), (4, 6), (6, 6), (7, 9)], R, line=RD); p.box(5, 4, 1, 2, W)
    p.shape([(11, 9), (10, 5), (12, 2), (16, 2), (18, 5), (17, 9)], M, top=X); p.dots(L, (12, 4), (12, 5)); p.path([(18, 4), (20, 5), (18, 7)], D)
    p.shape([(23, 9), (23, 4), (26, 2), (29, 4), (29, 9)], X, line=D); p.dots(L, (25, 6), (27, 6), (26, 8)); p.dots(W, (32, 7), (32, 8), (32, 9), (33, 8))
    p.shape([(5, 20), (5, 16), (9, 16), (9, 20)], X, line=L); p.dots(R, (6, 17), (8, 17), (7, 18))
    for x, w, h, col in ((13, 2, 6, M), (15, 2, 7, L), (17, 2, 6, RD), (19, 3, 7, W)):
        p.box(x, 21 - h, w, h, col)
    return p


def picture():
    p = Draw(20, 23)
    p.path([(1, 2), (18, 1), (18, 21), (2, 21), (1, 2)], LINE); p.path([(4, 4), (15, 4), (15, 18), (4, 18), (4, 4)], FAINT)
    p.path([(7, 9), (8, 6), (11, 6), (13, 8), (12, 12), (9, 13), (7, 11), (7, 9)], LINE); p.path([(5, 18), (7, 15), (12, 15), (14, 18)], LINE); p.box(8, 9, 4, 1, D); p.box(8, 11, 3, 1, D)
    return p


def lantern():
    """On a chain, from somewhere up out of sight."""
    p = Draw(18, 62)
    for y in range(0, 42, 3):
        p.box(9, y, 1, 2, D if y % 2 else FAINT)
    p.shape([(6, 46), (9, 43), (12, 46)], M, line=X); p.slab(4, 45, 11, 3, L); p.box(5, 48, 9, 10, X); p.box(7, 49, 5, 8, G); p.box(8, 51, 3, 5, '#fff0d8'); p.box(6, 48, 1, 10, M); p.box(13, 48, 1, 10, M); p.slab(4, 57, 11, 3, L)
    return p


def far():
    """A chair and a table as somebody very small would see them, one tone off black. It goes behind everything."""
    p = Draw(270, 176)
    bar = lambda pts, w0, w1: p.limb(curve(pts, 8), w0, w1, (FAR, FAR), line=None)
    # the chair: a round back with one board down the middle, a seat, two long legs
    bar([(18, 92), (14, 60), (17, 34), (34, 20), (56, 20), (73, 34), (77, 60), (73, 92)], 9, 9)
    p.fill([(39, 22), (52, 22), (49, 38), (55, 52), (50, 70), (52, 90), (39, 90), (41, 70), (36, 52), (42, 38)], FAR, bend=True)
    p.fill([(8, 92), (16, 86), (46, 84), (76, 86), (84, 92), (82, 102), (46, 105), (10, 102)], FAR, bend=True)
    bar([(17, 98), (20, 130), (14, 190)], 10, 8); bar([(75, 98), (72, 130), (78, 190)], 10, 8)
    # the table, round, with a cloth over it, and a cup
    p.fill([(180, 62), (190, 56), (230, 54), (256, 57), (264, 62), (263, 78), (180, 78)], FAR)
    for x in range(188, 260, 17):
        p.fill([(x + 9 * math.cos(i * math.pi / 8), 77 + 9 * math.sin(i * math.pi / 8)) for i in range(16)], FAR)
    bar([(222, 80), (219, 110), (224, 140), (217, 190)], 15, 14)
    p.fill([(208, 26), (244, 26), (243, 38), (237, 48), (231, 52), (221, 52), (215, 48), (209, 38)], FAR); bar([(242, 30), (252, 29), (252, 39), (240, 43)], 4, 3); bar([(204, 54), (226, 56), (248, 54)], 3, 3)
    return p



def far_clock():
    """A tall clock with its door open, and a lamp that hangs from nowhere."""
    p = Draw(270, 176)
    bar = lambda pts, w0, w1: p.limb(curve(pts, 8), w0, w1, (FAR, FAR), line=None)
    # its hood, its face (which is a hole), its case with the pendulum showing
    p.fill([(24, 34), (32, 20), (50, 8), (68, 20), (77, 34)], FAR, bend=True); p.fill([(20, 33), (80, 33), (78, 44), (75, 74), (81, 82), (20, 82), (26, 74), (23, 44)], FAR)
    hole(p, 50, 56, 15, 15); bar([(50, 56), (50, 47)], 3, 2); bar([(50, 56), (57, 59)], 3, 2)
    p.fill([(29, 82), (72, 82), (75, 150), (25, 150)], FAR); hole(p, 50, 112, 11, 25); bar([(50, 88), (46, 122)], 3, 3); p.oval(39, 118, 14, 14, FAR, line=None)
    p.fill([(18, 150), (82, 149), (86, 180), (14, 180)], FAR)
    bar([(205, 0), (207, 30), (204, 48)], 3, 3)
    p.fill([(186, 62), (196, 50), (214, 49), (225, 62), (221, 104), (190, 105)], FAR); hole(p, 206, 82, 9, 14); p.oval(202, 78, 8, 14, FAR, line=None); bar([(184, 106), (206, 108), (228, 105)], 5, 5)
    return p


def far_bed():
    """The end of a bed, as high as a hill, with a candle on a stool beside it."""
    p = Draw(270, 176)
    bar = lambda pts, w0, w1: p.limb(curve(pts, 8), w0, w1, (FAR, FAR), line=None)
    bar([(98, 180), (100, 96), (97, 54)], 12, 10); bar([(232, 180), (229, 96), (232, 54)], 12, 10); p.oval(88, 38, 18, 18, FAR, line=None); p.oval(223, 38, 18, 18, FAR, line=None)
    p.fill([(100, 82), (126, 64), (165, 56), (204, 64), (231, 82), (231, 128), (100, 128)], FAR, bend=True)
    for x in (128, 165, 202):
        hole(p, x, 97, 9, 17 if x == 165 else 14)
    p.fill([(100, 140), (118, 134), (166, 138), (212, 133), (231, 140), (236, 180), (95, 180)], FAR, bend=True)
    # the stool
    p.fill([(18, 122), (66, 120), (68, 130), (16, 131)], FAR); bar([(26, 130), (20, 180)], 6, 5); bar([(58, 130), (65, 180)], 6, 5)
    p.fill([(36, 78), (47, 77), (48, 120), (35, 120)], FAR); bar([(26, 119), (42, 121), (58, 118)], 5, 4); bar([(41, 77), (42, 70)], 2, 2); p.fill([(42, 52), (47, 62), (42, 70), (37, 63)], FAR, bend=True)
    return p


def star(r, seed):
    q = random.Random(seed); p = Draw(r * 2 + 3, r * 2 + 3); c0 = r + 1
    at = [(c0 + (r * (1 if i % 2 == 0 else .42) + q.uniform(-.6, .6)) * math.sin(i * math.pi / 5), c0 - (r * (1 if i % 2 == 0 else .42)) * math.cos(i * math.pi / 5)) for i in range(10)]
    for i in range(10):
        p.path([at[i], at[(i + 1) % 10]], (LINE, D, FAINT)[(i + seed) % 3 if i % 3 else 0])
    return p


def table():
    """Laid for one: a cover, and a candle."""
    p = Draw(34, 32)
    p.slab(4, 18, 6, 13, D); p.slab(24, 18, 6, 13, D); p.shape([(9, 19), (24, 19), (23, 24), (17, 22), (10, 24)], D)
    p.slab(1, 13, 32, 7, L); p.box(2, 17, 30, 2, M)
    p.fill([(10, 14), (24, 14), (24, 24), (21, 22), (18, 25), (14, 23), (10, 24)], W); p.path([(22, 15), (22, 22)], L); p.path([(14, 18), (13, 23)], L)
    p.shape([(12, 14), (13, 10), (15, 8), (19, 8), (21, 10), (22, 14)], M, top=X); p.fill([(19, 9), (21, 11), (21, 14), (18, 14)], D); p.dots(W, (14, 11), (15, 10)); p.slab(15, 5, 4, 3, L)
    p.box(5, 8, 2, 6, W); p.box(6, 9, 1, 5, L); p.dots(G, (5, 6), (6, 5), (6, 6)); p.box(3, 14, 6, 1, X)
    return p


def dresser():
    """A mirror that's only dark, a comb and a stocking caught in the drawer."""
    p = Draw(28, 44)
    p.shape([(4, 24), (4, 9), (7, 4), (12, 2), (15, 2), (20, 4), (23, 9), (23, 24)], M, top=X); p.fill([(7, 24), (7, 10), (9, 6), (13, 5), (18, 6), (20, 10), (20, 24)], X)
    p.path([(5, 9), (8, 5), (12, 3)], L); p.path([(9, 17), (16, 8)], D); p.path([(11, 19), (18, 10)], D)
    p.slab(1, 22, 26, 5, L); p.box(2, 25, 24, 1, M); p.slab(3, 26, 22, 16, M); p.box(4, 27, 1, 14, L)
    p.box(6, 29, 16, 4, D); p.box(6, 35, 16, 5, X); p.box(6, 36, 16, 4, D); p.dots(L, (10, 31), (17, 31), (10, 38), (17, 38))
    p.fill([(12, 34), (15, 34), (15, 40), (12, 39)], R); p.dots(RD, (15, 38), (15, 39)); p.box(4, 42, 3, 2, K); p.box(21, 42, 3, 2, K)
    p.shape([(20, 22), (20, 18), (22, 18), (22, 22)], R, line=RD); p.fill([(4, 21), (8, 20), (9, 22), (4, 22)], W)
    return p


def stove():
    """The fire's asleep. The pot isn't."""
    p = Draw(30, 50)
    p.slab(20, 0, 6, 29, M); p.box(21, 0, 1, 28, L); p.box(24, 0, 1, 28, D); p.slab(19, 11, 8, 4, L)
    p.slab(2, 26, 26, 22, M); p.box(3, 27, 1, 19, L); p.box(24, 30, 3, 16, D); p.slab(0, 24, 30, 5, L); p.box(1, 27, 28, 1, M)
    p.shape([(6, 32), (18, 32), (20, 35), (20, 42), (4, 42), (4, 35)], D); p.box(7, 35, 11, 6, K); p.fill([(8, 41), (9, 38), (11, 40), (12, 36), (14, 40), (16, 38), (17, 41)], GD); p.fill([(10, 41), (12, 38), (14, 41)], G)
    p.dots(W, (25, 33), (25, 37)); p.box(3, 47, 5, 3, K); p.box(22, 47, 5, 3, K)
    p.shape([(4, 24), (3, 18), (16, 18), (15, 24)], D, top=X); p.box(4, 19, 2, 4, M); p.slab(2, 15, 16, 4, M); p.box(3, 16, 13, 1, L); p.slab(8, 13, 4, 3, R)
    p.path([(9, 11), (8, 9), (10, 7), (9, 5)], L)
    return p


def boxes():
    """Somebody has only half moved in."""
    p = Draw(34, 32)
    p.slab(1, 13, 21, 18, M); p.box(2, 14, 19, 2, D); p.box(16, 16, 5, 14, D); p.box(9, 14, 3, 16, L)
    p.shape([(1, 14), (0, 9), (8, 10), (11, 14)], L, top=X); p.shape([(12, 14), (15, 9), (22, 10), (21, 14)], M, top=X)
    p.shape([(4, 12), (5, 1), (9, 2), (8, 13)], R, line=RD); p.box(5, 4, 4, 1, RD)
    p.shape([(12, 13), (12, 9), (11, 7), (12, 6), (14, 7), (16, 7), (17, 6), (18, 8), (17, 9), (17, 13)], M, line=X); p.dots(K, (13, 9), (16, 9)); p.dots(W, (14, 11), (15, 11))
    p.slab(19, 19, 14, 12, L); p.box(20, 20, 12, 1, W); p.box(25, 20, 2, 10, RD); p.box(20, 25, 12, 1, RD); p.path([(25, 18), (22, 15), (26, 17), (29, 15), (27, 18)], R)
    p.path([(3, 21), (6, 21)], D); p.path([(3, 23), (5, 23)], D)
    return p


def statue():
    """Armour with nobody in it, standing up straight anyway."""
    p = Draw(24, 48)
    p.slab(2, 42, 19, 6, M); p.box(3, 43, 17, 1, L)
    p.box(20, 8, 1, 35, D); p.box(21, 8, 1, 35, X); p.shape([(19, 8), (21, 3), (22, 8)], W, line=X)
    p.shape([(8, 41), (8, 31), (11, 31), (11, 41), (7, 41)], M); p.shape([(13, 41), (13, 31), (16, 31), (16, 41), (17, 41)], D); p.box(8, 35, 3, 1, L); p.box(13, 35, 3, 1, M)
    p.shape([(6, 18), (17, 18), (18, 23), (15, 29), (16, 32), (7, 32), (8, 29), (5, 23)], M); p.fill([(13, 19), (17, 19), (17, 23), (14, 29), (15, 32), (12, 32)], D); p.path([(7, 20), (8, 24)], W); p.box(8, 29, 8, 1, X); p.dots(G, (11, 30))
    p.shape([(3, 24), (3, 20), (6, 17), (8, 20), (6, 24), (6, 30), (4, 31)], L); p.shape([(16, 20), (18, 17), (20, 20), (20, 27), (18, 28)], M)
    p.shape([(7, 16), (7, 9), (9, 6), (14, 6), (16, 9), (16, 16), (13, 18), (10, 18)], L); p.fill([(13, 7), (15, 9), (15, 16), (12, 17)], M); p.box(8, 11, 8, 2, K); p.dots(X, (9, 15), (11, 15))
    p.limb([(11, 5), (14, 2), (18, 3), (19, 6)], 4, 2, (R, RD))
    return p


def door():
    """Painted on, or with a wall behind it."""
    p = Draw(28, 44)
    p.shape([(1, 43), (1, 9), (5, 4), (11, 1), (16, 1), (22, 4), (26, 9), (26, 43)], M, top=X); p.path([(2, 10), (6, 5), (12, 2)], L); p.box(2, 10, 1, 32, L)
    p.shape([(5, 43), (5, 11), (9, 7), (18, 7), (22, 11), (22, 43)], D)
    for x in (8, 15):
        p.box(x, 14, 5, 10, X); p.box(x, 28, 5, 11, X); p.box(x + 4, 15, 1, 9, M); p.box(x + 4, 29, 1, 10, M)
    p.dots(G, (20, 26), (20, 27), (19, 26)); p.box(6, 42, 16, 1, GD); p.shape([(12, 3), (15, 3), (15, 6), (13, 7), (12, 6)], W, line=X)
    return p


def cupboard():
    """The good plates. One's been glued."""
    p = Draw(32, 44)
    p.slab(3, 5, 26, 24, M); p.box(4, 6, 1, 21, L); p.box(6, 9, 20, 18, K); p.box(6, 17, 20, 2, L)
    p.shape([(1, 6), (4, 3), (12, 2), (16, 0), (20, 2), (28, 3), (30, 6)], L, top=X); p.box(2, 6, 28, 1, M)
    p.oval(7, 10, 7, 7, W, line=None); p.dots(L, (10, 13), (9, 12), (11, 14)); p.oval(16, 10, 7, 7, L, line=None); p.path([(17, 11), (19, 13), (18, 16)], K)
    p.box(7, 22, 3, 5, W); p.box(11, 22, 3, 5, W); p.box(9, 23, 1, 4, L); p.box(13, 23, 1, 4, L); p.shape([(18, 26), (17, 23), (23, 23), (22, 26)], R, line=None)
    p.slab(0, 27, 32, 5, L); p.box(1, 30, 30, 1, M); p.slab(2, 31, 28, 12, M); p.box(5, 34, 9, 6, D); p.box(18, 34, 9, 6, D); p.dots(W, (13, 37), (18, 37)); p.fill([(14, 31), (18, 31), (18, 37), (16, 38), (14, 36)], W); p.box(14, 34, 4, 1, R)
    p.box(4, 43, 4, 1, K); p.box(24, 43, 4, 1, K)
    return p


def barrel():
    p = Draw(24, 26)
    p.shape([(4, 6), (2, 11), (2, 17), (4, 23), (19, 23), (21, 17), (21, 11), (19, 6)], M); p.fill([(16, 6), (19, 6), (21, 11), (21, 17), (19, 23), (16, 23)], D); p.box(5, 8, 1, 14, L)
    p.path([(10, 8), (9, 14), (10, 22)], D); p.box(2, 10, 20, 2, X); p.box(2, 18, 20, 2, X); p.box(4, 10, 4, 1, L); p.box(4, 18, 4, 1, L)
    p.oval(4, 2, 16, 6, L, top=X); p.oval(7, 3, 10, 3, M, line=None); p.box(12, 14, 2, 2, G); p.dots(GD, (14, 15), (13, 16))
    return p


def sofa():
    """It has had a nap taken on it."""
    p = Draw(46, 28)
    p.shape([(6, 18), (6, 8), (10, 4), (17, 3), (23, 5), (30, 3), (37, 4), (40, 9), (40, 18)], R, top=RD); p.fill([(32, 4), (37, 5), (40, 9), (40, 18), (35, 18), (36, 10)], RD); p.dots(RD, (14, 9), (23, 10), (31, 9), (19, 7), (27, 7))
    p.slab(6, 14, 18, 7, R); p.slab(23, 14, 18, 7, R); p.box(7, 19, 16, 1, RD); p.box(24, 19, 16, 1, RD)
    p.slab(4, 20, 38, 6, M); p.box(8, 21, 30, 1, L)
    for x in (1, 38):
        p.shape([(x + 1, 25), (x, 14), (x + 2, 11), (x + 5, 11), (x + 7, 14), (x + 6, 25)], M); p.oval(x + 1, 12, 5, 5, L, line=None); p.dots(D, (x + 3, 14))
    p.shape([(9, 14), (12, 7), (18, 9), (16, 16)], L); p.path([(12, 9), (15, 14)], M); p.box(27, 13, 8, 4, W); p.box(27, 15, 8, 1, L); p.box(6, 26, 3, 2, K); p.box(36, 26, 3, 2, K)
    return p


def coats():
    """Everybody's, and a hat."""
    p = Draw(26, 44)
    p.box(12, 4, 2, 37, M); p.box(13, 4, 1, 37, D); p.path([(12, 39), (6, 43)], D); p.path([(13, 39), (20, 43)], D); p.path([(12, 40), (13, 43)], M); p.dots(L, (12, 2), (13, 2), (12, 3), (13, 3))
    p.path([(6, 8), (12, 10)], M); p.path([(20, 8), (14, 10)], M)
    p.shape([(3, 11), (6, 8), (10, 10), (11, 20), (10, 28), (3, 27), (1, 19)], R, line=K); p.fill([(8, 10), (10, 11), (11, 20), (10, 28), (7, 27)], RD); p.path([(4, 13), (4, 20)], W)
    p.shape([(15, 11), (19, 8), (23, 11), (24, 21), (23, 31), (15, 30), (14, 20)], M, line=K); p.fill([(20, 10), (23, 12), (24, 21), (23, 31), (19, 30)], D); p.dots(L, (17, 15), (17, 19)); p.box(20, 23, 3, 3, L)
    p.shape([(15, 8), (17, 7), (17, 3), (22, 3), (22, 7), (24, 8)], X, line=K); p.box(17, 6, 6, 1, RD)
    return p


def globe():
    p = Draw(24, 32)
    p.limb([(5, 5), (2, 12), (6, 20), (13, 22)], 2, 2, (G, GD), line=K)
    p.box(11, 22, 3, 5, M); p.shape([(6, 30), (8, 27), (16, 27), (18, 30)], M); p.box(9, 27, 7, 1, L)
    p.oval(5, 2, 17, 17, D); p.oval(5, 2, 14, 14, M, line=None); p.fill([(9, 5), (13, 4), (14, 8), (11, 12), (8, 9)], R); p.fill([(16, 10), (20, 9), (19, 14), (17, 14)], RD); p.path([(10, 7), (12, 9)], W); p.path([(12, 7), (10, 9)], W); p.dots(W, (7, 6), (8, 5))
    return p


def candles():
    """Three. One's only pretending."""
    p = Draw(24, 36)
    p.box(11, 12, 2, 20, M); p.box(12, 12, 1, 20, D); p.shape([(6, 34), (8, 31), (15, 31), (17, 34)], M); p.box(9, 31, 6, 1, L); p.slab(9, 21, 6, 4, L)
    p.path([(4, 13), (5, 17), (11, 19)], M); p.path([(19, 13), (18, 17), (12, 19)], D)
    for x, y in ((2, 13), (9, 11), (17, 14)):
        p.slab(x - 1, y, 7, 3, L); p.box(x + 1, y - 6, 3, 6, W); p.box(x + 3, y - 5, 1, 5, L)
    p.dots(G, (4, 5), (4, 4), (11, 3), (11, 2), (12, 3)); p.dots(R, (4, 3), (11, 1)); p.path([(19, 6), (20, 4), (19, 2)], FAINT)
    return p


def seat():
    """Low in the back. It's been sat in by one kind of person only."""
    p = Draw(17, 24)
    p.shape([(3, 14), (2, 6), (4, 2), (7, 1), (11, 2), (13, 6), (13, 14)], M, top=X); p.shape([(5, 14), (5, 7), (7, 4), (10, 5), (11, 7), (11, 14)], R, line=None); p.fill([(9, 5), (11, 7), (11, 14), (9, 14)], RD); p.path([(3, 6), (5, 3)], L)
    p.shape([(2, 14), (14, 14), (15, 18), (1, 18)], R, line=K); p.box(2, 17, 13, 1, RD); p.box(2, 19, 3, 4, D); p.box(12, 19, 3, 4, D); p.dots(K, (2, 23), (3, 23), (4, 23), (12, 23), (13, 23), (14, 23))
    return p


def longtable():
    """Seven places."""
    p = Draw(180, 36); q = random.Random(5)
    for x in (12, 62, 114, 164):
        p.shape([(x, 24), (x + 6, 24), (x + 5, 30), (x + 7, 34), (x - 1, 34), (x + 1, 30)], D)
    hem = [(178 - i, 25 + round(1.6 * math.sin(i * .23) + 1.2 * math.sin(i * .61 + 1))) for i in range(0, 177, 3)]
    p.shape([(3, 9), (176, 9), (178, 16), *hem, (1, 16)], L); p.fill([(3, 9), (176, 9), (177, 15), (2, 15)], W)
    for x in range(8, 176, 13):
        x += q.randrange(5); p.path([(x, 17), (x - 1, 23)], M)
    p.box(3, 16, 174, 1, M)
    for i in range(7):
        x = 90 + (i - 3) * 26.667
        p.oval(round(x) - 6, 11, 12, 4, L, line=None); p.box(round(x) - 3, 12, 6, 1, M)
    return p


def longtop():
    """What stands on it till dinner's served."""
    p = Draw(180, 36)
    p.shape([(43, 10), (45, 6), (50, 4), (56, 6), (58, 10)], G, line=GD); p.box(47, 6, 3, 1, W); p.box(41, 10, 20, 1, D)
    p.shape([(97, 10), (98, 5), (108, 5), (109, 10)], R, line=RD); p.fill([(97, 5), (100, 2), (106, 2), (109, 5), (108, 7), (105, 6), (102, 8), (99, 6)], W); p.box(95, 10, 17, 1, D); p.dots(RD, (103, 1), (103, 2))
    for x in (24, 131):
        p.box(x, 3, 2, 7, W); p.dots(G, (x, 1), (x, 0), (x + 1, 1)); p.box(x - 2, 10, 6, 1, D)
    p.shape([(147, 10), (145, 6), (156, 6), (154, 10)], M, line=X)
    for x, y in ((147, 4), (150, 3), (153, 4)):
        p.oval(x - 1, y - 1, 3, 3, RD if x != 150 else R, line=None)
    return p


def roundtable():
    p = Draw(48, 28)
    p.shape([(21, 17), (26, 17), (27, 23), (33, 26), (14, 26), (20, 23)], D); p.oval(1, 6, 46, 15, M); p.oval(1, 5, 46, 13, L, line=None); p.oval(10, 7, 28, 9, W, line=None); p.oval(14, 9, 20, 5, R, line=None); p.oval(16, 10, 16, 3, W, line=None)
    p.shape([(20, 11), (19, 6), (21, 4), (26, 4), (28, 6), (27, 11)], D, line=K); p.dots(L, (21, 6), (21, 7)); p.box(21, 2, 5, 2, M); p.path([(28, 6), (30, 5)], D)
    p.oval(9, 9, 5, 3, D, line=None); p.box(10, 9, 3, 1, W); p.oval(34, 8, 5, 3, D, line=None); p.box(35, 8, 3, 1, W)
    return p


def gate():
    """Two doors with a spoon through the handles."""
    p = Draw(28, 36)
    p.shape([(1, 35), (1, 10), (4, 5), (10, 1), (17, 1), (23, 5), (26, 10), (26, 35)], M, top=X); p.path([(2, 11), (5, 6), (11, 2)], L); p.shape([(4, 35), (4, 12), (8, 7), (13, 5), (19, 7), (23, 12), (23, 35)], D)
    p.box(13, 5, 1, 30, K)
    for x in (7, 16):
        p.box(x, 13, 5, 7, X); p.box(x, 25, 5, 8, X)
    p.box(5, 22, 15, 1, W); p.oval(19, 20, 5, 4, W, line=X); p.dots(G, (11, 21), (16, 21), (11, 23), (16, 23))
    return p


def smallchest(shut=True):
    p = Draw(17, 17)
    if shut:
        p.shape([(2, 8), (2, 4), (5, 2), (11, 2), (14, 4), (14, 8)], M, top=X); p.path([(3, 4), (6, 3), (10, 3)], L)
    else:
        p.shape([(2, 8), (2, 3), (5, 1), (11, 1), (14, 3), (14, 8)], D, top=X); p.fill([(4, 8), (4, 4), (12, 4), (12, 8)], K)
    p.slab(1, 7, 15, 10, M); p.box(2, 8, 13, 1, K if shut else L); p.box(3, 8, 2, 8, L); p.box(12, 8, 2, 8, L); p.box(7, 8, 3, 4, G if shut else D); p.dots(K, (8, 10))
    return p


def leftovers():
    """What the King of the larder has got through since Monday."""
    p = Draw(44, 26)
    p.shape([(1, 25), (5, 18), (12, 14), (20, 11), (29, 14), (37, 19), (42, 25)], D); p.fill([(5, 20), (13, 15), (20, 12), (17, 18), (10, 25), (3, 25)], M)
    p.shape([(15, 14), (17, 5), (20, 7), (23, 4), (26, 8), (25, 15)], L); p.path([(20, 8), (21, 13)], M)
    p.path([(9, 17), (5, 9)], L); p.oval(3, 5, 4, 5, W, line=X); p.path([(33, 17), (37, 7)], L); p.oval(36, 3, 4, 5, L, line=X)
    for x, y in ((9, 21), (22, 19), (32, 22)):
        p.box(x, y, 5, 2, W); p.dots(W, (x - 1, y - 1), (x - 1, y + 2), (x + 5, y - 1), (x + 5, y + 2))
    p.dots(R, (17, 23), (28, 17)); p.box(37, 23, 2, 2, G)
    return p


def easel():
    """LOT 9. It's covered up. It moves."""
    p = Draw(28, 42)
    p.limb([(9, 24), (4, 40)], 2, 2, (M, D)); p.limb([(18, 24), (23, 40)], 2, 2, (M, D)); p.box(13, 1, 2, 6, D)
    p.shape([(2, 9), (8, 5), (19, 5), (25, 9), (25, 29), (22, 32), (18, 29), (14, 33), (9, 30), (5, 32), (2, 28)], R); p.fill([(17, 6), (25, 9), (25, 29), (22, 32), (18, 29), (19, 16)], RD); p.path([(8, 7), (7, 18), (9, 29)], RD); p.path([(4, 11), (3, 20)], W)
    p.slab(5, 33, 18, 7, W); p.art(8, 35, ['x..xxx.xxx.xx', 'x..x.x..x..xx', 'xx.xxx..x...x'], {'x': X})
    return p


def pillar():
    """A bedpost, big as a tree."""
    p = Draw(19, 50)
    p.shape([(5, 44), (5, 11), (13, 11), (13, 44)], M); p.box(6, 12, 2, 32, L); p.box(11, 12, 2, 32, D)
    p.slab(1, 43, 17, 7, M); p.box(2, 44, 15, 1, L); p.slab(2, 8, 14, 5, M); p.box(3, 9, 12, 1, L); p.oval(5, 1, 9, 8, L, top=X); p.dots(W, (7, 3), (8, 2)); p.fill([(11, 3), (13, 4), (12, 8), (9, 8)], M)
    for y in (20, 35):
        p.slab(3, y, 13, 4, M); p.box(4, y + 1, 6, 1, L)
    p.path([(8, 14), (10, 19)], RD); p.path([(7, 25), (11, 34)], RD)
    return p


def cushion():
    """A bit of it's coming out."""
    p = Draw(20, 15)
    p.shape([(2, 3), (6, 4), (12, 4), (17, 2), (16, 7), (17, 12), (11, 11), (6, 11), (1, 12), (3, 7)], R); p.fill([(16, 4), (16, 7), (17, 12), (11, 11), (3, 11), (12, 9)], RD); p.path([(7, 6), (10, 8)], RD); p.path([(10, 6), (7, 8)], RD); p.dots(W, (15, 10), (16, 9), (17, 10), (16, 11), (15, 13))
    return p


def feather(i):
    p = Draw(6, 4)
    p.path([(0, 3), (2, 1), (5, 0)] if i else [(0, 0), (3, 1), (5, 3)], W); p.dots(L, (3, 2) if i else (2, 2))
    return p


def feet(other):
    """Where one of them has to stand."""
    p = Draw(16, 10)
    p.oval(0, 0, 16, 10, L if other else D, line=None); p.oval(1, 1, 14, 8, W if other else X, line=None); k = D if other else L
    for x in (4, 9):
        p.box(x, 2, 3, 3, k); p.box(x + (x == 4), 6, 2, 1, k)
    return p


def glass():
    """The mirror, end on: two lines, and what light it's got."""
    p = Draw(10, 158); q = random.Random(3)
    p.box(1, 0, 1, 158, LINE); p.box(8, 0, 1, 158, LINE); y = 4
    while y < 150:
        p.path([(2, y + 5), (7, y)], M if q.random() < .5 else FAINT); y += q.choice((4, 9, 17, 26))
    return p


def portrait(state):
    """A picture of an eye that's shut, about to open, open; or with a sheet over it."""
    p = Draw(34, 28)
    p.shape([(2, 3), (10, 2), (24, 2), (31, 3), (31, 24), (22, 25), (9, 25), (2, 24)], GD); p.shape([(5, 6), (28, 6), (28, 21), (5, 21)], X, line=K); p.dots(G, (3, 4), (30, 4), (3, 23), (30, 23), (4, 3), (29, 3))
    if state == 3:
        p.shape([(1, 2), (12, 1), (32, 2), (31, 14), (32, 25), (26, 23), (20, 26), (13, 23), (6, 26), (1, 24)], W); p.path([(9, 4), (8, 14), (9, 23)], L); p.path([(20, 5), (21, 24)], L); p.fill([(26, 3), (32, 3), (31, 24), (27, 23)], L)
        return p
    lid = [(7, 14), (11, 9), (17, 7), (23, 9), (27, 14)]
    p.shape([*lid, (23, 18), (17, 20), (11, 18)], W if state else D, line=K)
    if state == 0:
        p.path([(8, 15), (12, 18), (17, 19), (22, 18), (26, 15)], K); p.dots(K, (10, 19), (14, 21), (20, 21), (24, 19))
    elif state == 1:
        p.fill([*lid, (22, 14), (12, 14)], D); p.box(8, 14, 19, 1, K)
    else:
        p.path([(9, 14), (11, 13)], R); p.path([(25, 15), (23, 15)], R)
    return p


def iris():
    p = Draw(8, 8)
    p.oval(0, 0, 8, 8, K, line=None); p.oval(1, 1, 6, 6, R, line=None); p.box(3, 3, 2, 2, K); p.dots(W, (2, 2))
    return p


DIGITS = ('.#. ##. .#. .#. ###', '### ..# ### #.. ###', '### ..# .## ..# ###', '#.# #.# ### ..# ..#', '### #.. ### ..# ###',
          '### #.. ### #.# ###', '### ..# ..# ..# ..#', '### #.# ### #.# ###', '### #.# ### ..# ###')


def card(n):
    """A bidding card, flat on the floor: 1 to 9, or its back."""
    p = Draw(12, 10)
    p.shape([(1, 1), (10, 1), (10, 8), (1, 8)], W if n else M, line=X)
    if n:
        for y, row in enumerate(DIGITS[n - 1].split()):
            for x, on in enumerate(row):
                if on == '#':
                    p.dots(X, (4 + x, 2 + y))
        p.box(2, 8, 8, 1, L); p.dots(R, (2, 2), (9, 2))
    else:
        p.path([(3, 3), (8, 6)], D); p.path([(8, 3), (3, 6)], D)
    return p


THINGS = dict(Bed=bed, Clock=clock, Bookcase=bookcase, Table=table, Chest=chest, Bench=bench, Pot=pot, Dresser=dresser, Stove=stove, Boxes=boxes, Statue=statue,
              Door=door, Cupboard=cupboard, Barrel=barrel, Sofa=sofa, Coats=coats, Globe=globe, Candles=candles, Seat=seat, LongTable=longtable, LongTop=longtop, RoundTable=roundtable, Leftovers=leftovers, Easel=easel, Pillar=pillar, **STAND, **VERSIONS)
FLAT = dict(Rug=rug, Window=window, Shelf=shelf, Picture=picture, Lantern=lantern, **HANG,
            Gate=gate, SmallChest=smallchest, SmallChestOpen=lambda: smallchest(False), Eye0=lambda: portrait(0), Eye1=lambda: portrait(1), Eye2=lambda: portrait(2), EyeCloth=lambda: portrait(3), Iris=iris,
            Cushion=cushion, Feather0=lambda: feather(0), Feather1=lambda: feather(1), Feet0=lambda: feet(False), Feet1=lambda: feet(True), Glass=glass)
# (Each on its own: a big room has two of them behind it, and no two rooms the same)
for i, f in enumerate([cut(far, 0, 92), cut(far, 172, 96), cut(far_clock, 0, 92), cut(far_clock, 176, 64), cut(far_bed, 10, 62), cut(far_bed, 80, 170), *FARS]):
    FLAT[f'Far{i}'] = f
for i in range(10):
    FLAT[f'Card{i}'] = lambda i=i: card(i)
for i in range(3):
    FLAT[f'Star{i}'] = lambda i=i: star(4 + i % 2, 11 + i)


def make():
    done = {n: filled(f(), *INSIDE[n]) if n in INSIDE else f() for n, f in FLAT.items()}
    for name, f in THINGS.items():
        p = f(); two = Draw(p.w * 2, p.h)
        two.p.paste(p.p); two.p.paste(lines(p).p, p.w)
        done[name] = two
    return done


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    art = make()
    for name, p in art.items():
        assert len(colours(p.p.im)) <= 13, f'{name}: {len(colours(p.p.im))} colours'
        big(p.p.im).save(f'{OUT}/{name}.png')
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (430, 430), (0, 0, 0, 255)); x = y = 3; tall = 0
        for name, p in sorted(art.items(), key=lambda a: -a[1].h):
            if name[:3] == 'Far' or name == 'Glass':
                continue
            im = p.p.im.crop((0, 0, p.w // 2, p.h)) if name in THINGS else p.p.im
            if x + im.width > 427:
                x, y, tall = 3, y + tall + 4, 0
            if name in THINGS:
                ImageDraw.Draw(out).rectangle([x - 1, y + im.height // 2, x + im.width, y + im.height + 1], fill=c('#7a72ab'))
            out.alpha_composite(im, (x, y)); x += im.width + 4; tall = max(tall, im.height)
        out.resize((1720, 1720), 0).save(sys.argv[1])
