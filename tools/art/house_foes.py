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
SHADE, VEIL = '#2b1f5c', '#544296'
BL, GR, SL, PK = ('#5b7ad4', '#33458f'), ('#9cbc64', '#5a7c48'), ('#62a2ee', '#3563bc'), ('#ea6c94', '#a43a66')


# (Dark to light, the first one its line. Shadows lean to the room's violet, lights to the lamp)
# (Only metal, glass and wet eyes have a glint. Of cloth, skin and wood the lightest is one step over the main one)
NAVY = ('#151538', '#2a357a', '#4460b4', '#5f7ccb')
SNOW, SKYB, BLOOD = (NAVY[0], '#8a7cc4', '#c4baec', '#ece6fa'), (NAVY[1], '#2f62bc', '#4c92e4', '#6aaeee'), ('#4c1238', '#98305a', '#d04a6c', '#e4687e')
BRASS = ('#33182c', '#7c4a38', '#c88c40', '#ecc060'); HIDE = (*BRASS[:2], '#a06a46'); GLINT = '#fff6e0'
OAK, PLUM = ('#33182c', '#7a4a3a', '#a87048', '#be8656'), ('#1c1440', '#4b388e', '#6a4cbc', '#8062ce')
DUSK, ROSE = ('#1c1440', '#3a2d76', '#50409a', '#6350ac'), ('#4c1238', '#882c50', '#bc4668', '#d05e7a')
STOCK = (SNOW[0], '#8a7cc4', '#b4a8e0', '#c4baec')
GILT, MOSS = ('#3a2030', '#9a6838', '#d0a050', '#e2b462'), ('#1c2c2a', '#54764a', '#84a45c', '#98b66c')
SLIME, BLUSH, INK = ('#16285e', '#2e58ac', '#4a86d4', '#629ae0'), ('#4c1238', '#98345c', '#cc587c', '#dc7090'), ('#120c22', '#1e1636', '#2c234e')


def footman(f):
    """Settley: chair and all, no taller than somebody sitting down. One leg over the other, a bell on his knee."""
    riled, u = f >= 2, f % 2
    p = Draw(28, 33)
    y = u * (0 if riled else 1)
    # the chair: legs, a back that bends over him, its cushion
    lit(p, lambda q: q.limb([(20, 23), (22, 27), (24, 30)], 2.4, 2, WO, line=None), OAK, soft=-.2)
    lit(p, lambda q: q.limb([(21, 24), (24, 18), (24, 11), (20, 5), (14, 3), (9, 5)], 5, 3.4, WO, line=None), OAK, ball=(15, 11, 15, 14))
    lit(p, lambda q: q.limb([(20, 20), (21, 14), (18, 8), (13, 7)], 3, 2, RE, line=None), ROSE, line=False)
    p.dots(BRASS[2], (23, 9), (24, 14), (23, 19), (16, 3))
    # the leg he stands on, then the seat
    lit(p, lambda q: q.limb([(15, 23), (13, 25), (13, 29)], 3, 2.4, WH, line=None), STOCK, soft=-.3)
    p.shape([(8, 30), (12, 29), (15, 29), (15, 31), (8, 31)], NAVY[0], line=None); p.dots(BRASS[3], (13, 29))
    lit(p, lambda q: q.limb([(10, 25), (10, 30)], 2, 2, WO, line=None), OAK, soft=-.1)
    lit(p, lambda q: q.fill([(8, 23), (12, 21), (21, 21), (22, 24), (9, 25)], K), ROSE); p.box(9, 24, 13, 1, BRASS[1])
    # coat, with the shirt in front
    lit(p, lambda q: q.fill([(12, 15 + y), (17, 14 + y), (20, 16 + y), (21, 22), (19, 24), (12, 23), (11, 19 + y)], K), PLUM, ball=(13, 17 + y, 10, 9), soft=-.05)
    p.fill([(12, 16 + y), (13, 16 + y), (13, 22), (12, 22)], SNOW[2]); p.dots(BRASS[3], (13, 18 + y))
    # the leg over it: only its foot goes
    lit(p, lambda q: (q.limb([(16, 22), (10, 20), (7, 21)], 4.2, 3.4, WH, line=None), q.limb([(7, 21), (5, 23), (4, 25)], 3, 2.4, WH, line=None)), SNOW, ball=(9, 20, 9, 7), soft=.1)
    fy = 26 - u
    p.shape([(1, fy + 1), (3, fy), (5, fy - 1), (6, fy + 1), (4, fy + 2), (1, fy + 2)], NAVY[0], line=None); p.dots(BRASS[3], (4, fy))
    # a head that's only shade
    hx, hy = (-1, -1) if riled else (0, y - 1)
    lit(p, lambda q: q.fill([(8 + hx, 12 + hy), (8 + hx, 9 + hy), (11 + hx, 6 + hy), (16 + hx, 6 + hy), (19 + hx, 9 + hy), (19 + hx, 13 + hy), (16 + hx, 16 + hy), (11 + hx, 16 + hy)], K), DUSK, ball=(12.5 + hx, 10 + hy, 8, 7))
    if riled:
        p.box(9 + hx, 9 + hy, 2, 3, BRASS[3]); p.box(12 + hx, 9 + hy, 2, 3, BRASS[3]); p.dots(DUSK[1], (9 + hx, 9 + hy), (10 + hx, 9 + hy), (10 + hx, 10 + hy), (12 + hx, 9 + hy), (13 + hx, 9 + hy), (12 + hx, 10 + hy))
    else:
        # half shut, both of them: he's looking at your shoes
        p.box(9, 10 + hy, 3, 2, BRASS[3]); p.box(13, 10 + hy, 3, 2, BRASS[3])
    # a spring has got out of his stuffing
    sx = 9 + hx + u
    p.path([(11 + hx, 6 + hy), (sx + 1, 4 + hy), (sx - 1, 3 + hy), (sx + 1, 2 + hy), (sx - 1, 1 + hy)], BRASS[2])
    lit(p, lambda q: q.fill([(10 + hx, 16 + hy), (17 + hx, 15 + hy), (18 + hx, 17 + hy), (14 + hx, 18 + hy), (10 + hx, 18 + hy)], K), SNOW); p.dots(SNOW[1], (12 + hx, 17 + hy), (14 + hx, 16 + hy), (16 + hx, 17 + hy))
    # the near arm: down from his shoulder, and the hand on his knee, or up with the bell
    s = (18, 18 + y)
    if not riled:
        arm(p, [s, (17, 21), (12, 20)], 3.6, 3, PLUM); lit(p, lambda q: q.box(9, 19, 3, 2, K), SNOW, soft=.1); p.box(12, 19, 1, 3, BRASS[2])
    else:
        b = u
        lit(p, lambda q: q.fill([(2 + b, 18), (3 + b, 15), (5 + b, 15), (6 + b, 18)], K), BRASS); p.dots(GLINT, (3 + b, 16)); p.dots(BRASS[3], (0, 15 + b))
        arm(p, [s, (15, 21), (10, 19)], 3.6, 3, PLUM); p.box(9, 18, 1, 3, BRASS[2]); lit(p, lambda q: q.box(6, 18, 3, 2, K), SNOW, soft=.1)
    return p


def clasp(f):
    """Lady Clasp: in her chest up to the waist, leaning on it. Her face is the lock; the rest of her is tongue."""
    riled, u = f >= 2, f % 2
    p = Draw(29, 33)
    y = 0 if riled else u
    # the lid behind her
    lit(p, lambda q: q.fill([(12, 22), (12, 14), (15, 10), (20, 9), (24, 12), (25, 22)], K), OAK, soft=-.3); p.dots(SNOW[2], (13, 19), (24, 18), (23, 14))
    # hair, down one side and over the edge
    lit(p, lambda q: q.limb([(16, 5 + y), (20, 8 + y), (22, 14 + y), (20, 19), (21, 22)], 6.4, 5, RE, line=None), ROSE, ball=(17, 9 + y, 9, 14))
    # the dress
    lit(p, lambda q: q.fill([(12, 17 + y), (18, 16 + y), (20, 19 + y), (20, 24), (12, 24), (12, 20 + y)], K), PLUM, ball=(13, 18 + y, 9, 8), soft=-.05)
    p.shape([(13, 16 + y), (17, 16 + y), (15, 18 + y)], SNOW[2], line=None)
    # the face
    lit(p, lambda q: q.fill([(9, 13 + y), (9, 7 + y), (11, 5 + y), (17, 5 + y), (19, 8 + y), (19, 13 + y), (16, 16 + y), (12, 16 + y)], K), GILT, ball=(12, 10 + y, 9, 8))
    lit(p, lambda q: q.limb([(10, 6 + y), (13, 4 + y), (18, 5 + y)], 4, 5, RE, line=None), ROSE, ball=(13, 5 + y, 9, 4.5))
    lit(p, lambda q: q.fill([(12, 2 + y), (12, 0 + y), (14, 1 + y), (15, 0 + y), (17, 1 + y), (17, 2 + y)], K), BRASS); p.dots(GLINT, (13, 2 + y))
    if riled:
        p.dots(K, (10, 8), (11, 9), (12, 9), (15, 9), (16, 8), (17, 8)); p.dots(BLOOD[2], (11, 10), (16, 10)); p.dots(SNOW[3], (10, 10), (15, 10))
        p.box(11, 11, 6, 4, K); p.dots(SNOW[3], (11, 11), (13, 11), (15, 11), (12, 14), (16, 14)); p.box(13, 13, 2, 1 + u, BLOOD[2])
    else:
        p.box(10, 8 + y, 3, 3, SNOW[3]); p.box(15, 8 + y, 3, 3, SNOW[3]); p.box(10, 9 + y, 2, 2, K); p.box(15, 9 + y, 2, 2, K)
        p.box(13, 11 + y, 2, 2, K); p.box(13, 13 + y, 1, 2, K); p.dots(BLOOD[2], (14, 13 + y))
    # her box: boards, two straps, the rim and the lock
    lit(p, lambda q: q.box(4, 23, 21, 8, K), OAK, ball=(9, 23, 22, 11), soft=-.05); p.box(4, 27, 21, 1, OAK[1])
    for x in (5, 21):
        lit(p, lambda q: q.box(x, 24, 3, 7, K), BRASS, line=False, soft=-.15)
    lit(p, lambda q: q.box(3, 22, 23, 2, K), BRASS, ball=(9, 22, 22, 3), soft=-.05)
    lit(p, lambda q: q.fill([(13, 24), (17, 24), (16, 28), (14, 28)], K), BRASS); p.dots(K, (15, 25), (15, 26)); p.dots(GLINT, (14, 25))
    # the end of the hair hangs over the front
    lit(p, lambda q: q.limb([(21, 20), (22, 24), (20, 27), (18 - (u if riled else 0), 28)], 4, 2, RE, line=None), ROSE)
    # the near arm: along the edge, or flung out
    s = (15, 19)
    if riled:
        lit(p, lambda q: q.fill([(2, 15 + u), (5, 14 + u), (7, 16), (6, 18), (3, 17 + u)], K), GILT)
        arm(p, [s, (11, 20), (8, 18)], 3.6, 3, PLUM); p.dots(BRASS[3], (7, 17), (7, 18), (8, 16))
    else:
        lit(p, lambda q: q.fill([(3, 21), (5, 20), (7, 20), (7, 22), (4, 22)], K), GILT)
        arm(p, [s, (12, 22), (8, 21)], 3.6, 3, PLUM); p.box(7, 20, 1, 3, BRASS[3])
    return p


def unblink(f):
    """The night watch: an eye in a cap, with a lantern he doesn't need. The one thing about him is that it's open."""
    riled, u = f >= 2, f % 2
    p = Draw(26, 31); y = 0 if riled else u
    # what's left of its nerve, down his back
    lit(p, lambda q: q.limb([(17, 14 + y), (20, 16 + y), (23, 14 + y + (u if riled else 0))], 2.8, 1.6, RE, line=None), BLOOD)
    lit(p, lambda q: q.limb([(17, 18 + y), (20, 20 + y), (22, 20 + y)], 2.8, 1.6, RE, line=None), BLOOD)
    # boots, then a coat that's too long for him
    for x in (14, 8):
        lit(p, lambda q: q.fill([(x, 29), (x, 28), (x + 2, 26), (x + 4, 26), (x + 4, 29)], K), HIDE, ball=(x + 2, 28, 3.4, 2.6))
    lit(p, lambda q: q.fill([(9, 18 + y), (16, 18 + y), (18, 20 + y), (19, 26), (15, 27), (13, 26), (9, 27), (8, 22)], K), NAVY, ball=(11, 20, 9, 9), soft=-.08)
    p.path([(10, 20 + y), (10, 26)], NAVY[1])
    # the eye: as much of him as it always was
    lit(p, lambda q: q.oval(4, 4 + y, 16, 15, K, line=None), SNOW, ball=(10, 9 + y, 12.5, 11), soft=.3)
    p.path([(18, 10 + y), (16, 11 + y), (16, 12 + y)], BLOOD[2]); p.path([(17, 15 + y), (15, 14 + y)], BLOOD[2])
    if riled:
        lit(p, lambda q: q.oval(6, 8, 8, 9, K, line=None), BLOOD, ball=(9, 12, 5.4, 6)); p.oval(8, 11, 3, 3, NAVY[0], line=None); p.dots(SNOW[3], (7, 10), (8, 11)); p.path([(4, 7), (7, 8), (12, 7)], NAVY[0]); p.path([(14, 9), (17, 9)], BLOOD[2])
    else:
        # (Lighter at the bottom, like glass)
        lit(p, lambda q: q.oval(6, 8 + y, 8, 9, K, line=None), SKYB, ball=(9, 11 + y, 5.4, 6)); p.path([(8, 15 + y), (11, 15 + y)], SKYB[3]); p.oval(8, 11 + y, 4, 4, NAVY[0], line=None); p.dots(SNOW[3], (8, 11 + y), (8, 10 + y), (9, 11 + y))
    # his cap: the crown, the band, the peak
    lit(p, lambda q: q.fill([(6, 6 + y), (6, 4 + y), (8, 2 + y), (11, 1 + y), (15, 1 + y), (19, 4 + y), (19, 7 + y)], K), NAVY, ball=(10.5, 4.6 + y, 10, 5))
    p.path([(8, 5 + y), (18, 5 + y)], NAVY[1]); lit(p, lambda q: q.fill([(2, 7 + y), (6, 6 + y), (14, 6 + y), (14, 7 + y)], K), NAVY[:4], ball=(5, 7 + y, 11, 4))
    p.dots(BRASS[3], (10, 3 + y), (9, 4 + y), (10, 4 + y)); p.dots(BRASS[2], (11, 4 + y))
    # the near arm: down from the shoulder, and the lantern in its hand. Held out at you, it's the same arm
    s, hand = (14, 20 + y), (6, 21) if riled else (8, 24)
    x, b = hand[0] - 2, hand[1] + 1
    p.box(x + 1, b, 2, 1, BRASS[0]); lit(p, lambda q: q.box(x, b + 1, 4, 5, K), BRASS)
    p.box(x + 1, b + 2, 2, 3, BLOOD[2] if riled else BRASS[3]); p.dots(BLOOD[3] if riled else GLINT, (x + 1, b + 2), (x + 1, b + 3))
    arm(p, [s, (12, 23), (hand[0] + 3, hand[1])] if riled else [s, (13, 24), (hand[0] + 3, hand[1])], 4, 3, NAVY)
    p.box(hand[0] + 2, hand[1] - 1, 1, 3, BRASS[2]); lit(p, lambda q: q.box(hand[0] - 1, hand[1] - 1, 3, 2, K), SNOW, soft=.2)
    if riled and u:
        p.dots(BLOOD[3], (x - 1, b + 1), (x + 5, b + 6))
    return p


def knocks(f):
    """Mr. Knocks brought his own door. He's behind it, politely, up to one eye."""
    riled, u = f >= 2, f % 2
    p = Draw(30, 35)
    y = 0 if riled else u
    # legs that never match
    lit(p, lambda q: q.limb([(17, 26), (16, 31)], 3.4, 3, WH, line=None), STOCK, soft=-.2); lit(p, lambda q: q.limb([(22, 26), (23, 31)], 3.4, 3, PU, line=None), PLUM, soft=-.2)
    lit(p, lambda q: q.fill([(12, 33), (15, 31), (18, 31), (18, 33)], K), OAK); lit(p, lambda q: q.fill([(20, 33), (20, 32), (22, 31), (24, 31), (24, 33)], K), MOSS); p.dots(MOSS[0], (21, 33))
    # tail coat
    lit(p, lambda q: q.fill([(15, 18 + y), (22, 17 + y), (26, 21 + y), (28, 28), (25, 30), (23, 28), (15, 28)], K), PLUM, ball=(18, 19 + y, 11, 11), soft=-.05)
    p.fill([(15, 19 + y), (17, 19 + y), (16, 25), (15, 25)], SNOW[2])
    # a big square head
    h = -5 if riled else -3
    lit(p, lambda q: q.fill([(16 + h, 5 + y), (27 + h, 5 + y), (28 + h, 13 + y), (26 + h, 18 + y), (18 + h, 18 + y), (16 + h, 13 + y)], K), MOSS, ball=(20 + h, 9 + y, 11, 11))
    lit(p, lambda q: q.fill([(15 + h, 7 + y), (15 + h, 3 + y), (19 + h, 1 + y), (27 + h, 1 + y), (29 + h, 4 + y), (29 + h, 9 + y), (27 + h, 9 + y), (26 + h, 6 + y), (23 + h, 5 + y), (21 + h, 6 + y), (18 + h, 5 + y)], K), INK, line=False)
    lit(p, lambda q: q.box(18 + h, 18 + y, 5, 2, K), ROSE); p.box(27 + h, 11 + y, 2, 2, BRASS[2])
    if riled:
        p.box(16 + h, 8, 3, 1, K); p.box(21 + h, 8, 3, 1, K); p.box(17 + h, 9, 2, 2, SNOW[3]); p.box(21 + h, 9, 2, 2, SNOW[3]); p.dots(BLOOD[2], (17 + h, 10), (21 + h, 10))
        p.box(17 + h, 13, 7, 3 + u, K); p.box(18 + h, 13, 5, 1, SNOW[3]); p.dots(SNOW[3], (18 + h, 15 + u), (22 + h, 15 + u))
    else:
        p.box(15, 9 + y, 3, 3, SNOW[3]); p.box(15, 10 + y, 1, 2, K); p.box(19, 9 + y, 3, 3, SNOW[3]); p.box(19, 10 + y, 1, 2, K); p.box(15, 15 + y, 5, 1, K); p.dots(SNOW[3], (16, 15 + y)); p.dots(K, (20, 14 + y))
    s = (22, 21 + y)
    if not riled:
        # the door: up on its end in front of him
        lit(p, lambda q: q.box(2, 7, 10, 26, K), OAK, ball=(4, 14, 13, 24)); p.box(11, 8, 1, 25, OAK[1])
        for a, b in ((9, 8), (21, 9)):
            p.box(4, a, 5, b, OAK[1]); p.box(5, a + 1, 4, b - 1, OAK[2])
        p.dots(BRASS[3], (9, 18), (9, 19))
        # fingers over the top of it
        lit(p, lambda q: q.box(9, 6 + y, 4, 2, K), MOSS); p.dots(MOSS[0], (10, 7 + y), (12, 7 + y))
        arm(p, [s, (20, 25 + y), (15, 24 + y)], 4, 3.2, PLUM); p.box(14, 23 + y, 1, 3, SNOW[2]); lit(p, lambda q: q.oval(10, 22 + y, 4, 4, K, line=None), MOSS)
        if u:
            p.dots(BRASS[3], (8, 21), (8, 23))
    else:
        # or slammed down at a slant
        t = u
        lit(p, lambda q: q.fill([(1, 11 + t), (9, 8 + t), (13, 32), (5, 33)], K), OAK, ball=(5, 15, 14, 24)); p.path([(9, 9 + t), (13, 32)], OAK[1])
        p.fill([(3, 14 + t), (7, 13 + t), (8, 19 + t), (4, 20 + t)], OAK[1]); p.fill([(6, 23), (9, 22), (10, 29), (7, 30)], OAK[1]); p.path([(2, 20), (5, 22), (4, 25), (8, 27)], K); p.dots(BRASS[3], (9, 20))
        lit(p, lambda q: q.box(7, 8 + t, 4, 2, K), MOSS); p.dots(MOSS[0], (8, 9 + t), (10, 9 + t))
        arm(p, [s, (18, 25), (14, 23)], 4, 3.2, PLUM); p.box(13, 22, 1, 3, SNOW[2]); lit(p, lambda q: q.oval(9, 21, 4, 4, K, line=None), MOSS)
    return p


def surge(f):
    """King Slime sulking, and the one who holds the reins. He's eaten the evidence."""
    riled, u = f >= 2, f % 2
    p = Draw(39, 43)
    s = BLUSH if riled else SLIME
    y = u
    # the slime: a low heap with its weight at the back
    lit(p, lambda q: q.fill([(1, 40), (3, 34), (5, 27 + y), (9, 22 + y), (14, 19 + y), (23, 19 + y), (29, 22 + y), (32, 28 + y), (34, 34), (37, 38), (37, 41), (2, 41)], K), s, ball=(14, 28 + y, 23, 17), soft=.02)
    p.path([(6, 26 + y), (8, 23 + y)], SNOW[3])
    # a stair and a spoon
    p.path([(21, 39), (25, 39)], s[3]); p.oval(25, 38, 3, 3, s[3], line=None); p.path([(30, 36), (30, 38), (32, 38), (32, 40)], s[2])
    if riled:
        p.path([(6, 25 + y), (11, 27 + y)], K); p.path([(18, 27 + y), (23, 25 + y)], K); p.box(8, 27 + y, 4, 3, SNOW[3]); p.box(18, 27 + y, 4, 3, SNOW[3]); p.dots(K, (8, 28 + y), (8, 29 + y), (18, 28 + y), (18, 29 + y), (8, 27 + y), (9, 27 + y), (11, 27 + y), (21, 27 + y), (20, 27 + y))
        p.shape([(7, 32 + y), (23, 31 + y), (24, 34), (21, 36 + u), (10, 36 + u), (6, 34)], K, line=None)
        for x in (9, 13, 17, 20):
            p.box(x, 32 + y, 2, 2, SNOW[3])
        p.box(12, 35 + u, 7, 1, BLOOD[2])
    else:
        # heavy lids, and he isn't looking at you
        for x in (7, 16):
            p.box(x, 26 + y, 6, 1, K); p.box(x, 27 + y, 6, 3, SNOW[3]); p.box(x, 27 + y, 3, 3, K)
        p.path([(8, 36), (11, 34 + y), (17, 34 + y), (20, 36)], K)
    # the rider, knees up
    r = y - 2
    lit(p, lambda q: q.limb([(22, 12 + r), (26, 13 + r), (29, 11 + r + (u if riled else 0))], 2.4, 1.4, RE, line=None), ROSE)
    lit(p, lambda q: q.fill([(13, 17 + r), (19, 16 + r), (22, 19 + r), (23, 23 + r), (12, 23 + r), (12, 19 + r)], K), PLUM, ball=(15, 18 + r, 9, 8), soft=-.05); p.box(12, 21 + r, 11, 1, ROSE[2])
    for x in (10, 20):
        lit(p, lambda q: q.fill([(x - 1, 24 + r), (x + 1, 22 + r), (x + 4, 22 + r), (x + 4, 24 + r)], K), DUSK, soft=-.3)
    lit(p, lambda q: q.fill([(11, 14 + r), (11, 10 + r), (14, 7 + r), (19, 7 + r), (22, 10 + r), (22, 14 + r), (19, 17 + r), (14, 17 + r)], K), DUSK, ball=(15, 10 + r, 9, 9)); p.box(11, 10 + r, 12, 2, ROSE[2]); p.box(19, 10 + r, 4, 2, ROSE[1])
    p.box(11, 12 + r, 9, 4, NAVY[0]); p.box(12, 13 + r, 2, 2, SNOW[3]); p.box(16, 13 + r, 2, 2, SNOW[3])
    if riled:
        p.dots(NAVY[0], (13, 13 + r), (16, 13 + r))
    lit(p, lambda q: q.fill([(13, 6 + r), (13, 3 + r), (15, 5 + r), (16, 2 + r), (18, 5 + r), (20, 3 + r), (20, 6 + r)], K), BRASS); p.dots(BLOOD[2], (16, 5 + r)); p.dots(GLINT, (14, 5 + r))
    # reins, from the bit to his hand; the other one lies in his lap, or it's pointing at you
    hand = (10, 21 + r)
    p.path([hand, (9, 22 + y), (5, 27 + y), (6, 32 + y)], ROSE[1]); p.path([(20, 21 + r), (26, 22 + y), (28, 28 + y), (25, 33 + y)], ROSE[1])
    if riled:
        arm(p, [(16, 19 + r), (12, 20 + r), (7, 18 + r)], 3.4, 2.8, PLUM); lit(p, lambda q: q.box(3, 17 + r, 3, 2, K), SNOW, soft=.1); p.dots(SNOW[3], (2, 17 + r))
    else:
        arm(p, [(16, 19 + r), (15, 21 + r), (12, 21 + r)], 3.4, 2.8, PLUM); lit(p, lambda q: q.box(9, 20 + r, 2, 2, K), SNOW, soft=.1)
    return p


def tock(f):
    """Old Tock: a grandfather clock with a stoop, out on a neck of wood. He leans on a hand of his own; it isn't moving."""
    riled, u = f >= 2, f % 2
    p = Draw(38, 47)
    y = 0 if riled else u
    # legs in stockings
    lit(p, lambda q: q.limb([(26, 36), (26, 42)], 3.4, 3, WH, line=None), STOCK, soft=-.3); lit(p, lambda q: q.limb([(18, 36), (17, 42)], 3.4, 3, WH, line=None), STOCK)
    lit(p, lambda q: q.fill([(21, 45), (21, 44), (24, 42), (27, 42), (27, 45)], K), ROSE, soft=-.3); lit(p, lambda q: q.fill([(11, 45), (12, 44), (15, 42), (19, 42), (19, 45)], K), ROSE)
    # a cape off one shoulder
    lit(p, lambda q: q.fill([(23, 16 + y), (28, 15 + y), (32, 21), (34, 31), (35, 41 + (u if riled else 0)), (32, 39), (29, 41), (26, 36)], K), PLUM, ball=(26, 21, 13, 22), soft=-.15)
    # his case, with the door open on nothing much
    lit(p, lambda q: q.fill([(15, 18 + y), (25, 16 + y), (28, 24), (29, 32), (31, 37), (12, 37), (14, 32), (15, 25)], K), OAK, ball=(18, 23, 15, 19)); p.box(13, 36, 18, 1, OAK[1])
    p.fill([(17, 28), (22, 27), (22, 35), (17, 35)], K); s = -1 if u else 1
    p.path([(19, 28), (19 + s, 32)], BRASS[1]); lit(p, lambda q: q.oval(18 + s, 32, 3, 3, K, line=None), BRASS, line=False)
    lit(p, lambda q: q.limb([(24, 18 + y), (21, 15 + y), (16, 14 + y)], 7, 6, WO, line=None), OAK, soft=-.1)
    # the face
    hy = y
    lit(p, lambda q: q.oval(2, 3 + hy, 19, 19, K, line=None), OAK, ball=(10, 11 + hy, 12, 12)); lit(p, lambda q: q.oval(4, 5 + hy, 15, 15, K, line=None), SNOW, ball=(9, 10 + hy, 12, 12), line=False)
    for x, z in ((11, 6), (17, 12), (11, 18), (5, 12)):
        p.dots(OAK[1], (x, z + hy))
    lit(p, lambda q: q.fill([(8, 3 + hy), (8, 1 + hy), (10, 2 + hy), (11, 0 + hy), (12, 2 + hy), (14, 1 + hy), (14, 3 + hy)], K), BRASS); p.dots(GLINT, (9, 3 + hy))
    # two eyes, and his hands for a mouth: hanging down like a moustache, whatever he feels. It's all in the eyes
    for x in (6, 12):
        p.box(x, 9 + hy, 3, 4, BLOOD[2] if riled else K)
    if riled:
        p.path([(5, 8), (8, 10)], K); p.path([(12, 10), (15, 8)], K); p.dots(SNOW[3], (7, 9), (8, 9), (12, 9), (13, 9)); p.box(7, 11, 1, 2, K); p.box(13, 11, 1, 2, K)
    for a, b in (((10, 14 + hy), (5, 17 + hy)), ((9, 14 + hy), (5, 18 + hy)), ((10, 14 + hy), (15, 17 + hy)), ((11, 14 + hy), (15, 18 + hy))):
        p.path([a, b], K)
    p.box(9, 13 + hy, 3, 2, BRASS[2])
    # near arm and the stick, which is a hand off a bigger clock
    s = (25, 20 + y)
    if not riled:
        p.shape([(8, 27), (9, 27), (9, 42), (8, 42)], BRASS[1], line=BRASS[0]); p.box(8, 27, 1, 16, BRASS[2]); lit(p, lambda q: q.fill([(6, 45), (11, 45), (9, 42), (8, 42)], K), BRASS)
        arm(p, [s, (20, 27 + y), (12, 26 + y)], 4.6, 3.6, PLUM); p.box(12, 25 + y, 1, 3, BRASS[2]); lit(p, lambda q: q.oval(7, 24 + y, 5, 4, K, line=None), SNOW)
    else:
        d = u
        p.shape([(4, 29 + d), (17, 26 + d), (17, 27 + d), (4, 30 + d)], BRASS[2], line=BRASS[0]); lit(p, lambda q: q.fill([(1, 30 + d), (6, 26 + d), (8, 32 + d)], K), BRASS)
        arm(p, [s, (21, 28), (15, 27 + d)], 4.6, 3.6, PLUM); p.box(15, 26 + d, 1, 3, BRASS[2]); lit(p, lambda q: q.oval(10, 25 + d, 5, 4, K, line=None), SNOW)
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
