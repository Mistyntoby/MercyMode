"""
The house chapter's enemies. Each starts from something of Terraria's and ends up somebody.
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
SKIN = ('#ffe0b8', '#ffe0b8', '#d99a78')
ROT = ('#cbe87a', '#93bf4c', '#5a8038')
BLUE = ('#6f8ae0', '#40539c', '#283264')
STEEL = ('#dfe6f4', '#98a4c4', '#5c668c')
TONGUE = ('#ff9ab4', '#ff5f86', '#b01e5c')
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


# ------------------------------------------------------------------ the chest: a mimic is a lady of business. The lid's her
# hat, the box is her gown, and nobody's allowed to notice the tongue
def mimic(f):
    riled, u = f >= 2, f % 2
    p = Pix(42, 46)
    lift = 3 if riled else 0
    # the tongue, worn as a boa
    layer(p, lambda q: limb(q, [(27, 19 + u), (34, 21 + u), (37, 28 - u), (35, 35 + u), (39, 39)], 4, '#ffffff', 2), TONGUE)
    # shoes
    for x in (12, 23):
        layer(p, rows(x, 42, ['..aa', 'aaaa']), GOLD)
    # her box, wider at the foot
    layer(p, lambda q: q.poly([(13, 25 + u), (27, 25 + u), (32, 41), (8, 41)], '#ffffff'), WOOD)
    layer(p, lambda q: q.poly([(18, 25 + u), (22, 25 + u), (23, 41), (17, 41)], '#ffffff'), STEEL)
    layer(p, rows(7, 38, ['a' * 27, 'a' * 27]), STEEL)
    layer(p, rows(17, 28 + u, ['aaaaaaa', 'aaaaaaa', 'aaaaaaa', 'aaaaaaa', '.aaaaa.']), GOLD)
    p.art(19, 29 + u, ['kkk', 'kkk', '.k.'], {'k': INK})
    # neck and face
    layer(p, rows(13, 13 + u - lift, ['aaaaaaaaaaaaaaa'] * (12 + lift)), BLACK)
    face = Pix(p.w, p.h)
    face.art(13, 15 + u - lift, ['sssssssssss', 'sssssssssss', 'sssssssssss', 'sssssssssss', 'sssssssssss', '.sssssssss.', '..sssssss..', '....sss....'], {'s': '#ffe0b8'})
    p.im.alpha_composite(face.im)
    fy = 16 + u - lift
    if riled:
        p.art(14, fy, ['kk....kk', '.rk..kr.', '........', 'wwwwwwww', 'RRRRRRRR', 'w.wrrw.w'], {'k': INK, 'r': '#ff4a5e', 'R': '#b01e3c', 'w': '#ffffff'})
    else:
        p.art(14, fy, ['kkk..kkk', '.k....k.', 'p......p', '...rr...', '..rrr...'], {'k': INK, 'p': '#ff9a9a', 'r': '#ff4a5e'})
    # the lid, with teeth for a fringe
    t = 2 + u - lift + (1 if riled else 0)
    t = max(1, t)
    layer(p, rows(6, t, ['.......aaaaaaaaaaaa.......', '.....aaaaaaaaaaaaaaaa.....', '...aaaaaaaaaaaaaaaaaaaa...', '..aaaaaaaaaaaaaaaaaaaaaa..', '.aaaaaaaaaaaaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaaaaaaaaaaaa.']), WOOD)
    layer(p, rows(17, t, ['aaaa'] * 9), STEEL)
    layer(p, rows(5, t + 9, ['a' * 28, 'a' * 28]), STEEL)
    for x in range(7, 32, 4):
        p.art(x, t + 11, ['ww', 'w.'], {'w': '#ffffff'})
    # arms: one on her hip, one with a coin for you
    layer(p, lambda q: limb(q, [(28, 27 + u), (34, 30 + u), (29, 34 + u)], 3, '#ffffff', 2), SKIN)
    if riled:
        layer(p, lambda q: limb(q, [(13, 27 + u), (7, 28 + u), (4, 21 + u)], 3, '#ffffff', 2), SKIN)
        layer(p, rows(1, 14 + u * 2, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), SKIN)
    else:
        layer(p, lambda q: limb(q, [(13, 27 + u), (8, 31 + u), (5, 27 + u)], 3, '#ffffff', 2), SKIN)
        layer(p, rows(2, 20 + u * 2, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), GOLD)
    return p


# ------------------------------------------------------------------ the zombie: he lived here. He's brought his own front door
# so that he can knock
def zombie(f):
    riled, u = f >= 2, f % 2
    p = Pix(40, 46)
    # legs: a boot, and a bare foot
    layer(p, rows(18, 34, ['aaaa'] * 7), BLUE)
    layer(p, rows(26, 34, ['aaaa'] * 7), BLUE)
    layer(p, rows(15, 41, ['..aaaaa', 'aaaaaaa']), WOOD)
    layer(p, rows(24, 41, ['..aaaaa', 'aaaaaaa']), ROT)
    # a good coat, once
    layer(p, rows(15, 20 + u, ['...aaaaaaaaaa...', '..aaaaaaaaaaaa..', '.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.', '.aaaa.aaa.aaaaa.', '..aa...a...aa.a.'][:15 - u]), PLUM)
    # head: long jaw, hair that has given up
    hx = 13 if not riled else 11
    layer(p, rows(hx, 6 + u, ['..aaaaaaaaaaa.', '.aaaaaaaaaaaaa', '.aaaaaaaaaaaaa', 'aaaaaaaaaaaaaa', 'aaaaaaaaaaaaaa', 'aaaaaaaaaaaaaa', 'aaaaaaaaaaaaaa', '.aaaaaaaaaaaaa', '.aaaaaaaaaaaa.', '.aaaaaaaaaaaa.', '..aaaaaaaaaa..', '...aaaaaaaa...']), ROT)
    layer(p, rows(hx, 2 + u, ['.....aa..aa.....', '..aa.aaaaaa.aa..', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaaa', '...a.aa..aaaaaa.', '...........aaaa.', '............aaa.']), BLACK)
    p.art(hx + 6, 4 + u, ['.vv', 'v..'], {'v': '#7a63e8'})
    fy = 10 + u
    if riled:
        p.art(hx + 1, fy, ['wwww.www.', 'wrrw.wrw.', '.ww...w..', '.........', 'kkkkkkkk.', 'kwkwkwkk.', 'kkkkkkkk.'], {'w': '#ffffff', 'r': '#ff4a5e', 'k': INK})
    else:
        p.art(hx + 1, fy, ['wwww.kkk.', 'wkkw..k..', 'wkkw.....', '.ww......', '.........', '.kkkkk...', '......k..'], {'w': '#ffffff', 'k': INK})
    layer(p, rows(18, 18 + u, ['aa...aa', 'aaaaaaa', 'aa...aa']), SEAT)
    # the door, and the hand that knocks on it
    if riled:
        layer(p, lambda q: q.poly([(1, 14 + u), (12, 19 + u), (12, 43), (1, 38)], '#ffffff'), WOOD)
        layer(p, lambda q: q.poly([(4, 19 + u), (9, 21 + u), (9, 28), (4, 26)], '#ffffff'), WOOD)
        layer(p, lambda q: q.poly([(4, 30), (9, 32), (9, 38), (4, 35)], '#ffffff'), WOOD)
        for y in (21, 27):
            layer(p, rows(11, y + u, ['aaa', 'aaa']), ROT)
    else:
        layer(p, rows(1, 12, ['a' * 12] * 30), WOOD)
        for y in (15, 28):
            layer(p, rows(3, y, ['a' * 8] * 10), WOOD)
        layer(p, rows(10, 26, ['aa', 'aa']), GOLD)
        k = 1 - u
        layer(p, lambda q: limb(q, [(19, 24 + u), (17, 28 + u), (13 + k, 21 + u)], 4, '#ffffff', 3), PLUM)
        layer(p, rows(9 + 2 * k, 16 + u, ['.aaa', 'aaaa', 'aaaa', '.aaa']), ROT)
    return p


# ------------------------------------------------------------------ the eye: the night watchman. He has never once blinked
def eye(f):
    riled, u = f >= 2, f % 2
    p = Pix(44, 46)
    # the nerve he trails for a pigtail
    layer(p, lambda q: (limb(q, [(26, 11 + u), (33, 12 + u), (38, 9 + 2 * u), (42, 11 - u)], 5, '#ffffff', 1), limb(q, [(28, 14 + u), (34, 17 + u), (39, 17 - u)], 4, '#ffffff', 1)), SEAT)
    # shoes and a long coat
    for x in (15, 23):
        layer(p, rows(x, 41, ['..aaaa', 'aaaaaa']), BLACK)
    layer(p, lambda q: q.poly([(18, 21 + u), (28, 21 + u), (32, 40), (14, 40)], '#ffffff'), BLUE)
    p.line([(22, 25 + u), (21, 40)], INK)
    for y in (28, 32, 36):
        p.dot(19, y, GOLD[0])
        p.dot(24, y, GOLD[0])
    # the eye
    layer(p, lambda q: q.ell(11, 3 + u, 20, 20, '#ffffff'), LIN)
    ix = 11
    p.ell(ix, 8 + u, 10, 11, '#2450c8')
    p.ell(ix + 1, 9 + u, 8, 9, '#ff4a5e' if riled else '#3f8cff')
    if riled:
        p.ell(ix + 3, 12 + u, 3, 3, INK)
    else:
        p.ell(ix + 2, 11 + u, 5, 5, INK)
        p.rect(ix + 2, 11 + u, 2, 2, '#ffffff')
    p.art(24, 11 + u, ['.r..', 'r.rr', '....', '.r..', 'r.r.'], {'r': '#ff4a5e'})
    # a watchman's cap for a lid
    layer(p, rows(12, 1 + u, ['...aaaaaaaaaaa..', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa'] + (['aaaaaaaaaaaaaaaa'] if riled else [])), BLUE)
    layer(p, rows(8, 5 + u + (1 if riled else 0), ['..' + 'a' * 13, 'a' * 14 + '.']), BLACK)
    p.rect(17, 2 + u, 3, 2, GOLD[1])
    layer(p, rows(17, 21 + u, ['aaaaaaaaaaa', 'aaaaaaaaaaa']), SEAT)
    # one hand behind his back, one with the lantern
    layer(p, lambda q: limb(q, [(27, 25 + u), (33, 28 + u), (29, 33 + u)], 4, '#ffffff', 3), BLUE)
    ly = 15 + u if riled else 25 + u
    layer(p, lambda q: limb(q, [(19, 25 + u), (13, 28 + u), (8, ly)], 4, '#ffffff', 3), BLUE)
    layer(p, rows(5, ly - 2, ['.aa.', 'aaaa', 'aaaa', '.aa.']), LIN)
    layer(p, rows(3, ly + 3, ['...aa...', '.aaaaaa.', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', '.aaaaaa.', 'aaaaaaaa']), GOLD)
    p.rect(5, ly + 5, 4, 4, '#ff4a5e' if riled else '#ffffff')
    return p


# ------------------------------------------------------------------ the clock: master of the house. He duels with his hands
def clock(f):
    riled, u = f >= 2, f % 2
    p = Pix(58, 66)
    # cape
    if riled:
        layer(p, lambda q: q.poly([(22, 26), (36, 26), (48, 36 + u), (56, 34 - u), (52, 45), (55, 54 + u), (40, 60), (20, 60)], '#ffffff'), PLUM)
    else:
        layer(p, lambda q: q.poly([(20, 26), (39, 26), (46, 44), (47 + u, 61), (38, 59), (29, 62), (20, 59), (13 - u, 61), (14, 44)], '#ffffff'), PLUM)
    # legs in boots
    for x in (21, 32):
        layer(p, rows(x, 50, ['aaaa.'] * 8), LIN)
        layer(p, rows(x - 3, 56, ['...aaaa.', '...aaaa.', '...aaaa.', '..aaaaa.', 'aaaaaaa.', 'aaaaaaa.']), BLACK)
        p.rect(x, 56, 4, 1, GOLD[1])
    # the case
    layer(p, rows(20, 27, ['a' * 19] * 22), WOOD)
    layer(p, rows(18, 48, ['a' * 23, 'a' * 23, '.' + 'a' * 21 + '.']), WOOD)
    layer(p, rows(24, 30, ['a' * 11] * 16), BLACK)
    # his heart, on its string
    s = [-2, 2, -3, 3][f]
    p.line([(29, 29), (29 + s, 39)], GOLD[1])
    p.art(26 + s, 38, ['rr.rr.', 'rrrrr.', 'rrrrr.', '.rrr..', '..r...'], {'r': '#ff4a5e'})
    # epaulettes
    for x in (14, 36):
        layer(p, rows(x, 25, ['.aaaaaaa.', 'aaaaaaaaa', 'a.a.a.a.a']), GOLD)
    # the head: the dial under its gable
    layer(p, rows(18, 3, ['...........a...........', '.........aaaaa.........', '.......aaaaaaaaa.......', '.....aaaaaaaaaaaaa.....', '...aaaaaaaaaaaaaaaaa...', '.aaaaaaaaaaaaaaaaaaaaa.'] + ['..' + 'a' * 19 + '..'] * 17), WOOD)
    for x in (17, 38):
        layer(p, rows(x, 6, ['.aa.', 'aaaa', 'aaaa', '.aa.']), GOLD)
    layer(p, lambda q: q.ell(20, 8, 18, 18, '#ffffff'), LIN)
    for x, y in ((28, 9), (36, 16), (21, 16)):
        p.rect(x, y, 2 if y == 9 else 1, 1 if y == 9 else 2, INK)
    if riled:
        p.art(22, 13, ['kk......kk.', '.kkk..kkk..', '..rk..kr...'], {'k': INK, 'r': '#ff4a5e'})
        p.art(22, 19, ['..kkkkkkk..', '.kwkwkwkwk.', '..kkkkkkk..'], {'k': INK, 'w': '#ffffff'})
    else:
        p.art(23, 13, ['kkk...kkk', '.k.....k.', '.k.....k.', '.k.....k.'], {'k': INK})
        # a moustache at twenty past eight
        p.art(22, 19, ['....kkk....', '..kkk.kkk..', 'kkk.....kkk', 'k.........k'], {'k': INK})
    # arms, and the long hand he fights with
    if riled:
        layer(p, lambda q: limb(q, [(37, 30), (45, 28 + u), (47, 20 + u)], 5, '#ffffff', 4), PLUM)
        layer(p, rows(45, 15 + u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
        blade, bx, by = [(19, 30), (12, 31), (9, 28 + u)], 6, 25 + u
        layer(p, lambda q: limb(q, blade, 5, '#ffffff', 4), PLUM)
        layer(p, lambda q: (q.line([(1, 12 + u), (9, 27 + u)], '#ffffff', 2), q.poly([(0, 7 + u), (5, 12 + u), (3, 17 + u), (0, 15 + u)], '#ffffff')), GOLD)
        layer(p, rows(bx, by, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
    else:
        layer(p, lambda q: limb(q, [(37, 30), (44, 35), (40, 41)], 5, '#ffffff', 4), PLUM)
        layer(p, rows(37, 40, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
        layer(p, lambda q: limb(q, [(20, 30), (13, 34), (10, 40 + u)], 5, '#ffffff', 4), PLUM)
        # it's his cane till then
        layer(p, rows(6, 39 + u, ['..aa..'] * 14 + ['aaaaaa', '.aaaa.', '..aa..'] + ['..aa..'] * (5 - u)), GOLD)
        layer(p, rows(6, 40 + u, ['.aaaa.', 'aaaaaa', 'aaaaaa', '.aaaa.']), LIN)
    return p


ALL = dict(Chair=chair, Mimic=mimic, Slime=slime, Zombie=zombie, Eye=eye, Clock=clock)

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    paths = [os.path.join(OUT, n + '.png') for n in ALL]
    for path, draw in zip(paths, ALL.values()):
        sheet([draw(i) for i in range(4)], path, 18)
    if len(sys.argv) > 1:
        contact(paths, sys.argv[1], 2)
