"""
The night job's rooms (DarkWorld/Tiles/Hoard/*.png): what the crew's dug, and the bank with nobody in it. Same pixels and rules
as hoard_bank.py. Whatever stands in a room with a scale model has a small one too, Mini + its name, made from the big one.

  python3 tools/art/hoard_night.py
"""
import os, random
from collections import Counter
from darkart import *
from small import *
import hoard_bank as bank
from hoard_bank import far, digit, blocks, copper_one, DIRT, OUT

PEOPLE = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Foes/Hoard')
# light, itself, shade, dark, and its line
WD = ('#d0a080', '#b07c60', '#885848', '#5c3a38', '#34222a')    # the dugout's boards
EA = ('#d8bc90', '#b0905c', '#846848', '#584438', '#30262a')    # the tunnel
MV = ('#ccc0dc', '#9c90b8', '#706890', '#484464', '#282540')    # the night shift
OL = ('#d0d8a8', '#a0ac80', '#74805c', '#4c5640', '#2a3028')    # his office
MA = ('#c89070', '#a46850', '#784840', '#503038', '#2c1c28')    # his desk
SB = ('#d4dcf4', '#a0acd4', '#707ca8', '#48527c', '#262c4c')    # the vault
NI = ('#c0c8f0', '#7c84c4', '#5a5c9c', '#3a3c70', '#201f3e')    # outside
RO = ('#f0d0d4', '#cc98a8', '#98687c', '#60445c', '#342638')    # where the sky starts
CO = ('#dc9468', '#cc7c50', '#984c38', '#6c3430', '#3c2028')    # copper
SI = ('#e0e6f0', '#b8c2d8', '#8894b4', '#5c6890', '#303854')    # the spoon
PAPER, SHEET = '#efe8bc', ('#d8d4c4', '#b4b0ac')
BLACK = '#0c0a14'


def block(p, x, y, w, h, r, line=None):
    """A box of something: lighter along its top, darker down the right and along the bottom."""
    p.slab(x, y, w, h, r[1], line=line or r[4])
    if w > 5 and h > 5:
        p.box(x + 1, y + 1, w - 2, 1, r[0]); p.box(x + w - 3, y + 2, 2, h - 3, r[2]); p.box(x + 1, y + h - 2, w - 2, 1, r[2])


def board(p, x, y, w, h, r, seed=0):
    """A plank along: grain, a knot, and a nail at each end."""
    q = random.Random(seed * 31 + w); block(p, x, y, w, h, r)
    for _ in range(max(1, w * h // 60)):
        a = x + 3 + q.randrange(max(1, w - 12)); p.box(a, y + 2 + q.randrange(max(1, h - 4)), q.randrange(3, 8), 1, r[2])
    if h > 4: p.dots(r[3], (x + 3, y + h // 2), (x + w - 4, y + h // 2))


# ---------------------------------------------------------------- outside, round the back

def staff_door():
    """The staff's way in. It's been bricked up by somebody very polite."""
    p = Draw(40, 58); block(p, 2, 4, 36, 54, NI); p.box(7, 9, 26, 49, NI[4])
    q = random.Random(3)
    for j in range(8):
        for i in range(-1, 4):
            x = 7 + i * 8 + (j % 2) * 4; a, b = max(7, x), min(33, x + 7)
            if b - a > 1:
                p.box(a, 10 + j * 6, b - a, 5, NI[q.choice((2, 3, 3))]); p.box(a, 10 + j * 6, b - a, 1, NI[2])
    p.slab(11, 20, 18, 12, PAPER, line=NI[4]); p.box(13, 23, 12, 1, NI[3]); p.box(13, 25, 9, 1, NI[3]); p.box(13, 28, 13, 1, CO[2])
    block(p, 0, 0, 40, 6, NI); return p


def hole():
    """Down. With a lip of dirt round it, and the top of a ladder."""
    p = Draw(44, 30); p.oval(0, 8, 44, 21, EA[2], line=EA[4]); p.oval(2, 8, 38, 17, EA[1], line=None); p.oval(6, 11, 31, 14, BLACK, line=EA[3])
    q = random.Random(5)
    for _ in range(16): p.box(q.choice((q.randrange(3, 8), q.randrange(34, 40))), q.randrange(13, 23), 2, 1, EA[q.choice((0, 3))])
    for x in (14, 25): p.box(x - 1, 1, 4, 22, WD[4]); p.box(x, 2, 2, 20, WD[1]); p.box(x, 2, 1, 20, WD[0])
    for y in (5, 11, 17): p.box(16, y - 1, 9, 4, WD[4]); p.box(16, y, 9, 2, WD[1]); p.box(16, y, 9, 1, WD[0])
    return p


def bins():
    p = Draw(46, 32)
    for x, y, full in ((1, 8, True), (24, 8, False)):
        if full:
            # a banana, a fish, and a crown
            p.shape([(x + 4, y + 2), (x + 6, y - 5), (x + 11, y - 6), (x + 15, y - 2), (x + 17, y + 2)], NI[1], line=NI[4]); p.path([(x + 9, y - 5), (x + 12, y)], '#c8ac60'); p.box(x + 5, y - 2, 3, 2, CO[1])
        p.shape([(x + 2, y + 3), (x + 18, y + 3), (x + 16, 31), (x + 4, 31)], NI[1], line=NI[4]); p.fill([(x + 14, y + 4), (x + 18, y + 4), (x + 16, 30), (x + 13, 30)], NI[2])
        for i in (5, 9, 13): p.path([(x + i, y + 6), (x + i, 29)], NI[2])
        p.path([(x + 3, y + 5), (x + 5, 30)], NI[0]); block(p, x, y + 1, 21, 4, NI)
    # its lid's off
    return p


def lamp():
    p = Draw(24, 72); p.box(10, 14, 4, 54, NI[4]); p.box(11, 14, 2, 54, NI[1]); p.box(11, 14, 1, 54, NI[0])
    p.shape([(6, 71), (8, 66), (15, 66), (17, 71)], NI[2], line=NI[4]); p.box(9, 67, 3, 1, NI[0]); block(p, 8, 30, 8, 3, NI)
    p.shape([(5, 14), (3, 5), (20, 5), (18, 14)], '#f0d08c', line=NI[4]); p.fill([(8, 12), (7, 7), (13, 7), (13, 12)], '#fbeab8'); p.box(11, 5, 1, 9, NI[4]); p.shape([(2, 5), (7, 1), (16, 1), (21, 5)], NI[2], line=NI[4]); p.box(7, 2, 8, 1, NI[0])
    return p


def boxed():
    p = Draw(36, 28); p.shape([(3, 8), (32, 8), (32, 26), (3, 26)], EA[1], line=EA[4]); p.box(27, 9, 5, 17, EA[2]); p.box(4, 9, 23, 1, EA[0])
    p.shape([(3, 8), (0, 2), (13, 3), (16, 8)], EA[0], line=EA[4]); p.shape([(19, 8), (22, 4), (35, 1), (32, 8)], EA[2], line=EA[4])
    # an arrow, and it points down
    p.box(11, 12, 3, 6, EA[3]); p.fill([(8, 18), (16, 18), (12, 23)], EA[3]); p.box(18, 14, 6, 1, EA[3]); p.box(18, 17, 5, 1, EA[3]); p.box(18, 20, 6, 1, EA[3]); return p


# ---------------------------------------------------------------- the dugout

def coat():
    """Mr. Silver with nobody in him, on a stand."""
    TAN, HAT = ('#ccaa78', '#b89260', '#90694a', '#5c4032'), ('#66528e', '#54407c', '#3a2c5c', '#221a3c')
    p = Draw(28, 52); p.box(12, 6, 4, 44, WD[4]); p.box(13, 6, 2, 43, WD[1]); p.shape([(5, 51), (10, 47), (17, 47), (22, 51)], WD[2], line=WD[4]); p.box(10, 48, 5, 1, WD[0])
    p.shape([(7, 14), (12, 11), (16, 11), (21, 14), (24, 24), (24, 36), (20, 36), (20, 42), (7, 42), (7, 36), (3, 36), (3, 24)], TAN[1], line=TAN[3])
    p.fill([(17, 13), (21, 14), (24, 24), (24, 36), (20, 36), (20, 42), (16, 42), (17, 26)], TAN[2]); p.path([(8, 14), (4, 24), (4, 34)], TAN[0]); p.path([(8, 22), (8, 36)], TAN[3]); p.path([(20, 22), (20, 36)], TAN[3])
    p.path([(14, 13), (13, 28), (13, 41)], TAN[3]); p.path([(11, 13), (13, 20)], TAN[2]); p.box(16, 27, 4, 1, TAN[3]); p.dots(TAN[3], (11, 25), (11, 31))
    # its hat, on a slope
    p.shape([(7, 8), (9, 1), (18, 2), (19, 9)], HAT[1], line=HAT[3]); p.path([(9, 2), (8, 7)], HAT[0]); p.fill([(15, 2), (18, 2), (19, 9), (16, 9)], HAT[2]); p.path([(8, 7), (18, 8)], CO[1]); p.shape([(3, 9), (4, 8), (24, 10), (23, 11)], HAT[1], line=HAT[3])
    return p


def bunks():
    """Bunk on bunk, further up than there's light. Everybody's made theirs their own way."""
    p = Draw(50, 92); q = random.Random(2); quilts = (('#b87068', '#8c4c50'), ('#8ca078', '#5c7058'), ('#7c90b4', '#54648c'), ('#c8a468', '#94744c'), ('#a07ca4', '#705478'))
    p.box(5, 0, 40, 80, BLACK)
    for n in range(7):
        y = 80 - n * 13
        p.box(5, y - 9, 40, 9, BLACK)
        # somebody's shape in it, a pillow, or nobody
        a, b = quilts[n % 5]; w = (26, 24, 20, 27, 0, 25, 26)[n]
        p.shape([(7, y - 1), (7, y - 4), (14, y - 5), (15, y - 1)], SHEET[0], line=None); p.box(7, y - 2, 8, 1, SHEET[1])
        if w:
            p.shape([(43 - w, y - 1), (44 - w, y - 5), (36, y - 6), (43, y - 4), (43, y - 1)], a, line=None); p.box(44 - w, y - 2, w, 2, b); p.path([(45 - w, y - 5), (36, y - 6)], WD[0] if n == 0 else a)
            for i in range(3): p.box(43 - w + 5 + i * 7, y - 4, 2, 2, b)
        if n in (0, 2, 3):
            # (A copper's head on the pillow, or feet at the wrong end)
            x = 10 if n != 2 else 37; p.oval(x, y - 8, 7, 7, CO[1], line=CO[4]); p.box(x + 2, y - 5, 1, 1, CO[4]); p.box(x + 4, y - 5, 1, 1, CO[4])
        board(p, 3, y - 1, 44, 4, WD, n)
        if n == 4: p.path([(30, y + 2), (33, y + 7), (32, y + 9)], quilts[4][0]); p.path([(31, y + 2), (34, y + 7)], quilts[4][1])
    for x in (1, 44): p.box(x, 0, 5, 92, WD[4]); p.box(x + 1, 0, 3, 91, WD[1]); p.box(x + 1, 0, 1, 91, WD[0]); p.box(x + 3, 0, 1, 91, WD[2])
    # the way up
    for y in range(4, 90, 6): p.box(18, y, 8, 3, WD[4]); p.box(18, y, 8, 1, WD[0])
    for x in (16, 26): p.box(x, 0, 3, 91, WD[4]); p.box(x + 1, 0, 1, 90, WD[1])
    return p


def spoon():
    """The spoon. It was on the table; now the table's in the room and the spoon is a bridge."""
    p = Draw(68, 24)
    p.shape([(24, 11), (60, 7), (66, 9), (66, 16), (60, 18), (24, 15)], SI[1], line=SI[4]); p.path([(25, 11), (60, 8), (65, 9)], SI[0]); p.path([(25, 14), (60, 17), (65, 15)], SI[2]); p.path([(30, 13), (56, 13)], SI[2])
    p.oval(1, 3, 30, 20, SI[2], line=SI[4]); p.oval(3, 4, 27, 17, SI[1], line=None); p.oval(5, 6, 22, 13, SI[2], line=None); p.oval(8, 9, 19, 10, SI[1], line=None)
    p.path([(4, 11), (6, 7), (11, 5), (17, 4)], SI[0]); p.box(12, 11, 4, 2, SI[0])
    # nine years of digging
    for x, y in ((16, 16), (20, 14), (13, 17)): p.box(x, y, 3, 1, EA[2])
    p.dots(SI[3], (3, 18), (5, 20)); return p


def plank():
    p = Draw(58, 18); board(p, 0, 1, 58, 8, WD, 1); board(p, 2, 8, 55, 8, WD, 5)
    for x in (9, 45): p.box(x, 0, 5, 17, WD[4]); p.box(x + 1, 1, 3, 15, WD[2]); p.box(x + 1, 1, 1, 15, WD[0])
    return p


# ---------------------------------------------------------------- the tunnel

def tally():
    """Scratched in the dark, and every fifth one is a face."""
    p = Draw(64, 56); q = random.Random(9)
    # three planks nailed to two posts: it stands on the floor and the marks don't touch it
    for x in (6, 54): p.box(x, 2, 4, 54, EA[4]); p.box(x + 1, 3, 2, 52, EA[3])
    for j in range(3):
        p.slab(0, 1 + j * 13, 64, 12, '#5c4030', line='#2c1e1c'); p.box(1, 2 + j * 13, 62, 1, '#74543c'); p.dots('#2c1e1c', (7, 4 + j * 13), (56, 9 + j * 13))
    for j in range(3):
        for i in range(4):
            x, y = 6 + i * 14, 3 + j * 13; col = EA[2] if (i + j) % 3 else EA[1]
            for k in range(4): p.path([(x + k * 2.4, y + q.randrange(2)), (x + k * 2.4 + q.choice((-1, 0, 0)), y + 7)], col)
            if (i, j) == (3, 2): continue
            # it starts as a line through them, gets eyes, and then it's only eyes
            if j == 0: p.path([(x - 1, y + 6), (x + 9, y + 1)], EA[0])
            else: p.dots(EA[0], (x + 2, y + 2), (x + 6, y + 2)); p.path([(x + 1, y + 5), (x + 4, y + 6 + j % 2), (x + 7, y + 5)], EA[0])
    return p


def up(sea):
    """A way up that came out somewhere else, with a ladder in it and what it's like up there."""
    p = Draw(34, 84); a, b = ('#7ca4bc', '#4c7494') if sea else ('#8cb090', '#5c8468')
    p.shape([(5, 0), (29, 0), (28, 40), (31, 74), (28, 82), (6, 82), (3, 74), (6, 40)], BLACK, line=EA[3])
    # light down it, less and less
    p.fill([(9, 0), (25, 0), (24, 16), (10, 16)], a); p.fill([(10, 16), (24, 16), (23, 30), (11, 30)], b); p.fill([(11, 30), (23, 30), (22, 42), (12, 42)], '#24343c' if sea else '#243430')
    for x in (12, 21): p.box(x, 0, 2, 80, EA[4]); p.box(x, 0, 1, 80, EA[1])
    for y in range(4, 80, 7): p.box(13, y, 9, 2, EA[1]); p.box(13, y + 1, 9, 1, EA[3])
    if sea:
        # it's been crossed out
        for y in (20, 34, 48): p.box(15, y, 1, 3, '#a8d0e0')
        p.path([(2, 46), (32, 66)], CO[1]); p.path([(3, 46), (33, 66)], CO[2]); p.path([(32, 46), (2, 66)], CO[1]); p.path([(33, 46), (3, 66)], CO[2])
    else:
        p.slab(8, 58, 18, 8, PAPER, line=EA[4]); p.box(11, 61, 9, 1, EA[2]); p.box(11, 63, 6, 1, EA[2])
    return p


def props():
    """Holding up a roof there isn't. One of them's a ladder and one's a table leg."""
    p = Draw(48, 84)
    for x, w in ((4, 6), (37, 6)): p.box(x, 6, w, 78, EA[4]); p.box(x + 1, 6, w - 2, 77, EA[1]); p.box(x + 1, 6, 1, 77, EA[0]); p.box(x + w - 2, 6, 1, 77, EA[2])
    board(p, 0, 2, 48, 7, EA, 2); p.shape([(10, 26), (21, 9), (24, 9), (10, 31)], EA[2], line=EA[4]); p.shape([(36, 26), (26, 9), (29, 9), (36, 21)], EA[2], line=EA[4])
    p.box(3, 40, 8, 2, SHEET[0]); p.box(3, 43, 8, 1, SHEET[1])
    # a lantern off the middle
    p.path([(24, 9), (24, 17)], EA[4]); p.slab(20, 17, 9, 11, '#d8a850', line=EA[4]); p.box(22, 20, 4, 5, '#f4dc9c'); p.box(20, 17, 9, 2, EA[3]); p.box(20, 27, 9, 1, EA[3])
    return p


def cart():
    p = Draw(46, 38); q = Draw(46, 38)
    blocks(q, [(1, 0), (2, 0), (3, 1), (0, 1), (1, 1), (2, 1)], DIRT, 6); p.p.im.alpha_composite(q.p.im, (4, 2))
    p.shape([(2, 14), (43, 14), (38, 30), (8, 30)], EA[1], line=EA[4]); p.fill([(34, 15), (42, 15), (38, 29), (32, 29)], EA[2]); p.box(3, 14, 40, 2, EA[0]); p.path([(5, 20), (40, 20)], EA[2]); p.path([(7, 25), (39, 25)], EA[2])
    for x in (9, 27): p.oval(x, 26, 11, 11, EA[3], line=EA[4]); p.oval(x + 2, 28, 6, 6, EA[2], line=None); p.box(x + 4, 30, 3, 3, EA[4]); p.dots(EA[0], (x + 3, 29))
    p.slab(16, 19, 14, 8, PAPER, line=EA[4]); p.box(18, 21, 9, 1, EA[2]); p.box(18, 23, 6, 1, EA[2]); return p


def sign():
    p = Draw(30, 36); p.box(13, 12, 5, 23, EA[4]); p.box(14, 12, 3, 22, EA[1]); p.box(14, 12, 1, 22, EA[0]); p.oval(9, 31, 13, 5, EA[2], line=EA[4])
    p.shape([(5, 2), (23, 2), (28, 6), (23, 10), (5, 10)], EA[1], line=EA[4]); p.box(5, 3, 18, 1, EA[0]); p.box(8, 6, 12, 1, EA[4])
    p.shape([(8, 13), (26, 14), (25, 21), (8, 20), (3, 16)], EA[2], line=EA[4]); p.path([(8, 14), (25, 15)], EA[1]); p.box(10, 17, 13, 1, EA[4]); return p


def spoons():
    """Here lie the handles."""
    p = Draw(28, 22)
    for n, (x, h) in enumerate(((3, 13), (11, 16), (19, 11))):
        p.oval(x - 3, 16, 11, 5, EA[2], line=EA[4]); p.box(x - 2, 17, 7, 1, EA[1])
        p.box(x + 1, 18 - h, 3, h, SI[4]); p.box(x + 2, 18 - h, 1, h - 1, SI[1]); p.box(x - 1, 21 - h, 7, 3, SI[4]); p.box(x, 22 - h, 5, 1, SI[1])
    return p


# ---------------------------------------------------------------- the night shift

def night(k):
    """Deposit boxes, put to bed. They're all different, and one's got a light on."""
    p = Draw(64, 64); block(p, 1, 2, 62, 62, MV); p.box(4, 5, 56, 57, MV[4]); q = random.Random(20 + k)
    y, rows = 6, (((3, 1, 2), 13), ((2, 2, 1, 1), 11), ((1, 3, 2), 16), ((2, 1, 1, 2), 11)); order = [rows[(i + k) % 4] for i in range(4)]
    n = 0
    for parts, h in order:
        x = 5; unit = 54 / sum(parts)
        for s in parts:
            w = round(s * unit) - 1; soft = (MV[1], MV[2], MV[1])[q.randrange(3)]
            block(p, x, y, w, h, MV); p.box(x + 2, y + 3, w - 5, h - 5, soft)
            cx = x + w // 2
            if (n + k) % 3 == 0:
                # eyes shut
                p.box(cx - 4, y + h // 2, 3, 1, MV[4]); p.box(cx + 1, y + h // 2, 3, 1, MV[4])
            else: p.box(cx - 1, y + h // 2 - 1, 2, 3, MV[4])
            x += w + 1; n += 1
        y += h + 1
    if k == 0:
        # tucked in
        p.shape([(4, 38), (30, 34), (60, 37), (61, 62), (3, 62)], '#8088ac', line=MV[4]); p.fill([(50, 38), (60, 39), (60, 61), (50, 61)], '#5c648c'); p.shape([(4, 38), (30, 34), (60, 37), (60, 42), (30, 39), (4, 43)], SHEET[0], line=None); p.path([(4, 43), (30, 39), (60, 42)], SHEET[1])
        for i in range(5):
            for j in range(2): p.box(9 + i * 10 + j * 4, 47 + j * 8, 3, 3, '#a8b0cc')
    elif k == 1:
        # a drawer that's breathing, with its tongue out
        p.slab(20, 29, 26, 13, MV[0], line=MV[4]); p.box(21, 38, 24, 3, MV[1]); p.box(26, 33, 4, 1, MV[4]); p.box(35, 33, 4, 1, MV[4]); p.oval(30, 36, 6, 5, BLACK, line=None)
        for x, y, s in ((47, 22, 4), (52, 14, 5), (57, 5, 5)): p.box(x, y, s, 1, SHEET[0]); p.path([(x + s - 1, y + 1), (x, y + s - 2)], SHEET[0]); p.box(x, y + s - 1, s, 1, SHEET[0])
    else:
        p.slab(23, 28, 18, 17, '#d8b070', line=MV[4]); p.box(26, 31, 12, 11, '#f0d898'); p.shape([(29, 41), (30, 34), (34, 34), (35, 41)], '#fbf0c8', line=None); p.box(23, 43, 18, 2, '#a07c50')
    return p


def stool():
    p = Draw(34, 34)
    p.slab(4, 16, 24, 5, MA[1], line=MA[4]); p.box(5, 17, 22, 1, MA[0]); p.box(5, 19, 22, 1, MA[2])
    for a, b in (((8, 21), (5, 33)), ((23, 21), (26, 33))): p.path([(a[0] - 1, a[1]), (b[0] - 1, b[1])], MA[4]); p.path([a, b], MA[1]); p.path([(a[0] + 1, a[1]), (b[0] + 1, b[1])], MA[2]); p.path([(a[0] + 2, a[1]), (b[0] + 2, b[1])], MA[4])
    p.box(9, 27, 15, 1, MA[2])
    # a flask with its cup on, and a book with a coin for a bookmark
    p.slab(6, 3, 8, 14, '#6c8c94', line=MV[4]); p.box(7, 4, 2, 12, '#94b4b8'); p.box(12, 5, 1, 11, '#4c6870'); p.slab(5, 2, 10, 5, CO[1], line=MV[4]); p.box(6, 3, 8, 1, CO[0])
    p.shape([(16, 15), (17, 11), (27, 11), (28, 15)], '#a85c64', line=MV[4]); p.box(17, 13, 10, 1, PAPER); p.oval(23, 8, 5, 5, '#d4ae5c', line=MV[4]); return p


def blanket():
    """On the floor, so that nobody clinks."""
    p = Draw(70, 26); a, b, c = '#8c94b8', '#6c74a0', '#a8b0cc'
    p.shape([(3, 9), (16, 4), (40, 6), (66, 3), (68, 15), (60, 23), (34, 21), (8, 24), (1, 18)], a, line=MV[4], bend=False); p.path([(4, 9), (16, 5), (40, 7), (65, 4)], c); p.path([(8, 23), (34, 20), (60, 22), (67, 15)], b)
    for i, (x, y) in enumerate(((10, 12), (24, 9), (38, 12), (52, 9), (18, 18), (32, 16), (46, 17), (59, 15))): p.box(x, y, 4, 3, b if i % 2 else c)
    return p


def grille():
    """Shut, for the night. It's her idea of quiet."""
    p = Draw(18, 52)
    for x in (2, 7, 12): p.box(x - 1, 4, 4, 46, MV[4]); p.box(x, 4, 2, 45, MV[1]); p.box(x, 4, 1, 45, MV[0])
    for y in (3, 24, 46): block(p, 0, y, 17, 5, MV)
    p.slab(4, 22, 9, 10, '#d4ae5c', line=MV[4]); p.box(7, 25, 2, 4, MV[4]); return p


# ---------------------------------------------------------------- his office

def seven():
    """Number 7, forty across, lying on his back and very pleased."""
    p = Draw(44, 24); p.oval(1, 5, 42, 18, CO[2], line=CO[4]); p.oval(1, 1, 42, 18, CO[1], line=CO[4]); p.oval(4, 3, 35, 14, CO[0], line=None); p.oval(6, 4, 33, 12, CO[1], line=None)
    for x in range(5, 40, 4): p.box(x, 18 + (2 if 12 < x < 31 else 0), 1, 2, CO[3])
    p.box(14, 7, 2, 3, CO[4]); p.box(25, 7, 2, 3, CO[4]); p.path([(16, 12), (19, 13), (22, 13), (25, 12)], CO[4]); return p


def removed():
    p = Draw(28, 34)
    for a, b in (((8, 13), (4, 33)), ((19, 13), (23, 33))): p.path([(a[0] - 1, a[1]), (b[0] - 1, b[1])], MA[4]); p.path([a, b], MA[1]); p.path([(a[0] + 1, a[1]), (b[0] + 1, b[1])], MA[2])
    block(p, 1, 3, 26, 18, ('#f0d090', '#d8b068', '#a88048', '#6c5038', OL[4])); p.shape([(13, 5), (19, 14), (8, 14)], OL[4], line=None); p.box(13, 8, 2, 3, '#f0d090'); p.box(13, 12, 2, 1, '#f0d090'); p.box(6, 16, 16, 1, OL[4]); return p


def portrait():
    """Himself, painted full, on a cord that goes up into the dark."""
    b = Draw(34, 70)
    for k in range(29):
        c = tuple(int(v * min(1, .25 + k / 24)) for v in (152, 104, 58));
        x = max(0, k - 14) // 2
        b.dots('#%02x%02x%02x' % c, (16 - x, k), (17 + x, k))
    f = portrait_frame(); b.p.im.alpha_composite(f.p.im, (0, 28)); return b


def portrait_frame():
    p = Draw(34, 42); GO, W = ('#e0bc6c', '#cc9c48', '#98683a', '#583820', '#34222a'), ('#bc8458', '#a46c46', '#7c4c38')
    p.slab(0, 0, 34, 42, GO[1], line=GO[4]); p.box(1, 1, 32, 1, GO[0]); p.box(1, 1, 1, 39, GO[0]); p.box(31, 2, 2, 39, GO[2]); p.box(1, 39, 32, 2, GO[2]); p.slab(4, 4, 26, 34, '#4c6458', line=GO[4]); p.fill([(5, 5), (28, 5), (5, 22)], '#5c7868')
    # coins up to here
    p.slab(7, 6, 21, 8, W[2], line=GO[4]); p.box(8, 7, 19, 2, W[1]); p.box(8, 11, 19, 2, GO[2])
    for j, (a, b) in enumerate(((9, 26), (11, 24), (14, 21))):
        for x in range(a, b, 3): p.box(x, 14 - j * 2, 3, 2, GO[1]); p.box(x, 14 - j * 2, 2, 1, '#f0dca0')
    p.slab(7, 15, 21, 13, W[1], line=GO[4]); p.box(8, 16, 19, 1, W[0]); p.box(24, 17, 3, 10, W[2]); p.box(8, 18, 19, 2, GO[1]); p.box(10, 21, 3, 3, '#f0dc94'); p.box(16, 21, 3, 3, '#f0dc94'); p.dots(K, (11, 22), (17, 22)); p.path([(8, 26), (13, 25), (17, 26), (22, 25), (26, 24)], GO[0])
    p.shape([(5, 37), (7, 30), (13, 28), (22, 28), (27, 30), (29, 37)], '#74509a', line=GO[4]); p.box(14, 29, 6, 8, SHEET[0]); return p


def desk():
    """IN, OUT and LATER. LATER's the one that goes up."""
    p = Draw(48, 92); q = random.Random(6)
    # LATER
    y = 60
    while y > 1:
        h = q.choice((2, 3, 3, 4)); x = 28 + round(2 * math.sin(y / 9)) + q.randrange(2); w = q.choice((13, 14, 15)); col = q.choice((PAPER, PAPER, '#d8ccb0', '#c8d0a8', '#dcb8a0'))
        p.box(x, y - h, w, h, OL[4]); p.box(x, y - h, w - 1, h - 1, col); p.box(x + w - 4, y - h, 3, h - 1, '#b0a888'); y -= h
    # IN has a letter in it. OUT has a spider
    for x in (3, 15): p.slab(x, 55, 11, 5, OL[2], line=OL[4]); p.box(x + 1, 56, 9, 1, OL[0])
    p.box(5, 53, 7, 2, PAPER); p.path([(16, 54), (20, 50), (25, 54)], OL[1]); p.dots(K, (20, 53), (21, 53), (19, 52), (22, 52))
    block(p, 0, 59, 48, 6, MA); p.box(2, 65, 44, 26, MA[4]); p.box(3, 65, 42, 25, MA[1])
    for x in (3, 31): block(p, x, 65, 14, 12, MA); block(p, x, 77, 14, 13, MA); p.box(x + 5, 70, 4, 1, '#d4ae5c'); p.box(x + 5, 83, 4, 1, '#d4ae5c')
    p.box(17, 65, 14, 25, BLACK); p.path([(17, 66), (30, 66)], MA[3]); return p


def round_door(open_):
    """A vault with a door on it as thick as they are."""
    p = Draw(64, 74); r = SB; block(p, 1, 2, 62, 72, r)
    for x, y in ((5, 6), (57, 6), (5, 66), (57, 66), (5, 36), (57, 36)): p.box(x, y, 3, 3, r[3]); p.dots(r[0], (x, y))
    p.oval(8, 9, 48, 60, r[2], line=r[4]); p.box(17, 40, 30, 34, r[4]); p.oval(12, 13, 40, 52, BLACK, line=r[3]); p.box(18, 40, 28, 34, BLACK)
    if open_:
        # it's swung out to the left, edge on
        p.shape([(4, 16), (12, 10), (17, 14), (17, 66), (12, 72), (4, 66)], r[1], line=r[4]); p.fill([(12, 11), (17, 14), (17, 66), (12, 71)], r[3]); p.path([(5, 17), (5, 64)], r[0])
        for y in (22, 40, 58): p.box(15, y, 5, 4, '#d4ae5c'); p.box(15, y + 3, 5, 1, '#8c6c48')
        p.fill([(20, 70), (44, 70), (46, 74), (18, 74)], r[2]); return p
    p.oval(11, 12, 42, 54, r[1], line=r[4]); p.oval(13, 14, 36, 48, r[0], line=None); p.oval(15, 16, 36, 48, r[1], line=None); p.oval(19, 21, 27, 36, r[2], line=r[3]); p.oval(21, 23, 22, 31, r[1], line=None)
    p.box(18, 62, 28, 12, r[3]); p.box(18, 64, 28, 1, r[2])
    # the wheel, and nothing's ever turned it
    for a in range(0, 360, 60):
        x, y = 32 + 9 * math.cos(math.radians(a)), 38 + 9 * math.sin(math.radians(a)); p.path([(32, 38), (x, y)], r[4]); p.box(x - 1, y - 1, 3, 3, '#d4ae5c')
    p.oval(28, 34, 9, 9, '#d4ae5c', line=r[4]); p.box(30, 36, 3, 2, '#f0dca0'); p.path([(11, 40), (7, 46)], SHEET[1]); return p


# ---------------------------------------------------------------- the vault, and nothing in it

def shelf():
    """For the fortune. There's dust, and marks in the dust."""
    p = Draw(74, 58); block(p, 0, 2, 74, 56, SB); p.box(3, 5, 68, 51, SB[4])
    for j, y in enumerate((20, 37, 54)):
        p.box(4, y - 14, 66, 14, '#1c2036' if j != 1 else '#20253e'); block(p, 1, y, 72, 4, SB); p.box(4, y, 66, 1, SHEET[1])
        # (where things aren't)
        for x, w in (((10, 14), (40, 20)), ((6, 30), (48, 9)), ((18, 8), (32, 8), (46, 8)))[j]: p.box(x, y, w, 1, SB[3])
    # a web with somebody in, and a price tag for all of it
    p.path([(4, 6), (14, 6)], SB[2]); p.path([(4, 14), (14, 6)], SB[2]); p.path([(4, 10), (9, 6)], SB[2]); p.box(12, 11, 2, 2, SB[1]); p.path([(12, 7), (12, 10)], SB[2])
    p.box(35, 28, 1, 3, SB[1]); p.slab(30, 30, 13, 7, PAPER, line=SB[4]); digit(p, 35, 31, 0, SB[4]); return p


def throne():
    p = Draw(30, 42); GO = ('#e0bc6c', '#cc9c48', '#98683a', '#583820', SB[4])
    p.shape([(5, 27), (5, 6), (9, 3), (14, 1), (19, 3), (24, 6), (24, 27)], GO[1], line=GO[4]); p.path([(6, 26), (6, 6), (14, 2)], GO[0]); p.fill([(22, 6), (24, 7), (24, 26), (22, 26)], GO[2]); p.slab(8, 7, 14, 18, '#a85c64', line=GO[3]); p.box(9, 8, 3, 15, '#c07c7c'); p.box(18, 9, 3, 15, '#7c4050')
    for x, y in ((12, 12), (17, 16), (12, 20)): p.dots(GO[0], (x, y))
    # the seat's worn right through
    p.shape([(3, 31), (6, 25), (23, 25), (26, 31)], '#a85c64', line=GO[4]); p.oval(9, 26, 11, 4, BLACK, line='#7c4050'); block(p, 2, 30, 26, 5, GO)
    for x in (4, 22): p.box(x - 1, 34, 6, 8, GO[4]); p.box(x, 34, 4, 7, GO[1]); p.box(x + 3, 34, 1, 7, GO[2])
    for x in (0, 23): block(p, x, 19, 7, 5, GO); p.box(x + 2, 24, 3, 7, GO[2])
    return p


def back(open_):
    """The way out, that nobody's ever used."""
    p = Draw(48, 70); block(p, 0, 2, 48, 68, SB); p.box(9, 10, 30, 60, SB[4])
    if open_:
        # it isn't dark out there
        p.box(10, 11, 28, 59, '#3a2c54'); p.fill([(10, 34), (37, 26), (37, 69), (10, 69)], '#60446c'); p.fill([(10, 48), (37, 40), (37, 69), (10, 69)], '#98687c'); p.fill([(10, 60), (37, 54), (37, 69), (10, 69)], '#cc98a8'); p.dots('#f0d0d4', (15, 16), (28, 20), (22, 28), (33, 14)); return p
    block(p, 9, 10, 30, 60, SB); block(p, 13, 15, 22, 20, SB); block(p, 13, 39, 22, 26, SB); p.slab(13, 4, 22, 7, PAPER, line=SB[4]); p.box(16, 7, 15, 1, SB[3])
    p.box(9, 36, 30, 3, SB[4]); p.box(10, 36, 28, 2, '#d4ae5c'); p.box(10, 37, 28, 1, '#ac8044'); return p


# ---------------------------------------------------------------- where the sky starts

def bench():
    p = Draw(42, 26)
    for x in (5, 32): p.box(x - 1, 14, 6, 12, RO[4]); p.box(x, 14, 4, 11, RO[2]); p.box(x, 14, 1, 11, RO[1])
    for y in (1, 7): board(p, 1, y, 40, 6, RO, y)
    block(p, 0, 13, 42, 6, RO); p.slab(14, 3, 13, 7, '#d4ae5c', line=RO[4]); p.box(16, 5, 9, 1, '#8c6c48'); p.box(16, 7, 6, 1, '#8c6c48'); return p


def spoil():
    """Nine years of dirt with a flag on it."""
    p = Draw(48, 48); q = Draw(48, 48); blocks(q, [(2, 0), (1, 1), (2, 1), (3, 1), (0, 2), (1, 2), (2, 2), (3, 2), (4, 2)], ('#c8948c', '#a87078', '#845464', '#5c3c50', RO[4]), 12); p.p.im.alpha_composite(q.p.im, (1, 20))
    p.box(23, 3, 3, 20, SI[4]); p.box(24, 3, 1, 19, SI[1]); p.oval(21, 0, 8, 9, SI[1], line=SI[4]); p.box(23, 2, 3, 3, SI[0]); p.shape([(26, 9), (39, 11), (34, 14), (39, 18), (26, 17)], CO[1], line=RO[4]); p.path([(27, 10), (37, 12)], CO[0]); return p


PIECES = dict(
    StaffDoor=staff_door, Hole=hole, Bins=bins, Lamp=lamp, Boxed=boxed, Coat=coat, Bunks=bunks, Spoon=spoon, Plank=plank,
    Tally=tally, Up0=lambda: up(False), Up1=lambda: up(True), Props=props, Cart=cart, Sign=sign, Spoons=spoons,
    **{f'Night{k}': (lambda k=k: night(k)) for k in range(3)}, Stool=stool, Blanket=blanket, Grille=grille,
    Seven=seven, Removed=removed, Portrait=portrait, Desk=desk, VaultShut=lambda: round_door(False), VaultOpen=lambda: round_door(True),
    Shelf=shelf, Throne=throne, BackShut=lambda: back(False), BackOpen=lambda: back(True), Bench=bench, Spoil=spoil,
    FarAlley=lambda: far('Alley'), FarDugout=lambda: far('Dugout'), FarTunnel=lambda: far('Tunnel', 500), FarShift=lambda: far('Shift', 380), FarOffice=lambda: far('Office', 480),
    FarEmptied=lambda: far('Emptied', 470), FarDawn=lambda: far('Dawn'))
# What's in a model, five times smaller
MODEL = 'Spoon Seven Coat Bunks Removed Portrait Desk VaultShut Shelf Throne BackShut'.split()


def mini(p, z=5):
    """The colour there's most of, in every five by five: the line only where there's nothing else."""
    w, h = -(-p.w // z), -(-p.h // z); out = Draw(w + 2, h + 1); off = p.h - h * z
    for y in range(h):
        for x in range(w):
            at = [p.p.im.getpixel((a, b)) for b in range(max(0, off + y * z), off + y * z + z) for a in range(x * z, min(p.w, x * z + z))]
            some = [q for q in at if q[3]]
            if len(some) * 2 >= len(at):
                bright = [q for q in some if sum(q[:3]) > 190] or some
                out.p.im.putpixel((x + 1, y + 1), Counter(bright).most_common(1)[0][0])
    return out


def rest(f):
    """The other ninety-five: as many as fit, three deep, and none of them can see."""
    p = Draw(58, 40); q = random.Random(95)
    for j in range(4):
        for i in range(4):
            up = (i * 3 + j + f) % 3 == 0
            x, y = 2 + i * 12 + (0 if j % 2 else 6), 1 + j * 8 - (1 if up and j else 0); tall = penny(2 if q.random() < .3 else 0)
            if (i, j) == (1, 3):
                # (one's asleep)
                tall.box(4, 6, 2, 4, CO[1]); tall.box(8, 6, 2, 4, CO[1]); tall.box(3, 9, 3, 1, K); tall.box(8, 9, 3, 1, K)
            elif (i, j) == (2, 2):
                # and one's facing the wrong way
                tall.box(4, 6, 6, 8, CO[1]); tall.path([(5, 7), (8, 7)], CO[2]); tall.path([(5, 11), (8, 11)], CO[2])
            for a in range(tall.w):
                for b in range(tall.h):
                    c = tall.p.im.getpixel((a, b))
                    if c[3] and 0 <= x + a - 2 < 58 and 0 <= y + b - 3 < 40: p.p.im.putpixel((x + a - 2, y + b - 3), tuple(int(v * (.62 + .126 * j)) for v in c[:3]) + (255,))
    return p


def penny(f):
    """One of the ninety-nine, out by itself: on tiptoe, or running."""
    p = Draw(18, 20); step = f % 2; run = f >= 2; y = 0 if step == 0 else 1
    for x, h in ((5, 3 - step), (10, 2 + step)): p.box(x, 20 - h - (1 if run and (x == 5) == (step == 0) else 0), 3, h, CO[4])
    p.oval(4, 2 + y, 12, 14, CO[2], line=CO[4]); p.oval(2, 2 + y, 12, 14, CO[1], line=CO[4]); p.path([(4, 6 + y), (5, 4 + y), (7, 3 + y)], CO[0]); p.path([(3, 8 + y), (3, 11 + y)], CO[0])
    p.box(4, 6 + y, 2, 4, K); p.box(8, 6 + y, 2, 4, K); p.dots('#f4ece0', (4, 7 + y), (8, 7 + y))
    if run: p.box(4, 12 + y, 5, 2, K); p.box(5, 13 + y, 3, 1, CO[0])
    else: p.box(5, 12 + y, 2, 1, K)
    return p


if __name__ == '__main__':
    for name, draw in PIECES.items():
        big(draw().p.im).save(f'{OUT}/{name}.png')
    for name in MODEL:
        big(mini(PIECES[name]()).p.im).save(f'{OUT}/Mini{name}.png')
    sheet([rest(i) for i in range(4)]).save(f'{PEOPLE}/Queue.png')
    sheet([penny(i) for i in range(4)]).save(f'{PEOPLE}/Penny.png')
