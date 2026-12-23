"""
Who a room's object turns into, for the enemies the game makes by itself (DarkWorld/Chapters/Costume.cs): six somebodies by what
the thing does (it's heavy, it's long, it floats, it's a hat, it's a house, it takes three), and two for a creature that brings
its own head. In the player's own pixels, written as text, a letter a pixel, to DarkWorld/Foes/Bodies.txt, so that the game can
dye the coat and put any object in, a modded one too.

Where a head would be there's the darkest shade of their own coat, and only eyes in it: never a mouth, never black. Angry is the
same feet and the same body with other eyes, and the object somewhere else.

  python3 tools/art/costume_bodies.py [preview.png]
"""
import os, sys
from small import *

# Colours standing in for the coat's, the scarf's and so on: the letters the game knows them by
LETTERS = {'#020202': 'M', '#030303': 'D', '#040404': 'A', '#050505': 'a', '#ffffff': 'W', '#b9b4e0': 'S', K: 'K', '#080808': 'E', '#090909': 'H'}
CM, CD, CA, CS, CW, CB, CE, CH = '#020202', '#030303', '#040404', '#050505', '#ffffff', '#b9b4e0', '#080808', '#090909'
COAT, SCARF, PALE = (CM, CD), (CA, CS), (CW, CB)
SIZE = 40, 44


def eyes(p, x, y, riled, apart=4):
    """Two lights in the dark."""
    if riled:
        p.dots(CE, (x, y), (x + 1, y + 1), (x + apart + 1, y), (x + apart, y + 1))
    else:
        p.box(x, y, 1, 2, CE); p.box(x + apart, y, 1, 2, CE)


def shoes(p, *at):
    for x, y in at:
        p.shape([(x - 3, y), (x, y - 1), (x + 2, y - 1), (x + 2, y), (x - 3, y)], CS)


def porter(f):
    """It's heavy. He has it on his back, and one hand up so it stays there; or it's coming over the top, at you."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    p.limb([(18, 32), (17, 38)], 4, 3, COAT); p.limb([(27, 32), (28, 38)], 4, 3, (CD, CD)); shoes(p, (16, 41), (28, 41))
    p.shape([(12, 25 + u), (18, 21 + u), (28, 21 + u), (32, 25 + u), (31, 32), (26, 35), (16, 34)], CM); p.fill([(24, 28), (32, 25 + u), (31, 32), (26, 35), (18, 35), (22, 32)], CD)
    p.shape([(6, 28 + u), (8, 23 + u), (13, 22 + u), (17, 25 + u), (16, 31 + u), (11, 33 + u), (7, 31 + u)], CH); eyes(p, 8, 27 + u, riled)
    p.shape([(12, 32 + u), (18, 29 + u), (20, 31 + u), (14, 35 + u)], CA)
    if riled:
        p.limb([(20, 25 + u), (17, 22 + u), (12, 20 + u)], 4, 3, COAT); p.oval(8, 18 + u, 4, 4, CW)
        return back, p, (17, 21 + u)
    p.limb([(28, 26 + u), (34, 25 + u), (34, 20 + u)], 4, 3, COAT); p.oval(32, 16 + u, 4, 4, CW)
    return back, p, (23, 21 + u)


def crew(f):
    """It takes three, and they don't agree about where it's going."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    for i, (x, tall) in enumerate(((26, 13), (5, 13), (16, 11))):
        y = 41 - tall + (1 if (i + u) % 3 == 0 else 0)
        p.shape([(x, 40), (x, y + 4), (x + 3, y), (x + 6, y), (x + 9, y + 4), (x + 9, 40), (x + 6, 39), (x + 3, 40)], (CM, CM, CA)[i]); p.fill([(x + 7, y + 2), (x + 9, y + 4), (x + 9, 40), (x + 7, 39)], (CD, CD, CS)[i])
        p.shape([(x + 1, y + 7), (x + 1, y + 4), (x + 3, y + 3), (x + 6, y + 4), (x + 6, y + 8), (x + 3, y + 9)], CH, line=None)
        eyes(p, x + 2, y + 5, riled, 3) if riled or i != 2 else p.dots(CE, (x + 2, y + 6), (x + 5, y + 6))
        if i < 2:
            hx = x + (1 if i == 0 else 6); p.shape([(hx, y + 1), (hx, y - 2), (hx + 2, y - 2), (hx + 2, y + 1)], (CM, CM)[i])
    return back, p, (20 - (2 if riled else 0), 28 + (u if riled else 0))


def bearer(f):
    """It's long. He stands it on its end and leans on it, like a guard at a gate."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u + 3
    p.limb([(24, 34), (23, 39)], 3, 2.6, PALE); p.limb([(29, 34), (30, 39)], 3, 2.6, (CB, CB)); shoes(p, (22, 41), (30, 41))
    p.shape([(20, 17 + y), (28, 16 + y), (32, 21 + y), (34, 34), (30, 36), (26, 34), (20, 36), (21, 28)], CM); p.fill([(28, 16 + y), (32, 21 + y), (34, 34), (30, 36), (26, 34), (28, 24)], CD)
    p.shape([(19, 13 + y), (19, 8 + y), (22, 5 + y), (28, 5 + y), (31, 9 + y), (30, 15 + y), (26, 17 + y), (21, 17 + y)], CH); eyes(p, 20, 10 + y, riled)
    # a tall soft hat, that has given up
    p.shape([(18, 7 + y), (20, 3 + y), (26, 1 + y), (33, 3 + y), (35, 8 + y), (32, 7 + y), (31, 9 + y)], CA); p.fill([(28, 2 + y), (33, 3 + y), (35, 8 + y), (32, 7 + y), (30, 8 + y)], CS)
    p.limb([(26, 21 + y), (22, 27 + y), (15, 26 + y)], 4, 3.2, COAT); p.oval(11, 24 + y, 5, 5, CA)
    return back, p, (10 - (1 if riled else 0), 38 - (u * 2 + 1 if riled else 0))


def warden(f):
    """It floats. So does whoever's under the hood; they've no hands, and the thing doesn't mind."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.shape([(18, 14 + y), (27, 11 + y), (31, 18 + y), (33, 28), (34, 37 + y), (31, 35), (28, 39 - y), (24, 35), (19, 38 + y), (17, 28)], CM); p.fill([(27, 12 + y), (31, 18 + y), (33, 28), (34, 37 + y), (31, 35), (28, 39 - y), (26, 34), (28, 24)], CD)
    p.shape([(15, 14 + y), (17, 7 + y), (23, 3 + y), (30, 3 + y), (33, 3 + y), (32, 9 + y), (30, 16 + y), (25, 19 + y), (18, 18 + y)], CM); p.fill([(28, 4 + y), (33, 3 + y), (32, 9 + y), (30, 16 + y), (25, 19 + y), (27, 11 + y)], CD)
    p.shape([(15, 14 + y), (17, 9 + y), (22, 8 + y), (25, 12 + y), (24, 17 + y), (18, 18 + y)], CH, line=None); eyes(p, 17, 12 + y, riled)
    p.dots(CA, (21, 20 + y), (22, 20 + y), (21, 21 + y), (22, 21 + y))
    p.shape([(23, 21 + y), (27, 24 + y), (20, 30 + y), (13, 31 + y), (12, 27 + y), (18, 25 + y)], CM); p.fill([(12, 28 + y), (13, 31 + y), (15, 30 + y), (14, 27 + y)], CH); p.path([(14, 31 + y), (20, 30 + y), (26, 25 + y)], CD)
    return back, p, ((8, 25 - 2 * u) if riled else (9, 26 - y))


def lodger(f):
    """It's somewhere to live. Somebody small has moved in under it, and takes it along."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    p.shape([(9, 40), (10, 34), (18, 31), (28, 31), (32, 35), (35, 40), (31, 41), (12, 41)], CM); p.fill([(12, 39), (32, 38), (35, 40), (31, 41), (10, 41)], CD); p.path([(16, 32), (27, 32)], CA)
    # a neck that comes out a long way
    x, y = (4 - u, 22) if riled else (4, 24 + u)
    p.limb([(16, 36), (11, 36), (x + 6, y + 9)], 5, 5, COAT); p.shape([(x + 2, y + 9), (x + 9, y + 8), (x + 10, y + 10), (x + 3, y + 11)], CA)
    p.shape([(x - 1, y + 6), (x, y + 2), (x + 3, y), (x + 8, y), (x + 10, y + 3), (x + 9, y + 8), (x + 5, y + 10), (x + 1, y + 9)], CH); eyes(p, x + 1, y + 4, riled)
    p.path([(x + 5, y), (x + 4, y - 4)], K); p.dots(CA, (x + 4, y - 5), (x + 3, y - 5), (x + 4, y - 6), (x + 3, y - 6))
    p.oval(6, 38, 5, 4, CM); p.oval(18, 39, 5, 3, CD)
    return back, p, (24, 33 - (u if riled else 0))


def dandy(f):
    """It's a hat. It is very much a hat, whatever anybody says."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.limb([(18, 33), (17, 39)], 2.8, 2.4, PALE); p.limb([(23, 33), (24, 39)], 2.8, 2.4, (CB, CB)); shoes(p, (16, 41), (24, 41))
    p.shape([(16, 24 + y), (23, 23 + y), (25, 28 + y), (31, 34 + y), (30, 38), (25, 34), (21, 35), (15, 34), (17, 29)], CM); p.fill([(22, 24 + y), (25, 28 + y), (31, 34 + y), (30, 38), (25, 34), (21, 35), (22, 30)], CD)
    p.shape([(12, 21 + y), (13, 17 + y), (17, 15 + y), (23, 15 + y), (26, 18 + y), (25, 23 + y), (20, 25 + y), (15, 24 + y)], CH); eyes(p, 14, 19 + y, riled)
    p.shape([(16, 26 + y), (13, 24 + y), (13, 27 + y), (16, 26 + y), (20, 24 + y), (20, 28 + y)], CA)
    if riled:
        p.limb([(18, 28 + y), (13, 31 + y), (8, 29 + y)], 3.4, 2.8, COAT); p.oval(4, 27 + y, 4, 4, CW)
    else:
        p.limb([(18, 28 + y), (10, 28 + y), (9, 21 + y)], 3.4, 2.8, COAT); p.oval(7, 16 + y, 4, 4, CW)
    return back, p, (19 - (2 if riled else 0), 17 + y)


def strider(f):
    """For a creature that has a head of its own: a long coat with the collar up, and a hand in its pocket."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.limb([(17, 34), (15, 39)], 3, 2.6, PALE); p.limb([(23, 34), (25, 39)], 3, 2.6, (CB, CB)); shoes(p, (14, 41), (25, 41))
    p.shape([(14, 21 + y), (23, 20 + y), (27, 26 + y), (30, 36), (26, 38), (22, 35), (14, 37), (15, 29)], CM); p.fill([(23, 20 + y), (27, 26 + y), (30, 36), (26, 38), (22, 35), (23, 28)], CD)
    p.shape([(13, 20 + y), (24, 19 + y), (26, 22 + y), (21, 24 + y), (14, 24 + y)], CA); p.shape([(23, 23 + y), (29, 24 + y), (31, 28 + y), (27, 27 + y)], CS)
    if riled:
        p.limb([(17, 26 + y), (13, 30 + y), (7, 28 + y)], 3.6, 3, COAT); p.oval(4, 26 + y, 4, 4, CA)
    else:
        p.limb([(18, 26 + y), (13, 30 + y), (18, 33 + y)], 3.6, 3, COAT)
    return back, p, (18 - (1 if riled else 0), 22 + y)


def drifter(f):
    """The same for one that never needed legs: a cape, shut in front with a big button."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.shape([(14, 20 + y), (24, 19 + y), (28, 26 + y), (32, 35 + y), (28, 34), (25, 38 - y), (21, 34), (17, 38 + y), (14, 34), (10, 35), (12, 27)], CM); p.fill([(23, 20 + y), (28, 26 + y), (32, 35 + y), (28, 34), (25, 38 - y), (22, 34), (24, 27)], CD); p.path([(17, 24 + y), (16, 34)], CD)
    p.shape([(13, 20 + y), (25, 19 + y), (26, 22 + y), (20, 24 + y), (13, 23 + y)], CA); p.oval(16, 25 + y, 4, 4, CA, line=None); p.dots(CS, (18, 27 + y), (19, 26 + y))
    if riled:
        p.shape([(13, 26 + y), (7, 26 + y), (5, 30 + y), (12, 31 + y)], CM); p.fill([(5, 27 + y), (7, 26 + y), (7, 30 + y), (5, 30 + y)], CH)
    return back, p, (19 - (1 if riled else 0), 22 + y)


ALL = dict(Porter=porter, Crew=crew, Bearer=bearer, Warden=warden, Lodger=lodger, Dandy=dandy, Strider=strider, Drifter=drifter)
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'Bodies.txt')


def text(p):
    return [''.join('.' if q[3] == 0 else LETTERS['#%02x%02x%02x' % q[:3]] for q in (p.p.im.getpixel((x, y)) for x in range(p.w))) for y in range(p.h)]


if __name__ == '__main__':
    drawn = {name: [draw(f) for f in range(4)] for name, draw in ALL.items()}
    with open(OUT, 'w', newline='\n') as o:
        for name, frames in drawn.items():
            for f, (back, front, (x, y)) in enumerate(frames):
                o.write(f'{name} {f} {x} {y}\n')
                for a, b in zip(text(back), text(front)):
                    o.write(f'{a} {b}\n')
