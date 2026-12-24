"""
Bone Choir's tilesets (DarkWorld/Tiles/BoneChoir*.png): the Dungeon as a concert hall, in its three colours of brick.
The layout is the one every chapter's has: LAYOUT in house_tiles.py.
"""
import os, sys
from darkart import *
from house_tiles import room, T

K, BONE, SHADE = '#000000', '#f0e8d0', '#a89c94'
RUG, RUGL, GOLD, FLAME = '#7a1c3c', '#d04a5c', '#e8b03c', '#6ce0ff'
# floor, its seams, wall, its bricks, trim
BRICK = {
    'BoneChoir': ('#2c3664', '#1c2348', '#1b2140', '#2e3c78', '#6c88e0'),
    'BoneChoirGreen': ('#244a44', '#16322f', '#14292a', '#255450', '#5cc498'),
    'BoneChoirPink': ('#54305c', '#381e42', '#2c1a38', '#62346a', '#d880c0'),
}


def skull(q, x, y):
    """7 x 7."""
    q.rect(x, y + 1, 7, 4, BONE); q.rect(x + 1, y, 5, 7, BONE)
    q.rect(x + 1, y + 2, 2, 2, K); q.rect(x + 4, y + 2, 2, 2, K)
    q.dot(x + 2, y + 6, K); q.dot(x + 4, y + 6, K)


def tiles(FLOOR, SEAM, WALL, BRK, TRIM):
    p = Pix(T * 8, T * 6)
    # ---- floor: flat, a slab's corner on the odd tile
    p.rect(0, 0, 8 * T, T, FLOOR)
    p.line([(3 * T + 3, 6), (3 * T + 14, 6), (3 * T + 14, 13)], SEAM)
    p.line([(4 * T + 5, 16), (4 * T + 5, 9), (4 * T + 16, 9)], SEAM)
    p.line([(5 * T + 4, 12), (5 * T + 9, 12)], SEAM); p.line([(5 * T + 12, 12), (5 * T + 13, 12)], SEAM)
    p.rect(6 * T, 0, 2 * T, 3, SEAM)

    # ---- wall: flat, big Dungeon bricks showing here and there, a stave along its foot
    p.rect(0, T, 5 * T, 2 * T, WALL)
    p.rect(0, T, 5 * T, 1, TRIM)
    for i in range(5):
        x, y = i * T, 2 * T
        for j in range(3):
            p.rect(x, y + 8 + j * 3, T, 1, BRK)
        p.rect(x, y + 18, T, 2, TRIM)
    x, y = 3 * T, T
    p.d.rectangle([x + 2, y + 6, x + 10, y + 11], outline=c(BRK)); p.line([(x + 10, y + 11), (x + 17, y + 11), (x + 17, y + 16), (x + 6, y + 16), (x + 6, y + 11)], BRK)
    # a skull in a niche
    x, y = 4 * T, T
    p.rect(x + 4, y + 6, 12, 18, TRIM); p.rect(x + 6, y + 4, 8, 2, TRIM); p.rect(x + 6, y + 7, 8, 15, K); p.rect(x + 2, y + 23, 16, 2, TRIM)
    skull(p, x + 6, y + 14); p.dot(x + 13, y + 14, K)

    # ---- carpet
    p.rect(5 * T, T, 3 * T, 3 * T, RUG)
    p.d.rectangle([5 * T, T, 8 * T - 1, 4 * T - 1], outline=c(SEAM)); p.d.rectangle([5 * T + 2, T + 2, 8 * T - 3, 4 * T - 3], outline=c(RUGL))

    # ---- past the walls: nothing
    p.rect(0, 3 * T, 5 * T, T, K)
    p.rect(0, 3 * T + 18, T, 2, TRIM); p.rect(T, 3 * T, 2, T, TRIM); p.rect(3 * T - 2, 3 * T, 2, T, TRIM); p.rect(3 * T, 3 * T, T, 2, TRIM)

    def put(cx, cy, draw):
        q = Pix(T, T); draw(q); q.outline(K); p.im.paste(q.im, (cx * T, cy * T))

    def fork(q):  # a crate with a tuning fork on it
        q.rect(2, 3, 16, 15, SHADE); q.d.rectangle([4, 5, 15, 15], outline=c(K))
        q.rect(8, 7, 1, 4, K); q.rect(11, 7, 1, 4, K); q.rect(8, 10, 4, 1, K); q.rect(9, 11, 2, 3, K)
    put(0, 4, fork)

    def low(q):  # a column of vertebrae
        for y in (0, 5, 10):
            q.rect(7, y, 6, 4, BONE); q.rect(5, y + 1, 10, 2, BONE); q.rect(7, y + 3, 6, 1, SHADE)
        q.rect(3, 15, 14, 3, TRIM)
    put(1, 4, low)

    def high(q):
        q.rect(6, 1, 8, 9, BONE); q.rect(5, 2, 10, 6, BONE); q.rect(6, 4, 3, 3, K); q.rect(11, 4, 3, 3, K); q.dot(8, 9, K); q.dot(11, 9, K)
        q.rect(3, 11, 14, 3, TRIM); q.rect(7, 15, 6, 4, BONE); q.rect(5, 16, 10, 2, BONE); q.rect(7, 18, 6, 1, SHADE)
    put(2, 4, high)

    def pipes(q):
        for x, y in ((3, 6), (8, 1), (13, 4)):
            q.rect(x, y, 4, 16 - y, GOLD); q.rect(x, y, 4, 2, BONE); q.rect(x + 1, 11, 2, 2, K)
            if x > 3:
                q.rect(x - 1, 4 if x == 13 else 6, 1, 11, K)
        q.rect(2, 16, 16, 3, SHADE)
    put(3, 4, pipes)

    def sheets(q):  # sheet music, piled up
        for y, x in ((14, 2), (10, 4), (6, 2)):
            q.rect(x, y, 14, 4, BONE); q.rect(x, y + 3, 14, 1, SHADE)
        q.poly([(3, 6), (6, 1), (17, 1), (14, 6)], BONE); q.line([(7, 3), (14, 3)], K); q.dot(9, 4, K); q.dot(12, 2, K)
    put(4, 4, sheets)

    def box(q):
        q.rect(2, 3, 16, 15, SHADE); q.rect(2, 8, 16, 2, GOLD); q.rect(2, 3, 2, 15, GOLD); q.rect(16, 3, 2, 15, GOLD); q.rect(7, 6, 6, 7, BONE); q.rect(8, 8, 1, 2, K); q.rect(11, 8, 1, 2, K)
    put(5, 4, box)

    def opened(q):
        q.rect(2, 1, 16, 17, SHADE); q.rect(4, 3, 12, 6, K); q.rect(2, 9, 16, 2, GOLD); q.rect(2, 1, 2, 17, GOLD); q.rect(16, 1, 2, 17, GOLD)
    put(6, 4, opened)

    def stand(q):  # a music stand for a sign
        q.rect(9, 11, 2, 7, GOLD); q.rect(5, 17, 10, 2, GOLD); q.rect(2, 2, 16, 9, BONE); q.rect(2, 10, 16, 1, GOLD)
        for y in (4, 7):
            q.rect(4, y, 12, 1, SHADE)
        q.rect(6, 4, 2, 2, K); q.rect(12, 6, 2, 2, K)
    put(7, 4, stand)

    for k in range(4):
        def candles(q, k=k):  # a candelabra, burning like a water candle
            s = (0, 1, 0, -1)[k]
            q.rect(9, 8, 2, 10, GOLD); q.rect(6, 17, 8, 2, GOLD); q.rect(4, 11, 12, 2, GOLD); q.rect(4, 9, 2, 3, BONE); q.rect(14, 9, 2, 3, BONE); q.rect(9, 6, 2, 4, BONE)
            for x, y in ((4, 5), (9, 2), (14, 5)):
                q.rect(x, y + 1, 2, 3, FLAME); q.dot(x + (s > 0), y, FLAME); q.dot(x + (s >= 0), y + 3, BONE)
        put(k, 5, candles)
    p.rect(4 * T, 5 * T, 2 * T, T, K)
    # the doors: iron, a rib cage across the two of them
    x, y = 6 * T, 5 * T
    p.rect(x, y, 2 * T, T, K); p.rect(x + 2, y + 1, 17, 19, BRK); p.rect(x + 21, y + 1, 17, 19, BRK)
    for j, w in ((4, 10), (8, 12), (12, 9)):
        p.rect(x + 18 - w, y + j, w, 2, BONE); p.rect(x + 22, y + j, w, 2, BONE)
        p.rect(x + 18 - w, y + j + 1, 1, 2, SHADE); p.rect(x + 21 + w, y + j + 1, 1, 2, SHADE)
    return p


HERE = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    out = os.path.join(HERE, '..', '..', 'DarkWorld', 'Tiles')
    shots = []
    for name, brick in BRICK.items():
        p = tiles(*brick)
        tileset(p, os.path.join(out, name + '.png'))
        rows = ["######################", "######################", "######################", "####t............t####", "####...rrrrrrrr...####", "#..o...rrrrrrrr...o..#", "#......rrrrrrrr......#",
                "#..b...rrrrrrrr...p..#", "#......rrrrrrrr..c...#", "####.............#####", "####..i......B...#####", "######################"]
        shots.append(room(p.im, rows, zoom=2))
    if len(sys.argv) > 1:
        im = Image.new('RGBA', (shots[0].width, sum(s.height for s in shots)))
        for i, s in enumerate(shots):
            im.paste(s, (0, i * s.height))
        im.save(sys.argv[1])
