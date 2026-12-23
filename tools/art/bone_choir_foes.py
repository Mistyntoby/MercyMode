"""
The Bone Choir's five, in the player's own pixels (1.5 map pixels each): four frames each, calm, calm, riled, riled.
Riled is the same stance with another face, one arm and one prop changed.
  python3 -B tools/art/bone_choir_foes.py [preview.png]
"""
import os, sys
from darkart import *
from look_test import Draw, saved
K = '#120c22'
BONE, OR, RE, GR, GO = ('#f4ead2', '#b39f8c'), ('#ee8038', '#9c3f3f'), ('#e23a58', '#8e2448'), ('#2c7f66', '#1a4a4c'), ('#f2c24e', '#ad7436')
WH, VI, PU, NA, BL = ('#f2eeff', '#a9a4d4'), ('#9a4ee6', '#5a2a9c'), ('#51407e', '#322756'), ('#33509c', '#22305f'), ('#4a8cf0', '#2a4fa8')
CAP = ('#92a6de', '#5a6aa8')


def skull(p, x, y, w, h, bone=BONE):
    """From the front and a little to the left; the jaw is somebody else's business."""
    p.shape([(x, y + h - 3), (x, y + 3), (x + 2, y + 1), (x + w - 3, y + 1), (x + w - 1, y + 3), (x + w - 1, y + h - 3), (x + w - 3, y + h - 1), (x + 2, y + h - 1)], bone[0], line=K)
    p.fill([(x + w - 3, y + 2), (x + w - 1, y + 3), (x + w - 1, y + h - 3), (x + w - 3, y + h - 1)], bone[1])


# Heads are drawn pixel by pixel: . nothing, k line, w/s/d bone from light to dark, W white, r red, g/G gold, c/C cap, v/V/l violet,
# e/E green, p/P/L her hair, b blue
INK = dict(k=K, w='#f4ead2', s='#c9b8a0', d='#94827c', W='#f2eeff', r='#e23a58', R='#8e2448', g='#f2c24e', G='#ad7436', c='#92a6de', C='#5a6aa8', v='#9a4ee6', V='#5a2a9c', l='#c79af8',
           e='#2c7f66', E='#1a4a4c', p='#51407e', P='#322756', L='#7a66b0', b='#4a8cf0', q='#f2eeff', t='#a9a4d4')


def face(p, x, y, rows):
    for j, row in enumerate(rows.split()):
        for i, ch in enumerate(row):
            if ch != '.': p.dots(INK[ch], (x + i, y + j))


# One brow up, one eye on you and one on the ceiling: he's listening to himself
TIBIAS = """
....kkkkkkkk....
..kkcccccccckk..
.kcccccccccccCk.
kccccccccccccCCk
kCCCCCCCCCCCCCCk
.kwwwwwddddwwsk.
.kddddwwwwwwwsdk
kwkkkkwwkkkkkssk
kkwwkkwkkwwwkksk
kkwkkkwkkwkwkksk
kwkkkwwwkkkkkssk
kwwwwkdwwkkkwsdk
kswwkkwwwwwwsdk.
.kdwwwwwkkwwsk..
..kwwwwkRRkssk..
..kkwkwkkkksdk..
...kssssssddk...
....kkkkkkkk....
"""
TIBIAS_RILED = """
....kkkkkkkk....
..kkcccccccckk..
.kcccccccccccCk.
kccccccccccccCCk
kCCCCCCCCCCCCCCk
.kddwwwwwwwddsk.
kwkkddwwwddkkssk
kkkkkkdwdkkkkksk
kkkrwkkwkkrwkksk
kwkkkkwwkkkkkssk
kswwwkdwwwwwwsdk
kwwwkkkwwwwwdsk.
kwkwwkwwkwkwssk.
kkkwkkkwkkkkksk.
kkkkkkkkkkkkssk.
kkRRRRRkkkkssk..
kkkwkwwkwkwssk..
.kswwwwwwwsdk...
..kkkkkkkkkk....
"""
# Lids down, lashes out, and her lips done: she has waited longer for worse audiences
MEZZA = """
....kkkkkkkk....
..kkqqqqqqqqkk..
.kqqqqqqqqqqqtk.
kqqqqqqqqqqqqqtk
kqVVqqqqqVVVqqtk
kVvvvqqqVvvvVqtk
kvvvvkqqvvvvvktk
kkkkkqqqkkkkkkkk
kqgkkqqqqgkkqktk
kqqqqqkqqqqqqttk
ktqqqkkqqqqqttk.
.ktqqqqqqqkqtk..
..kqqqRqRqqttk..
..ktqRrkrRqtk...
...kqqRRRqtk....
....kttttkk.....
.....kkkk.......
"""
MEZZA_RILED = """
....kkkkkkkk....
..kkqqqqqqqqkk..
.kqqqqqqqqqqqtk.
kVqqqqqqqqqqVqtk
kkVVqqqqqqVVkktk
kvkkVVqqVVkkkvtk
kvkkkkqqkkkkkvtk
kkkrkkqkkkrkktkk
kqkkkqqqkkkkqttk
kqqqqkqkqqqqttk.
kttqqqqqqqqtttk.
.kqkqqkqqkqttk..
.kkkkkkkkkkktk..
.kkkkkkkkkkttk..
.kkkRRRRkkkttk..
.kqkqqkqqkqttk..
..kqqqqqqqttk...
...kkkkkkkkk....
"""
# A worried brow, and big eyes from reading in the dark
PAIGE = """
.....kkkkkkk....
...kkpppppppkk..
..kpLLLpppppppk.
.kpLpppppppppPPk
.kpppppppppppPPk
kppppqppppppPPPk
kppqqqqpppppPPPk
kpqPPqqqpppppPPk
kqkkkkqqqppppPPk
kqqWkkqqqpppPpPk
kqqbkkqqqqpppPPk
kqqqqqqqqqqpPPk.
.kqqqqqqqqqqtk..
.kqqqqkkqqqttk..
..kkqqqqqqttk...
....kkkkkkk.....
"""
PAIGE_RILED = """
.....kkkkkkk....
...kkpppppppkk..
..kpLLLpppppppk.
.kpLpppppppppPPk
.kpppppppppppPPk
kppppqppppppPPPk
kpPPqqqpppppPPPk
kqkkPqqqpppppPPk
kqkkkkqqqppppPPk
kqqWrkqqqppPPpPk
kqqkkqqqqqpppPPk
kqqqqqqqqqqpPPk.
.kqqqqqqqqqqtk..
.kqqqkkkkqqttk..
..kkqqqqqqttk...
....kkkkkkk.....
"""


def tibias(f):
    """The tenor: ribs in an orange coat, the songbook hugged to him, one hand always a little up."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(30, 40, 1); O = 4
    # legs, slippers
    p.limb([(13, 29), (12, 32), (12, 36)], 1.8, 1.8, BONE); p.limb([(17, 29), (18, 32), (18, 36)], 1.8, 1.8, BONE)
    p.shape([(7, 38), (8, 36), (13, 36), (13, 38)], OR[0], line=K); p.shape([(14, 38), (15, 36), (20, 36), (20, 38)], OR[1], line=K)
    # the coat behind, with its tail out
    p.shape([(16, 17 + y), (21, 18 + y), (24, 22 + y), (25, 28), (28, 32), (24, 32), (23, 34), (19, 31), (15, 30)], OR[0]); p.fill([(21, 21 + y), (24, 23 + y), (25, 28), (28, 32), (24, 32), (22, 29)], OR[1])
    # ribs
    p.shape([(10, 18 + y), (17, 18 + y), (18, 26), (15, 30), (11, 29), (9, 24)], K, line=K)
    for i, (a, b) in enumerate(((10, 17), (10, 17), (10, 17), (11, 16))):
        p.box(a, 19 + y + i * 2, b - a, 1, BONE[0]); p.dots(BONE[1], (b, 19 + y + i * 2))
    p.box(13, 18 + y, 1, 10 - y, BONE[1]); p.shape([(11, 28), (17, 28), (15, 31), (12, 31)], BONE[0], line=K)
    p.fill([(17, 18 + y), (20, 18 + y), (21, 26), (19, 31), (17, 30), (18, 24)], OR[0])
    face(p, 5, 0 + y, TIBIAS_RILED if riled else TIBIAS)
    # the book, held to his chest by the near arm
    p.shape([(4, 24 + y), (10, 23 + y), (11, 31 + y), (5, 32 + y)], RE[0], line=K); p.path([(5, 31 + y), (10, 30 + y)], WH[0]); p.dots(GO[0], (6, 26 + y), (7, 27 + y), (6, 28 + y))
    p.limb([(20, 21 + y), (19, 28 + y), (12, 29 + y)], 3.4, 2.6, OR); p.shape([(8, 28 + y), (11, 27 + y), (12, 30 + y), (9, 31 + y)], BONE[0], line=K); p.dots(BONE[1], (9, 29 + y))
    p.shape([(18, 18 + y), (22, 18 + y), (23, 21 + y), (18, 21 + y)], GO[0], line=None); p.dots(GO[1], (19, 21 + y), (21, 21 + y))
    # the far hand, up beside his chin: he'd like to say something
    if riled:
        p.limb([(9, 21), (5, 21), (4, 17 - u)], 3, 2.4, OR); p.shape([(1, 10 - u + 1), (3, 9 - u), (4, 9 - u), (5, 14 - u), (4, 16 - u), (1, 15 - u)], BONE[0], line=K); p.dots(BONE[1], (4, 14 - u), (2, 15 - u))
    return p


def upright(f):
    """A piano in uniform: his lid's a hat, his keys are teeth, a tuning fork held like a sceptre."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(32, 40, 1)
    # turned brass legs on casters
    for x, t in ((13, GO[0]), (19, GO[1])):
        p.slab(x - 1, 30, 5, 7, t); p.box(x, 33, 3, 1, K); p.shape([(x - 1, 37), (x, 36), (x + 2, 36), (x + 3, 37), (x + 2, 38), (x, 38)], t, line=K); p.dots(K, (x + 1, 37))
    # tailcoat
    p.shape([(11, 21 + y), (22, 21 + y), (25, 25 + y), (26, 33), (22, 31), (20, 30), (12, 30)], RE[0]); p.fill([(21, 22 + y), (25, 25 + y), (26, 33), (22, 31), (20, 28)], RE[1]); p.box(14, 23 + y, 1, 6 - y, GO[0]); p.dots(GO[0], (12, 25 + y), (16, 25 + y), (12, 28), (16, 28))
    # the case: his head
    p.shape([(9, 6 + y), (24, 5 + y), (26, 7 + y), (26, 23 + y), (23, 25 + y), (10, 25 + y)], GR[0]); p.fill([(20, 6 + y), (25, 6 + y), (26, 8 + y), (26, 23 + y), (23, 25 + y), (20, 24 + y)], GR[1]); p.path([(22, 9 + y), (22, 19 + y)], GR[0])
    lid = -2 - u if riled else y
    p.shape([(7, 4 + lid + 2), (9, 1 + lid + 2), (24, 0 + lid + 2 + (2 if riled else 0)), (27, 2 + lid + 2 + (2 if riled else 0)), (27, 5 + y), (8, 6 + lid)], GR[0], line=K); p.path([(10, 3 + lid), (22, 3 + lid + (1 if riled else 0))], GO[0])
    p.shape([(15, 1 + lid), (16, -1 + lid + 1), (18, -1 + lid + 1), (19, 1 + lid)], RE[0], line=K)
    # lids like fallboards, a monocle, and a moustache cut out of the same brass as his hinges
    face(p, 8, 6 + (0 if riled else y), """
GGeeeeeeeGGG.
eGGGeeeGGGeee
eeeGeeeGeeeee
kkkkeeegggggg
kqrkkeegqrkkg
ekqqkeegqqqkg
eeeeeEeeggggg
eGeeeEeeeeGeg
gGgeEEeeegGge
eggggGgggggee
""" if riled else """
eeeeeeeeGGGGe
eeeeeeeGGeeGG
eGGGGeeeeeeee
GEEEEeegggggg
eEEEEkegEEEEg
kqqkkeegqqkkg
eqqkeeegqqkqg
eeeeeEeeggggg
eeGgEEgGeeeeg
eGgggggggGeeg
GgeeeGGeeegGe
"""); gap = 2 + u if riled else 0; ky = 17 + y
    p.slab(7, ky, 14, 8 + gap, K, line=K)
    if riled:
        # every key has gone its own way
        for x, off in ((8, 1), (11, 3 + u), (14, 0), (17, 2)): p.box(x, ky + 1 + off, 2, 4, WH[0]); p.box(x, ky + 4 + off, 2, 1, GO[0] if x == 14 else WH[0])
    else:
        p.box(8, ky + 1, 12, 5, WH[0]); p.box(8, ky + 6, 12, 1, INK['t'])
        for x in (9, 11, 14, 16, 18): p.box(x, ky + 1, 1, 3, K)
    # one arm behind his back, one with the fork by his chest
    p.limb([(23, 24 + y), (26, 27 + y), (24, 30)], 3.4, 2.8, (RE[1], RE[1]))
    p.shape([(20, 22 + y), (24, 22 + y), (25, 25 + y), (20, 24 + y)], GO[0], line=None)
    fx, fy = (3, 17 - u) if riled else (3, 21 + y)
    p.limb([(12, 24 + y), (10, 29 + y), (fx + 3, fy + 8)], 3.2, 2.8, RE)
    p.box(fx - 2, fy - 5, 6, 8, K); p.box(fx - 1, fy + 2, 4, 6, K); p.box(fx, fy + 1, 2, 7, GO[0]); p.box(fx - 1, fy, 4, 1, GO[0]); p.box(fx - 1, fy - 4, 1, 5, GO[0]); p.box(fx + 2, fy - 4, 1, 5, GO[1]); p.p.im.paste((0, 0, 0, 0), (fx, fy - 5, fx + 2, fy - 1))
    p.shape([(fx - 1, fy + 6), (fx + 2, fy + 5), (fx + 3, fy + 8), (fx, fy + 9)], GR[0], line=K)
    return p


def mezza(f):
    """All skull and hair, on a gown with nobody in it, hugging her boa."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(32, 38, 1)
    # the hair, thrown up and back
    p.shape([(14, 5 + y), (17, 1 + y), (18, 4 + y), (24, 0 + y), (23, 5 + y), (30, 5 + y), (26, 9 + y), (30, 13 + y), (25, 14 + y), (24, 18 + y), (19, 16 + y), (15, 13 + y)], VI[0])
    p.fill([(20, 10 + y), (26, 9 + y), (29, 13 + y), (25, 14 + y), (24, 18 + y), (19, 15 + y)], VI[1]); p.path([(17, 8 + y), (22, 3 + y)], '#c79af8'); p.path([(19, 9 + y), (26, 6 + y)], '#c79af8')
    # neck and gown
    p.box(14, 16 + y, 3, 5, K); p.box(14, 16 + y, 2, 1, WH[1]); p.box(14, 18 + y, 2, 1, WH[1])
    p.shape([(11, 21 + y), (20, 21 + y), (18, 25), (20, 29), (25, 33), (30, 31), (29, 36), (5, 36), (10, 30), (12, 25)], VI[0]); p.fill([(17, 21 + y), (20, 21 + y), (18, 25), (20, 29), (25, 33), (30, 31), (29, 36), (19, 36), (16, 28)], VI[1]); p.path([(13, 28), (11, 34)], '#c79af8'); p.dots(GO[0], (14, 25 + y), (15, 30), (13, 33), (21, 34))
    # her face
    face(p, 2, 1 + y, MEZZA_RILED if riled else MEZZA)
    # a rose at her ear, a comb
    p.shape([(16, 7 + y), (18, 6 + y), (20, 8 + y), (18, 10 + y), (16, 9 + y)], RE[0], line=K); p.dots(RE[1], (18, 8 + y)); p.dots(GO[0], (17, 12 + y), (17, 13 + y))
    # the boa, all feathers: round her neck, and one end of it down the front, or thrown up behind her
    def feathers(at):
        for r, col, dx, dy in ((3.4, K, 0, 0), (2.4, RE[1], 0, 0), (1.5, RE[0], -.5, -.6)):
            for i, (x, y0) in enumerate(at):
                k = r + (.7 if i % 2 else -.3) * (1 if r > 2 else 0); x += dx; y0 += dy
                p.fill([(x - k, y0 + (i % 2)), (x, y0 - k), (x + k, y0 - (i % 2)), (x + (i % 3) - 1, y0 + k)], col)
    if riled:
        feathers([(20, 21), (23, 20), (26, 18), (27, 15 - u), (28, 12 - u)])
    oy = 2 if riled else 0
    feathers([(20, 20 + y + oy), (17, 21 + y + oy), (14, 21 + y + oy), (11, 21 + y + oy)] + ([] if riled else [(10, 23 + y), (11, 26), (10, 28), (11, 31)]))
    return p


def paige(f):
    """She turns the pages: a book's covers on her back, glasses, one page held to her."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(28, 31, 1)
    # the book on her back
    w = 1 if riled else 0
    p.shape([(16, 11 + y), (22 + w, 9 + y - w), (24 + w, 12 + y), (25 + w, 24), (18, 27)], WH[0], line=K); p.path([(20, 12 + y), (21, 23)], WH[1]); p.shape([(15, 12 + y), (19, 10 + y), (22, 25), (18, 28), (16, 22)], BL[0], line=K); p.fill([(18, 11 + y), (19, 10 + y), (22, 25), (20, 26)], BL[1]); p.path([(17, 15 + y), (19, 24)], GO[0])
    # skirt of pages, shoes
    p.dots(K, (10, 29), (11, 29), (15, 29), (16, 29)); p.box(9, 28, 3, 2, BL[1]); p.box(14, 28, 3, 2, BL[1])
    p.shape([(8, 19), (17, 19), (19, 28), (13, 28), (6, 28)], WH[0], line=K)
    for a, b in (((9, 21), (8, 27)), ((12, 21), (12, 27)), ((15, 21), (16, 27))): p.path([a, b], WH[1])
    # jumper
    p.shape([(8, 14 + y), (16, 14 + y), (17, 20), (8, 20)], PU[0]); p.fill([(14, 14 + y), (16, 14 + y), (17, 20), (14, 20)], PU[1]); p.box(11, 14 + y, 2, 2, WH[0])
    # tail of hair, tied
    p.limb([(16, 4 + y), (20, 6 + y), (20, 11 + y), (18, 15 + y)], 3.6, 2.4, RE)
    face(p, 3, 0 + y, PAIGE_RILED if riled else PAIGE)
    p.dots(RE[0], (16, 1 + y), (17, 2 + y), (18, 1 + y), (16, 3 + y))
    # one page, held out a little; riled it's up, and wet
    py = 14 - u if riled else 16 + y
    p.limb([(15, 16 + y), (13, 19 + y), (8, py + 5)], 3, 2.6, PU)
    p.shape([(0, py), (6, py - 1), (7, py + 7), (1, py + 8)], '#fff6dc', line=K); p.path([(2, py + 2), (4, py + 2)], BL[0] if riled else PU[0]); p.path([(3, py + 5), (5, py + 5)], BL[0] if riled else PU[0])
    if riled:
        p.box(2, py + 10, 1, 2, BL[0]); p.dots(BL[0], (5, py + 9 + u))
    p.shape([(6, py + 4), (8, py + 3), (9, py + 5), (7, py + 6)], WH[0], line=K)
    return p


def hand(p, x, y, up=True):
    """Off by itself, with a cuff."""
    p.shape([(x + 1, y + 8), (x + 6, y + 8), (x + 6, y + 10), (x + 1, y + 10)], NA[0], line=K)
    p.shape([(x, y + 3), (x + 1, y + 1), (x + 6, y + 1), (x + 7, y + 4), (x + 5, y + 7), (x + 2, y + 7)], BONE[0], line=K); p.fill([(x + 5, y + 2), (x + 7, y + 4), (x + 5, y + 7)], BONE[1])
    if up:
        for i, h in enumerate((3, 4, 4, 2)):
            p.box(x + i * 2 - 1, y + 2 - h, 3, h + 1, K); p.box(x + i * 2, y + 3 - h, 1, h, BONE[0])
    else:
        p.dots(BONE[1], (x + 1, y + 4), (x + 3, y + 5)); p.box(x + 2, y + 3, 1, 3, K); p.box(x + 4, y + 3, 1, 3, K)


def mori(f):
    """The boss. A head the size of a bass drum, a tailcoat that stops at the spine, and two hands that aren't on anything."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(58, 64, 1)
    X0 = 12
    # hair, all of it blown back
    p.shape([(30, 8 + y), (38, 5 + y), (47, 3 + y), (43, 8 + y), (54, 7 + y), (48, 10 + y), (56, 13 + y), (48, 17 + y), (54, 23 + y), (46, 24 + y), (48, 31 + y), (40, 28 + y), (32, 24 + y)], WH[0])
    p.fill([(38, 14 + y), (55, 13 + y), (48, 17 + y), (53, 23 + y), (45, 24 + y), (48, 31 + y), (40, 28 + y), (35, 20 + y)], '#c9c2ee'); p.fill([(38, 21 + y), (45, 24 + y), (48, 31 + y), (40, 28 + y)], WH[1])
    for a, b in (((38, 9 + y), (44, 6 + y)), ((40, 11 + y), (50, 9 + y))): p.path([a, b], '#c9c2ee')
    # spine, looped round like a watch chain
    for i, (sx, sy) in enumerate(((36, 50), (34, 53), (33, 56), (35, 59), (38, 61), (42, 61), (45, 59), (46, 56))):
        p.shape([(sx, sy), (sx + 2, sy), (sx + 2, sy + 1), (sx, sy + 1)], BONE[i % 2 if i < 5 else 1], line=K)
    # tails of the coat, then the coat
    p.shape([(36, 34 + y), (46, 36 + y), (54, 33 + y), (55, 38 + y), (50, 44), (53, 47), (45, 51), (38, 50)], NA[1]); p.path([(44, 40 + y), (52, 36 + y)], NA[0]); p.path([(43, 46), (50, 46)], NA[0])
    p.shape([(29, 33 + y), (40, 33 + y), (43, 38 + y), (42, 48), (37, 52), (32, 48), (30, 41 + y)], NA[0]); p.fill([(38, 33 + y), (40, 33 + y), (43, 38 + y), (42, 48), (37, 51), (38, 42)], NA[1])
    p.fill([(29, 34 + y), (34, 34 + y), (34, 44), (32, 47), (30, 41 + y)], WH[0]); p.dots(K, (32, 40 + y), (32, 43 + y)); p.path([(35, 35 + y), (35, 46)], K)
    # the head
    jaw = 4 + u if riled else 0
    if riled:
        p.shape([(13, 27), (32, 27), (32, 29 + jaw), (29, 32 + jaw), (15, 32 + jaw), (13, 29 + jaw)], BONE[1], line=K); p.box(14, 26, 17, 3 + jaw, K); p.box(18, 28 + jaw, 8, 1, RE[0])
        p.box(15, 29 + jaw, 15, 2, BONE[0])
        for x in range(17, 30, 3): p.box(x, 29 + jaw, 1, 2, K)
    p.shape([(9, 20 + y), (8, 14 + y), (10, 10 + y), (16, 7 + y), (26, 7 + y), (33, 10 + y), (36, 15 + y), (35, 20 + y), (32, 25 + y), (31, 31 + y - (4 if riled else 0)), (14, 31 + y - (4 if riled else 0)), (13, 25 + y)], BONE[0], line=K)
    p.fill([(29, 8 + y), (33, 10 + y), (36, 15 + y), (35, 20 + y), (32, 25 + y), (31, 30 + y - (4 if riled else 0)), (27, 30 + y - (4 if riled else 0)), (30, 22 + y), (32, 14 + y)], BONE[1])
    p.path([(26, 8 + y), (27, 10 + y), (25, 11 + y)], K)
    p.shape([(10, 18 + y), (11, 13 + y), (18, 13 + y), (19, 18 + y), (16, 21 + y), (12, 21 + y)], K, line=None); p.shape([(23, 18 + y), (23, 13 + y), (30, 13 + y), (31, 18 + y), (28, 21 + y), (25, 21 + y)], K, line=None)
    p.fill([(20, 20 + y), (21, 20 + y), (21, 24 + y), (18, 24 + y)], K); p.fill([(22, 21 + y), (24, 24 + y), (22, 24 + y)], K)
    sh, dk = BONE[1], '#7a6a72'
    # hollows under the cheekbones, bags under the eyes
    p.path([(11, 23 + y), (14, 24 + y), (17, 23 + y)], sh); p.path([(24, 23 + y), (28, 24 + y), (31, 22 + y)], dk); p.fill([(14, 25 + y), (16, 27 + y), (15, 29 + y if not riled else 25)], sh); p.path([(29, 25 + y), (28, 28 + y if not riled else 25)], dk)
    if riled:
        p.fill([(8, 9), (12, 10), (19, 15), (18, 17), (10, 13)], WH[0]); p.fill([(22, 15), (30, 9), (34, 7), (32, 12), (24, 17)], WH[0]); p.path([(10, 14), (18, 18)], K); p.path([(24, 18), (32, 13)], K); p.path([(20, 13), (20, 16)], dk); p.path([(22, 13), (21, 15)], dk)
        for ex in (14, 26): p.box(ex, 18, 3, 2, RE[0]); p.dots(WH[0], (ex, 18))
        p.box(14, 26, 17, 1, K)
        for x, h in ((15, 2), (18, 3), (21, 2), (24, 3), (27, 2)): p.box(x, 25, 2, h, BONE[0]); p.dots(sh, (x + 1, 24 + h))
    else:
        # one brow up; the eyes are on somebody in the second row
        p.fill([(8, 13 + y), (12, 11 + y), (19, 13 + y), (18, 15 + y), (12, 13 + y), (9, 15 + y)], WH[0]); p.fill([(22, 11 + y), (27, 8 + y), (33, 10 + y), (34, 13 + y), (28, 10 + y), (23, 13 + y)], WH[0]); p.path([(12, 14 + y), (18, 16 + y)], K)
        for ex, ey in ((12, 16), (24, 15)):
            p.box(ex, ey + y, 4, 4, GO[0]); p.box(ex, ey + 1 + y, 2, 2, K); p.dots(WH[0], (ex + 3, ey + y))
        p.path([(13, 26 + y), (17, 25 + y), (23, 26 + y), (30, 25 + y)], K)
        for x, h in ((15, 4), (18, 3), (21, 4), (24, 3), (27, 4)): p.box(x, 27 + y, 2, h, WH[0]); p.box(x - 1, 27 + y, 1, 4, K)
        p.box(29, 27 + y, 1, 3, K)
    # bow tie
    ty = 33 + y + (1 if riled else 0)
    p.shape([(27, ty), (31, ty + 1), (35, ty), (35, ty + 4), (31, ty + 3), (27, ty + 4)], RE[0], line=K); p.dots(RE[1], (31, ty + 1), (31, ty + 2), (34, ty + 3))
    # his hands: one with the baton, by his chin or over his head; one asking for quiet
    by = 24 - u if riled else 35 + (1 - u)
    p.path([(4, by + 3), (1 if not riled else 6, by - 9)], WH[0]); p.path([(5, by + 3), (2 if not riled else 7, by - 9)], WH[1]); hand(p, 2, by, up=False)
    hand(p, 17, 42 + u)
    return p


CAST = dict(Tibias=tibias, Upright=upright, Mezza=mezza, Paige=paige, Mori=mori)

# Twelve colours each at most, the line counted; anything else drawn above becomes the nearest of them
ONLY = dict(Tibias=[K, *BONE, '#c9b8a0', '#94827c', *OR, RE[0], RE[1], *CAP, GO[0]], Upright=[K, *GR, *RE, *GO, *WH], Mezza=[K, *WH, *VI, *RE, GO[0], '#c79af8'],
            Paige=[K, *WH, *PU, *BL, RE[0], '#fff6dc', '#7a66b0', GO[0]], Mori=[K, *BONE, '#7a6a72', WH[0], '#c9c2ee', *NA, RE[0], GO[0]])


def only(im, name):
    pal = [c(x)[:3] for x in ONLY[name]]; px = im.load(); known = {}
    for y in range(im.height):
        for x in range(im.width):
            q = px[x, y]
            if q[3]:
                if q not in known:
                    known[q] = (*min(pal, key=lambda t: sum(w * (a - b) ** 2 for w, a, b in zip((3, 4, 2), t, q))), 255)
                px[x, y] = known[q]
    return im


if __name__ == '__main__':
    to = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../DarkWorld/Foes/BoneChoir')
    big = Image.new('RGBA', (240, 145), c('#5c5880')); x = 3
    for name, fn in CAST.items():
        ims = [only(fn(i).p.im, name) for i in range(4)]
        for i in (0, 2):
            b = ims[i].getbbox(); print(name, 'calm' if i == 0 else 'riled', 'map px', (b[2] - b[0]) * 1.5, (b[3] - b[1]) * 1.5)
        # (Feet on the bottom line, in every frame alike)
        low = max(im.getbbox()[3] for im in ims[:2])
        w, h = ims[0].size; s = Image.new('RGBA', (w * 3, h * 12), (0, 0, 0, 0))
        for i, im in enumerate(ims):
            t = Image.new('RGBA', (w, h), (0, 0, 0, 0)); t.alpha_composite(im, (0, h - low)); s.paste(t.resize((w * 3, h * 3), 0), (0, i * h * 3))
            big.alpha_composite(t, (x, 4 if i == 0 else 74)) if i % 2 == 0 else None
        s.save(f'{to}/{name}.png'); x += w + 6
    if len(sys.argv) > 1:
        big.resize((big.width * 6, big.height * 6), 0).save(sys.argv[1])
