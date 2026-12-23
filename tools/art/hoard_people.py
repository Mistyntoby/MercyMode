"""
The rest of The Hoard, by the drawing guide: a pixel here is a map pixel, flat colours, detail in what they wear.
Mr. Silver is in hoard_silver.py. Limbs start at a shoulder or hip and bend once; the far ones go behind; and where a sleeve
lies on its own coat the line is a fold, not black.
"""
import os, sys
from darkart import *

K = INK


class Room(Pix):
    """A canvas with a margin, so a hand can go left of nothing."""
    X, Y = 20, 32

    def rect(self, x, y, w, h, col): super().rect(x + self.X, y + self.Y, w, h, col)
    def dot(self, x, y, col): super().dot(x + self.X, y + self.Y, col)
    def poly(self, pts, col): super().poly([(x + self.X, y + self.Y) for x, y in pts], col)
    def ell(self, x, y, w, h, col): super().ell(x + self.X, y + self.Y, w, h, col)
    def line(self, pts, col, width=1): super().line([(x + self.X, y + self.Y) for x, y in pts], col, width)


def closed(pts):
    """A smooth shape through points, with no corner where it starts."""
    return curve([pts[-1]] + pts + pts[:2], 8)[8:-9]


def piece(p, pts, mat, on=(), curved=False, soft=True):
    """
    A flat shape in <mat> = (colour, its shadow), with a line round it. <on>: more shapes on it, kept inside: (points, colour),
    two points being a line. <soft>: over its own material the line is a fold.
    """
    q = Room(p.w, p.h); q.X, q.Y = p.X, p.Y
    q.poly(closed(pts) if curved else pts, mat[0])
    mask = q.im.getchannel('A')
    for shape, tone in on:
        o = Room(p.w, p.h); o.X, o.Y = p.X, p.Y
        o.line(shape, tone) if len(shape) == 2 else o.poly(shape, tone)
        q.im.paste(o.im, (0, 0), Image.composite(o.im.getchannel('A'), Image.new('L', o.im.size, 0), mask))
    flat = q.im.copy().load()
    q.outline(K)
    if soft:
        own, under, out = {c(m) for m in mat}, p.im.load(), q.im.load()
        for y in range(p.h):
            for x in range(p.w):
                if out[x, y][3] and not flat[x, y][3] and under[x, y] in own:
                    out[x, y] = c(mat[1])
    p.im.alpha_composite(q.im)


def cut(four):
    """Without the empty edge the four frames share."""
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for q in four:
        q.im = q.im.crop(box); q.w, q.h = q.im.size
    return four


# ---------------------------------------------------------------- Sgt. Snout

NAVY = ('#5068cc', '#2c3678')
PIG = ('#ff9cb4', '#b4506e')
GOLD = ('#ffcc4c', '#b0702c')
SN = dict(k=K, n=NAVY[0], d=NAVY[1], p=PIG[0], r=PIG[1], w='#ffffff', g=GOLD[0], h=GOLD[1])

TROTTER = ['.kk.kk.', 'kddkddk', 'kddkddk', 'kddkddk', '.kk.kk.']


def boot(p, x, y, up=False):
    p.art(x, y, ['...kkkkkk.', '...kddddk.', '..kkkkkkk.', '.kddkkkkk.', 'kdkkkkkkk.', 'kkkkkkkkk.'], SN)


def snout_calm(k=0):
    p = Room(100, 106)
    # far leg, out in front, toe up; far arm with the lantern
    piece(p, [(20, 42), (14, 46), (7, 48), (9, 54), (17, 53), (27, 49)], NAVY, [([(20, 48), (9, 52), (9, 56), (27, 51)], NAVY[1])])
    p.art(-1, 45, ['..kkk....', '.kdkkkk..', '.kddkkkk.', 'kddkkkkk.', 'kdkkkkkk.', 'kkkkkkk..', '.kkkkk...'], SN)
    piece(p, [(24, 27), (15, 28), (7, 25), (5, 30), (13, 35), (24, 35)], NAVY, [([(24, 32), (14, 32), (5, 29), (5, 32), (14, 37), (25, 37)], NAVY[1])])
    p.poly([(2, 23), (7, 23), (9, 31), (3, 31)], K); p.poly([(3, 24), (6, 24), (8, 30), (4, 30)], SN['g']); p.line([(6, 24), (8, 30)], SN['h'])
    p.art(-3, 22, ['.kkkkk.', 'kpprppk', 'kkkkkpk', 'kpprppk', 'krrrrrk', '.kkkkk.'], SN)
    y = 27 + k
    p.art(-6, y, ['...kkkk.....', '..kh..hk....', '..khkkhk....', '.kgggggggk..', '.kkkkkkkkk..', '.kgwwwgghk..', '.kwwwwwghk..', '.kgwwwgghk..', '.kggwgghhk..', '.kkkkkkkkk..', '..khhhhhk...', '...kkkkk....'], SN)
    # near leg, planted
    piece(p, [(27, 43), (28, 51), (30, 55), (38, 55), (40, 49), (40, 42)], NAVY, [([(36, 42), (35, 56), (41, 56), (42, 42)], NAVY[1])])
    p.art(26, 54, ['....kkkkkkkk.', '...kdkkkkkkk.', '.kkddkkkkkkk.', 'kddkkkkkkkkk.', 'kkkkkkkkkkkk.'], SN)
    # tail
    p.art(45, 41, ['..kkk...', '.kpppk..', 'kpkkrpk.', 'krk.krpk', '.kppkprk', '..krrrk.', '...kkk..'], SN)
    # her coin, in the slot
    p.art(35, 13, ['..kkkkk..', '.kgggghk.', 'kgghhgghk', 'kgghhgghk', 'kgghhgghk', 'kgggggghk', '.kggghhk.', '..kkkkk..'], SN)
    # the chest she sticks out
    piece(p, [(20, 25), (27, 20), (37, 19), (44, 23), (48, 30), (48, 39), (44, 46), (35, 49), (26, 47), (19, 41), (16, 33)], NAVY, [
        ([(48, 24), (43, 36), (34, 44), (22, 43), (28, 51), (44, 50), (52, 36)], NAVY[1]), ([(34, 20), (42, 22)], K), ([(34, 21), (42, 23)], K),
        ([(24, 22), (22, 32), (26, 48)], NAVY[1]), ([(24, 23), (22, 32)], K), ([(22, 32), (25, 47)], K)], curved=True)
    for x, yy in ((19, 29), (18, 34), (20, 39), (28, 28), (27, 33), (29, 38)): p.rect(x, yy, 2, 1, SN['g']); p.rect(x, yy + 1, 2, 1, SN['h'])
    # belt, and what hangs on it
    p.art(20, 42, ['kkkkkkkkkkkkkkkkkkkkkkkkkk', 'khhhkgggkhhhhhhhhhhhhhhhhk', '.khhkgkgkhhhhhhhhhhhhhhhk.', '..kkkgggkkkkkkkkkkkkkkkk..'], SN)
    # near arm, fist on her hip, elbow out behind
    piece(p, [(34, 24), (41, 24), (47, 28), (54, 36), (52, 39), (45, 45), (40, 42), (46, 37), (41, 33), (35, 32)], NAVY, [
        ([(35, 31), (42, 31), (49, 37), (54, 36), (46, 47), (38, 43), (45, 37), (38, 34)], NAVY[1]), ([(47, 33), (49, 36)], K), ([(45, 34), (47, 37)], K)])
    p.line([(43, 34), (48, 38), (44, 42)], K)
    p.art(32, 22, ['..kkkkkk.', '.kgggghhk', 'kgggghhhk', 'khkhkhkhk', '.k.k.k.k.'], SN)
    p.art(37, 40, ['.kkkkk.', 'kpppppk', 'kkkkkpk', 'krrrprk', '.kkkkk.'], SN)
    # head
    p.art(6, 2 + (k and 1), [
        '.........kkkkkkkkkk.......',
        '......kkknnnnnnnnnnkk.....',
        '....kknnnnkgkknnnnnddk....',
        '...knnnnnkgggknnnnnddk....',
        '...kddddddkgkddddddddk....',
        '..kkkkkkkkkkkkkkkkkkkkkk..',
        '.kddkkkkkkkkkkkkkkkkkpprk.',
        'kkkkkkkkkkkpppppprkkpprrk.',
        '.kkkkkkkppppppppprkprpprk.',
        '....kpkkkkppkkkkpprkprprk.',
        '..kkkppwkpppwwkppppkrpprk.',
        '.kpppkpwkpppwwkpppppkrrk..',
        'kppppprkpppppppppprpppk...',
        'kprprprkpppppppppprrppk...',
        'kprprprkppppppprpppprpk...',
        'kpppprrkppppppprrpppprk...',
        '.kprrrkkkkkkkppppprpprk...',
        '..kkkkrppppppkkpppprrk....',
        '....krpppppppppppprrk.....',
        '.....krrpppppprrrrrk......',
        '......kkkrrrrrkkkkk.......',
        '.........kkkkk............'], SN)
    return p


def snout_riled(k=0):
    """Head down, everything forward, and the coin's coming out."""
    p = Room(100, 106)
    # far leg kicked out behind, far arm reaching
    piece(p, [(38, 38), (47, 42), (57, 39 + k), (61, 45 + k), (50, 50), (38, 49)], NAVY, [([(38, 45), (49, 47), (62, 42 + k), (60, 48 + k), (50, 52), (38, 51)], NAVY[1])])
    p.art(57, 35 + k, ['..kkkk.', '.kkddkk', 'kkkkkdk', 'kkkkkdk', 'kkkkkdk', '.kkkkkk', '..kkkk.'], SN)
    piece(p, [(20, 26), (10, 33), (0, 36), (0, 43), (12, 42), (24, 38)], NAVY, [([(22, 34), (11, 39), (0, 40), (0, 45), (13, 45), (26, 40)], NAVY[1])])
    p.art(-9, 35 + k, ['.kkkkkkk..', 'kpppppppk.', 'kkkkkkppk.', '.kpppkpprk', 'krrrrkpprk', '.kkkkrrrk.', '....kkkk..'], SN)
    # near leg pushing off
    piece(p, [(27, 42), (31, 48), (27, 53), (30, 58), (36, 55), (43, 48), (43, 40)], NAVY, [([(38, 40), (37, 47), (30, 59), (38, 58), (46, 46), (45, 38)], NAVY[1]), ([(31, 47), (34, 48)], K)])
    p.art(18, 53, ['.......kkkk..', '...kkkkddkkk.', '.kkddkkkkkkk.', 'kddkkkkkkkkk.', 'kkkkkkkkkkkk.'], SN)
    p.art(47, 14, ['...kkk.', '.kkpppk', 'kppkkrk', 'krrpkk.', '.kkrpk.', '..kkk..'], SN)
    # the coin, on its way
    p.art(29, -7 + 2 * k, ['..kkkkk..', '.kgggghk.', 'kgghhgghk', 'kgghhgghk', 'kgghhgghk', 'kgggggghk', '.kggghhk.', '..kkkkk..'], SN)
    piece(p, [(16, 26), (20, 17), (28, 10), (38, 9), (48, 15), (54, 25), (53, 36), (45, 43), (34, 46), (23, 43), (16, 35)], NAVY, [
        ([(56, 20), (49, 32), (37, 39), (18, 37), (24, 47), (44, 47), (58, 34)], NAVY[1]), ([(31, 10), (40, 10)], K), ([(31, 11), (40, 11)], K),
        # the seam down her back, and where it's going to give
        ([(40, 13), (45, 19)], NAVY[1]), ([(45, 19), (47, 27)], NAVY[1]), ([(41, 13), (46, 19)], NAVY[1]), ([(46, 21), (49, 23)], K), ([(46, 24), (50, 26)], K)], curved=True)
    # the front of the coat, open where a button was
    p.poly([(23, 41), (28, 38), (33, 42), (28, 46)], K); p.line([(27, 42), (29, 42)], SN['p'])
    for x, y in ((20, 38), (24, 31), (30, 35), (36, 40)): p.rect(x, y, 2, 1, SN['g']); p.rect(x, y + 1, 2, 1, SN['h'])
    p.rect(20, 49 + 2 * k, 2, 1, SN['g']); p.rect(20, 50 + 2 * k, 2, 1, SN['h'])
    # belt, round the whole barrel of her
    for a, b, w in ((0, K, 5), (0, SN['h'], 3)):
        p.line([(int(x), int(y)) for x, y in curve([(52, 21), (49, 29), (45, 36), (38, 44)], 6)], b, w)
    # near arm: shoulder, elbow, two toes coming at you
    piece(p, [(28, 21), (36, 24), (34, 33), (25, 40), (13, 46), (9, 41), (20, 34), (25, 28)], NAVY, [
        ([(37, 24), (32, 31), (22, 38), (10, 43), (13, 48), (28, 42), (37, 33)], NAVY[1]), ([(26, 31), (30, 33)], K), ([(24, 33), (27, 35)], K)])
    p.art(27, 17, ['..kkkkkk.', '.kgggghhk', 'kgggghhhk', 'khkhkhkhk', '.k.k.k.k.'], SN)
    p.art(1, 41 - k, ['..kkkkkk..', '.kppppppk.', 'kppkkkkppk', 'kkkppppprk', '.kprrrkprk', '..kkkkrrk.', '.....kkk..'], SN)
    # head down
    p.art(0, 12, [
        '.........kkkkkkkkkk.......',
        '......kkknnnnnnnnnnkk.....',
        '....kknnnnkgkknnnnnddk....',
        '...knnnnnkgggknnnnnddk....',
        '...kddddddkgkddddddddk....',
        '..kkkkkkkkkkkkkkkkkkkkkk..',
        '.kddkkkkkkkkkkkkkkkkkpprk.',
        'kkkkkkkkkkkpppppprkkpprrk.',
        '.kkkkkkkkpppppkkprkprpprk.',
        '....kkkkkppkkkkkprkprprk..',
        '..kkkpwkpkkkwwkppppkrppk..',
        '.kpppkkkppppkkppppppkrk...',
        'kppppprkpppppppppprpppk...',
        'kprprprkppkkkkppppprrpk...',
        'kprprprkkkwkwwkpprpppk....',
        'kpppprrkwkkkkkkpprrprk....',
        '.kprrrkkkrrrrrkppprprk....',
        '..kkkkkwkkwkwkkpppprk.....',
        '....krkkkkkkkkppppprk.....',
        '.....krppppppprrrrrk......',
        '......kkkrrrrrkkkkk.......',
        '.........kkkkk............'], SN)
    # snort
    p.art(-9, 25 - k, ['...ww.', '.wwwww', 'wwww..', '.ww...'], SN)
    return p


# ---------------------------------------------------------------- Last Sip

CHERRY = ('#f4405c', '#9c1c48')
GLASS = ('#c4ecf8', '#6c9cd0')
TRACK = (CHERRY[1], '#5a1034')  # its tracksuit
SI = dict(k=K, s=CHERRY[1], e=TRACK[1], r=CHERRY[0], d=CHERRY[1], p='#ffb4b0', g=GLASS[0], b=GLASS[1], w='#ffffff', o='#e0a868')

PALM = ['....kkkk.', '.kkkpppsk', 'kppkpppsk', '.kkpkpksk', '.kpskpsk.', '..kk.kk..']
SHOE = ['...kkkk..', '..kwwwbk.', '.kwwwwbk.', 'kwwwwwbk.', 'kbbbbbbk.', '.kkkkkk..']


def hole(p, x, y, w, h):
    """Cut in the glass, for a limb to come out of."""
    p.ell(x, y, w, h, K); p.ell(x + 1, y + 1, w - 2, h - 2, GLASS[0]); p.ell(x + 2, y + 2, w - 4, h - 4, K)


def flask(p, pts, more=()):
    """What it wears: thick glass, and itself inside."""
    piece(p, pts, GLASS, more, curved=True)


def sip_calm(k=0):
    """On its marks, in the bottle it came in."""
    p = Room(100, 106)
    # far leg stretched out behind, far hand on the line
    piece(p, [(38, 41), (46, 42), (53, 48), (56, 53), (52, 55), (46, 51), (38, 49)], TRACK, [([(38, 46), (46, 48), (52, 54), (58, 56), (46, 56), (38, 51)], TRACK[1])])
    p.art(50, 50, ['...kkk..', '..kwwbk.', '.kwwwbk.', '.kwwwbk.', 'kwwwbk..', 'kwwbbk..', '.kkkk...'], SI)
    piece(p, [(20, 29), (14, 36), (13, 44), (12, 52), (16, 52), (18, 44), (24, 37)], TRACK, [([(24, 30), (17, 37), (15, 54), (20, 54), (26, 38)], TRACK[1])])
    p.art(7, 51, PALM, SI)
    # the bottle, tipped forward
    flask(p, [(21, 21), (32, 16), (44, 19), (51, 29), (50, 40), (42, 48), (29, 49), (19, 42), (16, 31)], [
        ([(47, 18), (55, 30), (53, 44), (42, 52), (26, 52), (18, 44), (29, 47), (41, 46), (48, 39), (49, 29)], GLASS[1]),
        ([(20, 27), (29, 25), (39, 27), (46, 26), (47, 33), (45, 39), (38, 44), (29, 45), (22, 40), (19, 33)], CHERRY[0]),
        ([(46, 26), (47, 34), (45, 40), (38, 45), (28, 45), (22, 40), (34, 41), (41, 36)], CHERRY[1]),
        ([(27, 20), (33, 18)], '#ffffff'), ([(26, 21), (30, 20)], '#ffffff'), ([(47, 26), (49, 32)], '#ffffff')])
    for x, y in ((36, 40 - k), (44, 28 - k), (40, 38 + k)): p.rect(x, y, 2, 2, SI['p'])
    # its label, half peeled
    p.art(34, 28, ['kkkkkkkk.', 'kooooook.', 'kokkkook.', 'kooookkk.', 'kokkkwwk.', 'koookwk..', 'kkkkkk...'], SI)
    # near leg, knee under its chin
    hole(p, 31, 36, 14, 15)
    piece(p, [(39, 40), (36, 39), (29, 38), (22, 39), (20, 42), (26, 47), (27, 53), (31, 53), (31, 45), (37, 48), (41, 46), (41, 42)], TRACK, [
        ([(37, 46), (30, 43), (24, 44), (28, 48), (29, 54), (33, 54), (33, 47), (38, 50)], TRACK[1]), ([(24, 40), (36, 44)], '#ffffff')])
    p.art(21, 52, ['....kkkkk', '..kkwwwbk', '.kwwkwwbk', 'kwwwwkwbk', 'kbbbbbbbk', '.kkkkkkk.'], SI)
    # near arm, out through the side of it
    hole(p, 18, 24, 14, 14)
    piece(p, [(26, 27), (22, 28), (15, 36), (8, 48), (12, 50), (18, 41), (25, 35), (28, 31)], TRACK, [([(27, 32), (20, 37), (12, 47), (11, 52), (20, 42), (29, 35)], TRACK[1]), ([(23, 30), (17, 37)], '#ffffff'), ([(17, 37), (10, 48)], '#ffffff')])
    p.art(2, 49, PALM, SI)
    # the rim round its neck
    p.art(11, 14, ['.........kkk...', '......kkkgggk..', '....kkggwgggbk.', '...kgpppppggbk.', '..kgppppsskgbbk', '..kwgpsssskgbk.', '..kwgkssskggbk.', '...kwgkkkggbk..', '....kggggbbk...', '.....kkkkkk....'], SI)
    # head up: eyes on the finish; its hair is more of it, slopping back
    p.art(3, 2 + k, [
        '........kkkkkk............',
        '.......koooooak...........'.replace('a', 'd'),
        '.......kowoookk.kkkk......',
        '......kkkkkkkkkkrrrkk.....',
        '....kkrrrrrrrrrrrrrrrkkkk.',
        '...krrrwrrrrrrrrrrrrrrrdk.',
        '..krrwrrrrrrrrdrrrrrrddk..',
        '..krrrkrrrrrdkrrrrrddkk...',
        '.krrkppkrrrkpkrrrrrrrrkkk.',
        '.krkpppkrrkppkdrrrrrrrrrdk',
        '.kkkkkppkkkkppkrrrrrrdddk.',
        '..kpwkpppkkpppkdrrrrdkkk..',
        '..kpwkpppwkkppkrrrrrdk....',
        '..kpwkpppwkkppkdrrdkrdk...',
        '..kpppppppppppprrddkkrk...',
        '..kpdpkkkkpdpppkddk..k....',
        '...kpppwwkpppppkkk........',
        '....kppppppppkk...........',
        '.....kkkkkkkk.............'], SI)
    return p


def sip_riled(k=0):
    """It's TIME. No cork, no brakes."""
    p = Room(100, 106)
    # far leg back, far arm up behind
    piece(p, [(34, 40), (42, 42), (51, 39), (57, 33), (60, 36), (54, 45), (43, 49), (34, 47)], TRACK, [([(35, 45), (43, 47), (53, 42), (59, 34), (62, 38), (54, 48), (42, 52), (34, 49)], TRACK[1])])
    p.art(55, 28, ['..kkkk..', '.kbwwwk.', 'kbwwwwk.', 'kbwwwk..', '.kbwwk..', '.kbwk...', '..kk....'], SI)
    p.art(47, 7 + k, ['.kk.kk...', 'kppkppk..', 'kppkppkk.', '.kpppkppk', '.kpppppsk', '..kpppsk.', '..kkkkk..'], SI)
    # the bottle, upright, sloshing
    hole(p, 34, 14, 15, 17)
    piece(p, [(38, 22), (44, 19), (50, 13), (53, 15), (48, 24), (40, 28)], TRACK, [([(38, 26), (46, 23), (52, 14), (55, 16), (49, 28), (38, 31)], TRACK[1])])
    flask(p, [(22, 18), (33, 17), (43, 23), (46, 33), (41, 43), (31, 47), (20, 44), (13, 35), (15, 24)], [
        ([(42, 20), (50, 33), (44, 47), (30, 51), (16, 46), (24, 45), (35, 42), (41, 35), (42, 27)], GLASS[1]),
        ([(16, 25), (22, 28 + k), (28, 25 - k), (35, 21), (42, 26), (43, 33), (38, 41), (30, 44), (21, 42), (16, 35)], CHERRY[0]),
        ([(41, 27), (43, 34), (38, 42), (29, 45), (21, 42), (31, 40), (37, 34)], CHERRY[1]),
        ([(18, 23), (22, 20)], '#ffffff'), ([(18, 24), (23, 20)], '#ffffff'), ([(42, 26), (44, 32)], '#ffffff')])
    for x, y, n in ((26, 37 + k, 2), (31, 25 - k, 3), (38, 32 + k, 2), (33, 40 - k, 1)): p.rect(x, y, n, n, SI['p'])
    p.art(28, 29, ['kkkkkkkk.', 'kooooook.', 'kokkkook.', 'kooookkk.', 'kokkkwwk.', 'koookwk..', 'kkkkkk...'], SI)
    # near leg first over the line, near arm out in front of it
    hole(p, 15, 34, 15, 16)
    piece(p, [(24, 37), (15, 38), (7, 43), (-3, 45), (-3, 49), (8, 49), (17, 46), (24, 47), (27, 44), (27, 40)], TRACK, [([(25, 43), (16, 43), (8, 47), (-3, 48), (-3, 51), (9, 52), (26, 48)], TRACK[1]), ([(18, 40), (8, 44)], '#ffffff'), ([(8, 44), (-2, 46)], '#ffffff')])
    p.art(-11, 41, ['.kkkk.....', 'kwwwbk....', 'kwwwwbkk..', '.kwwwwwbk.', '.kwkwwwbk.', '..kwwwbbk.', '...kbbbk..', '....kkk...'], SI)
    hole(p, 14, 18, 14, 16)
    piece(p, [(22, 21), (15, 24), (8, 30), (1, 26), (-2, 29), (7, 37), (12, 35), (22, 31), (25, 28), (25, 24)], TRACK, [([(23, 28), (13, 32), (8, 34), (-1, 28), (-3, 30), (7, 40), (25, 33)], TRACK[1]), ([(20, 25), (11, 30)], '#ffffff')])
    p.art(-7, 20 - k, ['..kk.kk..', '.kppkppk.', 'kkppkppkk', 'ppkpppppk', 'kpppppsk.', '.kpppssk.', '..kkkkk..'], SI)
    # rim
    p.art(19, 13, ['.kkkkkkkkkkk.', 'kwgsssssssgbk', 'kgwgggggggbbk', '.kggggggbbbk.', '..kkkkkkkkk..'], SI)
    # what comes out when the cork does
    y = -7 + k
    p.art(12, y, [
        '.......kk.........kkk.....',
        '..kk..krrk..kk...krrdk....',
        '.krrkkrrrk.krrk.krrrdk....',
        '.krrrkrrrkkrrrkkrrrdk.kkk.',
        '..krrrrrrrrrrrrrrrrk.krrdk',
        '..krrwrrrrrrrrrrrrrkkrrdk.',
        '...krwrrrrrrrrrrrrrrrrrk..',
        '...krrrrrrrrdrrrrrrrrrdk..',
        '..krrrrrrrrdkrrrrrrrddk...',
        '.krrrkprrrkpkrrrrrrrrkkk..',
        '.krrkppkrkkpkrrrrrrrrrrdk.',
        '.krkwkppkpwkpkdrrrrrrddk..',
        '..kpwwkpkpwwkpkrrrrddkk...',
        '..kpwkkpppwkkpkdrrdkk.....',
        '..kpwkkpppwkkppkrdk.......',
        '..kpppppppppppprrk........',
        '..kdpkkkkkkkpdpppk........',
        '..kppkwwwwwkpppskk........',
        '...kpkddddkppppsk.........',
        '....kpkkkkpppssk..........',
        '.....kkpppssskk...........',
        '.......kkkkkk.............'], SI)
    p.art(1, -11 + 2 * k, ['..kkk..', '.kowokk', 'kooooek', '.kkooek', '...kkk.'], SI)
    for x, yy in ((7, 2 - k), (41, -5 + k), (45, 2 - k)): p.art(x, yy, ['.kk.', 'krrk', 'krdk', '.kk.'], SI)
    return p


# ---------------------------------------------------------------- Turnkey

COAT = ('#2f9c84', '#175550')
KEY = ('#c8a04c', '#7c5434')
TU = dict(k=K, g=KEY[0], h=KEY[1], l='#fbeebc', w='#ffffff', c=COAT[0], d=COAT[1], t='#8cd0f4')


BOW = [
    '............kkkkkk............',
    '..........kkglllggkk..........',
    '.........kgglkkkggghk.........',
    '.........kglkkkkkgghk.........',
    '...kkkkk.kglkkkkkgghk.kkkkk...',
    '.kkglllgkkgggkkkgghhkkglgghkk.',
    '.kglkkkggkkgggggghhkkggkkkghk.',
    'kglkkkkkggkkgggghhkkggkkkkkghk',
    'kglkkkkkgggkkkkkkkkgggkkkkkghk',
    'kgglkkkggglllllllggggggkkkgghk',
    '.kggggggllggggggggghggggggghk.',
]


def turnkey_calm(k=0):
    """Knees together, both feet to one side, biting his nails. Stand him up straight and he'd fit a lock."""
    p = Room(100, 106)
    # both legs are the shaft; the shoes are the teeth
    piece(p, [(24, 40), (22, 47), (26, 54), (26, 61), (31, 61), (32, 54), (30, 47), (33, 40)], KEY, [([(30, 40), (28, 47), (31, 54), (29, 62), (34, 62), (34, 40)], KEY[1]), ([(27, 44), (26, 48)], K), ([(26, 48), (29, 54)], K)])
    p.art(28, 56, ['kkkkkkkk.', 'kgglgggk.', 'kggggghhk', 'khhkhhhhk', 'kkk.kkkk.'], TU)
    p.art(29, 48 - k, ['kkkkkkk..', 'kgglggk..', 'kgggghhk.', 'khkhhhk..', 'kk.kkk...'], TU)
    # tails of the coat
    piece(p, [(20, 24), (28, 20), (35, 23), (38, 31), (40, 40), (46, 50), (39, 48), (35, 43), (31, 46), (26, 42), (20, 45), (20, 36), (17, 30)], COAT, [
        ([(36, 24), (36, 38), (40, 49), (48, 52), (42, 38), (38, 24)], COAT[1]), ([(27, 38), (28, 46), (24, 46), (24, 40)], COAT[1]), ([(31, 40), (33, 47)], K),
        ([(23, 24), (25, 45)], K)])
    for y in (30, 35, 40): p.rect(21, y, 2, 1, TU['g']); p.rect(21, y + 1, 2, 1, TU['h']); p.rect(28, y - 1, 2, 1, TU['g']); p.rect(28, y, 2, 1, TU['h'])
    p.art(20, 22, ['.kkk.kkk.', 'kwwwkwwwk', 'kwwkgkwwk', '.kk.k.kk.'], TU)
    # far arm up to his mouth, its elbow well out
    piece(p, [(22, 25), (13, 27), (5, 32), (1, 37), (4, 40), (12, 37), (22, 33)], COAT, [([(23, 30), (13, 33), (4, 39), (4, 42), (14, 40), (24, 35)], COAT[1])])
    piece(p, [(0, 37), (3, 29), (7, 19), (12, 20), (9, 30), (6, 38), (3, 40)], COAT, [([(10, 19), (7, 29), (4, 41), (8, 40), (14, 20)], COAT[1]), ([(4, 34), (7, 35)], K)])
    # neck, long
    piece(p, [(21, 14), (22, 24), (27, 25), (28, 14)], KEY, [([(20, 15), (29, 15), (29, 27), (25, 27), (25, 19), (20, 18)], KEY[1])])
    # head: the bow of the key is how he does his hair
    y = -7 + k
    p.art(9, y, BOW + [
        '.kkhhgglgggggggggggghgghhhk..',
        '...kkkggllllllllllgghkkkkk...',
        '....kgggggggggggggggghk......',
        '....kggkkggggkkggggkkhk......',
        '....kkkgggggggggkgkkkkk......',
        '....kwwwkggkwwwkggkkkkk......',
        '....kwkwkggkwkwkgggkkhk......',
        '....kwwwkggkwwwkgggkkhk......',
        '....khhhggghhhgggggkkhk......',
        '.....kkkggggggggggkkkkk......',
        '.....kkkggggggggggghhhk......',
        '....kggggkkggkkgggggghk......',
        '....kggkkggkkggkkggghhk......',
        '....khggggggggggggghhhk......',
        '.....kkkhhhhhhhhhhhhkk.......',
        '........kkkkkkkkkkkk.........'], TU)
    # the nails he's got left
    p.art(6, 13 - k, ['..kk.kk.kk.', '.kggkggkggk', '.kggkggkghk', 'kkggggggghk', 'kgkggggghk.', '.kkkkkkkkk.', '.kwwwwwwwk.', '..kkkkkkk..'], TU)
    # near arm round his own middle, elbow out behind
    piece(p, [(31, 23), (37, 25), (43, 31), (48, 38), (45, 41), (36, 42), (26, 43), (26, 38), (36, 37), (40, 36), (36, 32), (31, 30)], COAT, [
        ([(31, 28), (37, 32), (42, 37), (36, 39), (25, 41), (25, 45), (46, 43), (50, 37), (44, 36)], COAT[1]), ([(41, 34), (44, 36)], K), ([(39, 38), (41, 40)], K)])
    p.art(18, 36, ['.kkkkkkk.', 'kgglggkwk', '.kkkkggwk', 'kgggkghwk', '.kkkgghwk', '.kgghhkk.', '..kkkk...'], TU)
    # sweat
    p.art(3, -1 - k, ['..k..', '.ktk.', 'kwttk', 'kttk.', '.kk..'], TU)
    return p


def turnkey_riled(k=0):
    """He's seen a lock. Stiff as a key, and pushing."""
    p = Room(100, 106)
    # far arm at the thing that isn't there yet, elbow up
    piece(p, [(28, 21), (20, 17), (12, 14), (5, 18), (-1, 22), (1, 27), (8, 23), (13, 21), (20, 26), (28, 30)], COAT, [([(28, 26), (20, 22), (13, 17), (5, 22), (0, 25), (1, 29), (9, 26), (14, 24), (20, 29), (28, 33)], COAT[1]), ([(12, 16), (13, 20)], K)])
    p.art(-10, 17 + k, ['.kkkk....', 'kgglgk...', '.kkkggkkk', 'kglgkghwk', '.kkkgghwk', 'kgggkghwk', '.kkkhhhwk', '..khhkkk.', '...kk....'], TU)
    # the shaft, dead straight, on its toes, and the teeth out behind
    piece(p, [(29, 38), (26, 48), (22, 61), (27, 62), (32, 52), (36, 40)], KEY, [([(33, 39), (30, 50), (25, 62), (28, 63), (38, 40)], KEY[1]), ([(31, 42), (27, 54)], K)])
    p.art(27, 56, ['kkkkkkkk.', 'kgglgggk.', 'kggggghhk', 'khhkhhhhk', 'kkk.kkkk.'], TU)
    p.art(30, 47 + k, ['kkkkkkk..', 'kgglggk..', 'kgggghhk.', 'khkhhhk..', 'kk.kkk...'], TU)
    # coat, blown back
    piece(p, [(27, 20), (34, 17), (41, 20), (43, 29), (45, 37), (52, 40 + k), (59, 47 + k), (49, 47), (45, 51), (39, 44), (34, 47), (30, 42), (25, 42), (27, 32), (24, 26)], COAT, [
        ([(41, 20), (41, 34), (46, 42), (60, 48), (44, 52), (38, 40), (38, 24)], COAT[1]), ([(31, 37), (34, 48), (29, 45)], COAT[1]), ([(37, 38), (40, 46)], K),
        ([(30, 22), (29, 42)], K)])
    for y in (28, 33, 38): p.rect(26, y, 2, 1, TU['g']); p.rect(26, y + 1, 2, 1, TU['h']); p.rect(33, y - 1, 2, 1, TU['g']); p.rect(33, y, 2, 1, TU['h'])
    piece(p, [(30, 10), (28, 20), (34, 21), (37, 10)], KEY, [([(29, 13), (38, 13), (36, 22), (32, 22), (33, 16), (29, 16)], KEY[1])])
    p.art(26, 18, ['.kkk.kkk.', 'kwwwkwwwk', 'kwwkgkwwk', '.kk.k.kk.'], TU)
    # near arm with his weight behind it, elbow down
    piece(p, [(33, 21), (39, 23), (39, 30), (32, 38), (25, 45), (21, 44), (13, 38), (6, 34), (9, 29), (16, 32), (23, 36), (28, 30)], COAT, [([(36, 24), (31, 33), (24, 40), (15, 35), (7, 32), (5, 36), (13, 41), (22, 47), (27, 46), (42, 30)], COAT[1]), ([(24, 36), (25, 40)], K), ([(27, 35), (29, 38)], K)])
    p.art(-2, 24 - k, ['.kkkk....', 'kgglgk...', '.kkkggkkk', 'kglgkghwk', '.kkkgghwk', 'kgggkghwk', '.kkkhhhwk', '..khhkkk.', '...kk....'], TU)
    # head thrown back
    y = -12 + k
    p.art(17, y, BOW + [
        '.kkhhgglgggggggggggghgghhhk..',
        '...kkkggllllllllllgghkkkkk...',
        '....kggkkkgggkkkgggggghk.....',
        '....kkkwwkgggkwwkkgkkghk.....',
        '....kwwwwwkgkwwwwwkkkkhk.....',
        '....kwwkwwkgkwkwwwkkkkhk.....',
        '....kwwwwwkgkwwwwwkgkkhk.....',
        '....khkkkhgghkkkkhggkkhk.....',
        '.....kkkggggggggggkkkkhk.....',
        '.....kkkggggggggggghhhhk.....',
        '....kgggggkkkkgggggggghk.....',
        '....kggggkkkkkkggggggghk.....',
        '....kggggkkkkkkgggggghhk.....',
        '....kggggkkkkkkgggggghhk.....',
        '....kggggkkkkkkggggghhhk.....',
        '....khkkkkkkkkkkkkhhhhk......',
        '.....kkkhhhhhhhhhhhhkk.......',
        '........kkkkkkkkkkkk.........'], TU)
    p.art(13, -7 - k, ['..k..', '.ktk.', 'kwttk', 'kttk.', '.kk..'], TU)
    p.art(46, 1 + k, ['.kk..', '.kttk', 'kwttk', '.ktk.', '..k..'], TU)
    return p


# ---------------------------------------------------------------- Mr. Brimful

WOOD = ('#c47c44', '#7c4030')
VELVET = ('#8c4cb4', '#4a2870')
BR = dict(k=K, t=WOOD[0], u=WOOD[1], g=GOLD[0], h=GOLD[1], c=VELVET[0], d=VELVET[1], s='#f8c498', w='#ffffff')

GLOVE = ['..kk.kk.kk..', '.kwwkwwkwwk.', '.kwwkwwkwwkk', '.kwwkwwkwwkw', 'kkwwwwwwwwkw', 'wkwwwwwwwwww', 'wwwwwwwwwwwk', 'kwwwwwwwwhk.', '.khwwwwhhk..', '..kkkkkkk...']
POINT = ['.....kkkkkk..', 'kkkkkkwwwwwk.', 'kwwwwwwwwwwwk', 'kkkkkkkwwwwwk', '....kwwkwwwwk', '....kkkkwwwhk', '....kwwkwwwhk', '.....kkkwwhk.', '.......kkkk..']
SPAT = ['......kkkkkkk.', '.....kwwwwwhk.', '.....kwkwwwhk.', '..kkkkwwwwhhk.', '.kddkkkwwhhkk.', 'kddkkkkkkkkkk.', 'kkkkkkkkkkkkk.']


def chest(p, x, y, w, h, side):
    """The front and one side of him: planks, corners and bands."""
    a = [(x, y), (x + w, y), (x + w - 2, y + h), (x + 4, y + h)]
    b = [(x + w, y), (x + w + side, y - 3), (x + w + side - 4, y + h - 4), (x + w - 2, y + h)]
    piece(p, b, (WOOD[1], WOOD[1]), [([(x + w, y + 9), (x + w + side, y + 6)], K), ([(x + w, y + 18), (x + w + side, y + 14)], K),
        ([(x + w + side - 5, y - 3), (x + w + side + 1, y - 3), (x + w + side - 2, y + h), (x + w + side - 9, y + h)], GOLD[1])], soft=False)
    piece(p, a, WOOD, [
        ([(x, y + 8), (x + w, y + 8), (x + w, y + 10), (x, y + 10)], WOOD[1]), ([(x, y + 18), (x + w, y + 18), (x + w, y + 20), (x, y + 20)], WOOD[1]),
        ([(x + 11, y + 4), (x + 17, y + 4)], WOOD[1]), ([(x + 25, y + 14), (x + 30, y + 14)], WOOD[1]), ([(x + 12, y + 24), (x + 17, y + 24)], WOOD[1]),
        ([(x, y), (x + 5, y), (x + 9, y + h), (x + 3, y + h)], GOLD[0]), ([(x + 5, y), (x + 9, y + h)], K),
        ([(x + w - 6, y), (x + w + 1, y), (x + w, y + h), (x + w - 7, y + h)], GOLD[0]), ([(x + w - 1, y), (x + w - 3, y + h)], GOLD[1]), ([(x + w - 7, y), (x + w - 8, y + h)], K)], soft=False)
    for i in (3, 12, 22): p.rect(x + 2 + i // 8, y + i, 2, 2, GOLD[1]); p.rect(x + w - 4 - i // 12, y + i, 2, 2, GOLD[1])


def _lower(p, stamp=0):
    """What holds him up, and the box itself."""
    # legs, not up to it. <stamp>: knees out, one foot coming down
    if stamp:
        piece(p, [(48, 64), (59, 66), (62, 72), (57, 80), (51, 80), (54, 73), (46, 70)], VELVET, [([(54, 64), (58, 72), (53, 81), (58, 81), (65, 72), (60, 64)], VELVET[1]), ([(56, 69), (59, 71)], K)])
        p.art(45, 77, SPAT, BR)
        piece(p, [(28, 64), (18, 63), (15, 67), (17, 75), (23, 74), (23, 70), (38, 72), (40, 64)], VELVET, [([(16, 68), (24, 68), (40, 69), (40, 75), (24, 73), (22, 76), (18, 76)], VELVET[1]), ([(18, 66), (21, 68)], K)])
        p.art(8, 70 + stamp, SPAT, BR)
    else:
        piece(p, [(48, 64), (50, 72), (48, 80), (54, 80), (57, 72), (57, 62)], VELVET, [([(53, 62), (54, 72), (51, 81), (56, 81), (59, 60)], VELVET[1])])
        p.art(42, 77, SPAT, BR)
        piece(p, [(30, 64), (22, 71), (22, 80), (28, 80), (29, 74), (39, 66)], VELVET, [([(36, 64), (27, 72), (26, 81), (30, 81), (31, 75), (41, 67)], VELVET[1]), ([(23, 72), (26, 74)], K)])
        p.art(14, 77, SPAT, BR)
    # coat tails behind, and the chest
    piece(p, [(58, 40), (66, 44), (70, 56), (77, 66), (68, 66), (62, 70), (56, 60)], VELVET, [([(66, 44), (66, 58), (78, 67), (62, 72), (58, 60)], VELVET[1])])
    chest(p, 19, 40, 36, 28, 11)
    # a board somebody nailed over a hole, and the scratches from before
    p.poly([(31, 58), (45, 55), (46, 61), (32, 64)], K); p.poly([(32, 59), (44, 56), (45, 60), (33, 63)], BR['s']); p.line([(33, 63), (45, 60)], BR['h'])
    p.dot(34, 60, K); p.dot(43, 58, K); p.line([(36, 60), (40, 59)], BR['h'])
    p.line([(30, 54), (34, 51)], BR['u']); p.line([(31, 56), (36, 52)], BR['u'])


def _shoulders(p):
    # shoulders, lapels, shirt
    piece(p, [(20, 36), (24, 27), (34, 23), (48, 22), (59, 26), (65, 34), (55, 37)], VELVET, [
        ([(54, 24), (55, 38), (67, 35), (60, 25)], VELVET[1]), ([(29, 24), (35, 37), (42, 37), (42, 23)], '#ffffff'), ([(38, 24), (39, 37), (42, 37), (42, 23)], GOLD[1]),
        ([(41, 22), (49, 24), (45, 30), (39, 37)], VELVET[1]), ([(26, 25), (31, 25), (35, 37), (28, 31)], VELVET[1])])
    p.art(27, 25, ['kkk.kkk', 'kggkghk', 'kghghhk', 'kggkghk', 'kkk.kkk'], BR)


def _lid(p, y):
    """His hat."""
    piece(p, [(14, 17 + y), (15, 8 + y), (20, 1 + y), (30, -4 + y), (42, -4 + y), (51, 1 + y), (55, 9 + y), (55, 17 + y)], WOOD, [
        ([(47, -2 + y), (49, 18 + y), (58, 18 + y), (57, 5 + y)], WOOD[1]), ([(14, 9 + y), (56, 6 + y)], WOOD[1]), ([(16, 4 + y), (54, 1 + y)], WOOD[1]), ([(28, 12 + y), (34, 12 + y)], WOOD[1]), ([(33, 5 + y), (38, 5 + y)], WOOD[1]),
        ([(20, -4 + y), (26, -5 + y), (23, 18 + y), (17, 18 + y)], GOLD[0]), ([(26, -4 + y), (23, 18 + y)], K), ([(20, 0 + y), (17, 17 + y)], K),
        ([(42, -6 + y), (47, -4 + y), (50, 18 + y), (44, 18 + y)], GOLD[0]), ([(47, -3 + y), (50, 18 + y)], GOLD[1]), ([(41, -4 + y), (44, 18 + y)], K), ([(48, -3 + y), (51, 17 + y)], K)])
    piece(p, [(9, 15 + y), (57, 14 + y), (59, 17 + y), (57, 20 + y), (10, 21 + y), (8, 18 + y)], GOLD, [([(8, 18 + y), (60, 17 + y), (60, 22 + y), (8, 22 + y)], GOLD[1])])
    for x in (19, 45): p.rect(x, 5 + y, 2, 2, GOLD[1]); p.rect(x, 11 + y, 2, 2, GOLD[1])
    # a dent, and a sticker from another branch
    p.poly([(38, -5 + y), (43, -5 + y), (41, -2 + y)], K)
    p.art(29, y + 1, ['.kkkkkkkk.', 'kwwwwwwwwk', 'kwcwccwcwk', 'kwccwcccwk', 'kwwwwwwkkk', 'kwcccwkwk.', '.kkkkkkk..'], BR)
    p.art(27, 14 + y, ['kkkkkkk', 'kgggghk', 'kgkkghk', 'kgkkghk', 'kgggghk', '.kgghk.', '..kkk..'], BR)


def brimful_calm(k=0):
    """The manager. A small chest on top of a big one: planks, bands, a latch for a nose. He's all front, his hat's the lid, and one hand is always over the lock."""
    p = Room(130, 126)
    # far arm flung wide: all this could be yours, later
    piece(p, [(27, 33), (17, 33), (8, 38), (2, 30), (-3, 33), (5, 45), (10, 47), (18, 42), (28, 42)], VELVET, [
        ([(28, 38), (18, 38), (9, 43), (0, 32), (-4, 34), (4, 47), (11, 50), (30, 45)], VELVET[1]), ([(8, 38), (10, 41)], K)])
    piece(p, [(-5, 34), (-3, 28), (4, 29), (3, 35)], (GOLD[0], GOLD[1]), [([(1, 28), (5, 29), (4, 36), (0, 35)], GOLD[1])])
    p.art(-9, 20 - k, GLOVE, BR)
    _lower(p)
    # the rim, where he opens. He'd rather you didn't look
    piece(p, [(16, 36), (55, 36), (60, 35), (60, 41), (56, 42), (17, 42)], GOLD, [([(16, 40), (56, 40), (68, 36), (68, 40), (56, 44), (16, 44)], GOLD[1])])
    _shoulders(p)
    # lock, and the key somebody left
    p.art(27, 41, ['kkkkkkkkkkk', 'kggggggggHk'.replace('H', 'h'), 'kgkkkkkkghk', 'kgkhhhhkghk', 'kgkhkkhkghk', 'kggkkkkgghk', 'khggggghhhk', '.khhhhhhhk.', '..kkkkkkk..'], BR)
    p.art(20, 44, ['.kkkk......', 'kgggkkkkkk.', 'kgkgkgggggk', 'kgkgkkkkkk.', 'kgghk......', '.kkkk......'], BR)
    # near arm, hand over it
    piece(p, [(47, 24), (57, 26), (63, 36), (65, 48), (61, 54), (50, 55), (42, 53), (42, 47), (51, 47), (55, 44), (52, 36)], VELVET, [
        ([(59, 28), (59, 40), (58, 47), (50, 50), (42, 50), (40, 56), (62, 57), (68, 48), (64, 32)], VELVET[1]), ([(56, 43), (59, 46)], K), ([(54, 46), (56, 50)], K)])
    piece(p, [(38, 46), (43, 45), (44, 54), (39, 55)], GOLD, [([(42, 44), (45, 45), (45, 56), (41, 55)], GOLD[1])])
    p.art(28, 45 + k, ['..kkkkkkk..', '.kwwwwwwwkk', 'kwwkkkwwwwk', '.kkwwwwwwwk', 'kwwkkkwwwwk', '.kkwwwwwwhk', '..kwkkwwwhk', '..kwwwwwhk.', '...kkkkkk..'], BR)
    # head and lid
    y = 8 + k
    p.art(20, y, [
        '............................',
        '...kggkttttttttttttkghk.....',
        '...kggkttuuutttttttkghkkkk..',
        '...khgkttttttttttttkhhkggk..',
        '...kggkkkkkkkkkkkkkkghkghk..',
        '...kgkggggktttttttttkhkggk..',
        '...kkggkkggktttkkkkkkhkhhk..',
        '...kkgkkkkgkttkkkwwktkkkkk..',
        '...kkgkwwkgkggkkkwwktkhk....',
        '...khggkkggkgkkkkkkkkkhk....',
        '...kgkggggkkgkkttuuttkhk....',
        '...kggkkkkkkgghkttttkghk....',
        '.kkkhgkkkkktkkkkkkkkkhhkkkk.',
        'kwwkkkwwwwkkwwkkwwwwwkkkkwwk',
        'kwwwwwwwwwwwwwwwwwwwwwwwwwhk',
        '.khwwwwwwwhhkkhhwwwwwwwwwhk.',
        '..kkhhhhhkkkkkkkkhhhhhhhkk..',
        '...kgggggggggggggggggghk....',
        '...kkkkkkkkkkkkkkkkkkkkk....'], BR)
    _lid(p, y - 21)
    return p


def brimful_riled(k=0):
    """Somebody looked. He comes open at the rim, and there's nothing in there at all."""
    p = Room(130, 126)
    X, Y = p.X, p.Y
    _lower(p, 1 + 2 * k)
    up = -11 - k
    # the inside, and the hinge at his back
    p.poly([(15, 41), (22, 30 + up), (64, 33 + up), (70, 36), (58, 44), (17, 44)], K)
    p.line([(63, 31 + up), (66, 37)], GOLD[1], 2)
    # the back of it: bare boards, a cobweb in the corner, and that's all
    p.poly([(28, 32 + up), (58, 33 + up), (57, 38), (26, 38)], VELVET[1])
    p.line([(26, 35), (58, 35)], K)
    p.art(49, 38 + up, ['wwwwwwwwk', '.w..w..ww', '..ww..w.w', '...w.w..w', '....ww.w.', '......ww.', '.......w.'], BR)
    p.art(35, 29, ['.kkkkk.', 'ksttttk', 'kstuttk', 'kttuttk', 'kttttuk', 'ktttuuk', '.kkkkk.'], BR)
    # the key somebody left, still in the lock
    p.art(27, 41, ['kkkkkkkkkkk', 'kgggggggghk', 'kgkkkkkkghk', 'kgkhhhhkghk', 'kgkhkkhkghk', 'kggkkkkgghk', 'khggggghhhk', '.khhhhhhhk.', '..kkkkkkk..'], BR)
    p.art(20, 44, ['.kkkk......', 'kgggkkkkkk.', 'kgkgkgggggk', 'kgkgkkkkkk.', 'kgghk......', '.kkkk......'], BR)
    piece(p, [(16, 38), (55, 38), (67, 35), (67, 39), (56, 43), (17, 43)], GOLD, [([(16, 41), (56, 41), (68, 37), (68, 41), (56, 45), (16, 45)], GOLD[1])])
    for x, h in ((18, 7), (24, 4), (50, 6)):
        piece(p, [(x, 38), (x + 2, 38 - h), (x + 5, 38)], ('#ffffff', GOLD[1]), [([(x + 3, 38 - h), (x + 6, 39), (x + 3, 39)], GOLD[1])], soft=False)
    # the top half of him, thrown back
    p.X, p.Y = X + 5, Y + up
    # far arm: there's the door
    piece(p, [(28, 25), (20, 27), (13, 28), (5, 23), (-2, 19), (-5, 25), (3, 32), (10, 38), (17, 38), (28, 36)], VELVET, [
        ([(28, 31), (17, 34), (10, 33), (2, 28), (-4, 23), (-7, 25), (2, 34), (9, 41), (19, 41), (28, 40)], VELVET[1]), ([(12, 27), (13, 31)], K), ([(15, 27), (17, 30)], K)])
    piece(p, [(-8, 28), (-10, 22), (-4, 15), (1, 18), (-2, 29)], GOLD, [([(-3, 15), (2, 18), (-1, 30), (-5, 30), (-3, 22)], GOLD[1])])
    p.art(-20, 15 + k, POINT, BR)
    _shoulders(p)
    piece(p, [(17, 34), (55, 34), (66, 31), (66, 35), (56, 39), (18, 39)], GOLD, [([(17, 37), (56, 37), (67, 33), (67, 37), (56, 41), (17, 41)], GOLD[1])])
    for x, h in ((17, 5), (23, 7), (52, 4)):
        piece(p, [(x, 39), (x + 5, 39), (x + 2, 39 + h)], ('#ffffff', GOLD[1]), [([(x + 3, 38), (x + 6, 38), (x + 3, 40 + h)], GOLD[1])], soft=False)
    y = 6
    p.art(20, y, [
        '...kggkttttttttttttkghk.....',
        '...khgkkktttttttkkkkhhkkkk..',
        '...kgkgkkkktttkkkkttkhkggk..',
        '...kkggggkkktkkkkkkttkkghk..',
        '...kkgkkkgkkkkkwwkkkttkggk..',
        '...kkgwwkgkggkkwwkktkhkhhk..',
        '...khgggggkgkkkkkkkkkhkkkk..',
        '...kgkkkkkkgkktttttttkhk....',
        '...kggktttkgghkttuuukghk....',
        '.kkkkkkkkkkkkkkkkkkkkhhkkkk.',
        'kwwkkkwwwwkkwwkkwwwwwkkkkwwk',
        'kwwwwwwwwwwwwwwwwwwwwwwwwwhk',
        '.khwwwwhhhhkkkkhhhhwwwwwwhk.',
        '..kkkkkkkkkkkkkkkkkkkhhhkk..',
        '...kkkkkkkkkkkkkkkkkkkkk....',
        '...kgggggggggggggggggggk....',
        '...khhhhhhhhhhhhhhhhhhhk....',
        '...kggkttttttttttttkghk.....',
        '...khgkttuuutttttttkhhk.....',
        '...kkkkkkkkkkkkkkkkkkkk.....'], BR)
    _lid(p, y - 21)
    # near arm: holding his lid down. It's the wrong one
    piece(p, [(49, 25), (59, 22), (69, 17), (74, 12), (69, 6), (60, 0), (64, -7), (74, -2), (82, 5), (85, 12), (81, 20), (71, 27), (60, 34), (53, 34)], VELVET, [
        ([(53, 32), (62, 28), (73, 21), (79, 13), (76, 5), (65, -4), (67, -8), (84, 2), (88, 12), (84, 22), (72, 30), (60, 38), (53, 37)], VELVET[1]), ([(73, 12), (74, 12)], K)])
    piece(p, [(56, -1), (61, -10), (69, -6), (64, 4)], GOLD, [([(60, 0), (66, -8), (70, -6), (64, 5)], GOLD[1])])
    p.art(48, -13 - k, ['...kkkkkkk..', '.kkwwwwwwwk.', 'kwwkkwwwwwwk', '.kkwwwwwwwwk', 'kwwkkwwwwwwk', '.kkwwwwwwwwk', 'kwwkkwwwwwhk', '.kkwwwwwwhk.', '...kkkkkkk..'], BR)
    p.X, p.Y = X, Y
    return p


CAST = dict(Snout=[snout_calm, snout_riled], Sip=[sip_calm, sip_riled], Turnkey=[turnkey_calm, turnkey_riled], Brimful=[brimful_calm, brimful_riled])


def frames(name):
    calm, riled = CAST[name]
    return cut([calm(), calm(1), riled(), riled(1)])


if __name__ == '__main__':
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../DarkWorld/Foes/Hoard')
    for name in CAST:
        sheet(frames(name), os.path.join(out, name + '.png'), 10, times=2)
