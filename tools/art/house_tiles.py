"""The house chapter's tileset (DarkWorld/Tiles/House.png). The layout is the one every chapter's tileset has: see LAYOUT."""
import os, sys
from darkart import *

LAYOUT = """20 x 20 cells, 8 across:
row 0  0-2 floor, bare; 3-5 floor with a mark on it (rare); 6-7 floor beside a wall's foot (in its shadow)
row 1  0-2 wall face, upper half; 3 with a mark (rare); 4 the same with a window or picture (rare); 5-7 carpet, top row (corner, edge, corner)
row 2  0-3 wall face, lower half; 4 lower half under the window;              5-7 carpet, middle row
row 3  0 top of a wall, just above its face; 1 wall with floor to its left; 2 with floor to its right; 3 with floor above; 4 plain;  5-7 carpet, bottom row
row 4  0 crate; 1 pillar, lower half; 2 pillar, upper half; 3-4 two solid bits of furniture; 5 chest; 6 chest, open; 7 sign
row 5  0-3 light on a stand, four frames; 4-5 backdrop (what's past the walls, tiled); 6-7 door, shut: left, right"""
T = 20
# the whole room in a dozen colours, black for everything that isn't there
K, WH = '#000000', '#ffffff'
FLOOR, SEAM = '#6c2a40', '#481a30'          # Terraria's wood, one flat colour; a seam only on the odd tile
WALL, LINE, TRIM = '#262459', '#3c3a8c', '#6a78e0'
RUG, RUGL = '#4a2494', '#8c5cf0'
WOOD, GOLD = '#b0603a', '#ffc21a'


def tiles():
    p = Pix(T * 8, T * 6)

    # ---- floor: flat. Cells 0-2 are bare; 3-5 have a bit of plank showing through
    p.rect(0, 0, 8 * T, T, FLOOR)
    x = 3 * T
    p.line([(x + 4, 6), (x + 15, 6)], SEAM); p.line([(x + 9, 6), (x + 9, 12)], SEAM); p.line([(x + 2, 12), (x + 11, 12)], SEAM)
    x = 4 * T
    p.line([(x + 6, 9), (x + 17, 9)], SEAM); p.line([(x + 13, 9), (x + 13, 15)], SEAM); p.dot(x + 15, 11, SEAM); p.dot(x + 15, 13, SEAM)
    x = 5 * T
    p.line([(x + 3, 13), (x + 9, 13)], SEAM); p.line([(x + 6, 7), (x + 6, 13)], SEAM)
    p.rect(6 * T, 0, 2 * T, 3, SEAM)

    # ---- wall: flat, a rail along its foot
    p.rect(0, T, 5 * T, 2 * T, WALL)
    p.rect(0, T, 5 * T, 1, TRIM)
    for i in range(5):
        x, y = i * T, 2 * T
        p.rect(x, y + 11, T, 1, LINE); p.rect(x + 1, y + 13, 8, 3, LINE); p.rect(x + 11, y + 13, 8, 3, LINE); p.rect(x, y + 18, T, 2, TRIM)
    # one tile in a while has a few bricks (Terraria's grey brick)
    x, y = 3 * T, T
    p.line([(x + 3, y + 8), (x + 13, y + 8)], LINE); p.line([(x + 8, y + 8), (x + 8, y + 12)], LINE); p.line([(x + 6, y + 12), (x + 16, y + 12)], LINE)
    # the window: a house in Terraria has glass at the back
    x, y = 4 * T, T
    p.rect(x + 3, y + 5, 14, 15, TRIM); p.rect(x + 3, y + 20, 14, 4, TRIM); p.rect(x + 1, y + 24, 18, 2, TRIM)
    p.rect(x + 5, y + 7, 10, 16, K); p.rect(x + 9, y + 7, 2, 16, TRIM); p.rect(x + 5, y + 14, 10, 2, TRIM)

    # ---- carpet: flat, one line round it
    p.rect(5 * T, T, 3 * T, 3 * T, RUG)
    p.d.rectangle([5 * T, T, 8 * T - 1, 4 * T - 1], outline=c(SEAM)); p.d.rectangle([5 * T + 2, T + 2, 8 * T - 3, 4 * T - 3], outline=c(RUGL))

    # ---- past the walls there's nothing; a two pixel line where the floor ends
    p.rect(0, 3 * T, 5 * T, T, K)
    p.rect(0, 3 * T + 18, T, 2, TRIM); p.rect(T, 3 * T, 2, T, TRIM); p.rect(3 * T - 2, 3 * T, 2, T, TRIM); p.rect(3 * T, 3 * T, T, 2, TRIM)

    # ---- things that stand on the floor
    def put(cx, cy, draw):
        q = Pix(T, T); draw(q); q.outline(K); p.im.paste(q.im, (cx * T, cy * T))

    def crate(q):
        q.rect(2, 3, 16, 15, WOOD); q.rect(4, 8, 12, 1, K); q.line([(5, 10), (14, 16)], K); q.line([(14, 10), (5, 16)], K)
    put(0, 4, crate)
    def low(q):
        q.rect(6, 0, 8, 14, TRIM); q.rect(3, 14, 14, 4, TRIM); q.rect(4, 14, 12, 1, K); q.rect(9, 0, 1, 14, LINE)
    put(1, 4, low)
    def high(q):
        q.ell(5, 1, 10, 10, WH); q.rect(3, 11, 14, 4, TRIM); q.rect(6, 15, 8, 5, TRIM); q.rect(6, 15, 8, 1, K); q.rect(9, 16, 1, 4, LINE)
    put(2, 4, high)
    for px in (5, 14):
        p.rect(2 * T + px, 5 * T - 1, 1, 1, K)
    p.rect(2 * T + 6, 5 * T - 1, 8, 1, TRIM); p.rect(2 * T + 9, 5 * T - 1, 1, 1, LINE)
    def pot(q):
        q.rect(6, 1, 8, 6, WOOD); q.rect(4, 1, 12, 3, WOOD); q.ell(3, 5, 14, 14, WOOD); q.rect(5, 4, 10, 1, K); q.rect(4, 11, 12, 2, GOLD)
    put(3, 4, pot)
    def books(q):
        for i, (col, w, x) in enumerate(((RUGL, 15, 2), (WOOD, 12, 5), (TRIM, 14, 3))):
            y = 13 - i * 5; q.rect(x, y, w, 5, col); q.rect(x + 3, y + 1, w - 3, 2, WH); q.rect(x, y + 4, w, 1, K)
    put(4, 4, books)
    def box(q):
        q.rect(2, 3, 16, 15, WOOD); q.rect(2, 8, 16, 2, GOLD); q.rect(2, 3, 2, 15, GOLD); q.rect(16, 3, 2, 15, GOLD); q.rect(8, 7, 4, 6, GOLD); q.rect(9, 9, 2, 2, K)
    put(5, 4, box)
    def opened(q):
        q.rect(2, 1, 16, 17, WOOD); q.rect(4, 3, 12, 6, K); q.rect(2, 9, 16, 2, GOLD); q.rect(2, 1, 2, 17, GOLD); q.rect(16, 1, 2, 17, GOLD)
    put(6, 4, opened)
    def sign(q):
        q.rect(9, 11, 2, 7, WOOD); q.rect(2, 2, 16, 10, WOOD); q.rect(4, 5, 12, 1, K); q.rect(4, 8, 8, 1, K)
    put(7, 4, sign)
    for k in range(4):
        def torch(q, k=k):
            s = (0, 1, 0, -1)[k]
            q.rect(9, 9, 2, 9, WOOD); q.rect(6, 17, 8, 2, WOOD)
            q.poly([(6, 8), (7, 4), (10 + s, 0), (13, 4), (13, 8), (11, 10), (8, 10)], RUGL); q.rect(9, 5, 2, 4, WH)
        put(k, 5, torch)
    p.rect(4 * T, 5 * T, 2 * T, T, K)
    x, y = 6 * T, 5 * T
    p.rect(x, y, 2 * T, T, K); p.rect(x + 2, y + 1, 17, 19, WOOD); p.rect(x + 21, y + 1, 17, 19, WOOD); p.rect(x + 15, y + 9, 2, 3, GOLD); p.rect(x + 23, y + 9, 2, 3, GOLD)
    return p


def room(sheet_im, rows, foes=(), zoom=3, hero=None):
    """The way TileSkin.cs puts a room together, to look at a tileset without the game."""
    H, W = len(rows), max(map(len, rows))
    at = lambda x, y: rows[y][x] if 0 <= y < H and 0 <= x < len(rows[y]) else '#'
    wall = lambda x, y: at(x, y) == '#'
    cell = lambda a, b: sheet_im.crop((a * T, b * T, a * T + T, b * T + T))
    out = Image.new('RGBA', (W * T, H * T), (0, 0, 0, 255))
    def put(im, x, y):
        out.alpha_composite(im, (x * T, y * T)) if y >= 0 else None
    later = []
    for y in range(H):
        for x in range(W):
            ch, n = at(x, y), (x * 7 + y * 13 + x * y * 3)
            if ch == '#':
                if not wall(x, y + 1):
                    put(cell(4 if x % 7 == 3 else 0, 2), x, y)
                elif not wall(x, y + 2) and wall(x, y + 1):
                    put(cell(4 if x % 7 == 3 else 3 if n % 5 == 2 else 0, 1), x, y)
                else:
                    put(cell(4, 3), x, y)
                    face = lambda a, b: wall(a, b) and (not wall(a, b + 1) or not wall(a, b + 2))
                    if face(x, y + 1): put(crop(cell(0, 3), 0, 18, 20, 2), x, y)
                    if not wall(x, y - 1): put(crop(cell(3, 3), 0, 0, 20, 2), x, y)
                    if not wall(x - 1, y) or face(x - 1, y): put(crop(cell(1, 3), 0, 0, 2, 20), x, y)
                    if not wall(x + 1, y) or face(x + 1, y): put(crop(cell(2, 3), 18, 0, 2, 20), x, y)
                    room_at = lambda a, b: not wall(a, b) or face(a, b)
                    for dx, dy, px, py in ((-1, -1, 0, 0), (1, -1, 18, 0), (-1, 1, 0, 18), (1, 1, 18, 18)):
                        if room_at(x + dx, y + dy) and not room_at(x + dx, y) and not room_at(x, y + dy):
                            put(crop(cell(1, 3) if dx < 0 else cell(2, 3), px, py, 2, 2), x, y)
                continue
            if ch == 'r' or ch == 'P':
                rug = lambda a, b: at(a, b) in 'rP'
                i = 5 if not rug(x - 1, y) else 7 if not rug(x + 1, y) else 6
                j = 1 if not rug(x, y - 1) else 3 if not rug(x, y + 1) else 2
                put(cell(i, j), x, y)
            else:
                put(cell(6 + n % 2, 0) if wall(x, y - 1) else cell(3 + n % 3 if n % 11 == 5 else n % 3, 0), x, y)
            if ch in 'Bbpot'.replace('o', '') + 'cit':
                later.append((x, y, cell(*{'B': (0, 4), 'b': (4, 4), 'p': (3, 4), 'c': (5, 4), 'i': (7, 4), 't': (0, 5)}[ch])))
            if ch == 'o':
                later.append((x, y - 1, cell(2, 4))); later.append((x, y, cell(1, 4)))
    for x, y, im in later:
        put(im, x, y)
    for path, frame, fx, fy, flip in foes:
        s = Image.open(path).convert('RGBA'); h = s.height // 4
        s = s.crop((0, frame * h, s.width, frame * h + h)).resize((s.width // 2, h // 2), 0)
        if flip: s = s.transpose(0)
        out.alpha_composite(s, (int(fx - s.width / 2), int(fy - s.height)))
    return out.resize((out.width * zoom, out.height * zoom), 0)


def crop(im, x, y, w, h):
    o = Image.new('RGBA', im.size, CLEAR); o.paste(im.crop((x, y, x + w, y + h)), (x, y)); return o


HERE = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    out = os.path.join(HERE, '..', '..', 'DarkWorld', 'Tiles'); os.makedirs(out, exist_ok=True)
    p = tiles()
    tileset(p, os.path.join(out, 'House.png'))
    if len(sys.argv) > 1:
        F = os.path.join(HERE, '..', '..', 'DarkWorld', 'Foes') + '/'
        rows = ["####################", "####################", "####################", "###..t........t..###", "###...rrrrrrrr...###", "#..o..rrrrrrrr..o..#", "#.....rrrrrrrr.....#",
                "#..b..rrrrrrrr..p..#", "#.....rrrrrrrr..c..#", "####...........#####", "####..i.....B..#####", "####################"]
        room(p.im, rows, [(F + 'Clock.png', 0, 200, 132, False), (F + 'Chair.png', 0, 134, 150, True), (F + 'Chest.png', 0, 268, 150, False), (F + 'Slime.png', 0, 110, 205, True), (F + 'Zombie.png', 0, 262, 200, False), (F + 'Eye.png', 0, 210, 190, False)]).save(sys.argv[1])
