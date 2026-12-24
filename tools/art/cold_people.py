"""
Cold Storage's people in the player's own pixels (1.5 map pixels each): small, calm, two tones to a stuff. Angry is the same
person in the same spot: another face, one arm and one thing in it.
  python3 tools/art/cold_people.py            saves the sheets
  python3 tools/art/cold_people.py out.png    a page of them to look at
"""
import os, sys
from darkart import *
from cold_draw import Draw
from cold_lit import Lit

# Placed a pixel at a time, as shaded as the player next to him: four or five steps to a stuff, light from above and in front,
# and a dark line in the stuff's own colour. k line, a-e navy, y x W white, 1-5 red, 6-9 orange and brass, L l m leather
TONES = dict(k='#15122c', a='#232a60', b='#36428e', c='#5064c0', d='#7488dc', e='#8f9fe2', y='#8f9dd2', x='#c6d1f1', W='#e8eefb',
    **{'1': '#561433', '2': '#952343', '3': '#d43850', '4': '#e25264', '5': '#e25264', '6': '#8a3a2c', '7': '#d4672e', '8': '#ee9242', '9': '#f3b565'}, L='#56303a', l='#8a543e', m='#bb8258')

CAP = """
.............kk....
.......111111431...
......1345543332211
.....13454993332211
.....1344873332221.
....122333333221k..
...1122222222111k..
"""
TAGSBY = CAP + """.....kkkkkkxccbak..
..666986kkWxccbbak.
.6999886WWWxcccbak.
..67776WWWxycccbak.
.kWk..1344333221k..
.kWk..k1222221cbak.
.kxk..mWWWxydccbbk.
.k4k.klmlWWxydckdbk
.k3k.kWLlmlWxyckdbk
.k3kkkWWWLlmlxkdcbk
.k3kdkkWWxLlkdcckbk
.kkdcddkkkkkdccbkk.
.k3kbcccccccbk89kk.
.k2kkkabbbbakmllkk.
.kk..kWkkkakakkkk..
1421.kxWWxkbbbbak..
1321.988yxaaa9886..
.11..876kkkkk876...
"""
RILED = CAP + """.....kWWWkkxccbk...
..9888Wkkkxxcccbk..
...122WWkkxycccbk..
...877WWWWxyccbk...
......1344333221k..
......k1222221cbak.
......mWWWxydccbbk.
.....klmlWWxydckdbk
.....kWLlmlWxyckdbk
11...kWWWLlmlxkdcbk
141kkkkkkxLlkdcckbk
131W443kdddkdccbkk.
131kkkkkccccbk89kk.
11...kWkabbakmllkk.
.....kWWkkakakkkk..
.....kxWWxkbbbbak..
.....988yxaaa9886..
.....876kkkkk876...
"""


def grid(text):
    rows = text.strip('\n').split('\n')
    p = Draw(max(map(len, rows)), len(rows), 1)
    for y, r in enumerate(rows):
        for x, t in enumerate(r):
            if t != '.':
                p.box(x, y, 1, 1, TONES[t])
    return p


def tagsby(f):
    """The penguin at the gate, about as tall as a visitor. The cap was made for somebody bigger."""
    rows = (RILED if f >= 2 else TAGSBY).strip('\n').split('\n')
    if f == 1:      # breathing out: down a pixel from the shoulders up, the thermometer stays put
        rows = ['.' * 19] + rows[:12] + [rows[13][:4] + rows[12][4:]] + rows[14:]
        rows[12] = rows[13][:4] + rows[12][4:]
    if f == 3:      # shaking it
        arm = [r[:5] for r in rows[16:21]]
        for y, a in zip(range(16, 22), ['.....'] + arm):
            rows[y] = a + rows[y][5:]
    return grid('\n'.join(rows))


def flinka(f):
    """A flinx with an arm round herself, so it doesn't go round anybody else."""
    riled, u = f >= 2, f % 2
    p = Lit(26, 32); y = 1 + (0 if riled else u)
    p.part([(6, 28), (11, 28), (11, 30), (5, 30)], 'fur', less=.3); p.part([(14, 28), (19, 28), (20, 30), (13, 30)], 'fur', less=.4)
    # her tail, and one tuft of a body
    p.part([(18, 21), (22, 18), (24, 20), (24, 25), (20, 28), (17, 27)], 'fur', less=.35)
    p.part([(8, 14 + y), (16, 13 + y), (19, 17 + y), (20, 23), (19, 27), (15, 29), (8, 29), (5, 25), (5, 18 + y)], 'fur')
    p.part([(7, 17 + y), (11, 17 + y), (12, 22), (10, 28), (7, 27), (6, 23)], 'cream', line=False)
    # the far ear, the head, the near ear
    p.part([(8, 8 + y), (6, 4 + y), (7, 0 + y), (10, 2 + y), (12, 7 + y)], 'fur', less=.4)
    p.part([(6, 13 + y), (6, 9 + y), (9, 6 + y), (15, 6 + y), (18, 9 + y), (18, 14 + y), (15, 17 + y), (8, 17 + y)], 'fur')
    p.part([(13, 8 + y), (15, 3 + y), (19, 0 + y), (21, 2 + y), (20, 6 + y), (17, 10 + y)], 'fur', join=True); p.part([(16, 6 + y), (19, 2 + y), (19, 5 + y), (17, 8 + y)], 'cream', line=False, less=.3)
    p.part([(6, 11 + y), (12, 9 + y), (13, 13 + y), (11, 16 + y), (8, 16 + y), (6, 14 + y)], 'cream', line=False)
    p.part([(3, 11 + y), (5, 9 + y), (7, 10 + y), (7, 12 + y), (5, 13 + y)], 'pink')
    if riled:
        p.box(9, 11, 1, 2, 'dark', 0); p.box(12, 11, 1, 2, 'dark', 0); p.dots('dark', 0, (8, 10), (13, 10)); p.box(8, 15, 3, 2, 'dark', 0); p.dots('wool', 3, (9, 16))
        # the same arm, up
        p.arm([(16, 19), (13, 24), (7, 23 + u)], 5, 4, 'fur'); p.part([(1, 23 + u), (1, 20 + u), (3, 18 + u), (6, 19 + u), (7, 23 + u), (4, 25 + u)], 'wool')
    else:
        p.box(9, 10 + y, 1, 3, 'dark', 0); p.box(12, 10 + y, 1, 3, 'dark', 0); p.box(8, 15 + y, 2, 1, 'dark', 0)
        p.arm([(16, 19 + y), (15, 24), (9, 24)], 5, 4, 'fur'); p.part([(3, 24), (5, 21), (8, 22), (9, 25), (6, 27), (4, 26)], 'wool')
    return p


def drifton(f):
    """A snowman who keeps the sky off himself, under an umbrella that has given up being straight."""
    riled, u = f >= 2, f % 2
    p = Lit(29, 33); y = 1 + (0 if riled else u)
    p.part([(6, 31), (24, 31), (26, 32), (5, 32)], 'ice', line=False)
    if not riled:
        # behind him, so his nose is in front of the stick
        p.part([(1, 11), (2, 6), (7, 2), (14, 1), (20, 4), (23, 10), (19, 9), (15, 10), (11, 8), (7, 10), (4, 9)], 'wool'); p.path([(9, 2), (7, 5), (7, 8)], 'wool', 1); p.path([(15, 2), (16, 6), (15, 8)], 'wool', 1)
        p.path([(4, 10), (4, 26)], 'wood', 3); p.path([(5, 11), (5, 26)], 'wood', 1)
    p.part([(9, 27), (10, 22), (13, 20), (19, 20), (22, 23), (23, 28), (20, 31), (11, 31)], 'snow')
    p.part([(11, 14 + y), (11, 10 + y), (14, 7 + y), (18, 7 + y), (21, 10 + y), (21, 15 + y), (18, 18 + y), (14, 18 + y)], 'snow')
    p.dots('dark', 0, (13, 25), (13, 28))
    p.part([(11, 17 + y), (20, 16 + y), (21, 19 + y), (12, 20 + y)], 'wool'); p.part([(18, 19 + y), (21, 19 + y), (22, 25), (19, 25)], 'wool', less=.2); p.box(19, 23, 3, 1, 'snow', 2)
    if riled:
        p.box(13, 11, 1, 3, 'dark', 0); p.box(17, 11, 1, 3, 'dark', 0); p.dots('dark', 0, (12, 10), (18, 10)); p.part([(8, 14), (12, 13), (12, 15)], 'carrot')
        # shut, and held like a stick
        p.path([(3, 4 + u), (3, 31)], 'wood', 3); p.part([(3, 5 + u), (4, 11 + u), (5, 19 + u), (3, 20 + u), (1, 19 + u), (2, 11 + u)], 'wool'); p.box(1, 15 + u, 4, 1, 'snow', 2)
        p.path([(12, 23), (8, 25), (4, 24 + u)], 'wood', 2); p.path([(12, 24), (8, 26), (4, 25 + u)], 'wood', 0); p.dots('wood', 2, (2, 23 + u), (2, 25 + u))
        p.path([(22, 24), (25, 22), (25, 18)], 'wood', 2); p.path([(22, 25), (26, 22)], 'wood', 0); p.part([(23, 16), (24, 13), (27, 13), (28, 16), (26, 18), (24, 18)], 'snow')
    else:
        p.box(13, 11 + y, 1, 3, 'dark', 0); p.box(17, 11 + y, 1, 3, 'dark', 0); p.part([(11, 13 + y), (11, 15 + y), (7, 16 + y), (8, 14 + y)], 'carrot')
        p.path([(12, 23), (8, 25), (5, 22)], 'wood', 2); p.path([(12, 24), (8, 26), (6, 24)], 'wood', 0); p.dots('wood', 2, (3, 21), (6, 21), (3, 23))
        p.path([(22, 24), (25, 26), (25, 29)], 'wood', 2); p.dots('wood', 2, (24, 30), (26, 30))
    return p


def halfdan(f):
    """A viking who was in the middle of saying something. That was some time ago, and the ice hasn't let go of him."""
    riled, u = f >= 2, f % 2
    p = Lit(29, 34); y = 1 + (0 if riled else u)
    if not riled:
        p.path([(24, 7), (24, 24)], 'hide', 3); p.path([(25, 7), (25, 24)], 'hide', 0); p.part([(21, 7), (26, 6), (27, 11), (24, 10), (21, 11)], 'steel')
    # a fur collar over a mail shirt, down to where the ice starts
    p.part([(7, 18 + y), (11, 15 + y), (18, 15 + y), (22, 19 + y), (21, 27), (7, 27)], 'steel', less=.45)
    for i, j in ((16, 21), (18, 21), (17, 23), (19, 23), (16, 25), (18, 25)):
        p.dots('steel', 0, (i, j + (y - 1)))
    p.part([(6, 19 + y), (9, 15 + y), (19, 15 + y), (22, 19 + y), (20, 21 + y), (17, 20 + y), (14, 21 + y), (10, 20 + y)], 'hide')
    # skull; what's between the eyes is bone
    p.part([(7, 13 + y), (7, 8 + y), (17, 8 + y), (18, 12 + y), (16, 15 + y), (9, 15 + y)], 'bone')
    p.box(8, 10 + y, 3, 3, 'dark', 0); p.box(13, 10 + y, 3, 3, 'dark', 0); p.dots('wool' if riled else 'ice', 3, (9, 11 + y), (14, 11 + y))
    # beard, plaited, and the hole he was shouting through
    p.part([(7, 14 + y), (17, 14 + y), (17, 19 + y), (14, 24), (12, 27), (10, 24), (7, 19 + y)], 'beard'); p.box(9, 15 + y, 5, 4 if riled else 3, 'dark', 0); p.dots('bone', 3, (10, 15 + y), (12, 15 + y)); p.box(11, 23, 3, 1, 'steel', 3)
    p.path([(9, 20 + y), (11, 22 + y)], 'beard', 1); p.path([(15, 18 + y), (13, 21 + y)], 'beard', 1)
    # helmet and horns
    p.part([(7, 6 + y), (4, 5 + y), (2, 1 + y), (5, 3 + y), (8, 3 + y)], 'bone'); p.part([(17, 3 + y), (20, 3 + y), (22, 1 + y), (22, 4 + y), (18, 6 + y)], 'bone', less=.3)
    p.part([(6, 8 + y), (7, 5 + y), (11, 3 + y), (15, 4 + y), (18, 8 + y)], 'steel'); p.box(6, 7 + y, 13, 1, 'steel', 1); p.box(11, 4 + y, 1, 3, 'steel', 1)
    # the ice he's in
    p.part([(4, 32), (4, 28), (8, 24), (11, 27), (15, 28), (19, 24), (23, 27), (25, 32)], 'ice'); p.path([(18, 26), (16, 30)], 'ice', 1); p.path([(8, 27), (7, 30)], 'ice', 4)
    if riled:
        # the same arm's loose, and the axe came with it
        a = u; p.path([(11, 32), (12, 29), (10, 27)], 'ice', 0)
        p.path([(4, 13 + a), (4, 28 + a)], 'hide', 3); p.path([(5, 13 + a), (5, 28 + a)], 'hide', 0); p.part([(3, 14 + a), (5, 12 + a), (6, 19 + a), (3, 18 + a), (0, 20 + a), (0, 12 + a)], 'steel')
        p.arm([(19, 19), (15, 24), (8, 22 + a)], 5, 4, 'hide'); p.part([(3, 21 + a), (6, 20 + a), (7, 23 + a), (4, 24 + a)], 'bone')
    else:
        p.arm([(19, 19 + y), (22, 22), (24, 18)], 5, 4, 'hide'); p.part([(22, 15), (26, 15), (26, 18), (23, 18)], 'bone')
    return p


def lumpkin(f):
    """Himself again, more or less: still a bit bucket shaped."""
    riled, u = f >= 2, f % 2
    p = Lit(25, 31); y = 1 + u
    p.part([(3, 28), (20, 28), (22, 29), (2, 29)], 'ice', line=False)
    p.part([(6, 19), (16, 19), (18, 28), (4, 28)], 'snow'); p.path([(6, 22), (15, 22)], 'snow', 2); p.dots('dark', 0, (8, 24), (8, 26))
    p.part([(6, 15 + y), (6, 10 + y), (16, 10 + y), (17, 14 + y), (15, 17 + y), (8, 17 + y)], 'snow')
    p.part([(5, 17 + y), (16, 17 + y), (17, 19 + y), (6, 19 + y)], 'wool')
    p.part([(6, 1 + y), (15, 0 + y), (16, 7 + y), (7, 8 + y)], 'navy'); p.part([(6, 6 + y), (16, 5 + y), (16, 7 + y), (6, 8 + y)], 'wool', line=False); p.part([(3, 9 + y), (18, 7 + y), (19, 9 + y), (4, 10 + y)], 'navy')
    if riled:
        # somebody's said he can't: hat over his eyes, both arms out, and a snowball
        p.box(8, 12 + y, 1, 2, 'dark', 0); p.box(11, 12 + y, 1, 2, 'dark', 0); p.dots('dark', 0, (7, 11 + y), (12, 11 + y)); p.box(9, 16 + y, 3, 1, 'dark', 0)
        p.part([(2, 14 + y), (7, 13 + y), (7, 15 + y)], 'carrot')
        p.path([(17, 22), (20, 20), (21, 17)], 'wood', 2); p.path([(17, 23), (21, 20)], 'wood', 0); p.part([(18, 14 + u), (19, 11 + u), (22, 11 + u), (23, 14 + u), (21, 16 + u), (19, 16 + u)], 'snow')
        p.path([(6, 22), (3, 21), (1, 23)], 'wood', 2); p.dots('wood', 2, (0, 22), (1, 24))
    else:
        p.box(8, 12 + y, 1, 2, 'dark', 0); p.box(11, 12 + y, 1, 2, 'dark', 0); p.box(9, 15 + y, 3, 2, 'dark', 0); p.dots('wool', 3, (10, 16 + y))
        p.part([(2, 14 + y), (7, 13 + y), (7, 15 + y)], 'carrot')
        p.path([(6, 22), (3, 24)], 'wood', 2); p.dots('wood', 2, (2, 23), (2, 25)); p.path([(17, 22), (20, 19), (20, 15 - u)], 'wood', 2); p.path([(17, 23), (21, 19)], 'wood', 0); p.dots('wood', 2, (19, 14 - u), (21, 15 - u))
    return p


def keepsake(f):
    """Miss Keepsake, on top of the ice machine that she also is. She's never raised her voice. It has."""
    riled, u = f >= 2, f % 2
    p = Lit(44, 53); y = 1 + (0 if riled else u)
    # the machine: a far arm, a box, a face
    p.arm([(36, 39), (40, 42), (39, 48)], 5, 4, 'ice', join=False, less=.3); p.part([(36, 48), (41, 48), (42, 51), (35, 51)], 'ice', less=.3)
    p.part([(8, 36), (36, 36), (37, 51), (8, 51)], 'iron'); p.path([(9, 50), (32, 50)], 'iron', 1)
    for j in (43, 45, 47):
        p.box(33, j, 3, 1, 'iron', 0)
    if riled:
        for a, b in ((11, 1), (25, -1)):
            p.box(a, 40, 6, 3, 'dark', 0); p.box(a + (3 if b > 0 else 1), 41, 2, 1, 'wool', 3); p.path([(a - (b < 0), 39 if b > 0 else 40), (a + 6 - (b < 0), 40 if b > 0 else 39)], 'iron', 0)
        p.box(10, 44, 21, 6, 'dark', 0)
        for x, d in ((11, 0), (16, 1), (21, 0), (26, 0)):
            p.box(x, 44, 4, 2 + d, 'ice', 3); p.box(x, 48 + u, 4, 2 - u, 'ice', 2)
    else:
        for x in (12, 25):
            p.box(x, 40, 6, 3, 'dark', 0); p.box(x + 1, 41, 4, 1, 'snow', 3); p.box(x + 1 + u, 41, 2, 1, 'dark', 0)
        p.box(11, 45, 20, 5, 'dark', 0)
        for x, d in ((13, 0), (18, 1), (23, 0)):
            p.box(x, 46 + d, 3, 3, 'ice', 3); p.box(x + 2, 46 + d, 1, 3, 'ice', 2)
    p.part([(6, 33), (36, 33), (39, 35), (38, 37), (6, 37)], 'iron')
    for x, h in ((9, 4), (21, 3), (35, 4)):
        p.part([(x, 37), (x + 2, 37), (x + 1, 37 + h)], 'ice', line=False)
    # her legs, one over the other, and the coat
    p.arm([(25, 31), (17, 32), (12, 33)], 4, 3, 'ice', join=False, less=.3); p.part([(6, 34), (9, 32), (12, 33), (12, 36), (7, 36)], 'pink', less=.3)
    p.arm([(24, 29), (16, 28), (11, 29)], 4, 3, 'ice', join=False); p.part([(5, 31), (8, 28), (11, 28), (11, 31), (6, 32)], 'pink'); p.box(11, 27, 1, 3, 'snow', 3)
    p.part([(21, 20 + y), (28, 20 + y), (31, 25), (33, 33), (29, 32), (26, 34), (22, 32), (19, 33), (20, 27)], 'pink', less=.3)
    p.path([(24, 22 + y), (23, 31)], 'pink', 0); p.dots('snow', 3, (22, 25), (22, 29)); p.path([(20, 32), (22, 31), (26, 33), (29, 31), (32, 32)], 'snow', 2)
    if riled:
        # tongs, with a block in them; the shoulder's where it was
        p.path([(13, 21 + u), (10, 17 + u), (11, 11 + u)], 'steel', 4); p.path([(15, 22 + u), (17, 17 + u), (17, 11 + u)], 'steel', 1); p.path([(15, 23 + u), (11, 17 + u), (12, 12 + u)], 'steel', 0); p.part([(12, 7 + u), (16, 7 + u), (16, 11 + u), (12, 11 + u)], 'ice')
        p.arm([(27, 25), (22, 27), (16, 24 + u)], 5, 4, 'dark', join=False); p.arm([(28, 23), (22, 25), (16, 22 + u)], 5, 4, 'pink', less=-.15); p.part([(11, 21 + u), (14, 20 + u), (15, 23 + u), (12, 24 + u)], 'snow')
    else:
        p.part([(12, 23), (20, 23), (19, 29), (13, 29)], 'steel'); p.box(13, 20, 3, 2, 'ice', 3); p.box(17, 19, 3, 3, 'ice', 2); p.part([(11, 22), (21, 22), (21, 23), (11, 23)], 'steel')
        p.arm([(28, 23 + y), (27, 28), (20, 27)], 5, 4, 'pink', less=-.15); p.part([(16, 26), (19, 25), (20, 28), (17, 29)], 'snow')
    # fur, face, and hair that starts at the hairline
    p.part([(18, 20 + y), (21, 18 + y), (28, 18 + y), (31, 20 + y), (29, 23 + y), (25, 22 + y), (21, 23 + y)], 'snow')
    p.part([(18, 15 + y), (18, 8 + y), (28, 8 + y), (28, 15 + y), (25, 18 + y), (21, 18 + y)], 'ice')
    if riled:
        p.box(18, 13, 2, 1, 'dark', 0); p.box(22, 13, 3, 1, 'dark', 0); p.dots('dark', 0, (25, 12), (17, 12)); p.dots('pink', 2, (19, 14), (23, 14)); p.box(19, 17, 4, 1, 'pink', 1)
    else:
        p.box(18, 12 + y, 2, 1, 'dark', 0); p.box(22, 12 + y, 3, 1, 'dark', 0); p.dots('pink', 2, (19, 13 + y), (23, 13 + y)); p.box(19, 16 + y, 2, 1, 'pink', 2)
    p.part([(18, 9 + y), (18, 6 + y), (21, 5 + y), (20, 3 + y), (24, 2 + y), (27, 0 + y), (26, 3 + y), (29, 5 + y), (31, 8 + y), (31, 14 + y), (29, 16 + y), (28, 11 + y), (25, 9 + y), (21, 9 + y)], 'snow')
    p.path([(20, 7 + y), (25, 7 + y), (28, 5 + y)], 'snow', 1); p.path([(22, 4 + y), (26, 4 + y)], 'snow', 1); p.path([(27, 9 + y), (30, 11 + y)], 'snow', 1)
    # its near arm: down like a chair's, or a fist on its own lid
    if riled:
        p.arm([(9, 41), (4, 45), (3, 42)], 5, 4, 'ice'); p.part([(1, 41), (1, 37 + u), (5, 37 + u), (6, 40), (5, 42)], 'ice'); p.dots('ice', 0, (2, 39 + u), (4, 39 + u))
    else:
        p.arm([(9, 41), (4, 44), (3, 49)], 5, 4, 'ice'); p.part([(1, 48), (5, 48), (7, 51), (1, 51)], 'ice'); p.dots('ice', 0, (3, 51), (5, 51))
    p.rim('#161a36')
    return p


ALL = {'Keepsake': keepsake, 'Tagsby': tagsby, 'Flinka': flinka, 'Drifton': drifton, 'Halfdan': halfdan, 'Lumpkin': lumpkin}


def frames(fn):
    four = [fn(f).p for f in range(4)]
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for q in four:
        q.im = q.im.crop(box); q.w, q.h = q.im.size
    return four


def page(path, zoom=8, bg=(122, 114, 171, 255)):
    rows, x, y, tall = [], 6, 6, 0
    for n, fn in ALL.items():
        four = frames(fn)
        a, b = four[0].im, four[2].im
        px = [q.load() for q in (a, b)]
        solid = sum(px[0][i, j][3] > 0 for i in range(a.width) for j in range(a.height))
        kept = sum(px[0][i, j][3] > 0 and px[1][i, j][3] > 0 for i in range(a.width) for j in range(a.height))
        bb = [q.im.getbbox() for q in four]
        print(n, 'map size', [((z[2] - z[0]) * 1.5, (z[3] - z[1]) * 1.5) for z in bb[::2]], 'colours', [len(colours(q.im)) for q in four[::2]], 'solid', round(solid * 2.25), 'stays', round(kept / solid, 2))
        for q in four:
            if x + a.width + 4 > 236:
                x, y, tall = 6, y + tall + 4, 0
            rows.append((q.im, x, y)); x += a.width + 3; tall = max(tall, a.height)
    o = Image.new('RGBA', (236, y + tall + 6), bg)
    for im, i, j in rows:
        o.alpha_composite(im, (i, j))
    o.resize((o.width * zoom, o.height * zoom), 0).save(path)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        page(sys.argv[1])
    else:
        out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Cold')
        for name, fn in ALL.items():
            sheet(frames(fn), os.path.join(out, name + '.png'), 24, times=3)
