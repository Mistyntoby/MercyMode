"""
The Bone Choir's five, in the player's own pixels (1.5 map pixels each): four frames each, calm, calm, riled, riled.
Riled is the same stance with another face, one arm and one prop changed.
  python3 -B tools/art/bone_choir_foes.py [preview.png]
"""
import os, sys
from darkart import *
from small import Draw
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
INK = dict(h='#fffbec', k=K, w='#f4ead2', s='#c9b8a0', d='#94827c', W='#f2eeff', r='#e23a58', R='#8e2448', g='#f2c24e', G='#ad7436', c='#92a6de', C='#5a6aa8', v='#9a4ee6', V='#5a2a9c', l='#c79af8',
           e='#2c7f66', E='#1a4a4c', p='#51407e', P='#322756', L='#7a66b0', b='#4a8cf0', q='#f2eeff', t='#a9a4d4')


def face(p, x, y, rows):
    for j, row in enumerate(rows.split()):
        for i, ch in enumerate(row):
            if ch != '.': p.dots(INK[ch], (x + i, y + j))


# A skull that's mostly mouth, eyes on the ceiling: he's listening to himself
TIBIAS = """
......kkkkkkkk....
...kkkcccccccckk..
..kcccccccccccCCk.
.kcccccccccccCCCCk
.kCCCCCCCCCCCCCCkk
.kwwwwwwwwwwwwwsk.
kwwwwwwwwwwwwwssk.
kkkkwwwkkkkwwwssk.
kkWkkwkkWWkkwwsdk.
kkkkkwkkkkkkwssdk.
.kkkwwkkkkkkwsdk..
.kwwkkwkkkkwwsdk..
..kwkkwwwwwwsdk...
..kwwwwwwwwsdk....
..kwkwkwkwksk.....
..kkkkkkkkkdk.....
...kkRRRkkkdk.....
...kwkwkwkdk......
...kwwwwwssk......
....kkkkkkk.......
"""
TIBIAS_RILED = """
......kkkkkkkk....
...kkkcccccccckk..
..kcccccccccccCCk.
.kcccccccccccCCCCk
.kCCCCCCCCCCCCCCkk
.kwwwwwwwwwwwwwsk.
kwwwwwwwwwwwwwssk.
kkkwwwwwwkkkwwssk.
kkkkwwkkkkkkwwsdk.
kkrkkwkkrrkkwssdk.
.kkkwwkkkkkkwsdk..
.kwwkkwkkkkwwsdk..
..kwkkwwwwwwsdk...
..kwkwkwkwksk.....
..kkkkkkkkkdk.....
..kkkkkkkkkdk.....
..kkkRRRkkkdk.....
..kkRRRRRkkdk.....
...kwkwkwkdk......
...kwwwwwssk......
....kkkkkkk.......
"""
# Two lids down, and her teeth together: she has waited longer for worse audiences
MEZZA = """
.....kkkkkkkk.....
...kkqqqqqqqqkk...
..kqqqqqqqqqqqtk..
.kqqqqqqqqqqqqqtk.
.kqqqqqqqqqqqqqtk.
kqqqqqqqqqqqqqqttk
kqqqqqqqqqqqqqqttk
kvvqqqqvvvvqqqqttk
kvvvqqvvvvvvqqqttk
kvvvqqvvvvvvqqqttk
kkkkqqkkkkkkkqqtk.
.kqqkkqqqqqqkqttk.
.kqkkqqqqqqqqttk..
.kqqqqqqqqqqttk...
..kqqqqqqqqtk.....
..kqkqkqkqktk.....
...kkkkkkkktk.....
...kqkqkqkttk.....
...kqqqqqttk......
....kkkkkk........
"""
MEZZA_RILED = """
.....kkkkkkkk.....
...kkqqqqqqqqkk...
..kqqqqqqqqqqqtk..
.kqqqqqqqqqqqqqtk.
.kqqqqqqqqqqqqqtk.
kqqqqqqqqqqqqqqttk
kkvvqqqqqqvvvqqttk
kkkvvqvvvkkkkkqttk
kkrkkqkkrrkkkkqttk
.kkkqqkkkkkkkqttk.
.kkqkqqkkkkkqqttk.
.kqkkqqqqqqqqttk..
.kqqqqqqqqqqttk...
..kqkqkqkqktk.....
..kkkkkkkkktk.....
..kkkkkkkkktk.....
..kkkRRRkkktk.....
..kkRRRRRkktk.....
...kqkqkqktk......
...kqqqqqttk......
....kkkkkk........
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
kpqqqqqqpppppPPk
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
kppqqqqpppppPPPk
kqqkkkqqpppppPPk
kkkkkqqqqppppPPk
kqWkkqqqqppppPPk
kqbkkqqqqqpppPPk
kqqqqqqqqqqpPPk.
.kqqqqqqqqqqtk..
.kqqqkkqqqqttk..
..kkqqqqqqttk...
....kkkkkkk.....
"""


# Bodies, pixel by pixel too, so that an arm grows out of its coat: no line where it joins, only under it. The shoulder stays
# where it is in every frame. o/O/n/N robe, dark, light, darkest; c/d the choir's collar; w/s bone; r/R book; e gold; b/B slippers
COAT = dict(N='#1c2340', o='#4a5a86', O='#323d63', n='#5b6c9a', k=K, w='#e6d8bc', s='#b7a48e', r='#cf3754', R='#8e2448', e='#e2b14a', W='#e9dfc6', c='#e2def2', d='#b4aed6', b='#8a5a44', B='#5e3a34')
TIBIAS_BODY = """
......NNNNNNNNNNN.....
.....NcccccccccdoN....
....NccccccccccddoON..
....NcccdkkkdcccdooON.
....NoccdoeodccdonnoON
....NooddooooddoOnnnoN
....NooooooOooooOonnoN
....NoooooOoooooOoooON
.kkkkkkkkOooooooOoooON
krrrrrrrkkoooOoooooooN
krreerrkwwkoOoooooooN.
krrerrkwwwsnooooooOON.
krrrrrkwwwsooooooOONoN
krrrrrrkssNOOOOOONNooN
kRRRRRRkNNNNNNNNooooON
kWWWWWWkNooooooooooOON
.kkkkkkkNoooooooooOOON
........NNNNNoooNNNNN.
.........kwsk.kwsk....
.......kkbbbkkbbb.....
......kbbbbBkbbbBk....
......kkkkkkkkkkkk....
"""
TIBIAS_FAR = """
.kkkk....
kwwwsk...
kwkwsk...
kwwwsk...
.kssk....
.NOONN...
.NOOOON..
..NOOOON.
...NOOOO.
....NNNOO
"""
UNIFORM = dict(N='#171327', r='#554e70', R='#302b48', q='#423c5a', g='#d9a848', k=K, h='#2c7f66', H='#1a4a4c')
UPRIGHT_BODY = """
.....NrrrrrrrrrrrrrqRN.
....NrrrrrgrrrrgrrrqRN.
.kkNrrrrRrrgrrrgrrrqRRN
khhqrrrqNrrgrrrgrrrqRRN
khhqrrRNrrrgrrrgrrrqRRN
.kkNNNNqrrrrrrrrrrqqRRN
......NqrrrrrrrrrqqRRRN
......NRRRRRRRRRRRRNNNN
......NNNNNNNNNNNNN....
"""
UPRIGHT_UP = """
.khhk..................
.khhk..................
.NqrN.NrrrrrrrrrrrrqRN.
.NrrqNrrrrgrrrrgrrrqRN.
.NqrrrrrRrrgrrrgrrrqRRN
..NqrrrRNrrgrrrgrrrqRRN
...NNNNNrrrgrrrgrrrqRRN
......NqrrrrrrrrrrqqRRN
......NqrrrrrrrrrqqRRRN
......NRRRRRRRRRRRRNNNN
......NNNNNNNNNNNNN....
"""
JUMPER = dict(N='#1f1840', p='#5a4888', P='#322756', q='#463870', W='#dcd8ee', h='#dcd8ee', H='#a9a4d4', k=K)
PAIGE_BODY = """
...NpWWppppqPN
..NppWppppppqN
..NppppppppqPN
.NpppqPppppqPN
hhpppppppqPPN.
hHNNNNNppqPNN.
......NNNNN...
"""


def rows(p, x, y, art, pal):
    for j, row in enumerate(art.split()):
        for i, ch in enumerate(row):
            if ch != '.': p.dots(pal[ch], (x + i, y + j))


def tibias(f):
    """The tenor: ribs in an orange coat, the songbook hugged to him, one hand always a little up."""
    riled, u = f >= 2, f % 2
    p = Draw(28, 41)
    # (The far hand, up beside his chin: he'd like to say something)
    if riled: rows(p, 0, 14 - u, TIBIAS_FAR, COAT)
    rows(p, 3, 19, TIBIAS_BODY, COAT)
    face(p, 5, 0 if riled else u, TIBIAS_RILED if riled else TIBIAS)
    return p


def upright(f):
    """A piano in uniform: his lid's up, his keys are teeth, a tuning fork held like a sceptre."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(32, 40)
    # turned brass legs on casters
    for x, t in ((13, GO[0]), (19, GO[1])):
        p.slab(x - 1, 30, 5, 6, t); p.box(x, 33, 3, 1, K); p.shape([(x - 1, 36), (x, 35), (x + 2, 35), (x + 3, 36), (x + 2, 37), (x, 37)], t, line=K); p.dots(K, (x + 1, 36))
    fx, fy = (3, 19 - u) if riled else (3, 21)
    p.box(fx - 2, fy - 5, 6, 8, K); p.box(fx - 1, fy + 2, 4, 7, K); p.box(fx, fy + 1, 2, 7, GO[0]); p.box(fx - 1, fy, 4, 1, GO[0]); p.box(fx - 1, fy - 4, 1, 5, GO[0]); p.box(fx + 2, fy - 4, 1, 5, GO[1]); p.p.im.paste((0, 0, 0, 0), (fx, fy - 5, fx + 2, fy - 1))
    # his coat, and the arm that's got the fork; the other's behind his back
    if riled: rows(p, 2, 22, UPRIGHT_UP, UNIFORM)
    else: rows(p, 2, 24, UPRIGHT_BODY, UNIFORM)
    # the case: his head
    p.shape([(9, 6 + y), (24, 5 + y), (26, 7 + y), (26, 23 + y), (23, 25 + y), (10, 25 + y)], GR[0]); p.fill([(20, 6 + y), (25, 6 + y), (26, 8 + y), (26, 23 + y), (23, 25 + y), (20, 24 + y)], GR[1]); p.path([(22, 9 + y), (22, 19 + y)], GR[0])
    # two eyes, wide open and looking at you: the keyboard's the rest of the face
    face(p, 8, 9 + (0 if riled else y), """
ekkkkeekkkke
kqqqqkkqqqqk
kqkkqkkqkkqk
kqkkqkkqkkqk
eqqqqeeqqqqe
""" if not riled else """
kkeeeeeeeekk
kkkkeeeekkkk
kqqkkeekkqqk
kqrrqkkqrrqk
eqrrqeeqrrqe
eqqqqeeqqqqe
"""); gap = 2 + u if riled else 0; ky = 17 + y
    p.slab(7, ky, 14, 8 + gap, K, line=K)
    if riled:
        # every key has gone its own way
        for x, off in ((8, 1), (11, 3 + u), (14, 0), (17, 2)): p.box(x, ky + 1 + off, 2, 4, WH[0]); p.box(x, ky + 4 + off, 2, 1, GO[0] if x == 14 else WH[0])
    else:
        p.box(8, ky + 1, 12, 5, WH[0]); p.box(8, ky + 6, 12, 1, INK['t'])
        for x in (9, 11, 14, 16, 18): p.box(x, ky + 1, 1, 3, K)
    # the lid's up, on its stick, and there are strings under it: a couple of them gone, when he's riled
    q, t = Draw(32, 48), 8 + (0 if riled else y); up = 1 + u if riled else 0
    q.p.im.alpha_composite(p.p.im, (0, 8))
    q.fill([(9, t + 6), (26, t + 6), (24, t + 4), (9, t - 3 - up)], '#0e2a30')
    for i, x in enumerate((13, 15, 17, 19, 21)):
        top = t - 1 + (x - 9) // 3 - up
        if riled and i in (1, 3): q.path([(x, t + 5), (x + 1, t + 3), (x, t + 2)], GO[0])
        else: q.path([(x, t + 5), (x, top)], (GO[0], GO[1])[i % 2])
    q.path([(10, t + 5), (10, t - 3 - up)], '#c9b8a0'); q.path([(9, t + 6), (26, t + 6)], GR[0])
    q.shape([(6, t - 6 - up), (8, t - 7 - up), (27, t + 2), (28, t + 4), (27, t + 5), (25, t + 4)], GR[0], line=K); q.path([(8, t - 5 - up), (26, t + 4)], GR[1])
    return q


def mezza(f):
    """All skull and hair, on a gown with nobody in it, hugging her boa."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(32, 38)
    # the hair, thrown up and back
    p.shape([(14, 5 + y), (17, 1 + y), (18, 4 + y), (24, 0 + y), (23, 5 + y), (30, 5 + y), (26, 9 + y), (30, 13 + y), (25, 14 + y), (24, 18 + y), (19, 16 + y), (15, 13 + y)], VI[0])
    p.fill([(20, 10 + y), (26, 9 + y), (29, 13 + y), (25, 14 + y), (24, 18 + y), (19, 15 + y)], VI[1]); p.path([(17, 8 + y), (22, 3 + y)], '#c79af8'); p.path([(19, 9 + y), (26, 6 + y)], '#c79af8')
    # neck and gown
    p.box(14, 16 + y, 3, 5, K); p.box(14, 16 + y, 2, 1, WH[1]); p.box(14, 18 + y, 2, 1, WH[1])
    p.shape([(11, 21 + y), (20, 21 + y), (18, 25), (20, 29), (25, 33), (30, 31), (29, 36), (5, 36), (10, 30), (12, 25)], VI[0]); p.fill([(17, 21 + y), (20, 21 + y), (18, 25), (20, 29), (25, 33), (30, 31), (29, 36), (19, 36), (16, 28)], VI[1]); p.path([(13, 28), (11, 34)], '#c79af8'); p.dots(GO[0], (14, 25 + y), (15, 30), (13, 33), (21, 34))
    # her face
    face(p, 2, 1 + y, MEZZA_RILED if riled else MEZZA)
    if riled: p.dots(K, (14, 21), (14, 22), (15, 21))
    # a rose at her ear, a comb
    p.shape([(16, 7 + y), (18, 6 + y), (20, 8 + y), (18, 10 + y), (16, 9 + y)], RE[0], line=K); p.dots(RE[1], (18, 8 + y))
    # the boa, all feathers: round her neck, and one end of it down the front, or thrown up behind her
    def feathers(at):
        for r, col, dx, dy in ((3.4, K, 0, 0), (2.4, RE[1], 0, 0), (1.5, RE[0], -.5, -.6)):
            for i, (x, y0) in enumerate(at):
                k = r + (.7 if i % 2 else -.3) * (1 if r > 2 else 0); x += dx; y0 += dy
                p.fill([(x - k, y0 + (i % 2)), (x, y0 - k), (x + k, y0 - (i % 2)), (x + (i % 3) - 1, y0 + k)], col)
    if riled:
        feathers([(20, 21), (23, 20), (26, 18), (27, 15 - u), (28, 12 - u)])
    oy = 3 if riled else 2
    feathers([(20, 20 + y + oy), (17, 21 + y + oy), (14, 22 + y + oy)] + ([(11, 22 + y + oy)] if riled else [(12, 25 + y), (12, 28), (11, 31)]))
    return p


def paige(f):
    """She turns the pages: a book's covers on her back, glasses, one page held to her."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(28, 31)
    # the book on her back
    w = 1 if riled else 0
    p.shape([(16, 11 + y), (22 + w, 9 + y - w), (24 + w, 12 + y), (25 + w, 24), (18, 27)], WH[0], line=K); p.path([(20, 12 + y), (21, 23)], WH[1]); p.shape([(15, 12 + y), (19, 10 + y), (22, 25), (18, 28), (16, 22)], BL[0], line=K); p.fill([(18, 11 + y), (19, 10 + y), (22, 25), (20, 26)], BL[1]); p.path([(17, 15 + y), (19, 24)], GO[0])
    # skirt of pages, shoes
    p.dots(K, (10, 29), (11, 29), (15, 29), (16, 29)); p.box(9, 28, 3, 2, BL[1]); p.box(14, 28, 3, 2, BL[1])
    p.shape([(8, 19), (17, 19), (19, 28), (13, 28), (6, 28)], WH[0], line=K)
    for a, b in (((9, 21), (8, 27)), ((12, 21), (12, 27)), ((15, 21), (16, 27))): p.path([a, b], WH[1])
    # tail of hair, tied
    p.limb([(16, 4 + y), (20, 6 + y), (20, 11 + y), (18, 15 + y)], 3.6, 2.4, RE)
    face(p, 3, 0 + y, PAIGE_RILED if riled else PAIGE)
    p.dots(RE[0], (16, 1 + y), (17, 2 + y), (18, 1 + y), (16, 3 + y))
    # one page, held out a little; riled it's up, and wet
    py = 14 - u if riled else 16 + y
    p.shape([(0, py), (6, py - 1), (7, py + 7), (1, py + 8)], '#fff6dc', line=K); p.path([(2, py + 2), (4, py + 2)], BL[0] if riled else PU[0]); p.path([(3, py + 5), (5, py + 5)], BL[0] if riled else PU[0])
    if riled:
        p.box(2, py + 10, 1, 2, BL[0]); p.dots(BL[0], (5, py + 9 + u))
    rows(p, 5, 15, PAIGE_BODY, JUMPER)
    return p


# The skull in three tones: light from the left, the temple and the back of the jaw in shadow, hollow under the cheekbone
MORI = """
............kkkkkkkkk...........
.........kkkssssssssskkk........
........kwssssssssssssskk.......
......kkwwwwssssssssssssssk.....
.....kwwhhhhwwssswwwwwssssdk....
....kwhhhhhhhwwwwwwwwwwsssddk...
....kwhhhhhhwwwwwwwwwwwsssddk...
...kwhhhwwwwwwwkkkwwwwwsssdddk..
..kwwkwwwwwwwkkkkkkkwwwsssdddk..
..kwkkkkwwwwkkkkkkkkkwssssdddk..
.kwkkkkkwwwkkkkkkkkkkkssssdddk..
.kwkggkkkwwkkkggkkkkkksssddddk..
..kkggkkkwwkkkggkkkkkksssddddk..
...kkkkkkwwkkkkkkkkkkkssddddk...
...kkkkkwkwwkkkkkkkkkssdddddk...
...kkkkwkkwwwkkkkkkksssddddk....
..kwhhhwkkkwwwwkkkhhhwwddkk.....
..kwwwwwwwwwwwwwwwwwwssdk.......
...kkswwwwwwwwwwwssssdddk.......
.....kswwwwwwwssdddddddk........
....kwwwwwwwwwwssddddddk........
....kwkwwkwwkwwkskdddddk........
....kwkwwkwwkwwkskdddddk........
"""
MORI_SHUT = """
....kkkkkkkkkkkkkkdddddk........
.......khhhhwwsssdddddk.........
.......kwwwwwssssdddkk..........
........kwwwsssssddk............
.........kkkkkkkkkk.............
"""
# (Angry's in the brow: it comes down over the light)
MORI_RILED = """
............kkkkkkkkk...........
.........kkkssssssssskkk........
........kwssssssssssssskk.......
......kkwwwwssssssssssssssk.....
.....kwwhhhhwwssswwwwwssssdk....
....kwhhhhhhhwwwwwwwwwwsssddk...
....kwhhhhhhwwwwwwwwwwwsssddk...
...wwhhhwwwwwwwwwwwwwwwsssdddk..
..kwwwwwwwwwwwwwwwwwwwwsssdddk..
..kwwwwwwwwwwwwwwwwkkwssssdddk..
.kwkkkwwwwwwwwwwwkkkkkssssdddk..
.kwkkkkkwwwwwwwkkkkkkksssddddk..
..kkrrkkkwwwwkrrrkkkkksssddddk..
...kkrkkkwwkkkkrrkkkkkssddddk...
...kkkkkwkwwkkkkkkkkkssdddddk...
...kkkkwkkwwwkkkkkkksssddddk....
..kwhhhwkkkwwwwkkkhhhwwddkk.....
..kwwwwwwwwwwwwwwwwwwssdk.......
...kkswwwwwwwwwwwssssdddk.......
.....kswwwwwwwssdddddddk........
....kwwwwwwwwwwssddddddk........
....kwkwwkwwkwwkskdddddk........
....kwkwwkwwkwwkskdddddk........
"""
MORI_OPEN = """
....kkwkkwkkwkkkkkddddk.........
......kkkkkkkkkkkkddddk.........
......kkkkkkkkkkkkddddk.........
.......krrrrrrkkkkddddk.........
.......krRRRrrrkkkdddk..........
.......kwkwwkwwkskdddk..........
.......kwwwwwwsssdddk...........
........kwwwwssssddk............
.........kkkkkkkkkk.............
"""


def hand(p, x, y, up=True):
    """Off by itself, with a cuff."""
    p.shape([(x + 1, y + 7), (x + 5, y + 7), (x + 5, y + 8), (x + 1, y + 8)], NA[0], line=K)
    p.shape([(x, y + 3), (x + 1, y + 1), (x + 5, y + 1), (x + 6, y + 3), (x + 5, y + 6), (x + 1, y + 6)], BONE[0], line=K); p.fill([(x + 5, y + 2), (x + 6, y + 3), (x + 5, y + 6), (x + 4, y + 6)], INK['s'])
    if up:
        for i, h in enumerate((2, 3, 3)): p.box(x + i * 2 - 1, y + 1 - h, 3, h + 1, K); p.box(x + i * 2, y + 2 - h, 1, h, BONE[0])
    else:
        p.box(x + 2, y + 3, 1, 3, K); p.box(x + 4, y + 3, 1, 2, INK['d'])


def mori(f):
    """The boss: all skull, a tailcoat that stops at the spine, and two hands that aren't on anything."""
    riled, u = f >= 2, f % 2
    y = 0 if riled else u
    p = Draw(48, 54); X = 3
    at = lambda dx, dy, *q: [(a + dx, b + dy) for a, b in q]
    # hair, all of it blown back
    h = lambda *q: at(6, y, *q)
    p.shape(h((20, 3), (26, 1), (32, 0), (30, 4), (36, 4), (32, 7), (37, 11), (31, 12), (33, 17), (26, 16), (20, 15)), WH[0])
    p.fill(h((23, 9), (31, 8), (36, 11), (31, 12), (32, 16), (26, 15), (21, 14)), '#c9c2ee'); p.path(h((27, 5), (31, 2)), '#c9c2ee'); p.path(h((27, 13), (30, 15)), WH[0])
    # spine, looped round like a watch chain
    for i, (sx, sy) in enumerate(((22, 42), (20, 45), (20, 48), (23, 50), (27, 50), (30, 48), (30, 45))):
        p.shape(at(4, 1, (sx, sy), (sx + 2, sy), (sx + 2, sy + 1), (sx, sy + 1)), (BONE[0], INK['s'])[i % 2] if i < 4 else INK['d'], line=K)
    # tails, then the coat
    c = lambda *q: at(4, 1, *q)
    p.shape(c((24, 31 + y), (27, 32 + y), (34, 29 + y), (31, 33 + y), (30, 35 + y), (35, 39), (29, 39), (24, 40)), NA[1])
    p.shape(c((16, 25 + y), (25, 25 + y), (28, 32 + y), (27, 40), (23, 43), (19, 40), (17, 33 + y)), NA[0]); p.fill(c((24, 28 + y), (26, 28 + y), (28, 32 + y), (27, 40), (24, 42), (25, 35)), NA[1])
    p.fill(c((16, 28 + y), (21, 28 + y), (21, 36), (19, 39), (17, 33 + y)), WH[0]); p.dots(K, *c((19, 33 + y), (19, 36 + y))); p.path(c((22, 29 + y), (22, 38)), K)
    ty = 28 + y + (4 if riled else 0)
    p.shape(c((15, ty), (18, ty + 1), (22, ty), (22, ty + 3), (18, ty + 2), (15, ty + 3)), RE[0], line=K); p.dots(RE[1], *c((18, ty + 1), (18, ty + 2), (21, ty + 2)))
    face(p, X, y, MORI_RILED + MORI_OPEN if riled else MORI + MORI_SHUT)
    # his hands: one with the baton, one asking for quiet; angry, the first one is further out, because his jaw needs the room
    by, x = (27 - u, 0) if riled else (31 + u, 1)
    p.path([(x + 2, by + 2), (x, by - 7)], WH[0]); p.path([(x + 3, by + 2), (x + 1, by - 7)], '#c9c2ee'); hand(p, x, by, up=False)
    hand(p, 10, 39 + u)
    return p


# Light to dark, five or so steps to a material as on the player's own sprite, and what its outline is made of against the open
STEPS = dict(bone=(['#faf1da', '#f4ead2', '#deccb0', '#bda68f', '#8f7873', '#64505c'], '#33222f'), hair=(['#f0ecfc', '#e4defc', '#c0b8ec', '#948bca', '#6b62a4'], '#322c60'),
             navy=(['#7ea0ee', '#4a6cc4', '#33509c', '#263b7a', '#19264f'], '#0d1230'), red=(['#ff8c98', '#e23a58', '#b02a4e', '#74193c'], '#3f0d28'))
# Where each of the flat colours sits in its steps
FLAT = {'#fffbec': ('bone', 0), '#f4ead2': ('bone', 1), '#c9b8a0': ('bone', 3), '#94827c': ('bone', 4), '#f2eeff': ('hair', 1), '#c9c2ee': ('hair', 2), '#33509c': ('navy', 2), '#22305f': ('navy', 3), '#e23a58': ('red', 1), '#8e2448': ('red', 2)}


def lit(im, head=None):
    """
    Light from up on the left: what faces it is a step lighter, what turns away a step darker, and between two tones that are two
    steps apart comes the one that's missing. The outline takes the colour of what it's round, but not between two things.
    head: a box where only the missing steps are put in, because it has been drawn with its own light.
    """
    w, h = im.size; px = im.load(); step = {}; line = set()
    for y in range(h):
        for x in range(w):
            q = px[x, y]
            if q[3]:
                name = '#%02x%02x%02x' % q[:3]
                if name in FLAT: step[x, y] = FLAT[name]
                elif name == K: line.add((x, y))
    out = {}
    for (x, y), (m, n) in step.items():
        ramp = STEPS[m][0]; near = lambda dx, dy: step.get((x + dx, y + dy), (None, 0)); own = lambda dx, dy: near(dx, dy)[0] == m
        inside = m == 'bone' and head and head[0] <= x < head[2] and head[1] <= y < head[3]
        if inside:
            if n == 1 and any(own(*d) and near(*d)[1] == 3 for d in ((1, 0), (0, 1), (-1, 0), (0, -1), (1, 1), (2, 0))): n = 2
            elif n == 4 and not own(1, 0) and not own(2, 1): n = 5
        elif m == 'hair' and y > 26 and x > 8: n += not own(1, 0) and not own(2, 0) and own(-1, 0)   # (A shirt front: starched)
        elif not own(-1, 0) and own(1, 0) or not own(0, -1) and own(0, 1) and own(1, 0): n -= 1
        elif not own(1, 0) or not own(0, 1): n += 1
        out[x, y] = ramp[max(0, min(len(ramp) - 1, n))]
    for x, y in line:
        if any(not (0 <= x + a < w and 0 <= y + b < h) or not px[x + a, y + b][3] for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
            around = [step[x + a, y + b][0] for a in (-1, 0, 1) for b in (-1, 0, 1) if (x + a, y + b) in step]
            if around and len(set(around)) == 1: out[x, y] = STEPS[around[0]][1]
    for (x, y), col in out.items(): px[x, y] = c(col)
    return im


# What each flat colour is made of: its light tone toned down, the tone between it and its dark one, and the line round it
STUFF = {'#f4ead2': ('#ebdfc4', '#cdbda3', '#3b2a36'), '#c9b8a0': (None, None, '#3b2a36'), '#94827c': (None, None, '#3b2a36'), '#92a6de': ('#8c9fd6', '#7486c2', '#28305c'), '#5a6aa8': (None, None, '#28305c'),
         '#f2eeff': ('#e2def2', '#c4c0e2', '#332d58'), '#a9a4d4': (None, None, '#332d58'), '#9a4ee6': ('#8f49d4', '#7539b6', '#2c1450'), '#5a2a9c': (None, None, '#2c1450'), '#c79af8': ('#ab74e4', None, '#2c1450'),
         '#2c7f66': (None, '#23655a', '#0e2a30'), '#1a4a4c': (None, None, '#0e2a30'), '#e23a58': ('#cf3754', '#ae2d4f', '#4a1430'), '#8e2448': (None, None, '#4a1430'), '#f2c24e': ('#e2b14a', '#cb953f', '#553018'), '#ad7436': (None, None, '#553018'),
         '#51407e': ('#5a4888', '#463870', '#1f1840'), '#322756': (None, None, '#1f1840'), '#7a66b0': ('#7460a8', None, '#1f1840'), '#4a8cf0': ('#4680d8', '#3867bc', '#16264f'), '#2a4fa8': (None, None, '#16264f'), '#fff6dc': ('#efe6cc', None, '#4a3d44')}
DARK = {'#f4ead2': '#c9b8a0', '#92a6de': '#5a6aa8', '#f2eeff': '#a9a4d4', '#9a4ee6': '#5a2a9c', '#2c7f66': '#1a4a4c', '#e23a58': '#8e2448', '#f2c24e': '#ad7436', '#51407e': '#322756', '#4a8cf0': '#2a4fa8'}


def soft(im):
    """No gloss: nothing to white, one tone between light and dark, and an outline of the thing's own colour against the open."""
    w, h = im.size; old = im.copy().load(); px = im.load()
    at = lambda x, y: '#%02x%02x%02x' % old[x, y][:3] if 0 <= x < w and 0 <= y < h and old[x, y][3] else ''
    for y in range(h):
        for x in range(w):
            q = at(x, y)
            if q in STUFF:
                light, mid, _ = STUFF[q]
                if mid and DARK.get(q) in (at(x + 1, y), at(x, y + 1), at(x + 1, y + 1)): px[x, y] = c(mid)
                elif light: px[x, y] = c(light)
            elif q == K and not all(at(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                near = [STUFF[t][2] for a in (-1, 0, 1) for b in (-1, 0, 1) if (t := at(x + a, y + b)) in STUFF]
                if near: px[x, y] = c(max(sorted(set(near)), key=near.count))
    return im


CAST = dict(Tibias=tibias, Upright=upright, Mezza=mezza, Paige=paige, Mori=mori)

# Mori's colours before the light: anything else drawn above becomes the nearest of them
ONLY = dict(Mori=[K, '#fffbec', BONE[0], '#c9b8a0', '#94827c', WH[0], '#c9c2ee', *NA, *RE, GO[0]])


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
    big = Image.new('RGBA', (240, 160), c('#5c5880')); x = 3
    for name, fn in CAST.items():
        # (Mori's head has its own light)
        ims = [lit(only(fn(i).p.im, name), (3, 0, 33, 33)) if name == 'Mori' else soft(fn(i).p.im) for i in range(4)]
        for i in (0, 2):
            b = ims[i].getbbox(); print(name, 'calm' if i == 0 else 'riled', 'map px', (b[2] - b[0]) * 1.5, (b[3] - b[1]) * 1.5)
        # (Feet on the bottom line, in every frame alike)
        low = max(im.getbbox()[3] for im in ims[:2])
        w, h = ims[0].size; s = Image.new('RGBA', (w * 3, h * 12), (0, 0, 0, 0))
        for i, im in enumerate(ims):
            t = Image.new('RGBA', (w, h), (0, 0, 0, 0)); t.alpha_composite(im, (0, h - low)); s.paste(t.resize((w * 3, h * 3), 0), (0, i * h * 3))
            big.alpha_composite(t, (x, 4 if i == 0 else 82)) if i % 2 == 0 else None
        s.save(f'{to}/{name}.png'); x += w + 6
    if len(sys.argv) > 1:
        big.resize((big.width * 6, big.height * 6), 0).save(sys.argv[1])
