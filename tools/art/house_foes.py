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
STOCK = ('#ffffff', '#e4def8', '#a59ad0')
SEAT = ('#ff4a5e', '#ff4a5e', '#b01e3c')


# ------------------------------------------------------------------ the chair: a footman who has waited so long that he's
# grown into it. He sits in himself with his legs crossed, its back curling over him, and rings a bell nobody answers
def bell(p, x, y):
    layer(p, rows(x, y, ['..aa..', '.aaaa.', '.aaaa.', '.aaaa.', 'aaaaaa']), GOLD)
    p.rect(x + 2, y + 5, 2, 1, GOLD[2])


def chair(f):
    riled, u = f >= 2, f % 2
    p = Pix(48, 52)
    blob = lambda pts: lambda q: q.poly(curve(pts + [pts[0]], 6), '#ffffff')
    # he breathes: everything from the waist up goes down a pixel
    up = lambda pts: [(x, y + u) for x, y in pts]
    # the chair: its back, curling over, and its two back legs
    layer(p, lambda q: limb(q, [(33, 34), (37, 41), (41, 48)], 4, '#ffffff', 3), WOOD)
    layer(p, lambda q: limb(q, [(32, 35), (37, 26), (38, 15), (32, 6), (22, 3), (13, 5), (9, 10), (12, 13)], 7, '#ffffff', 3), WOOD)
    for x, y in ((39, 14), (38, 22)):
        layer(p, rows(x, y, ['aa', 'aa', '.a']), GOLD)
    layer(p, lambda q: limb(q, [(31, 38), (29, 43), (30, 49)], 3, '#ffffff', 2), WOOD)
    # its front leg is his
    layer(p, lambda q: limb(q, [(26, 35), (18, 37), (19, 46)], 5, '#ffffff', 3), STOCK)
    layer(p, rows(13, 46, ['...aaa', '.aaaaa', 'aaaaaa']), BLACK)
    p.rect(17, 46, 2, 1, GOLD[0])
    # the cushion
    layer(p, blob([(16, 36), (24, 34), (34, 35), (36, 38), (32, 40), (18, 40)]), SEAT)
    layer(p, blob([(34, 36)] + up([(35, 27), (30, 19), (23, 18), (21, 25), (22, 31)]) + [(20, 36)]), PLUM)
    # the leg crossed over it, whose foot never stops
    k = [0, -2, -3, -5][f]
    layer(p, lambda q: limb(q, [(29, 34), (18, 31), (12, 34 + k), (8, 41 + k)], 6, '#ffffff', 3), STOCK)
    layer(p, rows(2, 40 + k, ['....aaa', '.aaaaaa', 'aaaaaa.', '.aaa...']), BLACK)
    p.rect(7, 40 + k, 2, 1, GOLD[0])
    # head, ruff and jabot
    layer(p, blob(up([(14, 11), (19, 8), (27, 9), (30, 14), (28, 20), (21, 22), (15, 19), (13, 15)])), BLACK)
    layer(p, rows(19, 19 + u, ['.aa.aa.aa.', 'aaaaaaaaaa', '.aa.aa.aa.']), LIN)
    layer(p, lambda q: q.poly(up([(21, 22), (25, 22), (23, 28), (20, 26)]), '#ffffff'), LIN)
    if riled:
        p.art(15, 12 + u, ['r....r', 'rr..rr'], {'r': '#ff4a5e'})
        p.art(15, 16 + u, ['wwwwww', 'w.ww.w'], {'w': '#ffffff'})
        # up goes the bell, and it swings
        layer(p, lambda q: limb(q, up([(29, 25), (16, 27), (7, 19)]), 5, '#ffffff', 3), PLUM)
        bell(p, 1 + 3 * u, 8 + u)
        layer(p, rows(4, 15 + u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
    else:
        p.art(16, 12 + u, ['eee.eee', '.e...e.', '.......', '..eee..'], {'e': '#ffe27a'})
        layer(p, lambda q: limb(q, up([(31, 26), (24, 31), (15, 28)]), 5, '#ffffff', 3), PLUM)
        layer(p, rows(11, 25 + u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)
        bell(p, 8 + u, 30 + u)
    return p


# ------------------------------------------------------------------ the slime: there's a ninja in every king. This one got out, and got on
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


def skull(p, x, y):
    p.art(x, y, ['.www.', 'wwwww', 'w.w.w', 'wwwww', '.w.w.'], {'w': '#ffffff'})


def coin(p, x, y):
    p.art(x, y, ['.gg.', 'gyyg', 'gygg', '.gg.'], {'g': GOLD[1], 'y': GOLD[0]})


def slime(f):
    """The king himself, sulking, and the ninja who has him by the reins."""
    riled, u = f >= 2, f % 2
    p = Pix(66, 68)
    M = PINK if riled else GEL
    # he sags: a pixel lower and a pixel wider on the second frame
    layer(p, lambda q: q.poly(curve([(3 - u, 64), (2 - u, 58), (8 - u, 53), (7, 45 + u), (11, 35 + u), (20, 29 + u), (32, 28 + u), (44, 30 + u), (53, 37 + u), (57, 47 + u), (63, 52 + u), (64, 60), (60, 65), (45, 65), (30, 65), (12, 65), (3 - u, 64)], 6), '#ffffff'), M)
    for y in range(61, p.h):
        for x in range(p.w):
            if p.im.getpixel((x, y)) == c(M[1]):
                p.im.putpixel((x, y), c(M[2]))
    for x in (5, 59):
        p.rect(x, 56 + u, 1, 4, M[0])
    p.art(46, 35 + u, ['aa..', '.aa.', '..aa', '...a', '...a'], {'a': '#ffffff'})
    coin(p, 48, 51 - u)
    pal = {'k': INK, 'w': '#ffffff'}
    if riled:
        p.art(12, 40 + u, ['kk.......', 'kkkk.....', 'wwkkkk...', 'wwwwkkkk.', 'wkkwwwkk.', 'wkkwwww..', '.wwwww...'], pal)
        p.art(29, 40 + u, ['.......kk', '.....kkkk', '...kkkkww', '.kkkkwwww', '.kkwwwkkw', '..wwwwkkw', '...wwwww.'], pal)
        layer(p, lambda q: q.poly(curve([(11, 51 + u), (24, 49 + u), (39, 51 + u), (36, 59), (25, 60), (14, 59), (11, 51 + u)], 6), '#ffffff'), BLACK)
        for x in range(13, 38, 5):
            p.art(x, 51 + u, ['www', 'www', '.w.'], pal)
        for x in range(16, 35, 5):
            p.art(x, 57, ['.w.', 'www'], pal)
    else:
        for x in (12, 30):
            p.art(x, 40 + u, ['kkkkkkkk', 'wwwwwwww', 'wkkkwwww', 'wkkkwwww', '.wkkwww.', '..wwww..'], pal)
        p.art(17, 51 + u, ['....kkkkkkk....', '..kkk.....kkk..', 'kkk.........kkk'], pal)
    # the reins: his own scarf, round the corners of the king's mouth
    rein = NINJA['R' if riled else 'r']
    p.line(curve([(11, 49 + u), (14, 38 + u), (22, 27 + u)]), rein, 2)
    p.line(curve([(43, 50 + u), (42, 38 + u), (38, 27 + u)]), rein, 2)
    x = 14 if riled else 17
    if riled:
        q = Pix(p.w, p.h)
        q.art(5, 22 + 2 * u, ['ww.......g..', '.wwwwwwwwggg', '...wwwwwwg..', '.........g..'], NINJA)
        q.outline(INK)
        p.im.alpha_composite(q.im)
    ninja(p, x, 7 + u, riled, u)
    # the crown's too big for him: it's still in the air when he's down
    layer(p, rows(x + 7, 1, ['a....a....a', 'aa..aaa..aa', 'aaaaaaaaaaa', 'aaaaaaaaaaa', 'aaaaaaaaaaa', '.aaaaaaaaa.']), GOLD)
    p.art(x + 9, 4, ['r..rr..r'], {'r': '#ff4a5e'})
    return p


def blob(pts):
    """A round shape through points, for layer()."""
    return lambda q: q.poly(curve(pts + [pts[0]], 6), '#ffffff')


def bent(pts, wide, end=None):
    """A limb through points, for layer()."""
    return lambda q: limb(q, pts, wide, '#ffffff', end)


def poly(pts):
    return lambda q: q.poly(pts, '#ffffff')


HAND = ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']


# ------------------------------------------------------------------ the chest: a mimic is a lady of business. She leans out
# of her own box over the counter, the lid open behind her for a collar, and nobody's allowed to notice the tongue
def mimic(f):
    riled, u = f >= 2, f % 2
    p = Pix(56, 56)
    d = u + (2 if riled else 0)
    # the lid, standing open behind her: the inside of a mouth
    layer(p, poly([(20, 34), (17, 16 + d), (22, 7 + d), (32, 2 + d), (43, 4 + d), (50, 12 + d), (51, 24 + d), (46, 34)]), WOOD)
    layer(p, poly([(24, 34), (22, 18 + d), (26, 11 + d), (33, 7 + d), (41, 9 + d), (46, 15 + d), (47, 24 + d), (42, 34)]), TONGUE)
    for x, y in ((21, 15), (25, 9), (31, 6), (37, 6), (43, 10), (46, 16)):
        layer(p, rows(x, y + d, ['aaa', 'aaa', '.a.']), LIN)
    # the tongue, out over the side and helping itself
    tip = (3, 40) if riled else (52, 47 - 2 * u)
    if not riled:
        layer(p, bent([(40, 34), (49, 33), (53, 38), (50, 43), tip], 5, 3), TONGUE)
    # her: hair, neck, a low back
    layer(p, blob([(24, 36), (25, 28 + u), (31, 24 + u), (38, 28 + u), (38, 36)]), PLUM)
    layer(p, blob([(22, 12 + u), (28, 9 + u), (35, 12 + u), (37, 19 + u), (35, 26 + u), (28, 27 + u), (22, 23 + u)]), BLACK)
    layer(p, rows(33, 8 + u, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), BLACK)
    p.art(27, 11 + u, ['..vv', 'vv..'], {'v': PLUM[0]})
    layer(p, rows(18, 14 + u, ['.aaaaaaaa.', 'aaaaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa', '.aaaaaaaa.', '..aaaaaa..', '...aaa....']), SKIN)
    p.art(22, 13 + u, ['kkkkkkk', '..kkkkk', '....kkk'], {'k': INK})
    if riled:
        p.art(18, 16 + u, ['kk...kk.', '.rk.kr..', '........', 'kkkkkkk.', 'wkwkwkw.', 'kwkwkwk.'], {'k': INK, 'r': '#ff4a5e', 'w': '#ffffff'})
    else:
        p.art(18, 17 + u, ['kkk..kkk', '.k....k.', '........', '..rr....', '..r.....'], {'k': INK, 'r': '#ff4a5e'})
    layer(p, rows(29, 21 + u, ['aa', 'aa']), GOLD)
    # her box
    layer(p, poly([(12, 37), (50, 37), (47, 52), (15, 52)]), WOOD)
    for x in (17, 40):
        layer(p, poly([(x, 37), (x + 5, 37), (x + (4 if x > 30 else 5), 52), (x + (0 if x > 30 else 1), 52)]), GOLD)
    layer(p, rows(26, 40, ['aaaaaaaaa', 'aaaaaaaaa', 'aaaaaaaaa', 'aaaaaaaaa', '.aaaaaaa.', '..aaaaa..']), GOLD)
    p.art(29, 42, ['kkk', 'kkk', '.k.'], {'k': INK})
    # its rim is her counter, and there are teeth in it
    layer(p, rows(10, 34, ['a' * 42, 'a' * 42, '.' + 'a' * 40 + '.']), GOLD)
    # its feet are her shoes
    for x in (13, 41):
        layer(p, rows(x, 51, ['..aaaa', 'aaaaaa', 'aaaaaa']), GOLD)
    if riled:
        # over the counter, all of her: claws, and the tongue
        for x in range(13, 49, 6):
            layer(p, rows(x, 32, ['.a.', 'aaa']), LIN)
        layer(p, bent([(26, 32), (17, 37), (8, 34), tip], 5, 3), TONGUE)
        layer(p, bent([(35, 31 + u), (43, 27 + u), (47, 19 + u)], 4, 3), PLUM)
        layer(p, rows(44, 13 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), SKIN)
        layer(p, bent([(25, 31 + u), (16, 28 + u), (9, 21 + u)], 4, 3), PLUM)
        layer(p, rows(5, 15 + u, ['a.a.a', 'a.a.a', 'aaaaa', '.aaa.']), SKIN)
    else:
        # one elbow on it, chin on her hand; the other hand's out for your coin
        layer(p, bent([(34, 30 + u), (34, 34), (27, 33), (24, 28 + u)], 4, 3), PLUM)
        layer(p, rows(21, 23 + u, ['aaaa', 'aaaaa', '.aaaa']), SKIN)
        layer(p, bent([(25, 31 + u), (18, 33), (10, 30)], 4, 3), PLUM)
        layer(p, rows(4, 27, ['.....', 'aaaaa', '.aaaa', '..aaa']), SKIN)
        coin(p, 5, 22 - u)
        coin(p, 49, 46 - 2 * u)
    return p


# ------------------------------------------------------------------ the zombie: he lived here. He's brought his own front door
# so that he can knock, and he's far too long to hide behind it
def zombie(f):
    riled, u = f >= 2, f % 2
    p = Pix(56, 60)
    door = lambda y: (layer(p, poly([(4, y), (20, y), (20, y + 37), (4, y + 37)]), WOOD),
                      layer(p, rows(7, y + 4, ['a' * 10] * 12), WOOD), layer(p, rows(7, y + 20, ['a' * 10] * 13), WOOD), layer(p, rows(16, y + 17, ['aa', 'aa']), GOLD))
    if riled:
        # legs apart, coming on
        layer(p, bent([(36, 38), (42, 45), (47, 52)], 5, 4), BLUE)
        layer(p, rows(43, 53, ['..aaaa', 'aaaaaa']), ROT)
        layer(p, bent([(31, 38), (25, 44), (23, 52)], 5, 4), BLUE)
        layer(p, rows(18, 53, ['...aaaa', 'aaaaaaa', 'aaaaaaa']), WOOD)
        # coat, flying
        layer(p, poly([(26, 22), (38, 22), (44, 32), (52, 36 + u), (47, 39), (50, 45 - u), (42, 42), (38, 45), (33, 41), (27, 43), (25, 34)]), PLUM)
        layer(p, bent([(37, 24), (46, 20 + u), (44, 10 + u)], 4, 3), PLUM)
        # the door, over his head: he's done knocking
        layer(p, poly([(1, 10 + u), (49, 1 + u), (52, 9 + u), (4, 19 + u)]), WOOD)
        layer(p, poly([(6, 12 + u), (23, 9 + u), (24, 13 + u), (7, 16 + u)]), WOOD)
        layer(p, poly([(28, 8 + u), (45, 5 + u), (46, 8 + u), (29, 11 + u)]), WOOD)
        layer(p, bent([(29, 27 + u), (16, 31 + u), (12, 19 + u)], 4, 3), PLUM)
        hx, hy = 19, 18 + u
    else:
        # knees bent, tiptoe, folded in half behind it
        layer(p, bent([(41, 40), (47, 46), (43, 54)], 5, 4), BLUE)
        layer(p, rows(38, 54, ['..aaaa', 'aaaaaa']), ROT)
        layer(p, bent([(37, 40), (31, 46), (33, 54)], 5, 4), BLUE)
        layer(p, rows(27, 54, ['...aaaa', 'aaaaaaa', 'aaaaaaa']), WOOD)
        layer(p, poly([(28, 19 + u), (38, 20 + u), (45, 28), (47, 38), (51, 46), (45, 44), (43, 48), (39, 43), (34, 45), (33, 34), (27, 27 + u)]), PLUM)
        door(19)
        hx, hy = 15, 8 + u
    # the head: all jaw
    layer(p, blob([(hx + 1, hy + 2), (hx + 9, hy - 1), (hx + 17, hy + 2), (hx + 17, hy + 9), (hx + 13, hy + 15), (hx + 5, hy + 16), (hx, hy + 11)]), ROT)
    layer(p, rows(hx + 1, hy - 4, ['......aa..aaa...', '..aa.aaaaaaaaa..', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', 'aa.aaa.aaaaaaaaa', '........aaaaaaaa', '..........aaaaa.', '...........aaaa.']), BLACK)
    p.art(hx + 8, hy - 2, ['.vv', 'v..'], {'v': '#7a63e8'})
    if riled:
        p.art(hx + 1, hy + 3, ['www..www.', 'wrw..wrw.', 'www..www.', '.........', 'kkkkkkkkk', 'kwkwkwkwk', 'kkkkkkkkk', 'kwkwkwkwk', '.kkkkkkk.'], {'w': '#ffffff', 'r': '#ff4a5e', 'k': INK})
    else:
        p.art(hx + 1, hy + 3, ['wwww.kkkk', 'wkkw..kk.', 'wkkw.....', 'wwww.....', '.........', '..kkkkkk.', '.k.w..w.k'], {'w': '#ffffff', 'k': INK})
    layer(p, rows(hx + 9, hy + 14, ['aa...aa', 'aaaaaaa', 'aa...aa']), SEAT)
    if riled:
        for x, y in ((10, 15), (42, 7)):
            layer(p, rows(x, y + u, ['.aaa', 'aaaa', 'aaaa', '.aaa']), ROT)
    else:
        # one arm round the far side, to knock on the front of it; fingers of the other over the top
        layer(p, rows(6, 17, ['a.a.a.', 'aaaaaa', 'aaaaaa']), ROT)
        k = 2 * u
        layer(p, bent([(33, 26 + u), (28, 37), (18, 39), (12 - k, 33)], 4, 3), PLUM)
        layer(p, rows(7 - k, 28, ['.aaa.', 'aaaaa', 'aaaaa', '.aaaa']), ROT)
        if u:
            p.art(1, 24, ['w..', '...', 'w..', '...'], {'w': '#ffffff'})
    return p


# ------------------------------------------------------------------ the eye: the night watchman, on his rounds, on tiptoe. He
# has never once blinked
def eye(f):
    riled, u = f >= 2, f % 2
    p = Pix(60, 56)
    # nerves, streaming off the back of him
    layer(p, bent([(33, 9 + u), (42, 6 + u), (49, 10 - u), (57, 6 + 2 * u)], 5, 1), SEAT)
    layer(p, bent([(34, 14 + u), (43, 14 + u), (49, 18 - u), (56, 15 + u)], 5, 1), SEAT)
    layer(p, bent([(32, 19 + u), (40, 21 + u), (46, 26 - u)], 4, 1), SEAT)
    # far leg, behind; near leg, out in front on its toe
    if riled:
        layer(p, bent([(35, 37), (43, 40), (48, 47)], 4, 3), BLUE)
        layer(p, rows(45, 47, ['..aa', '.aaa', 'aaaa']), BLACK)
    else:
        layer(p, bent([(35, 37), (40, 44), (47, 48 - 2 * u)], 4, 3), BLUE)
        layer(p, rows(46, 46 - 2 * u, ['.aa', 'aaa', 'aaa', 'aa.']), BLACK)
    # the coat, collar up, hunched over
    layer(p, poly([(26, 21 + u), (36, 22 + u), (40, 30), (47, 40), (41, 39), (39, 43), (34, 39), (28, 41), (24, 33)]), BLUE)
    layer(p, bent([(30, 37), (22, 39), (19, 49)], 4, 3), BLUE)
    layer(p, rows(12, 49, ['....aaa', '.aaaaaa', 'aaaaaaa']), BLACK)
    for y in (27, 31, 35):
        p.dot(29, y, GOLD[0])
    # the eye, thrust out ahead of the rest of him
    layer(p, lambda q: q.ell(11, 2 + u, 24, 23, '#ffffff'), LIN)
    p.ell(11, 7 + u, 12, 13, BLUE[1])
    p.ell(12, 8 + u, 10, 11, '#ff4a5e' if riled else GEL[1])
    if riled:
        p.ell(15, 12 + u, 3, 3, INK)
    else:
        p.ell(13, 10 + u, 6, 7, INK)
        p.rect(14, 11 + u, 2, 2, '#ffffff')
    p.art(27, 11 + u, ['.r..', 'r.rr', '....', '.r..', 'r.r.'], {'r': '#ff4a5e'})
    # a watchman's cap for an eyelid
    layer(p, rows(14, 1 + u, ['...aaaaaaaaaaa...', '.aaaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaaa']), BLUE)
    layer(p, rows(8, 5 + u, ['...' + 'a' * 13, 'a' * 15 + '.']), BLACK)
    p.rect(18, 2 + u, 3, 2, GOLD[1])
    layer(p, bent([(26, 24 + u), (32, 25 + u), (38, 23 + u)], 4), SEAT)
    # the lantern, held out as far as it'll go
    if riled:
        layer(p, bent([(36, 26 + u), (44, 30 + u), (50, 25 + u)], 4, 3), BLUE)
        layer(p, rows(48, 21 + u, HAND), LIN)
        layer(p, bent([(28, 27 + u), (17, 33 + u), (9, 29 + u)], 4, 3), BLUE)
        ly = 29 + u
    else:
        # a finger to where his lips would be
        layer(p, bent([(35, 27 + u), (31, 33 + u), (24, 27 + u)], 4, 3), BLUE)
        layer(p, rows(20, 22 + u, ['.a...', '.a...', '.aaa.', 'aaaaa', '.aaa.']), LIN)
        layer(p, bent([(28, 28 + u), (18, 34 + u), (9, 32 + u)], 4, 3), BLUE)
        ly = 31 + u
    layer(p, rows(5, ly - 2, HAND), LIN)
    sway = u if riled else 0
    layer(p, rows(3 - sway, ly + 3, ['...aa...', '.aaaaaa.', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', '.aaaaaa.', 'aaaaaaaa']), GOLD)
    p.rect(5 - sway, ly + 5, 4, 4, '#ff4a5e' if riled else '#ffffff')
    return p


# ------------------------------------------------------------------ the clock: master of the house. A grandfather clock with a
# grandfather's back. He straightens up when he's angry, and duels with his long hand
def clock(f):
    riled, u = f >= 2, f % 2
    p = Pix(78, 80)
    if riled:
        # cape, thrown out behind him
        layer(p, poly([(42, 26), (52, 27), (63, 36 + u), (74, 34 - u), (69, 44), (76, 52 + u), (66, 56), (67, 66), (54, 62), (46, 52)]), PLUM)
        # a lunge
        layer(p, bent([(48, 52), (58, 60), (66, 71)], 7, 4), LIN)
        layer(p, rows(61, 69, ['.aaaaa..', '.aaaaaa.', 'aaaaaaaa', 'aaaaaaaa']), BLACK)
        layer(p, bent([(42, 53), (30, 56), (27, 68)], 7, 4), LIN)
        layer(p, rows(17, 67, ['.....aaaaaa.', '.....aaaaaa.', '...aaaaaaaa.', 'aaaaaaaaaaa.', 'aaaaaaaaaaaa']), BLACK)
        p.rect(23, 67, 5, 1, GOLD[1])
        spine = [(46, 49), (45, 41), (40, 31), (35, 24)]
        hx, hy, s = 21, 5 + u, [0, 0, -3, 3][f]
        heart = (43 + s, 47)
    else:
        # cape, hanging off the hump of him
        layer(p, poly([(38, 17 + u), (52, 18 + u), (62, 30 + u), (64, 46), (68, 71), (60, 68), (54, 73), (47, 68), (42, 72), (42, 40)]), PLUM)
        for x in (43, 53):
            layer(p, bent([(x, 58), (x - 2, 64), (x, 72)], 6, 4), LIN)
            layer(p, rows(x - 8, 70, ['.....aaaaa', '.....aaaaa', '..aaaaaaaa', 'aaaaaaaaaa', 'aaaaaaaaaa']), BLACK)
            p.rect(x - 3, 70, 5, 1, GOLD[1])
        spine = [(50, 55), (53, 45), (51, 33 + u), (43, 24 + u), (33, 23 + u)]
        hx, hy, s = 13, 13 + u, [-2, 2, 0, 0][f]
        heart = (37 + s, 55)
    # the case, bent as he is, with its glass door
    layer(p, bent(spine, 19, 15), WOOD)
    layer(p, bent(spine[:-1], 10, 9), BLACK)
    x, y = spine[0]
    layer(p, rows(x - 13, y + 5, ['.' + 'a' * 25 + '.', 'a' * 27, 'a' * 27, 'a' * 27, '.' + 'a' * 25 + '.']), WOOD)
    # his heart, on its string: it hangs straight, whatever the rest of him does
    top = (43, 33) if riled else (39, 28 + u)
    p.line([top, heart], GOLD[1])
    layer(p, rows(heart[0] - 3, heart[1] - 1, ['.aa.aa.', 'aaaaaaa', 'aaaaaaa', '.aaaaa.', '..aaa..', '...a...']), SEAT)
    # epaulette
    ex, ey = (43, 24 + u) if riled else (44, 18 + u)
    layer(p, rows(ex, ey, ['..aaaaaa..', 'aaaaaaaaaa', 'aaaaaaaaaa', 'a.a.a.a.aa']), GOLD)
    # the head: the dial under its gable, horns and all
    layer(p, rows(hx, hy - 4, ['...........a...........', '.........aaaaa.........', '.......aaaaaaaaa.......', '.....aaaaaaaaaaaaa.....', '...aaaaaaaaaaaaaaaaa...', '.aaaaaaaaaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaaaaaaaaa.'] + ['..' + 'a' * 19 + '..'] * 14 + ['...' + 'a' * 17 + '...', '.....' + 'a' * 13 + '.....']), WOOD)
    for x in (hx - 1, hx + 20):
        layer(p, rows(x, hy - 2, ['.aa.', 'aaaa', 'aaaa', '.aa.']), GOLD)
    layer(p, lambda q: q.ell(hx + 1, hy + 1, 18, 18, '#ffffff'), LIN)
    p.rect(hx + 9, hy + 2, 2, 1, INK)
    p.rect(hx + 17, hy + 9, 1, 2, INK)
    if riled:
        p.art(hx + 2, hy + 5, ['kk......kk.', '.kkk..kkk..', '..rk..kr...', '...........', '...........', 'k.........k', 'kkk.....kkk', '..kkkkkkk..', '.kwkwkwkwk.', '..kkkkkkk..'], {'k': INK, 'r': '#ff4a5e', 'w': '#ffffff'})
    else:
        # a moustache at twenty past eight
        p.art(hx + 2, hy + 5, ['kkk....kkk.', '.k......k..', '.k......k..', '...........', '....kkk....', '..kkkkkkk..', 'kkkk...kkkk', 'k.........k'], {'k': INK})
    if riled:
        layer(p, bent([(49, 30 + u), (61, 27 + u), (65, 17 + u)], 6, 4), PLUM)
        layer(p, rows(63, 12 + u, HAND), LIN)
        layer(p, bent([(41, 33 + u), (29, 36 + u), (18, 32 + u)], 6, 4), PLUM)
        # the long hand, point first
        layer(p, lambda q: (limb(q, [(17, 31 + u), (9, 28 + u)], 3, '#ffffff'), q.poly([(11, 23 + u), (1, 24 + u), (7, 33 + u)], '#ffffff')), GOLD)
        layer(p, rows(14, 29 + u, HAND), LIN)
    else:
        # both hands on it: it's his cane till then
        layer(p, bent([(50, 28 + u), (44, 42 + u), (27, 45 + u)], 6, 4), PLUM)
        layer(p, rows(21, 41 + u, ['..aa..'] * 18 + ['.aaaa.', 'aaaaaa', 'aaaaaa', '.aaaa.', '..aa..'] + ['..aa..'] * (10 - u)), GOLD)
        layer(p, rows(20, 38 + u, ['.aaaaaa.', 'aaaaaaaa', '.aaaaaa.']), GOLD)
        layer(p, rows(21, 42 + u, ['.aaaaa.', 'aaaaaaa', 'aaaaaaa', 'aaaaaaa', '.aaaaa.']), LIN)
    return p


ALL = dict(Chair=chair, Mimic=mimic, Slime=slime, Zombie=zombie, Eye=eye, Clock=clock)

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    paths = [os.path.join(OUT, n + '.png') for n in ALL]
    for path, draw in zip(paths, ALL.values()):
        sheet([draw(i) for i in range(4)], path, 18)
    if len(sys.argv) > 1:
        contact(paths, sys.argv[1], 2)
