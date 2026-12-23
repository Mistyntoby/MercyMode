"""
Cold Storage's tileset (DarkWorld/Tiles/ColdStorage.png): Terraria's ice bricks, boreal crates and ice torches, as a cold
store. The layout is house_tiles.LAYOUT.
"""
import os, sys
from darkart import *
from house_tiles import room, HERE

T = 20
K, WH = '#000000', '#ffffff'
FLOOR, SEAM = '#24487c', '#1a3560'          # one flat colour, a tile's edge only here and there
WALL, LINE, ICE = '#1b2050', '#2f4a9a', '#7fd8f8'
RUG, RUGL = '#176a80', '#3fc4c0'            # the rubber strip down the aisles
WOOD, TAG = '#a07868', '#ff9a4a'            # boreal wood; the tags are the one warm colour


def tiles():
    p = Pix(T * 8, T * 6)

    # ---- floor
    p.rect(0, 0, 8 * T, T, FLOOR)
    x = 3 * T
    p.line([(x + 3, 14), (x + 8, 9)], ICE); p.line([(x + 6, 14), (x + 8, 12)], ICE)          # a glint
    x = 4 * T
    p.line([(x + 2, 5), (x + 8, 8), (x + 11, 14), (x + 17, 16)], SEAM); p.line([(x + 8, 8), (x + 13, 5)], SEAM)      # a crack
    x = 5 * T
    p.rect(x + 4, 13, 12, 2, WH); p.rect(x + 6, 11, 7, 2, WH)                                # a bit of snow
    p.rect(6 * T, 0, 2 * T, 3, SEAM)

    # ---- wall: ice bricks, a rail with icicles under it
    p.rect(0, T, 5 * T, 2 * T, WALL)
    p.rect(0, T, 5 * T, 2, ICE)
    for i in range(5):
        x, y = i * T, T
        for dx, n in ((2, 5), (4, 2), (9, 3), (15, 6), (17, 3)):
            p.rect(x + dx, y + 2, 2, n, ICE)
        p.rect(x, y + 27, T, 1, LINE); p.rect(x + 9, y + 28, 1, 10, LINE); p.rect(x, y + 38, T, 2, ICE)
    x, y = 3 * T, T
    p.line([(x + 3, y + 13), (x + 14, y + 13)], LINE); p.line([(x + 8, y + 13), (x + 8, y + 18)], LINE); p.line([(x + 5, y + 18), (x + 17, y + 18)], LINE)
    # a hatch, with something behind the glass that would rather not be looked at
    x, y = 4 * T, T
    p.rect(x + 2, y + 9, 16, 17, ICE); p.rect(x + 4, y + 11, 12, 13, K)
    p.rect(x + 6, y + 16, 3, 2, TAG); p.rect(x + 12, y + 16, 3, 2, TAG)
    p.rect(x + 2, y + 9, 2, 1, WH); p.line([(x + 5, y + 13), (x + 7, y + 11)], WH)

    # ---- the strip
    p.rect(5 * T, T, 3 * T, 3 * T, RUG)
    p.d.rectangle([5 * T, T, 8 * T - 1, 4 * T - 1], outline=c(SEAM)); p.d.rectangle([5 * T + 2, T + 2, 8 * T - 3, 4 * T - 3], outline=c(RUGL))

    # ---- where the floor ends
    p.rect(0, 3 * T, 5 * T, T, K)
    p.rect(0, 3 * T + 18, T, 2, ICE); p.rect(T, 3 * T, 2, T, ICE); p.rect(3 * T - 2, 3 * T, 2, T, ICE); p.rect(3 * T, 3 * T, T, 2, ICE)

    # ---- things that stand on the floor
    def put(cx, cy, draw):
        q = Pix(T, T); draw(q); q.outline(K); p.im.paste(q.im, (cx * T, cy * T))

    def crate(q):
        q.rect(2, 5, 16, 13, WOOD); q.rect(2, 9, 16, 1, K); q.rect(2, 14, 16, 1, K)
        q.rect(1, 2, 18, 4, WH); q.rect(4, 6, 3, 1, WH); q.rect(13, 6, 4, 1, WH)              # snowed on
        q.rect(8, 10, 7, 5, TAG); q.rect(9, 12, 1, 1, K); q.rect(11, 12, 3, 1, K)
    put(0, 4, crate)

    def low(q):
        q.rect(5, 0, 10, 14, ICE); q.rect(3, 14, 14, 4, ICE); q.rect(4, 14, 12, 1, K); q.rect(12, 0, 2, 14, LINE); q.rect(7, 0, 1, 10, WH)
    put(1, 4, low)

    def high(q):
        q.poly([(10, 0), (15, 9), (5, 9)], ICE); q.poly([(5, 4), (8, 11), (3, 11)], ICE); q.rect(3, 10, 14, 4, ICE); q.rect(5, 14, 10, 6, ICE)
        q.rect(5, 14, 10, 1, K); q.rect(12, 15, 2, 5, LINE); q.line([(9, 4), (8, 8)], WH); q.rect(7, 15, 1, 5, WH)
    put(2, 4, high)
    for px in (4, 15):
        p.rect(2 * T + px, 5 * T - 1, 1, 1, K)
    p.rect(2 * T + 5, 5 * T - 1, 10, 1, ICE); p.rect(2 * T + 12, 5 * T - 1, 2, 1, LINE); p.rect(2 * T + 7, 5 * T - 1, 1, 1, WH)

    def fish(q):
        q.rect(2, 3, 16, 15, ICE); q.rect(4, 5, 12, 11, RUGL)
        q.ell(6, 8, 8, 6, TAG); q.poly([(12, 10), (16, 7), (16, 14)], TAG); q.rect(7, 10, 2, 2, K); q.line([(4, 8), (7, 5)], WH)
    put(3, 4, fish)

    def blocks(q):
        for x, y in ((1, 10), (10, 10), (5, 2)):
            q.rect(x, y, 9, 8, ICE); q.rect(x + 8, y, 1, 8, LINE); q.rect(x, y + 7, 9, 1, LINE); q.rect(x + 1, y + 1, 3, 1, WH); q.rect(x + 1, y + 1, 1, 3, WH)
    put(4, 4, blocks)

    def box(q):
        q.rect(2, 3, 16, 15, WOOD); q.rect(2, 8, 16, 2, ICE); q.rect(2, 3, 2, 15, ICE); q.rect(16, 3, 2, 15, ICE); q.rect(3, 2, 14, 2, WH); q.rect(8, 7, 4, 6, TAG); q.rect(9, 9, 2, 2, K)
    put(5, 4, box)

    def opened(q):
        q.rect(2, 1, 16, 17, WOOD); q.rect(4, 3, 12, 6, K); q.rect(2, 9, 16, 2, ICE); q.rect(2, 1, 2, 17, ICE); q.rect(16, 1, 2, 17, ICE)
    put(6, 4, opened)

    def sign(q):
        q.rect(9, 12, 2, 6, WOOD); q.poly([(1, 7), (5, 2), (18, 2), (18, 12), (5, 12)], TAG); q.rect(4, 6, 2, 2, K); q.rect(8, 5, 8, 1, K); q.rect(8, 8, 6, 1, K)
    put(7, 4, sign)

    for k in range(4):
        def torch(q, k=k):
            s = (0, 1, 0, -1)[k]
            q.rect(9, 9, 2, 9, WOOD); q.rect(6, 17, 8, 2, WOOD)
            q.poly([(6, 8), (7, 4), (10 + s, 0), (13, 4), (13, 8), (11, 10), (8, 10)], ICE); q.rect(9, 5, 2, 4, WH)
        put(k, 5, torch)
    p.rect(4 * T, 5 * T, 2 * T, T, K)

    # ---- the freezer door: two leaves, and a bar across to pull
    x, y = 6 * T, 5 * T
    p.rect(x, y, 2 * T, T, K); p.rect(x + 1, y + 1, 18, 19, LINE); p.rect(x + 21, y + 1, 18, 19, LINE)
    p.rect(x + 1, y + 1, 18, 2, ICE); p.rect(x + 21, y + 1, 18, 2, ICE); p.rect(x + 5, y + 3, 2, 4, ICE); p.rect(x + 33, y + 3, 2, 5, ICE)
    p.rect(x + 12, y + 10, 6, 3, TAG); p.rect(x + 22, y + 10, 6, 3, TAG)
    return p


if __name__ == '__main__':
    p = tiles()
    tileset(p, os.path.join(HERE, '..', '..', 'DarkWorld', 'Tiles', 'ColdStorage.png'))
    if len(sys.argv) > 1:
        rows = ["########################", "#########...############", "#########...############", "####................####", "####t..............t####", "##...B............B...##", "##..BB..rrrrrrrr..Bb..##", "##......rrrrrrrr......##",
                "##..o...rrrrrrrr...p..##", "##......rrrrrrrr...c..##", "####................####", "####..i..........b..####", "########################", "########################"]
        room(p.im, rows, zoom=2).save(sys.argv[1])
