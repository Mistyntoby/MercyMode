"""
The house chapter's enemies, in the player's own pixels (small.py). Each starts from something of Terraria's and ends up
somebody. Four frames: calm, calm, angry, angry. Angry is the same feet and the same body with a new face, one arm and one
prop: nobody's arms go up and nobody's legs fly.

  python3 tools/art/house_foes.py [preview.png]
"""
import os, sys
from small import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes')
PU, WO, RE, WH, GO = ('#8258e0', '#4f3a96'), ('#c08050', '#7c4a38'), ('#d8486c', '#8c2c50'), ('#efe8ff', '#b0a4e0'), ('#f0c050', '#b07838')
SHADE = '#2b1f5c'
BL, GR, SL, PK = ('#5b7ad4', '#33458f'), ('#9cbc64', '#5a7c48'), ('#62a2ee', '#3563bc'), ('#ea6c94', '#a43a66')


def footman(f):
    """Settley: chair and all, no taller than somebody sitting down. One leg over the other, a bell on his knee."""
    riled, u = f >= 2, f % 2
    p = Draw(30, 36)
    p.limb([(20, 26), (23, 30), (25, 34)], 2.4, 2, WO); p.limb([(12, 26), (12, 34)], 2.4, 2, WO)
    p.limb([(22, 27), (25, 20), (25, 12), (21, 6), (15, 4), (10, 6)], 5, 3.4, WO)
    p.limb([(21, 23), (22, 15), (19, 9), (14, 8)], 3, 2, RE, line=None)
    p.dots(GO[0], (24, 10), (25, 16), (24, 22), (17, 4))
    # the leg he stands on, then the seat
    p.limb([(16, 26), (14, 28), (14, 33)], 3, 2.4, (WH[1], WH[1])); p.shape([(8, 33), (12, 32), (15, 32), (15, 34), (8, 34)], K, line=None); p.dots(GO[0], (13, 32))
    p.shape([(8, 26), (12, 24), (22, 24), (23, 27), (9, 28)], RE[0], line=K); p.box(10, 27, 12, 1, GO[1])
    # coat, with the shirt in front
    y = u * (0 if riled else 1)
    p.shape([(12, 16 + y), (17, 15 + y), (21, 18 + y), (22, 25), (20, 28), (17, 26), (12, 26), (11, 21 + y)], PU[0]); p.fill([(18, 18 + y), (21, 19 + y), (22, 25), (19, 27), (17, 25), (19, 22 + y)], PU[1]); p.fill([(12, 17 + y), (14, 17 + y), (14, 25), (12, 25)], WH[0]); p.dots(GO[0], (13, 21 + y), (13, 23 + y))
    # the leg over it: only its foot goes
    p.limb([(17, 25), (11, 22), (8, 23)], 4.4, 3.4, WH); p.limb([(8, 23), (6, 26), (5, 28)], 3, 2.4, WH, line=K)
    fy = 28 - u * 1
    p.shape([(1, fy + 1), (3, fy), (6, fy - 1), (7, fy + 1), (5, fy + 2), (1, fy + 2)], K, line=None); p.dots(GO[0], (5, fy))
    # a head that's only shade
    hx, hy = (-1, 0) if riled else (0, y)
    p.shape([(8 + hx, 12 + hy), (8 + hx, 9 + hy), (11 + hx, 6 + hy), (16 + hx, 6 + hy), (19 + hx, 9 + hy), (19 + hx, 13 + hy), (16 + hx, 16 + hy), (11 + hx, 16 + hy)], SHADE, line=K)
    if riled:
        p.box(9 + hx, 9, 2, 3, GO[0]); p.box(12 + hx, 9, 2, 3, GO[0]); p.dots(SHADE, (9 + hx, 9), (10 + hx, 9), (10 + hx, 10), (12 + hx, 9), (13 + hx, 9), (12 + hx, 10))
    else:
        # half shut, both of them: he's looking at your shoes
        p.box(9, 10 + hy, 3, 2, GO[0]); p.box(13, 10 + hy, 3, 2, GO[0])
    # a spring has got out of his stuffing
    sx = 9 + hx + u
    p.path([(11 + hx, 6 + hy), (sx + 1, 4 + hy), (sx - 1, 3 + hy), (sx + 1, 2 + hy), (sx - 1, 1 + hy)], GO[0])
    p.shape([(10 + hx, 16 + hy), (17 + hx, 15 + hy), (18 + hx, 17 + hy), (14 + hx, 18 + hy), (10 + hx, 18 + hy)], WH[0], line=K); p.dots(WH[1], (12 + hx, 17 + hy), (14 + hx, 16 + hy), (16 + hx, 17 + hy))
    # the near arm, close to him; the bell's on his knee, or held up by his own shoulder
    if not riled:
        p.limb([(18, 19 + y), (17, 22 + y), (12, 22 + y)], 3.6, 3, PU, line=None); p.path([(16, 24 + y), (12, 23 + y)], K)
        p.shape([(10, 21 + y), (12, 20 + y), (12, 22 + y), (10, 22 + y)], PU[1], line=None)
    else:
        p.limb([(18, 19), (14, 22), (9, 20)], 3.6, 3, PU, line=None); p.path([(15, 24), (11, 23)], K)
        p.shape([(6, 19), (8, 18), (9, 20), (7, 21)], PU[1], line=K); b = u * 1
        p.shape([(3 + b, 17), (4 + b, 14), (6 + b, 14), (7 + b, 17)], GO[0], line=K); p.dots(GO[1], (6 + b, 16)); p.dots(GO[0], (1, 14 + b), (9, 13 + b))
    return p


def clasp(f):
    """Lady Clasp: in her chest up to the waist, leaning on it. Her face is the lock; the rest of her is tongue."""
    riled, u = f >= 2, f % 2
    p = Draw(32, 38)
    y = 0 if riled else u
    # the lid behind her
    p.shape([(12, 25), (12, 15), (15, 11), (22, 10), (27, 13), (28, 25)], WO[1], line=K); p.path([(14, 15), (17, 12), (22, 11)], WO[0]); p.dots(WH[0], (13, 22), (13, 18), (27, 21), (26, 17))
    # hair, down one side and over the edge
    p.limb([(16, 5 + y), (22, 8 + y), (24, 15 + y), (22, 21), (23, 25)], 7, 5, RE)
    # the dress, and the far arm on her hip
    p.limb([(21, 18 + y), (25, 21), (22, 24)], 3, 2.6, (PU[1], PU[1]))
    p.shape([(13, 17 + y), (19, 16 + y), (22, 20 + y), (21, 27), (12, 27), (13, 22 + y)], PU[0]); p.fill([(18, 18 + y), (21, 20 + y), (21, 27), (17, 27)], PU[1]); p.shape([(14, 16 + y), (18, 16 + y), (17, 19 + y), (15, 19 + y)], WH[0], line=None); p.dots(GO[0], (15, 21 + y), (15, 24 + y))
    # the face
    p.shape([(9, 13 + y), (9, 7 + y), (11, 5 + y), (17, 5 + y), (19, 8 + y), (19, 13 + y), (16, 16 + y), (12, 16 + y)], GO[0], line=K); p.fill([(17, 7 + y), (19, 8 + y), (19, 13 + y), (16, 16 + y), (15, 14 + y)], GO[1])
    p.limb([(10, 6 + y), (13, 4 + y), (18, 5 + y)], 4, 5, RE)
    p.shape([(12, 2 + y), (12, 0 + y), (14, 1 + y), (15, 0 + y), (17, 1 + y), (17, 2 + y)], GO[0], line=K)
    if riled:
        p.dots(K, (10, 8), (11, 9), (12, 9), (15, 9), (16, 8), (17, 8)); p.dots(RE[0], (11, 10), (16, 10)); p.dots(WH[0], (10, 10), (15, 10))
        p.box(11, 11, 6, 4, K); p.dots(WH[0], (11, 11), (13, 11), (15, 11), (12, 14), (16, 14)); p.box(13, 13, 2, 1 + u, RE[0])
    else:
        p.box(10, 9 + y, 2, 1, K); p.box(15, 9 + y, 2, 1, K); p.dots(WH[0], (11, 10 + y), (15, 10 + y))
        p.box(13, 11 + y, 2, 2, K); p.box(13, 13 + y, 1, 2, K); p.dots(RE[0], (14, 13 + y))
    # her box
    p.slab(4, 26, 26, 11, WO[0]); p.box(5, 32, 24, 1, WO[1]); p.box(5, 34, 24, 2, WO[1]); p.box(16, 29, 6, 1, WO[1]); p.slab(2, 24, 29, 4, GO[0]); p.box(3, 26, 27, 1, GO[1])
    for x in (6, 24):
        p.box(x, 28, 3, 8, GO[1]); p.box(x, 28, 1, 8, GO[0])
    p.shape([(15, 28), (19, 28), (18, 32), (16, 32)], GO[0], line=K); p.dots(K, (17, 29), (17, 30))
    # the end of the hair hangs over the front; the near arm lies along the edge
    p.limb([(23, 23), (24, 27), (22, 30), (20 - (u if riled else 0), 32)], 4, 2, RE)
    if not riled:
        p.limb([(14, 20 + y), (10, 23), (6, 22)], 3.4, 2.8, PU); p.shape([(3, 22), (5, 21), (6, 23), (4, 24)], PU[1], line=K); p.dots(GO[0], (7, 22), (7, 23))
    else:
        p.limb([(14, 20), (10, 21), (6, 18)], 3.4, 2.8, PU); p.shape([(1, 16 + u), (4, 15 + u), (6, 17), (5, 18), (2, 17 + u)], PU[1], line=K); p.dots(GO[0], (7, 18), (7, 19))
    return p


def unblink(f):
    """The night watch: an eye in a cap, with a lantern he doesn't need. The one thing about him is that it's open."""
    riled, u = f >= 2, f % 2
    p = Draw(32, 37)
    y = 0 if riled else u
    # what's left of its nerve, down his back
    p.limb([(20, 14 + y), (25, 17 + y), (28, 15 + y + (u if riled else 0))], 3, 1.6, RE)
    p.limb([(19, 18 + y), (23, 22 + y), (27, 22 + y)], 3, 1.6, RE)
    # legs, then a coat too long for him
    p.limb([(13, 29), (12, 33)], 3, 2.6, (BL[1], BL[1])); p.limb([(18, 29), (19, 33)], 3, 2.6, (BL[1], BL[1]))
    p.shape([(8, 35), (8, 34), (10, 33), (10, 31), (14, 31), (14, 35)], WO[1]); p.box(10, 31, 5, 1, WO[0]); p.shape([(16, 35), (16, 34), (17, 33), (17, 31), (21, 31), (21, 35)], WO[1])
    p.shape([(11, 20 + y), (18, 19 + y), (21, 24), (24, 30), (19, 31), (16, 30), (11, 31), (10, 26)], BL[0]); p.fill([(17, 20 + y), (20, 23), (24, 30), (19, 31), (16, 30), (18, 25)], BL[1]); p.dots(GO[0], (12, 24 + y), (12, 27))
    # the eye
    p.oval(5, 4 + y, 18, 17, WH[0]); p.fill([(20, 7 + y), (22, 11 + y), (21, 16 + y), (17, 20 + y), (12, 20 + y), (18, 16 + y)], WH[1])
    p.path([(22, 12 + y), (19, 13 + y), (17, 11 + y)], RE[0]); p.path([(20, 17 + y), (17, 16 + y)], RE[0])
    if riled:
        p.oval(6, 8, 9, 10, RE[0], line=RE[1]); p.oval(8, 11, 4, 4, K, line=None); p.dots(WH[0], (8, 10)); p.path([(5, 7), (9, 8), (14, 7)], K); p.path([(16, 9), (19, 9)], RE[0])
    else:
        p.oval(6, 8 + y, 9, 10, SL[0], line=SL[1]); p.oval(8, 10 + y, 4, 6, K, line=None); p.dots(WH[0], (8, 10 + y), (8, 11 + y))
    # his cap
    p.shape([(7, 6 + y), (8, 3 + y), (12, 1 + y), (18, 1 + y), (22, 4 + y), (22, 7 + y)], BL[0]); p.fill([(17, 1 + y), (22, 4 + y), (22, 7 + y), (17, 7 + y)], BL[1]); p.shape([(3, 7 + y), (8, 6 + y), (16, 6 + y), (16, 7 + y)], BL[1]); p.dots(GO[0], (11, 3 + y), (11, 4 + y), (10, 4 + y), (12, 4 + y))
    # the lantern: hung from his hand, or held out at you
    a, b = ((6, 24), 25) if riled else ((7, 25 + y), 27 + y)
    p.limb([(13, 22 + y), (11, 25 + y), a], 3.4, 2.8, BL); p.dots(GO[0], (a[0] + 2, a[1]), (a[0] + 2, a[1] + 1)); p.oval(a[0] - 2, a[1] - 1, 3, 3, WH[0])
    x = a[0] - 3
    p.box(x + 1, b, 2, 1, K); p.slab(x - 1, b + 1, 6, 7, GO[1]); p.box(x + 1, b + 3, 2, 3, RE[0] if riled else '#fff0d0')
    if riled and u:
        p.dots(RE[0], (x - 2, b + 3), (x - 2, b + 6))
    return p


def knocks(f):
    """Mr. Knocks brought his own door. He's behind it, politely, up to one eye."""
    riled, u = f >= 2, f % 2
    p = Draw(34, 40)
    y = 0 if riled else u
    # legs that never match
    p.limb([(20, 30), (19, 36)], 3.4, 3, (WH[1], WH[1])); p.limb([(26, 30), (27, 36)], 3.4, 3, PU)
    p.shape([(14, 37), (18, 36), (21, 36), (21, 38), (14, 38)], WO[1]); p.shape([(24, 38), (24, 37), (26, 36), (28, 36), (28, 38)], GR[0]); p.dots(K, (25, 38), (24, 36))
    # tail coat
    p.shape([(18, 19 + y), (26, 18 + y), (30, 23 + y), (32, 32), (28, 34), (26, 31), (18, 32)], PU[0]); p.fill([(25, 18 + y), (30, 23 + y), (32, 32), (28, 34), (26, 31), (27, 25)], PU[1]); p.fill([(18, 20 + y), (21, 20 + y), (20, 27), (18, 28)], WH[0])
    # a big square head
    hx = -2 if riled else 0
    p.shape([(16 + hx, 5 + y), (27 + hx, 5 + y), (28 + hx, 13 + y), (26 + hx, 18 + y), (18 + hx, 18 + y), (16 + hx, 13 + y)], GR[0]); p.fill([(25 + hx, 6 + y), (28 + hx, 6 + y), (28 + hx, 13 + y), (26 + hx, 18 + y), (22 + hx, 18 + y), (25 + hx, 13 + y)], GR[1])
    p.shape([(15 + hx, 7 + y), (15 + hx, 3 + y), (19 + hx, 1 + y), (27 + hx, 1 + y), (29 + hx, 4 + y), (29 + hx, 9 + y), (27 + hx, 9 + y), (26 + hx, 6 + y), (23 + hx, 5 + y), (21 + hx, 6 + y), (18 + hx, 5 + y)], K, line=None)
    p.dots(RE[0], (20 + hx, 19 + y), (22 + hx, 19 + y)); p.box(19 + hx, 19 + y, 4, 1, RE[0]); p.dots(K, (24 + hx, 11 + y), (24 + hx, 13 + y)); p.box(27 + hx, 11 + y, 2, 2, GO[1])
    if riled:
        p.box(16 + hx, 8, 3, 1, K); p.box(21 + hx, 8, 3, 1, K); p.box(17 + hx, 9, 2, 2, WH[0]); p.box(21 + hx, 9, 2, 2, WH[0]); p.dots(RE[0], (17 + hx, 10), (21 + hx, 10))
        p.box(17 + hx, 13, 7, 3 + u, K); p.box(18 + hx, 13, 5, 1, WH[0]); p.dots(WH[0], (18 + hx, 15 + u), (22 + hx, 15 + u))
    else:
        p.box(18, 9 + y, 3, 3, WH[0]); p.box(18, 10 + y, 1, 2, K); p.box(23, 10 + y, 2, 1, K); p.box(18, 15 + y, 5, 1, K); p.dots(WH[0], (19, 15 + y)); p.dots(K, (23, 14 + y))
    # the door: up on its end in front of him, or slammed down at a slant
    if not riled:
        p.slab(4, 6, 12, 33, WO[0]); p.box(13, 7, 2, 31, WO[1])
        p.box(6, 10, 6, 9, WO[1]); p.box(6, 23, 6, 11, WO[1]); p.box(7, 11, 5, 8, WO[0]); p.box(7, 24, 5, 10, WO[0]); p.dots(GO[0], (12, 21), (12, 22))
        p.box(12, 5 + y, 5, 3, GR[0]); p.box(12, 7 + y, 5, 1, GR[1]); p.box(11, 5 + y, 1, 3, K); p.dots(K, (13, 7 + y), (15, 7 + y))
        p.limb([(25, 23 + y), (22, 26 + y), (17, 25 + y)], 4, 3.2, PU); p.box(16, 24 + y, 1, 3, WH[0]); p.oval(12, 23 + y, 4, 4, GR[0])
        if u:
            p.dots(GO[0], (10, 21), (10, 23))
    else:
        t = u
        p.shape([(4, 10 + t), (13, 7 + t), (17, 36), (8, 38)], WO[0]); p.fill([(11, 8 + t), (13, 7 + t), (17, 36), (15, 37)], WO[1])
        p.fill([(6, 13 + t), (10, 12 + t), (11, 20 + t), (7, 21 + t)], WO[1]); p.fill([(9, 25), (12, 24), (13, 32), (10, 33)], WO[1]); p.path([(5, 22), (8, 24), (7, 27), (11, 30)], K); p.dots(GO[0], (13, 22), (13, 23))
        p.limb([(25, 22), (20, 25), (16, 23)], 4, 3.2, PU); p.box(15, 22, 1, 3, WH[0]); p.oval(11, 21, 4, 4, GR[0]); p.box(10, 7 + t, 4, 3, GR[0]); p.dots(K, (11, 9 + t), (13, 9 + t))
    return p


def surge(f):
    """King Slime sulking, and the one who holds the reins. He's eaten the evidence."""
    riled, u = f >= 2, f % 2
    p = Draw(50, 56)
    s = PK if riled else SL
    y = u
    # the slime: a heap with its weight at the back
    p.shape([(3, 51), (5, 45), (6, 34 + y), (10, 27 + y), (18, 23 + y), (28, 23 + y), (35, 27 + y), (39, 36 + y), (41, 44), (46, 48), (48, 52), (45, 54), (6, 54)], s[0], bend=False)
    p.fill([(33, 26 + y), (36, 28 + y), (39, 36 + y), (41, 44), (46, 48), (48, 52), (45, 54), (6, 54), (3, 51), (4, 48), (18, 49), (30, 47), (35, 40)], s[1])
    p.path([(8, 34 + y), (11, 29 + y), (15, 26 + y)], WH[0]); p.dots(WH[0], (8, 37 + y))
    # a stair and a spoon
    p.path([(26, 51), (31, 51)], s[0]); p.oval(31, 50, 4, 3, s[0], line=None); p.path([(38, 47), (38, 49), (40, 49), (40, 51)], s[0]); p.dots(GO[0], (35, 44))
    if riled:
        p.path([(9, 32 + y), (15, 35 + y)], K); p.path([(27, 35 + y), (33, 32 + y)], K); p.box(11, 35 + y, 4, 3, WH[0]); p.box(27, 35 + y, 4, 3, WH[0]); p.dots(K, (12, 36 + y), (12, 37 + y), (28, 36 + y), (28, 37 + y)); p.dots(K, (11, 34 + y), (12, 34 + y), (30, 34 + y), (29, 34 + y))
        p.shape([(10, 41 + y), (31, 40 + y), (32, 43), (28, 47 + u), (14, 47 + u), (9, 44)], K, line=None)
        for x in (12, 16, 21, 26):
            p.box(x, 41 + y, 2, 2, WH[0])
        p.box(16, 46 + u, 9, 1, RE[0]); p.box(18, 45 + u, 6, 1, RE[0])
    else:
        # heavy lids, and he isn't looking at you
        for x in (10, 21):
            p.box(x, 34 + y, 7, 1, K); p.box(x, 35 + y, 7, 3, WH[0]); p.box(x, 35 + y, 3, 3, K)
        p.path([(12, 46), (15, 44 + y), (22, 44 + y), (25, 46)], K)
    # the rider, knees up
    r = y
    p.limb([(26, 11 + r), (31, 12 + r), (34, 10 + r + (u if riled else 0))], 2.4, 1.4, RE)
    p.shape([(17, 16 + r), (24, 15 + r), (28, 19 + r), (28, 24 + r), (15, 24 + r), (14, 20 + r)], PU[0]); p.fill([(24, 15 + r), (28, 19 + r), (28, 24 + r), (22, 24 + r), (24, 20 + r)], PU[1]); p.box(16, 21 + r, 10, 1, RE[0])
    p.shape([(12, 25 + r), (16, 23 + r), (18, 24 + r), (17, 26 + r), (12, 26 + r)], K, line=None); p.shape([(24, 25 + r), (27, 23 + r), (30, 24 + r), (29, 26 + r), (24, 26 + r)], K, line=None)
    p.shape([(14, 13 + r), (14, 8 + r), (17, 5 + r), (23, 5 + r), (26, 8 + r), (26, 13 + r), (23, 16 + r), (17, 16 + r)], '#46389a'); p.box(14, 8 + r, 13, 2, RE[0]); p.box(23, 8 + r, 4, 2, RE[1])
    p.box(14, 10 + r, 10, 4, SHADE); p.box(15, 11 + r, 2, 2, WH[0]); p.box(19, 11 + r, 2, 2, WH[0])
    if riled:
        p.dots(SHADE, (16, 11 + r), (19, 11 + r))
    p.shape([(16, 4 + r), (16, 1 + r), (18, 3 + r), (20, 0 + r), (22, 3 + r), (24, 1 + r), (24, 4 + r)], GO[0], line=K); p.dots(RE[0], (20, 3 + r))
    # reins: both hands on them, or one of them's pointing at you
    p.path([(17, 21 + r), (12, 26 + r), (7, 33 + y), (8, 40 + y), (10, 43 + y)], RE[1]); p.path([(25, 21 + r), (33, 27 + y), (35, 35 + y), (32, 42 + y)], RE[1])
    p.limb([(26, 18 + r), (26, 20 + r), (24, 21 + r)], 3, 2.6, (PU[1], PU[1]), line=None); p.box(23, 20 + r, 2, 2, WH[0])
    if riled:
        p.limb([(17, 18 + r), (13, 19 + r), (9, 18 + r)], 3.4, 2.8, PU); p.box(5, 17 + r, 3, 2, WH[0]); p.box(3, 17 + r, 2, 1, WH[0]); p.box(4, 19 + r, 4, 1, K); p.box(3, 16 + r, 5, 1, K)
    else:
        p.limb([(17, 18 + r), (15, 20 + r), (17, 21 + r)], 3.4, 2.8, PU); p.box(17, 20 + r, 2, 2, WH[0])
    return p


def tock(f):
    """Old Tock: a grandfather clock with a stoop, out on a neck of wood. He leans on a hand of his own; it isn't moving."""
    riled, u = f >= 2, f % 2
    p = Draw(42, 58)
    y = 0 if riled else u
    # legs in stockings
    p.limb([(20, 46), (19, 53)], 3.6, 3, WH); p.limb([(28, 46), (28, 53)], 3.6, 3, (WH[1], WH[1])); p.shape([(13, 55), (17, 53), (21, 53), (21, 56), (13, 56)], RE[0]); p.shape([(23, 55), (26, 53), (30, 53), (30, 56), (23, 56)], RE[1]); p.box(18, 50, 4, 1, GO[0]); p.box(27, 50, 4, 1, GO[0])
    # a cape off one shoulder
    p.shape([(25, 17 + y), (31, 16 + y), (36, 24), (38, 38), (39, 50 + (u if riled else 0)), (35, 48), (32, 51), (29, 44)], PU[0]); p.fill([(33, 20 + y), (36, 24), (38, 38), (39, 50), (35, 48), (34, 34)], PU[1])
    # his case, with the door open on nothing much
    p.shape([(17, 20 + y), (28, 18 + y), (31, 28), (32, 40), (34, 46), (14, 46), (16, 40), (17, 30)], WO[0]); p.fill([(27, 19 + y), (31, 28), (32, 40), (34, 46), (27, 46), (28, 34)], WO[1]); p.box(15, 43, 18, 1, WO[1])
    p.fill([(19, 28), (25, 27), (25, 41), (19, 41)], K); s = -1 if u else 1
    p.path([(22, 28), (22 + s, 36)], GO[1]); p.oval(21 + s, 35, 4, 4, GO[0], line=None)
    p.limb([(27, 20 + y), (23, 17 + y), (17, 16 + y)], 7, 6, WO)
    # the face
    hx, hy = 0, y
    p.oval(2 + hx, 3 + hy, 20, 20, WO[1]); p.oval(3 + hx, 3 + hy, 18, 18, WO[0], line=None); p.oval(4 + hx, 5 + hy, 16, 16, WH[0], line=WO[1])
    for x, z in ((12, 6), (18, 12), (12, 19), (5, 12)):
        p.dots(WO[1], (x + hx, z + hy))
    p.shape([(9, 3 + hy), (9, 1 + hy), (11, 2 + hy), (12, 0 + hy), (13, 2 + hy), (15, 1 + hy), (15, 3 + hy)], GO[0], line=K)
    # two eyes, and his hands for a mouth: hanging down like a moustache, or up in a V, showing his teeth
    for x in (6, 12):
        p.box(x, 9 + hy, 3, 4, K); p.dots(WH[0], (x + 1, 9 + hy), (x + 2, 9 + hy)) if riled and x == 6 else None; p.dots(WH[0], (x, 9 + hy), (x + 1, 9 + hy)) if riled and x == 12 else None
        if riled:
            p.dots(RE[0], (x + 1, 11), (x + 1, 12))
    if riled:
        for a, b in (((10, 18), (5, 14)), ((9, 18), (5, 15)), ((10, 18), (15, 14)), ((11, 18), (15, 15))):
            p.path([a, b], K)
        p.box(9, 17, 3, 2, GO[0])
    else:
        for a, b in (((10, 14 + hy), (4, 18 + hy)), ((9, 14 + hy), (5, 18 + hy)), ((10, 14 + hy), (15, 17 + hy)), ((11, 14 + hy), (15, 18 + hy))):
            p.path([a, b], K)
        p.box(9, 13 + hy, 3, 2, GO[0])
    # near arm and the stick, which is a hand off a bigger clock
    p.shape([(22, 20 + y), (26, 18 + y), (29, 20 + y), (28, 22 + y), (23, 23 + y)], GO[0], line=K)
    if not riled:
        p.limb([(25, 23 + y), (20, 30 + y), (12, 29 + y)], 4.6, 3.6, PU); p.box(13, 28 + y, 1, 4, GO[0])
        p.box(8, 31, 2, 25, GO[1]); p.box(8, 31, 1, 25, GO[0]); p.box(7, 31, 1, 24, K); p.box(10, 31, 1, 24, K); p.shape([(6, 56), (11, 56), (9, 53), (8, 53)], GO[1], line=K); p.oval(7, 28 + y, 5, 4, WH[0])
    else:
        d = u
        p.path([(3, 32 + d), (22, 27 + d)], K); p.path([(3, 34 + d), (22, 29 + d)], K); p.path([(2, 33 + d), (22, 28 + d)], GO[0]); p.shape([(1, 33 + d), (6, 29 + d), (8, 35 + d)], GO[0], line=K)
        p.limb([(25, 23), (21, 30), (15, 30 + d)], 4.6, 3.6, PU); p.box(16, 28 + d, 1, 4, GO[0]); p.oval(11, 28 + d, 5, 4, WH[0])
    return p


ALL = dict(Chair=footman, Eye=unblink, Mimic=clasp, Zombie=knocks, Slime=surge, Clock=tock)

if __name__ == '__main__':
    out, x = Image.new('RGBA', (240, 124), c('#7a72ab')), 3
    for name, draw in ALL.items():
        frames = [draw(f) for f in range(4)]
        for f in frames:
            box, solid, n = f.p.im.getbbox(), sum(1 for q in f.p.im.getdata() if q[3]), len(colours(f.p.im))
            boss = name in ('Slime', 'Clock')
            assert box[2] - box[0] <= (50 if boss else 34) and box[3] - box[1] <= (60 if boss else 40), f'{name}: {box}'
        print(name, box[2] - box[0], box[3] - box[1], 'solid', solid * 9 // 4, 'colours', n)
        sheet(frames).save(f'{OUT}/{name}.png')
        out.alpha_composite(frames[0].p.im, (x, 60 - frames[0].h)); out.alpha_composite(frames[2].p.im, (x, 122 - frames[2].h)); x += frames[0].w + 4
    if len(sys.argv) > 1:
        out.resize((240 * 8, 124 * 8), 0).save(sys.argv[1])
