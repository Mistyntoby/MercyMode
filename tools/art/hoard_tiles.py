"""The Hoard's tileset (DarkWorld/Tiles/Hoard.png): a bank. Laid out like every chapter's; see LAYOUT in house_tiles.py."""
import os, sys
from darkart import *
from house_tiles import room

T = 20
K, WH = '#000000', '#ffffff'
FLOOR, SEAM = '#1f4f4c', '#153a3c'                       # marble: one flat colour, a vein on the odd tile
WALL, LINE, TRIM = '#3a2352', '#5c3c80', '#d89a30'       # deposit boxes in the wall, a gold rail
RUG = '#7c1f40'
STEEL, STEELD = '#a4b0d4', '#5a6490'
WOOD, GOLD = '#a85c38', '#ffd23c'


def tiles():
    p = Pix(T * 8, T * 6)

    # ---- floor: flat, with a vein in the odd tile
    p.rect(0, 0, 8 * T, T, FLOOR)
    x = 3 * T; p.line([(x + 3, 14), (x + 8, 9), (x + 11, 9), (x + 15, 5)], SEAM)
    x = 4 * T; p.line([(x + 4, 5), (x + 9, 10), (x + 9, 13)], SEAM); p.line([(x + 9, 10), (x + 14, 11)], SEAM)
    x = 5 * T; p.line([(x + 5, 12), (x + 9, 8), (x + 15, 8)], SEAM)
    p.rect(6 * T, 0, 2 * T, 3, SEAM)

    # ---- wall: flat above, a row of little locked doors along its foot
    p.rect(0, T, 5 * T, 2 * T, WALL)
    p.rect(0, T, 5 * T, 1, TRIM)
    for i in range(5):
        x, y = i * T, 2 * T
        for a in (1, 11):
            p.d.rectangle([x + a, y + 4, x + a + 7, y + 13], outline=c(LINE)); p.dot(x + a + 5, y + 9, TRIM)
        p.rect(x, y + 17, T, 3, TRIM); p.rect(x, y + 19, T, 1, K)
    # one tile in a while has a plaque: a coin
    x, y = 3 * T, T
    p.ell(x + 5, y + 6, 10, 10, LINE); p.ell(x + 7, y + 8, 6, 6, WALL); p.rect(x + 9, y + 9, 2, 4, LINE)
    # and one the round door of a safe
    x, y = 4 * T, T
    p.rect(x, y + 20, T, 17, WALL)
    p.ell(x + 1, y + 7, 18, 18, K); p.ell(x + 2, y + 8, 16, 16, STEELD); p.ell(x + 4, y + 10, 12, 12, STEEL)
    p.rect(x + 9, y + 11, 2, 10, K); p.rect(x + 5, y + 15, 10, 2, K); p.rect(x + 8, y + 14, 4, 4, GOLD)

    # ---- carpet
    p.rect(5 * T, T, 3 * T, 3 * T, RUG)
    p.d.rectangle([5 * T, T, 8 * T - 1, 4 * T - 1], outline=c(SEAM)); p.d.rectangle([5 * T + 2, T + 2, 8 * T - 3, 4 * T - 3], outline=c(TRIM))

    # ---- past the walls
    p.rect(0, 3 * T, 5 * T, T, K)
    p.rect(0, 3 * T + 18, T, 2, TRIM); p.rect(T, 3 * T, 2, T, TRIM); p.rect(3 * T - 2, 3 * T, 2, T, TRIM); p.rect(3 * T, 3 * T, T, 2, TRIM)

    # ---- things that stand on the floor
    def put(cx, cy, draw):
        q = Pix(T, T); draw(q); q.outline(K); p.im.paste(q.im, (cx * T, cy * T))

    def crate(q):          # dirt, kept
        q.rect(2, 4, 16, 14, WOOD); q.rect(4, 2, 12, 4, SEAM); q.rect(2, 9, 16, 1, K); q.rect(8, 11, 8, 5, WH); q.rect(9, 13, 6, 1, K)
    put(0, 4, crate)
    def low(q):            # a pillar of stacked coins
        for i in range(3):
            q.rect(4, i * 5, 12, 5, TRIM); q.rect(4, i * 5, 11, 2, GOLD); q.rect(4, i * 5 + 4, 12, 1, K)
        q.rect(2, 15, 16, 4, STEELD); q.rect(2, 15, 16, 1, STEEL)
    put(1, 4, low)
    def high(q):
        for i, dx in enumerate((0, 1, 0, -1)):
            q.rect(4 + dx, i * 5, 12, 5, TRIM); q.rect(4 + dx, i * 5, 11, 2, GOLD); q.rect(4 + dx, i * 5 + 4, 12, 1, K)
    put(2, 4, high)
    def bag(q):
        q.rect(8, 1, 6, 3, WOOD); q.rect(7, 4, 7, 2, GOLD); q.ell(3, 5, 15, 14, WOOD); q.ell(7, 9, 7, 7, GOLD); q.rect(10, 10, 1, 5, K)
    put(3, 4, bag)
    def boxes(q):          # a cabinet of deposit boxes, one ajar
        q.rect(2, 1, 16, 18, STEEL); q.rect(16, 1, 2, 18, STEELD)
        for j in range(3):
            for i in range(2):
                q.d.rectangle([3 + i * 7, 2 + j * 6, 8 + i * 7, 6 + j * 6], outline=c(STEELD)); q.dot(7 + i * 7, 4 + j * 6, K)
        q.rect(10, 8, 6, 5, K); q.rect(12, 9, 2, 2, WH)
    put(4, 4, boxes)
    def box(q):
        q.rect(2, 4, 16, 14, WOOD); q.rect(4, 2, 12, 3, WOOD); q.rect(2, 9, 16, 1, K)
        q.rect(3, 4, 2, 14, GOLD); q.rect(15, 4, 2, 14, GOLD); q.rect(8, 8, 4, 5, GOLD); q.rect(9, 10, 2, 2, K)
    put(5, 4, box)
    def opened(q):
        q.rect(3, 1, 14, 5, WOOD); q.rect(4, 5, 12, 5, K); q.rect(2, 9, 16, 9, WOOD); q.rect(3, 1, 2, 17, GOLD); q.rect(15, 1, 2, 17, GOLD)
    put(6, 4, opened)
    def sign(q):
        q.rect(9, 11, 2, 7, TRIM); q.rect(5, 17, 10, 2, TRIM); q.rect(2, 2, 16, 10, GOLD); q.rect(4, 4, 12, 6, WALL); q.rect(5, 6, 9, 1, WH); q.rect(5, 8, 6, 1, WH)
    put(7, 4, sign)
    for k in range(4):     # a desk lamp grown tall
        def lamp(q, k=k):
            q.rect(9, 8, 2, 10, TRIM); q.rect(6, 17, 8, 2, TRIM)
            q.poly([(3, 7), (6, 1), (13, 1), (16, 7)], RUG); q.rect(5, 7, 10, (2, 3, 2, 1)[k], GOLD); q.rect(8, 7, 4, 1, WH)
        put(k, 5, lamp)
    p.rect(4 * T, 5 * T, 2 * T, T, K)
    # the door: bars, with a lock in the middle
    x, y = 6 * T, 5 * T
    p.rect(x, y, 2 * T, T, K); p.rect(x + 1, y + 1, 38, 2, STEELD); p.rect(x + 1, y + 16, 38, 2, STEELD)
    for i in range(8):
        p.rect(x + 2 + i * 5, y, 2, T, STEEL)
    p.rect(x + 14, y + 6, 12, 8, GOLD); p.rect(x + 19, y + 8, 2, 4, K)
    return p


HERE = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    out = os.path.join(HERE, '..', '..', 'DarkWorld', 'Tiles')
    p = tiles()
    tileset(p, os.path.join(out, 'Hoard.png'), 13)
    if len(sys.argv) > 1:
        rows = ["######################", "######################", "######################", "####..............####", "####t.b.b.b..b.b.t####", "###o..rrrrrrrrr..o####", "###...rrrrrrrrr...####",
                "###...rrrrrrrrr.......", "###B..rrrrrrrrr.......", "###...rrrrrrrrr.......", "####.i....c.....p.####", "####..............####", "######################"]
        room(p.im, rows).save(sys.argv[1])
