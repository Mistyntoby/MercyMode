"""
Cold Storage's furniture in the player's own pixels (1.5 map pixels each). Blue, with red for what's knitted and a little lamp
light; paper and string round whatever came from upstairs. Few, simple things: what can't be told apart this small isn't there.
  python3 tools/art/cold_pieces.py            saves the pictures
  python3 tools/art/cold_pieces.py out.png    a page of them to look at
"""
import math, os, sys
from darkart import *
from look_test import Draw

W, L, M, D, X, K = '#e6f1ff', '#adc6ee', '#7793ca', '#4a5f9b', '#2b3663', '#10152a'
R, RD, G, GD = '#d8567a', '#8c3659', '#f0c48c', '#98704f'
I, ID = '#9adcf2', '#5a9fd0'
WO, WD = '#a97d72', '#6b4a55'


def mitten(p, x, y, col=R, dark=RD):
    p.box(x, y + 1, 4, 4, col); p.box(x + 1, y, 2, 1, col); p.box(x - 1, y + 2, 1, 2, col); p.box(x, y + 4, 4, 1, W)


def tophat(p, x, y):
    p.box(x + 1, y, 5, 4, D); p.box(x + 1, y + 3, 5, 1, R); p.box(x, y + 4, 7, 1, X)


def carrot(p, x, y):
    p.box(x, y, 2, 1, '#6f9a86'); p.box(x, y + 1, 2, 3, G); p.box(x, y + 4, 1, 1, GD)


def tag(p, x, y):
    p.box(x, y, 6, 4, G); p.box(x + 1, y + 1, 4, 1, GD); p.box(x + 1, y + 2, 2, 1, GD)


def rack(n):
    """Four posts and three shelves, with one kind of thing on each."""
    p = Draw(40, 46, 1)
    p.box(4, 4, 32, 39, K)
    for x in (2, 35):
        p.slab(x, 1, 4, 44, M); p.box(x + 1, 2, 1, 42, L)
    for i, y in enumerate((15, 28, 41)):
        p.slab(3, y, 34, 4, L); p.box(4, y + 2, 32, 1, M)
        kind = (n + i) % 4
        if kind == 0:
            for x, a in ((8, 0), (14, 1), (21, 0), (28, 1)):
                mitten(p, x, y - 5 - a + 0, (R, L)[a], (RD, D)[a])
        elif kind == 1:
            for x in (7, 16, 26):
                p.slab(x, y - 8, 8, 9, X, line=D, top=L); carrot(p, x + 2, y - 5); carrot(p, x + 5, y - 6)
        elif kind == 2:
            for x in (7, 17, 27):
                tophat(p, x, y - 5)
        else:
            p.shape([(7, y - 1), (7, y - 6), (10, y - 8), (14, y - 6), (15, y - 1)], M); p.box(9, y - 7, 4, 1, L); p.shape([(18, y - 1), (18, y - 5), (22, y - 7), (25, y - 5), (26, y - 1)], M); p.box(20, y - 6, 4, 1, L); p.slab(28, y - 6, 7, 7, W); p.box(29, y - 3, 5, 1, L)
    return p


def bay(n):
    """Posts, a rail and one low shelf: room for something from upstairs."""
    p = Draw(40, 46, 1); p.box(4, 5, 32, 38, K); p.box(5, 41, 30, 2, X); p.slab(3, 2, 34, 4, M)
    for x in (2, 35):
        p.slab(x, 1, 4, 44, M); p.box(x + 1, 2, 1, 42, L)
    p.slab(3, 41, 34, 4, L); p.box(4, 43, 32, 1, M)
    return p


def menu():
    p = Draw(30, 26, 1); p.box(6, 0, 1, 6, D); p.box(23, 0, 1, 6, D); p.slab(1, 5, 28, 20, WO); p.box(3, 7, 24, 16, X)
    p.box(5, 9, 8, 1, W); p.box(5, 11, 5, 1, L); p.box(5, 15, 10, 1, L); p.box(5, 18, 7, 1, L); p.box(4, 16, 13, 1, R); p.slab(19, 9, 6, 6, I); return p


def paper(p, pts, strings, bend=False):
    """Pale paper, the right side in the shade, tied."""
    q = Draw(p.w, p.h, 1); q.shape(pts, L, bend=bend)
    px = q.p.im.load(); light, dark, lit = c(L), c(M), c(W)
    for y in range(q.h):
        row = [x for x in range(q.w) if px[x, y] == light]
        for x in row:
            if x > row[0] + (row[-1] - row[0]) * .7 + (y % 5) * .4:
                px[x, y] = dark
            elif x < row[0] + 2 and y % 7 < 4:
                px[x, y] = lit
    for a, b in strings:
        n = max(abs(a[0] - b[0]), abs(a[1] - b[1]))
        for i in range(n + 1):
            x, y = round(a[0] + (b[0] - a[0]) * i / n), round(a[1] + (b[1] - a[1]) * i / n)
            if 0 <= x < q.w and 0 <= y < q.h and px[x, y] in (light, dark, lit):
                px[x, y] = c(R)
    p.p.im.alpha_composite(q.p.im)


def leg(p, x, y, h):
    p.slab(x, y, 4, h, WO)


def wrap_seat():
    p = Draw(22, 32, 1); leg(p, 2, 23, 9); leg(p, 16, 23, 9)
    paper(p, [(5, 2), (16, 1), (18, 6), (17, 15), (19, 18), (18, 26), (3, 26), (2, 18), (4, 15), (3, 6)], [((11, 0), (11, 31)), ((1, 19), (20, 18))]); tag(p, 13, 9); p.box(3, 17, 14, 1, D); return p


def wrap_table():
    p = Draw(34, 24, 1); leg(p, 4, 14, 10); leg(p, 26, 14, 10)
    paper(p, [(2, 6), (5, 3), (28, 2), (32, 6), (31, 12), (27, 15), (22, 13), (15, 16), (8, 14), (3, 15)], [((10, 0), (9, 20)), ((24, 0), (24, 20))]); tag(p, 14, 8); return p


def wrap_bed():
    p = Draw(36, 28, 1); p.slab(1, 5, 5, 23, WO); p.slab(30, 13, 5, 15, WO); p.box(2, 6, 1, 20, '#c9a08f')
    paper(p, [(6, 12), (9, 8), (14, 8), (17, 11), (29, 12), (30, 16), (30, 23), (22, 25), (14, 23), (6, 25)], [((6, 18), (31, 16)), ((22, 8), (22, 26))]); p.fill([(8, 10), (13, 9), (15, 12), (9, 13)], W); tag(p, 23, 18); return p


def wrap_clock():
    p = Draw(20, 42, 1); p.slab(3, 36, 14, 6, WO)
    paper(p, [(6, 4), (9, 1), (11, 1), (15, 5), (16, 14), (14, 17), (15, 38), (4, 38), (5, 17), (3, 14)], [((3, 20), (17, 18)), ((4, 31), (16, 32))])
    p.shape([(7, 6), (11, 6), (13, 9), (11, 12), (7, 12), (6, 9)], W, line=GD); p.dots(K, (9, 8), (9, 9), (10, 9)); tag(p, 7, 23); return p


def wrap_chest():
    p = Draw(30, 24, 1); p.slab(3, 18, 5, 6, WO); p.slab(22, 18, 5, 6, WO)
    paper(p, [(2, 12), (4, 6), (9, 3), (20, 3), (26, 6), (28, 12), (27, 21), (3, 21)], [((14, 0), (15, 23)), ((1, 13), (29, 12))]); tag(p, 18, 15); p.box(4, 11, 8, 1, M); return p


def wrap_books():
    p = Draw(28, 38, 1); p.slab(3, 33, 22, 5, WO)
    for x, col in ((7, R), (10, D), (13, W), (17, RD)):
        p.slab(x, 2, 4, 8, col)
    paper(p, [(3, 9), (9, 7), (18, 8), (24, 7), (25, 18), (24, 34), (3, 34), (4, 20)], [((14, 4), (14, 36)), ((2, 20), (26, 19))]); tag(p, 6, 25); return p


def wrap_lamp():
    p = Draw(18, 34, 1); p.slab(4, 30, 10, 4, WO); p.box(8, 16, 2, 15, WO); p.box(9, 17, 1, 13, WD)
    paper(p, [(5, 3), (9, 1), (12, 3), (16, 14), (12, 17), (9, 15), (5, 17), (1, 14)], [((1, 9), (17, 8))]); p.box(8, 16, 2, 2, R); tag(p, 10, 19); return p


def wrap_other():
    p = Draw(28, 30, 1)
    paper(p, [(4, 10), (8, 5), (12, 6), (15, 2), (19, 5), (24, 9), (25, 20), (23, 28), (4, 28), (2, 19)], [((14, 0), (13, 30)), ((1, 17), (27, 15))]); tag(p, 16, 20); p.path([(6, 11), (9, 14)], M); return p


def conveyor():
    """It goes from nowhere to nowhere, with a box on it."""
    p = Draw(54, 24, 1)
    for x in (6, 24, 42):
        p.slab(x, 15, 5, 9, D)
    p.slab(0, 10, 54, 7, M); p.box(2, 11, 50, 1, L)
    for x in range(3, 52, 6):
        p.box(x, 13, 3, 2, X)
    p.slab(12, 1, 14, 10, L); p.box(18, 2, 2, 8, R); p.box(13, 3, 3, 1, W); p.slab(33, 4, 10, 7, W); p.box(34, 7, 8, 1, L); return p


def pallet():
    p = Draw(32, 26, 1); p.slab(1, 21, 30, 4, WO); p.box(4, 23, 4, 2, K); p.box(23, 23, 4, 2, K)
    for x, y in ((2, 11), (18, 11), (10, 1)):
        p.slab(x, y, 12, 11, I); p.box(x + 1, y + 7, 10, 3, ID); p.box(x + 2, y + 2, 3, 1, W); p.dots(W, (x + 2, y + 3))
    return p


def thermometer():
    """A tall one, on a foot. Nobody's allowed past the line."""
    p = Draw(18, 44, 1); p.slab(3, 39, 12, 5, D)
    p.shape([(5, 38), (3, 34), (6, 30), (6, 3), (8, 1), (11, 1), (12, 3), (12, 30), (15, 34), (12, 38)], W); p.box(10, 4, 2, 26, L)
    p.box(8, 14, 2, 18, R); p.shape([(7, 32), (11, 32), (12, 35), (10, 37), (7, 36)], R, line=RD); p.dots(W, (8, 33))
    for y in (6, 10, 14, 18, 22, 26):
        p.box(6, y, 2 if y % 8 else 1, 1, D)
    return p


B, BD, BL = '#3f56a8', '#26316f', '#6f8bdc'     # painted steel, stronger than the rest


def door():
    """The delivery door. There's nothing round it, and nothing behind it but light."""
    p = Draw(44, 50, 1)
    p.slab(1, 8, 42, 42, B); p.box(2, 9, 2, 40, BL); p.box(37, 9, 5, 40, BD); p.box(6, 14, 31, 35, K)
    p.fill([(7, 14), (35, 14), (35, 30), (7, 30)], L)
    for y in (18, 22, 26):
        p.box(7, y, 29, 1, M)
    p.box(7, 29, 29, 2, D); p.slab(18, 25, 7, 4, R); p.box(7, 32, 29, 17, G); p.box(7, 32, 29, 3, GD); p.box(10, 42, 23, 7, '#fff0d8')
    # an awning, for the weather there isn't
    p.shape([(4, 1), (39, 1), (43, 9), (0, 9)], W)
    for a in (0, 2, 4):
        p.fill([(4 + a * 7, 1), (10 + a * 7, 1), (7 + a * 7.2, 9), (a * 7.2, 9)], R)
    for a in range(6):
        p.box(1 + a * 7, 9, 6, 2, (R, W)[a % 2]); p.box(2 + a * 7, 11, 4, 1, (RD, L)[a % 2])
    return p


def crane():
    """It has only ever had the one job, and it takes it very seriously."""
    p = Draw(50, 50, 1); p.slab(1, 43, 18, 7, BD); p.box(2, 44, 16, 1, B)
    p.slab(6, 8, 8, 36, B)
    for y in range(11, 42, 8):
        p.path([(7, y), (12, y + 6)], BD); p.path([(12, y), (7, y + 6)], BD)
    p.slab(2, 3, 47, 7, B); p.box(3, 4, 45, 1, BL)
    for x in range(16, 47, 8):
        p.fill([(x + 3, 5), (x + 6, 5), (x + 3, 8), (x, 8)], W)
    p.slab(9, 14, 13, 13, B); p.box(11, 16, 9, 6, G); p.box(11, 16, 4, 3, '#fff0d8'); p.box(10, 24, 11, 2, R)
    p.box(38, 10, 1, 13, L); p.box(37, 9, 3, 2, K); return p


def drift():
    """What has blown up against the back of the dock, where there'd be a wall. Things have been lost in it."""
    p = Draw(176, 60, 1); far, mid, lit, rim = '#2b3a72', '#3b4f8f', '#526bae', '#86a2d8'
    def bank(hills, col, top, thick):
        for x in range(176):
            e = min(1, min(x, 175 - x) / 22); y = 60 - (max(h * math.exp(-((x - at) / w) ** 2) for at, w, h in hills) + .7 * math.sin(x * .5)) * e * (2 - e)
            if 60 - y > 3:
                p.box(x, round(y), 1, 60 - round(y), col); p.box(x, round(y), 1, thick, top)
    bank([(42, 34, 54), (122, 34, 49), (84, 60, 34)], far, mid, 2)
    # a skip, a lamp post and a mast, up to their necks
    p.slab(128, 22, 24, 26, mid, line='#1b2550'); p.box(128, 24, 24, 2, lit)
    for x in (132, 140, 148):
        p.path([(x, 29), (x, 48)], far)
    bank([(18, 24, 36), (66, 24, 24), (112, 22, 20), (160, 24, 32)], mid, rim, 2)
    for x, y, n in ((22, 40, 12), (12, 47, 9), (60, 44, 10), (72, 49, 8), (150, 42, 10), (160, 48, 9), (106, 50, 9)):
        p.box(x, y, n, 1, lit); p.box(x + 3, y + 2, n - 2, 1, lit)
    # in front of nothing: it crumbles away underneath
    for x in range(176):
        e = min(x, 175 - x); foot = 60 - round(max(0, 9 - e * .16) * (.7 + .3 * math.sin(x * .9)) + (x * 7 % 5 if e < 34 else 0))
        for y in range(max(foot, 0), 60):
            p.p.im.putpixel((x, y), CLEAR)
    return p


def crate():
    """One of theirs, in so much ice it could be anything."""
    p = Draw(24, 24, 1); p.box(11, 0, 1, 4, L); p.path([(11, 3), (5, 6)], L); p.path([(11, 3), (18, 6)], L)
    p.slab(2, 6, 20, 18, I); p.box(17, 7, 4, 16, ID); p.box(3, 20, 18, 3, ID); p.fill([(6, 19), (7, 12), (10, 10), (13, 13), (15, 19)], ID); p.path([(5, 9), (5, 14)], W); p.box(3, 7, 18, 1, W); p.box(3, 15, 18, 2, R); p.slab(12, 13, 7, 6, G); p.box(14, 15, 3, 1, GD); return p


def ring():
    """Painted on the floor: stand here, and don't move, and nobody within three feet."""
    p = Draw(62, 30, 1)
    def oval(a, b, col):
        for y in range(30):
            for x in range(62):
                if ((x - 30.5) / a) ** 2 + ((y - 14.5) / b) ** 2 <= 1:
                    p.p.im.putpixel((x, y), c(col))
    oval(31, 15, '#5872b4'); oval(27.5, 12.6, '#c3d6f5'); oval(24.5, 10.8, '#5872b4'); oval(12, 5.4, '#c3d6f5')
    for k in range(12):
        a = math.pi * 2 * k / 12 + .26
        p.path([(30.5 + 18 * math.cos(a), 14.5 + 8 * math.sin(a)), (30.5 + 22 * math.cos(a), 14.5 + 9.6 * math.sin(a))], '#c3d6f5')
    # and a needle, to say how warm
    p.path([(38, 11), (50, 6)], R); p.path([(38, 12), (50, 7)], R); p.box(37, 11, 2, 2, RD)
    for x in (26, 32):
        p.box(x, 11, 4, 5, '#3f56a8'); p.box(x, 17, 4, 1, '#3f56a8')
    return p


def turnstile():
    p = Draw(28, 26, 1); p.slab(2, 6, 9, 20, M); p.box(3, 7, 2, 17, L); p.slab(1, 4, 11, 5, L); p.box(4, 12, 4, 3, K); p.box(5, 13, 2, 1, R)
    p.shape([(11, 9), (14, 8), (15, 11), (12, 12)], D)
    for a in ((26, 10), (21, 2), (20, 20)):
        p.path([(14, 10), a], W); p.path([(14, 11), (a[0], a[1] + 1)], D)
    return p


def sign():
    p = Draw(30, 24, 1); p.box(6, 0, 1, 9, D); p.box(23, 0, 1, 9, D); p.slab(1, 8, 28, 14, L); p.box(2, 20, 26, 1, M)
    for x in (5, 21):
        p.box(x + 1, 11, 2, 2, X); p.box(x, 13, 4, 5, X)
    p.path([(11, 14), (18, 14)], R); p.dots(R, (12, 13), (12, 15), (17, 13), (17, 15)); return p


def lamp():
    p = Draw(18, 52, 1)
    for y in range(0, 38, 3):
        p.box(8, y, 1, 2, D if y % 2 else X)
    p.shape([(6, 42), (7, 39), (10, 39), (11, 42), (16, 46), (1, 46)], M); p.path([(4, 45), (7, 42)], L); p.shape([(5, 47), (12, 47), (11, 50), (6, 50)], G, line=None); p.box(7, 47, 3, 2, '#fff0d8'); return p


def hook():
    """A fish, hung up to dry a long time ago."""
    p = Draw(14, 46, 1)
    for y in range(0, 22, 3):
        p.box(6, y, 1, 2, D if y % 2 else X)
    p.box(6, 21, 1, 3, L); p.shape([(3, 25), (10, 25), (7, 29), (10, 34), (9, 40), (6, 44), (3, 40), (3, 34), (6, 29)], M); p.fill([(4, 34), (6, 31), (6, 42), (4, 39)], L); p.box(6, 39, 2, 2, W); p.dots(K, (6, 40)); return p


def heart():
    """Drawn round two blocks of ice, by somebody who wasn't going to say who."""
    p = Draw(58, 38, 1); at = [(28, 36), (12, 25), (3, 14), (4, 5), (12, 1), (22, 3), (29, 10), (36, 2), (46, 1), (54, 6), (55, 15), (46, 26), (28, 36)]
    p.path(curve(at, 8), R); return p


def nine():
    """Aisle nine, off a sign that hangs over it."""
    p = Draw(20, 30, 1); p.box(5, 0, 1, 8, D); p.box(14, 0, 1, 8, D); p.slab(1, 7, 18, 22, D); p.box(2, 8, 16, 1, M)
    p.box(7, 11, 7, 2, W); p.box(6, 12, 2, 6, W); p.box(12, 12, 2, 13, W); p.box(7, 17, 7, 2, W); p.box(7, 24, 6, 2, W); return p


def lift():
    p = Draw(34, 36, 1); p.slab(1, 30, 24, 5, D)
    p.path([(4, 29), (21, 21)], L); p.path([(4, 21), (21, 29)], M); p.slab(0, 17, 26, 5, M); p.box(1, 18, 24, 1, L); p.path([(2, 16), (2, 8), (23, 8), (23, 16)], D)
    p.box(29, 14, 2, 21, D); p.slab(26, 1, 8, 14, L)
    for y, col in ((3, W), (6, W), (9, R)):
        p.box(29, y, 2, 2, col)
    return p


def warmback():
    """The warm side of something. The only one there is."""
    p = Draw(30, 36, 1); p.slab(1, 2, 28, 32, RD); p.box(2, 3, 26, 1, R); p.slab(4, 6, 21, 14, K)
    for y in (8, 11, 14, 17):
        p.box(6, y, 17, 1, R if y % 2 else G)
    p.box(5, 23, 3, 2, G); p.slab(3, 33, 4, 3, X); p.slab(23, 33, 4, 3, X); p.shape([(12, 30), (24, 30), (25, 33), (22, 35), (12, 35), (10, 33)], M); p.box(13, 31, 8, 1, L); return p


def curtain(rail=True):
    p = Draw(14, 38, 1)
    for i, x in enumerate((0, 5, 10)):
        h = (35, 37, 34)[i]; p.box(x, 0, 4, h, ID); p.box(x, 0, 1, h, I); p.box(x + 1, h - 6, 3, 1, I)
        if rail:
            p.box(x + 4, 0, 1, h - 2, X)
    if rail:
        p.box(0, 0, 14, 3, D); p.box(0, 0, 14, 1, L)
    else:
        p.p.im.paste(CLEAR, (0, 0, 14, 20))
    return p


def icewall():
    p = Draw(16, 34, 1); p.shape([(1, 33), (1, 12), (4, 5), (6, 8), (9, 1), (12, 8), (14, 13), (14, 33)], I); p.fill([(10, 5), (12, 8), (14, 13), (14, 33), (9, 33), (11, 20)], ID); p.path([(4, 11), (3, 20)], W); p.path([(6, 24), (8, 20)], W); return p


def crack():
    p = Draw(14, 14, 1); p.fill([(4, 4), (9, 3), (12, 7), (9, 11), (4, 10), (2, 7)], K)
    p.path([(4, 4), (1, 1)], ID); p.path([(9, 3), (11, 0)], ID); p.path([(9, 11), (11, 13)], ID); p.path([(3, 10), (1, 12)], ID); return p


def savespot():
    p = Draw(20, 9, 1); p.fill([(2, 4), (6, 1), (13, 1), (17, 4), (13, 7), (6, 7)], D); p.fill([(5, 4), (8, 2), (12, 2), (15, 4), (12, 6), (8, 6)], X); return p


def chest(shut):
    p = Draw(20, 19, 1); p.slab(1, 9, 18, 10, M); p.box(2, 16, 16, 2, D); p.box(4, 10, 2, 8, L); p.box(14, 10, 2, 8, L)
    if shut:
        p.shape([(1, 9), (2, 4), (6, 2), (13, 2), (17, 4), (18, 9)], M); p.path([(4, 4), (14, 4)], L); p.slab(8, 7, 5, 6, G); p.box(10, 9, 1, 2, K)
    else:
        p.shape([(1, 6), (3, 1), (16, 1), (18, 6)], D); p.box(2, 6, 16, 4, K)
    p.box(2, 18, 5, 1, W); return p


def mark(on):
    p = Draw(14, 9, 1); a, b = (G, GD) if on else (X, X)
    for x in (3, 8):
        p.box(x, 1, 3, 5, a); p.box(x, 7, 3, 1, a)
    if on:
        p.box(3, 5, 3, 1, b); p.box(8, 5, 3, 1, b)
    return p


def block(n):
    """A block of ice off the machine, no two with the same thing in it."""
    p = Draw(14, 18, 1); p.slab(0, 1, 14, 17, I); p.box(1, 12, 12, 5, ID); p.box(1, 2, 12, 2, W); p.box(1, 11, 12, 1, W)
    if n == 0:
        p.box(4, 6, 6, 3, D); p.box(3, 7, 1, 1, D); p.dots(D, (10, 6), (10, 8), (11, 5), (11, 9)); p.dots(W, (5, 7))
    elif n == 1:
        mitten(p, 5, 5)
    elif n == 2:
        tophat(p, 4, 5)
    else:
        p.dots(K, (4, 6), (9, 6), (5, 9), (6, 9), (7, 9), (8, 9)); p.box(6, 7, 3, 1, G)
    return p


def square(n):
    """One of the ones that weren't him."""
    p = Draw(18, 30, 1); y = (0, 1, 0, 1)[n]
    p.slab(1, 17, 16, 13, W); p.box(12, 18, 4, 11, L); p.box(2, 26, 14, 3, L); p.dots(K, (7, 20), (7, 23))
    p.slab(3, 6 + y, 12, 12 - y, W); p.box(11, 7 + y, 3, 10 - y, L); p.dots(K, (5, 10), (9, 10)); p.box(0, 12, 5, 1, G); p.box(1, 13, 4, 1, GD)
    if n == 0:
        p.slab(2, 5, 14, 3, X); p.slab(4, 0, 10, 7, D); p.box(5, 4, 8, 1, R)
    elif n == 1:
        p.box(3, 17, 13, 2, R); p.box(12, 19, 3, 5, RD)
    elif n == 2:
        p.slab(4, 1, 10, 6, M); p.box(3, 5, 12, 2, L); p.box(8, 0, 3, 1, W)
    else:
        tag(p, 9, 21); p.box(5, 15, 6, 1, K)
    return p


def bit(n):
    """What he's packed out of, each on a stump of snow."""
    p = Draw(18, 22, 1); p.shape([(3, 20), (3, 15), (6, 13), (12, 13), (15, 15), (15, 20)], W); p.fill([(12, 14), (15, 15), (15, 20), (9, 20)], L)
    if n == 0:
        p.slab(4, 2, 10, 9, D); p.box(5, 8, 8, 2, R); p.slab(1, 10, 16, 3, X)
    elif n == 1:
        for x, y in ((3, 8), (9, 9), (6, 4)):
            p.shape([(x, y + 3), (x + 1, y), (x + 4, y), (x + 5, y + 3)], X); p.box(x + 1, y + 1, 2, 1, D)
    elif n == 2:
        p.shape([(2, 10), (12, 5), (15, 7), (13, 10), (5, 12)], G); p.fill([(5, 12), (13, 10), (14, 8), (9, 10)], GD); p.box(14, 4, 3, 1, '#6f9a86'); p.box(15, 6, 2, 1, '#6f9a86')
    elif n == 3:
        p.shape([(3, 5), (14, 5), (15, 9), (12, 11), (4, 10)], R); p.box(4, 8, 9, 1, W); p.shape([(10, 10), (14, 10), (14, 16), (11, 16)], R); p.box(11, 14, 3, 1, W)
    elif n == 4:
        p.box(3, 4, 5, 6, R); p.box(3, 9, 5, 2, W); p.box(8, 6, 1, 3, R); p.box(11, 5, 5, 5, R); p.box(11, 10, 5, 2, W); p.box(10, 6, 1, 3, R)
    elif n == 5:
        for x in (3, 10):
            p.shape([(x + 1, 3), (x + 4, 3), (x + 4, 11), (x - 1, 11), (x - 1, 8), (x + 1, 8)], D); p.box(x + 1, 4, 3, 1, L)
    else:
        p.shape([(2, 8), (6, 5), (11, 5), (13, 7), (16, 4), (16, 11), (13, 9), (10, 11), (5, 11)], M); p.box(5, 9, 6, 1, L); p.dots(K, (5, 7)); p.box(4, 6, 1, 1, W)
    return p


def fan(n):
    p = Draw(30, 34, 1); p.slab(9, 28, 12, 5, D); p.box(13, 25, 4, 4, D)
    p.shape([(15 + 13 * math.cos(i * math.pi / 12), 14 + 13 * math.sin(i * math.pi / 12)) for i in range(24)], M); p.fill([(15 + 10.4 * math.cos(i * math.pi / 12), 14 + 10.4 * math.sin(i * math.pi / 12)) for i in range(24)], K)
    for b in range(4):
        a = b * math.pi / 2 + n * math.pi / 6
        p.fill([(15 + r * math.cos(a + d), 14 + r * math.sin(a + d)) for r, d in ((2, 0), (9, -.1), (9.5, .35), (7, .6))], L)
    p.box(14, 13, 3, 3, W); p.path([(5, 7), (8, 4), (12, 2)], L); return p


def heights():
    """The frame of a door that isn't there any more. They used to measure him against it."""
    p = Draw(24, 46, 1); p.slab(1, 1, 22, 5, WO); p.slab(2, 4, 5, 42, WO); p.slab(17, 4, 5, 42, WO); p.box(3, 5, 1, 39, '#c9a08f'); p.box(2, 2, 20, 1, '#c9a08f')
    for i, y in enumerate((12, 16, 19, 23, 26)):
        p.box(4, y, 3, 1, X); p.box(8, y, 1 + i % 2, 1, L)
    p.box(4, 39, 3, 1, R); p.box(8, 39, 3, 1, R); return p


def hatstand():
    p = Draw(18, 42, 1); p.slab(3, 38, 12, 4, WO); p.box(8, 12, 2, 27, WO); p.box(9, 13, 1, 25, WD); p.slab(1, 9, 16, 3, X); p.slab(3, 0, 12, 10, D); p.box(4, 1, 1, 7, M); p.box(4, 7, 10, 2, R)
    p.path([(9, 17), (14, 15), (14, 13)], WO); p.shape([(13, 16), (16, 16), (15, 27), (12, 27)], R); p.box(13, 20, 3, 1, W); p.box(13, 24, 2, 1, W); return p


def dresser():
    p = Draw(34, 32, 1); p.slab(1, 12, 32, 18, RD); p.box(2, 13, 30, 1, R); p.slab(0, 10, 34, 4, R); p.slab(3, 29, 4, 3, X); p.slab(27, 29, 4, 3, X)
    for x in (3, 18):
        for y in (15, 22):
            p.slab(x, y, 13, 6, R); p.box(x + 5, y + 2, 3, 2, G)
    p.slab(4, 2, 10, 9, X, line=L); carrot(p, 7, 4); carrot(p, 10, 4); p.shape([(20, 9), (21, 4), (26, 4), (27, 9)], W); p.path([(21, 3), (22, 0), (25, 0), (26, 3)], L); return p


def armchair():
    p = Draw(30, 30, 1); p.slab(4, 27, 4, 3, WD); p.slab(23, 27, 4, 3, WD)
    p.shape([(14, 16), (15, 4), (19, 1), (25, 2), (28, 8), (28, 25), (14, 25)], R); p.fill([(24, 4), (28, 8), (28, 25), (23, 25)], RD); p.shape([(3, 16), (17, 15), (18, 20), (3, 21)], W, line=K); p.box(4, 19, 14, 1, L)
    p.shape([(3, 21), (18, 20), (18, 27), (3, 27)], R); p.shape([(8, 13), (12, 11), (23, 11), (26, 14), (25, 27), (20, 27), (19, 17), (9, 17)], R); p.fill([(22, 14), (26, 15), (25, 27), (21, 27)], RD); p.dots(G, (23, 14)); return p


def bucket():
    """Him."""
    p = Draw(24, 28, 1); p.path([(3, 12), (5, 4), (11, 1), (17, 4), (20, 12)], L); p.box(9, 0, 6, 2, WO)
    p.shape([(3, 12), (20, 12), (18, 25), (15, 27), (8, 27), (5, 25)], M); p.fill([(15, 13), (20, 13), (18, 25), (15, 27), (13, 27)], D); p.shape([(3, 12), (6, 10), (17, 10), (20, 12), (17, 14), (6, 14)], I); p.fill([(6, 12), (16, 12), (15, 13), (8, 13)], W); p.box(6, 16, 1, 8, L); tag(p, 9, 18); return p


def works():
    """Hers: ice comes down the chute, one block at a time."""
    p = Draw(64, 50, 1)
    p.slab(1, 8, 62, 41, D); p.box(2, 9, 60, 1, M); p.slab(20, 2, 24, 46, M); p.box(21, 3, 22, 1, L); p.shape([(22, 16), (24, 10), (28, 7), (35, 7), (39, 10), (41, 16), (41, 30), (22, 30)], K)
    p.slab(26, 18, 12, 12, I); p.box(27, 25, 10, 4, ID); p.box(27, 19, 10, 1, W); p.shape([(23, 31), (40, 31), (45, 48), (18, 48)], I); p.fill([(37, 32), (40, 31), (45, 48), (39, 48)], ID); p.path([(26, 34), (23, 45)], W)
    p.slab(5, 14, 11, 14, K, line=L)
    for y in (16, 19, 22, 25):
        p.box(7, y, 7, 1, M)
    for x in (48, 55):
        p.shape([(x, 14), (x + 3, 14), (x + 4, 17), (x + 3, 20), (x, 20), (x - 1, 17)], W); p.path([(x + 1, 17), (x + 3, 15)], R)
    p.slab(48, 27, 11, 7, X); p.box(50, 29, 3, 2, R); p.box(55, 29, 2, 2, G); p.box(6, 34, 8, 1, M); p.box(6, 37, 8, 1, M); p.box(49, 38, 9, 1, M)
    p.shape([(6, 8), (8, 3), (13, 1), (17, 4), (18, 8)], W); p.fill([(13, 2), (17, 4), (18, 8), (12, 8)], L)
    for x, h in ((3, 5), (17, 4), (46, 6), (59, 4)):
        p.fill([(x, 10), (x + 2, 10), (x + 1, 10 + h)], I)
    return p


# ------------------------------------------------------------------ out on the pond

def sledge():
    p = Draw(40, 24, 1); p.path([(2, 13), (1, 17), (4, 22), (36, 22), (38, 20)], WO); p.path([(3, 13), (2, 17), (5, 21), (36, 21)], K); p.path([(3, 23), (35, 23)], K)
    for x in (10, 28):
        p.box(x, 17, 2, 5, WD)
    p.slab(5, 14, 32, 4, WO); p.box(6, 15, 30, 1, '#c9a08f'); p.slab(10, 3, 18, 12, L); p.box(18, 4, 2, 10, R); p.box(11, 8, 16, 1, R); tag(p, 21, 9); return p


def tent(n):
    p = Draw(34, 32, 1); p.box(16, 0, 1, 5, WO); p.box(17, 0, 4, 2, R)
    p.shape([(2, 30), (9, 17), (16, 4), (24, 17), (31, 30)], (M, L, M)[n]); p.fill([(16, 4), (24, 17), (31, 30), (22, 30), (18, 16)], D); p.shape([(11, 30), (16, 14), (20, 30)], K)
    if n == 1:
        p.fill([(13, 30), (16, 18), (18, 30)], G); p.box(14, 28, 4, 2, '#fff0d8')
    p.path([(1, 27), (0, 31)], WO); p.path([(32, 27), (33, 31)], WO); return p


def photoboard():
    """A board to put your face in. His side has no hole."""
    p = Draw(36, 42, 1); p.slab(4, 36, 4, 6, WD); p.slab(28, 36, 4, 6, WD); p.slab(1, 2, 34, 36, D); p.box(2, 3, 32, 1, M); p.box(3, 28, 30, 9, L)
    p.shape([(7, 34), (7, 26), (10, 23), (14, 23), (17, 26), (17, 34)], W); p.shape([(8, 22), (8, 16), (11, 14), (14, 14), (16, 17), (16, 22)], W); p.dots(K, (10, 18), (13, 18)); p.box(8, 20, 4, 1, G); p.slab(8, 7, 8, 7, X); p.box(9, 11, 6, 1, R); p.slab(6, 13, 12, 2, X)
    p.shape([(21, 34), (23, 23), (28, 23), (30, 34)], R); p.shape([(22, 20), (22, 15), (24, 13), (27, 13), (29, 15), (29, 20), (27, 22), (24, 22)], K, line=W); return p


def busstop():
    p = Draw(34, 38, 1); p.box(29, 6, 2, 31, D); p.slab(25, 1, 9, 9, R); p.box(27, 4, 5, 2, W); p.slab(1, 22, 23, 4, WO); p.box(2, 23, 21, 1, '#c9a08f'); p.slab(3, 26, 4, 11, D); p.slab(18, 26, 4, 11, D); p.slab(1, 14, 23, 4, WO); p.box(4, 18, 2, 4, D); p.box(19, 18, 2, 4, D); p.box(4, 21, 9, 1, W); return p


# ------------------------------------------------------------------ where they live

def table():
    p = Draw(60, 24, 1); p.slab(6, 13, 5, 11, D); p.slab(48, 13, 5, 11, D); p.box(11, 15, 37, 6, K)
    p.shape([(1, 13), (4, 7), (55, 7), (58, 13), (58, 15), (1, 15)], W); p.box(2, 13, 56, 2, L); p.box(10, 9, 39, 1, L); p.slab(29, 2, 6, 8, I); p.box(30, 3, 4, 2, M); p.box(31, 6, 2, 3, W); return p


def frame(n):
    """A door that's been propped open, and no wall."""
    p = Draw(38, 46, 1); p.slab(1, 1, 36, 6, WO); p.box(2, 2, 34, 1, '#c9a08f'); p.slab(1, 5, 5, 41, WO); p.slab(32, 5, 5, 41, WO); p.box(2, 7, 1, 37, '#c9a08f')
    p.shape([(27, 7), (32, 6), (32, 44), (27, 41)], (D, R, M)[n]); p.box(28, 24, 1, 2, G); p.slab(13, 1, 12, 5, W); p.box(15, 3, 8, 1, D); return p


def lockers():
    p = Draw(42, 46, 1); p.slab(1, 3, 40, 42, M)
    for i, x in enumerate((2, 15, 28)):
        p.slab(x, 5, 12, 37, (L, M, L)[i] if i != 1 else M); p.box(x + 1, 6, 10, 1, W if i != 1 else L)
        for y in (10, 13):
            p.box(x + 3, y, 6, 1, X)
        p.box(x + 9, 23, 1, 4, X); p.box(x + 2, 30, 6, 3, G)
    p.box(4, 1, 9, 2, W); p.box(6, 0, 5, 1, W); mitten(p, 24, 38); p.slab(3, 43, 5, 3, X); p.slab(33, 43, 5, 3, X); return p


def boiler():
    p = Draw(32, 46, 1); p.slab(20, 0, 7, 14, D); p.box(21, 1, 1, 12, M)
    p.shape([(3, 40), (3, 15), (7, 10), (23, 10), (28, 15), (28, 40)], RD); p.path([(5, 14), (8, 11), (21, 11)], R); p.box(4, 16, 1, 22, R)
    p.shape([(10, 20), (13, 17), (18, 17), (21, 20), (21, 25), (18, 28), (13, 28), (10, 25)], K, line=G); p.box(13, 24, 5, 2, R); p.box(14, 22, 3, 2, G); p.shape([(7, 31), (12, 31), (12, 36), (7, 36)], W); p.path([(9, 34), (11, 32)], R)
    p.box(16, 33, 9, 1, R); p.box(16, 36, 9, 1, R); p.slab(4, 40, 6, 6, X); p.slab(21, 40, 6, 6, X); return p


def dryer():
    p = Draw(28, 34, 1); p.slab(1, 2, 26, 31, W); p.box(20, 8, 6, 24, L); p.box(2, 7, 24, 1, D); p.box(4, 4, 6, 2, D); p.box(20, 4, 3, 2, R)
    p.shape([(8, 13), (12, 10), (17, 10), (21, 13), (21, 22), (17, 25), (12, 25), (8, 22)], X, line=D); mitten(p, 11, 15); mitten(p, 16, 19); p.path([(10, 14), (12, 12)], L); p.slab(3, 32, 4, 2, X); p.slab(21, 32, 4, 2, X); return p


def bunk(n):
    p = Draw(28, 40, 1)
    p.shape([(3, 18), (3, 7), (7, 4), (20, 4), (24, 7), (24, 18)], D); p.path([(6, 6), (20, 6)], M); p.slab(1, 3, 4, 16, M); p.slab(23, 3, 4, 16, M)
    p.slab(2, 13, 24, 23, L); p.shape([(6, 11), (9, 9), (18, 9), (21, 11), (21, 16), (18, 17), (9, 17), (6, 16)], W); p.box(8, 15, 11, 1, L)
    a, b = ((R, RD), (M, D))[n]
    p.box(3, 19, 22, 14, a); p.box(3, 19, 22, 2, W)
    for y in (24, 29):
        p.box(3, y, 22, 1, b)
    p.path([(8, 21), (7, 26), (8, 32)], b); p.shape([(3, 39), (3, 33), (8, 32), (19, 32), (24, 33), (24, 39)], D); p.path([(5, 34), (22, 34)], M); p.slab(1, 30, 4, 10, M); p.slab(23, 30, 4, 10, M); return p


def urn():
    p = Draw(34, 38, 1); p.box(4, 30, 25, 1, D); p.slab(2, 20, 30, 4, L); p.slab(4, 24, 3, 12, D); p.slab(27, 24, 3, 12, D); p.slab(3, 30, 28, 3, M); p.box(4, 36, 3, 2, X); p.box(27, 36, 3, 2, X)
    p.shape([(6, 19), (5, 8), (8, 4), (15, 4), (18, 8), (17, 19)], M); p.box(7, 7, 2, 10, L); p.box(9, 1, 5, 3, D); p.box(3, 14, 3, 2, D); p.box(12, 10, 3, 3, X)
    for x in (20, 26):
        p.slab(x, 14, 6, 6, W); p.box(x + 1, 15, 4, 1, X)
    return p


def flake(n):
    """Snow far off, one tone: round and soft, or it's stars. It's on its way up."""
    r = (5, 4, 2)[n]; p = Draw(r, r, 1); p.box(0, 0, r, r, '#1d2744')
    if r > 2:
        for x, y in ((0, 0), (r - 1, 0), (0, r - 1), (r - 1, r - 1)):
            p.p.im.putpixel((x, y), CLEAR)
    return p


def puff(n):
    p = Draw((5, 3)[n], (5, 3)[n], 1); m = p.w // 2; p.box(m, 0, 1, p.h, W); p.box(0, m, p.w, 1, W); return p


ALL = dict(Conveyor=conveyor, Pallet=pallet, Thermometer=thermometer, Door=door, Turnstile=turnstile, Sign=sign, Lamp=lamp, Hook=hook, Heart=heart, Nine=nine, Lift=lift, WarmBack=warmback, Curtain=curtain, Crane=crane, Drift=drift, Crate=crate, Ring=ring, CurtainLow=lambda: curtain(False),
    IceWall=icewall, Crack=crack, SaveSpot=savespot, ChestShut=lambda: chest(True), ChestOpen=lambda: chest(False), MarkOff=lambda: mark(False), MarkOn=lambda: mark(True), Heights=heights, HatStand=hatstand,
    Dresser=dresser, Armchair=armchair, Bucket=bucket, Works=works, Sledge=sledge, PhotoBoard=photoboard, BusStop=busstop, Table=table, Lockers=lockers, Boiler=boiler, Dryer=dryer, Urn=urn, Menu=menu,
    WrapSeat=wrap_seat, WrapTable=wrap_table, WrapBed=wrap_bed, WrapClock=wrap_clock, WrapChest=wrap_chest, WrapBooks=wrap_books, WrapLamp=wrap_lamp, WrapOther=wrap_other)
for name, f, n in (('Rack', rack, 3), ('Bay', bay, 3), ('Block', block, 4), ('Square', square, 4), ('Bit', bit, 7), ('Fan', fan, 3), ('Tent', tent, 3), ('Bunk', bunk, 2), ('Frame', frame, 3), ('Far', flake, 3), ('Puff', puff, 2)):
    for i in range(n):
        ALL[f'{name}{i}'] = lambda f=f, i=i: f(i)


if __name__ == '__main__':
    art = {n: f().p.im for n, f in ALL.items()}
    if len(sys.argv) > 1:
        o = Image.new('RGBA', (330, 700), (10, 12, 24, 255)); x = y = 4; tall = 0
        for n, im in sorted(art.items(), key=lambda a: -a[1].height):
            if x + im.width > 326:
                x, y, tall = 4, y + tall + 5, 0
            tall = max(tall, im.height); ImageDraw.Draw(o).rectangle([x - 1, y + tall - 7, x + im.width, y + tall], fill=c('#7f9cc4'))
            o.alpha_composite(im, (x, y + tall - im.height)); x += im.width + 5
        o = o.crop((0, 0, 330, y + tall + 4)); o.resize((o.width * 6, o.height * 6), 0).save(sys.argv[1])
    else:
        to = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Tiles', 'Cold')
        for f in os.listdir(to):
            os.remove(os.path.join(to, f))
        for n, im in art.items():
            im.resize((im.width * 3, im.height * 3), 0).save(f'{to}/{n}.png')
