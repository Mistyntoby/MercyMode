"""
The big things in Cold Storage's rooms (DarkWorld/Tiles/Cold/*.png), drawn the way tools/art/house_things.py says: one
pixel is one map pixel, saved at 2x. A freezer: one family of blue, a dusty pink for the second, and cream for what's
written on.

Pieces that stand in a room are two pictures side by side, as they are and only their lines (RoomPiece wants both).

  python3 tools/art/cold_things.py [preview.png]
"""
import math, os, random, sys
from darkart import *
import house_things as house

FLOOR = '#6d87a6'
W, L, M, D, X = '#ecf7ff', '#a9d3ee', '#6fa3d2', '#446a9c', '#2c4673'
R, RD = '#d597b3', '#875b84'                            # wool, string, her room
G, GD = '#e6cfae', '#957f86'                            # paper
O, K = '#1d2d52', '#090f1f'
LINE, FAINT, FAINT2 = '#8bb0d8', '#3a5480', '#263a5e'
GHOST = '#4f709f'
WD, WL = '#7d5a68', '#b48a86'                            # wood, where the wrapping stops
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/Cold')


def shape(p, pts, fill, line=O, smooth=False, foot=K):
    house.shape(p, pts, fill, line, smooth, foot)


def slab(p, x, y, w, h, fill, line=O, foot=K):
    house.slab(p, x, y, w, h, fill, line, foot)


dots, runs = house.dots, house.runs
wob = house.wob


def ice(p, x, y, w, h, lean=3):
    """A block of it: a pale lid, a blue front, and room in the middle for whatever got caught."""
    shape(p, [(x, y + lean), (x + 2, y), (x + w - 3, y), (x + w - 1, y + lean), (x + w - 1, y + h - 1), (x, y + h - 1)], M)
    p.poly([(x + 1, y + lean), (x + 3, y + 1), (x + w - 4, y + 1), (x + w - 2, y + lean)], W)
    p.rect(x + 1, y + lean + 1, w - 2, 1, L); p.rect(x + 1, y + lean + 2, 2, h - lean - 5, L); p.rect(x + w - 3, y + lean + 3, 2, h - lean - 4, D); p.rect(x + 3, y + h - 3, w - 6, 2, D)


# ---------------------------------------------------------------- small things for shelves: (width, height, how)

def s_fish(p, x, y):
    ice(p, x, y, 19, 15); p.art(x + 3, y + 6, ['...kkkk...', 'k.kWWWWkk.', 'kkWWWWkWWk', 'k.kLLLLLk.', '...kkkk...'], {'k': X, 'W': W, 'L': L})


def s_box(p, x, y):
    shape(p, [(x, y + 3), (x + 2, y), (x + 15, y), (x + 17, y + 3), (x + 17, y + 13), (x, y + 13)], D); p.poly([(x + 1, y + 3), (x + 3, y + 1), (x + 14, y + 1), (x + 16, y + 3)], M)
    p.rect(x + 7, y + 1, 3, 5, G); p.rect(x + 2, y + 7, 5, 4, G); runs(p, GD, (x + 3, y + 8, 3), (x + 3, y + 10, 2)); runs(p, X, (x + 10, y + 11, 6))


def s_hat(p, x, y):
    shape(p, [(x + 3, y + 1), (x + 12, y), (x + 11, y + 10), (x + 4, y + 10)], X); p.rect(x + 5, y + 2, 1, 5, D); p.rect(x + 4, y + 8, 8, 2, RD); shape(p, [(x, y + 11), (x + 15, y + 11), (x + 13, y + 13), (x + 2, y + 13)], X); runs(p, D, (x + 2, y + 11, 8))


def s_jar(p, x, y):
    shape(p, [(x + 1, y + 4), (x + 11, y + 4), (x + 12, y + 7), (x + 12, y + 18), (x, y + 18), (x, y + 7)], X, line=LINE)
    for i, h in ((2, 9), (5, 11), (8, 8)):
        p.poly([(x + i, y + 17 - h), (x + i + 2, y + 17 - h), (x + i + 1, y + 17)], G); p.dot(x + i + 2, y + 18 - h, GD); p.dot(x + i + 1, y + 16 - h, M)
    slab(p, x + 1, y, 11, 5, M); runs(p, L, (x + 2, y + 1, 7)); p.rect(x + 2, y + 9, 1, 5, L)


def s_scarf(p, x, y):
    shape(p, [(x + 1, y + 1), (x + 14, y), (x + 16, y + 4), (x + 15, y + 9), (x + 1, y + 9), (x, y + 5)], R); p.poly([(x + 1, y + 5), (x + 15, y + 5), (x + 15, y + 8), (x + 1, y + 8)], RD)
    for i in (3, 8, 12):
        p.rect(x + i, y + 1, 2, 4, W); p.rect(x + i, y + 5, 2, 3, L)
    p.rect(x + 15, y + 9, 1, 3, RD); p.dot(x + 13, y + 10, RD)


def s_snow(p, x, y):
    for a, b in ((0, 7), (8, 8), (4, 0)):
        shape(p, [(x + a, y + b + 3), (x + a + 2, y + b), (x + a + 6, y + b), (x + a + 8, y + b + 3), (x + a + 7, y + b + 7), (x + a + 1, y + b + 7)], W); p.poly([(x + a + 1, y + b + 5), (x + a + 7, y + b + 4), (x + a + 6, y + b + 6), (x + a + 2, y + b + 6)], L)


def s_bag(p, x, y):
    shape(p, [(x + 2, y + 6), (x + 6, y + 4), (x + 12, y + 5), (x + 15, y + 11), (x + 14, y + 19), (x + 1, y + 19), (x, y + 11)], L); p.poly([(x + 9, y + 6), (x + 13, y + 7), (x + 14, y + 12), (x + 13, y + 18), (x + 8, y + 18)], M)
    shape(p, [(x + 4, y + 3), (x + 3, y), (x + 7, y + 1), (x + 11, y), (x + 10, y + 4)], L); p.rect(x + 4, y + 4, 7, 1, RD); p.rect(x + 3, y + 11, 6, 4, G); runs(p, GD, (x + 4, y + 12, 4))


def s_mitten(p, x, y):
    ice(p, x, y, 17, 19); p.art(x + 4, y + 6, ['..rrr..', '.rrrrr.', '.rrrrrr', '.rrrrrr', '.rrrrdr', '.rrrrd.', '.wwwww.', '.lllll.'], {'r': R, 'd': RD, 'w': W, 'l': L})


def s_coal(p, x, y):
    shape(p, [(x, y + 5), (x + 16, y + 5), (x + 14, y + 14), (x + 2, y + 14)], M); runs(p, L, (x + 1, y + 6, 13)); runs(p, D, (x + 3, y + 10, 10), (x + 3, y + 13, 11))
    for a, b in ((2, 2), (6, 0), (10, 2)):
        shape(p, [(x + a, y + b + 1), (x + a + 2, y + b), (x + a + 4, y + b + 1), (x + a + 4, y + b + 4), (x + a, y + b + 4)], X); p.dot(x + a + 1, y + b + 1, M)


def s_globe(p, x, y):
    p.ell(x, y, 15, 15, LINE); p.ell(x + 1, y + 1, 13, 13, X); p.poly([(x + 2, y + 10), (x + 6, y + 8), (x + 12, y + 10), (x + 10, y + 13), (x + 4, y + 13)], W); p.poly([(x + 5, y + 9), (x + 7, y + 3), (x + 10, y + 9)], M); dots(p, W, (x + 4, y + 4), (x + 11, y + 6), (x + 3, y + 7), (x + 9, y + 3)); slab(p, x + 1, y + 13, 13, 5, D); runs(p, M, (x + 3, y + 14, 8))


def s_boot(p, x, y):
    ice(p, x, y, 18, 18); p.art(x + 4, y + 5, ['ww....', 'kkk...', 'kkk...', 'kkk...', 'kkkkk.', 'kkkkkk', 'llllll'], {'w': W, 'k': X, 'l': L}); p.dot(x + 5, y + 7, D)


def s_files(p, x, y):
    for i, (h, a, b) in enumerate(((15, M, D), (17, RD, X), (14, L, M), (16, D, X))):
        slab(p, x + i * 5, y + 18 - h, 6, h, a); p.rect(x + i * 5 + 2, y + 21 - h, 2, 4, G if i != 2 else W); p.rect(x + i * 5 + 4, y + 20 - h, 1, h - 4, b)


SMALL = dict(fish=(s_fish, 19, 15), box=(s_box, 18, 14), hat=(s_hat, 16, 14), jar=(s_jar, 13, 19), scarf=(s_scarf, 17, 10), snow=(s_snow, 17, 16), bag=(s_bag, 16, 20), mitten=(s_mitten, 17, 19), coal=(s_coal, 17, 15), globe=(s_globe, 15, 18), boot=(s_boot, 18, 18), files=(s_files, 21, 19))


# ---------------------------------------------------------------- the racks

def rack(rows, seed):
    """Steel uprights, and shelves that have been bumped into. rows: what's on each shelf from the top; None leaves a bay open."""
    r = random.Random(seed)
    p = Pix(92, 126)
    # what's behind: braces, not all of them still up
    p.line([(8, 40), (82, 108)], FAINT2); p.line([(82, 42), (46, 74)], FAINT2); p.line([(8, 8), (40, 34)], FAINT2)
    foot = [38, 76, 114]
    for i, row in enumerate(rows):
        if row is None:
            continue
        y = foot[i]
        p.rect(6, y - 1, 80, 6, O); p.rect(7, y - 1, 78, 2, L); p.rect(7, y + 1, 78, 3, M); p.rect(6, y + 5, 80, 1, K)
        for x in range(14, 80, 13):
            p.rect(x + i, y + 2, 4, 1, D)
        # a price tag that isn't a price
        t = r.randint(16, 60); p.rect(t, y, 11, 5, G); runs(p, GD, (t + 2, y + 2, 6))
        # icicles
        for _ in range(3):
            x, n = r.randint(10, 80), r.randint(3, 8)
            p.rect(x, y + 5, 2, n - 2, L); p.rect(x, y + 3 + n, 1, 3, W)
    for i, row in enumerate(rows):
        if not row:
            continue
        kinds = [SMALL[n] for n in row]
        room = 74 - sum(k[1] for k in kinds)
        x = 9 + r.randint(0, max(0, min(5, room)))
        for k, (f, w, h) in enumerate(kinds):
            f(p, x, foot[i] - 1 - h)
            x += w + (r.randint(0, max(0, room // len(kinds) + 1)) if room > 0 else -1)
    for x in (2, 84):
        slab(p, x, 6 if x == 2 else 4, 6, 118, M); p.rect(x + 1, 8, 1, 112, L); p.rect(x + 4, 8, 1, 114, D)
        for y in range(14, 118, 9):
            p.dot(x + 2, y, X); p.dot(x + 3, y, X)
        slab(p, x - 1, 120, 8, 5, D)
    # snow on top of it
    shape(p, [(1, 8), (3, 4), (7, 3), (10, 7)], W); shape(p, [(82, 5), (85, 2), (89, 2), (91, 6)], W)
    return p


RACKS = [
    [('box', 'hat', 'jar', 'snow'), ('fish', 'mitten', 'files'), ('bag', 'coal', 'boot', 'jar')],
    [('scarf', 'globe', 'box'), ('bag', 'bag', 'jar', 'box'), ('files', 'fish', 'fish')],
    [('files', 'coal', 'hat'), ('snow', 'boot', 'scarf', 'jar'), ('box', 'mitten', 'bag', 'hat')],
]
BAYS = [
    [('hat', 'jar', 'box', 'globe'), None, ()],
    [('fish', 'bag', 'files'), None, ()],
    [('snow', 'scarf', 'coal', 'jar'), None, ()],
]


# ---------------------------------------------------------------- the player's own things, wrapped

def tag(p, x, y):
    p.line([(x + 3, y - 4), (x + 4, y)], RD); shape(p, [(x, y + 3), (x + 3, y), (x + 12, y + 1), (x + 12, y + 8), (x, y + 8)], G); runs(p, GD, (x + 3, y + 3, 7), (x + 2, y + 5, 5), (x + 2, y + 6, 8))


def string(p, *lines):
    for pts in lines:
        p.line(pts, RD); p.line([(x, y - 1) for x, y in pts[:2]], R)


def bow(p, x, y):
    p.art(x - 4, y - 3, ['rr...rr', 'rRr.rRr', '.rrRrr.', '..rRr..', '.r...r.', 'r.....r'], {'r': RD, 'R': R})


def wrap_seat():
    p = Pix(48, 72)
    # its back and its feet, out in the cold
    slab(p, 9, 0, 5, 14, WD); p.rect(10, 1, 2, 11, WL); slab(p, 24, 1, 5, 14, WD); p.rect(25, 2, 2, 11, WL); slab(p, 12, 3, 14, 4, WD); runs(p, WL, (14, 4, 9))
    slab(p, 9, 56, 5, 15, WD); p.rect(10, 57, 2, 12, WL); slab(p, 34, 56, 5, 15, WD); p.rect(35, 57, 2, 12, WL)
    shape(p, [(7, 14), (13, 11), (25, 12), (31, 15), (30, 32), (40, 35), (43, 41), (42, 62), (37, 60), (33, 63), (27, 60), (20, 64), (14, 61), (8, 63), (6, 50), (8, 30)], L)
    p.poly([(9, 15), (14, 12), (22, 13), (18, 18), (17, 30), (10, 34)], W); p.poly([(27, 14), (29, 16), (29, 32), (24, 34)], M); p.poly([(9, 41), (41, 42), (41, 60), (37, 58), (33, 61), (27, 58), (20, 62), (14, 59), (9, 60)], M); p.poly([(10, 37), (28, 34), (39, 37), (40, 41), (10, 41)], W)
    for a in ([(14, 43), (13, 51), (15, 58)], [(24, 44), (26, 56)], [(35, 43), (34, 52)]):
        p.line(a, D)
    string(p, [(8, 21), (19, 23), (30, 20)], [(20, 34), (19, 48), (21, 61)], [(7, 48), (22, 51), (42, 47)]); bow(p, 20, 49); tag(p, 32, 24)
    return p


def wrap_table():
    p = Pix(72, 62)
    slab(p, 8, 34, 6, 27, WD); p.rect(9, 35, 2, 24, WL); slab(p, 56, 34, 6, 27, WD); p.rect(57, 35, 2, 24, WL)
    shape(p, [(3, 17), (10, 12), (62, 12), (69, 17), (68, 27), (66, 38), (60, 35), (55, 40), (50, 34), (40, 31), (30, 33), (21, 32), (17, 40), (12, 36), (6, 39), (4, 27)], L)
    p.poly([(4, 17), (11, 13), (61, 13), (67, 17), (60, 19), (11, 20)], W); p.poly([(5, 28), (66, 27), (65, 36), (60, 33), (56, 37), (51, 32), (40, 29), (30, 31), (20, 30), (17, 37), (12, 34), (7, 36)], M)
    for a in ([(26, 22), (28, 29)], [(45, 22), (44, 28)]):
        p.line(a, D)
    # something was still on it
    shape(p, [(24, 14), (25, 6), (29, 2), (34, 2), (38, 7), (39, 14)], L); p.poly([(26, 12), (27, 6), (30, 3), (32, 4), (30, 12)], W); p.line([(36, 6), (37, 12)], M)
    string(p, [(20, 13), (19, 22), (20, 31)], [(50, 13), (52, 22), (51, 32)], [(4, 23), (34, 26), (68, 22)]); bow(p, 35, 25); tag(p, 53, 29)
    return p


def wrap_bed():
    """A bed, as far as the paper went: the pillow's out at one end and the feet are out underneath."""
    p = Pix(84, 62)
    for x in (3, 73):
        slab(p, x, 44 if x > 9 else 14, 7, 17 if x > 9 else 47, WD); p.rect(x + 1, 46, 2, 13, WL)
    slab(p, 2, 6, 9, 9, WD); p.rect(3, 7, 4, 3, WL); p.rect(4, 16, 2, 28, WL); slab(p, 9, 42, 66, 7, WD); runs(p, WL, (12, 43, 60))
    # the pillow, out in the cold
    shape(p, [(10, 22), (13, 16), (28, 14), (34, 18), (34, 30), (28, 33), (12, 32)], W); p.poly([(13, 30), (31, 28), (32, 30), (27, 32), (13, 31)], L); p.line([(15, 19), (17, 27)], R); p.line([(21, 17), (23, 27)], R); dots(p, L, (12, 17), (11, 31))
    # and everything else done up
    shape(p, [(26, 24), (32, 19), (40, 22), (66, 21), (76, 18), (81, 24), (80, 46), (74, 43), (68, 48), (56, 44), (44, 48), (34, 44), (26, 47), (24, 36)], L)
    p.poly([(28, 24), (33, 20), (40, 24), (66, 23), (76, 20), (79, 25), (60, 29), (30, 29)], W); p.poly([(27, 35), (80, 33), (79, 44), (74, 41), (68, 46), (56, 42), (44, 46), (34, 42), (27, 45)], M)
    for a in ([(35, 33), (33, 41)], [(50, 32), (51, 42)], [(64, 31), (67, 45)], [(76, 23), (74, 33)]):
        p.line(a, D)
    string(p, [(42, 22), (42, 34), (44, 46)], [(25, 36), (50, 38), (80, 34)]); bow(p, 42, 37); tag(p, 58, 24); return p


def wrap_clock():
    p = Pix(38, 78)
    slab(p, 7, 64, 6, 13, WD); p.rect(8, 65, 2, 10, WL); slab(p, 25, 64, 6, 13, WD); p.rect(26, 65, 2, 10, WL)
    shape(p, [(8, 13), (13, 6), (19, 2), (25, 6), (30, 13), (30, 25), (26, 29), (26, 51), (31, 55), (32, 69), (25, 67), (19, 70), (12, 67), (6, 69), (7, 55), (12, 51), (12, 29), (8, 25)], L)
    p.poly([(9, 14), (14, 7), (19, 4), (18, 12), (13, 24), (9, 24)], W); p.poly([(22, 30), (25, 29), (25, 52), (30, 56), (31, 67), (25, 65), (20, 68), (20, 54)], M); p.poly([(26, 14), (29, 14), (29, 24), (25, 27)], M)
    p.line([(14, 32), (15, 48)], D); p.line([(11, 58), (12, 64)], D); p.ell(11, 8, 17, 17, O); p.ell(12, 9, 15, 15, WD); p.ell(13, 10, 13, 13, G); p.line([(19, 16), (19, 12)], K); p.line([(19, 16), (22, 18)], K); dots(p, GD, (19, 11), (24, 16), (19, 21), (14, 16))
    string(p, [(12, 33), (19, 35), (26, 33)], [(12, 46), (19, 48), (26, 46)], [(19, 23), (18, 40), (19, 68)]); bow(p, 19, 34); tag(p, 23, 38)
    return p


def wrap_chest():
    p = Pix(60, 54)
    slab(p, 4, 36, 52, 17, WD); runs(p, WL, (7, 48, 18), (33, 47, 15)); slab(p, 3, 45, 8, 8, D); slab(p, 49, 45, 8, 8, D)
    shape(p, [(4, 18), (8, 9), (17, 5), (42, 5), (51, 9), (55, 18), (56, 42), (50, 41), (45, 45), (30, 41), (16, 45), (10, 41), (3, 44)], L)
    p.poly([(6, 17), (10, 10), (18, 6), (40, 6), (44, 9), (20, 12), (12, 20)], W); p.poly([(5, 25), (55, 23), (55, 40), (50, 39), (45, 43), (30, 39), (16, 43), (10, 39), (5, 41)], M); runs(p, D, (7, 23, 18), (32, 22, 20))
    for a in ([(14, 27), (15, 38)], [(27, 27), (26, 35)], [(42, 26), (43, 38)]):
        p.line(a, D)
    string(p, [(18, 6), (16, 22), (17, 43)], [(42, 6), (44, 22), (43, 43)], [(4, 31), (30, 34), (55, 30)]); shape(p, [(25, 17), (34, 17), (35, 28), (30, 31), (24, 28)], G); p.rect(28, 20, 3, 3, K); p.rect(29, 22, 1, 4, K); bow(p, 17, 32); tag(p, 32, 12)
    return p


def wrap_books():
    p = Pix(56, 70)
    shape(p, [(5, 9), (9, 4), (46, 3), (51, 8), (50, 64), (43, 62), (36, 66), (22, 62), (13, 66), (4, 63)], L)
    p.poly([(6, 9), (10, 5), (46, 5), (49, 8), (30, 11), (8, 12)], W); p.poly([(32, 12), (49, 9), (49, 62), (43, 60), (36, 64), (32, 62)], M)
    # the shelves push through, and a few corners
    for y in (24, 42):
        p.line([(6, y), (28, y + 1), (49, y - 1)], M if y == 24 else D); p.line([(8, y + 2), (30, y + 3)], W)
    for x, y in ((11, 15), (16, 13), (22, 16), (12, 32), (20, 31), (25, 34), (14, 50), (22, 52)):
        p.line([(x, y), (x + 4, y), (x + 4, y + 6)], M)
    for x, y in ((36, 16), (42, 18), (38, 34), (40, 50)):
        p.line([(x, y), (x + 4, y), (x + 4, y + 5)], D)
    # some of them have got out
    p.rect(9, 43, 20, 15, K)
    for x, w, h, col in ((10, 4, 13, RD), (15, 3, 11, G), (19, 4, 14, WD)):
        p.rect(x, 58 - h, w, h, col); p.rect(x, 60 - h, w, 1, O)
    p.poly([(24, 57), (27, 45), (29, 46), (26, 57)], R); p.line([(8, 58), (30, 58)], W); p.line([(8, 42), (12, 44), (17, 42), (23, 45), (30, 43)], W)
    string(p, [(5, 34), (28, 38), (50, 33)], [(28, 5), (27, 34), (28, 63)]); bow(p, 28, 36); tag(p, 35, 38)
    return p


def wrap_lamp():
    p = Pix(36, 72)
    slab(p, 6, 60, 23, 11, WD); runs(p, WL, (8, 61, 17))
    slab(p, 15, 22, 6, 40, WD); p.rect(16, 24, 2, 36, WL)
    shape(p, [(9, 5), (13, 2), (22, 2), (26, 5), (32, 21), (29, 27), (25, 24), (22, 30), (21, 42), (17, 39), (14, 43), (14, 29), (10, 25), (6, 28), (3, 21)], L)
    p.poly([(10, 6), (14, 4), (17, 4), (12, 22), (5, 22)], W); p.poly([(22, 5), (25, 6), (30, 21), (28, 25), (21, 24)], M); p.line([(17, 28), (17, 38)], W)
    for a in ([(17, 10), (18, 20)]):
        p.line(a, D)
    string(p, [(5, 17), (17, 20), (30, 16)], [(14, 30), (20, 31)]); bow(p, 17, 30); tag(p, 21, 33)
    return p


def wrap_other():
    """Whatever it is, somebody wrapped it in a hurry."""
    p = Pix(60, 68)
    slab(p, 9, 50, 6, 17, WD); p.rect(10, 51, 2, 14, WL); slab(p, 42, 48, 6, 17, WD); p.rect(43, 49, 2, 14, WL)
    # and a handle, or a horn
    p.line([(44, 22), (52, 14), (55, 6)], O, 5); p.line([(44, 22), (52, 14), (55, 6)], G, 3); p.ell(51, 0, 8, 8, O); p.ell(52, 1, 6, 6, G); p.dot(54, 3, W)
    shape(p, [(4, 40), (8, 24), (17, 19), (16, 8), (23, 3), (30, 7), (31, 17), (43, 15), (49, 24), (47, 33), (52, 44), (50, 57), (42, 55), (35, 59), (22, 55), (12, 59), (3, 55)], L)
    p.poly([(6, 38), (10, 25), (19, 21), (18, 9), (23, 5), (25, 8), (23, 22), (13, 32), (11, 44)], W); p.poly([(33, 20), (43, 17), (47, 24), (45, 33), (50, 44), (49, 55), (42, 53), (35, 57), (30, 55), (34, 38)], M)
    for a in ([(27, 10), (28, 18)], [(16, 40), (14, 52)], [(24, 38), (25, 50)], [(40, 24), (38, 32)], [(43, 40), (42, 49)]):
        p.line(a, D)
    string(p, [(7, 30), (26, 34), (46, 29)], [(4, 46), (26, 49), (51, 45)], [(22, 18), (27, 34), (25, 56)]); bow(p, 26, 33); tag(p, 33, 37)
    return p


# ---------------------------------------------------------------- the dock

def roller():
    """The door the lorries come to. It hasn't been shut properly since the last one."""
    p = Pix(120, 106)
    slab(p, 0, 6, 12, 99, D); slab(p, 108, 6, 12, 99, D)
    for x in (2, 110):
        p.rect(x, 9, 2, 92, M)
        for y in range(14, 98, 12):
            p.poly([(x + 3, y), (x + 7, y - 4), (x + 7, y), (x + 3, y + 4)], G if y % 24 == 14 else GD)
    slab(p, 0, 0, 120, 13, M); runs(p, L, (3, 1, 113)); runs(p, D, (6, 9, 60), (74, 9, 38)); p.rect(41, 3, 38, 7, G); runs(p, GD, (44, 5, 13), (60, 5, 14), (47, 7, 24))
    p.rect(12, 13, 96, 92, K)
    for i, y in enumerate(range(14, 88, 8)):
        dent = 1 if i in (5, 6) else 0
        p.rect(13, y, 94, 7, M); p.rect(13, y, 94, 2, L); p.rect(13, y + 6, 94, 1, X)
        runs(p, D, (18 + i * 7 % 40, y + 4, 9 + i % 3 * 4), (68 + i * 5 % 21, y + 3, 7))
        if dent:
            p.poly([(70, y + 1), (84, y), (86, y + 5), (74, y + 6)], D); p.line([(71, y + 1), (83, y)], X)
    slab(p, 12, 86, 96, 6, D); runs(p, M, (15, 87, 88)); p.rect(52, 87, 14, 3, X); runs(p, L, (54, 87, 10))
    # light, and a drift that got in under it
    shape(p, [(13, 105), (20, 100), (33, 101), (47, 97), (62, 99), (70, 102), (88, 100), (97, 96), (107, 99), (107, 105)], W, line=None); p.poly([(18, 105), (34, 103), (49, 101), (63, 103), (90, 104), (106, 102), (106, 105)], L)
    dots(p, W, (25, 95), (58, 94), (80, 96), (93, 93))
    # a notice, held on with whatever was going
    shape(p, [(24, 28), (54, 26), (55, 52), (25, 54)], G); runs(p, GD, (28, 32, 21), (28, 36, 16), (29, 40, 20), (29, 44, 9)); p.rect(29, 48, 13, 1, RD); dots(p, RD, (26, 29), (52, 28), (27, 51)); p.poly([(50, 53), (55, 47), (55, 52)], W)
    for x, n in ((9, 9), (31, 5), (34, 11), (77, 7), (101, 12), (104, 6)):
        p.rect(x, 13, 2, n, L); p.rect(x, 13 + n, 1, 3, W)
    return p


def conveyor():
    """One very small parcel. The belt has noticed."""
    p = Pix(132, 48)
    for x in (10, 62, 112):
        slab(p, x, 26, 8, 21, D); p.rect(x + 1, 28, 2, 17, M)
    p.line([(18, 42), (62, 32)], X, 2); p.rect(8, 45, 13, 2, K)
    q = Pix(132, 48)
    shape(q, [(4, 10), (127, 10), (130, 15), (129, 22), (126, 25), (5, 25), (2, 22), (1, 15)], M)
    q.poly([(5, 11), (126, 11), (128, 15), (3, 15)], X)
    for x in range(8, 124, 9):
        q.line([(x, 11), (x - 1, 15)], D)
    runs(q, L, (3, 16, 125)); runs(q, D, (6, 23, 118))
    for x in range(8, 126, 13):
        q.ell(x, 17, 6, 6, X); q.ell(x + 1, 18, 3, 3, L)
    q.rect(24, 18, 13, 4, G); runs(q, GD, (26, 19, 9))
    # a glove somebody left on the end
    shape(q, [(112, 9), (115, 5), (123, 6), (124, 11), (114, 12)], RD); q.line([(114, 7), (118, 5)], R); q.rect(123, 7, 3, 5, W)
    for x in range(132):
        sag = round(11 * math.exp(-((x - 91) / 13) ** 2))
        p.im.alpha_composite(q.im.crop((x, 0, x + 1, 48 - sag)), (x, sag))
    p.line([(76, 45), (106, 45)], K)
    # HEAVY
    p.rect(86, 24, 10, 1, K); shape(p, [(87, 16), (95, 16), (95, 24), (87, 24)], G); p.rect(88, 17, 7, 2, W); p.line([(91, 16), (91, 24)], RD); dots(p, RD, (89, 14), (90, 15), (92, 15), (93, 14)); p.rect(93, 21, 2, 2, GD)
    # and the strain of it
    p.line([(79, 5), (81, 8)], LINE); p.line([(91, 3), (91, 7)], LINE); p.line([(103, 5), (101, 8)], LINE); return p


def thermometer():
    """The floor model."""
    p = Pix(34, 92)
    shape(p, [(4, 84), (9, 79), (25, 79), (30, 84), (30, 91), (4, 91)], D); p.poly([(5, 84), (10, 80), (24, 80), (29, 84)], M)
    shape(p, [(9, 5), (13, 1), (21, 1), (25, 5), (25, 82), (9, 82)], L); p.rect(10, 6, 2, 74, W); p.rect(23, 6, 2, 74, M)
    for i, y in enumerate(range(12, 62, 5)):
        p.rect(19, y, 5 if i % 3 == 0 else 3, 1, D)
    p.rect(14, 7, 4, 58, X); p.rect(15, 23, 2, 44, R); p.rect(15, 23, 1, 44, RD); p.ell(11, 63, 11, 12, RD); p.ell(12, 64, 8, 8, R); p.rect(13, 66, 2, 2, W)
    # where you're supposed to be, and where you are
    shape(p, [(24, 45), (33, 44), (33, 51), (25, 51)], G); runs(p, GD, (27, 47, 4), (27, 49, 5)); p.line([(1, 22), (9, 23)], RD); dots(p, RD, (7, 21), (7, 25)); p.rect(0, 14, 8, 6, G); runs(p, RD, (1, 16, 5), (2, 18, 3))
    return p


def pallet():
    """Blocks of ice on a pallet, three feet apart. Nearly."""
    p = Pix(68, 62)
    slab(p, 2, 52, 64, 5, D); runs(p, M, (4, 53, 58))
    for x in (4, 30, 56):
        slab(p, x, 56, 8, 5, X)
    ice(p, 4, 27, 26, 26, 5); ice(p, 38, 29, 25, 24, 5); ice(p, 19, 4, 27, 25, 5)
    p.art(24, 14, ['...kkkkk...', 'k.kWWWWWk..', 'kkWWWWWkWk.', 'kkWWWWWWWWk', 'k.kLLLLLkk.', '...kkkk....'], {'k': X, 'W': W, 'L': L})
    p.art(12, 38, ['.kk..kk.', 'kWWkkWWk', 'kWWWWWWk', '.kLLLLk.', '..kLLk..', '...kk...'], {'k': X, 'W': R, 'L': RD}); p.art(46, 40, ['kkkkkkk.', '.kkkkk..', '.kkkkk..', '.rrrrr..', 'kkkkkkkk'], {'k': X, 'r': RD})
    p.line([(8, 47), (12, 44)], L); p.line([(43, 33), (47, 31)], M); shape(p, [(28, 55), (31, 48), (37, 50), (38, 56)], W); p.rect(48, 52, 10, 5, G); runs(p, GD, (50, 54, 6))
    return p


# ---------------------------------------------------------------- queues

def turnstile():
    p = Pix(64, 62)
    for x in (2, 44):
        shape(p, [(x, 20), (x + 3, 15), (x + 14, 15), (x + 17, 20), (x + 17, 60), (x, 60)], M); p.poly([(x + 1, 20), (x + 4, 16), (x + 13, 16), (x + 16, 20)], L); p.rect(x + 1, 22, 2, 35, L); p.rect(x + 13, 22, 4, 37, D); runs(p, D, (x + 4, 52, 7), (x + 5, 55, 5)); p.rect(x + 4, 26, 8, 9, X)
    p.art(6, 28, ['..W..', '..W..', 'WWWWW', '.WWW.', '..W..'], {'W': W}); p.line([(49, 28), (54, 33)], R); p.line([(54, 28), (49, 33)], R)
    # the arms: they turn one way, one at a time
    p.ell(20, 28, 8, 9, D); p.ell(21, 29, 5, 5, L)
    for a, b in (((26, 33), (43, 33)), ((25, 35), (36, 49)), ((25, 30), (34, 17))):
        p.line([a, b], O, 5); p.line([a, b], L, 2); p.line([(a[0], a[1] + 1), (b[0], b[1] + 1)], M)
    shape(p, [(6, 14), (6, 2), (32, 1), (33, 12), (20, 13)], G); runs(p, GD, (9, 4, 19), (9, 7, 13), (9, 10, 17)); p.rect(48, 7, 8, 8, X); p.ell(49, 8, 6, 6, RD); dots(p, R, (50, 9), (51, 9)); p.rect(18, 13, 1, 4, D)
    return p


def block(n):
    """One of the queue. Somebody has got frozen things to stand in line."""
    p = Pix(20, 27)
    ice(p, 0, 0, 20, 26, 6)
    p.art(4, 10, [
        ['............', '...kkkkk....', 'k.kWWWWWk...', 'kkWWWWWkWk..', 'kkWWWWWWWWk.', 'k.kLLLLLk...', '...kkkk.....'],
        ['..kkkkkk....', '..kkkkkk....', '..kkkkkk....', '..rrrrrr....', '.kkkkkkkk...', '............', '..W.........'],
        ['...rrrr.....', '..rrrrrr....', '..rrrrrrr...', '..rrrrrrr...', '..rrrrrd....', '..WWWWWW....', '..LLLLLL....'],
        ['.WWW........', '.kkkk.......', '.kkkk.......', '.kkkkkk.....', '.kkkkkkkk...', '.WWWWWWWW...', '............'],
    ][n], {'k': X, 'W': W, 'L': L, 'r': R, 'd': RD})
    p.line([(3, 21), (6, 18)], L); dots(p, W, (15, 19), (16, 18))
    return p


def mark(lit):
    """Two feet painted on the floor: stand here."""
    p = Pix(20, 16)
    a = W if lit else '#8ea6c0'
    wob(p, [(3, 1), (16, 1), (19, 4), (19, 11), (16, 14), (3, 14), (0, 11), (0, 4), (3, 1)], a, 3)
    for x in (6, 11):
        p.rect(x, 4, 3, 5, a); p.rect(x, 10, 3, 2, a)
    dots(p, a, (5, 5), (14, 5))
    return p


def heart():
    """Drawn round two marks, in something pink. Then crossed out by somebody with a ruler."""
    p = Pix(62, 40)
    for s in (0, 1):
        wob(p, [(31 + s, 10), (24, 3 + s), (13, 2 + s), (4, 8), (3 + s, 17), (12, 27), (30, 37 - s)], R if not s else RD, 5 + s); wob(p, [(31 + s, 10), (39, 3 + s), (50, 2 + s), (58, 9), (58 - s, 18), (49, 28), (31, 37 - s)], R if not s else RD, 8 + s)
    return p


# ---------------------------------------------------------------- warm and cold

def fan(turn):
    p = Pix(70, 84)
    slab(p, 8, 70, 54, 13, D); runs(p, M, (10, 71, 48)); p.rect(18, 75, 14, 5, G); runs(p, GD, (20, 77, 9))
    p.ell(1, 2, 68, 70, O); p.ell(2, 3, 66, 67, M); p.ell(5, 5, 60, 62, L); p.ell(7, 8, 56, 57, K)
    import math
    for i in range(4):
        a = math.radians(i * 90 + turn * 30)
        at = lambda r, d: (35 + r * math.cos(a + d), 36 + r * math.sin(a + d))
        p.poly([at(6, 0), at(17, -.35), at(26, -.2), at(26, .35), at(15, .4)], D); p.line([at(17, -.33), at(26, -.18)], L); p.line([at(8, 0), at(22, .1)], X)
    p.ell(29, 30, 13, 13, O); p.ell(30, 31, 11, 11, M); p.ell(31, 32, 6, 5, L)
    # the cage in front of it, with a dent
    for r in (12, 21):
        p.d.arc([35 - r, 36 - r, 35 + r, 36 + r + (r == 21)], 20, 340, fill=c(LINE))
    for a, b in (((35, 9), (35, 29)), ((9, 37), (28, 37)), ((43, 37), (61, 35)), ((36, 44), (37, 63))):
        p.line([a, b], LINE)
    shape(p, [(4, 23), (10, 11), (22, 4), (31, 3), (22, 8), (13, 17), (9, 27)], W, line=None); dots(p, W, (52, 9), (56, 12), (60, 18))
    # ribbons, so you can see it's on
    for i, y in enumerate((60, 66)):
        p.line([(52, y), (57, y + (turn + i) % 3), (62, y - 1 + (turn * 2 + i) % 3), (68, y + (turn + 1) % 3)], R if i else RD)
    for x, n in ((14, 5), (20, 8), (47, 4)):
        p.rect(x, 69, 2, n, L); p.rect(x, 69 + n, 1, 2, W)
    return p


def warmback():
    """The back of an ice machine. Everything it takes out of the ice has to go somewhere."""
    p = Pix(66, 72)
    shape(p, [(3, 8), (7, 3), (58, 3), (62, 8), (62, 68), (3, 68)], RD); p.poly([(4, 8), (8, 4), (57, 4), (61, 8)], R)
    p.rect(9, 13, 47, 33, K)
    y = 15
    pts = [(12, 16)]
    for i in range(6):
        pts += [(52, 16 + i * 5), (52, 18 + i * 5)] if i % 2 == 0 else [(12, 16 + i * 5), (12, 18 + i * 5)]
    for i in range(6):
        p.rect(12, 16 + i * 5, 41, 2, G if i in (2, 3) else R); p.rect(12, 18 + i * 5, 41, 1, GD if i in (2, 3) else RD)
        p.rect(52 if i % 2 == 0 else 11, 16 + i * 5, 2, 7 if i < 5 else 3, R)
    p.rect(8, 50, 20, 9, G); runs(p, GD, (10, 52, 15), (10, 54, 11), (10, 56, 14)); p.ell(43, 50, 10, 10, X); p.line([(48, 55), (51, 52)], R); runs(p, X, (34, 63, 22))
    # the cushion somebody leans here with, and it shows
    shape(p, [(28, 66), (30, 57), (37, 55), (46, 57), (50, 55), (55, 58), (57, 67), (50, 70), (33, 70)], L); p.poly([(30, 65), (34, 63), (50, 64), (55, 62), (56, 67), (50, 69), (33, 69)], M); p.line([(38, 60), (43, 62), (47, 60)], D); dots(p, G, (40, 57), (33, 61), (52, 60))
    p.line([(4, 60), (1, 66), (2, 70)], X); return p


def icewall():
    """Ice right across the way."""
    p = Pix(24, 46)
    shape(p, [(1, 14), (4, 5), (9, 9), (12, 1), (17, 8), (20, 5), (22, 15), (22, 45), (1, 45)], M); p.poly([(2, 15), (4, 8), (8, 12), (12, 4), (13, 14), (8, 26), (6, 42), (2, 44)], L); p.line([(12, 4), (11, 15), (15, 24), (12, 36)], W); p.line([(18, 12), (17, 24), (20, 33)], D); p.poly([(14, 40), (21, 34), (21, 44), (12, 44)], D); dots(p, W, (5, 20), (6, 28), (17, 30)); return p


def curtain():
    """The strips that hang in a cold store's doorway. Frozen together."""
    p = Pix(24, 72)
    for i, x in enumerate((1, 8, 15)):
        n = 66 + (i * 5) % 4
        slab(p, x, 2, 8, n, M); p.rect(x + 1, 4, 2, n - 5, L); p.rect(x + 5, 8, 1, n - 14, D); p.line([(x + 3, 20 + i * 9), (x + 5, 27 + i * 9)], W)
    slab(p, 0, 0, 24, 5, D); runs(p, L, (2, 1, 19)); p.poly([(3, 68), (8, 60), (13, 66), (19, 61), (22, 69)], W); return p


def crack():
    p = Pix(20, 20)
    p.line([(3, 4), (8, 9), (7, 14), (12, 18)], W); p.line([(8, 9), (14, 7), (18, 3)], W); p.line([(7, 14), (2, 16)], L); p.line([(12, 8), (15, 13)], L); return p


# ---------------------------------------------------------------- her room

def hatstand():
    p = Pix(44, 94)
    p.line([(22, 24), (21, 84)], O, 5); p.line([(22, 24), (21, 84)], M, 3); p.line([(21, 26), (20, 84)], L)
    shape(p, [(20, 80), (24, 80), (35, 90), (31, 92), (22, 86), (11, 92), (7, 90)], D); p.line([(20, 82), (10, 90)], M)
    for pts in ([(22, 34), (13, 32), (8, 25)], [(22, 36), (31, 35), (37, 27)]):
        p.line(pts, O, 3); p.line(pts, M)
    # brushed today
    shape(p, [(11, 20), (33, 19), (39, 22), (34, 26), (10, 26), (4, 23)], X); p.line([(8, 22), (30, 21)], D)
    shape(p, [(13, 19), (12, 4), (17, 1), (28, 1), (32, 4), (31, 19)], X); p.poly([(14, 6), (17, 3), (19, 3), (18, 15), (15, 15)], D); p.rect(13, 14, 19, 5, RD); runs(p, R, (13, 15, 12)); dots(p, W, (28, 2), (29, 3), (24, 1), (25, 1), (26, 2), (33, 21), (34, 21))
    # and the brush, on a string
    p.line([(37, 27), (38, 40)], RD); slab(p, 35, 40, 7, 12, D); p.rect(36, 49, 5, 3, G); p.rect(37, 42, 2, 6, M)
    # a scarf as long as he was tall
    shape(p, [(6, 26), (11, 26), (12, 50), (10, 72), (4, 70), (6, 48)], R); p.poly([(9, 28), (11, 28), (11, 50), (9, 70), (7, 70), (9, 50)], RD)
    for y in (34, 44, 55, 64):
        p.rect(5, y, 7, 3, W)
    dots(p, R, (4, 72), (6, 73), (8, 74), (10, 73)); return p


def armchair():
    """It's turned to the bucket, and it's been sat in: the seat's worn at the front."""
    p = Pix(62, 70)
    for x in (9, 45):
        slab(p, x, 61, 6, 8, D)
    # its back, leaning away on the right
    shape(p, [(34, 44), (35, 18), (38, 8), (46, 2), (54, 3), (59, 10), (58, 34), (54, 62), (40, 62)], RD); p.poly([(36, 42), (37, 19), (40, 9), (46, 4), (50, 5), (44, 12), (42, 42)], R)
    for x, y in ((46, 14), (52, 12), (47, 24), (53, 22), (46, 34), (52, 32)):
        p.dot(x, y, X); p.dot(x + 1, y + 1, X)
    # the far arm, the seat, the near arm
    shape(p, [(5, 36), (8, 30), (15, 29), (34, 31), (34, 40), (6, 42)], RD); p.line([(9, 32), (32, 33)], R)
    shape(p, [(4, 43), (8, 39), (38, 38), (40, 50), (6, 51)], R); p.poly([(8, 42), (18, 41), (22, 44), (9, 46)], RD); p.line([(24, 41), (30, 40)], RD)
    shape(p, [(4, 50), (50, 48), (50, 63), (6, 63)], RD); runs(p, X, (10, 55, 11), (27, 58, 14)); p.line([(6, 52), (6, 61)], R)
    shape(p, [(6, 45), (9, 40), (17, 40), (48, 38), (52, 42), (51, 48), (17, 50), (17, 62), (8, 62)], R); p.ell(8, 42, 8, 7, RD); p.ell(10, 44, 4, 3, R); p.line([(20, 48), (50, 46)], RD); p.rect(15, 50, 2, 11, RD)
    # a blanket, knitted, and not finished
    shape(p, [(28, 37), (41, 36), (43, 55), (38, 53), (34, 57), (29, 53)], L)
    for y in (41, 47):
        p.line([(29, y), (42, y - 1)], M); p.line([(29, y + 2), (42, y + 1)], W)
    p.line([(33, 55), (41, 66)], G); p.line([(38, 53), (31, 66)], G); return p


def bucket():
    """On the best cushion in the house."""
    p = Pix(50, 60)
    shape(p, [(4, 53), (8, 46), (41, 46), (46, 53), (43, 58), (7, 58)], RD); p.poly([(6, 52), (10, 47), (40, 47), (44, 51), (30, 53), (12, 54)], R); dots(p, G, (3, 52), (2, 54), (3, 56), (47, 52), (48, 54), (47, 56)); p.line([(15, 55), (20, 56)], X)
    p.line(curve([(11, 24), (12, 9), (25, 3), (38, 9), (39, 24)]), O, 3); p.line(curve([(11, 24), (12, 9), (25, 3), (38, 9), (39, 24)]), L); slab(p, 20, 2, 11, 5, D)
    shape(p, [(9, 24), (41, 24), (37, 50), (32, 52), (18, 52), (13, 50)], M); p.poly([(10, 27), (17, 28), (19, 50), (14, 49)], L); p.poly([(33, 28), (40, 27), (36, 49), (31, 51)], D); p.line([(12, 34), (25, 37), (38, 34)], D); p.line([(13, 44), (25, 47), (36, 44)], D)
    shape(p, [(8, 23), (13, 19), (37, 19), (42, 23), (37, 27), (13, 27)], L); p.poly([(11, 23), (15, 21), (35, 21), (39, 23), (35, 25), (15, 25)], X); p.line([(14, 24), (25, 24)], D)
    # a carrot, two buttons
    p.poly([(23, 20), (27, 21), (31, 24), (26, 24)], G); p.line([(26, 24), (31, 24)], GD); dots(p, K, (18, 22), (19, 22), (34, 23), (35, 23)); p.rect(18, 34, 14, 8, G); runs(p, GD, (20, 36, 10), (20, 38, 7), (20, 40, 9)); return p


def heights():
    """A door frame with no door in it. Pencil marks all the way up, and one at the very bottom."""
    p = Pix(56, 108)
    p.rect(12, 12, 32, 95, K)
    for x in (3, 43):
        slab(p, x, 8, 10, 99, M); p.rect(x + 1, 10, 2, 94, L); p.rect(x + 7, 10, 2, 95, D)
    slab(p, 0, 2, 56, 9, M); runs(p, L, (2, 3, 51)); runs(p, D, (4, 8, 47))
    for i, y in enumerate((74, 63, 56, 44, 37, 28, 24)):
        p.rect(4, y, 5 + i % 3, 1, X); p.rect(4, y - 3, 3, 1, D)
    # the lowest one's in red, and gone over twice
    p.rect(4, 96, 9, 2, '#b8476a'); p.rect(4, 91, 1, 4, '#b8476a'); p.dot(6, 93, '#b8476a'); p.rect(8, 91, 1, 4, '#b8476a')
    # behind it, a cupboard's worth of small coats
    p.line([(13, 20), (42, 20)], FAINT); 
    for x, col, n in ((16, D, 24), (25, RD, 17), (33, X, 30)):
        shape(p, [(x, 25), (x + 3, 21), (x + 6, 25), (x + 8, 25 + n), (x - 1, 25 + n)], col); p.line([(x + 3, 26), (x + 3, 22 + n)], O)
    for x in (15, 23):
        p.art(x, 99, ['kkk...', 'kkk...', 'kkkkk.', 'kkkkkk'], {'k': D}); 
    p.rect(34, 98, 6, 6, G); dots(p, GD, (35, 100), (37, 102)); return p


def dresser():
    p = Pix(70, 78)
    # a mirror that's been turned round
    shape(p, [(18, 34), (17, 12), (22, 5), (32, 2), (43, 4), (49, 11), (49, 34)], D); p.poly([(21, 32), (20, 13), (25, 7), (32, 5), (41, 7), (45, 12), (45, 32)], X); p.line([(21, 32), (45, 9)], D); p.line([(20, 13), (44, 32)], D); p.rect(31, 17, 5, 4, G)
    shape(p, [(5, 36), (64, 36), (67, 40), (67, 43), (3, 43), (3, 40)], L); runs(p, W, (7, 37, 40)); runs(p, M, (5, 42, 60))
    shape(p, [(5, 44), (64, 44), (64, 72), (60, 76), (55, 72), (14, 72), (9, 76), (5, 72)], M)
    for y in (47, 59):
        for x, w in ((9, 24), (37, 23)):
            slab(p, x, y, w, 10, D); runs(p, M, (x + 2, y + 1, w - 5)); p.rect(x + w // 2 - 2, y + 4, 4, 2, L)
    # one's open: it's full of carrots, the good ones
    shape(p, [(35, 58), (61, 58), (62, 69), (34, 69)], M); runs(p, X, (37, 58, 23)); 
    for x in (39, 44, 50, 55):
        p.poly([(x, 59), (x + 2, 53), (x + 4, 59)], G); p.dot(x + 2, 52, M)
    p.rect(46, 63, 5, 2, L)
    # wool, needles, buttons in a dish, a very small mitten
    p.ell(8, 25, 12, 12, RD); p.line([(9, 29), (17, 33)], R); p.line([(11, 26), (18, 31)], R); p.line([(4, 19), (17, 32)], G); p.line([(20, 20), (10, 33)], G); p.line([(19, 35), (26, 38), (33, 36)], RD)
    shape(p, [(52, 32), (64, 32), (61, 37), (55, 37)], L); dots(p, K, (54, 31), (57, 30), (60, 31), (58, 31)); p.art(40, 30, ['.rr..', 'rrrr.', 'rrrrr', 'rrrr.', 'wwww.'], {'r': R, 'w': W}); return p


# ---------------------------------------------------------------- the machine room

def square(n):
    """She froze the bucket. They all come out square."""
    p = Pix(34, 58)
    lean = (0, 1, -1, 0)[n]
    ice(p, 2, 34, 30, 23, 5); ice(p, 5 + lean, 17, 24, 19, 4); ice(p, 8 + lean * 2, 3, 18, 16, 3)
    x = 8 + lean * 2
    if n != 3:
        dots(p, K, (x + 5, 10), (x + 5, 11), (x + 11, 10), (x + 11, 11)); p.poly([(x + 3, 12), (x + 8, 11), (x + 8, 14)], G); p.line([(x + 6, 16), (x + 10, 16)], X)
    else:
        # this one's face came out on the side
        dots(p, K, (x + 14, 8), (x + 14, 11)); p.poly([(x + 11, 9), (x + 16, 10), (x + 11, 12)], G)
    dots(p, K, (16 + lean, 25), (17 + lean, 30), (16, 43), (17, 48))
    if n == 0:
        shape(p, [(x + 3, 3), (x + 3, 0), (x + 14, 0), (x + 14, 3)], X); p.rect(x - 1, 3, 20, 2, X)
    if n == 1:
        shape(p, [(6, 19), (28, 18), (29, 22), (24, 23), (25, 33), (20, 33), (20, 23), (6, 23)], R); runs(p, RD, (7, 22, 16)); p.rect(20, 28, 5, 2, W)
    if n == 2:
        p.line([(4, 24), (0, 18), (1, 14)], GD); p.line([(0, 18), (-2, 16)], GD); p.line([(28, 26), (33, 30)], GD); p.rect(12, 41, 12, 7, G); runs(p, GD, (14, 43, 8), (14, 45, 6))
    if n == 3:
        p.line([(5, 38), (12, 45), (10, 53)], W); p.line([(12, 45), (19, 49)], W)
    return p


def works():
    """What she sits in front of: the whole wall is the machine."""
    p = Pix(262, 138)
    # tanks and pipes behind
    for x, w, y in ((8, 40, 22), (212, 44, 14)):
        shape(p, [(x, y + 10), (x + 5, y + 3), (x + w // 2, y), (x + w - 5, y + 3), (x + w, y + 10), (x + w, 134), (x, 134)], D); p.rect(x + 3, y + 10, 5, 118 - y, M); p.rect(x + w - 6, y + 10, 5, 122 - y, X)
        for i in range(3):
            p.rect(x, y + 28 + i * 27, w + 1, 3, X); dots(p, L, *[(x + 4 + j * 8, y + 29 + i * 27) for j in range(w // 8)])
    for pts in ([(47, 40), (66, 40), (66, 16), (110, 16)], [(48, 96), (62, 96)], [(212, 36), (196, 36), (196, 8), (150, 8), (150, 20)], [(212, 104), (200, 104)]):
        p.line(pts, O, 9); p.line(pts, M, 6); p.line([(x, y - 2) for x, y in pts], L, 1)
    for x, y in ((56, 40), (90, 16), (196, 22), (174, 8)):
        slab(p, x - 3, y - 6, 7, 13, D); p.rect(x - 2, y - 5, 2, 10, L)
    # the front of it: panels, and somebody has looked after them
    shape(p, [(60, 34), (66, 25), (196, 25), (203, 34), (203, 135), (60, 135)], M); p.poly([(61, 34), (67, 26), (195, 26), (202, 34)], L)
    for x in (62, 198):
        p.rect(x, 38, 2, 94, L if x == 62 else D)
    for x, y, w, h in ((68, 40, 36, 28), (160, 40, 36, 28), (68, 76, 28, 50), (168, 76, 28, 50)):
        slab(p, x, y, w, h, D); p.rect(x + 2, y + 2, w - 4, 1, M)
    for i in range(5):
        p.rect(72, 45 + i * 4, 28, 2, X)
    for i in range(3):
        p.ell(164 + i * 10, 45, 9, 9, O); p.ell(165 + i * 10, 46, 7, 7, W); p.line([(168 + i * 10, 49), (168 + i * 10 + (i - 1) * 2, 47)], RD)
    p.rect(165, 58, 25, 6, G); runs(p, GD, (167, 60, 18), (167, 62, 12))
    for x in (72, 172):
        for y in range(82, 122, 7):
            runs(p, X, (x, y, 20)); 
    p.ell(77, 95, 12, 12, X); p.ell(79, 97, 7, 7, R); shape(p, [(174, 88), (190, 87), (190, 104), (175, 105)], G); p.ell(178, 91, 5, 5, W); p.ell(177, 95, 8, 8, W); p.dot(180, 93, K); p.line([(185, 90), (185, 101)], RD); runs(p, GD, (177, 103, 10))
    # the mouth it all comes out of, with a tongue for the ice to slide down
    shape(p, [(108, 48), (114, 42), (150, 42), (156, 48), (156, 92), (108, 92)], X); p.rect(112, 47, 41, 44, K); p.rect(112, 47, 41, 3, O)
    for x, n in ((114, 8), (119, 13), (125, 6), (131, 10), (138, 15), (144, 7), (149, 11)):
        p.poly([(x, 47), (x + 4, 47), (x + 2, 47 + n)], L); p.line([(x + 1, 47), (x + 2, 45 + n)], W)
    ice(p, 122, 73, 22, 19, 5)
    shape(p, [(106, 92), (158, 92), (166, 128), (98, 128)], L); p.poly([(118, 93), (146, 93), (150, 127), (112, 127)], W); p.line([(108, 94), (101, 126)], M, 2); p.line([(156, 94), (163, 126)], D, 2)
    for y in (102, 113, 122):
        p.line([(116 - (y - 100) // 8, y), (138, y + 1)], L)
    # a light that's on, a rag, frost
    p.ell(125, 28, 12, 10, O); p.ell(126, 29, 10, 8, R); dots(p, W, (128, 30), (129, 30)); shape(p, [(150, 30), (158, 30), (160, 41), (155, 39), (151, 42)], RD)
    for pts in ([(60, 34), (66, 25), (84, 25), (80, 31), (70, 32), (66, 40), (61, 44)], [(203, 120), (203, 135), (184, 135), (190, 130), (197, 129)], [(212, 20), (222, 14), (240, 14), (234, 19), (220, 21), (216, 28), (212, 30)]):
        p.poly(pts, W)
    for x, y, n in ((70, 135, 0), (12, 32, 9), (30, 24, 6), (99, 25, 7), (188, 25, 9), (245, 22, 8)):
        if n:
            p.rect(x, y, 2, n, L); p.rect(x, y + n, 1, 3, W)
    return p


# ---------------------------------------------------------------- up on the black

def lamp():
    p = Pix(34, 84)
    house_chain(p, 16, 58)
    shape(p, [(12, 60), (14, 56), (20, 56), (22, 60), (31, 69), (3, 69)], D); p.poly([(13, 60), (15, 57), (18, 57), (12, 67), (6, 67)], M); p.rect(3, 69, 29, 2, O); shape(p, [(8, 71), (26, 71), (24, 77), (17, 80), (10, 77)], W, line=LINE, foot=LINE); p.poly([(19, 72), (25, 72), (23, 76), (17, 79)], L); return p


def house_chain(p, x, n):
    for i, y in enumerate(range(0, n, 5)):
        a = x + (1 if i in (4, 5) else 0)
        if i % 2:
            p.rect(a, y, 1, 5, FAINT)
        else:
            p.rect(a - 1, y, 3, 5, FAINT); p.rect(a, y + 1, 1, 3, '#000000')


def hook():
    """A fish on a hook, hung up by the lip. It takes it well."""
    p = Pix(34, 92)
    house_chain(p, 15, 34); p.line([(15, 32), (15, 38), (19, 41), (18, 45), (13, 44)], W)
    shape(p, [(17, 72), (27, 88), (20, 86), (15, 90), (11, 85), (4, 86), (13, 72)], M); p.line([(15, 76), (15, 86)], D); p.line([(18, 77), (22, 84)], D)
    shape(p, [(5, 58), (1, 65), (7, 66)], M); shape(p, [(25, 55), (31, 63), (24, 66)], M)
    shape(p, [(12, 42), (19, 42), (24, 49), (26, 59), (22, 70), (18, 76), (13, 76), (8, 70), (5, 59), (7, 49)], L); p.poly([(18, 43), (23, 50), (25, 59), (21, 70), (17, 75), (19, 60)], M)
    p.ell(8, 48, 7, 7, W); p.ell(10, 50, 3, 3, K); p.line([(7, 57), (14, 59), (22, 56)], D); p.line([(14, 44), (17, 45)], O)
    for x, y in ((10, 63), (15, 62), (12, 68), (17, 67)):
        p.line([(x, y), (x + 1, y + 2), (x + 3, y)], D)
    p.line([(8, 60), (9, 66)], W); return p


def sign():
    p = Pix(76, 40)
    p.line([(12, 0), (13, 12)], FAINT); p.line([(63, 0), (62, 11)], FAINT); shape(p, [(3, 12), (72, 10), (73, 35), (4, 37)], X, line=LINE, foot=LINE)
    # two people, and an arrow between them that's getting longer
    for x in (13, 58):
        p.ell(x, 16, 6, 6, L); p.poly([(x - 1, 32), (x, 23), (x + 5, 23), (x + 6, 32)], L)
    p.line([(24, 25), (52, 24)], R); p.line([(27, 22), (24, 25), (27, 28)], R); p.line([(49, 21), (52, 24), (49, 27)], R); return p


def bit(n):
    """What a snowman's made of, one at a time, on a lump of snow. (Number 6 is a fish.)"""
    p = Pix(28, 34)
    shape(p, [(2, 32), (5, 25), (13, 22), (22, 24), (26, 32)], W, line=LINE); p.poly([(14, 25), (21, 26), (24, 31), (12, 31)], L)
    if n == 1:
        for x, y in ((6, 13), (15, 14)):
            shape(p, [(x, y + 3), (x + 2, y), (x + 6, y + 1), (x + 7, y + 6), (x + 2, y + 8)], X); p.line([(x + 2, y + 2), (x + 4, y + 2)], D)
    elif n == 2:
        shape(p, [(4, 12), (8, 9), (25, 19), (8, 21), (4, 17)], G); p.line([(9, 12), (10, 16)], GD); p.line([(14, 15), (14, 18)], GD); p.line([(4, 13), (1, 9)], M); p.line([(4, 15), (0, 14)], M)
    else:
        {0: s_hat, 3: s_scarf, 4: s_mitten, 5: s_boot, 6: s_fish}[n](p, 5, 11 if n in (0, 3, 6) else 7)
    return p


def pool():
    """What a lamp does to a floor."""
    p = Pix(92, 26)
    p.ell(0, 0, 92, 26, '#efe0e3'); p.ell(9, 3, 74, 20, '#f8eeee'); return p


def worn():
    """The same sign from years ago, painted straight on the wall. The second person has mostly come off."""
    C = '#7ba1c9'
    r = random.Random(5)
    p = Pix(78, 46)
    for x in (8, 58):
        p.ell(x, 2, 11, 11, C); p.poly([(x - 2, 16), (x + 13, 16), (x + 14, 31), (x + 10, 31), (x + 9, 44), (x + 2, 44), (x + 1, 31), (x - 3, 31)], C)
    p.rect(27, 24, 24, 3, C); p.poly([(27, 25), (33, 19), (33, 31)], C); p.poly([(51, 25), (45, 19), (45, 31)], C)
    gone = [(66, 30, 11), (52, 34, 8), (73, 17, 6), (58, 45, 9), (12, 38, 3), (40, 26, 2)]
    for y in range(p.h):
        for x in range(p.w):
            if any((x - a) ** 2 + ((y - b) * 1.3) ** 2 < (c + r.random() * 2) ** 2 for a, b, c in gone) or r.random() < .03:
                p.im.putpixel((x, y), (0, 0, 0, 0))
    return p


def icicles(seed):
    r = random.Random(seed)
    p = Pix(86, 30)
    x = 0
    while x < 82:
        n = r.randint(4, 26) if r.random() < .75 else 0
        w = r.randint(2, 5)
        if n:
            p.poly([(x, 0), (x + w, 0), (x + w // 2, n)], FAINT if r.random() < .5 else FAINT2); p.line([(x, 0), (x + w // 2, n)], GHOST if n > 14 else FAINT)
        x += w + r.choice((0, 1, 1, 4, 9))
    return p


def flake(seed):
    r = random.Random(seed)
    k = 4 + seed % 3
    p = Pix(k * 2 + 3, k * 2 + 3)
    m = k + 1
    col = LINE if k > 4 else FAINT
    p.line([(m, m - k), (m, m + k - r.randint(0, 1))], col); p.line([(m - k + 1, m - k // 2), (m + k - 1, m + k // 2)], col); p.line([(m - k + 1, m + k // 2), (m + k - r.randint(1, 2), m - k // 2)], col)
    dots(p, col, (m - 1, m - k + 1), (m + 1, m - k + 1), (m + 1, m + k - 2)); p.dot(m, m, W); return p


def star():
    """The one on the floor that saves: no picture of it here, only the frost it sits on."""
    p = Pix(34, 14)
    p.ell(1, 2, 31, 11, '#8ea6c0'); p.ell(3, 3, 27, 9, FLOOR); dots(p, W, (4, 6), (28, 8), (17, 1)); return p


def lostchest(shut):
    p = Pix(34, 34)
    shape(p, [(2, 16), (32, 16), (31, 32), (3, 32)], M); p.rect(3, 17, 29, 3, D); runs(p, D, (6, 25, 12), (19, 28, 9)); p.rect(4, 21, 2, 10, L)
    if shut:
        shape(p, [(1, 16), (2, 9), (7, 5), (27, 5), (32, 9), (33, 16)], M); p.poly([(3, 10), (8, 6), (26, 6), (29, 9), (10, 11)], L); shape(p, [(13, 13), (20, 13), (20, 21), (13, 21)], G); p.rect(16, 16, 2, 3, K)
    else:
        shape(p, [(1, 10), (3, 3), (8, 0), (26, 0), (31, 3), (33, 10)], D); p.rect(3, 10, 29, 6, K); runs(p, X, (5, 11, 24))
    p.poly([(2, 32), (6, 27), (11, 32)], W); return p


def footlift():
    """The stock lift: a platform on a scissor, and a panel with three buttons."""
    p = Pix(62, 64)
    slab(p, 2, 54, 44, 9, D); runs(p, M, (5, 55, 37)); 
    for a, b in (((6, 53), (40, 36)), ((40, 53), (6, 36))):
        p.line([a, b], O, 4); p.line([a, b], M, 2)
    shape(p, [(3, 28), (43, 28), (47, 33), (47, 37), (0, 37), (0, 33)], L); runs(p, M, (2, 35, 44)); p.rect(6, 29, 9, 2, G)
    slab(p, 51, 20, 5, 43, D); shape(p, [(46, 2), (59, 1), (60, 23), (47, 24)], M)
    for y, col in ((5, W), (10, L), (15, R)):
        p.ell(51, y, 4, 4, col)
    p.rect(49, 20, 8, 2, X); p.line([(5, 28), (5, 13), (40, 13), (40, 28)], LINE); p.line([(5, 20), (40, 20)], FAINT); return p


STAND = dict(Conveyor=conveyor, Thermometer=thermometer, Pallet=pallet, HatStand=hatstand, Armchair=armchair, Bucket=bucket, Dresser=dresser,
             Square0=lambda: square(0), Square1=lambda: square(1), Square2=lambda: square(2), Square3=lambda: square(3))
FLAT = dict(Turnstile=turnstile, WarmBack=warmback, Lift=footlift, Worn=worn, Pool=pool, Roller=roller, Heights=heights, Works=works, Lamp=lamp, Hook=hook, Sign=sign, Heart=heart, IceWall=icewall, Curtain=curtain, Crack=crack, SaveSpot=star, ChestShut=lambda: lostchest(True), ChestOpen=lambda: lostchest(False),
            MarkOff=lambda: mark(False), MarkOn=lambda: mark(True),
            WrapSeat=wrap_seat, WrapTable=wrap_table, WrapBed=wrap_bed, WrapClock=wrap_clock, WrapChest=wrap_chest, WrapBooks=wrap_books, WrapLamp=wrap_lamp, WrapOther=wrap_other)
for i in range(3):
    FLAT[f'Rack{i}'] = lambda i=i: rack(RACKS[i], 3 + i)
    FLAT[f'Bay{i}'] = lambda i=i: rack(BAYS[i], 13 + i)
    FLAT[f'Fan{i}'] = lambda i=i: fan(i)
    FLAT[f'Flake{i}'] = lambda i=i: flake(7 + i)
for i in range(4):
    FLAT[f'Behind{i}'] = lambda i=i: square(i)
    FLAT[f'Block{i}'] = lambda i=i: block(i)
for i in range(7):
    FLAT[f'Bit{i}'] = lambda i=i: bit(i)
for i in range(2):
    FLAT[f'Icicles{i}'] = lambda i=i: icicles(21 + i)


def make():
    house.GHOST, house.K, house.O = GHOST, K, O
    done = {}
    for name, f in STAND.items():
        p = f(); two = Pix(p.w * 2, p.h); two.paste(p); two.paste(house.ghost(p), p.w); done[name] = two
    for name, f in FLAT.items():
        done[name] = f()
    return done


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    art = make()
    for name, p in art.items():
        if len(colours(p.im)) > 14:
            print(f'{name}: {len(colours(p.im))} colours')
        p.im.resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{name}.png')
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (720, 640), (0, 0, 0, 255)); x = y = 4; tall = 0
        for name, p in sorted(art.items(), key=lambda a: -a[1].h):
            im = p.im.crop((0, 0, p.w // 2, p.h)) if name in STAND else p.im
            if x + im.width > 716:
                x, y, tall = 4, y + tall + 6, 0
            ImageDraw.Draw(out).rectangle([x, y + im.height - 12, x + im.width, y + im.height + 2], fill=c(FLOOR))
            out.alpha_composite(im, (x, y)); x += im.width + 8; tall = max(tall, im.height)
        out = out.crop((0, 0, 720, y + tall + 6)); out.resize((1440, out.height * 2), 0).save(sys.argv[1])
