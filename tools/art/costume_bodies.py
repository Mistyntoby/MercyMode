"""
Who a room's object turns into, for the enemies the game makes by itself (DarkWorld/Chapters/Costume.cs): six somebodies by what
the thing does (it's heavy, it's wide, it's long, it floats, it's a hat, it's a house), and four for a creature that brings
its own head. In the player's own pixels, written as text, a letter a pixel, to DarkWorld/Foes/Bodies.txt, so that the game can
dye the coat and put any object in, a modded one too.

Where a head would be there's the darkest shade of their own coat, and only eyes in it: never a mouth, never black, and the
same two eyes on the side he's going. Who he is comes from the shape of his head: a scarf, a hood, a hat over one eye, a collar. Angry is the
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


def eyes(p, x, y, riled, w=2, h=3, gap=1):
    """Two lights in the dark: a pair, close together, on the side of the head that goes first. Angry they lose the corner between them."""
    for k in (0, w + gap):
        p.box(x + k, y, w, h, CE)
    if riled:
        p.dots(CH, (x + w - 1, y), (x + w + gap, y))
        if h > 3:
            p.dots(CH, (x, y), (x + w - 1, y + 1), (x + w + gap, y + 1), (x + 2 * w + gap - 1, y))


def shoes(p, *at):
    for x, y in at:
        p.shape([(x - 3, y), (x, y - 1), (x + 2, y - 1), (x + 2, y), (x - 3, y)], CS)


def porter(f):
    """It's heavy, so he has moved in: it's a coat with walls. He looks out over the top, or ducks until there's only eyes."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = 5 if riled else u
    back.limb([(16, 34), (15, 39)], 4, 3.4, COAT); back.limb([(24, 34), (25, 39)], 4, 3.4, (CD, CD)); shoes(back, (14, 41), (26, 41))
    back.shape([(12, 22), (15, 18 + y), (25, 18 + y), (28, 22), (28, 35), (12, 35)], CM); back.fill([(22, 18 + y), (25, 18 + y), (28, 22), (28, 35), (22, 35)], CD)
    back.shape([(12, 15 + y), (12, 10 + y), (15, 7 + y), (23, 7 + y), (27, 10 + y), (27, 15 + y), (24, 18 + y), (15, 18 + y)], CH)
    eyes(back, 13, 10 + y, riled)
    # a scarf up to his eyes, with an end that sticks out behind
    back.shape([(12, 15 + y), (20, 14 + y), (27, 13 + y), (27, 17 + y), (12, 18 + y)], CA); back.fill([(22, 14 + y), (27, 13 + y), (27, 17 + y), (22, 17 + y)], CS); back.shape([(27, 14 + y), (32, 12 + y), (33, 15 + y), (28, 17 + y)], CS)
    # a cap too small for him
    back.shape([(15, 8 + y), (16, 5 + y), (20, 4 + y), (24, 5 + y), (25, 8 + y)], CA); back.fill([(21, 5 + y), (24, 5 + y), (25, 8 + y), (21, 8 + y)], CS); back.path([(20, 3 + y), (21, 2 + y)], CA)
    # what holds it up, over his shoulders
    back.shape([(10, 21), (13, 17 + y), (16, 18 + y), (13, 23)], CA); back.shape([(30, 21), (27, 17 + y), (24, 18 + y), (27, 23)], CS)
    p.oval(8, 27 - u, 4, 5, CM); p.oval(28, 27 + u, 4, 5, CD)
    return back, p, (20, 36 - (u if riled else 0))


def crew(f):
    """It takes three, and they don't agree about where it's going."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    for i, (x, tall) in enumerate(((26, 13), (5, 13), (16, 11))):
        y = 41 - tall + (1 if (i + u) % 3 == 0 else 0)
        p.shape([(x, 40), (x, y + 4), (x + 3, y), (x + 6, y), (x + 9, y + 4), (x + 9, 40), (x + 6, 39), (x + 3, 40)], (CM, CM, CA)[i]); p.fill([(x + 7, y + 2), (x + 9, y + 4), (x + 9, 40), (x + 7, 39)], (CD, CD, CS)[i])
        p.shape([(x + 1, y + 7), (x + 1, y + 4), (x + 3, y + 3), (x + 6, y + 4), (x + 6, y + 8), (x + 3, y + 9)], CH, line=None)
        # one has ears, one has a tuft, and the one in front has his eyes shut
        if i == 1:
            p.shape([(x + 1, y + 2), (x + 1, y - 3), (x + 4, y)], CM)
        if i == 2:
            p.path([(x + 4, y - 1), (x + 3, y - 3)], CA); p.path([(x + 5, y - 1), (x + 6, y - 4)], CA)
        eyes(p, x + 2, y + 5, riled, 1, 2, 1) if riled or i < 2 else p.dots(CE, (x + 1, y + 6), (x + 2, y + 6), (x + 4, y + 6), (x + 5, y + 6))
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
    p.shape([(19, 13 + y), (19, 8 + y), (22, 5 + y), (28, 5 + y), (31, 9 + y), (30, 15 + y), (26, 17 + y), (21, 17 + y)], CH)
    # a tall soft hat, that has given up: it's over one of his eyes
    eyes(p, 20, 10 + y, riled, 2, 4, 2)
    p.shape([(18, 7 + y), (20, 3 + y), (26, 1 + y), (33, 3 + y), (35, 8 + y), (32, 8 + y), (31, 11 + y), (24, 13 + y), (23, 8 + y), (17, 9 + y)], CA); p.fill([(28, 2 + y), (33, 3 + y), (35, 8 + y), (32, 8 + y), (31, 11 + y), (27, 12 + y)], CS); p.path([(18, 8 + y), (23, 7 + y), (32, 8 + y)], CS)
    p.limb([(26, 21 + y), (22, 27 + y), (15, 26 + y)], 4, 3.2, COAT); p.oval(11, 24 + y, 5, 5, CA)
    return back, p, (10 - (1 if riled else 0), 38 - (u * 2 + 1 if riled else 0))


def warden(f):
    """It floats. So does whoever's under the hood; they've no hands, and the thing doesn't mind."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.shape([(18, 14 + y), (27, 11 + y), (31, 18 + y), (33, 28), (34, 37 + y), (31, 35), (28, 39 - y), (24, 35), (19, 38 + y), (17, 28)], CM); p.fill([(27, 12 + y), (31, 18 + y), (33, 28), (34, 37 + y), (31, 35), (28, 39 - y), (26, 34), (28, 24)], CD)
    p.shape([(15, 14 + y), (17, 7 + y), (23, 3 + y), (30, 3 + y), (33, 3 + y), (32, 9 + y), (30, 16 + y), (25, 19 + y), (18, 18 + y)], CM); p.fill([(28, 4 + y), (33, 3 + y), (32, 9 + y), (30, 16 + y), (25, 19 + y), (27, 11 + y)], CD)
    p.shape([(15, 14 + y), (17, 9 + y), (22, 8 + y), (25, 12 + y), (24, 17 + y), (18, 18 + y)], CH, line=None); 
    eyes(p, 16, 11 + y, riled, 2, 4, 1)
    p.dots(CA, (21, 20 + y), (22, 20 + y), (21, 21 + y), (22, 21 + y))
    p.shape([(23, 21 + y), (27, 24 + y), (20, 30 + y), (13, 31 + y), (12, 27 + y), (18, 25 + y)], CM); p.fill([(12, 28 + y), (13, 31 + y), (15, 30 + y), (14, 27 + y)], CH); p.path([(14, 31 + y), (20, 30 + y), (26, 25 + y)], CD)
    return back, p, ((8, 25 - 2 * u) if riled else (9, 26 - y))


def lodger(f):
    """It's somewhere to live. Somebody small has moved in under it, and takes it along: a snail, with two feelers and nothing on the ground but itself."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    # a neck that comes out a long way
    x, y = (4 - u, 23) if riled else (4, 24 + u)
    p.limb([(17, 36), (11, 35), (x + 6, y + 8)], 6, 5, COAT)
    p.shape([(9, 40), (10, 34), (18, 31), (28, 31), (32, 35), (35, 40), (31, 41), (12, 41)], CM); p.fill([(12, 39), (32, 38), (35, 40), (31, 41), (10, 41)], CD); p.path([(16, 32), (27, 32)], CA)
    p.shape([(x + 2, y + 9), (x + 9, y + 8), (x + 10, y + 10), (x + 3, y + 11)], CA)
    # its eyes are on the end of the feelers
    p.path([(x + 3, y), (x + 1, y - 4)], K); p.path([(x + 4, y), (x + 2, y - 4)], CH); p.path([(x + 5, y), (x + 3, y - 4)], K)
    top = y - (1 if riled else 5)
    p.path([(x + 6, y), (x + 8, top)], K); p.path([(x + 7, y), (x + 9, top)], CH); p.path([(x + 8, y), (x + 10, top)], K)
    p.shape([(x - 1, y + 6), (x, y + 2), (x + 3, y), (x + 8, y), (x + 10, y + 3), (x + 9, y + 8), (x + 5, y + 10), (x + 1, y + 9)], CH); p.path([(x + 1, y + 3), (x + 3, y + 1)], CM)
    for ex, ey in ((x - 1, y - 8), (x + 8, top - 4)):
        p.oval(ex, ey, 4, 4, CE); p.box(ex, ey + 1, 2, 2, K)
        if riled:
            p.box(ex, ey, 4, 1, CH)
    return back, p, (24, 33 - (u if riled else 0))


def dandy(f):
    """It's a hat. It is very much a hat, whatever anybody says."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.limb([(18, 33), (17, 39)], 2.8, 2.4, PALE); p.limb([(23, 33), (24, 39)], 2.8, 2.4, (CB, CB)); shoes(p, (16, 41), (24, 41))
    p.shape([(16, 24 + y), (23, 23 + y), (25, 28 + y), (31, 34 + y), (30, 38), (25, 34), (21, 35), (15, 34), (17, 29)], CM); p.fill([(22, 24 + y), (25, 28 + y), (31, 34 + y), (30, 38), (25, 34), (21, 35), (22, 30)], CD)
    p.shape([(12, 21 + y), (13, 17 + y), (17, 15 + y), (23, 15 + y), (26, 18 + y), (25, 23 + y), (20, 25 + y), (15, 24 + y)], CH); 
    eyes(p, 13, 18 + y, riled)
    # a collar that stands up behind his head, wider than he is
    p.shape([(20, 25 + y), (25, 23 + y), (28, 15 + y), (33, 17 + y), (31, 24 + y), (24, 28 + y)], CA); p.fill([(29, 16 + y), (33, 17 + y), (31, 24 + y), (26, 27 + y)], CS)
    p.shape([(16, 25 + y), (24, 24 + y), (25, 26 + y), (20, 28 + y), (18, 31 + y), (16, 28 + y)], CA)
    if riled:
        p.limb([(18, 28 + y), (13, 31 + y), (8, 29 + y)], 3.4, 2.8, COAT); p.oval(4, 27 + y, 4, 4, CA)
    else:
        p.limb([(18, 28 + y), (10, 28 + y), (9, 21 + y)], 3.4, 2.8, COAT); p.oval(7, 16 + y, 4, 4, CA)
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


def bouncer(f):
    """For one that hops: hardly anything but a big round coat with three buttons, and its fists on its hips."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    shoes(p, (13, 41), (27, 41))
    p.shape([(12, 25 + y), (17, 22 + y), (24, 22 + y), (29, 25 + y), (32, 32), (30, 38), (25, 40), (15, 40), (10, 38), (8, 32)], CM); p.fill([(24, 22 + y), (29, 25 + y), (32, 32), (30, 38), (25, 40), (21, 40), (26, 34), (27, 28)], CD)
    p.path([(17, 25 + y), (15, 32), (16, 39)], CD); p.box(18, 27 + y, 2, 2, CA); p.box(17, 32, 2, 2, CA); p.box(18, 37, 2, 2, CA)
    p.shape([(12, 24 + y), (20, 21 + y), (28, 23 + y), (28, 26 + y), (20, 25 + y), (12, 27 + y)], CA); p.fill([(23, 22 + y), (28, 23 + y), (28, 26 + y), (23, 25 + y)], CS)
    p.limb([(28, 28 + y), (33, 31 + y), (29, 34 + y)], 3.4, 3, (CD, CD))
    if riled:
        p.limb([(12, 28 + y), (8, 31 + y), (5, 28 + y)], 3.6, 3, COAT); p.oval(3, 25 + y, 4, 4, CA)
    else:
        p.limb([(12, 28 + y), (7, 31 + y), (11, 34 + y)], 3.6, 3, COAT)
    return back, p, (20 - (1 if riled else 0), 24 + y)


def sleeves(f):
    """For one with something to hide: a robe to the floor, and sleeves that go on long after the hands should have come."""
    riled, u = f >= 2, f % 2
    back, p = Draw(*SIZE), Draw(*SIZE)
    y = u
    p.shape([(15, 20 + y), (24, 19 + y), (27, 28), (30, 38), (33, 41), (12, 41), (13, 30)], CM); p.fill([(23, 19 + y), (24, 19 + y), (27, 28), (30, 38), (33, 41), (23, 41), (24, 30)], CD); p.box(13, 39, 19, 1, CA)
    p.shape([(16, 20 + y), (20, 27 + y), (24, 19 + y)], CA); p.path([(20, 27 + y), (20, 38)], CA)
    p.shape([(24, 22 + y), (28, 23 + y), (32, 35 + y), (27, 36 + y)], CD); p.path([(27, 35 + y), (31, 34 + y)], CS)
    if riled:
        p.shape([(16, 22 + y), (16, 27 + y), (6, 33 + y), (3, 26 + y)], CM); p.path([(3, 26 + y), (6, 32 + y)], CA)
    else:
        p.shape([(16, 21 + y), (18, 26 + y), (14, 37 + y), (8, 35 + y)], CM); p.path([(8, 34 + y), (13, 36 + y)], CA)
    return back, p, (20 - (1 if riled else 0), 21 + y)


ALL = dict(Porter=porter, Crew=crew, Bearer=bearer, Warden=warden, Lodger=lodger, Dandy=dandy, Strider=strider, Drifter=drifter, Bouncer=bouncer, Sleeves=sleeves)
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
