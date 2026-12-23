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


FOES = {'Mori': mori, 'Mezza': mezza}

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    made = []
    for name, draw in FOES.items():
        frames = [draw(i) for i in range(4)]
        made.append(os.path.join(OUT, name + '.png'))
        print(name, [len(colours(f.im)) for f in frames])
        sheet(frames, made[-1], most=14)
    if len(sys.argv) > 1:
        contact(made, sys.argv[1], 2, (60, 50, 90, 255))
