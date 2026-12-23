"""
Cold Storage's people in the player's own pixels (1.5 map pixels each): small, calm, two tones to a stuff. Angry is the same
person in the same spot: another face, one arm and one thing in it.
  python3 tools/art/cold_people.py            saves the sheets
  python3 tools/art/cold_people.py out.png    a page of them to look at
"""
import os, sys
from darkart import *
from look_test import Draw

K = '#120c22'
W, S = '#f4f6ff', '#a9b9ea'            # snow, and in the shade
N, ND = '#5468c4', '#333d85'           # navy
O, OD = '#ff9a3e', '#b8502e'           # carrots, beaks, beards
R, RD = '#e23a54', '#8c2048'           # red wool
C, F, FD = '#ffe0ac', '#ea9556', '#a24c3e'   # fur
T, TD = '#9a6248', '#5a3238'           # wood, leather
M, MD = '#a0a9d0', '#5f6694'           # steel
I, ID = '#8adcfa', '#4a86dc'           # ice
P, PD = '#ea4f9e', '#8f2c7c'           # her pink
B, BD = '#f4e4c0', '#ab8c74'           # bone


def tagsby(f):
    """The penguin at the gate: a cap that's too big, and a thermometer as tall as he is."""
    riled, u = f >= 2, f % 2
    p = Draw(30, 37, 1); y = 0 if riled else u; hx = -1 if riled else 0
    # tail and feet
    p.shape([(21, 30), (26, 33), (27, 35), (20, 34)], ND)
    p.shape([(9, 34), (12, 33), (14, 35), (8, 35)], O); p.shape([(17, 34), (20, 33), (21, 35), (15, 35)], O)
    # back, belly
    p.shape([(11, 15 + y), (17, 14 + y), (21, 18 + y), (23, 25), (22, 31), (18, 33), (11, 33), (8, 29), (8, 21 + y)], N)
    p.fill([(19, 17 + y), (21, 18 + y), (23, 25), (22, 31), (18, 33), (17, 32), (20, 27), (20, 21 + y)], ND)
    p.fill([(10, 18 + y), (13, 17 + y), (15, 22 + y), (15, 28), (13, 32), (10, 32), (8, 28), (8, 21 + y)], W); p.fill([(14, 26), (15, 28), (13, 32), (10, 32), (12, 30)], S)
    # head
    p.shape([(8 + hx, 14 + y), (8 + hx, 9 + y), (18 + hx, 8 + y), (20 + hx, 11 + y), (19 + hx, 16 + y), (15 + hx, 18 + y), (10 + hx, 17 + y)], N)
    p.fill([(18 + hx, 9 + y), (20 + hx, 11 + y), (19 + hx, 16 + y), (15 + hx, 18 + y), (17 + hx, 14 + y)], ND)
    p.fill([(8 + hx, 10 + y), (13 + hx, 10 + y), (14 + hx, 13 + y), (12 + hx, 16 + y), (9 + hx, 16 + y), (8 + hx, 14 + y)], W)
    p.dots(S, (12 + hx, 15 + y), (11 + hx, 16 + y)); p.box(11 + hx, (13 if riled else 11) + y, 1, 2 if riled else 3, K)
    if riled:
        p.path([(9 + hx, 13), (13 + hx, 11)], K)
        p.shape([(3 + hx, 12), (8 + hx, 11), (8 + hx, 13)], O); p.shape([(5 + hx, 17), (8 + hx, 15), (9 + hx, 17)], O); p.box(6 + hx, 14, 3, 2, RD)
    else:
        p.shape([(4, 14 + y), (8, 12 + y), (9, 15 + y), (5, 15 + y)], O); p.dots(OD, (6, 15 + y), (7, 15 + y), (8, 15 + y))
    # the cap: soft on top, and a hard peak
    p.shape([(7 + hx, 6 + y), (8 + hx, 3 + y), (13 + hx, 1 + y), (20 + hx, 2 + y), (22 + hx, 4 + y), (19 + hx, 8 + y), (8 + hx, 8 + y)], R); p.fill([(18 + hx, 3 + y), (22 + hx, 4 + y), (19 + hx, 8 + y), (14 + hx, 8 + y)], RD)
    p.box(8 + hx, 7 + y, 11, 1, RD); p.shape([(4 + hx, 9 + y), (6 + hx, 8 + y), (13 + hx, 8 + y), (12 + hx, 9 + y)], RD); p.box(10 + hx, 4 + y, 2, 2, O)
    # the thermometer: stood in front of him, or held out at you
    if riled:
        p.shape([(3, 21 + u), (16, 24 + u), (16, 26 + u), (3, 23 + u)], W); p.path([(4, 22 + u), (12, 24 + u)], R); p.shape([(0, 20 + u), (2, 19 + u), (4, 21 + u), (3, 24 + u), (0, 23 + u)], R); p.dots(W, (1, 21 + u))
        p.limb([(18, 20), (16, 25), (12, 25 + u)], 5, 4, (N, ND), line=K)
    else:
        p.slab(1, 9, 4, 24, W); p.box(3, 10, 1, 21, S); p.box(2, 17 - u, 1, 14 + u, R); p.shape([(1, 31), (4, 31), (5, 33), (4, 35), (1, 35), (0, 33)], R); p.dots(W, (1, 32)); p.dots(K, (3, 13), (3, 16), (3, 19))
        p.limb([(18, 20 + y), (15, 25 + y), (7, 24 + y)], 5, 4, (N, ND), line=K); p.box(4, 23 + y, 2, 2, ND)
    return p


def flinka(f):
    """A flinx with her arms round herself, so they don't go round anybody else."""
    riled, u = f >= 2, f % 2
    p = Draw(30, 34, 1); y = u if not riled else 0; hx = -1 if riled else 0
    # back paws
    p.shape([(8, 30), (12, 29), (13, 32), (6, 32)], FD); p.shape([(17, 30), (21, 29), (22, 32), (15, 32)], FD)
    # one tuft of a body
    p.shape([(9, 15 + y), (17, 12 + y), (22, 15 + y), (26, 15 + y), (24, 19), (27, 22), (24, 24), (26, 28), (22, 29), (19, 31), (10, 31), (7, 27), (7, 20 + y)], F)
    p.fill([(22, 17 + y), (24, 19), (27, 22), (24, 24), (26, 28), (22, 29), (19, 31), (12, 31), (19, 27), (22, 23)], FD)
    p.fill([(9, 19 + y), (13, 20 + y), (13, 27), (10, 30), (7, 27)], C)
    # ears: the back one, then the near one
    p.shape([(9 + hx, 8 + y), (7 + hx, 3 + y), (9 + hx, 0 + y), (13 + hx, 2 + y), (14 + hx, 8 + y)], F); p.fill([(9 + hx, 3 + y), (10 + hx, 2 + y), (12 + hx, 4 + y), (12 + hx, 7 + y), (10 + hx, 7 + y)], FD)
    # head
    p.shape([(6 + hx, 16 + y), (6 + hx, 11 + y), (9 + hx, 7 + y), (16 + hx, 6 + y), (20 + hx, 10 + y), (22 + hx, 15 + y), (18 + hx, 18 + y), (9 + hx, 19 + y)], F); p.fill([(18 + hx, 9 + y), (22 + hx, 15 + y), (18 + hx, 18 + y), (12 + hx, 19 + y), (18 + hx, 14 + y)], FD)
    p.shape([(16 + hx, 9 + y), (18 + hx, 3 + y), (22 + hx, 0 + y), (25 + hx, 2 + y), (24 + hx, 6 + y), (20 + hx, 11 + y)], F); p.fill([(20 + hx, 4 + y), (23 + hx, 2 + y), (23 + hx, 5 + y), (19 + hx, 9 + y)], C)
    p.fill([(6 + hx, 11 + y), (9 + hx, 9 + y), (14 + hx, 9 + y), (15 + hx, 14 + y), (12 + hx, 18 + y), (8 + hx, 18 + y), (6 + hx, 16 + y)], C)
    p.shape([(3 + hx, 13 + y), (5 + hx, 11 + y), (8 + hx, 12 + y), (8 + hx, 14 + y), (6 + hx, 15 + y), (4 + hx, 15 + y)], P); p.dots(W, (5 + hx, 12 + y))
    if riled:
        p.box(8 + hx, 10, 1, 2, K); p.box(13 + hx, 10, 1, 2, K); p.path([(6 + hx, 8), (9 + hx, 10)], K); p.path([(12 + hx, 10), (15 + hx, 8)], K)
        p.box(9 + hx, 16, 4, 2, K); p.dots(W, (9 + hx, 16), (12 + hx, 16)); p.dots(P, (10 + hx, 17), (11 + hx, 17))
    else:
        p.box(9, 10 + y, 1, 2, K); p.box(13, 10 + y, 1, 2, K); p.dots(FD, (12, 8 + y), (13, 8 + y), (9, 8 + y)); p.dots(K, (9, 16 + y), (10, 17 + y), (11, 16 + y))
    # the arm across, and a mitten: holding on, or held up
    if riled:
        p.limb([(18, 21), (14, 26), (6, 24)], 5, 4, (F, FD)); p.shape([(1 - u, 24), (1 - u, 20), (3 - u, 18), (5 - u, 19), (6 - u, 24), (4 - u, 26)], R); p.dots(W, (2 - u, 20), (3 - u, 22), (2 - u, 24)); p.dots(RD, (5 - u, 23), (5 - u, 24), (4 - u, 25))
    else:
        p.limb([(19, 20 + y), (17, 26), (10, 26)], 5, 4, (F, FD)); p.shape([(4, 26), (6, 23), (9, 24), (10, 27), (7, 28), (5, 28)], R); p.dots(W, (6, 25), (8, 26)); p.dots(RD, (7, 28), (9, 27))
        p.shape([(20, 18 + y), (23, 17 + y), (24, 20 + y), (22, 22 + y), (20, 21 + y)], R); p.dots(W, (22, 19 + y))
    return p


def drifton(f):
    """A snowman who keeps the sky off himself. His umbrella's been up so long it has forgotten how to be straight."""
    riled, u = f >= 2, f % 2
    p = Draw(33, 40, 1); y = 0 if riled else u
    p.shape([(5, 37), (10, 36), (26, 36), (30, 38), (24, 39), (8, 39)], I, line=None); p.box(12, 39, 9, 1, S)
    if not riled:
        # the umbrella over him
        p.shape([(1, 13), (2, 7), (6, 3), (12, 1), (18, 1), (24, 4), (27, 9), (23, 8), (20, 10), (16, 7), (12, 10), (8, 8), (5, 11)], R)
        p.fill([(18, 2), (24, 4), (27, 9), (23, 8), (20, 10), (18, 7), (19, 4)], RD); p.path([(11, 2), (8, 5), (7, 8)], RD); p.path([(4, 6), (6, 4)], W); p.box(14, 0, 1, 1, T)
        p.box(8, 7, 1, 22, T); p.dots(TD, (8, 28), (7, 29), (6, 28))
    # two and a half snowballs
    p.shape([(9, 32), (10, 28), (14, 26), (21, 26), (25, 29), (26, 34), (23, 38), (12, 38), (9, 36)], W); p.fill([(24, 28), (26, 34), (23, 38), (12, 38), (10, 36), (17, 35), (22, 32)], S)
    p.shape([(12, 21 + y), (15, 18 + y), (20, 18 + y), (23, 21 + y), (23, 25 + y), (20, 27), (15, 27), (12, 25 + y)], W); p.fill([(22, 20 + y), (23, 25 + y), (20, 27), (15, 27), (20, 24 + y)], S)
    p.dots(K, (15, 22 + y), (15, 25 + y), (14, 30), (14, 33))
    p.shape([(11, 13 + y), (12, 9 + y), (15, 7 + y), (19, 7 + y), (22, 10 + y), (22, 15 + y), (19, 18 + y), (14, 18 + y), (11, 16 + y)], W); p.fill([(21, 9 + y), (22, 15 + y), (19, 18 + y), (14, 18 + y), (19, 14 + y)], S)
    # carrot, eyes, coal
    p.shape([(6, 13 + y), (11, 12 + y), (12, 14 + y), (10, 15 + y)], O); p.dots(OD, (9, 15 + y), (10, 15 + y), (11, 14 + y))
    if riled:
        p.dots(K, (12, 9), (13, 10), (14, 11), (13, 11), (18, 9), (17, 10), (16, 11), (17, 11), (14, 15), (16, 15), (18, 14)); p.box(13, 16, 6, 1, K); p.dots(W, (14, 16), (16, 16))
    else:
        p.box(13, 10 + y, 1, 2, K); p.box(17, 10 + y, 1, 2, K); p.dots(K, (13, 17 + y), (15, 16 + y), (17, 16 + y))
    # scarf
    p.shape([(12, 18 + y), (22, 17 + y), (22, 20 + y), (13, 20 + y)], R); p.dots(W, (15, 19 + y), (19, 18 + y)); p.shape([(20, 20 + y), (23, 19 + y), (27, 23 + y), (26, 27), (23, 25 + y)], R); p.fill([(24, 24 + y), (26, 24 + y), (26, 26 + y), (24, 25 + y)], RD); p.dots(W, (23, 22 + y))
    if riled:
        # shut and held like a stick, and a snowball at his shoulder
        p.box(4, 1 + u, 1, 36, T); p.dots(TD, (3, 37 + u), (2, 36 + u)); p.shape([(4, 4 + u), (6, 12 + u), (8, 22 + u), (6, 20 + u), (4, 23 + u), (2, 20 + u), (0, 22 + u), (2, 12 + u)], R); p.fill([(5, 7 + u), (6, 12 + u), (8, 22 + u), (6, 20 + u), (5, 21 + u)], RD); p.path([(3, 12 + u), (2, 19 + u)], RD); p.box(2, 15 + u, 5, 1, W)
        p.path([(13, 23), (10, 25), (5, 28 + u)], T); p.path([(13, 24), (10, 26), (6, 29 + u)], TD); p.dots(T, (3, 27 + u), (3, 29 + u))
        p.path([(22, 24), (27, 22), (28, 17)], T); p.path([(22, 25), (28, 23)], TD); p.shape([(25, 14), (26, 11), (29, 10), (32, 12), (31, 16), (28, 17)], W); p.fill([(31, 13), (31, 16), (28, 17), (27, 16), (30, 15)], S)
    else:
        p.path([(13, 23 + y), (10, 25 + y), (8, 22)], T); p.path([(13, 24 + y), (10, 26 + y)], TD); p.dots(T, (7, 21), (9, 21), (7, 23))
        p.path([(22, 24 + y), (26, 28), (24, 31)], T); p.dots(T, (23, 32), (25, 32))
    return p


def halfdan(f):
    """A viking who was in the middle of saying something. That was some time ago, and the ice hasn't let go of him."""
    riled, u = f >= 2, f % 2
    p = Draw(35, 40, 1); y = 0 if riled else u; hx = -1 if riled else 0
    # fur over his shoulders, and what's left of him
    if not riled:
        p.box(27, 6, 2, 23, TD); p.shape([(28, 8), (32, 6), (33, 10), (32, 14), (28, 12)], M); p.fill([(28, 11), (33, 10), (32, 14), (28, 12)], ID)
    p.shape([(8, 20 + y), (14, 17 + y), (21, 17 + y), (26, 21 + y), (25, 25), (23, 30), (9, 30), (9, 25)], OD); p.fill([(21, 19 + y), (26, 21 + y), (25, 25), (23, 30), (15, 30), (20, 26)], TD)
    p.path([(20, 20 + y), (21, 23 + y)], TD); p.dots(B, (23, 20 + y), (22, 20 + y))
    # skull
    p.shape([(9 + hx, 15 + y), (9 + hx, 8 + y), (19 + hx, 8 + y), (20 + hx, 13 + y), (18 + hx, 17 + y), (11 + hx, 17 + y)], B); p.fill([(18 + hx, 9 + y), (20 + hx, 13 + y), (18 + hx, 17 + y), (16 + hx, 16 + y)], M)
    p.box(10 + hx, 11 + y, 3, 3, K); p.box(15 + hx, 11 + y, 3, 3, K); p.dots(R if riled else I, (11 + hx, 12 + y), (16 + hx, 12 + y)); p.dots(K, (13 + hx, 14 + y))
    if riled:
        p.dots(K, (9, 10), (12, 10), (13, 10), (16, 10))
    # beard, all the way down
    p.shape([(8 + hx, 16 + y), (11 + hx, 15 + y), (17 + hx, 15 + y), (20 + hx, 14 + y), (20 + hx, 20 + y), (17, 26), (13, 29), (10, 25), (8 + hx, 21 + y)], O); p.fill([(18 + hx, 17 + y), (20 + hx, 16 + y), (20 + hx, 20 + y), (17, 26), (13, 29), (14, 24)], OD); p.path([(11, 21 + y), (12, 25)], OD)
    m = 4 if riled else 3
    p.box(11 + hx, 17 + y, 5, m, K); p.dots(B, (12 + hx, 17 + y), (14 + hx, 17 + y)); p.box(12 + hx, 16 + y + m, 3, 1, OD)
    # helmet
    p.shape([(8 + hx, 8 + y), (9 + hx, 5 + y), (13 + hx, 3 + y), (17 + hx, 4 + y), (20 + hx, 8 + y)], M); p.fill([(16 + hx, 4 + y), (20 + hx, 8 + y), (15 + hx, 8 + y)], ID); p.shape([(7 + hx, 8 + y), (21 + hx, 8 + y), (21 + hx, 9 + y), (7 + hx, 9 + y)], ID); p.dots(M, (10 + hx, 8 + y), (14 + hx, 8 + y), (18 + hx, 8 + y))
    p.shape([(7 + hx, 6 + y), (4 + hx, 5 + y), (3 + hx, 1 + y), (5 + hx, 3 + y), (8 + hx, 4 + y)], B); p.shape([(20 + hx, 4 + y), (23 + hx, 3 + y), (24 + hx, 0 + y), (25 + hx, 4 + y), (21 + hx, 7 + y)], B); p.dots(M, (22 + hx, 6 + y), (24 + hx, 4 + y))
    # the ice he's in
    p.shape([(3, 38), (4, 30), (8, 27), (12, 29), (17, 26), (22, 28), (27, 25), (30, 31), (31, 38)], I); p.fill([(27, 26), (30, 31), (31, 38), (17, 38), (24, 33)], ID)
    p.limb([(12, 29), (11, 33), (13, 37)], 3, 3, (ID, ID), line=None); p.limb([(12, 37), (9, 37)], 2, 2, (ID, ID), line=None); p.path([(6, 31), (5, 35)], W); p.path([(19, 29), (17, 33)], W); p.dots(W, (22, 30), (24, 28))
    if riled:
        # one arm's free, and the axe came with it
        p.path([(14, 38), (15, 34), (13, 31)], K); p.path([(15, 34), (18, 32)], K)
        p.limb([(22, 21), (18, 26), (9, 25)], 5, 3, (OD, TD)); a = u
        p.box(5, 15 + a, 2, 15, OD); p.box(6, 16 + a, 1, 13, TD); p.shape([(5, 14 + a), (5, 19 + a), (1, 21 + a), (0, 17 + a), (1, 13 + a)], M); p.fill([(5, 17 + a), (5, 19 + a), (1, 21 + a), (1, 19 + a)], ID)
        p.shape([(4, 24 + a), (8, 23 + a), (9, 26 + a), (5, 27 + a)], B); p.dots(M, (7, 26 + a), (6, 25 + a))
    else:
        p.limb([(23, 22 + y), (28, 22 + y), (28, 18)], 4, 3, (OD, TD)); p.shape([(26, 16), (30, 16), (30, 19), (26, 19)], B); p.dots(M, (28, 17), (28, 19), (30, 19))
    return p


def lumpkin(f):
    """Himself again, more or less: still a bit bucket shaped."""
    riled, u = f >= 2, f % 2
    p = Draw(27, 34, 1); y = u
    p.shape([(4, 31), (9, 30), (20, 30), (24, 32), (18, 33), (7, 33)], I, line=None)
    p.shape([(8, 20), (19, 20), (20, 24), (22, 32), (6, 32), (7, 24)], W); p.fill([(18, 21), (20, 24), (22, 32), (10, 32), (17, 28)], S); p.path([(8, 23), (18, 23)], S); p.path([(7, 28), (15, 28)], S)
    p.shape([(7, 14 + y), (8, 10 + y), (18, 10 + y), (20, 14 + y), (19, 18 + y), (16, 21), (10, 21), (7, 18 + y)], W); p.fill([(18, 11 + y), (20, 14 + y), (19, 18 + y), (16, 21), (11, 21), (17, 17 + y)], S)
    p.box(9, 13 + y, 2, 2, K); p.box(14, 13 + y, 2, 2, K); p.dots(W, (9, 13 + y), (14, 13 + y)); p.shape([(3, 18 + y), (9, 16 + y), (9, 18 + y)], O, line=OD)
    p.box(12, 19 + y, 5, 1, K); p.dots(K, (17, 18 + y)); p.box(13, 20 + y, 3, 1, R)
    p.shape([(5, 9 + y), (21, 7 + y), (22, 9 + y), (6, 11 + y)], ND); p.shape([(9, 8 + y), (8, 1 + y), (18, 0 + y), (19, 7 + y)], N); p.fill([(16, 1 + y), (18, 1 + y), (19, 7 + y), (16, 7 + y)], ND); p.box(9, 6 + y, 10, 2, R)
    p.path([(8, 25), (4, 22), (3, 19)], T); p.dots(T, (2, 20), (4, 18)); p.path([(20, 25), (23, 20), (24, 15 - u)], T); p.dots(T, (23, 14 - u), (25, 16 - u), (25, 13 - u))
    return p


def keepsake(f):
    """Miss Keepsake, on top of the ice machine that she also is. She's never raised her voice. It has."""
    riled, u = f >= 2, f % 2
    p = Draw(52, 66, 1); y = 0 if riled else u
    # the machine's far arm
    p.limb([(42, 46), (48, 50), (48, 60)], 6, 5, (I, ID)); p.shape([(44, 60), (50, 60), (51, 64), (43, 64)], I); p.fill([(48, 60), (50, 60), (51, 64), (47, 64)], ID); p.dots(ID, (45, 63), (45, 64))
    # the machine
    p.shape([(9, 40), (42, 40), (44, 43), (44, 63), (9, 63)], M); p.fill([(37, 41), (42, 40), (44, 43), (44, 63), (37, 63)], MD); p.box(10, 60, 28, 1, MD); p.slab(12, 62, 7, 3, MD); p.slab(34, 62, 7, 3, MD)
    for i in range(3):
        p.box(39, 53 + i * 2, 4, 1, K)
    p.shape([(38, 45), (41, 45), (42, 47), (41, 49), (38, 49), (37, 47)], W); p.dots(R, (39, 47), (40, 46))
    if riled:
        p.fill([(12, 45), (18, 47), (18, 49), (13, 48)], P); p.fill([(33, 45), (27, 47), (27, 49), (32, 48)], P); p.dots(W, (16, 48), (29, 48))
        p.slab(11, 50, 25, 12, K); p.box(13, 59, 21, 1, PD)
        for x, d in ((13, 0), (18, 1), (23, 0), (28, 1)):
            p.box(x, 51 + d, 4, 3, I); p.box(x, 51 + d, 1, 2, W); p.box(x + 1, 57 + u - d, 4, 3, I); p.box(x + 1, 57 + u - d, 3, 1, W)
    else:
        for x in (13, 26):
            p.box(x, 45, 7, 3, K); p.box(x + 1, 46, 5, 1, W); p.box(x + 1 + u, 46, 2, 1, K); p.box(x, 44, 7, 1, MD)
        p.slab(12, 51, 22, 8, K)
        for x, d in ((14, 1), (19, 0), (24, 1), (29, 0)):
            p.box(x, 53 + d, 3, 3, I); p.box(x, 53 + d, 2, 1, W)
    # its lid, with frost hanging off
    p.shape([(6, 37), (43, 37), (46, 40), (45, 42), (7, 42)], M, top=K); p.box(8, 41, 37, 1, MD)
    p.shape([(33, 38), (35, 34), (40, 33), (44, 36), (45, 39)], W); p.fill([(41, 35), (44, 36), (45, 39), (38, 39)], S)
    for x, h in ((9, 4), (22, 3), (35, 4), (43, 6)):
        p.fill([(x, 42), (x + 2, 42), (x + 1, 42 + h)], I); p.dots(W, (x, 42))
    # her legs, one over the other
    p.limb([(27, 35), (19, 36), (13, 39)], 4, 3, (I, ID)); p.shape([(8, 40), (11, 38), (14, 39), (14, 42), (9, 42)], P); p.dots(W, (13, 38), (14, 38))
    p.limb([(27, 34), (18, 33), (13, 35)], 4, 3, (I, ID)); p.shape([(6, 36), (9, 34), (12, 34), (12, 37), (7, 38)], P); p.dots(PD, (8, 38), (10, 37), (11, 37)); p.dots(W, (12, 33), (13, 33))
    # the coat
    p.shape([(23, 22 + y), (30, 21 + y), (33, 26 + y), (35, 33), (37, 38), (33, 37), (30, 39), (26, 37), (22, 39), (20, 35), (23, 30), (22, 26 + y)], P); p.fill([(30, 23 + y), (33, 26 + y), (35, 33), (37, 38), (33, 37), (30, 39), (28, 37), (31, 31)], PD); p.path([(25, 32), (24, 37)], PD); p.box(23, 29 + y, 9, 1, PD)
    if riled:
        # tongs up, no further than she has to
        p.limb([(31, 24), (33, 30), (28, 32)], 4, 3, (P, PD)); p.shape([(25, 31), (27, 30), (28, 33), (26, 33)], W)
        p.path([(13, 24 + u), (10, 19 + u), (11, 13 + u)], M); p.path([(15, 24 + u), (18, 19 + u), (17, 13 + u)], M); p.path([(14, 24 + u), (11, 19 + u), (12, 14 + u)], MD); p.path([(15, 25 + u), (17, 19 + u), (16, 14 + u)], MD)
        p.slab(11, 7 + u, 6, 6, I); p.dots(W, (12, 8 + u), (13, 8 + u), (12, 9 + u)); p.path([(15, 9 + u), (15, 11 + u), (13, 11 + u)], ID)
        p.limb([(25, 24), (20, 28), (15, 25 + u)], 4, 3, (P, PD)); p.shape([(12, 23 + u), (15, 22 + u), (17, 24 + u), (15, 27 + u), (12, 26 + u)], W); p.dots(S, (15, 26 + u), (14, 26 + u))
    else:
        # ice in a bucket on her knee, and a hand round it
        p.shape([(13, 27), (22, 27), (21, 34), (14, 34)], M); p.fill([(19, 28), (22, 27), (21, 34), (18, 34)], MD); p.slab(12, 26, 12, 3, M); p.box(14, 24, 3, 2, I); p.box(18, 23, 3, 3, I); p.dots(W, (14, 24), (18, 23), (19, 23))
        p.limb([(31, 25 + y), (31, 31), (22, 31)], 4, 3, (P, PD)); p.shape([(18, 30), (21, 29), (22, 32), (19, 33)], W); p.dots(S, (20, 32), (21, 32))
    # fur, face, and hair out of a cone
    p.shape([(20, 22 + y), (23, 19 + y), (31, 19 + y), (34, 22 + y), (32, 25 + y), (28, 24 + y), (24, 26 + y), (21, 25 + y)], W); p.fill([(32, 21 + y), (34, 22 + y), (32, 25 + y), (28, 24 + y), (24, 26 + y), (24, 24 + y), (29, 22 + y)], S)
    hx = -1 if riled else 0
    p.shape([(20 + hx, 17 + y), (20 + hx, 11 + y), (31 + hx, 11 + y), (31 + hx, 17 + y), (27 + hx, 21 + y), (23 + hx, 21 + y)], I); p.fill([(29 + hx, 12 + y), (31 + hx, 12 + y), (31 + hx, 17 + y), (27 + hx, 21 + y), (25 + hx, 21 + y), (28 + hx, 17 + y)], ID)
    if riled:
        p.box(21 + hx, 14, 2, 2, W); p.box(26 + hx, 14, 2, 2, W); p.dots(P, (22 + hx, 15), (26 + hx, 15));
        p.box(22 + hx, 18, 5, 2, K); p.dots(W, (23 + hx, 18), (25 + hx, 18), (24 + hx, 19))
    else:
        p.box(21, 14 + y, 2, 1, K); p.box(26, 14 + y, 2, 1, K); p.dots(W, (22, 15 + y), (26, 15 + y)); p.dots(K, (21, 15 + y), (27, 15 + y)); p.dots(P, (23, 18 + y), (24, 18 + y)); p.dots(PD, (23, 19 + y))
    p.shape([(18 + hx, 13 + y), (18 + hx, 10 + y), (22 + hx, 8 + y), (31 + hx, 8 + y), (34 + hx, 11 + y), (33 + hx, 15 + y), (31 + hx, 16 + y), (30 + hx, 12 + y), (24 + hx, 11 + y)], W); p.fill([(32 + hx, 10 + y), (34 + hx, 11 + y), (33 + hx, 15 + y), (31 + hx, 16 + y), (31 + hx, 12 + y)], S)
    p.shape([(20 + hx, 8 + y), (21 + hx, 5 + y), (30 + hx, 4 + y), (32 + hx, 7 + y), (30 + hx, 9 + y), (22 + hx, 10 + y)], W); p.path([(23 + hx, 9 + y), (29 + hx, 8 + y), (31 + hx, 6 + y)], S)
    p.shape([(23 + hx, 4 + y), (25 + hx, 2 + y), (28 + hx, 1 + y), (30 + hx, 0 + y), (29 + hx, 4 + y), (25 + hx, 5 + y)], W); p.path([(25 + hx, 5 + y), (28 + hx, 4 + y)], S)
    if riled:
        p.path([(21 + hx, 13), (23 + hx, 14)], K); p.path([(26 + hx, 14), (28 + hx, 13)], K)
    # its near arm: down like a chair's, or a fist on its own lid
    if riled:
        p.limb([(9, 49), (3, 48), (4, 42)], 6, 5, (I, ID)); p.shape([(1, 41), (1, 37 + u), (3, 35 + u), (8, 35 + u), (9, 39), (7, 42)], I); p.dots(ID, (3, 37 + u), (5, 37 + u), (7, 37 + u), (3, 38 + u), (5, 38 + u)); p.dots(W, (2, 48), (3, 51))
    else:
        p.limb([(9, 48), (4, 52), (4, 60)], 6, 5, (I, ID)); p.shape([(1, 60), (6, 60), (8, 64), (1, 64)], I); p.dots(ID, (3, 63), (5, 63), (3, 64), (5, 64), (6, 61)); p.dots(W, (4, 51), (3, 53), (3, 54))
    p.shape([(7, 47), (9, 46), (11, 47), (12, 49), (10, 51), (8, 51), (6, 49)], MD); p.box(8, 48, 2, 2, M)
    return p


ALL = {'Keepsake': keepsake, 'Tagsby': tagsby, 'Flinka': flinka, 'Drifton': drifton, 'Halfdan': halfdan, 'Lumpkin': lumpkin}


def frames(fn):
    four = [fn(f).p for f in range(4)]
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for q in four:
        q.im = q.im.crop(box); q.w, q.h = q.im.size
    return four


def page(path, zoom=8, bg=(122, 114, 171, 255)):
    rows, x, y, tall = [], 6, 6, 0
    for n, fn in ALL.items():
        four = frames(fn)
        a, b = four[0].im, four[2].im
        px = [q.load() for q in (a, b)]
        solid = sum(px[0][i, j][3] > 0 for i in range(a.width) for j in range(a.height))
        kept = sum(px[0][i, j][3] > 0 and px[1][i, j][3] > 0 for i in range(a.width) for j in range(a.height))
        bb = [q.im.getbbox() for q in four]
        print(n, 'map size', [((z[2] - z[0]) * 1.5, (z[3] - z[1]) * 1.5) for z in bb[::2]], 'colours', [len(colours(q.im)) for q in four[::2]], 'solid', round(solid * 2.25), 'stays', round(kept / solid, 2))
        for q in four:
            if x + a.width + 4 > 236:
                x, y, tall = 6, y + tall + 4, 0
            rows.append((q.im, x, y)); x += a.width + 3; tall = max(tall, a.height)
    o = Image.new('RGBA', (236, y + tall + 6), bg)
    for im, i, j in rows:
        o.alpha_composite(im, (i, j))
    o.resize((o.width * zoom, o.height * zoom), 0).save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        page(sys.argv[1])
    else:
        out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Cold')
        for name, fn in ALL.items():
            sheet(frames(fn), os.path.join(out, name + '.png'), 14, times=3)
