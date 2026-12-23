"""The house chapter's enemies: Terraria's chair, chest, clock, slime, zombie and demon eye, as Darkners."""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(__file__), '..', '..', 'DarkWorld', 'Foes')
K, WH = '#000000', '#ffffff'
WOOD, GOLD, RED, PLUM = '#b0603a', '#ffc21a', '#e8203c', '#6a3ad8'


def glove(p, x, y):
    p.rect(x + 1, y, 4, 6, WH); p.rect(x, y + 1, 6, 4, WH)


# ------------------------------------------------------------------ the chair: a footman nobody ever sits on
def chair(f):
    riled, up = f >= 2, f % 2
    p = Pix(42, 50)
    b = up
    # four chair legs, the front two in white shoes
    p.rect(13, 32, 2, 9, WOOD); p.rect(27, 32, 2, 9, WOOD)
    p.rect(8, 32, 3, 13, WOOD); p.rect(31, 32, 3, 13, WOOD)
    p.rect(4, 44, 8, 3, WH); p.rect(27, 44, 8, 3, WH)
    # arms
    if riled:
        p.line([(12, 21 + b), (6, 19 + b), (4, 11 + b * 2)], WOOD, 2); p.line([(30, 21 + b), (37, 19 + b), (36, 12 + b * 2)], WOOD, 2)
        glove(p, 1, 5 + b * 2); glove(p, 34, 6 + b * 2)
    else:
        p.line([(12, 18 + b), (4, 19 + b), (3, 23 + b)], WOOD, 2); p.line([(30, 18 + b), (38, 19 + b), (38, 23 + b)], WOOD, 2)
        glove(p, 0, 22 + b); glove(p, 36, 22 + b)
    # the back is the head: two posts, a face on the slats, and daylight under it
    p.rect(11, 0 + b, 3, 28, WOOD); p.rect(28, 0 + b, 3, 28, WOOD); p.rect(11, 3 + b, 20, 3, WOOD); p.rect(11, 16 + b, 20, 4, WOOD)
    p.rect(14, 6 + b, 14, 10, K)
    if riled:
        p.art(16, 8 + b, ['w........w', 'ww......ww', '.www..www.'], {'w': WH}); p.art(16, 12 + b, ['wwwwwwwwww', 'w.ww.ww.ww'], {'w': WH})
    else:
        p.rect(17, 8 + b, 2, 5, WH); p.rect(23, 8 + b, 2, 5, WH)
    p.art(17, 18 + b, ['w......w', 'www..www', 'wwwwwwww', 'www..www', 'w......w'], {'w': WH})
    # the seat, cushion and all
    p.rect(8, 26 + b, 26, 4, PLUM); p.rect(6, 30 + b, 30, 3, WOOD); p.rect(8, 30 + b, 26, 1, K)
    return p.outline(K)


# ------------------------------------------------------------------ the chest: hooded, keeps everything
def chest(f):
    riled, up = f >= 2, f % 2
    p = Pix(42, 44)
    o = 10 + 2 * up if riled else 6 + up
    t = 23 - o
    p.rect(9, 38, 6, 4, GOLD); p.rect(27, 38, 6, 4, GOLD)
    p.rect(5, 23, 32, 16, WOOD); p.rect(6, 22 - o, 30, o + 2, K)
    # the lid
    p.poly([(5, t), (5, t - 5), (9, t - 10), (14, t - 12), (27, t - 12), (32, t - 10), (36, t - 5), (36, t)], WOOD)
    # Terraria's gold bands
    p.rect(5, t - 1, 32, 2, GOLD); p.rect(5, 23, 32, 2, GOLD); p.rect(5, 23, 3, 16, GOLD); p.rect(34, 23, 3, 16, GOLD)
    p.rect(18, t - 12, 6, 12, GOLD)
    if riled:
        for x in (8, 14, 24, 30):
            p.poly([(x, t + 1), (x + 4, t + 1), (x + 2, t + 5)], WH)
        p.poly([(15, 21), (26, 21), (26, 33 + up), (23, 36 + up), (18, 36 + up), (15, 33 + up)], RED); p.rect(20, 23, 1, 9, K)
    else:
        p.rect(12, t + 2, 3, 4, WH); p.rect(25, t + 2, 3, 4, WH)
        p.rect(17, 23, 8, 9, GOLD); p.rect(20, 25, 2, 5, K)
    return p.outline(K)


# ------------------------------------------------------------------ the slime: crown two sizes too big
def slime(f):
    riled, up = f >= 2, f % 2
    p = Pix(40, 40)
    A = '#ff4f9a' if riled else '#3c8cff'
    s, w = 2 * up, up
    p.poly([(3 - w, 37), (3 - w, 31), (6 - w, 24 + s), (11, 17 + s), (16, 14 + s), (24, 14 + s), (29, 17 + s), (34 + w, 24 + s), (37 + w, 31), (37 + w, 37)], A)
    # the shine Terraria's slimes have, as one white stroke
    p.line([(31, 22 + s), (33, 27 + s)], WH, 2)
    y = 23 + s
    if riled:
        p.art(8, y, ['kk......kk', '.kkk..kkk.', '..kk..kk..'], {'k': K})
        p.rect(7, y + 5, 14, 6, K); p.art(8, y + 6, ['w.ww.ww.ww.w', 'w.ww.ww.ww.w', '............', 'w.ww.ww.ww.w'], {'w': WH})
    else:
        p.rect(10, y, 3, 6, K); p.rect(18, y, 3, 6, K)
        p.art(9, y + 8, ['k...........', '.kk......kk.', '...kkkkkk...'], {'k': K})
    x, y = 10 - up, 4 + s
    p.poly([(x, y + 11), (x - 1, y + 1), (x + 5, y + 6), (x + 10, y - 2), (x + 15, y + 6), (x + 21, y + 1), (x + 20, y + 11)], GOLD)
    p.outline(K)
    p.rect(x, y + 8, 21, 1, K)
    return p


# ------------------------------------------------------------------ the zombie: walked so far it forgot the way home
def zombie(f):
    riled, up = f >= 2, f % 2
    p = Pix(42, 50)
    G, C = '#8cc63c', '#5a48c8'
    b = up
    # legs: one shoe left
    p.rect(17, 38, 4, 8, G); p.rect(26, 38, 4, 8, G); p.rect(13, 45, 8, 3, G); p.rect(22, 45, 8, 3, WH)
    # a shirt gone to rags
    p.poly([(16, 21 + b), (30, 21 + b), (33, 41), (29, 37), (26, 42), (22, 37), (18, 42), (14, 38)], C)
    # head
    p.poly([(12, 9 + b), (16, 5 + b), (28, 5 + b), (31, 9 + b), (31, 18 + b), (27, 22 + b), (14, 22 + b), (11, 18 + b)], G)
    # hair, all at the back
    p.poly([(12, 9 + b), (11, 4 + b), (16, 5 + b), (18, 0 + b), (22, 3 + b), (28, 0 + b), (29, 4 + b), (35, 4 + b), (33, 9 + b), (37, 13 + b), (31, 14 + b), (28, 8 + b), (22, 10 + b), (17, 8 + b)], C)
    # face: one eye wide, one nearly shut
    if riled:
        p.poly([(12, 11 + b), (18, 13 + b), (18, 16 + b), (13, 16 + b)], WH); p.poly([(27, 11 + b), (21, 13 + b), (21, 16 + b), (26, 16 + b)], WH)
        p.rect(15, 13 + b, 2, 2, RED); p.rect(23, 13 + b, 2, 2, RED)
        p.rect(13, 18 + b, 12, 4, K); p.art(14, 18 + b, ['w.ww.ww.ww', '..........', '.ww.ww.ww.'], {'w': WH})
    else:
        p.ell(12, 11 + b, 7, 7, WH); p.rect(14, 14 + b, 2, 2, K); p.rect(22, 14 + b, 5, 2, WH); p.rect(23, 14 + b, 2, 2, K)
        p.rect(15, 20 + b, 8, 1, K)
    # arms out in front; on a tantrum, up
    if riled:
        p.line([(19, 26 + b), (10, 22), (7, 12 + 3 * up)], G, 3); p.line([(29, 26 + b), (37, 24), (38, 15 + 3 * up)], G, 3)
        p.rect(4, 9 + 3 * up, 5, 4, G); p.rect(36, 12 + 3 * up, 5, 4, G)
    else:
        p.rect(3, 26 + b, 18, 3, G); p.rect(1, 26 + b, 3, 5, G); p.rect(7, 31 + b * 2, 15, 3, G); p.rect(5, 31 + b * 2, 3, 5, G); p.rect(4, 29 + b, 17, 1, K)
    return p.outline(K)


# ------------------------------------------------------------------ the demon eye: a gentleman, all looks
def eye(f):
    riled, up = f >= 2, f % 2
    p = Pix(48, 36)
    b = up
    # nerves for coat tails
    k = 2 * up
    p.poly([(22, 6 + b), (34, 8 + b), (45, 5 + b + k), (38, 13 + b), (47, 16 + b - k), (38, 20 + b), (45, 28 + b - k), (33, 25 + b), (22, 28 + b)], RED)
    p.ell(4, 3 + b, 28, 28, WH)
    p.line([(24, 9 + b), (28, 11 + b), (31, 10 + b)], RED); p.line([(25, 23 + b), (28, 21 + b), (30, 22 + b)], RED)
    B = '#3c5cff'
    p.ell(3, 9 + b, 15, 17, RED if riled else B)
    if riled:
        p.rect(8, 12 + b, 3, 11, K)
        p.poly([(2, 3 + b), (12, 2 + b), (20, 8 + b), (18, 13 + b), (2, 8 + b)], RED); p.line([(2, 9 + b), (18, 14 + b)], K, 2)
    else:
        p.ell(6, 13 + b, 7, 9, K); p.rect(7, 14 + b, 2, 3, WH)
        # a lid that's seen better parties
        p.poly([(5, 12 + b), (6, 7 + b), (12, 3 + b), (20, 3 + b), (22, 12 + b)], RED); p.line([(4, 13 + b), (22, 13 + b)], K)
    return p.outline(K)


# ------------------------------------------------------------------ the grandfather clock: runs the house, five minutes behind
def clock(f):
    riled, up = f >= 2, f % 2
    p = Pix(60, 82)
    b = up
    # cape: one flat shape, two folds
    p.poly([(18, 32 + b), (42, 32 + b), (51, 72), (45, 69), (40, 74), (20, 74), (15, 69), (9, 72)], PLUM)
    # case
    p.rect(20, 32 + b, 20, 38 - b, WOOD); p.rect(23, 36 + b, 14, 27 - b, K)
    p.line([(17, 40 + b), (14, 66)], K); p.line([(43, 40 + b), (46, 66)], K)
    # the pendulum is its heart
    s = (-3 if up else 3) if riled else (-2 if up else 1)
    p.line([(30, 36 + b), (30 + s, 52)], GOLD)
    p.art(26 + s, 51, ['.rr...rr.', 'rrrr.rrrr', 'rrrrrrrrr', '.rrrrrrr.', '..rrrrr..', '...rrr...', '....r....'], {'r': RED})
    # foot and shoes
    p.rect(16, 68, 28, 6, WOOD); p.rect(17, 74, 9, 5, WH); p.rect(33, 74, 9, 5, WH); p.rect(15, 76, 3, 3, WH); p.rect(31, 76, 3, 3, WH)
    # epaulettes
    p.rect(11, 31 + b, 10, 4, GOLD); p.rect(39, 31 + b, 10, 4, GOLD)
    for x in (11, 14, 17, 41, 44, 47):
        p.rect(x, 35 + b, 2, 3, GOLD)
    # the hood of the clock
    p.poly([(12, 13 + b), (30, 1 + b), (48, 13 + b), (46, 16 + b), (46, 32 + b), (14, 32 + b), (14, 16 + b)], WOOD)
    p.ell(10, 7 + b, 6, 6, GOLD); p.ell(44, 7 + b, 6, 6, GOLD)
    # the dial is the face, the hands are its moustache
    p.ell(17, 9 + b, 26, 26, K); p.ell(18, 10 + b, 24, 24, K if riled else WH)
    if riled:
        p.d.arc([18, 10 + b, 41, 33 + b], 0, 360, fill=c(RED))
        p.poly([(20, 16 + b), (28, 20 + b), (27, 23 + b), (22, 22 + b)], RED); p.poly([(39, 16 + b), (31, 20 + b), (32, 23 + b), (37, 22 + b)], RED)
        p.line([(30, 25 + b), (20, 21 + b)], WH, 2); p.line([(30, 25 + b), (39, 21 + b)], WH, 2)
        p.art(24, 28 + b, ['w.ww.ww.ww.w', 'wwwwwwwwwwww'], {'w': WH})
    else:
        p.rect(24, 15 + b, 3, 6, K); p.rect(33, 15 + b, 3, 6, K)
        p.line([(30, 24 + b), (20, 27 + b)], K, 2); p.line([(30, 24 + b), (39, 28 + b)], K, 2)
    # gloves; cross, it draws the minute hand like a sabre
    if riled:
        y = 40 - 3 * up
        p.line([(17, 40 + b), (8, y + 5)], PLUM, 3)
        p.poly([(1, y - 28), (6, y - 14), (7, y), (4, y), (2, y - 13)], WH); p.rect(0, y, 11, 2, GOLD); glove(p, 3, y + 2); glove(p, 50, 46 + up)
    else:
        glove(p, 6, 46 + up); glove(p, 48, 46 + up)
    return p.outline(K)


ALL = dict(Chair=chair, Chest=chest, Slime=slime, Zombie=zombie, Eye=eye, Clock=clock)
if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    paths = []
    for n, fn in ALL.items():
        paths.append(os.path.join(OUT, n + '.png'))
        sheet([fn(i) for i in range(4)], paths[-1], 6 if n == 'Clock' else 5)
    if len(sys.argv) > 1:
        contact(paths, sys.argv[1], 2)
