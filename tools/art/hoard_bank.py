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


HAND = dict(m=H2, k=H3, h=H0)
POINTS = ['..............', 'mm..kkkkk.....', 'mm.khhhhhkkkkk', 'mmkhhhhhhhhhhk', 'mmkhhhhkkkkkk.', 'mmkhhhhhhk....', 'mmkhhhhkk.....', 'mm.khhhhk.....', '....kkkk......']


def window(n):
    """Seven windows with nobody in them. No two were ever built by the same person, and the hand says the next one."""
    p = Draw(48, 62)
    # the frame, by its outside and its inside, and where the number hangs
    out, hole, at = {
        2: ([(4, 44), (4, 22), (7, 15), (13, 11), (34, 11), (40, 15), (43, 22), (43, 44)], [(8, 43), (8, 23), (11, 18), (16, 15), (31, 15), (36, 18), (39, 23), (39, 43)], (18, 5)),
        3: ([(3, 44), (3, 17), (44, 17), (44, 44)], [(7, 43), (7, 23), (40, 23), (40, 43)], (18, 8)),
        4: ([(5, 44), (5, 24), (23, 6), (24, 6), (42, 24), (42, 44)], [(9, 43), (9, 26), (23, 12), (24, 12), (38, 26), (38, 43)], (18, 0)),
        5: ([(4, 44), (4, 22), (7, 15), (13, 11), (22, 11), (24, 15), (28, 13), (33, 20), (38, 22), (43, 30), (43, 44)], [(8, 43), (8, 23), (11, 18), (16, 15), (21, 15), (24, 19), (27, 18), (31, 24), (36, 26), (39, 31), (39, 43)], (5, 5)),
        6: ([(6, 44), (4, 34), (5, 24), (11, 16), (19, 12), (28, 12), (36, 16), (42, 24), (43, 34), (41, 44)], [(9, 43), (8, 34), (9, 26), (14, 19), (20, 16), (27, 16), (33, 19), (38, 26), (39, 34), (38, 43)], (18, 4)),
        7: ([(2, 44), (2, 24), (45, 20), (45, 44)], [(6, 43), (6, 28), (41, 25), (41, 43)], (30, 12)),
        8: ([(10, 44), (10, 14), (14, 7), (20, 4), (27, 4), (33, 7), (37, 14), (37, 44)], [(14, 43), (14, 16), (17, 11), (21, 8), (26, 8), (30, 11), (33, 16), (33, 43)], (18, 0)),
    }[n]
    p.shape(out, H1, top=H3); p.path([(x + 1, y + (1 if y < 40 else -4)) for x, y in out[:len(out) // 2]], H0); p.shape(hole, H3)
    x0, x1 = min(x for x, _ in hole) + 1, max(x for x, _ in hole) - 1
    if n == 2:
        p.fill([(9, 42), (9, 23), (12, 19), (16, 16), (31, 16), (35, 19), (38, 23), (38, 42)], H2)
        for y in range(20, 42, 4): p.box(9, y, 30, 1, H3)
        p.shape([(13, 25), (35, 24), (35, 36), (13, 37)], PAPER, line=H3); p.art(15, 26, POINTS, HAND)
    elif n == 3:
        # an awning, and somebody on duty: a hat, on a chair
        for k in range(6): p.shape([(3 + k * 7, 12), (9 + k * 7, 12), (10 + k * 7, 21), (6 + k * 7, 24), (2 + k * 7, 21)], H0 if k % 2 else H1, line=H3)
        p.slab(17, 36, 14, 8, H2); p.box(19, 38, 10, 1, H1); p.shape([(18, 36), (29, 36), (27, 34), (27, 30), (20, 30), (20, 34)], H1); p.box(20, 33, 7, 1, H0)
    elif n == 4:
        # a sign on two strings, and it's slipped
        p.path([(17, 20), (12, 27)], H1); p.path([(30, 20), (37, 24)], H1); p.shape([(11, 27), (36, 23), (38, 35), (13, 39)], PAPER, line=H3)
        q = Draw(48, 62); q.art(17, 27, POINTS, HAND); p.p.im.alpha_composite(q.p.im.rotate(9, 0, center=(24, 31)))
    elif n == 5:
        for j, y in enumerate(range(26, 43, 4)):
            for x in range(9 + (j % 2) * 4 - 4, 39, 8):
                a, b = max(9, x), min(38, x + 6)
                if b > a and not (j == 0 and x > 14) and not (j == 1 and x > 26): p.box(a, y, b - a + 1, 3, H1 if (x + j) % 3 else H2)
    elif n == 6:
        # two curtains, and a glove between them that's real
        p.fill([(9, 42), (9, 27), (14, 20), (19, 17), (22, 17), (18, 32), (19, 42)], H1); p.fill([(38, 42), (38, 27), (33, 20), (28, 17), (24, 17), (27, 30), (24, 42)], H2)
        for x in (12, 15): p.path([(x + 2, 22), (x, 41)], H2)
        for x in (30, 34): p.path([(x - 1, 21), (x, 41)], H3)
        p.art(17, 29, POINTS, dict(m=PAPER, k=H3, h=PAPER))
    elif n == 7:
        p.fill([(7, 32), (7, 29), (40, 26), (40, 28)], H2); p.path([(7, 33), (40, 23)], H0); p.path([(7, 38), (40, 29)], H3)
        p.path([(22, 26), (27, 36)], PAPER); p.path([(23, 26), (28, 36)], H1); p.shape([(24, 37), (31, 35), (33, 42), (25, 43)], H0); p.path([(27, 37), (28, 42)], H1)
    else:
        # painted straight on the shutter, twice as big, by somebody in a hurry
        p.fill([(15, 42), (15, 17), (18, 12), (21, 9), (26, 9), (29, 12), (32, 17), (32, 42)], H2)
        for y in range(13, 42, 4): p.box(15, y, 18, 1, H3)
        p.box(14, 24, 3, 10, H0); p.box(18, 22, 7, 14, H0); p.box(18, 24, 15, 3, H0)
        for y in (28, 31, 34): p.box(20, y, 6, 1, H2)
        p.box(20, 20, 4, 2, H0); p.box(19, 36, 1, 4, H0); p.box(23, 36, 1, 2, H0); p.box(31, 27, 1, 3, H0)
    # the counter under it, down to the floor: drawers, a curtain, a barrel, whatever there was
    a, w = {2: (5, 38), 3: (3, 42), 4: (8, 32), 5: (5, 38), 6: (9, 30), 7: (2, 44), 8: (11, 26)}[n]
    if n == 6:
        p.oval(8, 40, 32, 24, H2); p.p.im.paste((0, 0, 0, 0), (0, 61, 48, 62)); p.box(10, 48, 28, 2, H3); p.box(10, 55, 28, 2, H3); p.box(13, 46, 1, 14, H1); p.box(9, 60, 30, 1, K)
    else:
        p.slab(a, 46, w, 15, H2)
        if n in (2, 5): p.box(a + 4, 50, w - 8, 8, H3); p.box(a + 5, 51, w - 10, 6, H1)
        elif n == 3:
            for x in range(a + 2, a + w - 2, 5): p.box(x, 47, 3, 12, H1)
        elif n == 4: p.box(a + 3, 48, w - 6, 1, H3); p.box(a + 3, 54, w - 6, 1, H3); p.box(22, 50, 4, 2, H0); p.box(22, 56, 4, 2, H0)
        elif n == 7:
            for x in (5, 18, 31): p.box(x, 49, 11, 9, H3); p.box(x + 1, 50, 9, 7, H1)
        else: p.path([(12, 47), (34, 58)], H1); p.path([(34, 47), (12, 58)], H1)
    p.slab(a - 4 if a > 4 else 0, 42, min(48, w + 8), 5, H0); p.box(a - 3 if a > 4 else 1, 45, min(46, w + 6), 1, H1)
    p.oval(*at, 11, 11, PAPER); digit(p, at[0] + 4, at[1] + 3, n, H3)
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


# What's in here is out of Terraria, so it's made the way that is: four or five tones, clumps and grain in it, light from the
# upper left, blocks that grow into one another. All of it's drawn here, and duller than the people.
DIRT = ('#b88a64', '#9a6e4e', '#7c563e', '#5c3e30', '#38262a')
BARK = ('#cc9468', '#ac7050', '#8a503e', '#603430', '#3a2028')
OURO = ('#f0dca0', '#d4ae5c', '#ac8044', '#7c5638', '#432e2c')
TW = 9  # one block


def blocks(p, cells, tones, seed, grass=()):
    """Blocks as one mass: a rough dark edge only where it ends, clumps all through it, lighter up on the left."""
    q = random.Random(seed); on = {(x * TW + i, y * TW + j) for x, y in cells for i in range(TW) for j in range(TW)}
    hit = lambda x, y: (x, y) in on
    # (Corners off, and a bite out of an edge now and then)
    gone = {(x, y) for x, y in on if sum(not hit(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))) >= 2 or (not hit(x, y - 1) or not hit(x - 1, y) or not hit(x + 1, y)) and q.random() < .13}
    on -= gone
    for x, y in on:
        far = min(next((d for d in range(1, 6) if not hit(x + a * d, y + b * d)), 6) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        lit = not hit(x, y - 2) or not hit(x - 2, y)
        p.box(x, y, 1, 1, tones[4] if far == 1 else tones[0] if far == 2 and lit else tones[2] if far == 2 else tones[1])
    inside = sorted(c for c in on if all(hit(c[0] + a, c[1] + b) for a in (-2, 0, 2) for b in (-2, 0, 2)))
    for _ in range(len(inside) // 11):
        # a clump: dark under, light on top
        x, y = q.choice(inside); w = q.choice((2, 3, 3, 4)); t = q.choice((2, 2, 3))
        for i in range(w):
            if hit(x + i + 1, y + 1): p.box(x + i, y, 1, 1, tones[t])
        if q.random() < .55 and hit(x + 1, y - 2): p.box(x, y - 1, max(1, w - 2), 1, tones[0])
        if w > 2 and hit(x + 2, y + 2): p.box(x + 1, y + 1, w - 2, 1, tones[2])


def dirt(neat):
    p = Draw(62, 48); pallet(p, 48, 42)
    q = Draw(62, 48)
    if neat:
        blocks(q, [(x, y) for x in range(5) for y in range(4)], DIRT, 4); p.p.im.alpha_composite(q.p.im, (1, 6)); tag(p, 44, 24)
    else:
        blocks(q, [(x, y) for y, n in enumerate((1, 2, 3, 5)) for x in range(n)], DIRT, 9); p.p.im.alpha_composite(q.p.im, (1, 6))
        q = Draw(12, 12); blocks(q, [(0, 0)], DIRT, 3); p.p.im.alpha_composite(q.p.im, (51, 37)); tag(p, 29, 20)
    return p


def logs(rolled):
    p = Draw(66, 48); pallet(p, 54, 42); q = random.Random(12)
    def end(x, y):
        # bark round it, rings in it, and a crack
        p.oval(x, y, 11, 11, BARK[2], line=BARK[4]); p.oval(x + 1, y + 1, 9, 9, BARK[3], line=None); p.oval(x + 1, y + 1, 8, 8, BARK[1], line=None); p.oval(x + 2, y + 2, 6, 6, BARK[0], line=None); p.oval(x + 3, y + 3, 5, 5, BARK[1], line=None); p.oval(x + 4, y + 4, 3, 3, BARK[2], line=None)
        a = q.choice(((6, 5, 8, 4), (5, 6, 6, 8), (4, 5, 2, 4))); p.path([(x + a[0], y + a[1]), (x + a[2], y + a[3])], BARK[3]); p.dots(BARK[0], (x + 2, y + 1), (x + 1, y + 3))
    for j, n in enumerate((2, 1, 1) if rolled else (5, 4, 3, 2)):
        for i in range(n + (2 if rolled and j == 0 else 0)):
            end(2 + i * 10 + j * 5, 32 - j * 9)
    if rolled:
        end(52, 37); tag(p, 21, 17)
    else:
        tag(p, 45, 20)
    return p


BAR = [
    '...kkkkkkk..',
    '..k0001112k.',
    '.k00111122k.',
    '.k01111223k.',
    'k1122222333k',
    'k2222223333k',
    'k2333333334k',
    '.kkkkkkkkkk.']


def bars():
    p = Draw(58, 46); pallet(p, 54, 40)
    to = {**{str(i): c for i, c in enumerate(OURO)}, 'k': OURO[4]}
    for j in range(4):
        for i in range(4 - j):
            x, y = 2 + i * 12 + j * 6, 32 - j * 8
            for b, row in enumerate(BAR):
                for a, c0 in enumerate(row):
                    if c0 != '.': p.box(x + a, y + b, 1, 1, to[c0])
    tag(p, 41, 12, 998)
    return p


CHAIR = [
    '.kkk..........',
    'k001k.........',
    'k012k.........',
    'k0k2k.........',
    'k0k2k.........',
    'k0k2k.........',
    'k012k.........',
    'k012kkkkkkkkk.',
    'k0100000000112',
    'k0111111111122',
    'k222222222223k',
    '.k12kkkkkk12k.',
    '.k12k....k12k.',
    '.k12k....k12k.',
    '.k13k....k13k.',
    '.k23k....k23k.',
    '.kkkk....kkkk.']


def chairs():
    """Three of them: two back to back, and one upside down on a seat, which is how you know they're closed."""
    p = Draw(52, 50); pallet(p, 42, 44)
    to = {**{str(i): c for i, c in enumerate(BARK)}, 'k': BARK[4]}
    def one(x, y, flip=False, over=False):
        for b, row in enumerate(CHAIR[::-1] if over else CHAIR):
            for a, c0 in enumerate(row):
                if c0 != '.': p.box(x + (13 - a if flip else a), y + b, 1, 1, to[c0])
    one(3, 27); one(9, 25, True, True); one(24, 27, True)
    tag(p, 31, 17)
    return p


# the small things on the shelves, by the middle of their foot
SMALL = {
    'red': (['.kk.', '.wk.', 'kabk', 'kabbk', 'kbbck', '.kkk.'], '#d48484', '#a84c58', '#74344a'),
    'blue': (['.kk.', '.wk.', 'kabk', 'kabbk', 'kbbck', '.kkk.'], '#88a4cc', '#5470a4', '#3c4c78'),
    'green': (['..k..', '..w..', '.kak.', 'kabbk', 'kabbk', 'kbbck', '.kkk.'], '#98b888', '#64886c', '#44604c'),
    'pot': (['.kkkkk.', '.kabbk.', 'kaabbck', 'kabkbck', 'kabbbck', '.kbbck.', '..kkk..'], '#c08c70', '#98644c', '#6c4438'),
    'heart': (['.kk.kk.', 'kaakbbk', 'kabbbck', '.kbbck.', '..kbk..', '...k...'], '#dc8c94', '#b05064', '#783450'),
    'books': (['kkkkkkkkk', 'kakbkckak', 'kakbkckak', 'kwkbkwkak', 'kakbkckbk', 'kakbkckak', 'kkkkkkkkk'], '#a07458', '#5c7888', '#8c5058'),
    'candle': (['..y..', '..y..', '.kwk.', '.kwk.', 'kabck', '.kkk.'], '#d0a868', '#a07c48', '#705038'),
    'star': (['...k...', '..kyk..', 'kkyykkk', 'kyyyyak', '.kyyak.', 'kyakaak', 'kkk.kkk'], '#c8a058', '#a07c48', '#705038'),
    'ore': (['..kkkk.', '.kabbbk', 'kabyybk', 'kbbybck', 'kbbbcck', '.kkkkk.'], '#a0a0a8', '#74747e', '#50505c'),
}


def small(p, what, x, foot):
    rows, a, b, d = SMALL[what]; to = {'a': a, 'b': b, 'c': d, 'k': K, 'w': '#dcd4c0', 'y': '#ecc878'}
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != '.': p.box(x + i, foot - len(rows) + j, 1, 1, to[ch])
    return max(map(len, rows))


def shelf(k):
    """Everything else, in jars. One's got a roof, one's missing its side, one's a ladder short of falling down."""
    p = Draw(58, 58); q = random.Random(k)
    lo, hi = {0: (2, 54), 1: (7, 44), 2: (2, 54), 3: (2, 54)}[k]
    p.slab(lo, 8, hi, 50, V2); p.box(lo + 1, 9, 1, 48, V1); p.box(lo + 2, 11, hi - 4, 44, K)
    if k == 0: p.shape([(0, 9), (29, 0), (57, 9)], V1); p.path([(3, 8), (29, 1)], V0); p.box(1, 9, 56, 1, V2); p.path([(31, 2), (55, 8)], V2)
    elif k == 1: p.shape([(5, 9), (8, 2), (49, 2), (52, 9)], V1); p.box(6, 8, 46, 2, V2); p.box(8, 2, 41, 1, V0); p.oval(24, 0, 10, 8, V1); p.oval(25, 1, 7, 5, V0, line=None); p.box(28, 3, 2, 3, V3)
    elif k == 2:
        for x in (4, 14, 41): crate(p, x, 0 if x == 14 else 1, 9, 9)
    else: p.p.im.paste((0, 0, 0, 0), (40, 8, 58, 24)); p.box(39, 11, 1, 13, K)
    last = ''
    for j, y in enumerate((24, 39, 55)):
        x, end = lo + 4, (36 if k == 3 and j == 0 else lo + hi - 8)
        while x < end:
            if j == 1 and 10 < x < 40:
                x += 1; continue
            what = q.choice([n for n in SMALL if n != last]); last = what
            if x + max(map(len, SMALL[what][0])) > end + 4:
                break
            x += small(p, what, x, y) + q.choice((1, 1, 2, 3))
        p.box(lo, y, hi, 2, V1); p.box(lo, y, hi, 1, V0)
    if k == 3:
        # half its top shelf's come down, and the jars came with it
        p.limb([(36, 24), (46, 30), (54, 33)], 2.4, 2.4, (V1, V2)); p.slab(46, 25, 6, 7, V1); p.box(47, 26, 4, 1, PAPER)
    whole, p = p, Draw(58, 50)
    # the one good thing
    if k == 3:
        p.slab(22, 17, 12, 3, V1); p.shape([(20, 30), (20, 22), (23, 20), (33, 20), (36, 22), (36, 30)], PAPER); p.box(27, 28, 3, 2, V2); p.box(22, 23, 1, 5, '#ffffff'); p.box(34, 23, 2, 7, W1); p.box(22, 29, 12, 1, W1); p.box(22, 18, 12, 1, V2)
    elif k == 0:
        p.shape([(16, 26), (43, 25), (38, 31), (21, 31)], V0); p.path([(19, 28), (39, 27)], V1); p.path([(26, 20), (34, 30)], V1); p.path([(21, 31), (38, 31)], V2); p.path([(19, 29), (39, 29)], V1)
    elif k == 1:
        p.slab(18, 20, 22, 12, PAPER); p.box(27, 21, 4, 10, V1); p.path([(20, 23), (25, 23)], V1); p.box(37, 21, 2, 10, W1); p.box(19, 30, 20, 1, W1); p.box(30, 21, 1, 10, V2); p.box(27, 21, 1, 10, V0)
    else:
        for x in (22, 32): p.oval(x, 17, 5, 5, V0)
        p.oval(22, 18, 15, 10, V0); p.oval(23, 25, 13, 7, V0); p.dots(K, (27, 22), (31, 22), (29, 24)); p.box(28, 26, 4, 2, PAPER); p.path([(35, 21), (35, 25)], V1); p.path([(25, 31), (34, 31), (35, 28)], V1); p.box(26, 30, 8, 1, V1)
    whole.p.im.alpha_composite(p.p.im, (0, 8)); return whole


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
            x = 23 + (k - {18: 2, 14: 1, 10: 0}[y]) * 8 + q.randrange(-1, 2); col = q.choice((GOLD, GOLD, '#fff0a8', '#d89850'))
            p.oval(x - 4, y - 3, 6, 6, col); p.box(x - 2, y - 1, 2, 2, K); p.box(x + 2, y, 5, 1, col); p.box(x + 5, y + 1, 1, 2, col)
    # and the one still going round
    p.oval(25, 0, 6, 6, GOLD); p.box(27, 2, 2, 2, K); p.box(27, 6, 2, 4, GOLD); p.box(29, 8, 2, 1, GOLD)
    return p


def boxes():
    """Every box he has. They're all open. It goes round behind the floor, and down past it."""
    p = Draw(196, 128); q = random.Random(9)
    cx, tall, wide = 98, {(3, 1), (6, 3), (11, 0), (13, 2)}, {(4, 3), (10, 2)}
    for i in range(17):
        a = (i - 8) / 8 * 1.25; x = cx + 90 * math.sin(a); w = max(3, 12 * math.cos(a)); side = 1 - math.cos(a); skip = False
        for j in range(5 + round(side * 5.6)):
            y = 14 + j * 12 + 8 * side
            if skip or (i - 1, j) in wide:
                skip = False; continue
            h, ww = 23 if (i, j) in tall else 11, w * 2 + 1 if (i, j) in wide else w
            skip = h > 11
            p.box(x - w / 2, y, ww, h, S3); p.box(x - w / 2 + 1, y + 1, max(1, ww - 2), h - 2, '#0c1020'); p.box(x - w / 2, y, ww, 1, S2)
            if h > 11 or ww > w:
                p.box(x - w / 2 - 2, y + 1, 2, h - 1, S1); p.box(x - w / 2 - 2, y + h // 2, 1, 2, GOLD)
            elif q.random() < .22 and w > 5:
                p.box(x - w / 2 - 2, y + 2, 3, 9, S2)
    # one door's off its hinge, one's got a spider
    p.fill([(121, 53), (129, 50), (133, 61), (125, 64)], S1); p.path([(122, 53), (129, 51)], S0)
    p.path([(73, 28), (78, 33)], S2); p.path([(73, 33), (78, 28)], S2)
    p.slab(80, 0, 36, 13, S1); p.box(83, 3, 30, 7, K)
    for i in range(4): digit(p, 88 + i * 5, 4, 0, GOLD)
    # and it hangs from somewhere, like the one in the lobby
    q = Draw(196, 144); q.p.im.alpha_composite(p.p.im, (0, 16))
    for x in (86, 109):
        for y in range(0, 17, 3): q.box(x, y, 1, 2, S1)
    return q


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


FAR = dict(Alley='#151626', Dugout='#231719', Tunnel='#221a13', Shift='#1b1826', Office='#181c13', Emptied='#141826', Dawn='#2a1a26', Lobby='#13201f', Hall='#21151c', Vaults='#211a14', Waiting='#1d1b13', Last='#121a26',
           Drawer='#1c1424', Shelf='#21170f', Tubes='#101c22', Gloves='#171c12', Back='#101a16', Night='#141432')


def far(room, w=290):
    q = random.Random(room); at, x = [], 12
    while x < w - 8:
        wide = q.choice((14, 18, 24, 34)); at.append((x, wide, q.choice((62, 74, 118, 134, 180, 180)), -9)); x += wide + q.randrange(16, 60)
    return columns(w, 176, at, len(room), FAR[room])


# ---------------------------------------------------------------- the other map, where you're what's been put away

# the drawer: plum
D0, D1, D2, D3 = '#e0b8d8', '#a478a8', '#6c4c7c', '#3c2850'


def drawer(n):
    """The front of it, from the inside. The label's on the other side, and the light comes through."""
    p = Draw(120, 40)
    p.slab(0, 4, 120, 36, D2); p.box(2, 6, 116, 1, D1); p.box(2, 21, 116, 1, D3); p.box(2, 37, 116, 2, D3)
    for x in (0, 112): p.slab(x, 0, 8, 40, D1); p.box(x + 1, 1, 6, 1, D0)
    # screws of the handle, a keyhole, and what's written on it, backwards
    for x in (40, 78): p.oval(x, 13, 5, 5, D1); p.path([(x + 1, 15), (x + 3, 15)], D3)
    p.oval(57, 25, 5, 5, PAPER); p.box(58, 29, 3, 5, PAPER)
    p.box(50, 9, 20, 9, '#8c6490')
    q = Draw(9, 7)
    for i, d in enumerate(str(n)): digit(q, 1 + i * 4, 1, int(d), D3)
    im = q.p.im.transpose(Image.FLIP_LEFT_RIGHT); p.p.im.alpha_composite(im, (55, 10))
    return p


def matchbox():
    """Somebody's made it into a bed."""
    p = Draw(52, 26)
    p.shape([(3, 9), (45, 5), (50, 14), (50, 22), (8, 25), (3, 17)], '#c85878'); p.fill([(3, 9), (45, 5), (50, 14), (8, 17)], PAPER); p.path([(8, 17), (50, 14)], K); p.path([(8, 17), (8, 25)], K)
    p.fill([(18, 9), (44, 7), (47, 13), (20, 16)], D1); p.path([(18, 9), (20, 16)], D2); p.shape([(6, 10), (14, 9), (16, 14), (9, 15)], '#ffffff', line=D2)
    p.box(12, 20, 34, 2, '#8c3c5c')
    return p


def button():
    p = Draw(28, 17)
    p.oval(0, 3, 28, 13, '#a43c5c'); p.oval(0, 1, 28, 13, '#e07890'); p.oval(4, 3, 20, 9, '#c85878', line=None)
    for x, y in ((10, 5), (15, 5), (10, 8), (15, 8)): p.box(x, y, 3, 2, D3)
    return p


def pin():
    """A safety pin, open."""
    p = Draw(48, 16)
    p.path([(5, 12), (40, 13)], D0); p.path([(5, 11), (40, 12)], D2); p.path([(6, 10), (38, 2)], D0); p.oval(1, 8, 7, 7, D1); p.oval(3, 10, 3, 3, D3, line=None); p.slab(38, 9, 9, 6, D1); p.box(39, 10, 7, 1, D0)
    return p


def ruler():
    """The way out: ten inches of it."""
    p = Draw(80, 26)
    p.box(0, 0, 80, 26, '#dcb8a0'); p.box(0, 0, 80, 1, '#f8e0c8'); p.box(0, 24, 80, 2, '#a07070'); p.box(0, 0, 2, 26, '#a07070'); p.box(2, 1, 2, 23, '#f8e0c8')
    for x in range(2, 80, 4): p.box(x, 1, 1, 8 if (x - 2) % 16 == 0 else 4, '#6c4458')
    for i, x in enumerate(range(5, 72, 16)): digit(p, x, 12, 4 + i, '#6c4458')
    return p


# the shelf: brown sugar, and all of it's enormous
def jar(lit):
    a, b, d, e = (('#fff0b0', '#f0b860', '#b87440', '#5c3830') if lit else ('#a07860', '#6c4c44', '#4c3438', '#30222c'))
    p = Draw(44, 60)
    p.shape([(5, 57), (3, 52), (3, 20), (8, 14), (35, 14), (40, 20), (40, 52), (38, 57)], b, top=e); p.fill([(34, 17), (39, 21), (39, 52), (36, 56), (30, 56), (33, 40)], d); p.path([(7, 22), (7, 48)], a); p.box(8, 20, 2, 9, a)
    p.slab(5, 3, 33, 12, d); p.box(6, 4, 31, 2, b)
    for x in range(9, 37, 4): p.box(x, 7, 1, 7, e)
    if lit:
        # somebody's home: a chair, a shade, a head over a newspaper
        p.fill([(9, 30), (16, 22), (24, 22), (31, 30)], '#ffffff'); p.box(19, 14, 1, 8, e); p.shape([(12, 54), (12, 42), (16, 39), (25, 39), (28, 42), (28, 54)], d, line=None); p.oval(16, 32, 9, 9, e, line=None); p.box(11, 41, 18, 9, PAPER); p.box(20, 41, 1, 9, d)
        for y in (43, 45, 47): p.box(13, y, 6, 1, d); p.box(22, y, 5, 1, d)
    else:
        p.shape([(12, 54), (10, 44), (18, 38), (28, 41), (31, 54)], d, line=None); p.box(12, 28, 19, 9, a); p.box(14, 30, 15, 1, d); p.box(14, 33, 10, 1, d)
    return p


def boot():
    p = Draw(52, 50)
    p.shape([(8, 4), (27, 3), (28, 26), (42, 31), (49, 38), (49, 45), (6, 45)], '#b06448', top=V3); p.fill([(20, 5), (27, 4), (28, 26), (42, 31), (48, 38), (48, 41), (24, 38)], '#7c4038')
    p.slab(5, 43, 46, 6, V3); p.box(6, 44, 44, 1, V2); p.slab(6, 1, 24, 6, V0); p.box(24, 2, 5, 4, V1)
    for y in range(12, 28, 5): p.path([(19, y), (27, y + 2)], PAPER)
    p.path([(27, 14), (36, 20), (34, 27)], PAPER)
    return p


def cup():
    p = Draw(50, 39)
    p.oval(34, 11, 14, 16, V1); p.oval(37, 14, 7, 10, '#000000')
    p.shape([(3, 7), (40, 7), (38, 27), (32, 33), (11, 33), (5, 27)], PAPER); p.fill([(30, 9), (39, 9), (37, 27), (31, 32), (26, 32)], '#d0b890'); p.oval(3, 2, 38, 9, V1); p.oval(5, 3, 34, 6, V3, line=None)
    p.path([(4, 16), (39, 16)], '#c06050'); p.path([(5, 18), (38, 18)], '#c06050'); p.path([(17, 11), (20, 15), (18, 21), (22, 26)], V3); p.oval(0, 31, 44, 7, V2); p.oval(3, 31, 38, 4, PAPER, line=None)
    return p


def spool():
    p = Draw(34, 38)
    p.slab(5, 8, 24, 23, '#c85848'); p.box(23, 9, 5, 21, '#8c3838')
    for y in range(10, 30, 3): p.path([(6, y + 1), (27, y)], '#8c3838')
    p.oval(1, 1, 32, 10, V0); p.oval(13, 3, 8, 5, V3); p.oval(1, 27, 32, 10, V1); p.box(5, 25, 24, 5, '#c85848'); p.path([(28, 20), (32, 27), (30, 36)], '#c85848')
    return p


def clock():
    """It went off years ago. Nobody's come."""
    p = Draw(40, 46)
    for x in (6, 28): p.slab(x, 38, 6, 7, V3)
    for x in (4, 23): p.oval(x, 3, 13, 9, V0)
    p.box(18, 1, 4, 8, V2); p.box(15, 0, 10, 3, V1)
    p.oval(2, 8, 36, 34, V1); p.oval(6, 12, 28, 26, PAPER)
    for a in range(12): p.dots(V3, (round(20 + 11 * math.cos(a * math.pi / 6) - .5), round(25 + 10 * math.sin(a * math.pi / 6) - .5)))
    p.path([(20, 25), (20, 17)], V3); p.path([(20, 25), (26, 28)], V3); p.path([(20, 25), (14, 21)], '#c85848')
    return p


# the tubes: teal
T0, T1, T2, T3 = '#c0e8dc', '#6cb0ac', '#3c7480', '#24445c'


def labels(w, h, k):
    """The wall of brass labels, too far off to read."""
    p = Draw(w, h); q = random.Random(k)
    for y in range(4, h - 10, 15):
        for x in range(4, w - 16, 21):
            if q.random() < .8:
                p.box(x, y, 17, 11, '#0a121a'); p.box(x + 5, y + 3, 7, 3, '#1a2028' if q.random() < .85 else '#443c2c'); p.box(x + 7, y + 8, 3, 1, '#1a2028')
    return p


def copper_one(k):
    """One ninety-ninth of Mr. Silver, on a job of its own. They've each brought something from home."""
    p = Draw(24, 26); y = 9
    p.oval(6, y, 12, 13, COPS); p.oval(4, y, 12, 13, COPL); p.path([(5, y + 4), (7, y + 2), (10, y + 1)], '#dc9468'); p.box(6, y + 4, 1, 3, K); p.box(9, y + 4, 2, 3, K); p.dots('#ffffff', (6, y + 4), (9, y + 4)); p.box(7, y + 9, 3, 1, K); p.box(6, 22, 3, 3, K); p.box(11, 22, 3, 3, K)
    if k == 0: p.slab(6, 3, 9, 7, HATS); p.slab(3, 8, 14, 3, HATS); p.box(7, 7, 7, 1, PAPER)
    elif k == 1: p.limb([(17, 14), (20, 10), (19, 5)], 2.6, 2.4, (COPL, COPS)); p.slab(13, 0, 11, 6, PAPER); p.box(15, 2, 7, 1, COPS)
    elif k == 2: p.shape([(3, 10), (6, 6), (14, 6), (17, 10)], '#b06450'); p.box(8, 4, 4, 3, '#b06450'); p.limb([(16, 19), (20, 20), (21, 25)], 2.6, 2.4, ('#b06450', '#8c3838'))
    elif k == 3:
        p.path([(20, 25), (20, 6)], K); p.path([(21, 25), (21, 6)], '#a07048'); p.shape([(12, 1), (22, 1), (22, 7), (15, 7)], T0); p.box(16, 17, 5, 2, COPS)
    else: p.slab(1, 17, 15, 8, '#a07048'); p.box(2, 18, 13, 1, '#d4ae5c'); p.box(7, 19, 3, 3, '#d4ae5c')
    return p


HATS = '#54407c'
COPS, COPL = '#984c38', '#cc7c50'

# the gloves: moss
M0, M1, M2, M3 = '#d8dca0', '#94a068', '#606c50', '#343c34'
WOOL = (('#c87868', '#8c4848'), ('#94a068', '#606c50'), ('#7890a8', '#4c5c78'), ('#d8b868', '#98784c'))


def glove_at(p, x, y, a, wool, z=1.0):
    """A mitten or a glove, fingers this way."""
    ca, sa = math.cos(a), math.sin(a)
    at = lambda u, v: (x + (u * ca - v * sa) * z, y + (u * sa + v * ca) * z)
    for v, n in ((-4.5, 13), (-1.5, 15), (1.5, 15), (4.5, 12)): p.limb([at(3, v), at(n * .7, v), at(n, v)], 3.4 * z, 3 * z, wool)
    p.limb([at(0, 5), at(5, 9), at(8, 9)], 3.4 * z, 3 * z, wool); p.shape([at(-7, -5), at(4, -6), at(5, 6), at(-7, 5)], wool[0]); p.fill([at(-7, 1), at(4, 2), at(5, 6), at(-7, 5)], wool[1])
    p.shape([at(-11, -6), at(-7, -6), at(-7, 6), at(-11, 6)], M0)


def heap():
    p = Draw(176, 62); q = random.Random(6)
    p.shape([(38, 60), (46, 42), (62, 28), (90, 20), (120, 26), (142, 40), (158, 60)], M3, line=None)
    for y in range(20, 62, 9):
        half = 84 * (min(1, max(.12, (y - 8) / 44)) ** .6)
        x = max(38, 88 - half + 8)
        while x < 88 + half - 6:
            glove_at(p, x, y + q.randrange(-3, 4), q.uniform(-2.8, .3), WOOL[q.randrange(4)], .8); x += q.randrange(11, 17)
    return p


def pointer():
    """This one's stuffed, and sewn shut, and knows the way out."""
    p = Draw(44, 52); wool, seam = WOOL[3], '#6c4c34'
    p.shape([(9, 44), (8, 30), (10, 18), (24, 16), (28, 26), (26, 44)], wool[0]); p.fill([(22, 18), (25, 17), (28, 26), (26, 44), (21, 44)], wool[1])
    p.limb([(23, 20), (32, 18), (39, 17)], 6.6, 6, wool); p.limb([(12, 22), (12, 13), (16, 7)], 6.4, 5.4, wool)
    for y in (26, 31, 36): p.limb([(18, y), (25, y), (27, y + 1)], 5, 5, wool)
    # the seam goes round the thumb and down the side, a stitch at a time
    p.dots(seam, (10, 41), (10, 38), (10, 35), (11, 32), (11, 29), (12, 26), (14, 24), (16, 22), (18, 20), (40, 15), (40, 18), (17, 5), (15, 5))
    p.slab(5, 42, 25, 9, M0)
    for x in range(8, 28, 4): p.box(x, 43, 1, 7, M1)
    return p


def glove():
    """It's lost its other one. (No face: the way it's bent does it.)"""
    p = Draw(28, 32)
    p.slab(7, 24, 14, 7, M0)
    for x in (10, 13, 16): p.box(x, 25, 1, 5, M2)
    for x, h in ((7, 10), (11, 6), (15, 6), (19, 9)): p.limb([(x, 20), (x - 1, h + 5), (x - 4, h)], 4, 3.6, WOOL[2])
    p.shape([(6, 25), (5, 16), (21, 15), (21, 25)], WOOL[2][0]); p.fill([(16, 16), (21, 15), (21, 25), (15, 25)], WOOL[2][1]); p.limb([(20, 20), (25, 19), (25, 14)], 4, 3.6, WOOL[2])
    return p


# behind the counter: the lobby's green, in the shade
def counter_back():
    p = Draw(84, 46)
    p.slab(2, 12, 80, 34, G3); p.slab(0, 8, 84, 5, G1); p.box(1, 9, 82, 1, G0)
    for x in (5, 43):
        p.box(x, 16, 36, 12, K); p.box(x, 31, 36, 12, K)
    # what's really in there: ink, a lunch, a ball of string, forms, a cash drawer with a cobweb, two coppers on their break
    for i, x in enumerate((8, 14, 20)): p.box(x, 23, 4, 5, PAPER if i != 1 else COPS); p.box(x + 1, 20, 2, 3, G1)
    p.oval(28, 19, 9, 9, '#d8b868'); p.path([(30, 22), (35, 25)], '#98784c'); p.slab(47, 21, 14, 7, '#c06050'); p.box(52, 19, 4, 2, K)
    for y in (19, 22, 25): p.box(65, y, 12, 2, PAPER)
    p.box(8, 35, 30, 8, G2); p.box(21, 38, 4, 2, G0); p.path([(8, 41), (13, 36)], G1); p.oval(50, 33, 10, 10, COPS); p.oval(63, 33, 10, 10, COPS)
    # backs of signs
    p.slab(10, 0, 24, 9, G2); p.box(20, 2, 4, 6, G3); p.slab(58, 1, 16, 8, G2)
    return p


def flapdoor():
    """The bit of a counter that lifts, down."""
    p = Draw(18, 34)
    p.slab(0, 6, 5, 28, G2); p.slab(13, 6, 5, 28, G2); p.slab(0, 3, 18, 6, G1); p.box(1, 4, 16, 1, G0); p.box(5, 14, 8, 14, G3); p.box(6, 15, 6, 12, '#c06050')
    return p


def book():
    """Everybody who's ever left something here. It lies open."""
    p = Draw(40, 34)
    p.slab(15, 18, 10, 15, G2); p.slab(10, 30, 20, 4, G3)
    p.shape([(1, 8), (18, 11), (20, 13), (22, 11), (38, 8), (38, 19), (22, 23), (18, 23), (1, 19)], PAPER); p.path([(20, 13), (20, 22)], G3)
    for y in (11, 14, 17): p.path([(4, y), (16, y + 2)], G1)
    p.path([(24, 13), (34, 11)], G1); p.path([(24, 19), (34, 17)], G1); p.path([(25, 16), (33, 14)], COPS)
    return p


# the front doors: night
N0, N1, N2, N3 = '#c0c8f0', '#7c84c4', '#4c4e8c', '#282850'


def bar(end):
    """One of the two across the front doors: it lifts by the ring at this end."""
    p = Draw(86, 8)
    p.slab(9, 1, 68, 6, '#8a5838'); p.box(10, 2, 66, 1, '#b07840'); p.box(10, 5, 66, 1, '#6c4030')
    for x in (24, 59): p.box(x, 1, 3, 6, '#5c6078'); p.box(x, 2, 3, 1, '#8c90a8')
    p.oval(end - 4, 0, 9, 8, GOLD); p.box(end - 1, 3, 3, 2, K)
    return p


def key_out():
    p = Draw(13, 7)
    p.oval(0, 0, 7, 7, GOLD); p.box(3, 3, 1, 1, K); p.box(6, 2, 7, 3, K); p.box(6, 3, 6, 1, GOLD); p.box(9, 4, 3, 3, K); p.box(10, 4, 1, 2, GOLD)
    return p


def doors(shut):
    p = Draw(76, 60)
    if shut:
        for x, d in ((9, 1), (38, -1)):
            p.box(x, 10, 29, 50, N2); p.box(x + 3, 14, 23, 18, N3); p.box(x + 3, 36, 23, 20, N3); p.box(x + 4, 15, 21, 1, N1); p.box(x + 4, 37, 21, 1, N1)
        p.box(37, 10, 2, 50, K); p.oval(29, 32, 6, 6, GOLD); p.oval(41, 32, 6, 6, GOLD)
        return p
    p.slab(0, 4, 76, 56, N1); p.box(1, 5, 74, 1, N0); p.shape([(4, 5), (38, 0), (72, 5)], N1); p.box(9, 10, 58, 50, '#0c1030')
    # it's out there: stars, and the light
    q = random.Random(2)
    for _ in range(16): p.dots(N0, (q.randrange(11, 65), q.randrange(12, 44)))
    p.fill([(30, 59), (34, 12), (42, 12), (46, 59)], '#2c4c78'); p.fill([(35, 59), (36, 12), (40, 12), (41, 59)], '#78dcff')
    return p


def stop():
    """Where one waits for the next thing."""
    p = Draw(24, 58)
    p.slab(10, 14, 4, 42, N2); p.slab(5, 54, 14, 4, N3); p.oval(1, 0, 22, 18, N1); p.oval(4, 3, 16, 12, N0, line=N2)
    p.path([(8, 8), (15, 8)], N3); p.path([(13, 6), (15, 8), (13, 10)], N3); p.slab(4, 22, 16, 14, PAPER)
    for y in (25, 28, 31): p.box(7, y, 9, 1, N2)
    return p


def suitcase():
    p = Draw(40, 30)
    p.path([(14, 8), (14, 3), (25, 3), (25, 8)], K); p.path([(15, 8), (15, 4), (24, 4), (24, 8)], '#b07840')
    p.slab(1, 7, 38, 22, '#a45c58'); p.box(2, 8, 36, 1, '#d88878'); p.box(2, 22, 36, 6, '#6c3c50')
    for x in (7, 29): p.box(x, 7, 4, 22, '#6c3c50'); p.box(x, 14, 4, 4, GOLD)
    p.shape([(15, 12), (24, 11), (25, 18), (16, 19)], PAPER, line='#6c3c50')
    return p


def mat():
    """It says WELCOME, from outside."""
    p = Draw(58, 18)
    p.box(0, 1, 58, 16, '#606098'); p.box(2, 3, 54, 1, N1); p.box(2, 14, 54, 1, N1)
    q = Draw(58, 18)
    for i, rows in enumerate((('101', '101', '111', '111'), ('11', '10', '11', '11'), ('10', '10', '10', '11'), ('11', '10', '10', '11'), ('11', '11', '11', '11'), ('101', '111', '111', '101'), ('11', '10', '11', '11'))):
        for j, r in enumerate(rows):
            for k, on in enumerate(r):
                if on == '1': q.box(8 + i * 6 + k, 6 + j * 1.5, 1, 2, N0)
    p.p.im.alpha_composite(q.p.im.rotate(180))
    return p


# (Everybody's drawer has a number of its own; the art's the same as the code's, HoardDeposit.cs)
DRAWERS = (41, 57, 63, 74)
PIECES = dict(
    # the other map
    **{f'Drawer{n}': (lambda n=n: drawer(n)) for n in DRAWERS}, Matchbox=matchbox, Button=button, Pin=pin, Ruler=ruler, FarDrawer=lambda: far('Drawer'),
    Jar=lambda: jar(False), JarLit=lambda: jar(True), Boot=boot, Cup=cup, Spool=spool, Clock=clock, FarShelf=lambda: far('Shelf', 420),
    FarLabels=lambda: labels(260, 170, 3), **{f'Copper{k}': (lambda k=k: copper_one(k)) for k in range(5)}, FarTubes=lambda: far('Tubes'),
    Heap=heap, Pointer=pointer, Glove=glove, FarGloves=lambda: far('Gloves'), Backside=counter_back, Book=book, Flapdoor=flapdoor, FarBack=lambda: far('Back'),
    Doors=lambda: doors(False), Shut=lambda: doors(True), BarL=lambda: bar(5), BarR=lambda: bar(75), KeyOut=key_out, Mat=mat, Stop=stop, Suitcase=suitcase, FarNight=lambda: far('Night'),
    # the lobby
    Counter=counter, Vault=vault, Machine=machine, Plant=tree, Rope=lambda: posts(52, 3), Barrier=lambda: posts(28, 2, True), Serving=board, Crest=crest,
    FarLobby=lambda: columns(290, 176, ((24, 34, 180, -9), (212, 16, 60, -9), (274, 38, 180, -9))),
    Column0=lambda: columns(26, 122, ((13, 20, 121, -9),), 7), Column1=lambda: columns(32, 134, ((16, 24, 133, -9),), 8),
    # the hall
    **{f'Window{n}': (lambda n=n: window(n)) for n in range(2, 9)}, Door=lambda: way_out(False), Shutter=lambda: way_out(True), Runner=runner, FarHall=lambda: far('Hall', 420),
    # the vaults
    Dirt=lambda: dirt(False), Neat=lambda: dirt(True), Wood=lambda: logs(False), Rolled=lambda: logs(True), Bars=bars, Chairs=chairs,
    **{f'Shelves{k}': (lambda k=k: shelf(k)) for k in range(4)}, Chest0=lambda: chest_small(False), Chest1=lambda: chest_small(True), FarVaults=lambda: far('Vaults', 420),
    # the waiting room
    Sofa=sofa, Reception=reception, Fern=fern, Table=table, Fortune=fortune, Stile0=lambda: stile(False), Stile1=lambda: stile(True), FarWaiting=lambda: far('Waiting'),
    Board0=lambda: retone(board(), {G0: W0, G1: W1, G2: W2, G3: W3}),
    # the last door, the grand vault and the fountain
    Drums=drums, Way=lambda: last_door(False), Bolts=lambda: last_door(True), Boxes=boxes, Keys=keys, Lean0=lambda: lean(17, 1), Lean1=lambda: lean(11, -1), Trail=trail, Foot=foot, Chair=chair, Dropped=dropped, FarLast=lambda: far('Last'))


def retone(p, to):
    im = p.p.im; to = {c(a): c(b) for a, b in to.items()}
    for y in range(im.height):
        for x in range(im.width):
            if im.getpixel((x, y)) in to: im.putpixel((x, y), to[im.getpixel((x, y))])
    return p


if __name__ == '__main__':
    for name, draw in PIECES.items():
        big(draw().p.im).save(f'{OUT}/{name}.png')
