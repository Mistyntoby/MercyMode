"""
One room at two pixel sizes, for picking from: everything here is drawn in the player's own pixels (1.5 map pixels each) and
can be drawn half as fine again (k = 1.5: a map pixel to a pixel), the same size either way.
  python3 tools/art/look_test.py out_dir
"""
import math, os, random, sys
from darkart import *
W, L, M, D, X = '#efe6ff', '#c3b0f7', '#957ae0', '#604c99', '#3a2f62'
R, RD = '#d08cc0', '#8d5588'
G, GD = '#e6b890', '#94687a'
K = '#120c22'
LINE, FAINT = '#7f6cbb', '#40356c'
FLOOR, FLOOR2, UNDER, UNDER2 = '#7a72ab', '#8e85c0', '#4c4479', '#2b264a'


class Draw:
    """A picture in the player's pixels, at k times as many."""
    def __init__(s, w, h, k):
        s.k, s.w, s.h = k, w, h
        s.p = Pix(math.ceil(w * k), math.ceil(h * k))

    def q(s, v):
        return int(math.floor(v * s.k + .5))

    def pts(s, pts):
        return [(int(math.floor((x + .5) * s.k)), int(math.floor((y + .5) * s.k))) for x, y in pts] if s.k > 1 else [(int(x), int(y)) for x, y in pts]

    def box(s, x, y, w, h, col):
        x0, y0 = s.q(x), s.q(y)
        s.p.rect(x0, y0, max(1, s.q(x + w) - x0), max(1, s.q(y + h) - y0), col)

    def fill(s, pts, col, bend=False):
        s.p.poly(s.pts(curve(list(pts) + [pts[0]], 8) if bend else pts), col)

    def shape(s, pts, col, line=K, top=None, bend=False):
        """One tone with a line round it; the line is lighter where light falls."""
        q = Pix(s.p.w, s.p.h)
        q.poly(s.pts(curve(list(pts) + [pts[0]], 8)) if bend else s.pts(pts), col)
        src = q.im.copy()
        on = lambda x, y: 0 <= x < q.w and 0 <= y < q.h and src.getpixel((x, y))[3] > 0
        if line:
            for y in range(q.h):
                for x in range(q.w):
                    if not on(x, y):
                        if on(x, y - 1) or on(x + 1, y) or on(x - 1, y):
                            q.dot(x, y, line)
                        elif on(x, y + 1):
                            q.dot(x, y, top or line)
        s.p.im.alpha_composite(q.im)

    def slab(s, x, y, w, h, col, line=K, top=None):
        s.shape([(x + 1, y + 1), (x + w - 2, y + 1), (x + w - 2, y + h - 2), (x + 1, y + h - 2)], col, line, top) if s.k == 1 else s._slab(x, y, w, h, col, line, top)

    def _slab(s, x, y, w, h, col, line, top):
        x0, y0, x1, y1 = s.q(x), s.q(y), s.q(x + w), s.q(y + h)
        s.p.rect(x0 + 1, y0, x1 - x0 - 2, 1, top or line); s.p.rect(x0 + 1, y1 - 1, x1 - x0 - 2, 1, line)
        s.p.rect(x0, y0 + 1, 1, y1 - y0 - 2, line); s.p.rect(x1 - 1, y0 + 1, 1, y1 - y0 - 2, line)
        s.p.rect(x0 + 1, y0 + 1, x1 - x0 - 2, y1 - y0 - 2, col)

    def dots(s, col, *at):
        for x, y in at:
            s.box(x, y, 1, 1, col)

    def path(s, pts, col, bend=False):
        s.p.line(s.pts(curve(pts, 8) if bend else pts), col)

    def limb(s, pts, w0, w1, cloth, line=K, dark=None):
        """A bent tube, light on its upper left, one hard shadow under it."""
        mask = Pix(s.p.w, s.p.h)
        c0 = [((x + .5) * s.k, (y + .5) * s.k) for x, y in curve(pts, 10)]
        def run(p, off, col, less=0):
            for i, (x, y) in enumerate(c0):
                r = (w0 + (w1 - w0) * i / max(1, len(c0) - 1)) * s.k / 2 - less
                for yy in range(int(y - r - 1), int(y + r + 2)):
                    for xx in range(int(x - r - 1), int(x + r + 2)):
                        if (xx + .5 - x - off[0]) ** 2 + (yy + .5 - y - off[1]) ** 2 <= r * r:
                            p.dot(xx, yy, col)
        run(mask, (0, 0), cloth[1])
        inner = Pix(s.p.w, s.p.h); run(inner, (-.9 * s.k, -1.1 * s.k), cloth[0])
        for y in range(mask.h):
            for x in range(mask.w):
                if mask.im.getpixel((x, y))[3] and inner.im.getpixel((x, y))[3]:
                    mask.im.putpixel((x, y), inner.im.getpixel((x, y)))
        if line:
            mask.outline(line)
        s.p.im.alpha_composite(mask.im)


def bed(k):
    p = Draw(28, 42, k)
    p.shape([(3, 18), (3, 8), (6, 5), (10, 3), (17, 3), (21, 5), (24, 8), (24, 18)], M, top=X)
    p.fill([(6, 18), (6, 10), (9, 7), (18, 7), (21, 10), (21, 18)], D); p.path([(6, 7), (10, 5), (17, 5), (21, 7)], L)
    p.dots(X, (11, 9), (16, 9), (13, 10), (14, 10))
    p.slab(1, 5, 5, 16, M); p.slab(22, 6, 5, 15, M); p.box(2, 6, 3, 1, L); p.box(23, 7, 3, 1, L)
    p.slab(2, 15, 24, 22, L)
    p.shape([(6, 13), (9, 12), (18, 12), (21, 13), (21, 18), (18, 19), (9, 19), (6, 18)], W, top=D); p.box(8, 17, 11, 1, L); p.box(13, 15, 2, 1, R)
    for i, (y, h, col) in enumerate(((21, 3, R), (24, 2, M), (26, 2, L), (28, 3, R), (31, 2, M))):
        for x in range(3, 25):
            p.box(x, y + (1 if 7 < x < 15 else 0), 1, h, col)
    p.path([(8, 23), (7, 27), (8, 31)], RD); p.path([(20, 27), (21, 32)], D)
    p.shape([(17, 20), (24, 20), (24, 26)], W, line=None)
    p.shape([(3, 40), (3, 35), (8, 33), (19, 33), (24, 35), (24, 40)], M, top=D); p.box(8, 36, 12, 2, D); p.path([(5, 35), (9, 34), (18, 34), (22, 35)], L)
    p.slab(1, 31, 5, 11, M); p.slab(22, 32, 5, 10, M); p.box(2, 32, 3, 1, L); p.box(23, 33, 3, 1, L)
    if k > 1:
        p.path([(12, 23), (12, 28)], RD); p.box(9, 14, 3, .6, L); p.box(2, 36, 3, .6, D); p.box(23, 37, 3, .6, D)
    return p


def clock(k):
    p = Draw(24, 48, k)
    p.shape([(3, 18), (3, 7), (7, 5), (9, 2), (11, 1), (13, 2), (15, 5), (20, 7), (20, 18)], M, top=X); p.path([(5, 7), (8, 6), (10, 3)], L); p.dots(W, (11, 2))
    p.shape([(11, 7), (15, 8), (17, 11), (15, 15), (11, 16), (7, 15), (6, 11), (8, 8)], G, line=X); p.shape([(11, 9), (14, 10), (15, 12), (13, 14), (10, 14), (8, 12), (9, 10)], X, line=None)
    p.dots(L, (11, 11), (13, 13)); p.dots(GD, (15, 13), (9, 15))
    p.slab(1, 17, 21, 4, L); p.box(3, 19, 17, 1, M)
    p.shape([(4, 21), (18, 21), (17, 24), (17, 37), (19, 39), (3, 39), (5, 37), (5, 24)], M); p.box(6, 22, 1, 15, L)
    p.box(8, 23, 8, 14, K); p.path([(10, 23), (10, 30)], GD); p.path([(13, 23), (14, 27), (13, 32)], GD); p.box(9, 29, 2, 3, G); p.box(12, 31, 3, 3, G); p.dots(GD, (14, 33), (10, 31))
    p.shape([(16, 23), (21, 25), (21, 38), (16, 36)], L); p.fill([(18, 26), (20, 27), (20, 35), (18, 34)], D)
    p.slab(1, 38, 20, 9, M); p.box(2, 39, 18, 1, L); p.box(5, 42, 12, 2, D); p.box(5, 46, 12, 1, K)
    if k > 1:
        p.path([(16, 6), (14, 5), (13, 3)], L); p.box(6, 42.6, 4, .6, X); p.dots(L, (19, 30))
    return p


def bookcase(k):
    p = Draw(28, 40, k)
    p.slab(2, 6, 24, 32, M); p.box(3, 7, 1, 29, L)
    p.slab(0, 4, 28, 5, L); p.box(2, 7, 23, 1, M)
    for y in (10, 19, 28):
        p.box(5, y, 18, 8, K); p.box(5, y, 18, 1, X)
    p.box(4, 17, 20, 1, L); p.box(4, 26, 20, 1, L)
    for x, w, h, col, y in ((5, 2, 6, L, 17), (7, 3, 5, R, 17), (10, 2, 6, M, 17), (13, 2, 5, W, 17), (5, 3, 5, M, 26), (8, 2, 6, W, 26), (19, 2, 5, RD, 26), (21, 2, 6, L, 26), (5, 2, 6, RD, 35), (7, 3, 6, D, 35), (10, 2, 5, L, 35)):
        p.box(x, y - h, w, h, col); p.box(x, y - h + 1, w, 1, D if col != D else M)
    p.fill([(16, 16), (19, 11), (21, 12), (18, 16)], L); p.path([(15, 34), (18, 30)], R)
    p.shape([(13, 21), (16, 21), (16, 24), (13, 24)], W, line=None); p.dots(K, (13, 23), (16, 23)); p.dots(W, (14, 25), (15, 25))
    p.shape([(19, 31), (21, 31), (22, 34), (18, 34)], R, line=K); p.dots(W, (19, 32), (20, 29))
    p.slab(0, 35, 28, 5, M); p.box(1, 36, 26, 1, L)
    p.slab(3, 1, 11, 4, W); p.box(4, 3, 9, 1, L); p.box(11, 2, 1, 2, RD)
    p.shape([(20, 5), (20, 3), (24, 3), (24, 5)], RD); p.path([(21, 2), (19, 0)], M); p.path([(23, 2), (25, 1), (26, 3)], M)
    if k > 1:
        p.box(7.6, 13, .6, 3, W); p.box(8.5, 22, .6, 3, L); p.box(26, 14, .6, 5, D)
    return p


def chest(k):
    p = Draw(32, 26, k)
    p.shape([(3, 14), (3, 9), (6, 5), (10, 4), (21, 4), (25, 5), (28, 9), (28, 14)], M, top=D); p.path([(6, 7), (11, 6), (20, 6), (25, 7)], L)
    p.slab(2, 13, 28, 12, M); p.box(3, 14, 26, 1, K); p.box(9, 18, 13, 1, D); p.box(9, 22, 12, 1, D); p.box(3, 23, 26, 1, D)
    for x in (4, 23):
        p.shape([(x, 24), (x, 8), (x + 1, 6), (x + 3, 6), (x + 4, 8), (x + 4, 24)], L, line=X); p.dots(D, (x + 2, 10), (x + 2, 17), (x + 2, 22))
    p.shape([(9, 14), (13, 14), (13, 20), (11, 18), (9, 20)], R, line=RD)
    p.shape([(14, 12), (19, 11), (20, 17), (17, 21), (14, 18)], W, line=X); p.box(16, 14, 2, 3, K); p.dots(K, (16, 17))
    p.shape([(12, 4), (12, 1), (15, 0), (18, 1), (19, 4)], L, line=X); p.box(14, 2, 2, 2, K)
    p.path([(30, 8), (28, 23)], W); p.box(28, 10, 4, 1, RD); p.box(30, 6, 1, 3, R)
    if k > 1:
        p.box(9, 11, 5, .6, D); p.box(18, 9, 3, .6, D); p.dots(G, (26, 25), (28, 25))
    return p


def bench(k):
    p = Draw(38, 30, k)
    p.slab(3, 16, 6, 13, D); p.slab(28, 16, 6, 13, D); p.box(9, 18, 19, 10, K); p.box(9, 23, 19, 2, X)
    p.shape([(13, 20), (20, 20), (19, 23), (14, 23)], M, line=None); p.path([(13, 20), (14, 17), (19, 17), (20, 20)], D)
    p.shape([(22, 22), (24, 20), (26, 22), (24, 24)], D, line=None)
    p.slab(0, 12, 37, 6, L); p.box(1, 15, 35, 2, M); p.box(8, 16, 7, 1, D); p.box(24, 16, 5, 1, D)
    p.shape([(4, 3), (17, 3), (17, 5), (13, 6), (12, 9), (14, 12), (6, 12), (8, 9), (7, 6), (3, 5)], M, top=X); p.box(4, 2, 14, 2, W); p.box(8, 7, 1, 3, L)
    p.path([(22, 11), (30, 5)], RD); p.path([(22, 12), (30, 6)], K); p.shape([(28, 2), (32, 3), (33, 7), (30, 8), (28, 5)], M); p.dots(L, (29, 3), (30, 3))
    p.shape([(20, 11), (22, 9), (25, 11)], R, line=RD)
    return p


def pot(k):
    p = Draw(20, 30, k)
    p.path([(10, 15), (10, 22)], D); p.shape([(9, 20), (4, 16), (2, 17), (4, 20)], M, line=X); p.shape([(11, 20), (15, 15), (18, 16), (15, 20)], M, line=X); p.path([(12, 19), (16, 17)], L)
    for a in range(9):
        x, y = 10 + 7 * math.cos(a * .698 + .2), 8 + 6.3 * math.sin(a * .698 + .2)
        p.shape([(x - 2, y - 1), (x, y - 2), (x + 2, y - 1), (x + 2, y + 1), (x, y + 2), (x - 2, y + 1)], R if a % 4 else RD, line=None)
    for a in range(9):
        x, y = 10 + 5.6 * math.cos(a * .698 + .55), 8 + 5 * math.sin(a * .698 + .55)
        p.dots(RD, (round(x), round(y)))
    p.shape([(6, 6), (9, 3), (12, 3), (15, 6), (15, 10), (12, 13), (8, 12), (5, 10)], D, line=X); p.dots(K, (7, 8), (8, 8), (12, 8), (13, 8), (9, 11), (11, 11)); p.box(10, 10, 1, 1, K)
    p.shape([(4, 23), (16, 23), (14, 29), (6, 29)], M); p.slab(2, 20, 16, 4, L); p.box(3, 22, 14, 1, M); p.fill([(12, 25), (15, 24), (13, 29), (11, 29)], D)
    return p


def rug(k):
    p = Draw(46, 26, k)
    p.box(1, 1, 44, 24, D); p.box(3, 3, 40, 20, X); p.box(4, 4, 38, 18, D)
    p.fill([(14, 13), (23, 6), (32, 13)], L); p.box(17, 13, 13, 7, L); p.box(28, 7, 2, 4, L); p.fill([(16, 13), (23, 8), (30, 13)], M); p.box(17, 13, 13, 7, M)
    p.box(22, 16, 3, 4, X); p.dots(X, (19, 15), (20, 15), (26, 15), (27, 15))
    for x in (7, 36):
        p.box(x, 12, 3, 3, L); p.box(x + 1, 13, 1, 1, D); p.box(x + (3 if x < 20 else -3), 13, 3, 1, L)
    for x in range(1, 45, 4):
        p.dots(D, (x + x % 3, 0), (x + (x + 1) % 3, 25))
    return p


def window(k):
    """Only lines, and a moon that's too close."""
    p = Draw(46, 42, k)
    p.path([(8, 6), (37, 5), (38, 34), (8, 35), (8, 6)], LINE); p.path([(5, 37), (42, 36)], LINE); p.path([(6, 39), (25, 39)], FAINT); p.path([(31, 38), (41, 38)], LINE)
    p.path([(23, 6), (23, 13)], FAINT); p.path([(23, 21), (24, 34)], LINE); p.path([(9, 21), (18, 21)], LINE); p.path([(30, 20), (37, 20)], FAINT)
    p.shape([(27, 8), (32, 9), (35, 13), (34, 18), (30, 21), (25, 20), (22, 16), (23, 11)], '#cbbcf0', line=None); p.fill([(33, 10), (35, 13), (34, 18), (30, 21), (26, 20), (31, 17)], '#9d8ad6')
    p.dots('#a997df', (26, 12), (27, 12), (25, 16), (29, 15))
    p.path([(13, 34), (14, 28), (13, 23), (15, 18), (18, 15)], D); p.path([(14, 34), (15, 28), (14, 23)], D); p.path([(14, 24), (11, 20), (11, 17)], D); p.path([(15, 20), (18, 20), (20, 18)], D)
    p.shape([(16, 26), (20, 25), (22, 27), (19, 29)], X, line=None)
    p.path([(3, 3), (12, 2), (24, 3), (36, 1), (43, 3)], LINE)
    for x, side in ((5, 1), (39, -1)):
        p.fill([(x - 2, 4), (x + 4 + side, 4), (x + 1 + side, 13), (x + 2 - side, 24), (x - 2, 25)], X); p.path([(x - 2, 4), (x - 1, 14), (x - 2, 25)], LINE); p.path([(x + 4, 4), (x + 1, 13), (x + 2, 24)], D)
    return p


def shelf(k):
    p = Draw(36, 24, k)
    p.slab(1, 10, 33, 3, L); p.box(2, 11, 31, 1, M); p.slab(3, 21, 31, 3, L); p.box(4, 22, 29, 1, M)
    p.shape([(3, 9), (4, 6), (6, 6), (7, 9)], R, line=RD); p.box(5, 4, 1, 2, W)
    p.shape([(11, 9), (10, 5), (12, 2), (16, 2), (18, 5), (17, 9)], M, top=X); p.dots(L, (12, 4), (12, 5)); p.path([(18, 4), (20, 5), (18, 7)], D)
    p.shape([(23, 9), (23, 4), (26, 2), (29, 4), (29, 9)], X, line=D); p.dots(L, (25, 6), (27, 6), (26, 8)); p.dots(W, (32, 7), (32, 8), (32, 9), (33, 8))
    p.shape([(5, 20), (5, 16), (9, 16), (9, 20)], X, line=L); p.dots(R, (6, 17), (8, 17), (7, 18))
    for x, w, h, col in ((13, 2, 6, M), (15, 2, 7, L), (17, 2, 6, RD), (19, 3, 7, W)):
        p.box(x, 21 - h, w, h, col)
    p.shape([(25, 16), (30, 15), (31, 20), (26, 20)], D, line=X); p.path([(26, 17), (30, 19)], X)
    return p


def picture(k):
    p = Draw(20, 23, k)
    p.path([(1, 2), (18, 1), (18, 21), (2, 21), (1, 2)], LINE); p.path([(4, 4), (15, 4), (15, 18), (4, 18), (4, 4)], FAINT)
    p.path([(7, 9), (8, 6), (11, 6), (13, 8), (12, 12), (9, 13), (7, 11), (7, 9)], LINE); p.path([(5, 18), (7, 15), (12, 15), (14, 18)], LINE); p.box(8, 9, 4, 1, D); p.box(8, 11, 3, 1, D)
    return p


def lantern(k):
    """On a chain, from somewhere up out of sight."""
    p = Draw(18, 62, k)
    for y in range(0, 42, 3):
        p.box(9, y, 1, 2, D if y % 2 else FAINT)
    p.shape([(6, 46), (9, 43), (12, 46)], M, line=X); p.slab(4, 45, 11, 3, L); p.box(5, 48, 9, 10, X); p.box(7, 49, 5, 8, G); p.box(8, 51, 3, 5, '#fff0d8'); p.box(6, 48, 1, 10, M); p.box(13, 48, 1, 10, M); p.slab(4, 57, 11, 3, L)
    return p


PU, WO, RE, WH, GO = ('#8258e0', '#4f3a96'), ('#c08050', '#7c4a38'), ('#d8486c', '#8c2c50'), ('#efe8ff', '#b0a4e0'), ('#f0c050', '#b07838')
SHADE = '#2b1f5c'


def footman(k, f):
    """Settley: chair and all, no taller than somebody sitting down. One leg over the other, a bell on his knee."""
    riled, u = f >= 2, f % 2
    p = Draw(30, 36, k)
    p.limb([(20, 26), (23, 30), (25, 34)], 2.4, 2, WO); p.limb([(12, 26), (12, 34)], 2.4, 2, WO)
    p.limb([(22, 27), (25, 20), (25, 12), (21, 6), (15, 4), (10, 6)], 5, 3.4, WO)
    p.limb([(21, 23), (22, 15), (19, 9), (14, 8)], 3, 2, RE, line=None)
    p.dots(GO[0], (24, 10), (25, 16), (24, 22), (17, 4))
    # the leg he stands on, then the seat
    p.limb([(15, 26), (11, 27), (11, 33)], 3.4, 2.6, (WH[1], WH[1])); p.shape([(5, 33), (9, 32), (12, 32), (12, 34), (5, 34)], K, line=None); p.dots(GO[0], (10, 32))
    p.shape([(8, 26), (12, 24), (22, 24), (23, 27), (9, 28)], RE[0], line=K); p.box(10, 27, 12, 1, GO[1])
    # coat, with the shirt in front
    y = u * (0 if riled else 1)
    p.shape([(12, 16 + y), (17, 15 + y), (21, 18 + y), (22, 25), (20, 28), (17, 26), (12, 26), (11, 21 + y)], PU[0]); p.fill([(18, 18 + y), (21, 19 + y), (22, 25), (19, 27), (17, 25), (19, 22 + y)], PU[1]); p.fill([(12, 17 + y), (14, 17 + y), (14, 25), (12, 25)], WH[0]); p.dots(GO[0], (13, 21 + y), (13, 23 + y))
    # the leg over it: only its foot goes
    p.limb([(17, 25), (11, 22), (8, 23)], 4.4, 3.4, WH); p.limb([(8, 23), (6, 26), (5, 28)], 3, 2.4, WH, line=K); p.path([(7, 22), (8, 24)], GO[0])
    fy = 28 - u * 1
    p.shape([(1, fy + 1), (3, fy), (6, fy - 1), (7, fy + 1), (5, fy + 2), (1, fy + 2)], K, line=None); p.dots(GO[0], (5, fy))
    # a head that's only shade
    hx, hy = (-1, 0) if riled else (0, y)
    p.shape([(8 + hx, 12 + hy), (8 + hx, 9 + hy), (11 + hx, 6 + hy), (16 + hx, 6 + hy), (19 + hx, 9 + hy), (19 + hx, 13 + hy), (16 + hx, 16 + hy), (11 + hx, 16 + hy)], SHADE, line=K)
    if riled:
        p.dots(RE[0], (9 + hx, 10), (14 + hx, 10), (10 + hx, 11), (13 + hx, 11))
    else:
        p.box(9, 11 + hy, 2, 1, GO[0]); p.box(13, 11 + hy, 2, 1, GO[0])
    p.shape([(10 + hx, 16 + hy), (17 + hx, 15 + hy), (18 + hx, 17 + hy), (14 + hx, 18 + hy), (10 + hx, 18 + hy)], WH[0], line=K); p.dots(WH[1], (12 + hx, 17 + hy), (14 + hx, 16 + hy), (16 + hx, 17 + hy))
    # the near arm, close to him; the bell's on his knee, or held up by his own shoulder
    if not riled:
        p.limb([(18, 19 + y), (17, 22 + y), (12, 22 + y)], 3.6, 3, PU, line=None); p.path([(16, 24 + y), (12, 23 + y)], K)
        p.shape([(9, 21 + y), (11, 20 + y), (12, 22 + y), (10, 23 + y)], PU[1], line=K); p.shape([(6, 21 + y), (7, 19 + y), (8, 19 + y), (9, 21 + y)], GO[0], line=K); p.dots(GO[1], (8, 20 + y))
    else:
        p.limb([(18, 19), (14, 22), (9, 20)], 3.6, 3, PU, line=None); p.path([(15, 24), (11, 23)], K)
        p.shape([(6, 19), (8, 18), (9, 20), (7, 21)], PU[1], line=K); b = u * 1
        p.shape([(3 + b, 17), (4 + b, 14), (6 + b, 14), (7 + b, 17)], GO[0], line=K); p.dots(GO[1], (6 + b, 16)); p.dots(GO[0], (1, 14 + b), (9, 13 + b))
    return p


def clasp(k, f):
    """Lady Clasp: in her chest up to the waist, leaning on it. Her face is the lock; the rest of her is tongue."""
    riled, u = f >= 2, f % 2
    p = Draw(32, 38, k)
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
        p.box(12, 12, 4, 1, K); p.box(11, 13, 6, 1, K); p.dots(K, (11, 14), (16, 14)); p.dots(WH[0], (12, 13), (14, 13)); p.box(12, 14, 4, u, K)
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


def far(k):
    """A chair and a table as somebody very small would see them, one tone off black. It goes behind everything."""
    T1 = '#171229'
    p = Draw(270, 176, k)
    bar = lambda pts, w0, w1: p.limb(pts, w0, w1, (T1, T1), line=None)
    # the chair: a round back with one board down the middle, a seat, two long legs
    bar([(18, 92), (14, 60), (17, 34), (34, 20), (56, 20), (73, 34), (77, 60), (73, 92)], 9, 9)
    p.fill([(39, 22), (52, 22), (49, 38), (55, 52), (50, 70), (52, 90), (39, 90), (41, 70), (36, 52), (42, 38)], T1, bend=True)
    p.fill([(8, 92), (16, 86), (46, 84), (76, 86), (84, 92), (82, 102), (46, 105), (10, 102)], T1, bend=True)
    bar([(17, 98), (20, 130), (14, 190)], 10, 8); bar([(75, 98), (72, 130), (78, 190)], 10, 8)
    # the table, round, with a cloth over it, and a cup
    p.fill([(180, 62), (190, 56), (230, 54), (290, 56), (290, 78), (180, 78)], T1)
    for x in range(188, 290, 17):
        p.fill([(x + 9 * math.cos(i * math.pi / 8), 77 + 9 * math.sin(i * math.pi / 8)) for i in range(16)], T1)
    bar([(222, 80), (219, 110), (224, 140), (217, 190)], 15, 14)
    p.fill([(208, 26), (244, 26), (243, 38), (237, 48), (231, 52), (221, 52), (215, 48), (209, 38)], T1); bar([(242, 30), (252, 29), (252, 39), (240, 43)], 4, 3); bar([(204, 54), (226, 56), (248, 54)], 3, 3)
    return p


def star(k, r, seed):
    q = random.Random(seed); p = Draw(r * 2 + 3, r * 2 + 3, k); c0 = r + 1
    at = [(c0 + (r * (1 if i % 2 == 0 else .42) + q.uniform(-.6, .6)) * math.sin(i * math.pi / 5), c0 - (r * (1 if i % 2 == 0 else .42)) * math.cos(i * math.pi / 5)) for i in range(10)]
    for i in range(10):
        p.path([at[i], at[(i + 1) % 10]], (LINE, D, FAINT)[(i + seed) % 3 if i % 3 else 0])
    return p


PIECES = dict(Bed=bed, Clock=clock, Bookcase=bookcase, Chest=chest, Bench=bench, Pot=pot, Rug=rug, Window=window, Shelf=shelf, Picture=picture, Lantern=lantern, Far=far)

def saved(p, k, times=2):
    n = 3 if k == 1 else 2
    return p.im.resize((p.im.width * n, p.im.height * n), 0)


if __name__ == '__main__':
    out = sys.argv[1]
    if out == 'game':
        for name, k in (('B', 1), ('A', 1.5)):
            to = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/Look', name); os.makedirs(to, exist_ok=True)
            for key, f in PIECES.items():
                saved(f(k).p, k).save(f'{to}/{key}.png')
            for i in range(3):
                saved(star(k, 4 + i % 2, 11 + i).p, k).save(f'{to}/Star{i}.png'); saved(star(k, 2, 31 + i).p, k).save(f'{to}/Spark{i}.png')
            for key, f in (('Chair', footman), ('Mimic', clasp)):
                ims = [saved(f(k, i).p, k) for i in range(4)]; s = Image.new('RGBA', (ims[0].width, ims[0].height * 4), (0, 0, 0, 0))
                for i, im in enumerate(ims):
                    s.paste(im, (0, i * im.height))
                s.save(f'{to}/{key}.png')
        sys.exit()
    for name, k in (('B', 1), ('A', 1.5)):
        sheet0 = Image.new('RGBA', (int(330 * k), int(150 * k)), c(FLOOR)); x = 3
        for key, f in PIECES.items():
            if key == 'Far':
                continue
            im = f(k).p.im
            if key in ('Window', 'Picture', 'Lantern'):
                ImageDraw.Draw(sheet0).rectangle([x, 0, x + im.width, int(70 * k)], fill=c('#000000'))
            sheet0.alpha_composite(im, (x, int(66 * k) - im.height)); x += im.width + 3
        x = 3
        for f in [lambda k, i=i: footman(k, i) for i in range(4)] + [lambda k, i=i: clasp(k, i) for i in range(4)]:
            im = f(k).p.im; sheet0.alpha_composite(im, (x, int(120 * k) - im.height)); x += im.width + 4
        sheet0.resize((sheet0.width * (6 if k == 1 else 4), sheet0.height * (6 if k == 1 else 4)), 0).save(f'{out}/{name}.png')
