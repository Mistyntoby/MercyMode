"""
The rooms of The Hoard (DarkWorld/Tiles/Hoard/*.png), in the player's own pixels: one of theirs is 1.5 map pixels, saved at 3x.
Few things to a room, two tones to a thing, and nothing over its edge that hasn't a use.

  python3 tools/art/hoard_bank.py
"""
import math, os, random, sys
from darkart import *
from small import Draw, K, big

OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/Hoard')
# The lobby's: green, and what money there is
G0, G1, G2, G3 = '#b4d090', '#6ca880', '#3c7068', '#24484c'
PAPER, PEACH = '#efe8bc', '#e0b088'


def ring(p, x, y, a, b, col):
    for j in range(p.p.h):
        for i in range(p.p.w):
            if ((i + .5 - x) / a) ** 2 + ((j + .5 - y) / b) ** 2 <= 1:
                p.p.dot(i, j, col)


def counter():
    """Bank of Brimful. A bell nobody's rung, and a note about it."""
    p = Draw(62, 29)
    p.shape([(3, 9), (58, 9), (57, 27), (4, 27)], G2); p.box(4, 26, 53, 1, G3)
    for x, w in ((8, 13), (24, 14), (41, 13)):
        p.box(x, 14, w, 10, G3); p.box(x + 1, 15, w - 2, 8, G1); p.box(x + w // 2 - 1, 17, 3, 4, K); p.box(x + w // 2, 18, 1, 2, G0)
    p.slab(0, 7, 62, 5, G0); p.box(1, 10, 60, 1, G1)
    p.shape([(26, 12), (37, 11), (38, 17), (27, 18)], PAPER, line=G3); p.path([(29, 14), (35, 13)], G2); p.path([(29, 16), (33, 16)], G2)
    p.shape([(20, 7), (20, 5), (22, 4), (24, 5), (24, 7)], PEACH); p.dots(PEACH, (22, 2))
    # everything that's been put off
    for i, (x, w) in enumerate(((4, 13), (5, 12), (3, 13))):
        p.slab(x, 5 - i * 2, w, 3, PAPER if i != 1 else G0)
    return p


def vault():
    """The way in, round, with no wall to be in."""
    p = Draw(58, 58)
    ring(p, 31, 29, 27, 28.5, K); ring(p, 31, 29, 26, 27.5, G2); ring(p, 30, 28, 24.5, 26, G1); ring(p, 31, 29, 21, 22.5, G3); ring(p, 31, 29, 20, 21.5, G2)
    for a in range(9):
        x, y = 30.5 + 23 * math.cos(a * .698 + .3), 28.5 + 24.6 * math.sin(a * .698 + .3)
        p.box(round(x) - 1, round(y) - 1, 2, 2, G0)
    ring(p, 31, 29, 10, 10.6, G3)
    for a in range(5):
        t = a * 1.2566 + .35
        q = (31 + 15 * math.cos(t), 29 + 15.6 * math.sin(t))
        p.limb([(31, 29), ((31 + q[0]) / 2, (29 + q[1]) / 2), q], 2.4, 2.4, (G0, G1)); p.shape([(q[0] - 1, q[1] - 1), (q[0] + 1, q[1] - 1), (q[0] + 1, q[1] + 1), (q[0] - 1, q[1] + 1)], G0)
    ring(p, 31, 29, 4.5, 4.5, K); ring(p, 31, 29, 3.5, 3.5, G0); p.box(30, 28, 2, 2, K)
    for y in (15, 37):
        p.slab(0, y, 9, 8, G1); p.box(1, y + 5, 7, 2, G2); p.dots(K, (4, y + 3))
    return p


def machine():
    """Take a ticket. It's pleased to see you."""
    p = Draw(18, 30)
    p.slab(6, 18, 6, 11, G2); p.slab(2, 26, 14, 4, G2); p.box(3, 27, 12, 1, G1)
    p.shape([(2, 18), (2, 4), (4, 1), (13, 1), (15, 4), (15, 18)], G1, top=G3); p.fill([(13, 2), (15, 4), (15, 18), (12, 18)], G2)
    p.box(4, 4, 8, 5, K); p.dots(G0, (5, 7), (6, 6), (7, 7), (9, 7), (10, 6), (11, 7)); p.dots(PEACH, (13, 11))
    p.box(4, 12, 8, 1, K); p.shape([(5, 13), (10, 13), (11, 20), (9, 21), (6, 20)], PAPER, line=G3); p.path([(7, 15), (9, 15)], PEACH); p.dots(G2, (7, 17), (8, 17))
    return p


def tree():
    """A money tree, so far a coin tree."""
    p = Draw(22, 26)
    p.path([(11, 18), (10, 12), (11, 6)], G2); p.path([(12, 18), (11, 12)], K)
    for pts in ([(10, 13), (5, 9), (1, 11), (5, 15)], [(11, 8), (9, 2), (13, 1), (14, 5)], [(12, 10), (16, 5), (20, 7), (17, 12)]):
        p.shape(pts, G0, line=G3)
    p.path([(4, 12), (8, 12)], G1); p.path([(14, 9), (17, 8)], G1)
    p.shape([(3, 15), (5, 15), (6, 16), (6, 18), (3, 18)], PEACH)
    p.shape([(5, 20), (17, 20), (15, 25), (7, 25)], G1); p.fill([(13, 20), (17, 20), (15, 25), (12, 25)], G2); p.slab(3, 17, 16, 4, G0); p.box(4, 19, 14, 1, G1)
    return p


def posts(w, n, tag=False, sag=5):
    """Brass posts and a rope between them."""
    p = Draw(w, 22)
    at = [round(2 + (w - 5) * i / (n - 1)) for i in range(n)]
    for a, b in zip(at, at[1:]):
        p.limb([(a + 1, 6), ((a + b) / 2 + 1, 6 + sag * 1.5), (b + 1, 6)], 2.2, 2.2, (PEACH, '#a06a58'))
    for x in at:
        p.box(x - 1, 4, 4, 16, K); p.box(x, 4, 2, 16, G1); p.box(x + 1, 6, 1, 14, G2); p.slab(x - 1, 1, 4, 4, G0); p.slab(x - 2, 18, 6, 3, G1)
    if tag:
        p.shape([(w // 2 - 5, 10), (w // 2 + 4, 10), (w // 2 + 4, 17), (w // 2 - 5, 16)], PAPER); p.box(w // 2 - 1, 11, 2, 5, G3); p.dots(G3, (w // 2 - 2, 12)); p.box(w // 2 - 2, 15, 4, 1, G3)
    return p


def board():
    """Now serving. It hangs from a long way up."""
    p = Draw(34, 60)
    for x in (6, 27):
        for y in range(0, 41, 3):
            p.box(x, y, 1, 2, G3)
    p.slab(1, 41, 32, 18, G1); p.box(2, 42, 30, 1, G0); p.box(4, 45, 26, 11, K); p.box(2, 57, 30, 1, G2)
    return p


def crest():
    """What's stamped on the coin they're all standing on: a chest."""
    a, b = '#93b4ae', '#64888a'
    p = Draw(44, 24)
    for d, col in ((1, a), (0, b)):
        p.path([(6, 11 + d), (8, 5 + d), (13, 2 + d), (30, 2 + d), (35, 5 + d), (37, 11 + d), (37, 21 + d), (6, 21 + d), (6, 11 + d)], col); p.path([(6, 11 + d), (18, 11 + d)], col); p.path([(25, 11 + d), (37, 11 + d)], col)
        p.path([(18, 8 + d), (25, 8 + d), (25, 15 + d), (18, 15 + d), (18, 8 + d)], col); p.path([(12, 3 + d), (12, 11 + d)], col); p.path([(31, 3 + d), (31, 11 + d)], col)
    p.box(21, 10, 2, 4, b)
    return p


def columns(w, h, stacks, seed=5, tone='#13201f'):
    """Columns of coins, up out of sight, and some that somebody's only begun. One tone, off black."""
    q = random.Random(seed)
    p = Draw(w, h)
    for x, w, foot, top in stacks:
        deep, thick = max(2, w // 8), 5 if w < 30 else 7
        lean, y = q.uniform(-.04, .04), foot
        while y > top:
            off = round(lean * (foot - y) + q.uniform(-1.4, 1.4))
            for k in range(w):
                bow = round(deep * math.sqrt(max(0, 1 - ((k + .5 - w / 2) / (w / 2)) ** 2)))
                p.box(x - w // 2 + off + k, y - thick + bow - deep, 1, thick - 1, tone)
            y -= thick
        if top > 0:
            # (its top, with a rim)
            for j in range(-deep - 1, deep + 2):
                for k in range(w):
                    d = ((k + .5 - w / 2) / (w / 2)) ** 2 + (j / (deep + .5)) ** 2
                    if d <= 1 and not .5 < d < .72:
                        p.box(x - w // 2 + off + k, y + j - deep, 1, 1, tone)
    return p


# ---------------------------------------------------------------- the hall: rose

H0, H1, H2, H3 = '#ecc0b0', '#bc7c90', '#80506c', '#4a2c48'
DIGITS = '75557 26227 71747 71717 55711 74717 74757 71122 75757 75717'.split()


def digit(p, x, y, d, col, z=1):
    for j, row in enumerate(DIGITS[d]):
        for i in range(3):
            if int(row) >> 2 - i & 1:
                p.box(x + i * z, y + j * z, z, z, col)


def window(n):
    """A window with nobody in it. The hand says the next one."""
    p = Draw(48, 56)
    p.shape([(4, 38), (4, 16), (7, 9), (13, 5), (34, 5), (40, 9), (43, 16), (43, 38)], H1, top=H3); p.path([(5, 20), (5, 16), (8, 10), (14, 6), (33, 6)], H0)
    p.shape([(8, 37), (8, 17), (11, 12), (16, 9), (31, 9), (36, 12), (39, 17), (39, 37)], H3)
    if n % 2 == 0:
        p.fill([(9, 36), (9, 17), (12, 13), (16, 10), (31, 10), (35, 13), (38, 17), (38, 36)], H2)
        for y in range(14, 36, 4):
            p.box(9, y, 30, 1, H3)
        p.shape([(13, 19), (35, 18), (35, 30), (13, 31)], PAPER, line=H3)
        # a cuff, a glove with its fingers folded, and the one that points
        p.art(15, 20, ['..............', 'mm..kkkkk.....', 'mm.khhhhhkkkkk', 'mmkhhhhhhhhhhk', 'mmkhhhhkkkkkk.', 'mmkhhhhhhk....', 'mmkhhhhkk.....', 'mm.khhhhk.....', '....kkkk......'], dict(m=H2, k=H3, h=H0))
    elif n == 3:
        p.fill([(9, 20), (9, 17), (12, 13), (16, 10), (31, 10), (35, 13), (38, 17), (38, 20)], H2); p.box(9, 16, 30, 1, H3); p.box(9, 20, 30, 1, H0)
        # on duty: a hat, on a chair
        p.slab(17, 30, 14, 8, H2); p.box(19, 32, 10, 1, H1); p.shape([(18, 30), (29, 30), (27, 28), (27, 24), (20, 24), (20, 28)], H1); p.box(20, 27, 7, 1, H0)
    elif n == 5:
        for j, y in enumerate(range(20, 37, 4)):
            for x in range(9 + (j % 2) * 4 - 4, 39, 8):
                x0, x1 = max(9, x), min(38, x + 6)
                if x1 > x0 and not (j == 0 and x > 18) and not (j == 1 and x > 28): p.box(x0, y, x1 - x0 + 1, 3, H1 if (x + j) % 3 else H2)
    else:
        p.fill([(9, 26), (9, 17), (12, 13), (16, 10), (31, 10), (35, 13), (38, 17), (38, 18)], H2); p.path([(9, 20), (34, 13)], H3); p.path([(9, 27), (38, 19)], H0)
        p.path([(24, 13), (29, 30)], PAPER); p.path([(25, 13), (30, 30)], H1); p.shape([(26, 31), (33, 29), (35, 36), (27, 37)], H0); p.path([(29, 31), (30, 36)], H1)
    # the counter under it, down to the floor
    p.slab(5, 40, 38, 15, H2); p.box(9, 44, 30, 8, H3); p.box(10, 45, 28, 6, H1); p.slab(1, 36, 46, 5, H0); p.box(2, 39, 44, 1, H1)
    p.oval(18, 0, 11, 11, PAPER); digit(p, 22, 3, n, H3)
    return p


def way_out(shut):
    """Window nine. It's a door."""
    p = Draw(44, 62)
    if shut:
        p.box(8, 18, 28, 43, H2)
        for y in range(20, 60, 4):
            p.box(8, y, 28, 1, H3)
        p.box(8, 58, 28, 3, H1); p.dots(H3, (17, 53), (18, 53), (17, 54), (20, 52), (21, 52), (21, 53))
        return p
    p = Draw(44, 65)
    p.shape([(3, 63), (3, 19), (6, 16), (37, 16), (40, 19), (40, 63)], H1, top=H3); p.path([(4, 61), (4, 20), (7, 17), (36, 17)], H0); p.box(8, 21, 28, 43, '#000000'); p.box(7, 21, 1, 43, K); p.box(36, 21, 1, 43, K)
    p.slab(9, 0, 26, 18, H1); p.box(10, 1, 24, 1, H0); p.box(12, 2, 20, 14, K)
    return p


def runner():
    """Red carpet, with where everybody stood."""
    p = Draw(420, 26)
    p.box(3, 2, 414, 22, '#9c6070'); p.box(3, 4, 414, 1, H0); p.box(3, 21, 414, 1, H0)
    q = random.Random(4)
    for x in range(30, 400, 26):
        p.fill([(x, 13), (x + 3, 10), (x + 6, 13), (x + 3, 16)], '#80506c')
    for x in (92, 214, 336):
        p.fill([(x - 13, 14), (x - 8, 9), (x + 6, 8), (x + 13, 12), (x + 9, 18), (x - 7, 19)], '#b08890')
    for y in range(3, 24, 2):
        p.box(q.choice((0, 1)), y, 3, 1, H0); p.box(q.choice((416, 417)), y, 3, 1, H0)
    return p


# ---------------------------------------------------------------- the vaults: everything there's ever been 999 of, brown

V0, V1, V2, V3 = '#f0c888', '#c48e58', '#8a5c40', '#4e3632'


def tag(p, x, y, n=999):
    """How many."""
    p.shape([(x, y + 3), (x + 3, y), (x + 16, y), (x + 16, y + 7), (x + 3, y + 7)], PAPER, line=V3)
    for i, d in enumerate(str(n)):
        digit(p, x + 4 + i * 4, y + 1, int(d), V3)


def pallet(p, w, y):
    p.slab(0, y, w, 3, V1); p.box(3, y + 3, 4, 2, K); p.box(w - 7, y + 3, 4, 2, K)


def crate(p, x, y, w=10, h=10):
    p.slab(x, y, w, h, V1); p.box(x + 1, y + 1, w - 2, 2, V0); p.box(x + w - 3, y + 3, 2, h - 4, V2)


def dirt(neat):
    p = Draw(62, 48); pallet(p, 48, 42)
    if neat:
        for j in range(4):
            for i in range(4):
                crate(p, 4 + i * 10, 33 - j * 10)
        tag(p, 42, 24)
    else:
        for j, row in enumerate(((3, 13, 23, 33), (4, 14, 25), (6, 15), (7,))):
            for x in row:
                crate(p, x, 33 - j * 10)
        crate(p, 45, 37); tag(p, 32, 15)
    return p


def logs(rolled):
    p = Draw(66, 48); pallet(p, 54, 42)
    def end(x, y):
        p.oval(x, y, 11, 11, V2); p.oval(x + 1, y + 1, 9, 9, V0, line=None); p.oval(x + 3, y + 3, 5, 5, V1, line=None); p.dots(V0, (x + 5, y + 5))
    for j, n in enumerate((2, 1, 1) if rolled else (5, 4, 3, 2)):
        for i in range(n + (2 if rolled and j == 0 else 0)):
            end(2 + i * 10 + j * 5, 32 - j * 9)
    if rolled:
        end(52, 37); tag(p, 26, 20)
    else:
        tag(p, 45, 20)
    return p


def bars():
    p = Draw(58, 46); pallet(p, 54, 40)
    for j in range(4):
        for i in range(4 - j):
            x, y = 3 + i * 12 + j * 6, 32 - j * 9
            p.shape([(x, y + 8), (x + 2, y), (x + 9, y), (x + 11, y + 8)], V0); p.fill([(x + 1, y + 8), (x + 1, y + 5), (x + 11, y + 5), (x + 11, y + 8)], V1)
    tag(p, 40, 12, 998)
    return p


def chairs():
    """A tower of them, and not a straight one."""
    p = Draw(44, 50); pallet(p, 30, 44)
    for j in range(5):
        x, y = 5 + (0, 2, 1, 3, 2)[j], 37 - j * 8
        p.box(x, y - 5, 2, 12, V2); p.slab(x, y, 17, 4, V0 if j % 2 else V1); p.box(x + 14, y + 3, 2, 4, V2)
    tag(p, 25, 18)
    return p


def shelf(k):
    """Everything else, in jars."""
    p = Draw(58, 50); q = random.Random(k)
    p.slab(2, 0, 54, 50, V2); p.box(4, 3, 50, 44, K)
    for j, y in enumerate((16, 31, 47)):
        x = 6
        while x < 48:
            kind = q.randrange(4); w = (6, 8, 5, 4)[kind]
            if j == 1 and 14 < x < 40:
                x += 1; continue
            h = (9, 7, 10, 6)[kind]
            p.box(x, y - h, w, h, (V1, V2, V1, V0)[kind]); p.box(x, y - h, w, 1, (V0, V1, PAPER, V1)[kind])
            x += w + q.choice((1, 1, 2, 4))
        p.box(2, y, 54, 2, V1); p.box(2, y, 54, 1, V0)
    # the one good thing
    if k == 3:
        p.slab(22, 17, 12, 3, V1); p.shape([(20, 30), (20, 22), (23, 20), (33, 20), (36, 22), (36, 30)], PAPER); p.box(27, 28, 3, 2, V2); p.box(22, 23, 1, 5, '#ffffff')
    elif k == 0:
        p.shape([(16, 26), (43, 25), (38, 31), (21, 31)], V0); p.path([(19, 28), (39, 27)], V1); p.path([(26, 20), (34, 30)], V1)
    elif k == 1:
        p.slab(18, 20, 22, 12, PAPER); p.box(27, 21, 4, 10, V1); p.path([(20, 23), (25, 23)], V1)
    else:
        for x in (22, 32): p.oval(x, 17, 5, 5, V0)
        p.oval(22, 18, 15, 10, V0); p.oval(23, 25, 13, 7, V0); p.dots(K, (27, 22), (31, 22), (29, 24)); p.box(28, 26, 4, 2, PAPER)
    return p


# ---------------------------------------------------------------- the waiting room: olive

W0, W1, W2, W3, PINK = '#e0d4a0', '#aca06c', '#726a4c', '#444034', '#e08898'


def sofa():
    p = Draw(60, 28)
    p.shape([(5, 14), (6, 5), (12, 3), (24, 4), (34, 4), (47, 3), (53, 5), (54, 14)], W1, top=W3); p.path([(9, 5), (13, 4), (46, 4)], W0); p.path([(30, 6), (30, 13)], W2)
    p.slab(6, 13, 48, 11, W0); p.box(7, 18, 46, 5, W1); p.box(29, 14, 1, 6, W2); p.fill([(12, 14), (25, 14), (22, 16), (15, 16)], W1)
    p.shape([(39, 8), (47, 6), (49, 13), (41, 15)], PINK); p.path([(42, 9), (46, 12)], '#b05c78')
    for x in (0, 50):
        p.slab(x, 9, 10, 17, W1); p.box(x + 1, 10, 8, 2, W0); p.box(x + 6, 13, 3, 12, W2)
    p.box(4, 25, 3, 3, K); p.box(53, 25, 3, 3, K)
    return p


def reception():
    """Back in five minutes. The curtain knows."""
    p = Draw(44, 56)
    p.shape([(3, 40), (3, 10), (6, 5), (10, 3), (33, 3), (37, 5), (40, 10), (40, 40)], W1, top=W3); p.path([(4, 34), (4, 10), (7, 6), (11, 4), (32, 4)], W0)
    p.box(8, 8, 28, 30, W3); p.fill([(8, 8), (23, 8), (21, 20), (23, 38), (8, 38)], W0); p.fill([(24, 8), (36, 8), (36, 38), (26, 38), (25, 22)], W1)
    for x in (11, 15, 19): p.path([(x, 9), (x - 1, 22), (x, 37)], W1)
    for x in (29, 33): p.path([(x, 9), (x, 37)], W2)
    p.slab(5, 40, 34, 16, W2); p.box(9, 44, 26, 8, W3); p.box(10, 45, 24, 6, W1); p.slab(0, 37, 44, 5, W0); p.box(1, 40, 42, 1, W1)
    p.shape([(30, 37), (30, 34), (36, 34), (35, 37)], PAPER); p.path([(32, 31), (33, 29)], W1)
    return p


def fern():
    p = Draw(28, 40)
    for a, b, m in (((13, 24), (2, 20), (7, 14)), ((13, 24), (4, 10), (7, 12)), ((13, 24), (13, 3), (11, 12)), ((14, 24), (22, 8), (20, 12)), ((14, 24), (25, 19), (21, 14))):
        p.limb([a, m, b], 3.4, 1.6, (W0, W1), line=W3)
    p.shape([(7, 26), (20, 26), (18, 38), (9, 38)], W1); p.fill([(16, 26), (20, 26), (18, 38), (15, 38)], W2); p.slab(5, 23, 18, 4, W0)
    return p


def table():
    p = Draw(44, 24)
    p.box(20, 12, 4, 9, W2); p.box(19, 12, 1, 9, K); p.box(24, 12, 1, 9, K); p.slab(12, 20, 20, 4, W1)
    p.oval(1, 4, 42, 12, W1); p.oval(1, 2, 42, 12, W0); p.shape([(9, 5), (19, 3), (21, 8), (11, 10)], PAPER, line=W2); p.box(12, 6, 5, 1, PINK); p.shape([(24, 6), (34, 6), (33, 10), (23, 10)], PAPER, line=W2); p.box(26, 8, 4, 1, W1)
    return p


def fortune():
    """A very straight line."""
    p = Draw(32, 50)
    for y in range(0, 22, 3): p.box(8, y, 1, 2, W2); p.box(23, y, 1, 2, W2)
    p.shape([(1, 23), (30, 22), (30, 47), (1, 48)], PAPER, line=W3); p.path([(5, 27), (5, 43), (27, 43)], W2); p.path([(6, 42), (26, 42)], PINK)
    return p


def stile(turned):
    p = Draw(30, 28)
    if turned:
        p.limb([(4, 14), (14, 11), (25, 14)], 2.6, 2.6, (W0, W1)); p.oval(11, 7, 8, 10, PINK); p.box(14, 9, 2, 3, '#b05c78')
        return p
    for x in (0, 23):
        p.slab(x, 3, 7, 25, W1); p.box(x + 1, 4, 5, 2, W0); p.box(x + 4, 7, 2, 20, W2); p.box(x + 2, 9, 2, 2, PINK)
    return p


# ---------------------------------------------------------------- the last doors: steel

S0, S1, S2, S3, GOLD = '#dce8ec', '#94b0c8', '#5474a0', '#2c3e60', '#f0c070'


def drums():
    """What the bank says it's got, and four little chests to say it's true."""
    p = Draw(124, 58)
    p.shape([(3, 56), (3, 16), (8, 12), (115, 12), (120, 16), (120, 56)], S1, top=S3); p.path([(4, 50), (4, 17), (9, 13), (114, 13)], S0); p.box(4, 52, 116, 4, S2)
    for i in range(4):
        x = 20 + i * 28
        p.box(x - 12, 14, 24, 35, S3); p.box(x - 11, 15, 22, 33, S0)
        p.shape([(x - 8, 9), (x - 8, 4), (x - 5, 1), (x + 4, 1), (x + 7, 4), (x + 7, 9)], GOLD); p.fill([(x - 6, 8), (x - 6, 4), (x + 5, 4), (x + 5, 8)], '#b07840'); p.slab(x - 9, 8, 18, 7, GOLD); p.box(x - 1, 10, 2, 3, K)
        if i == 2: p.path([(x - 5, 7), (x, 5), (x + 4, 7)], S0)
    return p


def last_door(bolts):
    p = Draw(44, 60)
    if bolts:
        for y in (21, 33, 46):
            p.slab(5, y, 34, 6, S1); p.box(6, y + 1, 32, 1, S0); p.slab(18, y - 1, 8, 8, GOLD); p.box(21, y + 2, 2, 2, K)
        return p
    p.shape([(2, 58), (2, 12), (7, 5), (14, 2), (29, 2), (36, 5), (41, 12), (41, 58)], S1, top=S3); p.path([(3, 50), (3, 13), (8, 6), (15, 3), (28, 3)], S0)
    p.shape([(8, 60), (8, 16), (12, 10), (17, 8), (26, 8), (31, 10), (35, 16), (35, 60)], '#000000')
    for x, y in ((4, 20), (4, 36), (4, 52), (38, 20), (38, 36), (38, 52)): p.box(x, y, 2, 2, S3)
    return p


def keys():
    """Every key they've ever tried in it."""
    p = Draw(46, 24); q = random.Random(12)
    p.shape([(2, 22), (8, 15), (16, 11), (22, 7), (29, 10), (37, 15), (43, 22)], '#b07840', top='#704c34')
    for y in (18, 14, 10):
        for k in range({18: 5, 14: 3, 10: 1}[y]):
            x = 23 + (k - {18: 2, 14: 1, 10: 0}[y]) * 8 + q.randrange(-1, 2); col = q.choice((GOLD, GOLD, S1, '#d89850'))
            p.oval(x - 4, y - 3, 6, 6, col); p.box(x - 2, y - 1, 2, 2, K); p.box(x + 2, y, 5, 1, col); p.box(x + 5, y + 1, 1, 2, col)
    # and the one still going round
    p.oval(25, 0, 6, 6, GOLD); p.box(27, 2, 2, 2, K); p.box(27, 6, 2, 4, GOLD); p.box(29, 8, 2, 1, GOLD)
    return p


def boxes():
    """Every box he has. They're all open. It goes round behind the floor, and down past it."""
    p = Draw(196, 128); q = random.Random(9)
    cx = 98
    for i in range(17):
        a = (i - 8) / 8 * 1.25; x = cx + 90 * math.sin(a); w = max(3, 12 * math.cos(a)); side = 1 - math.cos(a)
        for j in range(5 + round(side * 5.6)):
            y = 14 + j * 12 + 8 * side
            p.box(x - w / 2, y, w, 11, S3); p.box(x - w / 2 + 1, y + 1, max(1, w - 2), 9, '#0c1020'); p.box(x - w / 2, y, w, 1, S2)
            if q.random() < .3 and w > 5:
                p.box(x - w / 2 - 2, y + 2, 3, 9, S2)
    p.slab(80, 0, 36, 13, S1); p.box(83, 3, 30, 7, K)
    for i in range(4): digit(p, 88 + i * 5, 4, 0, GOLD)
    return p


def lean(h, d):
    """A stack that's heard about the fountain."""
    p = Draw(40, h * 3 + 8); q = random.Random(h)
    for i in range(h):
        x = (6 if d > 0 else 20) + d * 14 * (i / h) ** 2.2 + (i % 3 == 1) * .6; y = p.h - 5 - i * 3
        p.slab(round(x), y, 14, 4, GOLD); p.box(round(x) + 1, y + 2, 12, 1, '#b07840'); p.box(round(x) + 9, y + 1, 3, 1, '#b07840')
    x = round((6 if d > 0 else 20) + d * 14); p.oval(x + 1, p.h - h * 3 - 6, 12, 5, GOLD); p.oval(x + 3, p.h - h * 3 - 5, 8, 3, '#fff0b8', line=None)
    return p


def trail():
    """And the ones that couldn't wait. Every one of them is going uphill."""
    p = Draw(120, 44)
    for x, y in ((12, 34), (26, 20), (40, 36), (48, 12), (70, 24), (77, 8), (88, 34), (100, 18), (112, 32)):
        dx, dy = 60 - x, -14 - y; n = math.hypot(dx, dy); dx, dy = dx / n, dy / n
        for t in range(3, 10):
            if t % 3: p.dots('#5474a0', (round(x + 2 - dx * t), round(y + 1 - dy * t)))
        p.oval(x, y, 5, 4, GOLD); p.dots('#fff0b8', (x + 1, y + 1))
    return p


def foot():
    """Where the light stands: it's round."""
    p = Draw(74, 15)
    for i, col in enumerate(('#78dcff', '#4f9cb8', '#356a7e', '#1c3a46', '#000000')):
        a, b = 36.5 * (1 - i * .12), 13 * (1 - i * .15)
        for y in range(15):
            for x in range(74):
                if ((x + .5 - 37) / a) ** 2 + (y / b) ** 2 <= 1: p.dots(col, (x, y))
    return p


def chair():
    """Nobody's allowed to say it's a bit big for him."""
    p = Draw(38, 54)
    p.shape([(5, 46), (5, 12), (9, 5), (15, 2), (22, 2), (28, 5), (32, 12), (32, 46)], S1, top=S3); p.path([(6, 40), (6, 13), (10, 6), (16, 3), (21, 3)], S0)
    p.shape([(9, 34), (9, 14), (13, 8), (24, 8), (28, 14), (28, 34)], S2); p.fill([(20, 9), (24, 9), (28, 14), (28, 34), (22, 34)], '#40587c'); p.dots(S1, (14, 15), (14, 24)); p.dots(S3, (23, 15), (23, 24))
    p.slab(6, 34, 26, 12, S2); p.box(7, 40, 24, 5, '#40587c')
    for x in (1, 29): p.slab(x, 28, 8, 24, S1); p.box(x + 1, 29, 6, 2, S0)
    return p


def dropped():
    p = Draw(7, 5)
    p.oval(1, 1, 5, 3, '#f08c50', line='#5c2c34')
    return p


def chest_small(open_):
    p = Draw(18, 16)
    if open_:
        p.shape([(3, 7), (3, 3), (6, 1), (12, 1), (15, 3), (15, 7)], V2); p.box(4, 4, 11, 3, K)
    else:
        p.shape([(2, 8), (2, 4), (5, 1), (12, 1), (15, 4), (15, 8)], V0); p.path([(5, 2), (12, 2)], PAPER)
    p.slab(1, 7, 16, 9, V1); p.box(2, 8, 14, 1, V0); p.box(2, 13, 14, 2, V2)
    p.slab(7, 6, 5, 5, GOLD); p.box(9, 8, 1, 2, K)
    return p


def mix(a, b, t):
    a, b = ([int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in (a, b)); return '#%02x%02x%02x' % tuple(round(x + (y - x) * t) for x, y in zip(a, b))


FAR = dict(Lobby='#13201f', Hall='#21151c', Vaults='#211a14', Waiting='#1d1b13', Last='#121a26')


def far(room, w=290):
    q = random.Random(room); at, x = [], 12
    while x < w - 8:
        wide = q.choice((14, 18, 24, 34)); at.append((x, wide, q.choice((62, 74, 118, 134, 180, 180)), -9)); x += wide + q.randrange(16, 60)
    return columns(w, 176, at, len(room), FAR[room])


PIECES = dict(
    # the lobby
    Counter=counter, Vault=vault, Machine=machine, Plant=tree, Rope=lambda: posts(52, 3), Barrier=lambda: posts(28, 2, True), Serving=board, Crest=crest,
    FarLobby=lambda: columns(290, 176, ((24, 34, 180, -9), (212, 16, 60, -9), (274, 38, 180, -9))),
    Column0=lambda: columns(26, 122, ((13, 20, 121, -9),), 7), Column1=lambda: columns(32, 134, ((16, 24, 133, -9),), 8),
    # the hall
    **{f'Window{n}': (lambda n=n: window(n)) for n in range(2, 9)}, Door=lambda: way_out(False), Shutter=lambda: way_out(True), Runner=runner, FarHall=lambda: far('Hall', 420),
    # the vaults
    Dirt=lambda: copper(dirt(False)), Neat=lambda: copper(dirt(True)), Wood=lambda: copper(logs(False)), Rolled=lambda: copper(logs(True)), Bars=bars, Chairs=lambda: copper(chairs()),
    **{f'Shelves{k}': (lambda k=k: shelf(k)) for k in range(4)}, Chest0=lambda: chest_small(False), Chest1=lambda: chest_small(True), FarVaults=lambda: far('Vaults', 420),
    # the waiting room
    Sofa=sofa, Reception=reception, Fern=fern, Table=table, Fortune=fortune, Stile0=lambda: stile(False), Stile1=lambda: stile(True), FarWaiting=lambda: far('Waiting'),
    Board0=lambda: retone(board(), {G0: W0, G1: W1, G2: W2, G3: W3}),
    # the last door, the grand vault and the fountain
    Drums=drums, Way=lambda: last_door(False), Bolts=lambda: last_door(True), Boxes=boxes, Keys=keys, Lean0=lambda: lean(17, 1), Lean1=lambda: lean(11, -1), Trail=trail, Foot=foot, Chair=chair, Dropped=dropped, FarLast=lambda: far('Last'))


def copper(p):
    """Darker than the floor, so it's a thing on it and not a bump in it."""
    return retone(p, {V0: '#d87c50', V1: '#a44c38', V2: '#6c2c30'})


def retone(p, to):
    im = p.p.im; to = {c(a): c(b) for a, b in to.items()}
    for y in range(im.height):
        for x in range(im.width):
            if im.getpixel((x, y)) in to: im.putpixel((x, y), to[im.getpixel((x, y))])
    return p


if __name__ == '__main__':
    for name, draw in PIECES.items():
        big(draw().p.im).save(f'{OUT}/{name}.png')
