"""
Cold Storage's people, one drawn pixel to a map pixel. Flat colours, one hard shadow where something lies over something, and the
detail in what they wear and carry. Shapes are laid out as polygons and finished by hand in letters.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Cold')
K, W = '#120c22', '#f6f8ff'
PAL = dict(k=K, w=W,
    s='#a4b8ec', b='#5f7ccc',               # snow in the shade, and deeper
    n='#3b4790', N='#6277cf',               # navy, where light gets to it
    o='#ff9a3e', O='#b8502e',               # carrots, beaks, beards
    r='#e23a54', R='#8c2048',               # red wool
    c='#ffe4b4', f='#ec9656', d='#a24c3e',  # fur, light to dark
    t='#9a6248', T='#5a3238',               # twigs, wood, leather
    m='#a0a9d0', M='#5f6694',               # steel
    i='#8adcfa', I='#4a86dc',               # ice
    p='#ea4f9e', P='#8f2c7c',               # her pink
    e='#f4e4c0', E='#ab8c74')               # bone


class Board(Pix):
    """Paper with a margin all round; frames() cuts it to size afterwards."""
    X, Y = 32, 40

    def __init__(self, w=170, h=190):
        super().__init__(w, h)

    def rect(self, x, y, w, h, col): super().rect(x + self.X, y + self.Y, w, h, PAL.get(col, col))
    def dot(self, x, y, col): super().dot(x + self.X, y + self.Y, PAL.get(col, col))
    def poly(self, pts, col): super().poly([(x + self.X, y + self.Y) for x, y in pts], PAL.get(col, col))
    def line(self, pts, col, width=1): super().line([(x + self.X, y + self.Y) for x, y in pts], PAL.get(col, col), width)


# One stuff in its tones, and the one a fold in it is drawn with
STUFF = {'n': ('nN', 'N'), 'w': ('wsb', 's'), 'f': ('cfd', 'd'), 'p': ('pP', 'P'), 'i': ('iI', 'I'), 't': ('tT', 'T'), 'r': ('rR', 'R'), 'e': ('eE', 'E'), 'm': ('mM', 'M')}


def soften(p, q, stuff):
    """Where the dark line of <q> would fall on more of the same stuff it's only a fold: limbs grow out of bodies."""
    same, fold = {c(PAL[t]) for t in STUFF[stuff][0]}, c(PAL[STUFF[stuff][1]])
    under, over, dark = p.im.load(), q.im.load(), c(K)
    for y in range(p.h):
        for x in range(p.w):
            if over[x, y] == dark and under[x, y] in same:
                over[x, y] = fold


def art(p, x, y, text, flip=False, joins=None):
    q = Board(p.w, p.h) if joins else p
    q.art(x, y, [r[::-1] if flip else r for r in text], PAL)
    if joins:
        soften(p, q, joins)
        p.im.alpha_composite(q.im)


def lay(p, q, on, line, joins):
    """<q> goes onto <p>, with <on> drawn inside its edges and a line round it."""
    mask = q.im.getchannel('A')
    for shape, tone in on:
        o = Board(p.w, p.h)
        if len(shape) == 2:
            o.line(shape, tone)
        else:
            o.poly(shape, tone)
        q.im.paste(o.im, (0, 0), Image.composite(o.im.getchannel('A'), Image.new('L', o.im.size, 0), mask))
    if line:
        inner = q.im.getchannel('A')
        q.outline(PAL[line])
        if joins:
            rim = Board(p.w, p.h)
            rim.im = q.im.copy()
            soften(p, rim, joins)
            q.im = Image.composite(q.im, rim.im, inner)
    p.im.alpha_composite(q.im)


def piece(p, pts, col, on=(), line='k', smooth=True, joins=True):
    q = Board(p.w, p.h)
    q.poly(curve(list(pts) + [pts[0]], 8) if smooth else pts, col)
    lay(p, q, on, line, joins and (col if col in STUFF else None))


def sleeve(p, pts, wide, end, col, on=(), line='k', joins=True):
    """An arm or a leg: tapers, bends."""
    q = Board(p.w, p.h)
    way = curve(pts)
    for i, (x, y) in enumerate(way):
        w = (wide + (end - wide) * i / (len(way) - 1)) / 2
        for yy in range(int(y - w) - 1, int(y + w) + 2):
            for xx in range(int(x - w) - 1, int(x + w) + 2):
                if (xx - x) ** 2 + (yy - y) ** 2 <= w * w + .1:
                    q.dot(xx, yy, col)
    lay(p, q, on, line, joins and (col if col in STUFF else None))


# ------------------------------------------------------------------ Tagsby: the penguin on the door, and a thermometer taller than
# he is
CAP = ['.........kkkkkkk......',
       '......kkkrrrrrRRkk....',
       '....kkrrrrkkkrrRRRk...',
       '...krrrrrkoookrRRRRk..',
       '...krrrrrkowokrRRRRk..',
       '...kRrrrrrkkkRRRRRRk..',
       '..kkkkkkkkkkkkkkkkkkk.',
       '.kNNNnnnnnkkkkkkkkkkk.',
       'kNnnnnnnkkkkkkkkkkkk..',
       '.kkkkkkk..............']
PENGUIN = ['......kkkkkkkkkkkk....',
           '.....kwwwwwkknnnnnk...',
           '....kwwwwwwwwknnnnnk..',
           '....kkkkwwkkkkwknnnnk.',
           '....kwkkwwwkkwwknnnnk.',
           '..kkkwkkwwwkkwwknnnnnk',
           'kkooowwwwwwwwwwknnnnnk',
           'koooooowwwwwwwsknnnnnk',
           'kkkkkOowwwwwwsknnnnnnk',
           '..kooOwwwwwwssknnnnnk.',
           '...kkkwwwwsssknnnnnnk.',
           '.....kkssssskknnnnnk..',
           '.......kkkkkknnnnkk...']
PENGUIN2 = ['......kkkkkkkkkkkk....',
            '.....kwwwwwwknnnnnk...',
            '....kkkwwwwkkwknnnnk..',
            '....kwkkkwkkkwwknnnnk.',
            '....kwrkkwrkkwwknnnnk.',
            '.kkkkwwwwwwwwwwknnnnnk',
            'kooooowwwwwwwwwknnnnnk',
            'koooooowwwwwwwsknnnnnk',
            '.kkkkkkowwwwwsknnnnnnk',
            '...krrkowwwwssknnnnnk.',
            '.kkkkkkOwwwsssknnnnnk.',
            '.kooooOkwssskknnnnnk..',
            '..kkkkk.kkkkknnnnkk...']
WEB = ['...kkkkk..', '..kooooOk.', '.kookooOOk', 'koookoookO', 'kkkkkkkkk.']
TAG = ['..kk..', '.kwwk.', 'kwwwwk', 'kwrrwk', 'kwwwsk', 'kwrwsk', 'kwwssk', '.kkkk.']


def glass(p, x, y, long, up=True):
    """The thermometer: a bulb, a tube, a red thread in it and marks down the side. Lying down, the bulb goes first."""
    q = Board(p.w, p.h)
    q.rect(x, y + 1, 5, long - 1, 'k'); q.rect(x + 1, y, 3, long, 'k')
    q.rect(x + 1, y + 1, 1, long - 2, 'w'); q.rect(x + 2, y + 1, 1, long, 'w'); q.rect(x + 3, y + 1, 1, long, 's')
    q.rect(x + 2, y + long // 4, 1, long - long // 4, 'r')
    for n in range(4, long - 3, 4):
        q.rect(x + 3, y + n, 1, 1, 'k')
    art(q, x - 2, y + long - 1, ['..kkrkk..', '.krrrrrk.', 'krwrrrrRk', 'krwrrrrRk', 'krrrrrRRk', '.krrrRRk.', '..kkkkk..'])
    if not up:
        # (On its side: x and y are where the end of the tube is)
        box = (x + q.X - 3, y + q.Y - 1, x + q.X + 9, y + q.Y + long + 8)
        turned = q.im.crop(box).transpose(Image.ROTATE_270)
        q = Board(p.w, p.h)
        q.im.paste(turned, (x + q.X - turned.width, y + q.Y - 6))
    p.im.alpha_composite(q.im)


def tagsby(f):
    p, u = Board(), f % 2
    if f < 2:
        # a board under his arm, a tail under his coat
        piece(p, [(33, 40), (41, 47), (47, 52), (40, 53), (31, 50)], 'n', [([(41, 47), (47, 52), (40, 53), (36, 49)], 'k'), ([(36, 45), (42, 51)], 'N')], smooth=False)
        art(p, 18, 51, WEB); art(p, 28, 50, WEB)
        # the far flipper, and the board he writes it all down on
        piece(p, [(28, 23), (35, 25), (42, 30 + u), (49, 32 + u), (47, 37 + u), (39, 37 + u), (31, 33)], 'n', [([(35, 25), (42, 30 + u), (49, 32 + u), (41, 33 + u)], 'N')])
        art(p, 43, 23 + u, ['...kkkk....', '.kkkmmkkk..', 'kttkkkkttk.', 'ktwwwwwwtk.', 'ktwkkkwwttk', '.ktwwwwwwtk', '.ktwkkwkwtk', '.ktwwwwwwtk', '.ktwkkkwwtk', '..ktwwwwwtk', '..ktttttttk', '...kkkkkkk.'])
        art(p, 41, 30 + u, ['kkkk.', 'nnnnk', 'kkkkk', 'nnnk.', 'kkk..'])
        piece(p, [(20, 22), (29, 21), (36, 28), (38, 38), (35, 48), (26, 53), (17, 50), (13, 42), (14, 31)], 'n', [
            ([(10, 24), (20, 23), (24, 31), (24, 42), (20, 54), (8, 50)], 'w'),
            ([(24, 40), (20, 54), (12, 50), (18, 48)], 's'), ([(12, 26), (22, 26), (24, 30), (14, 29)], 's'),
            ([(33, 24), (37, 34), (36, 40), (34, 32)], 'N'), ([(27, 44), (27, 54)], 'k'), ([(30, 47), (34, 51), (28, 54)], 'k')])
        # his own tag, on a string
        p.line([(17, 25), (20, 33)], 'r'); p.line([(25, 25), (21, 33)], 'r'); art(p, 17, 33, TAG)
        glass(p, 3, 3 + u, 43)
        piece(p, [(21, 26), (27, 28), (24, 35), (16, 38), (8, 37 + u), (4, 33 + u), (9, 32 + u), (15, 31)], 'n', [
            ([(22, 26), (26, 28), (22, 32), (15, 33), (16, 31)], 'N')])
        art(p, 1, 30 + u, ['.kkk...', 'knnnkk.', '.kkknnk', 'knnnnnk', '.kkknnk', '.knnnnk', '..kkkk.'])
        art(p, 11, 10 + u, PENGUIN); art(p, 10, 2 + u, CAP)
        p.rect(32, 27, 1, 1, 'w')
    else:
        # down the ice on his belly, the far flipper up behind him
        piece(p, [(27, 33), (32, 23), (41, 15 - u), (49, 13 - u), (45, 18 - u), (48, 20 - u), (42, 22 - u), (44, 25 - u), (37, 34)], 'n', [
            ([(28, 32), (33, 23), (41, 15 - u), (48, 13 - u), (37, 22)], 'N')], smooth=False)
        art(p, 53, 36 - u, WEB[::-1], True); art(p, 50, 43 + u, WEB[::-1], True)
        piece(p, [(12, 34), (22, 29), (36, 30), (49, 35), (55, 42), (48, 48), (34, 52), (18, 52), (11, 46)], 'n', [
            ([(8, 50), (22, 46), (38, 47), (52, 46), (46, 54), (12, 56)], 'w'), ([(20, 49), (38, 49), (50, 47), (46, 54), (14, 56)], 's'),
            ([(36, 31), (49, 36), (52, 39), (42, 36)], 'N'), ([(44, 39), (52, 43)], 'k'), ([(41, 42), (47, 45)], 'k')])
        glass(p, 24, 48 + u, 30, False)
        piece(p, [(26, 36), (32, 40), (28, 48), (19, 51), (12, 49), (17, 45), (22, 42)], 'n', [([(26, 36), (30, 39), (25, 44), (19, 46), (22, 42)], 'N')])
        art(p, 8, 45 + u, ['.kkkkk.', 'knnnnnk', '.kkknnk', 'knnnnnk', '.kkknnk', '.knnnk.', '..kkk..'])
        art(p, 2, 22 + u, PENGUIN2)
        art(p, 6, 9 - u * 2, CAP)
        for x, y, t in ((-6, 38, ['.ii', 'iw.']), (60, 52, ['iiiiii']), (40, 55, ['iiiiiiiii']), (64, 47, ['iii'])):
            art(p, x, y, t)
    return p


# ------------------------------------------------------------------ Flinka: the warmest thing in the building, holding on to herself
MITT = ['...kkkkk..', '..krrrrrk.', '.krrrrrrrk', 'kkrwrwrwrk', 'rrkrrrrrRk', 'rrkrwrwrRk', '.kkrrrrRk.', '..krrRRk..', '..kkkkkk..', '..kwswsk..', '..kkkkkk..']
FLINX = ['......cc..ccc......',
         '....ccccccccccc....',
         '..ccccccccccccccc..',
         '.ccckkkcccckkkcccd.',
         '.cckcwwkccckwwkccf.',
         'ccckkkwkccckkwkcccf',
         '.cckkkwkccckkwkccff',
         '.pppkkkccccckkccff.',
         'pwwppppcccccccccff.',
         'pwpppppcccccccccf..',
         'ppppppPccccccccfff.',
         '.pppPPccccccccff...',
         '..ccckkckkckcccf...',
         '...ccckcckcccff....',
         '.....cccccffff.....',
         '.......cfff........']
FLINX2 = ['......cc..ccc......',
          '....ccccccccccc....',
          '..cckkccccccckkcc..',
          '.cckkccckkkccckkcd.',
          '.ccckkkcccckkkcccf.',
          'cckwwwwkcckwwwwkccf',
          '.ckwkkwkcckwkkwkcff',
          '.pppkwwkcckwkkwkff.',
          'pwwppppcccckkkkcff.',
          'pwpppppkkkkkkkkcf..',
          'ppppppPwwkwwkkkcff.',
          '.pppPPkkkkkkkkkcf..',
          '..cckkkkppppkkkff..',
          '...cckkkpppkkkff...',
          '....cckkkkkkkff....',
          '......ccffff.......']
BOOT = ['....kkkkk.', '...kcccck.', '...kkkkkk.', '..kttttTk.', '.ktttttTk.', 'kttTttTTk.', 'kkkkkkkkkk']


def flinka(f):
    p, u = Board(), f % 2
    if f < 2:
        art(p, 13, 45, BOOT); art(p, 25, 46, BOOT)
        # her ears: one up, one thinking about it
        piece(p, [(28, 12), (33, 3), (41, -1), (46, 2 + u), (44, 8 + u), (38, 14), (35, 19)], 'f', [([(33, 12), (37, 6), (43, 3 + u), (39, 10), (35, 16)], 'd'), ([(35, 1), (41, -1), (45, 1 + u), (39, 2)], 'c')])
        piece(p, [(16, 13), (13, 17), (15, 20), (10, 23), (13, 27), (12, 31), (14, 34), (12, 39), (15, 41), (14, 45), (19, 43), (22, 48), (26, 44), (31, 48), (33, 43), (39, 44), (38, 39), (43, 36), (40, 32), (43, 27), (39, 24), (41, 19), (36, 17), (36, 11), (31, 12), (28, 7), (24, 10), (19, 8), (19, 12)], 'f', [
            ([(41, 19), (43, 27), (40, 32), (43, 36), (38, 39), (39, 44), (33, 43), (31, 48), (27, 44), (34, 39), (36, 30), (37, 22)], 'd'),
            ([(14, 27), (24, 28), (32, 23), (31, 28), (26, 31), (18, 32)], 'd'), ([(12, 34), (15, 38)], 'd'), ([(35, 28), (33, 32), (36, 31)], 'k'), ([(20, 8), (24, 10), (28, 7), (29, 11), (22, 13)], 'c'),
            ([(13, 17), (17, 19)], 'd'), ([(36, 20), (34, 24)], 'k'), ([(39, 32), (36, 33)], 'k'), ([(22, 48), (22, 43)], 'k')], smooth=False)
        art(p, 7, 12 + u, FLINX)
        piece(p, [(20, 12), (15, 6), (15, 1), (19, -2), (24, 1), (29, 7), (29, 13)], 'f', [([(19, 1), (24, 7), (25, 13), (20, 8)], 'd'), ([(15, 1), (19, -2), (21, 0), (17, 3)], 'c')])
        # she's got hold of herself: the far hand's come all the way round to her back, the near arm's across her front
        art(p, 34, 27 + u, ['.kkkkkk.', 'kkrrwrRk', 'krrrrrRk', '.kkkkrRk', 'krrwrrRk', 'krrrrrRk', '.kkkkrRk', 'krrrrRk.', '.kkkkk..'])
        q = Board(p.w, p.h)
        q.poly(curve([(25, 23), (21, 31), (10, 31), (8, 42), (22, 45), (33, 42), (36, 32), (34, 23), (25, 23)], 8), 'd')
        px, on = q.im.load(), p.im.load()
        for yy in range(p.h):
            for xx in range(p.w):
                if px[xx, yy][3] and on[xx, yy] in (c(PAL['f']), c(PAL['c'])):
                    on[xx, yy] = c(PAL['d'])
        sleeve(p, [(30, 26), (31, 39 + u), (18, 37 + u)], 8, 6, 'f', [([(25, 23), (31, 21), (30, 28), (29, 35 + u), (27, 34 + u)], 'c'), ([(27, 34 + u), (17, 32 + u), (16, 36 + u), (26, 37 + u)], 'c'), ([(27, 38 + u), (24, 36 + u)], 'd')])
        art(p, 9, 32 + u, TURN(MITT), True)
    else:
        sleeve(p, [(18, 38), (13, 44), (16, 51)], 7, 5, 'f', [([(20, 42), (15, 45), (19, 53)], 'd')]); art(p, 8, 49, BOOT, joins='f')
        sleeve(p, [(31, 38), (42, 46), (50, 41 - u)], 8, 5, 'f', [([(30, 42), (42, 51), (52, 44), (43, 46)], 'd')]); art(p, 48, 35 - u, TURN(BOOT), joins='f')
        # the far arm
        sleeve(p, [(15, 25), (0, 27), (-7, 13 + u)], 9, 5, 'f', [([(14, 30), (-1, 33), (-7, 20), (0, 27)], 'd')])
        piece(p, [(16, 9), (10, 3), (4, -5 + u), (4, -10 + u), (9, -10 + u), (15, -4), (22, 5)], 'f', [([(8, -7 + u), (13, -1), (18, 6), (12, 2)], 'd'), ([(4, -10 + u), (9, -10 + u), (12, -7), (6, -7 + u)], 'c')])
        piece(p, [(28, 6), (33, -3), (39, -9 - u), (44, -10 - u), (45, -5 - u), (40, 3), (34, 11)], 'f', [([(41, -7 - u), (38, 1), (33, 8), (35, 0)], 'd'), ([(38, -9 - u), (44, -10 - u), (43, -8 - u), (36, -5)], 'c')])
        piece(p, [(15, 8), (12, 12), (13, 16), (8, 18), (11, 23), (6, 27), (10, 30), (8, 36), (14, 37), (15, 43), (20, 41), (23, 46), (28, 42), (34, 45), (35, 40), (42, 40), (40, 35), (45, 31), (42, 27), (45, 21), (40, 19), (41, 13), (36, 13), (35, 7), (30, 9), (27, 4), (22, 8), (17, 5)], 'f', [
            ([(41, 13), (45, 21), (42, 27), (45, 31), (40, 35), (42, 40), (35, 40), (34, 45), (28, 42), (23, 46), (22, 41), (32, 37), (37, 29), (38, 19)], 'd'),
            ([(12, 25), (22, 27), (28, 20), (29, 24), (24, 29), (15, 28)], 'd'), ([(13, 34), (22, 33), (26, 37), (21, 42), (17, 41)], 'c'), ([(17, 37), (19, 41)], 'f'), ([(31, 31), (29, 35), (32, 34)], 'd'), ([(33, 16), (35, 20)], 'd'), ([(18, 5), (22, 8), (27, 4), (28, 9), (20, 10)], 'c'), ([(38, 22), (35, 25)], 'k'), ([(39, 34), (35, 34)], 'k'), ([(23, 46), (23, 41)], 'k')], smooth=False)
        art(p, 7, 10 + u, FLINX2)
        art(p, -12, 3 + u, MITT, True)
        sleeve(p, [(33, 24), (48, 26), (54, 9 - u)], 9, 5, 'f', [([(35, 29), (49, 32), (57, 12), (50, 22)], 'd'), ([(46, 22), (49, 24)], 'd')])
        art(p, 49, -2 - u, MITT)
    return p


def TURN(rows):
    """On its side."""
    w = max(map(len, rows))
    r = [x.ljust(w, '.') for x in rows]
    return [''.join(r[len(r) - 1 - j][i] for j in range(len(r))) for i in range(w)]


# ------------------------------------------------------------------ Drifton: a snowman who won't go out without an umbrella. Or in
SNOWHEAD = ['....kkkkkkkk....',
            '..kkwwwwwwwwkk..',
            '.kwwwwwwwwwwwsk.',
            '.kwwwwwwwwwwwssk',
            'kwkkkwwwkkkkwwsk',
            'kwwwwwwkwwwkkwsk',
            'kwkkkwwkwkkwkwsk',
            'kwwwwwwkwkkwkwsk',
            'kwwwwwwwkkkkwssk',
            'kwwwwwwwwwwwwssk',
            'kwkwwkwwkwwwssk.',
            '.kwkkwkkwwwsssk.',
            '.kwwwwwwwwsssbk.',
            '..kkwwwsssskkk..',
            '....kkkkkkk.....']
SNOWHEAD2 = ['....kkkkkkkk....',
             '..kkwwwwwwwwkk..',
             '.kwkwwwwwwwkwsk.',
             '.kwkkkwwwkkkwssk',
             'kwwwkkkwkkkwwwsk',
             'kwwkkkwwwkkkwwsk',
             'kwwkkkwwwkkkwwsk',
             'kwwwkwwwwwkwwwsk',
             'kwwwwwwwwwwwwssk',
             'kwkkkkkkkkkkwssk',
             'kwkwkwkwkwkkssk.',
             '.kkkkkkkkkkwssk.',
             '.kwkwkwkwkssbbk.',
             '..kkkkkkksskkk..',
             '....kkkkkkk.....']
CARROT = ['.....kkkk', '..kkkooook'[:9], 'kkoooOoook'[:9], '.kkOoooOo', '...kkkkkk']
TWIGS = ['kt..kt...', '.kt.kt.k.', '..kttk.kt', 'kkkttkkt.', 'tttttttk.', 'kkkttttk.', '...kkttTk']


def drifton(f):
    p, u = Board(), f % 2
    # what's run off him already
    piece(p, [(4, 57), (12, 54), (36, 54), (47, 57), (36, 60), (14, 60)], 'i', [([(8, 57), (18, 60), (40, 59), (46, 57), (34, 61)], 'I'), ([(12, 56), (18, 56)], 'w')])
    lean = 0 if f < 2 else -5
    piece(p, [(11, 49), (13, 41), (22, 36), (33, 38), (40, 45), (40, 53), (34, 58), (17, 58)], 'w', [
        ([(37, 42), (42, 48), (40, 58), (18, 60), (15, 55), (28, 55), (35, 50)], 's'), ([(38, 52), (34, 59), (24, 59), (33, 55)], 'b'),
        ([(17, 38), (33, 36), (36, 41), (28, 43), (20, 41)], 's'), ([(17, 48), (20, 50)], 's'), ([(17, 51), (22, 53)], 's')])
    # a door in his front, for the ice pack he keeps in there
    art(p, 19, 44, ['kkkkkkkk', 'kiiwiiIk', 'kiwiiiIk', 'kkkkkkkk'])
    x = 17 + lean
    if f < 2:
        # the far arm, and the umbrella in it
        sleeve(p, [(8, 6), (8, 22), (9, 38)], 2, 2, 't'); art(p, 7, 37, ['.tk.', '.tkk', 'ktkt', 'kttk', '.kk.'])
        sleeve(p, [(21, 30 + u), (14, 37), (9, 31)], 3, 2, 't', [([(20, 32), (14, 40), (9, 33), (14, 36)], 'T')])
        art(p, 5, 25, ['.kkkkk.', 'kttttTk', '.kkktTk', 'ktttTTk', '.kkktTk', '..kkkk.'])
    else:
        art(p, -3, 25, ['ktk.', 'ktk.', 'kttk', '.ktk', '.ktk', 'kttk', '.kk.'])
        sleeve(p, [(15, 30 + u), (8, 38), (0, 31)], 3, 2, 't', [([(15, 33), (8, 41), (1, 33), (8, 37)], 'T')]); art(p, -6, 26, ['.kkkkk.', 'kttttTk', '.kkktTk', 'ktttTTk', '.kkkkk.'])
    piece(p, [(x, 32 + u), (x + 3, 25 + u), (x + 11, 22 + u), (x + 20, 25 + u), (x + 23, 32 + u), (x + 19, 39 + u), (x + 8, 41 + u)], 'w', [
        ([(x + 20, 24 + u), (x + 25, 33 + u), (x + 19, 41 + u), (x + 6, 42 + u), (x + 15, 37 + u)], 's'), ([(x + 5, 22 + u), (x + 21, 23 + u), (x + 20, 29 + u), (x + 10, 28 + u)], 's'), ([(x + 20, 36 + u), (x + 15, 42 + u), (x + 21, 41 + u)], 'b')])
    for i in (30, 35):
        art(p, x + 5, i + u, ['kk.', 'kbk', 'kkk'])
    hx, hy = (24, 7 + u) if f < 2 else (14, 6 + u)
    # scarf: round twice, one end loose, with a fringe
    piece(p, [(hx + 10, hy + 16), (hx + 18, hy + 17), (hx + 24, hy + 22 - u * 2), (hx + 27, hy + 30 - u * 2), (hx + 21, hy + 28 - u), (hx + 16, hy + 22)], 'r', [
        ([(hx + 12, hy + 18), (hx + 20, hy + 23), (hx + 24, hy + 31), (hx + 18, hy + 27)], 'R'), ([(hx + 19, hy + 18), (hx + 16, hy + 23)], 'w'), ([(hx + 25, hy + 23), (hx + 20, hy + 27)], 'w')])
    art(p, hx, hy, SNOWHEAD if f < 2 else SNOWHEAD2)
    art(p, hx + 1, hy + 13, ['.kkkkkkkkkkkk..', 'krrrwrrrrwrrRk.', 'kRrrwrrrrwrRRRk', '.kkkkkkkkkkkkk.', 'krrrrwrrrrwrRk.', '.kRRRwRRRRwRk..', '..kkkkkkkkkk...'])
    art(p, hx - 6, hy + 6, CARROT)
    # an ice pack, tied on
    art(p, hx + 2, hy - 5, ['....kkkk....', '...kttttk...', '..kkkkkkkk..', '.kiwiiiiIIk.', 'kiwwiiiiiIIk', 'kiiiiiiiIIIk', '.kkkkkkkkkk.'])
    if f < 2:
        # tilted at you, and he's behind it. One rib's gone
        piece(p, [(-9, 24), (-8, 14), (-3, 5), (6, -2), (17, -5), (28, -3), (35, 3), (29, 2), (25, 7), (19, 5), (15, 11), (8, 10), (5, 17), (-1, 16), (-4, 25)], 'r', [
            ([(17, -5), (28, -3), (35, 3), (29, 2), (25, 7), (22, 1)], 'R'), ([(6, -2), (10, 4), (8, 10), (5, 17), (-1, 16), (1, 8)], 'R'),
            ([(6, -2), (0, 8)], 'k'), ([(0, 8), (-1, 17)], 'k'), ([(7, -2), (9, 11)], 'k'), ([(7, -2), (18, 5)], 'k'), ([(8, -2), (26, 2)], 'k'), ([(-6, 12), (-3, 7)], 'w')])
        # patched
        art(p, 10, -1, ['kkkkk', 'kcfck', 'kfcfk', 'kcfck', 'kkkkk']); p.dot(9, 0, 'w'); p.dot(15, 2, 'w'); p.dot(11, 4, 'w')
        art(p, 2, -6, ['.kk.', 'kttk', '.ktt', '..k.'])
        # the near arm keeps you off
        sleeve(p, [(37, 32 + u), (47, 40), (57, 32)], 3, 2, 't', [([(38, 34), (47, 43), (58, 34), (47, 40)], 'T')]); art(p, 54, 23, TURN(TWIGS)[:9])
    else:
        # shut, and held like a sword he's never used
        sleeve(p, [(31, 30 + u), (40, 32), (45, 22), (44, 12 - u)], 3, 2, 't', [([(33, 32), (41, 35), (47, 23), (43, 29)], 'T')]); art(p, 45, 21 - u, ['k.', 'tk', '.k'])
        piece(p, [(35, 6 - u), (36, 0 - u), (41, -3 - u), (49, -2 - u), (53, 4 - u), (50, 11 - u), (42, 12 - u)], 'w', [([(49, -2 - u), (53, 6 - u), (45, 14 - u), (39, 12 - u), (46, 7 - u)], 's'), ([(40, 2 - u), (42, 3 - u)], 's'), ([(43, 7 - u), (45, 8 - u)], 'b')])
        for i in (39, 43, 47):
            art(p, i, 8 - u, ['kk', 'tk', 'tk', 'kk'])
        art(p, -10, -13, ['.kk.', 'kttk', '.ktk', '.ktk'])
        piece(p, [(-9, -10), (-5, -9), (0, 6), (3, 22), (1, 25), (-5, 26), (-7, 24), (-11, 6)], 'r', [([(-6, -10), (0, 6), (4, 24), (-1, 27), (-4, 8)], 'R'), ([(-8, -8), (-4, 26)], 'k'), ([(-11, 12), (2, 9)], 'w'), ([(-11, 13), (2, 10)], 'w'), ([(-9, 0), (-7, 6)], 'w')])
        art(p, -7, 23, ['.kkkkkkk.', 'kttttttTk', '.kkkkktTk', 'ktttttTTk', '.kkkktTTk', '.kttttTk.', '..kkkkk..'])
    return p


# ------------------------------------------------------------------ Halfdan: froze in the middle of a charge
SKULL = ['....kkkkkkkkkkkkkk.',
         '...keeeeeeeeeeeeEk.',
         '..keeeeeeeeeeeeeEEk',
         '..kekkkkeeekkkkkeEk',
         '..kkkkkkkekkkkkkkEk',
         '..kkkiikkekkkiikkEk',
         '..kkkiikkekkkiikkEk',
         '..kekkkkekekkkkkeEk',
         '...keeekkkkkeeeeEk.',
         '...kOeekekekeeeEOk.']
HELM = ['..kk.........................kk..',
        '.keek.......................keek.',
        '.keeek.......kkkkkk........keeek.',
        '.kEeeek....kkmmmwmmkk.....keeeEk.',
        '..kEeeekkkkmmmmmmwmmmkkkkkeeeEk..',
        '..kEEeeeekmmmmkkmmmmmMkeeeeEEk...',
        '...kEEEeekmmmkmmkmmmMMkeeEEEk....',
        '....kkEEEkmmmkmmkmmMMMkEEEkk.....',
        '......kkkkmmmmkkmmmMMMkkkk.......',
        '.........kkkkkkkkkkkkkkk.........',
        '........kmwmkmwmkmwmkmwMk........',
        '........kMMMkMMMkMMMkMMMk........',
        '.........kkkkkkkkkkkkkkk.........']
AXE = ['..........kk..', '....kkkkkkmMk.', '.kkkmmmmmmmMMk', 'kwmmmmkmmkmMMk', 'kwmmmkmkkmkMMk', 'kwmmmmkmmkmMMk', '.kwmmmmmmmMMk.', '..kwmmkkkkkk..', '...kwk........', '....k.........']
BONEHAND = ['.kk.kk.kk..', 'keekeekeek.', 'kEekEekEek.', 'keekeekeekk', '.keeeeeekek', '..keEeEeeek', '...keeeEEk.', '....kkkkk..']
FUR_BOOT = ['..kkkkkkk..', '.kfcfcfcfk.', '.kkkkkkkkk.', '..kttttTk..', '.kttttTTk..', 'kttttTTTTk.', 'kkkkkkkkkkk']


def halfdan(f):
    p, u = Board(), f % 2
    hx, hy = (6, 11) if f < 2 else (2, 13 + u)

    def axe(a, b, flip=False):
        sleeve(p, [a, ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2), b], 2, 2, 't', [([(a[0] + 1, a[1]), (b[0] + 1, b[1])], 'T')])
        art(p, b[0] - (4 if flip else 9), b[1] - 4, AXE, flip)
    # the leg behind, the leg in front
    sleeve(p, [(37, 45), (46, 50), (57, 56)], 5, 4, 'e', [([(38, 48), (48, 54), (58, 59), (47, 51)], 'E')]); art(p, 53, 54, FUR_BOOT)
    p.rect(46, 48, 2, 4, 'k')
    if f < 2:
        axe((47, 22), (55, -4), True)
        sleeve(p, [(37, 27), (47, 28), (48, 19)], 5, 4, 'e', [([(38, 30), (49, 32), (51, 20), (47, 27)], 'E')]); art(p, 43, 14, BONEHAND)
    else:
        sleeve(p, [(38, 30), (49, 29), (56, 18 + u)], 5, 3, 'e', [([(40, 33), (52, 32), (57, 20), (50, 27)], 'E')]); art(p, 52, 9 + u, BONEHAND, True)
    # tunic, torn, over ribs
    piece(p, [(20, 30), (30, 24), (40, 27), (43, 36), (42, 44), (48, 54), (42, 52), (39, 57), (34, 51), (29, 56), (26, 51), (20, 54), (21, 44)], 'r', [
        ([(41, 27), (44, 38), (43, 45), (49, 55), (42, 53), (37, 46), (39, 36)], 'R'), ([(20, 45), (42, 45), (41, 48), (21, 49)], 'R'), ([(29, 48), (29, 57), (33, 52)], 'R'),
        ([(34, 28), (39, 29), (38, 40), (33, 39)], 'k'), ([(33, 31), (39, 32)], 'e'), ([(33, 34), (39, 35)], 'e'), ([(33, 37), (38, 38)], 'E')], smooth=False)
    art(p, 19, 41, ['kkkkkkkkkkkkkkkkkkkkkkkk', 'kttttkkkktttttTTttTTTTTk', 'ktTttkmmkttttttTTtTTTTTk', 'kttttkkkktttttTTttTTTTTk', 'kkkkkkkkkkkkkkkkkkkkkkkk'])
    # a small horn and a pouch on the belt
    art(p, 32, 44, ['.kkkk.', 'kfcffk', 'kkkkkk', 'kffddk', 'kfddddk'[:6], '.kkkk.'])
    sleeve(p, [(25, 47), (15, 49), (16, 59)], 5, 4, 'e', [([(24, 50), (16, 52), (18, 60), (17, 50)], 'E')]); p.rect(14, 49, 3, 2, 'k'); art(p, 9, 56, FUR_BOOT)
    # the beard kept growing
    bx, by = hx + 2, hy + 9
    if f < 2:
        piece(p, [(bx, by), (bx + 17, by), (bx + 19, by + 6), (bx + 15, by + 13), (bx + 16, by + 19), (bx + 11, by + 18), (bx + 9, by + 26), (bx + 6, by + 19), (bx + 1, by + 24), (bx, by + 16), (bx - 5, by + 15), (bx - 2, by + 8)], 'o', [
            ([(bx + 18, by + 2), (bx + 19, by + 7), (bx + 15, by + 13), (bx + 16, by + 20), (bx + 11, by + 18), (bx + 9, by + 27), (bx + 8, by + 17), (bx + 14, by + 9)], 'O'),
            ([(bx + 1, by + 24), (bx + 4, by + 13)], 'O'), ([(bx - 4, by + 15), (bx + 1, by + 9)], 'O'), ([(bx + 9, by + 14), (bx + 10, by + 10)], 'O')], smooth=False)
        art(p, bx + 2, by - 1, ['.kkkkkkkkk..', 'kekekekekkk.', 'kkkkkkkkkkk.', 'kkRRRRRRkkk.', 'kkRrrrrRkkk.', 'kkkRRRRkkk..', 'kekekekekk..', '.kkkkkkkk...'])
        art(p, bx + 10, by + 15, ['kkkk', 'kmMk', 'kkkk'])
    else:
        piece(p, [(bx, by), (bx + 17, by), (bx + 21, by + 7), (bx + 24, by + 17), (bx + 18, by + 14), (bx + 19, by + 23), (bx + 13, by + 18), (bx + 11, by + 27), (bx + 6, by + 19), (bx + 1, by + 23), (bx, by + 15), (bx - 5, by + 15), (bx - 2, by + 8)], 'o', [
            ([(bx + 18, by + 2), (bx + 21, by + 7), (bx + 24, by + 18), (bx + 18, by + 14), (bx + 19, by + 24), (bx + 13, by + 18), (bx + 11, by + 28), (bx + 9, by + 18), (bx + 15, by + 10)], 'O'),
            ([(bx + 1, by + 23), (bx + 4, by + 15)], 'O'), ([(bx - 4, by + 15), (bx + 1, by + 9)], 'O')], smooth=False)
        art(p, bx + 1, by - 1, ['.kkkkkkkkkkk..', 'kekekekekekkk.', 'kekekekekekkk.', 'kkkkkkkkkkkkk.', 'kkkkkkkkkkkkk.', 'kkkRRRRRRkkkk.', 'kkRrrrrrrRkkk.', 'kkRrrrrrrRkkk.', 'kkkRRRRRRkkk..', 'kekekekekekk..', '.kkkkkkkkkk...'])
    if f < 2:
        sleeve(p, [(31, 28), (23, 37), (8, 36)], 5, 4, 'e', [([(32, 32), (24, 41), (8, 40), (22, 38)], 'E')])
    else:
        axe((5, 43), (-4, 18 + u * 2))
        sleeve(p, [(32, 28), (26, 44), (8, 41)], 5, 3, 'e', [([(33, 32), (27, 48), (8, 44), (24, 44)], 'E')])
        art(p, 0, 35, TURN(BONEHAND), joins='e')
    # wolf, over the shoulders
    piece(p, [(23, 28), (26, 22), (32, 24), (35, 20), (38, 24), (44, 22), (44, 27), (49, 30), (44, 32), (45, 37), (39, 34), (36, 38), (33, 33), (27, 34)], 'f', [
        ([(44, 27), (49, 30), (44, 32), (45, 37), (39, 34), (36, 38), (33, 33), (27, 34), (36, 30)], 'd'), ([(35, 20), (38, 24), (36, 26)], 'c'), ([(41, 28), (39, 31)], 'k'), ([(29, 26), (30, 29)], 'd')], smooth=False)
    face = [r.replace('i', 'r') for r in SKULL] if f >= 2 else SKULL
    art(p, hx, hy, face); art(p, hx - 6, hy - 11, HELM)
    if f < 2:
        # the shield his beard's frozen to
        piece(p, [(-9, 42), (-6, 33), (1, 29), (9, 30), (15, 36), (16, 44), (11, 52), (3, 55), (-5, 51)], 't', [
            ([(14, 34), (18, 45), (11, 54), (2, 57), (-6, 52), (4, 51), (12, 44)], 'T'), ([(-3, 32), (-3, 52)], 'k'), ([(3, 29), (3, 55)], 'k'), ([(9, 30), (9, 53)], 'k'),
            ([(-8, 44), (3, 41), (3, 45), (-6, 49)], 'r'), ([(3, 41), (12, 33), (15, 36), (4, 45)], 'r')])
        art(p, 0, 38, ['..kkkk..', '.kwmmmk.', 'kwmmmmMk', 'kmmmmMMk', '.kMMMMk.', '..kkkk..']); art(p, -7, 37, ['m', 'M']); art(p, 12, 46, ['m', 'M']); art(p, 5, 50, ['m'])
        piece(p, [(5, 30), (11, 30), (12, 35), (9, 39), (8, 35), (5, 40), (3, 34)], 'o', [([(9, 31), (12, 35), (9, 39), (8, 35)], 'O')], smooth=False)
        # and the rest of him: you can see it through the ice
        q = Board(p.w, p.h)
        edge = [(25, 62), (27, 53), (31, 49), (34, 40), (38, 44), (43, 35), (49, 41), (56, 37), (63, 47), (66, 52), (67, 63)]
        q.poly(edge, 'i')
        inside = q.im.load()
        back = p.im.load()
        for y in range(p.h):
            for x in range(p.w):
                if inside[x, y][3] and back[x, y][3]:
                    q.im.putpixel((x, y), c(PAL['k'] if back[x, y] == c(K) else PAL['I']))
        q.outline(K)
        p.im.alpha_composite(q.im)
        for a, b in (((43, 36), (46, 45)), ((46, 45), (42, 52)), ((56, 38), (58, 45)), ((34, 42), (33, 48))):
            p.line([a, b], 'w')
        art(p, 60, 48, ['w.', 'ww', '.w']); art(p, 29, 55, ['.w', 'ww', 'w.']); p.dot(52 + u, 43, 'w'); p.dot(38, 57 - u, 'w')
        # an icicle on his nose
        art(p, hx + 6, hy + 8, ['kiik', 'kwik', '.kik', '.kk.'])
    else:
        for x, y in ((46, 42 - u), (55, 36 + u), (62, 45), (-8, 50 + u), (25, 60 - u)):
            art(p, x, y, ['..kk.', '.kwik', 'kwiIk', 'kiIk.', '.kk..'])
    return p


# ------------------------------------------------------------------ Lumpkin: he was a bucket, and it shows. Packed up again by five
# people who weren't sure how he went
def lumpkin(f):
    p, u = Board(), f % 2
    piece(p, [(-2, 45), (6, 42), (32, 42), (41, 45), (30, 48), (8, 48)], 'i', [([(4, 46), (18, 49), (36, 48), (40, 45)], 'I'), ([(5, 44), (11, 44)], 'w')])
    # the long arm's behind him, waving
    sleeve(p, [(29, 32), (41, 27), (43, 9 + u)], 3, 2, 't', [([(30, 34), (43, 29), (45, 12), (41, 26)], 'T')]); art(p, 38, 0 + u, TURN(TWIGS)[:9], joins='t'); art(p, 43, 18 + u, ['.kk', 'ttk', 'kk.'])
    # turned out of the bucket like a sandcastle: its rings, its rim, and a dent where it had one
    piece(p, [(9, 27), (30, 25), (35, 44), (31, 46), (6, 47), (4, 45)], 'w', [
        ([(26, 24), (31, 24), (37, 47), (24, 48), (29, 42)], 's'), ([(5, 42), (35, 39), (35, 41), (5, 44)], 's'), ([(8, 31), (30, 29)], 's'), ([(9, 26), (30, 24), (31, 27), (20, 30)], 's'),
        ([(31, 40), (36, 47), (30, 47)], 'b')], smooth=False)
    # who did the packing: a mitten, a flipper's foot
    art(p, 10, 33, ['.bb.b', 'bbbbb', 'bbbb.', '.bb..']); art(p, 22, 34, ['b.b.b', '.bbb.', '..b..'])
    art(p, 16, 38, ['kk', 'kb']); art(p, 27, 31, ['kk', 'kb'])
    # and a short one, on a slant
    sleeve(p, [(9, 32), (3, 34), (0, 30 + u)], 3, 2, 't', [([(9, 34), (3, 37), (0, 33)], 'T')]); art(p, -7, 25 + u, TWIGS[2:], joins='t')
    y = u
    piece(p, [(7, 19 + y), (9, 12 + y), (15, 8 + y), (24, 8 + y), (31, 12 + y), (33, 19 + y), (29, 26 + y), (21, 29 + y), (12, 27 + y)], 'w', [
        ([(30, 11 + y), (35, 19 + y), (29, 28 + y), (18, 30 + y), (13, 26 + y), (23, 25 + y), (29, 19 + y)], 's'), ([(29, 24 + y), (22, 30 + y), (31, 28 + y)], 'b'), ([(8, 11 + y), (32, 8 + y), (31, 12 + y), (10, 14 + y)], 's')])
    # one eye's coal, the other's a button; they'd lost a coal
    art(p, 11, 14 + y, ['.kkk.', 'kwkkk', 'kwkkk', 'kkkkk', '.kkk.']); art(p, 23, 13 + y, ['.kkk.', 'kbwbk', 'kwbbk', '.kkk.'])
    art(p, 13, 21 + y, ['k............k', 'kkkkkkkkkkkkkk', '.kwwkppppwwkk.', '..kkppppppkk..', '....kkkkkk....'])
    # nose: in the cheek, pointing up. Nobody liked to say
    art(p, 0, 13 + y, ['kk.......', 'kokk.....', '.koookk..', '.kkooOokk', '...kkoook', '.....kkk.'])
    # her best hat, at the angle he had it
    piece(p, [(12, 5 + y), (6, -8 + y), (21, -14 + y), (27, 0 + y)], 'n', [([(18, -13 + y), (22, -14 + y), (28, 0 + y), (23, 2 + y)], 'k'), ([(8, -6 + y), (12, 3 + y)], 'N'), ([(10, 1 + y), (25, -5 + y), (27, 0 + y), (12, 5 + y)], 'p')], smooth=False)
    piece(p, [(2, 9 + y), (4, 6 + y), (32, -4 + y), (36, -3 + y), (34, 1 + y), (6, 11 + y)], 'n', [([(4, 6 + y), (32, -4 + y)], 'N')], smooth=False)
    art(p, 17, -3 + y, ['.w.', 'wpw', '.w.'])
    return p


# ------------------------------------------------------------------ Miss Keepsake, side-saddle on the ice machine, with him in her
# lap. It does the walking, on its knuckles, and most of the sulking
LADY = ['............kkkk......',
        '...kkkkkkkkkwwwwkk....',
        '..kiiiiikkiiwwwwwsk...',
        '.kiiiiiiiiiikwwwwwsk..',
        '.kkkkkiikkkkkwwwwwsk..',
        'kikkkkiiikkkkiwwwwsk..',
        'kiiwkkiiiwkkiiwkkwsk..',
        'kiiwkkiiiwkkiikiikssk.',
        'kiiiiiiiiiiiiikiIkssk.',
        '.kiiIiiiiippiIkkkssk..',
        '.kiiIIiiiiiiIIwkwssk..',
        '..kippppiiiIIkkiksk...',
        '...kiPPiiiIIk.kik.....',
        '....kiiiIIIkk..k......',
        '.....kkkkkk...........']
LADY2 = ['............kkkk......',
         '...kkkkkkkkkwwwwkk....',
         '..kiiiiikkiiwwwwwsk...',
         '.kkkiiiiiikkkwwwwwsk..',
         '.kikkkiikkkikwwwwwsk..',
         'kiiikkkkkkiiiiwwwwsk..',
         'kikpkkikkpkkiiwkkwsk..',
         'kikpkkikkpkkiikiikssk.',
         'kiikkiiiikkiiikiIkssk.',
         '.kiiIiiiiiiiiIkkkssk..',
         '.kkkkkkkkkkkIIwkwssk..',
         '.kwkwkwkwkwkIkkiksk...',
         '..kkkkkkkkkIk.kik.....',
         '...kiiiIIIkk...k......',
         '....kkkkkk............']
SWIRL = ['................kkk...',
         '..............kkwwk...',
         '............kwwwsk.....',
         '...........kwwwwskk....',
         '..........kwwwssskwk...',
         '.........kkkkkkwwwsk...',
         '........kwwwwwwwwssk...',
         '.......kwwwwwwsssskkk..',
         '.......kwwssskkkkkwwsk.',
         '......kkkkkkwwwwwwwssk.',
         '.....kwwwwwwwwwwwsssk..',
         '....kwwwwwwwwsssskkkk..',
         '....kwwwssskkkkkkwwwsk.',
         '...kkkkkkwwwwwwwwwwwssk',
         '..kwwwwwwwwwwwwwwssssk.',
         '.kwwwwwwwwwwwsssssskk..',
         '.kwwkwwwkwwwkssskkk....',
         'kwwskwwskwwskkkk.......',
         '.kkk.kkk.kkk...........']
BUCKET = ['....kkkk............',
          '...kooook...........',
          '...kkoOooookk.......',
          '.kkkkkkoooOookkkkk..',
          'kwmmmmmkkkooooommMMk',
          'kkkkkkkkkkkkkkkkkkkk',
          '.kmwmmmmmmmmmmmMMMk.',
          '.kmwmmmmmmmmmmmMMMk.',
          '.kmwmkkwwwwwwkkmMMk.',
          '.kmmmmkwkkwkwkmmMMk.',
          '..kmwmkwwwwwwkmMMk..',
          '..kmwmkkkkkkkkmMMk..',
          '..kmmmmmmmmmmmMMMk..',
          '..kmwmmmmmmmmmMMMk..',
          '...kMMMMMMMMMMMMk...',
          '...kkkkkkkkkkkkkk...']
GLOVE = ['...kkkk...', '.kkwwwwkk.', 'kwwkwwwwsk', 'kwkwwwwwsk', 'kwwkwwwssk', '.kwwkwwsk.', '..kkkkkk..']
FIST = ['....kkkk.kkkk.......',
        '..kkwiikkwiiikkkk...',
        '.kwiiiikwiiikwiiIk..',
        'kwiiiIkwiiiIkiiiIIk.',
        'kiiiIIkiiiIIkiiIIkkk',
        'kiiiIkkiiiIkkiiIkwiIk',
        'kiiIIkwiiIIkwiIIkiiIk',
        '.kIIkkiIIIkkIIIkiiIIk',
        '..kkkkkkkkkkkkkIIIIk.',
        '...kwiiiiiiiiiIIIIk..',
        '....kiiiiiiiIIIIkk...',
        '.....kkkkkkkkkkk.....']


def hinge(p, x, y):
    """What its arms are bolted on with."""
    art(p, x, y, ['..kkkkkk..', '.kwmmmmMk.', 'kwmkkkmmMk', 'kmkwmMkmMk', 'kmkmMMkMMk', 'kmkMMMkMMk', 'kmmkkkMMMk', '.kMMMMMMk.', '..kkkkkk..'])


def keepsake(f):
    p, u = Board(), f % 2
    q = f >= 2
    lid = 0

    def ice(pts, on):
        piece(p, pts, 'i', on, smooth=False)
    # far arm
    ice([(76, 62), (84, 63), (91, 71), (92, 82), (89, 92), (81, 92), (82, 82), (75, 74)], [([(85, 64), (92, 72), (92, 92), (87, 92), (88, 78)], 'I'), ([(78, 64), (83, 66), (80, 69)], 'w'), ([(82, 80), (87, 79)], 'I'), ([(84, 72), (87, 70)], 'w')])
    art(p, 77, 89, FIST, True, joins='i')
    # the machine
    piece(p, [(10, 56), (80, 51), (83, 97), (13, 100)], 'm', [
        ([(73, 50), (82, 50), (85, 99), (75, 99)], 'M'), ([(8, 54), (82, 49), (82, 56), (10, 61)], 'M'), ([(12, 93), (84, 90), (84, 99), (12, 101)], 'M'), ([(13, 62), (15, 92)], 'w')], smooth=False)
    art(p, 19, 98, ['kkkkkkkkkk', '.kMMMMMMk.', '.kkkkkkkk.']); art(p, 66, 96, ['kkkkkkkkkk', '.kMMMMMMk.', '.kkkkkkkk.'])
    if q:
        # thrown open. There's something awake in there
        piece(p, [(11, 53), (79, 47), (81, 77), (14, 82)], 'k', smooth=False)
        art(p, 22, 60 + u, ['pp..........', 'pppp........', 'ppppppp.....', '.pPwwppppp..', '..pPwwppPPpp', '....pPPPpppp', '.......ppp..'])
        art(p, 50, 57 + u, ['...........pp', '.........pppp', '......ppppppp', '...pppppwwPp.', '.ppPPppwwPp..', '.ppppPPPp....', '...ppp.......'])
        for i, (x, y) in enumerate([(14, 75), (22, 72), (31, 75), (39, 71), (47, 74), (56, 70), (64, 73), (71, 69)]):
            art(p, x, y + 1 - u * (i % 2), ['kkkkkkkk', 'kwwiiiIk', 'kwiiiiIk', 'kiiiiIIk', 'kiiiIIIk', 'kIIIIIIk', 'kkkkkkkk'])
        piece(p, [(14, 83), (81, 78), (82, 84), (14, 89)], 'm', [([(14, 88), (82, 82), (82, 85), (14, 90)], 'M'), ([(15, 84), (79, 79)], 'w')], smooth=False)
    else:
        # half-shut eyes, and a hatch for a mouth, with the ice it's made
        for x, y in ((21, 63), (45, 61)):
            art(p, x, y, ['.kkkkkkkkkkkk.', 'kMMMMMMMMMMMMk', 'kMMMMMMMMMMMMk', 'kkkkkkkkkkkkkk', 'kwwkkkwwwwwwsk', 'kwwkkkwwwwwssk', '.kwkkkwwwwssk.', '..kkkkkkkkkk..'])
        piece(p, [(17, 77), (56, 74), (57, 89), (18, 92)], 'k', smooth=False)
        for i, (x, y) in enumerate([(19, 82), (28, 79), (36, 82), (46, 78)]):
            art(p, x, y + (u if i == 1 else 0), ['kkkkkkkkk', 'kwwiiiiIk', 'kwiiiiiIk', 'kiiiiiIIk', 'kiiiiIIIk', 'kIIIIIIIk', 'kkkkkkkkk'])
        p.line([(16, 76), (56, 73)], 'w')
    # vents, a gauge that's never been above zero, and what it says on the front
    art(p, 62, 83, ['kkkkkkkkkkk', 'mmmmmmmmmmm', 'kkkkkkkkkkk', 'mmmmmmmmmmm', 'kkkkkkkkk..']) if not q else art(p, 60, 89, ['kkkkkkkkkkkkk', 'mmmmmmmmmmmmm', 'kkkkkkkkkk...'])
    if not q:
        art(p, 63, 65, ['..kkkkkk..', '.kwwwwwsk.', 'kwkwwwwwsk', 'kwwkwwrwsk', 'kwwwkkwwsk', 'kwwwkkwwsk', 'kwwwwwwssk', '.kwwwssk..'[:9], '..kkkkkk..'])
        art(p, 18, 93, ['rrrrr', 'rwwwr', 'rrrrr'])
    for x, y in ((14, 63), (77, 60), (78, 92), (15, 94)):
        art(p, x, y, ['wM', 'Mk'])
    # the lid, and the snow nobody's allowed to sweep off it
    y0 = lid
    piece(p, [(3, 49 + y0), (84, 42 + y0), (89, 45 + y0), (89, 53 + y0), (6, 60 + y0)], 'm', [([(4, 55 + y0), (90, 48 + y0), (90, 54 + y0), (4, 61 + y0)], 'M'), ([(6, 51 + y0), (80, 45 + y0)], 'w')], smooth=False)
    piece(p, [(5, 48 + y0), (12, 45 + y0), (20, 46 + y0), (24, 43 + y0), (24, 49 + y0), (18, 50 + y0), (16, 54 + y0), (13, 51 + y0), (5, 52 + y0)], 'w', [([(12, 50 + y0), (24, 47 + y0), (24, 52 + y0), (14, 55 + y0)], 's')])
    piece(p, [(66, 42 + y0), (73, 38 + y0), (82, 39 + y0), (89, 44 + y0), (89, 48 + y0), (84, 47 + y0), (81, 52 + y0), (77, 47 + y0), (67, 47 + y0)], 'w', [([(70, 46 + y0), (90, 45 + y0), (88, 50 + y0), (80, 53 + y0)], 's')])
    for x, y, n in ((8, 60, 5), (38, 58, 5), (42, 58, 3), (61, 56, 6), (74, 55, 11), (80, 54, 5)):
        for k in range(n):
            w = 5 if k < n * .3 else 3 if k < n * .7 else 1
            p.rect(x + 2 - w // 2 - 1, y + y0 + k, w + 2, 1, 'k'); p.rect(x + 2 - w // 2, y + y0 + k, w, 1, 'i'); p.rect(x + 2 - w // 2, y + y0 + k, 1, 1, 'w')
    # her: skirt over the edge of the lid, ankles crossed
    y = lid + u
    boot = ['.....kkkkkk', '.....kwswsk', '.....kppPPk', '...kkkppPPk', '.kkpppppPPk', 'kpwpppPPPkk', 'kkkkkkkkkPk', '........kkk']
    sleeve(p, [(42, 40 + y), (29, 41 + y), (20, 46 + y)], 6, 4, 'I', [([(42, 38 + y), (29, 39 + y), (20, 44 + y), (29, 41 + y)], 'i')]); art(p, 9, 44 + y, boot)
    sleeve(p, [(46, 42 + y), (34, 45 + y), (28, 51 + y)], 6, 4, 'I', [([(46, 40 + y), (34, 43 + y), (27, 48 + y), (34, 45 + y)], 'i')]); art(p, 18, 49 + y, boot)
    piece(p, [(38, 36 + y), (50, 30 + y), (62, 33 + y), (68, 40 + y), (71, 49 + y), (64, 47 + y), (60, 52 + y), (55, 47 + y), (50, 52 + y), (46, 47 + y), (39, 50 + y), (33, 45 + y)], 'p', [
        ([(62, 33 + y), (68, 40 + y), (72, 50 + y), (64, 47 + y), (60, 53 + y), (57, 46 + y), (62, 42 + y)], 'P'), ([(50, 52 + y), (46, 47 + y), (50, 38 + y), (52, 46 + y)], 'P'), ([(39, 50 + y), (36, 45 + y), (42, 40 + y)], 'P'),
        ([(34, 44 + y), (40, 48 + y)], 'w'), ([(40, 48 + y), (46, 45 + y)], 'w'), ([(46, 45 + y), (50, 50 + y)], 'w'), ([(50, 50 + y), (55, 45 + y)], 'w'), ([(55, 45 + y), (60, 50 + y)], 'w'), ([(60, 50 + y), (64, 45 + y)], 'w'), ([(64, 45 + y), (71, 47 + y)], 'w')], smooth=False)
    hx, hy = (30, 0 + y) if not q else (26, 0 + y)
    # coat: buttoned to the chin
    piece(p, [(44, 16 + y), (54, 14 + y), (60, 20 + y), (59, 31 + y), (62, 37 + y), (46, 38 + y), (45, 28 + y)], 'p', [([(56, 14 + y), (61, 20 + y), (60, 31 + y), (63, 38 + y), (54, 38 + y), (55, 26 + y)], 'P'), ([(48, 20 + y), (49, 38 + y)], 'P'), ([(44, 31 + y), (61, 29 + y)], 'k'), ([(44, 32 + y), (61, 30 + y)], 'k')])
    for i in (22, 26, 35):
        p.rect(46, i + y, 1, 2, 'w')
    if q:
        art(p, 58, 16 + y, BUCKET)
        sleeve(p, [(56, 18 + y), (66, 17 + y), (74, 26 + y)], 7, 5, 'p', [([(58, 21 + y), (67, 20 + y), (75, 29 + y), (66, 23 + y)], 'P'), ([(66, 14 + y), (64, 20 + y)], 'P')]); art(p, 69, 24 + y, ['.kkkkk.', 'kwswswk', '.kkkkk.']); art(p, 68, 27 + y, GLOVE)
        # the tongs. For people
        for s in (((13, 14), (1, 15), (-6, 8)), ((13, 13), (7, 2), (-4, 1))):
            sleeve(p, [(a, b + y) for a, b in s], 2, 2, 'm')
        art(p, -11, 1 + y, ['kkkkkkkk', 'kwwiiiIk', 'kwiiiiIk', 'kiiiiIIk', 'kiiiIIIk', 'kIIIIIIk', 'kkkkkkkk'])
        sleeve(p, [(48, 18 + y), (34, 23 + y), (19, 15 + y)], 7, 5, 'p', [([(48, 22 + y), (34, 28 + y), (18, 18 + y), (33, 23 + y)], 'P'), ([(34, 20 + y), (36, 25 + y)], 'P')]); art(p, 16, 11 + y, ['.kkk', 'kwsk', 'kswk', 'kwsk', 'kswk', '.kkk']); art(p, 8, 10 + y, GLOVE)
    else:
        art(p, 22, 23 + y, BUCKET)
        sleeve(p, [(56, 19 + y), (60, 30 + y), (47, 35 + y)], 7, 5, 'p', [([(60, 24 + y), (62, 34 + y), (47, 39 + y), (57, 31 + y)], 'P'), ([(58, 28 + y), (62, 28 + y)], 'P')]); art(p, 43, 31 + y, ['kkkk', 'kwsk', 'kswk', 'kwsk', 'kswk', 'kkkk']); art(p, 35, 31 + y, GLOVE)
    # collar, face, and hair like something you'd get in a cone
    piece(p, [(hx + 9, 17 + y), (hx + 14, 12 + y), (hx + 27, 11 + y), (hx + 33, 17 + y), (hx + 28, 21 + y), (hx + 21, 19 + y), (hx + 17, 22 + y)], 'w', [([(hx + 17, 23 + y), (hx + 21, 18 + y), (hx + 28, 22 + y), (hx + 34, 17 + y), (hx + 26, 15 + y), (hx + 14, 17 + y)], 's')])
    art(p, hx, hy + 0, LADY2 if q else LADY); art(p, hx - 1, hy - 16, SWIRL)
    # its near arm
    if q:
        def low(pts):
            return [(a, b + 5) for a, b in pts]
        ice(low([(16, 63), (7, 64), (-4, 61), (-9, 52), (-8, 43), (1, 43), (2, 50), (8, 53), (17, 53)]), [(low(z), t) for z, t in (
            ([(17, 62), (7, 66), (-5, 62), (-10, 51), (-4, 53), (3, 58)], 'I'), ([(-7, 44), (-4, 44), (-5, 50)], 'w'), ([(7, 53), (5, 58)], 'I'))])
        art(p, -14, 38 + u, FIST[::-1], joins='i')
        hinge(p, 10, 59)
    else:
        ice([(14, 62), (5, 62), (-4, 70), (-7, 80), (-6, 91), (3, 91), (3, 82), (8, 75), (16, 74)], [([(3, 91), (3, 82), (8, 75), (16, 74), (15, 70), (6, 71), (-1, 80), (-1, 91)], 'I'), ([(4, 63), (0, 67), (6, 66)], 'w'), ([(-5, 76), (-5, 81), (-3, 77)], 'w'), ([(-6, 84), (-2, 83)], 'I'), ([(1, 68), (4, 72)], 'I')])
        art(p, -14, 88, FIST, joins='i')
        hinge(p, 10, 62)
    return p


# Nobody gets more colours than they need: these stand in for others
SAME = dict(Tagsby=dict(t='O', T='R'), Flinka=dict(t='d', T='k', P='R', s='c'), Drifton=dict(I='b', O='t', c='w', f='o'),
    Halfdan=dict(c='e', f='t', d='T', O='t', M='I'), Lumpkin=dict(N='b', I='b', O='t'), Keepsake=dict(r='p', O='P'))

ALL = {'Keepsake': keepsake, 'Tagsby': tagsby, 'Flinka': flinka, 'Drifton': drifton, 'Halfdan': halfdan, 'Lumpkin': lumpkin}


def frames(fn):
    """Calm, calm, riled, riled, without the empty edge they share."""
    four = [fn(f) for f in range(4)]
    for q in four:
        swap = {c(PAL[a]): c(PAL[b]) for a, b in SAME[fn.__name__.capitalize()].items()}
        px = q.im.load()
        for y in range(q.h):
            for x in range(q.w):
                px[x, y] = swap.get(px[x, y], px[x, y])
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for q in four:
        q.im = q.im.crop(box)
        q.w, q.h = q.im.size
    return four


def show(path, names=None, zoom=5, wide=2000):
    """Calm and riled, side by side."""
    x = y = tall = 0
    put = []
    for n in names or ALL:
        four = frames(ALL[n])
        print(n, four[0].im.size, [len(colours(q.im)) for q in four[::2]])
        for q in four[::2]:
            if x + q.w * zoom > wide:
                x, y, tall = 0, y + tall + 20, 0
            put.append((q.im.resize((q.w * zoom, q.h * zoom), 0), x, y)); x += q.w * zoom + 20; tall = max(tall, q.h * zoom)
    o = Image.new('RGBA', (wide + 20, y + tall + 20), (60, 50, 90, 255))
    for im, a, b in put:
        o.alpha_composite(im, (a + 10, b + 10))
    o.save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        show(sys.argv[1], sys.argv[2:])
    else:
        os.makedirs(OUT, exist_ok=True)
        for name, fn in ALL.items():
            sheet(frames(fn), os.path.join(OUT, name + '.png'), 14, times=2)
