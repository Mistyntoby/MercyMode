"""
Cold Storage's furniture in the player's own pixels (1.5 map pixels each). Blue, with red for what's knitted and a little lamp
light; paper and string round whatever came from upstairs. Few, simple things: what can't be told apart this small isn't there.
  python3 tools/art/cold_pieces.py            saves the pictures
  python3 tools/art/cold_pieces.py out.png    a page of them to look at
"""
import math, os, sys
from darkart import *
from cold_draw import Draw

W, L, M, D, X, K = '#e6f1ff', '#adc6ee', '#7793ca', '#4a5f9b', '#2b3663', '#10152a'
R, RD, G, GD = '#d8567a', '#8c3659', '#f0c48c', '#98704f'
c_ = c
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


def heart():
    """Drawn round two blocks of ice, by somebody who wasn't going to say who."""
    p = Draw(58, 38, 1); at = [(28, 36), (12, 25), (3, 14), (4, 5), (12, 1), (22, 3), (29, 10), (36, 2), (46, 1), (54, 6), (55, 15), (46, 26), (28, 36)]
    p.path(curve(at, 8), R); return p


def lift():
    p = Draw(34, 36, 1); p.slab(1, 30, 24, 5, D)
    p.path([(4, 29), (21, 21)], L); p.path([(4, 21), (21, 29)], M); p.slab(0, 17, 26, 5, M); p.box(1, 18, 24, 1, L); p.path([(2, 16), (2, 8), (23, 8), (23, 16)], D)
    p.box(29, 14, 2, 21, D); p.slab(26, 1, 8, 14, L)
    for y, col in ((3, W), (6, W), (9, R)):
        p.box(29, y, 2, 2, col)
    return p


def lifted():
    """The same lift, from the top: it's all legs."""
    p = Draw(34, 54, 1); p.slab(1, 48, 24, 6, D)
    for y in (18, 33):
        p.path([(4, y + 14), (21, y)], L); p.path([(4, y), (21, y + 14)], M); p.box(11, y + 6, 3, 3, W)
    p.slab(0, 14, 26, 5, M); p.box(1, 15, 24, 1, L); p.path([(2, 13), (2, 4), (23, 4), (23, 13)], D); p.box(29, 14, 2, 39, D); p.slab(26, 1, 8, 14, L)
    for y, col in ((3, R), (6, W), (9, W)):
        p.box(29, y, 2, 2, col)
    return p


def pipes():
    """Hot water for somewhere else, going through."""
    p = Draw(44, 40, 1)
    for x in (3, 13, 23, 33):
        p.slab(x, 5, 7, 31, RD); p.box(x + 1, 6, 2, 29, R); p.box(x + 1, 8, 1, 18, '#f08aa0')
    p.slab(0, 9, 43, 4, RD); p.slab(0, 28, 43, 4, RD); p.slab(2, 35, 5, 5, X); p.slab(36, 35, 5, 5, X); p.slab(39, 14, 5, 9, G); p.box(40, 17, 3, 1, GD)
    for x, y in ((9, 3), (20, 1), (30, 3)):
        p.path([(x, y + 2), (x + 1, y + 1), (x, y - 1)], W)
    return p


def stove():
    """A little one with a big opinion of itself."""
    p = Draw(30, 50, 1); p.slab(12, 0, 7, 22, D); p.box(13, 1, 2, 20, M); p.slab(10, 3, 11, 4, M)
    p.shape([(3, 40), (2, 28), (6, 21), (24, 21), (28, 28), (27, 40)], RD); p.path([(3, 28), (7, 22), (23, 22)], '#f08aa0'); p.box(4, 29, 2, 10, R); p.slab(1, 38, 29, 4, X); p.slab(5, 41, 5, 8, X); p.slab(20, 41, 5, 8, X)
    p.shape([(9, 36), (9, 29), (13, 26), (18, 26), (21, 29), (21, 36)], K, line=G); p.fill([(11, 36), (13, 30), (15, 33), (17, 28), (19, 36)], '#f0934e'); p.box(14, 34, 3, 2, '#fff0d8'); return p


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
    if n > 2:       # the other one: square, for a wall, with ribbons to show off with
        p = Draw(38, 40, 1); n -= 3; p.slab(1, 1, 36, 35, B); p.box(2, 2, 34, 1, BL); p.box(2, 3, 1, 32, BL); p.slab(5, 35, 6, 5, D); p.slab(27, 35, 6, 5, D)
        for y in range(-14, 15):
            for x in range(-14, 15):
                if x * x + y * y <= 200: p.box(18 + x, 18 + y, 1, 1, BD if x * x + y * y > 168 else K)
        for b in range(6):
            a = b * math.pi / 3 + n * math.pi / 9; p.fill([(18 + r * math.cos(a + d), 18 + r * math.sin(a + d)) for r, d in ((3, 0), (12, -.05), (12, .3), (4, .7))], M)
        p.box(16, 16, 5, 5, R)
        for y in (9, 18, 27):
            p.box(5, y, 27, 1, L)
        p.path([(12, 18), (10, 23 + n), (12, 28), (10, 33 + n)], G); p.path([(25, 18), (27, 24 - n), (25, 29), (27, 34 - n)], R); return p
    p = Draw(30, 34, 1); p.slab(9, 28, 12, 5, D); p.box(13, 25, 4, 4, D)
    p.shape([(15 + 13 * math.cos(i * math.pi / 12), 14 + 13 * math.sin(i * math.pi / 12)) for i in range(24)], M); p.fill([(15 + 10.4 * math.cos(i * math.pi / 12), 14 + 10.4 * math.sin(i * math.pi / 12)) for i in range(24)], K)
    for b in range(4):
        a = b * math.pi / 2 + n * math.pi / 6
        p.fill([(15 + r * math.cos(a + d), 14 + r * math.sin(a + d)) for r, d in ((2, 0), (9, -.1), (9.5, .35), (7, .6))], L)
    p.box(14, 13, 3, 3, W); p.path([(5, 7), (8, 4), (12, 2)], L); return p


def heights():
    """Her door, a hand's width open, and it's dark in there. Down the side: how tall he was, and when."""
    p = Draw(36, 52, 1); p.slab(1, 1, 34, 6, WO); p.box(2, 2, 32, 1, WL); p.slab(1, 5, 7, 47, WO); p.box(2, 7, 1, 44, WL); p.slab(29, 5, 6, 47, WO)
    p.box(8, 7, 21, 45, '#0b0a18'); p.shape([(14, 7), (28, 7), (28, 51), (14, 48)], '#b07a96'); p.box(14, 8, 1, 40, '#d8a6b8')
    for y, h in ((12, 13), (30, 14)):
        p.slab(17, y, 9, h, '#8c5a7c')
    p.box(15, 28, 2, 2, G)
    for i, y in enumerate((13, 17, 20, 24, 27)):
        p.box(3, y, 4, 1, X); p.box(9, y, 2 + i % 2, 1, L)
    p.box(3, 44, 4, 1, R); p.box(9, 44, 3, 1, R); return p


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

def photoboard():
    """A board to put your face in. His side has no hole."""
    p = Draw(36, 42, 1); p.slab(4, 36, 4, 6, WD); p.slab(28, 36, 4, 6, WD); p.slab(1, 2, 34, 36, D); p.box(2, 3, 32, 1, M); p.box(3, 28, 30, 9, L)
    p.shape([(7, 34), (7, 26), (10, 23), (14, 23), (17, 26), (17, 34)], W); p.shape([(8, 22), (8, 16), (11, 14), (14, 14), (16, 17), (16, 22)], W); p.dots(K, (10, 18), (13, 18)); p.box(8, 20, 4, 1, G); p.slab(8, 7, 8, 7, X); p.box(9, 11, 6, 1, R); p.slab(6, 13, 12, 2, X)
    p.shape([(21, 34), (23, 23), (28, 23), (30, 34)], R); p.shape([(22, 20), (22, 15), (24, 13), (27, 13), (29, 15), (29, 20), (27, 22), (24, 22)], K, line=W); return p


# ------------------------------------------------------------------ where they live

def table():
    p = Draw(60, 24, 1); p.slab(6, 13, 5, 11, D); p.slab(48, 13, 5, 11, D); p.box(11, 15, 37, 6, K)
    p.shape([(1, 13), (4, 7), (55, 7), (58, 13), (58, 15), (1, 15)], W); p.box(2, 13, 56, 2, L); p.box(10, 9, 39, 1, L); p.slab(29, 2, 6, 8, I); p.box(30, 3, 4, 2, M); p.box(31, 6, 2, 3, W); return p


def dryer():
    p = Draw(28, 34, 1); p.slab(1, 2, 26, 31, W); p.box(20, 8, 6, 24, L); p.box(2, 7, 24, 1, D); p.box(4, 4, 6, 2, D); p.box(20, 4, 3, 2, R)
    p.shape([(8, 13), (12, 10), (17, 10), (21, 13), (21, 22), (17, 25), (12, 25), (8, 22)], X, line=D); mitten(p, 11, 15); mitten(p, 16, 19); p.path([(10, 14), (12, 12)], L); p.slab(3, 32, 4, 2, X); p.slab(21, 32, 4, 2, X); return p


def flake(n):
    """Snow far off, one tone: round and soft, or it's stars. It's on its way up."""
    r = (5, 4, 2)[n]; p = Draw(r, r, 1); p.box(0, 0, r, r, '#1d2744')
    if r > 2:
        for x, y in ((0, 0), (r - 1, 0), (0, r - 1), (r - 1, r - 1)):
            p.p.im.putpixel((x, y), CLEAR)
    return p


def puff(n):
    p = Draw((5, 3)[n], (5, 3)[n], 1); m = p.w // 2; p.box(m, 0, 1, p.h, W); p.box(0, m, p.w, 1, W); return p


# ------------------------------------------------------------------ one thing to a room, and it's in no other

WL = '#c9a08f'


def booth():
    """Where they'd stop you, if anybody sat in it. The horn on the roof does the talking."""
    p = Draw(56, 58, 1); p.slab(4, 20, 40, 38, B); p.box(5, 21, 2, 36, BL); p.box(38, 21, 5, 36, BD)
    p.slab(1, 14, 46, 7, R, top=RD); p.box(2, 18, 44, 2, RD)
    for x in (8, 20, 32):
        p.box(x, 15, 6, 5, W)
    p.slab(10, 25, 24, 16, K, line=L); p.box(12, 27, 20, 12, G); p.box(12, 27, 20, 3, GD); p.box(20, 32, 6, 7, GD); tophat(p, 19, 28)
    p.slab(7, 41, 30, 4, L); p.box(12, 47, 20, 7, BD); p.box(14, 49, 16, 1, L); p.box(14, 51, 10, 1, L)
    p.box(29, 9, 3, 6, D); p.shape([(29, 6), (34, 7), (44, 1), (46, 2), (46, 13), (44, 14), (34, 10), (29, 10)], G); p.box(43, 3, 3, 10, GD); p.box(30, 7, 12, 1, '#fff0d8')
    # the bar that never goes up
    p.slab(44, 34, 5, 24, D); p.shape([(45, 32), (54, 23), (55, 25), (47, 35)], W); p.fill([(49, 28), (51, 26), (53, 28), (51, 30)], R); return p


def rack(n):
    """Shelves, no two the same: tall, low and wide, a pair of crates, a ladder one, and one that has given up."""
    if n == 0:
        p = Draw(32, 62, 1); p.box(4, 4, 24, 54, K)
        for x in (1, 27):
            p.slab(x, 0, 4, 62, M); p.box(x + 1, 1, 1, 60, L)
        for y in (16, 31, 46, 58):
            p.slab(2, y, 28, 4, L)
        for x in (6, 13, 21):
            tophat(p, x - 1, 11)
        for x, a in ((7, 0), (14, 1), (21, 0)):
            mitten(p, x, 26 - a, (R, L)[a], (RD, D)[a])
        for x in (6, 17):
            p.slab(x, 37, 9, 10, X, line=D, top=L); carrot(p, x + 2, 40); carrot(p, x + 5, 39)
        p.shape([(6, 57), (6, 52), (10, 50), (14, 52), (15, 57)], M); p.slab(17, 51, 9, 7, W); p.box(18, 54, 7, 1, L); return p
    if n == 1:
        p = Draw(58, 32, 1); p.box(3, 5, 52, 24, K); p.slab(1, 2, 56, 4, L); p.slab(1, 27, 56, 4, L); p.box(2, 29, 54, 1, M)
        for x in (1, 28, 53):
            p.slab(x, 3, 4, 29, M)
        for x, h, col in ((6, 14, W), (14, 10, M), (21, 16, L)):
            p.slab(x, 27 - h, 7, h + 1, col); p.box(x + 1, 27 - h + 4, 5, 1, R)
        p.shape([(33, 26), (33, 19), (37, 15), (46, 15), (50, 19), (50, 26)], M); p.box(38, 16, 7, 1, L); p.box(40, 13, 3, 3, R); mitten(p, 7, -1 + 0); return p
    if n == 2:
        p = Draw(44, 46, 1); p.slab(2, 23, 26, 23, WO); p.box(3, 24, 24, 1, WL)
        for y in (30, 37):
            p.box(3, y, 24, 1, WD)
        p.path([(4, 25), (26, 44)], WD); p.slab(20, 30, 23, 16, D); p.box(21, 31, 21, 1, M); tag(p, 32, 36)
        p.slab(5, 8, 20, 16, M); p.box(6, 9, 18, 1, L); p.box(14, 9, 2, 14, R)
        for x in (6, 10, 17):
            carrot(p, x + 22, 26 - x % 3)
        tophat(p, 10, 3); return p
    if n == 3:
        p = Draw(50, 56, 1); p.box(5, 13, 28, 40, K)
        for x in (2, 32):
            p.slab(x, 9, 4, 47, M); p.box(x + 1, 10, 1, 45, L)
        for y in (24, 38, 52):
            p.slab(3, y, 32, 4, L)
        for x in (7, 14, 21, 27):
            p.slab(x, 16 + x % 2, 5, 9 - x % 2, (I, L)[x % 2]); p.box(x + 1, 19, 3, 1, R)
        p.shape([(7, 37), (8, 31), (13, 29), (19, 31), (20, 37)], W); p.box(24, 34, 7, 4, R); p.box(24, 34, 7, 1, W)
        for x in (8, 17, 25):
            mitten(p, x, 47, L if x == 17 else R, D if x == 17 else RD)
        p.path([(36, 3), (46, 55)], WO); p.path([(37, 3), (47, 55)], WL); p.path([(29, 3), (38, 55)], WO); p.path([(30, 3), (39, 55)], WL)
        for y in range(10, 54, 8):
            p.box(30 + y // 6, y, 8, 2, WO)
        return p
    # this one tried to hold somebody up
    p = Draw(60, 34, 1); p.shape([(2, 31), (44, 9), (47, 14), (6, 33)], M); p.path([(4, 30), (44, 10)], L); p.shape([(13, 33), (52, 21), (54, 25), (18, 33)], M); p.path([(15, 32), (52, 22)], L)
    for a, b in (((14, 26), (24, 31)), ((26, 20), (36, 27)), ((38, 13), (48, 23))):
        p.path([a, b], L); p.path([(a[0] + 1, a[1]), (b[0] + 1, b[1])], M)
    mitten(p, 3, 26); mitten(p, 50, 28, L, D); tophat(p, 34, 28); carrot(p, 28, 29); p.slab(43, 27, 8, 7, W); return p


def bay(n):
    """Room for something from upstairs: a frame with a rail, a little roof, a pallet with a rope round it."""
    if n == 0:
        p = Draw(42, 52, 1); p.box(4, 6, 34, 42, K); p.slab(1, 1, 40, 6, B); p.box(2, 2, 38, 1, BL)
        for x in (6, 16, 26):
            p.shape([(x, 5), (x + 4, 2), (x + 7, 2), (x + 3, 5)], W, line=None)
        for x in (1, 37):
            p.slab(x, 6, 4, 46, M); p.box(x + 1, 7, 1, 44, L)
    elif n == 1:
        p = Draw(48, 54, 1); p.box(7, 14, 34, 36, X); p.shape([(1, 15), (23, 1), (24, 1), (46, 15)], D); p.path([(3, 13), (23, 2)], L); p.box(20, 8, 7, 5, G)
        for x in (4, 40):
            p.slab(x, 14, 4, 40, WO); p.box(x + 1, 15, 1, 38, WL)
    else:
        p = Draw(46, 46, 1); p.box(8, 5, 30, 38, X); p.slab(4, 1, 5, 45, D); p.slab(37, 1, 5, 45, D); p.box(3, 0, 7, 3, R); p.box(36, 0, 7, 3, R)
    w = p.w; p.slab(2, p.h - 5, w - 4, 5, L); p.box(3, p.h - 3, w - 6, 1, M)
    if n == 2:
        p.path(curve([(8, 18), (23, 26), (38, 18)], 8), R); p.path(curve([(8, 19), (23, 27), (38, 19)], 8), RD)
    return p


def bignine():
    """The aisle's number, taller than the aisle needs. Half the bulbs still go."""
    p = Draw(52, 66, 1); p.slab(16, 46, 5, 20, D); p.slab(31, 46, 5, 20, D); p.path([(19, 48), (33, 62)], M); p.path([(33, 48), (19, 62)], M)
    p.shape([(5, 40), (5, 6), (10, 1), (41, 1), (46, 6), (46, 46), (41, 50), (10, 50)], B); p.path([(6, 7), (10, 2), (41, 2)], BL); p.box(41, 7, 5, 38, BD)
    p.shape([(15, 24), (15, 12), (20, 7), (31, 7), (36, 12), (36, 37), (31, 43), (17, 43), (17, 37), (28, 37), (30, 35), (30, 29), (20, 29)], W, line=BD)
    p.fill([(21, 14), (23, 12), (28, 12), (30, 14), (30, 23), (23, 23), (21, 21)], BD)
    for i, (x, y) in enumerate(((17, 13), (17, 19), (21, 9), (27, 9), (32, 12), (33, 18), (33, 24), (33, 30), (32, 36), (27, 40), (21, 40), (24, 26))):
        p.box(x, y, 2, 2, G if i % 3 else D)
    # a horn, for telling people off from a distance
    p.shape([(34, 54), (39, 53), (48, 49), (48, 63), (39, 59), (34, 58)], G); p.box(46, 51, 2, 11, GD); p.box(36, 54, 9, 1, '#fff0d8'); return p


def bags():
    """Snow, in bags."""
    p = Draw(48, 32, 1)
    for x, y, col in ((17, 1, L), (3, 14, W), (29, 13, M), (16, 16, L)):
        p.shape([(x, y + 14), (x + 1, y + 7), (x + 5, y + 4), (x + 5, y + 1), (x + 11, y + 1), (x + 10, y + 4), (x + 15, y + 7), (x + 16, y + 14)], col, bend=False); p.box(x + 5, y + 4, 6, 1, R); p.box(x + 4, y + 9, 8, 1, D); p.box(x + 4, y + 11, 5, 1, D)
    return p


def jar():
    """The top shelf's: a jar, and somebody's whole winter of carrots."""
    p = Draw(54, 68, 1); p.slab(13, 1, 28, 8, R); p.box(14, 2, 26, 1, '#f08aa0'); p.box(14, 6, 26, 1, RD)
    p.shape([(4, 62), (4, 20), (12, 9), (41, 9), (49, 20), (49, 62), (45, 66), (8, 66)], '#38527f'); p.path([(5, 21), (12, 10), (40, 10)], I); p.box(5, 22, 1, 38, I)
    for x, y, d in ((11, 24, 1), (21, 19, -1), (31, 25, 1), (40, 22, -1), (14, 41, -1), (26, 38, 1), (37, 43, -1)):
        p.box(x + 1, y - 3, 2, 3, '#6f9a86'); p.box(x + 3, y - 2, 2, 2, '#6f9a86')
        p.shape([(x, y), (x + 6, y), (x + 3 + d, y + 19)], '#f0934e', line='#9a4f3c'); p.box(x + 1, y + 1, 1, 8, G); p.box(x + 3, y + 5, 2, 1, '#9a4f3c')
    p.slab(12, 38, 30, 15, W); p.box(15, 41, 24, 1, D); p.box(15, 44, 18, 1, D); p.box(15, 48, 24, 2, R); p.path([(45, 24), (45, 34)], W); p.path([(46, 24), (46, 30)], W); return p


def fishrail():
    """What's drying: no two alike, and one of them's a mitten."""
    p = Draw(112, 60, 1); p.slab(2, 4, 4, 56, D); p.slab(106, 4, 4, 56, D); p.slab(0, 1, 112, 5, M); p.box(1, 2, 110, 1, L)
    def fish(x, y, w, h, col, light):
        p.box(x, 5, 1, y - 4, L); a, b = x - w // 2, x + w // 2
        p.shape([(a, y), (b, y), (x + 1, y + 4), (b, y + 9), (b, y + h - 6), (x + 1, y + h), (x - 1, y + h), (a, y + h - 6), (a, y + 9), (x - 1, y + 4)], col); p.fill([(a, y + 9), (x - 1, y + 6), (x - 1, y + h - 1), (a, y + h - 6)], light)
        p.box(x + 1, y + h - 6, 2, 2, W); p.box(x + 1, y + h - 5, 1, 1, K); p.box(a, y + h // 2 + 2, w - 1, 1, D)
    fish(17, 13, 12, 34, M, L); fish(36, 9, 7, 19, '#d98a9c', '#eec0c8'); fish(54, 17, 17, 38, B, BL); p.box(74, 5, 1, 12, L); mitten(p, 72, 16); p.box(72, 21, 6, 2, W); fish(92, 11, 9, 27, I, W); return p


def caution():
    p = Draw(24, 28, 1); p.shape([(3, 27), (8, 2), (15, 2), (20, 27)], G); p.path([(4, 26), (9, 3)], '#fff0d8'); p.shape([(8, 14), (11, 6), (12, 6), (15, 14)], K, line=None); p.box(11, 9, 1, 3, G); p.box(7, 18, 9, 1, GD); p.box(7, 21, 7, 1, GD); p.box(6, 25, 12, 2, GD); return p


def portrait():
    """Too big for any wall. Somebody has thrown a sheet over the top half."""
    p = Draw(66, 60, 1); p.slab(2, 54, 8, 6, WD); p.slab(56, 54, 8, 6, WD); p.slab(1, 3, 64, 53, G); p.box(2, 4, 62, 1, '#fff0d8'); p.box(2, 53, 62, 2, GD); p.slab(5, 7, 56, 45, '#5d5f9c')
    p.box(6, 42, 54, 9, L); p.shape([(13, 47), (11, 38), (14, 30), (23, 28), (30, 32), (32, 40), (29, 47)], W); p.box(20, 35, 2, 2, X); p.box(20, 40, 2, 2, X); p.shape([(39, 48), (42, 28), (51, 28), (55, 48)], R); p.box(40, 44, 14, 3, '#f0a8b8')
    p.path([(30, 36), (35, 39), (41, 34)], W); p.path([(30, 37), (35, 40), (41, 35)], RD); p.box(33, 37, 4, 4, R)
    p.shape([(3, 2), (62, 2), (64, 20), (57, 31), (50, 25), (43, 30), (35, 23), (27, 29), (18, 24), (10, 31), (1, 22)], M); p.path([(5, 3), (60, 3)], L)
    for x in (12, 26, 41, 54):
        p.path([(x, 5), (x - 2, 22)], D)
    return p


def sign2():
    """The other sign: the same two people, and nothing between them."""
    p = Draw(34, 34, 1); p.slab(8, 20, 4, 14, D); p.slab(22, 20, 4, 14, D); p.slab(1, 2, 32, 19, L); p.box(2, 19, 30, 1, M)
    for x in (11, 17):
        p.box(x + 1, 6, 3, 3, X); p.box(x, 10, 6, 7, X)
    p.box(16, 12, 2, 2, R); return p


def square(n):
    """The ones that weren't him: what comes out of a bucket, with a head on it."""
    w, h, b = ((22, 32, 13), (18, 38, 16), (26, 28, 12), (20, 24, 9))[n]
    # (duller than she is: they're the ones that didn't come out right)
    W, L, R, RD, D, X, G, GD = '#b9c9e8', '#8fa4d2', '#a84a6c', '#74324f', '#44568f', '#2b3663', '#d39a62', '#8a6248'
    p = Draw(w, h, 1); c = w // 2 - 1
    p.shape([(1, h - 1), (3, h - b - 1), (w - 4, h - b - 1), (w - 2, h - 1)], W); p.fill([(c + 3, h - b), (w - 5, h - b), (w - 3, h - 2), (c + 4, h - 2)], L); p.box(2, h - 4, w - 4, 1, L); p.box(3, h - b, w - 7, 1, L); p.dots(K, (c - 2, h - b + 4), (c - 2, h - b + 8))
    y = h - b - 12; r = (6, 5, 7, 6)[n]
    p.shape([(c - r, y + 7), (c - r + 1, y + 3), (c - 2, y + 1), (c + 2, y + 1), (c + r - 1, y + 3), (c + r, y + 7), (c + r - 2, y + 11), (c - r + 2, y + 11)], W); p.fill([(c + 2, y + 2), (c + r - 1, y + 4), (c + r, y + 7), (c + r - 2, y + 10), (c + 2, y + 10)], L)
    p.dots(K, (c - 3, y + 5), (c, y + 5)); p.box(c - r - 2, y + 7, 5, 1, G); p.box(c - r - 1, y + 8, 4, 1, GD)
    if n == 0:
        p.slab(c - 6, y - 1, 13, 3, X); p.slab(c - 4, y - 7, 9, 7, D); p.box(c - 3, y - 2, 7, 1, R)
    elif n == 1:
        p.box(c - 5, y + 11, 11, 2, R); p.box(c + 3, y + 13, 3, 7, RD); p.path([(c - 3, y + 1), (c - 5, y - 5)], WO); p.path([(c - 4, y - 2), (c - 7, y - 3)], WO); p.path([(c + 2, y + 1), (c + 4, y - 5)], WO)
    elif n == 2:
        p.shape([(c - 5, y + 1), (c - 4, y - 3), (c, y - 5), (c + 4, y - 3), (c + 5, y + 1)], R); p.box(c - 6, y + 1, 13, 2, W); p.box(c - 1, y - 6, 3, 2, W)
    else:
        tag(p, c + 1, h - 7)
    a = p.p.im.load(); at = lambda x, y: 0 <= x < p.w and 0 <= y < p.h and a[x, y][3] > 0
    for x, y in [(x, y) for y in range(p.h) for x in range(p.w) if at(x, y) and a[x, y] == c_(K) and not (at(x - 1, y) and at(x + 1, y) and at(x, y - 1) and at(x, y + 1))]:
        a[x, y] = c_('#2f3f70')
    return p


def pine(n):
    """Firs, a long way back, with the snow still on them. One's a stump somebody's fond of."""
    p = Draw((50, 40, 58)[n], (84, 64, 70)[n], 1); c = p.w // 2; F, FD = '#2f4f74', '#213a5a'
    p.box(c - 2, p.h - 10, 5, 10, X); tiers = ((4, 18, 32, 48, 72), (3, 17, 34, 55), (6, 24, 58))[n]; half = ((8, 13, 18, 23), (8, 13, 18), (16, 27))[n]
    for i in range(len(half) - 1, -1, -1):
        a, b, r = max(0, tiers[i] - 4), tiers[i + 1], half[i]
        p.fill([(c, a), (c + r, b), (c + r - 5, b + 3), (c, b), (c - r + 5, b + 3), (c - r, b)], F); p.fill([(c + 1, a + 2), (c + r, b), (c + r - 5, b + 3), (c + 3, b)], FD)
        p.fill([(c, a), (c - r + 2, b - 3), (c - r // 2, b - 6), (c - 1, a + 8)], '#6f8fb4')
    return p


def dial(on):
    """The heating. It has three marks on it, and everybody only knows two."""
    p = Draw(18, 32, 1); p.slab(7, 16, 4, 14, D); p.box(8, 17, 1, 12, M); p.slab(4, 28, 10, 4, X); p.box(5, 28, 8, 1, M)
    p.shape([(5, 1), (12, 1), (16, 5), (16, 12), (12, 16), (5, 16), (1, 12), (1, 5)], W); p.shape([(6, 3), (11, 3), (14, 6), (14, 11), (11, 14), (6, 14), (3, 11), (3, 6)], RD if on else D, line=L)
    p.box(4, 5, 2, 2, I); p.box(8, 3, 2, 2, G); p.box(12, 5, 2, 2, R if not on else '#ff9db0')
    if on:
        p.path([(8, 9), (12, 6)], W); p.path([(8, 10), (12, 7)], W)
    else:
        p.path([(9, 9), (5, 6)], W); p.path([(9, 10), (5, 7)], W)
    p.box(8, 9, 2, 2, K); return p


def sledge():
    """Him, on a small red sledge, with the string he'd want to hold on to."""
    p = Draw(28, 34, 1); p.path(curve([(3, 28), (1, 32), (6, 33), (22, 33), (26, 30)], 6), GD); p.box(6, 28, 2, 5, D); p.box(19, 28, 2, 5, D); p.slab(3, 25, 22, 5, R); p.box(4, 26, 20, 1, '#f08aa0')
    p.path([(6, 12), (8, 4), (14, 1), (20, 4), (22, 12)], L); p.box(12, 0, 5, 2, WO)
    p.shape([(5, 11), (23, 11), (21, 23), (18, 26), (10, 26), (7, 23)], M); p.fill([(18, 12), (23, 12), (21, 23), (18, 26), (16, 26)], D); p.shape([(5, 11), (8, 9), (20, 9), (23, 11), (20, 13), (8, 13)], I); p.fill([(8, 11), (19, 11), (18, 12), (10, 12)], W); p.box(8, 15, 1, 7, L); tag(p, 11, 17); return p


def heap(n):
    """Snow somebody has shovelled into a heap, and what's stuck in it."""
    p = Draw(16, 20, 1)
    p.shape([[(1, 19), (1, 14), (4, 8), (8, 5), (12, 9), (15, 15), (14, 19)], [(1, 19), (2, 12), (6, 9), (10, 7), (14, 11), (15, 19)], [(1, 19), (1, 13), (5, 6), (10, 8), (14, 13), (15, 19)]][n], W)
    p.fill([(10, 10), (13, 13), (14, 18), (8, 18)], L); p.box(3, 17, 11, 2, L)
    if n == 0:
        p.box(8, 1, 1, 7, WO); p.box(6, 0, 5, 2, R)
    elif n == 1:
        mitten(p, 7, 3)
    else:
        carrot(p, 6, 3)
    return p


def stool():
    """The chair next to somebody. It's had nobody on it for a while, and it shows."""
    p = Draw(18, 26, 1); p.slab(3, 0, 12, 10, R); p.box(5, 2, 8, 1, '#f08aa0'); p.box(4, 9, 2, 5, D); p.box(12, 9, 2, 5, D); p.slab(1, 13, 16, 5, R); p.fill([(2, 13), (5, 10), (13, 11), (16, 13)], W); p.box(2, 14, 14, 1, L)
    for x in (2, 13):
        p.slab(x, 18, 3, 8, D)
    return p


def sunk():
    """What she's standing in, when it's her."""
    p = Draw(74, 15, 1); p.shape([(1, 8), (6, 3), (18, 4), (30, 2), (48, 4), (62, 2), (72, 7), (70, 12), (54, 14), (34, 13), (14, 14), (4, 12)], '#4a78b8', line='#35599a')
    for x, y, w in ((8, 6, 10), (24, 5, 14), (46, 6, 12), (14, 10, 16), (40, 10, 18)):
        p.box(x, y, w, 1, '#8fc3e6')
    p.slab(20, 6, 5, 4, I); p.slab(58, 7, 4, 3, I); return p


def slopesign():
    """An arrow, and the same arrow, and the same arrow."""
    p = Draw(30, 34, 1); p.slab(13, 20, 4, 14, WO); p.slab(1, 2, 28, 19, L); p.box(2, 19, 26, 1, M)
    for x in (5, 12, 19):
        p.path([(x, 7), (x + 4, 11), (x, 15)], R); p.path([(x + 1, 7), (x + 5, 11), (x + 1, 15)], R)
    return p


def sleigh():
    """The delivery itself: it's bigger than the hill."""
    p = Draw(84, 58, 1); p.path(curve([(3, 38), (1, 46), (8, 54), (30, 55), (74, 55), (80, 50)], 8), G); p.path(curve([(4, 38), (2, 46), (9, 55), (30, 56), (74, 56), (81, 50)], 8), GD)
    for x in (18, 40, 62):
        p.box(x, 46, 3, 9, D)
    p.slab(24, 12, 22, 24, L); p.box(34, 13, 2, 22, R); p.box(25, 22, 20, 2, R); p.slab(42, 4, 18, 32, M); p.box(43, 5, 16, 1, L); p.box(50, 5, 2, 30, G); p.slab(56, 18, 18, 18, W); p.box(57, 26, 16, 2, R); tag(p, 28, 28)
    p.shape([(30, 13), (32, 8), (35, 12), (38, 8), (40, 13)], R, line=RD)
    p.shape([(6, 30), (4, 22), (10, 20), (16, 32), (70, 32), (74, 22), (80, 21), (79, 40), (72, 47), (14, 47), (8, 42)], R); p.path([(10, 21), (17, 33), (70, 33)], '#f08aa0'); p.box(14, 43, 58, 3, RD); p.box(20, 38, 46, 1, G); return p


def tyre():
    """What people come down the hill on. One at a time."""
    p = Draw(32, 32, 1); at = [(16 + 14 * math.cos(a * .26), 16 + 14 * math.sin(a * .26)) for a in range(24)]; p.shape(at, D); p.path(at[12:19], M); p.shape([(16 + 6 * math.cos(a * .52), 16 + 6 * math.sin(a * .52)) for a in range(12)], K); p.box(3, 15, 6, 3, R); p.box(23, 15, 6, 3, R); p.box(14, 2, 4, 6, W); return p


def light(on):
    """A traffic light a good deal taller than any traffic."""
    p = Draw(34, 82, 1); p.slab(13, 40, 7, 42, D); p.box(14, 41, 2, 40, M); p.slab(8, 76, 17, 6, X); p.slab(4, 3, 25, 41, BD); p.box(5, 4, 23, 1, B); p.box(5, 5, 2, 38, B)
    for y, col, dim in ((7, R, '#4a2744'), (25, '#8fe0a8', '#21484a')):
        lit = (col == R) != on
        for j in range(-8, 9):
            for i in range(-8, 9):
                if i * i + j * j <= 66: p.box(16 + i, y + 7 + j, 1, 1, K if i * i + j * j > 50 else col if lit else dim)
        # one stands, the other one still stands
        p.box(14, y + 3, 3, 3, W if lit else BD); p.box(13, y + 7, 5, 5, W if lit else BD)
    p.shape([(2, 4), (7, 0), (26, 0), (31, 4)], W); return p


def shack():
    """For fishing. It says so, at arm's length."""
    p = Draw(52, 58, 1); p.slab(6, 20, 38, 38, WO); p.box(7, 21, 36, 1, WL)
    for x in (14, 22, 30, 38):
        p.box(x, 22, 1, 35, WD)
    p.shape([(1, 22), (22, 3), (28, 3), (49, 22), (45, 25), (5, 25)], W); p.fill([(28, 4), (48, 22), (44, 24), (26, 24)], L); p.slab(33, 0, 6, 12, D)
    p.slab(11, 32, 14, 26, WD); p.box(21, 45, 2, 2, G); p.slab(29, 32, 11, 10, G); p.box(34, 33, 1, 8, WD); p.box(30, 36, 9, 1, WD); p.slab(27, 46, 15, 7, L); p.path([(30, 49), (37, 49)], D); p.box(38, 48, 2, 3, D); return p


def boat():
    p = Draw(66, 34, 1); p.path([(36, 14), (60, 1)], WO); p.path([(36, 15), (60, 2)], WL); p.slab(58, 0, 6, 5, WL)
    p.shape([(2, 11), (9, 15), (52, 15), (62, 9), (57, 25), (50, 31), (13, 31), (6, 24)], R); p.path([(3, 12), (9, 16), (52, 16), (61, 10)], '#f08aa0'); p.box(9, 21, 48, 2, W); p.fill([(9, 26), (54, 26), (50, 30), (13, 30)], RD); p.box(17, 12, 6, 4, WO); p.box(40, 12, 6, 4, WO)
    p.fill([(1, 33), (6, 28), (14, 31), (24, 28), (36, 31), (47, 28), (57, 31), (64, 33)], I); p.path([(6, 28), (14, 31), (24, 28), (36, 31), (47, 28), (57, 31)], W); return p


def cottage():
    """Hers. There's a light on."""
    p = Draw(60, 62, 1); p.slab(41, 4, 8, 20, RD); p.box(40, 3, 10, 3, W); p.slab(7, 28, 45, 33, '#b07a96'); p.box(8, 29, 43, 1, '#d8a6b8'); p.box(42, 30, 9, 30, '#8c5a7c')
    p.shape([(1, 31), (20, 9), (39, 9), (58, 31), (54, 35), (47, 32), (40, 36), (31, 32), (22, 36), (13, 32), (5, 35)], W); p.fill([(37, 10), (57, 31), (47, 31), (32, 10)], L)
    p.shape([(23, 60), (23, 45), (26, 41), (32, 41), (35, 45), (35, 60)], R); p.box(32, 51, 2, 2, G); p.slab(11, 41, 10, 10, G); p.box(15, 42, 2, 8, WD); p.slab(38, 41, 10, 10, G); p.box(42, 42, 2, 8, WD); p.box(12, 42, 3, 3, '#fff0d8'); p.box(39, 42, 3, 3, '#fff0d8'); return p


def judges():
    """Three snowmen who gave it a nine, a nine, and three feet."""
    p = Draw(88, 44, 1); p.slab(1, 28, 86, 16, B); p.box(2, 29, 84, 1, BL)
    for x in range(6, 84, 12):
        p.shape([(x, 30), (x + 5, 38), (x + 10, 30)], R if x // 12 % 2 else W, line=None)
    for i, (x, y) in enumerate(((14, 14), (42, 10), (70, 15))):
        p.shape([(x - 8, 28), (x - 7, y + 4), (x - 3, y), (x + 4, y), (x + 8, y + 4), (x + 9, 28)], W); p.box(x + 4, y + 4, 4, 24 - y, L); p.dots(K, (x - 3, y + 5), (x + 1, y + 5)); p.box(x - 4, y + 7, 5, 1, G)
        if i == 0: tophat(p, x - 3, y - 5)
        if i == 1: p.shape([(x - 5, y + 1), (x, y - 6), (x + 6, y + 1)], R); p.box(x - 5, y + 1, 12, 2, W)
        if i == 2: p.path([(x - 3, y), (x - 7, y - 8)], WO); p.path([(x + 4, y), (x + 8, y - 8)], WO)
        q = x + 6; p.slab(q, y + 7, 11, 11, G); p.box(q + 4, y + 9, 3, 1, X); p.box(q + 6, y + 9, 1, 7, X)
        if i < 2: p.box(q + 3, y + 9, 1, 4, X); p.box(q + 4, y + 12, 2, 1, X)
        else: p.box(q + 4, y + 12, 3, 1, X); p.box(q + 4, y + 15, 3, 1, X)
    return p


def oldphoto():
    """A picture on an easel, and it's older than it looks."""
    p = Draw(42, 56, 1); p.path([(12, 30), (5, 54)], WO); p.path([(13, 30), (6, 54)], WL); p.path([(29, 30), (36, 54)], WO); p.path([(28, 30), (35, 54)], WL); p.box(6, 41, 30, 2, WO)
    p.slab(3, 2, 36, 40, W); p.slab(6, 5, 30, 29, '#c9a08f'); p.box(7, 27, 28, 6, '#ecd9c4')
    p.shape([(11, 30), (10, 25), (13, 21), (21, 21), (24, 25), (23, 30)], W, line=WD); p.shape([(12, 21), (11, 17), (14, 14), (20, 14), (22, 17), (21, 21)], W, line=WD); p.box(14, 17, 1, 1, K); p.box(17, 17, 1, 1, K); p.box(10, 18, 5, 1, G); p.box(12, 13, 10, 2, WD); p.box(14, 7, 6, 6, WD); p.box(12, 21, 10, 2, R)
    p.box(26, 13, 8, 17, WD); p.box(27, 14, 6, 3, W); p.box(10, 36, 18, 1, D); return p


def tent(n):
    """A tent, a round one, and one with a stove in it."""
    if n == 0:
        p = Draw(44, 40, 1); p.box(21, 0, 1, 6, WO); p.box(22, 0, 5, 3, R); p.shape([(2, 38), (12, 20), (21, 4), (31, 20), (41, 38)], M); p.fill([(21, 5), (31, 20), (40, 37), (28, 37), (23, 18)], D); p.path([(3, 37), (12, 20), (20, 6)], L); p.shape([(14, 38), (21, 17), (27, 38)], K); p.path([(3, 34), (0, 39)], WO); p.path([(40, 34), (43, 39)], WO); return p
    if n == 1:
        p = Draw(48, 34, 1); p.shape([(2, 32), (3, 20), (8, 10), (17, 3), (28, 3), (37, 10), (42, 20), (43, 32)], L); p.fill([(28, 4), (36, 10), (41, 20), (42, 31), (32, 31), (31, 15)], M)
        for a in (((3, 20), (42, 20)), ((8, 11), (37, 11)), ((15, 20), (15, 11)), ((32, 20), (32, 11)), ((22, 11), (22, 3)), ((9, 31), (9, 20)), ((37, 31), (37, 20))):
            p.path(list(a), M)
        p.shape([(13, 33), (13, 22), (18, 16), (26, 16), (31, 22), (31, 33)], W); p.shape([(17, 33), (17, 24), (20, 20), (25, 20), (28, 24), (28, 33)], G); p.box(18, 29, 9, 4, '#fff0d8'); return p
    # a round one for camping, with a window and a pipe
    p = Draw(56, 42, 1); p.slab(43, 3, 5, 22, D); p.box(42, 1, 7, 3, M)
    p.shape([(2, 40), (5, 24), (13, 12), (24, 6), (32, 6), (43, 12), (50, 24), (53, 40)], R); p.fill([(32, 7), (42, 12), (49, 24), (52, 39), (40, 39), (38, 20)], RD); p.path(curve([(3, 38), (8, 22), (25, 7)], 8), '#f08aa0')
    p.path(curve([(27, 6), (16, 18), (13, 40)], 8), W); p.path(curve([(29, 6), (40, 18), (43, 40)], 8), W); p.shape([(18, 41), (19, 28), (24, 20), (32, 20), (37, 28), (38, 41)], K, line=W); p.fill([(20, 40), (21, 29), (25, 22), (27, 26), (24, 40)], G); p.path([(3, 34), (0, 41)], WO); p.path([(52, 34), (55, 41)], WO); return p


def ship():
    """He came in this. It's still nine hundred years ago, in there."""
    p = Draw(150, 92, 1); H, HD, HL = '#5b4f7e', '#3d3560', '#8a7cab'
    p.slab(66, 6, 5, 58, H); p.slab(38, 9, 62, 4, HL)
    p.shape([(41, 13), (97, 13), (101, 30), (98, 47), (84, 44), (69, 48), (54, 44), (41, 47), (37, 30)], '#8fa3cf')
    for x in (47, 62, 77, 91):
        p.fill([(x, 14), (x + 7, 14), (x + 9, 30), (x + 7, 44), (x, 45), (x + 1, 30)], '#a8566f')
    # the front of it looks back at you
    p.shape([(8, 60), (13, 46), (13, 32), (9, 26), (2, 27), (1, 22), (8, 16), (16, 15), (23, 21), (25, 34), (24, 50), (32, 60)], H); p.path([(9, 17), (16, 16), (22, 21), (24, 34)], HL); p.box(10, 20, 3, 3, G); p.path([(16, 15), (20, 9), (24, 10)], HL); p.path([(2, 25), (9, 25)], HD)
    p.shape([(122, 60), (130, 47), (132, 32), (127, 24), (131, 18), (138, 20), (142, 30), (140, 48), (134, 62)], H)
    p.shape([(5, 58), (24, 63), (118, 63), (137, 57), (131, 76), (118, 89), (30, 89), (14, 76)], H); p.path([(6, 59), (24, 64), (118, 64), (136, 58)], HL); p.path([(11, 70), (28, 74), (118, 74), (133, 69)], HD); p.path([(17, 79), (30, 82), (118, 82), (127, 79)], HD)
    for i, x in enumerate((36, 53, 70, 87, 104)):
        q = [(x + 7 * math.cos(a * .45), 65 + 7 * math.sin(a * .45)) for a in range(14)]; p.shape(q, (R, G, M, R, D)[i]); p.box(x - 1, 64, 3, 3, W)
    for x, y, h in ((44, 13, 8), (58, 13, 5), (82, 13, 10), (94, 13, 6), (22, 63, 7), (62, 74, 6), (110, 64, 9)):
        p.fill([(x, y), (x + 4, y), (x + 2, y + h)], W)
    return p


def lockers():
    """One each, and one that's breathing."""
    p = Draw(74, 58, 1); tall = (44, 44, 52, 38, 44); x = 1
    for i, (w, col, light) in enumerate(((13, L, W), (13, M, L), (16, R, '#f08aa0'), (15, L, W), (14, M, L))):
        h = tall[i]; y = 56 - h; p.slab(x, y, w + 1, h, col); p.box(x + 1, y + 1, w - 1, 1, light); p.box(x + 1, y + 1, 1, h - 2, light)
        if i == 2:
            p.slab(x + 2, y + 5, w - 3, h - 9, K); p.box(x + 3, y + 10, w - 5, 1, D); mitten(p, x + 5, y + 12); p.shape([(x + w - 1, y + 3), (x + w + 5, y + 6), (x + w + 5, y + h - 1), (x + w - 1, y + h - 4)], RD)
        else:
            for a in (5, 8):
                p.box(x + 3, y + a, w - 5, 1, X)
            p.box(x + w - 3, y + 20, 1, 4, X); p.slab(x + 2, y + 13, w - 5, 5, G)
        p.slab(x + 2, 54, 4, 4, X); x += w
    p.slab(42, 11, 11, 8, WO); p.box(3, 9, 9, 3, W); p.box(5, 8, 5, 1, W); mitten(p, 16, 46); return p


def hatch():
    """Where dinner would come out: a counter, a shutter, and today's menu over it."""
    p = Draw(76, 62, 1); p.slab(3, 20, 70, 42, WO); p.box(4, 21, 68, 1, WL); p.slab(9, 24, 58, 20, K); p.box(10, 25, 56, 7, L); p.box(10, 27, 56, 1, M); p.box(10, 30, 56, 1, M); p.box(10, 32, 56, 1, D)
    p.slab(1, 42, 74, 6, W); p.box(2, 45, 72, 2, L)
    for x in (9, 27, 45, 62):
        p.slab(x, 49, 9, 11, WD)
    p.box(12, 38, 12, 1, M); p.shape([(13, 42), (14, 36), (19, 34), (24, 36), (25, 42)], M); p.box(18, 32, 3, 3, G); p.slab(31, 36, 7, 7, I); p.slab(40, 36, 7, 7, I); p.slab(35, 31, 7, 7, I); p.slab(56, 33, 5, 10, R); p.box(57, 31, 3, 3, W)
    p.slab(14, 1, 46, 18, X, line=WO); p.box(18, 4, 14, 1, W); p.box(18, 7, 10, 1, L); p.box(18, 11, 18, 1, L); p.box(18, 14, 13, 1, L); p.box(17, 12, 21, 1, R); p.slab(46, 5, 9, 9, I); return p


def boiler():
    """It hasn't been on for years, and it takes up the whole room about it."""
    p = Draw(82, 78, 1); p.slab(56, 9, 10, 22, D); p.box(57, 10, 2, 20, M); p.slab(54, 7, 14, 5, M)
    p.path([(12, 30), (12, 12), (40, 12)], M)
    p.slab(8, 12, 7, 60, D); p.box(9, 13, 2, 58, M); p.slab(8, 8, 32, 7, D); p.box(9, 9, 30, 2, M); p.slab(33, 8, 7, 12, D); p.box(34, 9, 2, 10, M); p.slab(66, 46, 14, 7, D); p.slab(74, 46, 7, 28, D); p.box(75, 47, 2, 26, M)
    p.shape([(20, 70), (20, 26), (27, 17), (60, 17), (67, 26), (67, 70)], RD); p.path([(21, 27), (28, 18), (59, 18)], '#f08aa0'); p.box(21, 28, 3, 41, R); p.box(20, 32, 47, 2, X); p.box(20, 60, 47, 2, X)
    p.shape([(33, 46), (33, 39), (37, 35), (49, 35), (53, 39), (53, 52), (49, 56), (37, 56), (33, 52)], K, line=G)
    for x in (37, 42, 47):
        p.box(x, 38, 2, 16, D)
    for x in (27, 59):
        p.shape([(x - 4, 26), (x, 22), (x + 4, 26), (x, 30)], W); p.path([(x, 26), (x + 2, 24)], R)
    p.slab(24, 69, 9, 9, X); p.slab(54, 69, 9, 9, X); p.slab(1, 32, 21, 6, R); p.box(9, 30, 4, 10, RD); p.shape([(38, 77), (38, 73), (42, 71), (52, 71), (55, 73), (55, 77)], M); p.box(42, 72, 9, 1, L); return p


def teapot():
    """Tea at four. It'd do four hundred."""
    p = Draw(92, 64, 1); p.slab(14, 56, 62, 7, WO); p.box(15, 57, 60, 1, WL); p.slab(18, 61, 5, 3, WD); p.slab(67, 61, 5, 3, WD)
    p.shape([(68, 40), (76, 34), (79, 20), (88, 15), (90, 19), (85, 24), (83, 38), (72, 50)], L); p.limb([(20, 26), (6, 24), (5, 40), (20, 46)], 5, 5, (L, M))
    p.shape([(17, 50), (14, 38), (18, 24), (28, 16), (60, 16), (70, 24), (74, 38), (71, 50), (62, 56), (26, 56)], W); p.fill([(60, 17), (69, 24), (73, 38), (70, 50), (62, 55), (52, 55), (62, 40)], L)
    p.shape([(26, 17), (30, 10), (58, 10), (62, 17)], R); p.shape([(40, 10), (40, 5), (43, 3), (46, 3), (49, 5), (49, 10)], G); p.box(20, 30, 44, 3, R)
    for x in (24, 36, 48, 60):
        p.shape([(x, 40), (x + 3, 37), (x + 6, 40), (x + 3, 46)], M, line=None)
    p.box(21, 24, 2, 5, W); return p


def bunk(n):
    """Their own beds: one made, one slept in, one that's a hammock."""
    if n == 2:
        p = Draw(56, 44, 1); p.slab(2, 2, 4, 42, WO); p.slab(50, 2, 4, 42, WO); p.path([(5, 7), (12, 17)], W); p.path([(50, 7), (43, 17)], W)
        p.shape([(8, 14), (16, 24), (28, 28), (40, 24), (48, 14), (47, 26), (39, 35), (28, 38), (17, 35), (9, 26)], G); p.path([(9, 26), (17, 34), (28, 37), (39, 34), (47, 26)], GD); p.shape([(12, 17), (17, 13), (24, 17), (23, 23), (16, 22)], W); p.path([(28, 28), (28, 37)], GD); return p
    p = Draw(34, 50, 1); a, b, s = ((R, RD, '#f0a8b8'), (B, BD, BL))[n]
    p.shape([(2, 24), (2, 9), (8, 3), (13, 5), (16, 1), (20, 5), (25, 3), (31, 9), (31, 24)], (WO, D)[n]); p.path([(3, 10), (8, 4)], (WL, M)[n])
    p.slab(2, 16, 30, 29, W); p.shape([(7, 14), (10, 11), (23, 11), (26, 14), (26, 20), (23, 22), (10, 22), (7, 20)], W); p.box(10, 20, 14, 1, L)
    if n == 0:
        p.slab(2, 25, 30, 20, a); p.box(3, 26, 28, 2, s); p.box(3, 33, 28, 2, W); p.box(3, 39, 28, 2, b); p.box(12, 27, 2, 17, b); p.box(21, 27, 2, 17, b)
    else:
        p.shape([(2, 44), (2, 31), (9, 28), (15, 32), (22, 26), (31, 24), (31, 44)], a); p.path([(3, 31), (9, 29), (15, 33), (22, 27), (30, 25)], s); p.path([(12, 34), (10, 43)], b); p.path([(23, 30), (21, 43)], b); p.box(27, 12, 3, 3, R)
    p.shape([(2, 49), (2, 42), (31, 42), (31, 49)], (WO, D)[n]); p.path([(3, 43), (30, 43)], (WL, M)[n]); return p


def moon():
    """A night light. It's the only moon they've got."""
    p = Draw(34, 50, 1)
    for y in range(0, 14, 3):
        p.box(17, y, 1, 2, D)
    p.shape([(20, 14), (11, 18), (6, 27), (8, 38), (16, 46), (26, 46), (31, 42), (22, 40), (17, 33), (17, 24), (22, 17), (27, 15)], G); p.path([(19, 15), (12, 19), (7, 27)], '#fff0d8'); p.box(12, 27, 2, 1, WD); p.box(11, 28, 1, 1, WD); p.box(14, 28, 1, 1, WD); p.fill([(29, 24), (30, 27), (33, 27), (31, 29), (32, 32), (29, 30), (26, 32), (27, 29), (25, 27), (28, 27)], '#fff0d8'); return p


def washing():
    """The whole staff's washing, pegged three feet apart where there was room."""
    p = Draw(128, 60, 1); p.slab(1, 2, 5, 58, WO); p.slab(122, 2, 5, 58, WO); p.path(curve([(4, 6), (64, 12), (123, 6)], 10), W)
    p.shape([(11, 9), (15, 8), (18, 11), (22, 11), (25, 8), (29, 9), (33, 18), (28, 20), (27, 16), (27, 33), (28, 52), (22, 52), (20, 36), (18, 52), (12, 52), (13, 33), (13, 16), (12, 20), (7, 18)], R); p.box(20, 14, 1, 19, RD); p.dots(W, (20, 15), (20, 20), (20, 25), (20, 30)); p.box(13, 49, 5, 3, W); p.box(23, 49, 5, 3, W)
    p.shape([(39, 10), (47, 10), (47, 27), (44, 33), (37, 33), (36, 28), (40, 25)], G); p.box(40, 11, 7, 3, W); p.shape([(51, 11), (59, 11), (59, 25), (55, 30), (49, 30), (48, 26), (51, 23)], M); p.box(52, 12, 7, 3, W)
    p.shape([(64, 11), (92, 9), (93, 44), (87, 41), (78, 45), (70, 42), (63, 44)], W); p.path([(72, 12), (71, 41)], L); p.path([(84, 11), (85, 40)], L); p.slab(74, 22, 9, 9, L); p.box(76, 25, 5, 1, R)
    p.shape([(98, 9), (117, 7), (116, 17), (99, 18)], B); p.box(100, 11, 15, 2, BL); p.shape([(103, 18), (106, 18), (107, 44), (102, 44)], B); mitten(p, 111, 18, L, D)
    for x, y in ((14, 6), (26, 6), (41, 8), (45, 8), (53, 9), (57, 9), (66, 9), (90, 7), (100, 6), (115, 5)):
        p.box(x, y, 1, 4, WL)
    return p


def frame(n):
    """Doors, propped open, and no wall: a square one, a round-topped one and one with a porthole."""
    if n == 1:
        p = Draw(44, 58, 1); p.shape([(1, 57), (1, 20), (6, 8), (15, 2), (27, 2), (36, 8), (41, 20), (41, 57)], WO); p.path([(2, 20), (7, 9), (15, 3), (27, 3)], WL)
        for y in range(8, 58):
            for x in range(7, 36):
                if ((x - 21) / 14.5) ** 2 + (max(0, 22 - y) / 14.5) ** 2 <= 1: p.p.im.putpixel((x, y), CLEAR)
        p.shape([(29, 14), (35, 21), (35, 55), (29, 51)], R); p.box(30, 33, 1, 3, G); p.box(18, 3, 7, 4, W); return p
    p = Draw(44, 56, 1); a, b = ((WO, WL), None, (M, L))[n]
    p.slab(1, 2, 42, 7, a); p.box(2, 3, 40, 1, b); p.slab(1, 7, 6, 49, a); p.slab(37, 7, 6, 49, a); p.box(2, 9, 1, 45, b)
    p.shape([(30, 9), (37, 8), (37, 54), (30, 50)], (B, 0, G)[n]); p.box(31, 30, 1, 3, W)
    if n == 0: p.slab(12, 0, 18, 7, W); p.box(15, 3, 12, 1, D); p.box(32, 14, 3, 10, BD); p.box(32, 36, 3, 9, BD)
    else: p.shape([(31, 19), (34, 16), (36, 19), (36, 24), (34, 27), (31, 24)], I); p.shape([(17, 4), (17, 0), (26, 0), (26, 4), (24, 7), (19, 7)], R)
    return p


def post(n):
    """Which way to go, for anybody who'd rather be told."""
    p = Draw(30, 32, 1); p.slab(13, 3, 4, 29, WO); p.box(14, 4, 1, 27, WL); a, b = ((B, BL), (R, '#f08aa0'))[n]
    q = [(1, 11), (6, 6), (27, 6), (27, 16), (6, 16)]; q = q if n else [(29 - x, y) for x, y in q]
    p.shape(q, a); p.box(7 if n else 3, 7, 19, 1, b); p.box(9, 10, 12, 1, W); p.box(9, 12, 8, 1, W); p.fill([(10, 5), (12, 2), (18, 2), (20, 5)], W); return p


def poster():
    p = Draw(40, 50, 1); p.slab(17, 34, 5, 16, D); p.slab(1, 1, 38, 34, W); p.box(2, 2, 36, 7, R); p.box(6, 4, 28, 2, W); p.box(8, 14, 6, 14, B); p.box(9, 11, 4, 3, B); p.box(26, 14, 6, 14, B); p.box(27, 11, 4, 3, B); p.path([(16, 20), (24, 20)], R); p.dots(R, (17, 19), (17, 21), (23, 19), (23, 21)); p.box(14, 30, 12, 1, D); return p


ALL = dict(Booth=booth, Nine=bignine, Bags=bags, Jar=jar, FishRail=fishrail, Caution=caution, Portrait=portrait, Sign2=sign2, Sleigh=sleigh, Shack=shack, Boat=boat, Cottage=cottage, Judges=judges,
    OldPhoto=oldphoto, Ship=ship, Hatch=hatch, Teapot=teapot, Moon=moon, DialOff=lambda: dial(False), DialOn=lambda: dial(True), Sledge=sledge, Slopesign=slopesign, Stool=stool, Sunk=sunk, Tyre=tyre, Washing=washing, Poster=poster, Lift2=lifted, Pipes=pipes, Stove=stove, LightRed=lambda: light(False), LightGreen=lambda: light(True),
    Thermometer=thermometer, Door=door, Turnstile=turnstile, Sign=sign, Lamp=lamp, Heart=heart, Lift=lift, WarmBack=warmback, Curtain=curtain, Crane=crane, Drift=drift, Crate=crate, Ring=ring, CurtainLow=lambda: curtain(False),
    IceWall=icewall, Crack=crack, ChestShut=lambda: chest(True), ChestOpen=lambda: chest(False), MarkOff=lambda: mark(False), MarkOn=lambda: mark(True), Heights=heights, HatStand=hatstand,
    Dresser=dresser, Armchair=armchair, Bucket=bucket, Works=works, PhotoBoard=photoboard, Table=table, Lockers=lockers, Boiler=boiler, Dryer=dryer,
    WrapSeat=wrap_seat, WrapTable=wrap_table, WrapBed=wrap_bed, WrapClock=wrap_clock, WrapChest=wrap_chest, WrapBooks=wrap_books, WrapLamp=wrap_lamp, WrapOther=wrap_other)
for name, f, n in (('Rack', rack, 5), ('Bay', bay, 3), ('Block', block, 4), ('Square', square, 4), ('Bit', bit, 7), ('Fan', fan, 6), ('Tent', tent, 3), ('Heap', heap, 3), ('Bunk', bunk, 3), ('Pine', pine, 3), ('Post', post, 2), ('Frame', frame, 3), ('Far', flake, 3), ('Puff', puff, 2)):
    for i in range(n):
        ALL[f'{name}{i}'] = lambda f=f, i=i: f(i)


# what isn't a thing with a light and a dark side
FLAT = ('Sunk', 'Poster', 'Sign', 'Drift', 'Ring', 'Far', 'Puff', 'Heart', 'Crack', 'Save', 'Mark', 'Bit', 'Block', 'Pine', 'Curtain', 'IceWall')


def shaded(im):
    """Three tones to anything big enough to have them: lighter along the top, darker underneath and down the far side."""
    a, w, h = im.load(), *im.size; o = im.copy(); b = o.load()
    def run(x, y, i, j):
        n = 0
        while 0 <= x + i * (n + 1) < w and 0 <= y + j * (n + 1) < h and a[x + i * (n + 1), y + j * (n + 1)] == a[x, y]:
            n += 1
        return n
    dark = {c(K), c(X), c('#0a0c18')}
    for y in range(h):
        for x in range(w):
            q = a[x, y]
            if q[3] < 255 or q in dark or sum(q[:3]) < 170:
                continue
            up, down, left, right = run(x, y, 0, -1), run(x, y, 0, 1), run(x, y, -1, 0), run(x, y, 1, 0); tall, wide = up + down + 1, left + right + 1
            if tall < 5 or wide < 5:
                continue
            under, side, top = down < max(1, tall // 5), wide > 7 and right < max(1, wide // 6), up == 0 and sum(q[:3]) < 700
            to, much = ((30, 34, 96), .3 if under and side else .2) if under or side else ((255, 246, 240), .3) if top else (None, 0)
            if to:
                b[x, y] = tuple(round(u + (v - u) * much) for u, v in zip(q, to)) + (255,)
    return o


if __name__ == '__main__':
    art = {n: f().p.im if n.startswith(FLAT) else shaded(f().p.im) for n, f in ALL.items()}
    if len(sys.argv) > 1:
        o = Image.new('RGBA', (330, 1100), (10, 12, 24, 255)); x = y = 4; tall = 0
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
