"""
Bone Choir's people. Each is one of the Dungeon's own, and what they do in the choir has grown into their shape.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'BoneChoir')
# light, mid, dark
BONE = ('#fffbe8', '#ecdcb4', '#a8907c')
COAT = ('#6f8ae0', '#40539c', '#283264')
HAIR = ('#ffffff', '#c8c4e8', '#8078b0')
RED = ('#ff4a5e', '#ff4a5e', '#b01e3c')
GOLD = ('#ffe27a', '#f2a922', '#a8907c')
FIRE = ('#d8a8ff', '#9a4cf0', '#5a22a8')
PALE = ('#ffffff', '#dccff0', '#9a86c4')
BLACK = (INK, INK, INK)
RUST = ('#ffb46c', '#e06a30', '#8c3428')
STEEL = ('#dfe6f4', '#98a4c4', '#5c668c')
WOOD = ('#d08a5a', '#8c4632', '#4c2430')
IVORY = ('#ffffff', '#fff6dc', '#c8b49c')
FELT = ('#ff4a5e', '#d42c4c', '#8a1a3c')
COVER = ('#6cc4ff', '#2f74e0', '#2042a0')
BOB = ('#6a64b8', '#36306c', '#1e1a40')
PAPER = ('#ffffff', '#f4ecd8', '#b8a8b8')


def blob(pts, k=6):
    return lambda q: q.poly(curve(list(pts) + [pts[0]], k), '#ffffff')


def L(pts, w, e=None):
    return lambda q: limb(q, pts, w, '#ffffff', e)


def poly(pts):
    return lambda q: q.poly(pts, '#ffffff')


def spine(p, pts, w, e=None, every=4):
    """A string of vertebrae: beads along a line, the first drawn on top."""
    line = curve(pts)
    beads, last = [], None
    for i, (x, y) in enumerate(line):
        if last is None or (x - last[0]) ** 2 + (y - last[1]) ** 2 >= every ** 2:
            beads.append((x, y, w + ((w if e is None else e) - w) * i / len(line)))
            last = (x, y)
    for x, y, s in reversed(beads):
        layer(p, lambda q: q.ell(round(x - s / 2), round(y - s / 2), round(s), round(s), '#ffffff'), BONE)


# ------------------------------------------------------------------ Skeletron, conducting: a great skull with a maestro's
# mane, his spine curled up into a clef, and two hands that were never joined on
def mori(f):
    r, u = f >= 2, f % 2
    p = Pix(76, 74)
    b = u
    # the clef: out from under the coat, round and in on itself
    spine(p, [(45, 53), (42, 60), (45, 68), (54, 71), (62, 67), (62, 60), (55, 58), (52, 63)], 7, 4, 4)
    # the tails of his coat, flying
    k = -6 if r else 0
    layer(p, poly([(48, 42 + b), (57, 44 + b), (66, 41 + k + b), (73, 33 + k + b), (71, 45 + k + b), (60, 53 + b), (47, 54)]), COAT)
    layer(p, poly([(47, 46 + b), (58, 50 + b), (67, 51 + k // 2 + b), (73, 46 + k // 2 + b), (69, 56 + k // 2 + b), (58, 58), (45, 55)]), COAT)
    # a narrow coat, bent over the stand: collar up, waist in, a shirt gone yellow
    layer(p, poly([(33, 38 + b), (40, 33 + b), (51, 35 + b), (56, 42 + b), (53, 50), (49, 55), (41, 55), (39, 48 + b)]), COAT)
    layer(p, poly([(34, 38 + b), (41, 37 + b), (44, 45 + b), (42, 53), (39, 47 + b)]), HAIR)
    layer(p, poly([(41, 35 + b), (47, 35 + b), (47, 45 + b), (43, 53), (44, 45 + b)]), COAT)
    p.dot(41, 43 + b, INK); p.dot(41, 47 + b, INK)
    # mane, blown back
    s = 2 * u if r else u
    layer(p, poly([(20, 5 + b), (30, 0 + b), (42, 1 + b), (54, 0 + s + b), (51, 6 + b), (63, 8 + s + b), (55, 13 + b), (66, 19 + s + b), (55, 21 + b), (62, 30 + s + b), (49, 29 + b), (50, 36 + b), (40, 31 + b)]), HAIR)
    for a, c_ in (((44, 8), (52, 5)), ((47, 15), (57, 17)), ((46, 22), (54, 27))):
        p.line([(a[0], a[1] + b), (c_[0], c_[1] + b)], HAIR[2])
    # jaw
    j = 5 if r else 1
    layer(p, poly([(15, 27 + j + b), (35, 27 + j + b), (38, 22 + b), (41, 27 + b), (36, 34 + j + b), (19, 35 + j + b), (15, 31 + j + b)]), BONE)
    if r:
        p.rect(17, 28 + b, 18, 4, INK)
    # skull
    layer(p, blob([(11, 16 + b), (14, 8 + b), (22, 3 + b), (33, 3 + b), (42, 9 + b), (44, 18 + b), (40, 25 + b), (34, 29 + b), (24, 29 + b), (16, 28 + b), (12, 22 + b)]), BONE)
    for x in range(16, 34, 3):
        p.rect(x, 27 + b, 1, 3, INK)
        p.rect(x + 1, 27 + j + b, 1, 3, INK)
    # sockets, nose
    layer(p, blob([(13, 15 + b), (17, 13 + b), (21, 16 + b), (20, 21 + b), (15, 21 + b)]), BLACK, False)
    layer(p, blob([(25, 15 + b), (30, 12 + b), (36, 15 + b), (35, 22 + b), (27, 22 + b)]), BLACK, False)
    p.art(21, 21 + b, ['.k.', 'kkk'], {'k': INK})
    if r:
        p.art(15, 16 + b, ['r..', 'rrr', '.rr'], {'r': RED[0]}); p.art(28, 16 + b, ['...r', 'rrrr', 'rrr.'], {'r': RED[0]})
        p.line([(12, 11 + b), (20, 15 + b)], INK, 2); p.line([(25, 14 + b), (36, 9 + b)], INK, 2)
    else:
        p.art(15, 17 + b, ['gg', 'gg'], {'g': GOLD[0]}); p.art(28, 17 + b, ['ggg', 'ggg'], {'g': GOLD[0]})
        p.line([(12, 13 + b), (19, 10 + b)], INK); p.line([(26, 9 + b), (35, 12 + b)], INK)
    # a crack over the temple
    p.line([(37, 7 + b), (35, 10 + b), (38, 12 + b)], BONE[2])
    # bow tie, crooked
    layer(p, rows(33, 37 + b, ['aa...aa', 'aaaaaaa', 'aaaaaaa', 'aa...aa']), RED)
    # hands
    if r:
        # the stick hand right up, the other clawing at you
        y = 1 + u
        stick(p, 5, y + 14, 9, y - 1)
        hand(p, 2, 38 - 3 * u, True)
        fist(p, 0, y + 13)
    else:
        y = 45 - 2 * u
        stick(p, 7, y + 3, 1, y - 13)
        fist(p, 3, y)
        hand(p, 21, 50 + 2 * u, False)
    return p


def stick(p, x0, y0, x1, y1):
    def draw(q):
        q.line([(x0, y0), (x1, y1)], GOLD[0]); q.line([(x0 + 1, y0), (x1 + 1, y1)], GOLD[1])
    part(p, draw, INK)


def cuff(p, x, y, w):
    layer(p, rows(x, y, ['a' * w] * 3), COAT)
    p.dot(x + w // 2, y + 1, GOLD[0])


def fist(p, x, y):
    cuff(p, x + 3, y + 10, 9)
    layer(p, rows(x, y, ['..aaaaaaa...', '.aaaaaaaaaa.', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', '.aaaaaaaaaaa', '..aaaaaaaaa.', '...aaaaaaa..']), BONE)
    for k in (3, 5):
        p.rect(x, y + k, 6, 1, INK)
    p.rect(x + 1, y + 7, 4, 1, INK)


def hand(p, x, y, claw):
    """Open, fingers up; as a claw it reaches forward."""
    if claw:
        for a, b in (((8, 3), (0, 1)), ((8, 6), (-1, 6)), ((8, 9), (0, 11)), ((11, 3), (9, -4))):
            layer(p, L([(x + 1 + a[0], y + a[1] + 4), (x + 1 + (a[0] + b[0]) / 2, y + b[1] + 2), (x + 1 + b[0], y + b[1] + 5)], 3, 2), BONE)
        layer(p, rows(x + 15, y + 4, ['aaa'] * 9), COAT)
        layer(p, blob([(x + 7, y + 5), (x + 13, y + 3), (x + 17, y + 8), (x + 13, y + 13), (x + 7, y + 12)]), BONE)
    else:
        for dx, h in ((0, 5), (3, 1), (6, 0), (9, 2)):
            layer(p, L([(x + 2 + dx * .9, y + 9), (x + 1 + dx * 1.2, y + h)], 3, 2), BONE)
        layer(p, L([(x + 10, y + 12), (x + 15, y + 8)], 3, 2), BONE)
        cuff(p, x + 2, y + 16, 9)
        layer(p, rows(x + 1, y + 8, ['.aaaaaaaa.', 'aaaaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa', '.aaaaaaaa.', '..aaaaaa..']), BONE)


def boa(p, pts):
    """Feathers: fat and thin by turns, dark in between."""
    line, beads = curve(pts), []
    for x, y in line:
        if not beads or (x - beads[-1][0]) ** 2 + (y - beads[-1][1]) ** 2 >= 7:
            beads.append((x, y))
    q = Pix(p.w, p.h)
    for i, (x, y) in enumerate(beads):
        w = 6 if i % 2 == 0 else 4
        q.ell(round(x - w / 2), round(y - w / 2), w, w, RED[0])
    for x, y in beads[1::2]:
        q.dot(round(x), round(y), RED[2]); q.dot(round(x) - 1, round(y) + 1, RED[2])
    q.outline(INK)
    p.im.alpha_composite(q.im)


# ------------------------------------------------------------------ the Cursed Skull, a diva: a skull with her head thrown
# back, her fire done up on top, and the rest of it draped where a body would have been
def mezza(f):
    r, u = f >= 2, f % 2
    p = Pix(54, 58)
    s = 1 if u else -1
    # her hair: the flame, piled high and tipped back
    layer(p, blob([(22, 12), (24, 5), (30, 2), (33, 5 + s), (38, 1 + s), (39, 6), (46, 4 + s), (43, 10), (50, 12 + s), (42, 16), (45, 21 + s), (36, 21), (29, 19)]), FIRE)
    p.line(curve([(29, 12), (31, 7), (36, 5)]), FIRE[0]); p.line(curve([(34, 16), (38, 11), (43, 9)]), FIRE[2])
    # the boa, where it goes behind
    up = -5 if r else 0
    boa(p, [(23, 27), (32, 25), (38, 29), (45, 27 + up // 2), (49, 21 + up + s)])
    # the gown: fire in the shape of someone with her hip out, nobody in it. The train goes on for a while
    layer(p, poly([(20, 25), (26, 25), (27, 30), (24, 35), (30, 40), (31, 46), (37, 51), (45, 53), (52, 50 + s), (50, 55), (40, 57), (16, 57), (8, 56), (13, 52), (18, 47), (17, 40), (19, 35), (17, 30)]), FIRE)
    p.line(curve([(23, 37), (25, 44), (21, 51), (15, 54)]), FIRE[0]); p.line(curve([(27, 43), (28, 49), (37, 55)]), FIRE[2])
    # and where it comes round the front
    boa(p, [(24, 27), (15, 27), (10, 32), (14, 37), (23, 38), (32, 40), (37, 45), (43, 43 + up // 2), (46, 37 + up + s)])
    layer(p, rows(21, 25, ['.aa.', 'aaaa', '.aa.']), GOLD)
    # jaw
    j = 5 if r else 1
    layer(p, poly([(8, 17 + j), (11, 21 + j), (17, 22 + j), (23, 18 + j // 2), (27, 14), (22, 13), (18, 17 + j // 2), (12, 17 + j)]), PALE)
    if r:
        layer(p, poly([(9, 16), (21, 16), (19, 19), (17, 22), (11, 22)]), BLACK, False)
        p.rect(12, 21, 4, 2, RED[0])
    # skull, tipped back to sing at the gallery
    layer(p, blob([(4, 10), (7, 4), (13, 1), (21, 1), (27, 5), (28, 11), (25, 15), (20, 16), (18, 18), (10, 18), (7, 14)]), PALE)
    for x in (11, 14, 17):
        p.rect(x, 15, 1, 3, INK)
    p.dot(7, 12, INK); p.dot(8, 13, INK)
    if r:
        layer(p, blob([(7, 7), (10, 5), (12, 8), (10, 11), (8, 10)]), BLACK, False); layer(p, blob([(15, 7), (19, 5), (23, 8), (20, 12), (16, 11)]), BLACK, False)
        p.rect(9, 7, 2, 2, RED[0]); p.rect(18, 7, 2, 2, RED[0])
    else:
        # eyes shut, painted lids, lashes out
        p.rect(8, 7, 4, 1, FIRE[1]); p.rect(15, 7, 6, 1, FIRE[1])
        p.art(7, 8, ['kkkkk', 'k.k.k'], {'k': INK}); p.art(14, 8, ['kkkkkkkk', 'k..k..k.'], {'k': INK})
    p.rect(20, 12, 3, 1, RED[0])
    # a rose, where an ear would be
    layer(p, rows(24, 9, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), RED); p.dot(26, 11, RED[2]); p.dot(27, 10, RED[2])
    return p


# ------------------------------------------------------------------ Angry Bones, the tenor: four hundred years of deep
# breaths. All of him has gone to chest, and what was left over is legs
def tibias(f):
    r, u = f >= 2, f % 2
    p = Pix(60, 68)
    b = u + 7
    big = 2 if r else 0
    # legs: far too thin for this, up on their toes
    for hip, knee, foot in (((36, 43), (40, 50), (36, 57)), ((28, 44), (24, 50), (27, 57))):
        layer(p, L([(hip[0], hip[1] + 7), (knee[0], knee[1] + 7), (foot[0], foot[1] + 7)], 4, 3), BONE)
        layer(p, rows(foot[0] - 6, 63, ['...aaaaa', '.aaaaaaa', 'aaaaa.aa']), RUST)
    # the arm behind, thrown at the back row
    layer(p, L([(20, 22 + b), (11, 21 + b), (6, 13 + b - 2 * big)], 5, 4), RUST)
    open_hand(p, 1, 5 + b - 2 * big)
    # his tails, and the coat that hasn't met in the middle for years
    layer(p, poly([(38, 34 + b), (45, 32 + b), (51, 42 + b), (55, 50 - big + b), (46, 47 + b), (42, 51 + b), (36, 43 + b)]), RUST)
    # chest: a barrel of ribs
    layer(p, blob([(12 - big, 29 + b), (15 - big, 21 + b), (24, 17 + b), (35, 18 + b), (42, 24 + b), (42, 34 + b), (36, 42 + b), (27, 45 + b), (17 - big, 40 + b), (12 - big, 35 + b)]), BLACK)
    for i, y in enumerate((22, 27, 32, 37, 42)):
        x = (15, 11, 10, 12, 18)[i] - big
        layer(p, L([(37, y - 3 + b), (28, y + b), (x + 7, y + b), (x + 2, y - 2 + b)], 4, 4), BONE, False)
    layer(p, L([(21 - big, 21 + b), (18 - big, 28 + b), (20 - big, 35 + b)], 3, 3), BONE)
    layer(p, blob([(33, 17 + b), (40, 18 + b), (46, 26 + b), (45, 36 + b), (38, 44 + b), (31, 46 + b), (35, 36 + b), (35, 26 + b)]), RUST)
    for y in (27, 33, 39):
        p.dot(36 - (y == 39), y + b, GOLD[0]); p.dot(36 - (y == 39), y + 1 + b, GOLD[1])
    # ruff
    layer(p, rows(19, 14 + b, ['..aa.aa.aa.aa..', 'aaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaa', '.aa.aa.aa.aa.a.']), IVORY)
    # head tipped back to reach the gallery, and most of it mouth
    j = 3 if r else 1
    layer(p, poly([(15 - j // 2, 9 + j + b), (18, 13 + j + b), (26, 14 + j + b), (32, 9 + b), (30, 6 + b), (24, 10 + b)]), BONE)
    layer(p, poly([(16, 8 + b), (25, 8 + b), (27, 11 + b), (20, 12 + b + j), (16, 10 + b + j)]), BLACK, False)
    p.rect(19, 11 + j + b, 4, 1, RED[0])
    layer(p, blob([(15, 3 + b), (16, -2 + b), (22, -5 + b), (30, -4 + b), (34, 2 + b), (31, 8 + b), (25, 9 + b), (17, 9 + b)]), BONE)
    for x in (18, 21, 24):
        p.rect(x, 8 + b, 1, 2, INK)
    e = RED[0] if r else GOLD[0]
    p.art(16, 0 + b, ['.kk..kkk.', 'kkk.kkkkk', 'kek.kkekk', 'kkk.kkkkk', '.....kkk.'] if r else ['.........', 'kkk.kkkkk', 'kek.kkekk', '.kk..kkk.'], {'k': INK, 'e': e})
    p.dot(18, 5 + b, INK); p.dot(19, 6 + b, INK)
    # the helmet he was buried in, a size too big and slipping off the back
    layer(p, blob([(20, -4 + b), (25, -7 + b), (33, -6 + b), (38, 0 + b), (37, 6 + b), (30, 0 + b)]), STEEL)
    layer(p, L([(18, -4 + b), (28, -1 + b), (38, 8 + b)], 3, 3), STEEL)
    # the near arm: hand on his heart, or both flung out
    if r:
        layer(p, L([(40, 24 + b), (48, 23 + b), (53, 15 + b)], 6, 4), RUST)
        open_hand(p, 49, 6 + b)
    else:
        layer(p, L([(41, 24 + b), (43, 33 + b), (33, 34 + b), (27, 31 + b)], 6, 4), RUST)
        layer(p, rows(20, 27 + b, ['...aaa', '.aaaaaa', 'aaaaaaa', 'aaaaaaa', '.aaaaa']), BONE)
        p.rect(20, 29 + b, 3, 1, INK); p.rect(20, 31 + b, 3, 1, INK)
    return p


def open_hand(p, x, y):
    layer(p, rows(x, y, ['a..a..a..', 'a..a..a..', 'aa.a.aa.a', '.aaaaa.aa', '.aaaaaaa.', '..aaaaa..', '...aaa...']), BONE)


# ------------------------------------------------------------------ the piano: a fencing master with a back like a wall,
# because it is one. The keys are his cuffs, his shirt front and his teeth
def upright(f):
    r, u = f >= 2, f % 2
    p = Pix(66, 62)
    b = u
    dx = -3 if r else 0
    at = lambda pts: [(x + dx, y + b) for x, y in pts]
    # legs: hose, and a pedal for each foot
    if r:
        legs = (((44, 44), (53, 48), (60, 57)), ((32, 44), (21, 46), (20, 57)))
    else:
        legs = (((44, 45), (47, 51), (46, 57)), ((35, 45), (34, 51), (33, 57)))
    for leg in legs:
        layer(p, L(leg, 6, 3), IVORY)
        x = int(leg[2][0])
        layer(p, rows(x - 6, 57, ['.....aaaa', 'aaaaaaaaa', 'aaaaaaaaa']), GOLD)
    # his far arm: behind him for balance, or tucked in the small of his back
    if r:
        layer(p, L(at([(46, 22), (55, 21), (58, 12)]), 6, 4), FELT)
        layer(p, rows(57 + dx, 6 + b, ['.aaa', 'aaaaa', 'aaaaa', '.aaa']), IVORY)
    # the case
    layer(p, poly(at([(28, 14), (47, 12), (51, 28), (50, 47), (29, 47), (27, 30)])), WOOD)
    layer(p, poly(at([(33, 36), (46, 36), (46, 44), (34, 44)])), WOOD)
    # the shelf of keys, out in front like a chin held high
    layer(p, poly(at([(12, 31), (31, 30), (31, 36), (24, 37), (15, 36)])), WOOD)
    layer(p, poly(at([(11, 27), (31, 26), (31, 31), (11, 32)])), IVORY)
    for i, x in enumerate(range(13, 31, 3)):
        p.rect(x + dx, 27 + b, 1, 5, INK)
        if i % 3 != 2:
            p.rect(x + dx, 27 + b, 2, 3, INK)
    layer(p, L(at([(17, 37), (22, 41), (29, 43)]), 3, 3), WOOD)
    # under the lid: him
    layer(p, poly(at([(26, 6), (45, 5), (48, 16), (28, 20)])), BLACK)
    if r:
        p.art(28 + dx, 9 + b, ['rr....rr', '.rrr.rrr', '..r...r.'], {'r': RED[0]})
        layer(p, rows(26 + dx, 14 + b, ['aaaaaaaaaaaa', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa']), IVORY)
        for x in range(28, 38, 3):
            p.rect(x + dx, 14 + b, 1, 2, INK)
    else:
        p.art(28 + dx, 10 + b, ['gggg.gggg', '..gg..gg.'], {'g': GOLD[0]})
        # a moustache: four naturals and three sharps
        layer(p, rows(25 + dx, 14 + b, ['..aaaaaaaa..', 'aaaaaaaaaaaa', 'aa...aa...aa']), IVORY)
        for x in (28, 31, 34):
            p.rect(x + dx, 14 + b, 1, 2, INK)
    # the lid, worn like a hat
    if r:
        layer(p, poly(at([(47, 11), (42, 9), (27, 1), (30, 0), (48, 5)])), WOOD)
    else:
        layer(p, poly(at([(23, 5), (46, 1), (49, 3), (49, 7), (24, 9)])), WOOD)
    # the arm that matters, brass at the shoulder, and a tuning fork with a point to make
    if r:
        fork(p, 13 + dx, 21 + b, True)
        layer(p, L(at([(41, 22), (29, 23), (17, 21)]), 7, 5), FELT)
        layer(p, rows(12 + dx, 18 + b, ['.aaaa.', 'aaaaaa', 'aaaaaa', '.aaaa.']), IVORY)
    else:
        fork(p, 14 + dx, 20 + b, False)
        layer(p, L(at([(43, 23), (36, 34), (24, 25), (17, 21)]), 7, 5), FELT)
        layer(p, rows(12 + dx, 18 + b, ['.aaaa.', 'aaaaaa', 'aaaaaa', '.aaaa.']), IVORY)
    layer(p, rows(39 + dx, 18 + b, ['..aaaa..', '.aaaaaa.', 'aaaaaaaa', 'a.a.aa.a']), GOLD)
    return p


def fork(p, x, y, out):
    def draw(q):
        if out:
            q.rect(x - 4, y - 1, 6, 2, GOLD[1]); q.rect(0, y - 3, x - 4, 1, STEEL[0]); q.rect(0, y + 2, x - 4, 1, STEEL[1]); q.rect(x - 5, y - 3, 1, 6, STEEL[1])
        else:
            q.rect(x, y - 4, 2, 10, GOLD[1]); q.rect(x - 2, y - 5, 6, 1, STEEL[1]); q.rect(x - 2, y - 21, 1, 17, STEEL[0]); q.rect(x + 3, y - 21, 1, 17, STEEL[1])
    part(p, draw, INK)


# ------------------------------------------------------------------ Water Bolt, the page turner: her covers are a cloak she
# can shut herself up in. A finger to her lips, and the last page behind her back
def paige(f):
    r, u = f >= 2, f % 2
    p = Pix(62, 58)
    b = u
    # her covers
    if r:
        layer(p, poly([(33, 20 + b), (44, 4 + b), (60, 1 + 2 * u), (60, 32 + 2 * u), (50, 42 + b), (37, 44 + b)]), COVER)
        layer(p, poly([(34, 21 + b), (45, 8 + b), (56, 6 + 2 * u), (56, 29 + 2 * u), (48, 37 + b), (37, 41 + b)]), PAPER)
        for k in (0, 4, 8, 12):
            p.line([(40, 23 + k + b), (53, 13 + k + u)], PAPER[2])
        layer(p, poly([(26, 20 + b), (17, 6 + b), (4, 5 + 2 * u), (5, 30 + 2 * u), (14, 38 + b), (25, 42 + b)]), COVER)
        layer(p, poly([(25, 21 + b), (17, 10 + b), (8, 9 + 2 * u), (9, 28 + 2 * u), (16, 34 + b), (25, 38 + b)]), PAPER)
        for k in (0, 4, 8, 12):
            p.line([(11, 14 + k + u), (21, 22 + k + b)], PAPER[2])
    # feet, toes in
    for x in (24, 33):
        layer(p, L([(x + 2, 44), (x + 1, 49), (x + 1, 54)], 3, 3), COVER)
        layer(p, rows(x - 3, 54, ['..aaaaa', 'aaaaaaa']), BLACK)
    # the skirt: pages, a great many
    layer(p, poly([(24, 30 + b), (34, 30 + b), (39, 38 + b), (44, 46 + b), (38, 49), (33, 47), (28, 50), (22, 47), (16, 48 + b), (20, 39 + b)]), PAPER)
    for a, z in (((25, 35), (21, 46)), ((28, 35), (27, 48)), ((32, 35), (33, 46)), ((34, 36), (39, 46))):
        p.line([(a[0], a[1] + b), (z[0], z[1])], PAPER[2])
    layer(p, poly([(24, 21 + b), (33, 20 + b), (35, 31 + b), (24, 32 + b)]), COVER)
    if not r:
        # shut: down her back like a beetle's
        layer(p, poly([(30, 18 + b), (40, 17 + b), (49, 26 + b), (53, 40 + b), (51, 50), (44, 47), (37, 36 + b), (32, 27 + b)]), COVER)
        layer(p, poly([(47, 27 + b), (50, 30 + b), (55, 41 + b), (53, 49), (51, 48), (50, 38 + b)]), PAPER)
        p.line(curve([(35, 22 + b), (42, 28 + b), (47, 42 + b)]), GOLD[1])
    # her head, bent over: a bob, cut straight, and round glasses
    layer(p, blob([(16, 12 + b), (19, 5 + b), (27, 2 + b), (36, 5 + b), (39, 13 + b), (38, 22 + b), (31, 23 + b), (22, 22 + b)]), BOB)
    layer(p, blob([(15, 13 + b), (19, 10 + b), (27, 10 + b), (29, 16 + b), (26, 21 + b), (19, 21 + b), (15, 18 + b)]), PAPER)
    layer(p, poly([(15, 11 + b), (19, 5 + b), (28, 5 + b), (31, 12 + b), (24, 11 + b), (16, 13 + b)]), BOB)
    # the ribbon that marks her place
    layer(p, poly([(33, 2 + b), (36, 2 + b), (41, 9 + b), (42, 20 + b + u), (39, 18 + b), (38, 11 + b)]), RED)
    g = RED[0] if r else INK
    p.art(15, 13 + b, ['kkkk.kkkk', 'kwwkkkwwk', 'kwgk.kwgk', 'kkkk.kkkk'], {'k': INK, 'w': '#ffffff', 'g': g})
    if r:
        p.art(18, 18 + b, ['kkkk', 'k..k'], {'k': INK})
        # both hands up, and water in them
        layer(p, L([(25, 25 + b), (18, 29 + b), (11, 24 + b)], 4, 3), COVER)
        drop(p, 3, 13 - 2 * u)
        layer(p, rows(8, 21 + b, ['.aa.', 'aaaa', 'aaaa', '.aa.']), PAPER)
        layer(p, L([(33, 25 + b), (41, 29 + b), (47, 23 + b)], 4, 3), COVER)
        drop(p, 45, 11 + 2 * u)
        layer(p, rows(46, 20 + b, ['.aa.', 'aaaa', 'aaaa', '.aa.']), PAPER)
    else:
        # shhh
        layer(p, L([(30, 26 + b), (22, 31 + b), (15, 27 + b)], 5, 4), COVER)
        layer(p, rows(13, 18 + b, ['..aa.', '..aa.', '..aa.', '.aaaa', 'aaaaa', 'aaaaa', '.aaa.']), PAPER)
        # and what she isn't telling you
        layer(p, poly([(46, 28 + b), (57, 24 + b), (60, 35 + b), (49, 39 + b)]), IVORY)
        for k in (0, 3, 6):
            p.line([(50 + k // 3, 30 + k + b), (56 + k // 3, 28 + k + b)], IVORY[2])
        p.art(52, 28 + b, ['kk', '.k', 'k.', '.k', 'kk'], {'k': INK})
    return p


def drop(p, x, y):
    layer(p, rows(x, y, ['...aa...', '..aaaa..', '.aaaaaa.', '.aaaaaa.', '.aaaaaa.', '..aaaa..']), COVER)
    p.rect(x + 2, y + 2, 1, 2, '#ffffff')


FOES = {'Mori': mori, 'Mezza': mezza, 'Tibias': tibias, 'Upright': upright, 'Paige': paige}

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    made = []
    for name, draw in FOES.items():
        frames = [draw(i) for i in range(4)]
        made.append(os.path.join(OUT, name + '.png'))
        print(name, [len(colours(f.im)) for f in frames])
        sheet(frames, made[-1], most=17)
    if len(sys.argv) > 1:
        contact(made, sys.argv[1], 2, (60, 50, 90, 255))
