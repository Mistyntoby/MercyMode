"""
The rooms of The Hoard (DarkWorld/Tiles/Hoard/*.png), in the player's own pixels: one of theirs is 1.5 map pixels, saved at 3x.
Few things to a room, two tones to a thing, and nothing over its edge that hasn't a use.

  python3 tools/art/hoard_bank.py
"""
import math, os, random, sys
from darkart import *
from look_test import Draw, K, saved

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
    p = Draw(62, 29, 1)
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
    p = Draw(58, 58, 1)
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
    p = Draw(18, 30, 1)
    p.slab(6, 18, 6, 11, G2); p.slab(2, 26, 14, 4, G2); p.box(3, 27, 12, 1, G1)
    p.shape([(2, 18), (2, 4), (4, 1), (13, 1), (15, 4), (15, 18)], G1, top=G3); p.fill([(13, 2), (15, 4), (15, 18), (12, 18)], G2)
    p.box(4, 4, 8, 5, K); p.dots(G0, (5, 7), (6, 6), (7, 7), (9, 7), (10, 6), (11, 7)); p.dots(PEACH, (13, 11))
    p.box(4, 12, 8, 1, K); p.shape([(5, 13), (10, 13), (11, 20), (9, 21), (6, 20)], PAPER, line=G3); p.path([(7, 15), (9, 15)], PEACH); p.dots(G2, (7, 17), (8, 17))
    return p


def tree():
    """A money tree, so far a coin tree."""
    p = Draw(22, 26, 1)
    p.path([(11, 18), (10, 12), (11, 6)], G2); p.path([(12, 18), (11, 12)], K)
    for pts in ([(10, 13), (5, 9), (1, 11), (5, 15)], [(11, 8), (9, 2), (13, 1), (14, 5)], [(12, 10), (16, 5), (20, 7), (17, 12)]):
        p.shape(pts, G0, line=G3)
    p.path([(4, 12), (8, 12)], G1); p.path([(14, 9), (17, 8)], G1)
    p.shape([(3, 15), (5, 15), (6, 16), (6, 18), (3, 18)], PEACH)
    p.shape([(5, 20), (17, 20), (15, 25), (7, 25)], G1); p.fill([(13, 20), (17, 20), (15, 25), (12, 25)], G2); p.slab(3, 17, 16, 4, G0); p.box(4, 19, 14, 1, G1)
    return p


def posts(w, n, tag=False, sag=5):
    """Brass posts and a rope between them."""
    p = Draw(w, 22, 1)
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
    p = Draw(34, 60, 1)
    for x in (6, 27):
        for y in range(0, 41, 3):
            p.box(x, y, 1, 2, G3)
    p.slab(1, 41, 32, 18, G1); p.box(2, 42, 30, 1, G0); p.box(4, 45, 26, 11, K); p.box(2, 57, 30, 1, G2)
    return p


def crest():
    """What's stamped on the coin they're all standing on: a chest."""
    a, b = '#93b4ae', '#64888a'
    p = Draw(44, 24, 1)
    for d, col in ((1, a), (0, b)):
        p.path([(6, 11 + d), (8, 5 + d), (13, 2 + d), (30, 2 + d), (35, 5 + d), (37, 11 + d), (37, 21 + d), (6, 21 + d), (6, 11 + d)], col); p.path([(6, 11 + d), (18, 11 + d)], col); p.path([(25, 11 + d), (37, 11 + d)], col)
        p.path([(18, 8 + d), (25, 8 + d), (25, 15 + d), (18, 15 + d), (18, 8 + d)], col); p.path([(12, 3 + d), (12, 11 + d)], col); p.path([(31, 3 + d), (31, 11 + d)], col)
    p.box(21, 10, 2, 4, b)
    return p


def columns(w, h, stacks, seed=5, tone='#13201f'):
    """Columns of coins, up out of sight, and some that somebody's only begun. One tone, off black."""
    q = random.Random(seed)
    p = Draw(w, h, 1)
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


PIECES = dict(Counter=counter, Vault=vault, Machine=machine, Plant=tree, Rope=lambda: posts(58, 3), Barrier=lambda: posts(32, 2, True), Serving=board, Crest=crest, FarLobby=lambda: columns(290, 176, ((24, 34, 180, -9), (212, 16, 60, -9), (274, 38, 180, -9))),
              Column0=lambda: columns(26, 122, ((13, 20, 121, -9),), 7), Column1=lambda: columns(32, 134, ((16, 24, 133, -9),), 8))


if __name__ == '__main__':
    for name, draw in PIECES.items():
        saved(draw().p, 1).save(f'{OUT}/{name}.png')
