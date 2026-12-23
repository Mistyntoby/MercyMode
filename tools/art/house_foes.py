"""
The house chapter's enemies. Each starts from something of Terraria's and ends up somebody.
(The chair and the slime are in the final style; the other four are first drafts, waiting to be redrawn like them.)
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes')
# light, mid, dark
WOOD = ('#dc9a66', '#a4623f', '#5e3028')
PLUM = ('#a978ff', '#6d35dc', '#3c1a8c')
LIN = ('#ffffff', '#ffffff', '#b9b4e0')
GOLD = ('#ffe27a', '#f2a922', '#a4623f')
GEL = ('#8cc8ff', '#3f8cff', '#2450c8')
PINK = ('#ffa0c4', '#ff4f8a', '#b01e5c')
BLACK = (INK, INK, INK)
SEAT = ('#ff4a5e', '#ff4a5e', '#b01e3c')


# ------------------------------------------------------------------ the chair: a footman who has waited so long that he's
# the chair. Its back is his hood, the seat is his skirts, its front legs are his
def chair(f):
    riled, u = f >= 2, f % 2
    p = Pix(38, 44)
    lean = -1 if riled else 0
    b = 1 + u
    # the back, curling over him
    layer(p, rows(10 + lean, b, [
        '....aaaaaaaa.....',
        '..aaaaaaaaaaaa...',
        'aaaaaaaaaaaaaaa..',
        'aaa..aaaaaaaaaaa.',
        'a.....aaaaaaaaaa.',
        '......aaaaaaaaaaa',
        '......aaaaaaaaaaa'] + ['.....aaaaaaaaaaaa'] * 8 + ['....aaaaaaaaaaaaa'] * 4 + ['...aaaaaaaaaaaaa.'] * 5), WOOD)
    layer(p, rows(8 + lean, b + 4, ['.aa', 'aaa', 'aa.']), GOLD)
    # its rails, showing past his side
    for y in (13, 17):
        p.rect(23 + lean, b + y, 4, 1, INK)
    layer(p, rows(24 + lean, b - 1, ['.aa', 'aaa', 'aa.']), GOLD)
    # his face, in its shade
    layer(p, rows(12 + lean, b + 4, ['...aaaaaa..', '..aaaaaaaa.', '.aaaaaaaaaa', '.aaaaaaaaaa', '.aaaaaaaaaa', '.aaaaaaaaaa', '..aaaaaaaa.', '...aaaaaa..']), BLACK)
    fy = b + 6
    if riled:
        p.art(14 + lean, fy, ['r....r', 'rr..rr'], {'r': '#ff4a5e'})
        p.art(14 + lean, fy + 3, ['wwwwww', 'w.ww.w'], {'w': '#ffffff'})
    else:
        p.art(14 + lean, fy, ['e...e', 'e...e', '.....', '.e.e.', '..e..'], {'e': '#ffe27a'})
    # legs: the chair's, in his shoes
    for x, step in ((11, 0), (22, 0)):
        layer(p, rows(x, 31, ['.aaaa', '.aaaa', '.aaa.', '.aaa.', '..aa.', '..aa.', '.aaa.', '.aaa.']), WOOD)
        layer(p, rows(x - 3, 39, ['...aaaa', '.aaaaaa', 'aaaaaaa']), PLUM)
        p.rect(x + 1, 39, 2, 1, GOLD[0])
    # far arm, hand on his hip
    layer(p, lambda q: limb(q, [(24, 17 + u), (31, 20 + u), (27, 25 + u)], 4, '#ffffff', 3), PLUM)
    # coat
    layer(p, rows(13, 14 + u, ['.aaaaaaaaaa.', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', '.aaaaaaaaaa.', '.aaaaaaaaaa.', '.aaaaaaaaaa.', '.aaaaaaaaaa.', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa', 'aaaaaaaaaaaa'][:11 - u]), PLUM)
    layer(p, rows(12, 13 + u, ['.aaa.aaa..', 'aaaaaaaaaa', '.aaa.aaa..']), LIN)
    p.art(15, 17 + u, ['w', 'w'], {'w': '#ffffff'})
    for y in (18, 20, 22):
        p.dot(17, y + u, GOLD[0])
    # the seat: a cushion on its frame, with tassels
    layer(p, rows(8, 28, ['a' * 22, '.' + 'a' * 20 + '.']), WOOD)
    layer(p, rows(7, 24, ['..' + 'a' * 20 + '..', '.' + 'a' * 22 + '.', 'a' * 24, '.' + 'a' * 22 + '.']), SEAT)
    for x in (7, 29):
        layer(p, rows(x, 27, ['aa', 'aa', 'aa']), GOLD)
    # near arm and the bell
    if riled:
        layer(p, lambda q: limb(q, [(13, 17 + u), (7, 18 + u), (5, 11 - u)], 4, '#ffffff', 3), PLUM)
        layer(p, rows(3, 8 - u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
        layer(p, rows(1 + u, 1, ['aaaaaaa', '.aaaaa.', '.aaaaa.', '..aaa..', '...a...'][:5]), GOLD)
    else:
        layer(p, lambda q: limb(q, [(13, 17 + u), (8, 21 + u), (5, 17 + u)], 4, '#ffffff', 3), PLUM)
        layer(p, rows(1 + u, 8 + u, ['...a...', '..aaa..', '.aaaaa.', '.aaaaa.', 'aaaaaaa']), GOLD)
        layer(p, rows(2, 13 + u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
    return p


# ------------------------------------------------------------------ the slime: there's a ninja in every king. This one surfs it
NINJA = {'k': INK, 'v': '#7a63e8', 'V': '#4a37a8', 's': '#ffe0b8', 'r': '#ff4a5e', 'R': '#b01e3c', 'w': '#ffffff', 'g': '#f2a922'}


def ninja(p, x, y, riled, u):
    """Built like chapter 5's flower people: a big head, a face of a few pixels, sleeves far too wide, and a pose."""
    q = Pix(p.w, p.h)
    # the band's tails, blowing back
    q.art(x + 19, y + 2, [['....rrr.', '.rrrrRrr', 'rrrR..rr', '.rrrr...', '..RRrrr.', '....RRr.'], ['........', '.rrr.rrr', 'rrrrrrRr', '.rrr.RR.', '..Rrrr..', '...RRrr.']][u], NINJA)
    q.art(x + 7, y, [
        '....kkkkkk...',
        '..kkkkkkkkkk.',
        '.kkvvkkkkkkkk',
        'kkvkkkkkkkkkk',
        'kkkkkkkkkkkkk',
        'rrrwwwrrrrrrr',
        'RRRwwwRRRRRRR',
        'ssssssssskkkk',
        'ssssssssskkkk',
        'ssssssssskkkk',
        'ssssssssskkkk',
        '.ssssssskkkk.',
        '..sssskkkkk..'], NINJA)
    if riled:
        q.art(x + 7, y + 7, ['.k....k..', '.kk..kk..', '.........', '.krrrk...', '..krk....'], NINJA)
        body = [
            '......vvvrrrrrrvvv......',
            '...vvvvvvvrRrrvvvvvv....',
            '.vvvvvvvvvvrrvkkvvvvvv..',
            'vvvvvvvvvvvrv...kvvvvvv.',
            'vvVVVVkvvvvvv....kVVvvvv',
            '.VV..k.rrrrrr......kVVV.',
            '.....vvvvvvvvv..........',
            '...vvvvvvvvvvvvv........',
            '..vvvVVVVVVVVvvvv.......',
            '..kkk........kkkk.......',
            '.rrrr........rrrr.......']
    else:
        q.art(x + 7, y + 8, ['.k....k..', '.k....k..', '...k..k..', '....kk...'], NINJA)
        body = [
            '......vvvrrrrrrvvv......',
            '.....vvvvvrRrrvvvvv.....',
            '....vvvvvvvrrvvvvvvv....',
            '...vvvvVkvvrvkvvvvvvv...',
            '..vvvvVk.vvvv.kVvvvvvv..',
            '..VVVVk.rrrrrr..kVVVVV..',
            '.......vvvvvvvv.........',
            '......vvvvvvvvvv........',
            '.....vvVVVVVVVVvv.......',
            '.....kkk....kkkk........',
            '....rrrr....rrrr........']
    q.art(x, y + 13, body, NINJA)
    q.outline(INK)
    p.im.alpha_composite(q.im)


def slime(f):
    riled, u = f >= 2, f % 2
    p = Pix(50, 50)
    M = PINK if riled else GEL
    # the wave, curling over him
    layer(p, lambda q: q.poly(curve([(8, 47), (7, 43), (12, 40), (21, 39), (32, 38), (37, 33), (39, 26), (36, 20), (29, 17), (21, 17 + u), (14, 20 + u), (11, 25 + u), (9, 20 + u), (11, 15 + u), (18, 11 + u), (27, 9 + u), (37, 11 + u), (44, 17 + u), (47, 27), (48, 38), (46, 47)], 6), '#ffffff'), M)
    for yy in range(44, 48):
        for x in range(p.w):
            if p.im.getpixel((x, yy)) == c(M[1]):
                p.im.putpixel((x, yy), c(M[2]))
    p.art(38, 15 + u, ['aa..', '.aa.', '..aa', '...a', '...a'], {'a': '#ffffff'})
    p.art(43, 28, ['a', 'a', 'a', 'a'], {'a': M[0]})
    # its crown, on the crest
    layer(p, rows(22, 1 + u, ['a....a....a', 'aa..aaa..aa', 'aaaaaaaaaaa', 'aaaaaaaaaaa', 'aaaaaaaaaaa', '.aaaaaaaaa.', '.aaaaaaaaa.']), GOLD)
    p.art(24, 5 + u, ['r..rr..r', '...rr...'], {'r': '#ff4a5e'})
    if riled:
        q = Pix(p.w, p.h)
        q.art(1, 33 + u, ['ww.......g..', '.wwwwwwwwggg', '...wwwwwwg..', '.........g..'], NINJA)
        q.outline(INK)
        p.im.alpha_composite(q.im)
    ninja(p, 10, 19 + u, riled, u)
    return p


def eyes(p, x, y, gap, riled, col='#ffffff', hot='#ff4a5e'):
    """Deltarune's look: a black face with two bright eyes."""
    if riled:
        p.art(x, y, ['a..', 'aa.', '.aa'], {'a': hot})
        p.art(x + gap, y, ['..a', '.aa', 'aa.'], {'a': hot})
    else:
        p.rect(x, y, 2, 3, col)
        p.rect(x + gap, y, 2, 3, col)


# ------------------------------------------------------------------ the chest: hooded, keeps everything
def chest(f):
    riled, up = f >= 2, f % 2
    p = Pix(42, 44)
    W, L, D = '#8f5a44', '#c98a62', '#5e3630'
    M, ML, MD = '#8088a8', '#cdd6ee', '#4b5070'
    G, GL = '#ffc93c', '#fff0a0'
    o = (7 if riled else 5) + up * (2 if riled else 1)
    # feet
    for x in (10, 25):
        p.rect(x, 39, 7, 3, MD); p.rect(x, 39, 7, 1, M)
    # the box
    p.rect(5, 23, 32, 16, W); p.rect(5, 23, 32, 1, L); p.rect(5, 34, 32, 5, D)
    p.rect(9, 27, 9, 6, L); p.rect(10, 28, 8, 5, W); p.rect(24, 27, 9, 6, L); p.rect(25, 28, 8, 5, W)
    for x in (5, 34):
        p.rect(x, 23, 3, 16, M); p.rect(x, 23, 1, 16, ML)
    p.rect(5, 37, 32, 2, MD)
    # inside: the dark, and who lives in it
    p.rect(7, 22 - o - 1, 28, o + 3, INK)
    # the lid: a hood
    t = 22 - o
    p.poly([(5, t), (5, t - 7), (8, t - 12), (14, t - 15), (27, t - 15), (33, t - 12), (36, t - 7), (36, t)], W)
    p.poly([(8, t - 7), (10, t - 11), (15, t - 13), (17, t - 13), (17, t - 3), (8, t - 3)], L)
    p.poly([(25, t - 13), (27, t - 13), (31, t - 11), (33, t - 7), (33, t - 3), (25, t - 3)], L)
    p.poly([(10, t - 7), (12, t - 10), (16, t - 11), (16, t - 4), (10, t - 4)], W)
    p.poly([(26, t - 11), (30, t - 9), (32, t - 6), (32, t - 4), (26, t - 4)], W)
    p.rect(18, t - 15, 6, 15, M); p.rect(18, t - 15, 1, 15, ML); p.rect(23, t - 15, 1, 15, MD)
    p.rect(5, t - 2, 32, 3, M); p.rect(5, t - 2, 32, 1, ML); p.rect(5, t, 32, 1, MD)
    # teeth when it's cross, eyes in the gap
    if riled:
        for x in range(8, 34, 5):
            p.poly([(x, t + 1), (x + 3, t + 1), (x + 1, t + 4)], '#fff4dc')
        eyes(p, 13, t + 3, 10, True, hot='#ffd23c')
        p.rect(17, 20 + up, 9, 9, '#e0345c'); p.rect(17, 28 + up, 9, 3, '#e0345c'); p.rect(21, 21 + up, 1, 8, '#9c1c48')
        p.ell(17, 27 + up, 9, 6, '#e0345c')
    else:
        p.rect(12, t + 2, 3, 3 + up, '#ffd23c'); p.rect(26, t + 2, 3, 3 + up, '#ffd23c')
        # the lock: a brooch shaped like a key's bow
        p.rect(18, 24, 6, 7, G); p.rect(18, 24, 6, 1, GL); p.rect(20, 26, 2, 2, INK); p.rect(20, 28, 2, 2, INK)
    # hands: coin-gold gloves
    y = 24 - (up * 3 if riled else up)
    p.ell(0, y, 6, 6, G); p.dot(2, y + 1, GL); p.ell(36, y, 6, 6, G); p.dot(38, y + 1, GL)
    return p.outline(INK)


# ------------------------------------------------------------------ the zombie: walked so far it forgot the way home
def zombie(f):
    riled, up = f >= 2, f % 2
    p = Pix(40, 50)
    S, SL, SD = '#9fc25a', '#d8ec92', '#5f8038'
    C, CL, CD = '#6a3f86', '#9a68c0', '#3e2258'
    R = '#d8344a'
    H, HL = '#241c38', '#54407c'
    b = up
    # legs, one boot missing
    p.rect(15, 38, 4, 8, '#7a5038'); p.rect(12 - up, 44, 8 + up, 3, '#4c2c22'); p.rect(12 - up, 44, 4, 1, '#94603c')
    p.rect(23, 38, 4, 7, S); p.rect(21 + up, 45, 7, 2, S); p.rect(23, 38, 1, 7, SL)
    # a long torn coat, patched with a playing card
    p.poly([(12, 22 + b), (28, 22 + b), (32, 40), (29, 43), (27, 39), (24, 43), (20, 39), (17, 43), (14, 39), (10, 42)], C)
    p.poly([(12, 22 + b), (15, 22 + b), (13, 40), (10, 42)], CL)
    p.poly([(26, 23 + b), (28, 23 + b), (32, 40), (29, 43), (27, 39)], CD)
    p.rect(19, 28 + b, 6, 8, '#fff4dc'); p.rect(20, 30 + b, 4, 3, R); p.rect(21, 33 + b, 2, 1, R); p.rect(24, 29 + b, 1, 7, '#cdb89c')
    # collar, and the scarf it was going home in
    p.poly([(11, 20 + b), (29, 20 + b), (27, 25 + b), (20, 27 + b), (13, 25 + b)], R); p.rect(13, 21 + b, 12, 1, '#ff7a82')
    p.poly([(27, 22 + b), (36, 25 + b * 2), (37, 30 + b * 2), (33, 29 + b * 2), (28, 26 + b)], R)
    # head: one ear, a hat of hair over the eyes
    p.ell(12, 6 + b, 17, 16, S); p.rect(13, 12 + b, 14, 9, S); p.shade(23, 8, 8, 16, S, SD); p.rect(13, 12 + b, 1, 7, SL)
    p.rect(12, 11 + b, 13, 7, INK)
    if riled:
        eyes(p, 13, 13 + b, 6, True, hot='#ff4a5e')
        p.rect(13, 18 + b, 9, 3, INK); p.art(13, 18 + b, ['w.w.w.w.w'], {'w': '#fff4dc'})
    else:
        p.rect(14, 13 + b, 3, 3, '#fff4dc'); p.rect(20, 14 + b, 2, 2, '#fff4dc'); p.rect(14, 14 + b, 1, 1, R)
        p.rect(14, 19 + b, 6, 1, SD)
    p.poly([(8, 13 + b), (9, 6 + b), (13, 2 + b), (15, 4 + b), (18, 0 + b), (21, 3 + b), (25, 1 + b), (27, 5 + b), (31, 7 + b), (30, 15 + b), (27, 10 + b), (24, 12 + b), (20, 9 + b), (16, 12 + b), (13, 9 + b)], H)
    p.line([(12, 6 + b), (14, 4 + b)], HL); p.line([(17, 4 + b), (19, 2 + b)], HL); p.line([(24, 5 + b), (26, 4 + b)], HL)
    # arms straight ahead, sleeves too long
    y = 27 + b
    p.poly([(16, y - 2), (4, y - 2), (3, y + 4), (7, y + 6), (17, y + 4)], C); p.rect(5, y - 2, 11, 1, CL); p.rect(4, y + 3, 9, 1, CD)
    p.rect(0, y, 4, 3, S); p.dot(0, y, SL)
    if riled:
        p.poly([(26, y - 1), (15, y + 2 - 5 * up), (12, y + 8 - 5 * up), (16, y + 10 - 5 * up), (27, y + 5)], CL); p.rect(9, y + 4 - 5 * up, 4, 3, S)
    return p.outline(INK)


# ------------------------------------------------------------------ the demon eye: a peeping lord in a cape of its own nerves
def eye(f):
    riled, up = f >= 2, f % 2
    p = Pix(46, 38)
    R, RD, RL = '#e03048', '#8e1636', '#ff8a8a'
    b = up
    # nerves, streaming like a torn cape
    for i, (y, l) in enumerate(((9, 14), (14, 18), (19, 16), (24, 12))):
        w = 2 if (i + up) % 2 else -1
        p.poly([(24, y + b), (24, y + 5 + b), (30, y + 4 + b + w), (26 + l, y + 2 + b - w)], R if i % 2 else RD)
    p.poly([(24, 8 + b), (34, 10 + b), (33, 26 + b), (24, 28 + b)], R); p.line([(27, 11 + b), (33, 13 + b)], RL); p.line([(27, 22 + b), (33, 21 + b)], RL)
    # the ball
    p.ell(4, 5 + b, 27, 27, '#f4ecff'); p.ell(8, 9 + b, 23, 23, '#cfc0ee'); p.ell(4, 5 + b, 24, 24, '#f4ecff')
    for a in ([(20, 9 + b), (24, 11 + b), (27, 10 + b)], [(21, 26 + b), (25, 24 + b), (28, 25 + b)], [(23, 18 + b), (27, 17 + b), (30, 19 + b)]):
        p.line(a, R)
    # iris: Terraria's blue and violet, a diamond pupil
    p.ell(3, 11 + b, 14, 15, '#5a35e0'); p.ell(4, 12 + b, 11, 13, '#8f74ff'); p.ell(5, 14 + b, 8, 9, '#2f1890')
    if riled:
        p.poly([(3, 18 + b), (8, 13 + b), (13, 18 + b), (8, 23 + b)], '#ff3c5c'); p.rect(7, 16 + b, 2, 5, INK)
        p.poly([(2, 9 + b), (14, 3 + b), (22, 5 + b), (16, 13 + b), (4, 14 + b)], RD); p.line([(4, 13 + b), (16, 12 + b)], INK)
        p.poly([(3, 26 + b), (16, 26 + b), (18, 31 + b), (9, 32 + b)], RD)
    else:
        p.poly([(5, 18 + b), (8, 15 + b), (11, 18 + b), (8, 21 + b)], INK); p.rect(6, 14 + b, 2, 2, '#ffffff')
        p.poly([(4, 9 + b), (12, 4 + b), (24, 4 + b), (18, 9 + b), (5, 13 + b)], RD); p.line([(5, 12 + b), (17, 9 + b)], INK)
    # a gold monocle on a chain
    p.d.arc([2, 10 + b, 17, 26 + b], 0, 360, fill=c('#ffc93c'))
    p.line([(15, 25 + b), (18, 31 + b), (24, 33 + b), (30, 30 + b)], '#ffc93c')
    return p.outline(INK)


# ------------------------------------------------------------------ the grandfather clock: runs the house, five minutes behind
def clock(f):
    riled, up = f >= 2, f % 2
    p = Pix(56, 80)
    W, L, D, DD = '#9a5c46', '#d9966a', '#643632', '#3c1e28'
    G, GL, GD = '#ffc93c', '#fff0a0', '#b87418'
    V, VL, VD = '#5a2bc4', '#9470ff', '#341580'
    b = up
    # cape
    p.poly([(14, 30 + b), (42, 30 + b), (51, 70), (45, 73), (40, 68), (34, 74), (28, 69), (22, 74), (16, 68), (11, 73), (5, 70)], V)
    p.poly([(14, 30 + b), (18, 30 + b), (12, 70), (11, 73), (5, 70)], VL)
    p.poly([(38, 30 + b), (42, 30 + b), (51, 70), (45, 73), (41, 68)], VD)
    # the case: tall, narrow, a long glass front
    p.rect(18, 32 + b, 20, 36 - b, W); p.rect(18, 32 + b, 2, 36 - b, L); p.rect(36, 32 + b, 2, 36 - b, D)
    p.rect(21, 36 + b, 14, 28 - b, DD); p.rect(22, 37 + b, 12, 26 - b, '#141038')
    p.line([(24, 39 + b), (24, 60)], '#2c2470'); p.line([(26, 39 + b), (26, 50)], '#2c2470')
    # the pendulum is its heart
    sx = (-3 if up else 3) if riled else (-2 if up else 1)
    p.line([(28, 38 + b), (28 + sx, 53)], G)
    p.art(25 + sx, 51, ['.rr.rr.', 'rwrrrrr', 'rrrrrrr', '.rrrrr.', '..rrr..', '...r...'], {'r': '#ff3c5c', 'w': '#ffffff'})
    # foot, and shoes under it
    p.rect(14, 66, 28, 4, W); p.rect(14, 66, 28, 1, L); p.rect(12, 70, 32, 4, D); p.rect(12, 70, 32, 1, W)
    p.rect(16, 74, 9, 4, DD); p.rect(31, 74, 9, 4, DD); p.rect(15, 76, 10, 2, DD); p.rect(30, 76, 10, 2, DD); p.rect(17, 74, 4, 1, '#7a5060'); p.rect(32, 74, 4, 1, '#7a5060')
    # shoulders: epaulettes with a tassel
    for x in (11, 36):
        p.rect(x, 30 + b, 9, 4, G); p.rect(x, 30 + b, 9, 1, GL)
        for i in range(0, 9, 2):
            p.rect(x + i, 34 + b, 1, 3, GD)
    # head: the hood of the clock, pointed, with finials
    p.poly([(12, 12 + b), (20, 5 + b), (28, 1 + b), (36, 5 + b), (44, 12 + b)], W); p.line([(12, 12 + b), (28, 2 + b)], L); p.line([(28, 2 + b), (44, 12 + b)], D)
    p.rect(12, 12 + b, 32, 3, W); p.rect(12, 12 + b, 32, 1, L)
    p.rect(14, 15 + b, 28, 16, W); p.rect(14, 15 + b, 2, 16, L); p.rect(40, 15 + b, 2, 16, D)
    for x in (11, 41):
        p.ell(x, 7 + b, 5, 5, G); p.dot(x + 1, 8 + b, GL)
    p.ell(25, 5 + b, 6, 6, G); p.ell(26, 6 + b, 4, 4, '#ff3c5c'); p.dot(27, 7 + b, '#ffffff')
    # the dial: that's the face. The hands are its moustache
    p.ell(17, 11 + b, 22, 22, GD); p.ell(18, 12 + b, 20, 20, G); p.ell(19, 13 + b, 18, 18, '#fff4dc' if not riled else '#2a0c2c')
    ink = INK if not riled else '#ff4a5e'
    for x, y in ((27, 14), (28, 14), (27, 29), (28, 29), (20, 21), (20, 22), (35, 21), (35, 22)):
        p.dot(x, y + b, ink)
    if riled:
        p.art(22, 17 + b, ['aa...', 'aaaa.', '..aaa'], {'a': '#ff4a5e'}); p.art(29, 17 + b, ['...aa', '.aaaa', 'aaa..'], {'a': '#ff4a5e'})
        p.line([(28, 24 + b), (21, 21 + b)], '#ffc93c', 2); p.line([(28, 24 + b), (35, 21 + b)], '#ffc93c', 2)
    else:
        p.rect(23, 17 + b, 2, 4, INK); p.rect(31, 17 + b, 2, 4, INK); p.rect(22, 16 + b, 4, 1, INK); p.rect(30, 16 + b, 4, 1, INK)
        p.line([(28, 24 + b), (20, 26 + b)], INK, 2); p.line([(28, 24 + b), (34, 27 + b)], INK, 2)
    p.ell(27, 23 + b, 3, 3, G)
    # gloves; when it's cross the left one holds the minute hand like a sabre
    if riled:
        y = 38 - 3 * up
        p.poly([(0, y - 26), (4, y - 14), (6, y), (3, y), (1, y - 13)], '#cdd6ee'); p.line([(1, y - 22), (4, y - 2)], '#ffffff'); p.rect(0, y, 9, 2, G)
        p.rect(2, y + 2, 6, 6, '#ffffff'); p.rect(2, y + 7, 6, 1, '#b9b4e0')
        p.rect(48, 44 + up, 6, 6, '#ffffff'); p.rect(48, 49 + up, 6, 1, '#b9b4e0')
    else:
        p.rect(5, 44 + up, 6, 6, '#ffffff'); p.rect(5, 49 + up, 6, 1, '#b9b4e0'); p.rect(45, 44 + up, 6, 6, '#ffffff'); p.rect(45, 49 + up, 6, 1, '#b9b4e0')
    return p.outline(INK)


FINAL = dict(Chair=chair, Slime=slime)
DRAFTS = dict(Chest=chest, Zombie=zombie, Eye=eye, Clock=clock)
if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    paths = []
    for n, fn in {**FINAL, **DRAFTS}.items():
        paths.append(os.path.join(OUT, n + '.png'))
        sheet([fn(i) for i in range(4)], paths[-1], 14 if n in FINAL else 20, 3 if n in FINAL else 2)
    if len(sys.argv) > 1:
        contact(paths, sys.argv[1], 2)
