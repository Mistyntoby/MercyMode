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
K = INK
WOOD, GOLD = ('#dc9a66', '#a4623f', '#5e3028'), ('#ffe27a', '#f2a922', '#a4623f')   # the enemies' own
FLOOR, SEAM = '#33225c', '#1c1138'                    # polished boards, gone the colour of the dark
PAPER, STRIPE, LEAF = '#5b2f8f', '#4d267c', '#a978ff'
RUG, RUGL = '#7c1040', '#a81c50'
EDGE, NIGHT, BRICK = '#8a5cff', '#0e0a1e', '#1f1838'
SHADE, WHITE = '#241844', '#ffffff'


def tiles():
    p = Pix(T * 8, T * 6)

    # ---- floor: two boards a tile and nothing else. Cells 3-5 have a joint, a knot, a lost button
    def floor(cx, joint=None):
        x = cx * T
        p.rect(x, 0, T, T, FLOOR)
        p.rect(x, 9, T, 1, SEAM); p.rect(x, 19, T, 1, SEAM)
        if joint is not None:
            p.rect(x + joint, 0 if cx % 2 else 10, 1, 10, SEAM)
    for cx, joint in enumerate((None, 13, 6, 9, 16, None, None, 13)):
        floor(cx, joint)
    p.rect(3 * T + 3, 14, 5, 2, SEAM); p.rect(4 * T + 4, 4, 6, 1, SEAM); p.rect(4 * T + 6, 6, 3, 1, SEAM)
    layer(p, lambda q: q.rect(5 * T + 7, 5, 6, 5, WHITE), GOLD); p.dot(5 * T + 9, 7, K); p.dot(5 * T + 11, 7, K)
    p.rect(6 * T, 0, 2 * T, 5, SHADE); p.rect(6 * T, 0, 2 * T, 2, SEAM)

    # ---- wall: striped paper, a gold rail, wooden panels
    for i in range(5):
        x, y = i * T, T
        p.rect(x, y, T, T, PAPER)
        for k in (0, 10):
            p.rect(x + k, y, 5, T, STRIPE)
        p.rect(x, y, T, 2, WOOD[1]); p.rect(x, y + 2, T, 1, SEAM)
        p.rect(x, y + 17, T, 2, GOLD[1]); p.rect(x, y + 19, T, 1, WOOD[2])
        y = 2 * T
        p.rect(x, y, T, T, WOOD[1])
        p.rect(x + 3, y + 3, 14, 10, WOOD[2]); p.rect(x + 4, y + 4, 13, 9, WOOD[0]); p.rect(x + 4, y + 4, 12, 8, WOOD[1])
        p.rect(x, y, 1, 16, WOOD[2])
        p.rect(x, y + 16, T, 1, WOOD[0]); p.rect(x, y + 17, T, 3, WOOD[2])
    for i in range(3):
        p.art(i * T + 6, T + 8, ['a.a', 'aaa', '.a.'], {'a': LEAF})
    # once in a while the paper's coming off
    p.rect(3 * T + 8, T + 4, 7, 9, STRIPE); p.art(3 * T + 7, T + 4, ['.....kkk', '....kwkk', '...kww..', '..kwww..', '.kwww...', '.www....'], {'k': SEAM, 'w': LEAF})
    # a window: there's a house out there, with the light on
    x, y = 4 * T, T
    p.rect(x + 2, y + 3, 16, 15, K); p.rect(x + 3, y + 4, 14, 13, GOLD[1]); p.rect(x + 5, y + 6, 10, 9, NIGHT)
    p.ell(x + 10, y + 7, 4, 4, GOLD[0]); p.rect(x + 5, y + 13, 10, 2, BRICK); p.rect(x + 9, y + 6, 2, 9, GOLD[1])

    # ---- carpet
    p.rect(5 * T, T, 3 * T, 3 * T, RUG)
    for j in range(3):
        for i in range(3):
            x, y = (5 + i) * T, (1 + j) * T
            p.art(x + 7, y + 7, ['..aa..', '.aaaa.', 'aa..aa', 'aa..aa', '.aaaa.', '..aa..'], {'a': RUGL})
    p.d.rectangle([5 * T, T, 8 * T - 1, 4 * T - 1], outline=c(SEAM)); p.d.rectangle([5 * T + 2, T + 2, 8 * T - 3, 4 * T - 3], outline=c(GOLD[1]))

    # ---- past the walls: night, a brick here and there, and a line where the house ends
    def night(x, y, brick):
        p.rect(x, y, T, T, NIGHT)
        if brick:
            p.rect(x + 3, y + 5, 7, 1, BRICK); p.rect(x + 11, y + 10, 7, 1, BRICK)
    for i in range(5):
        night(i * T, 3 * T, True)
    night(4 * T, 5 * T, True); night(5 * T, 5 * T, False)
    p.rect(0, 3 * T + 18, T, 2, EDGE); p.rect(T, 3 * T, 2, T, EDGE); p.rect(3 * T - 2, 3 * T, 2, T, EDGE); p.rect(3 * T, 3 * T, T, 2, EDGE)

    # ---- things that stand on the floor, made the way the enemies are
    def put(cx, cy, *pieces):
        q = Pix(T, T)
        for draw, mat in pieces:
            layer(q, draw, mat)
        p.im.paste(q.im, (cx * T, cy * T))
        return cx * T, cy * T
    box = lambda x, y, w, h: lambda q: q.rect(x, y, w, h, WHITE)
    PURPLE, DARK = (LEAF, EDGE, STRIPE), (K, K, K)

    put(0, 4, (box(2, 2, 16, 6), WOOD), (box(2, 9, 16, 9), WOOD), (box(8, 2, 4, 8), GOLD))
    # the pillar: a newel post with a lamp on it, two cells high
    put(1, 4, (box(6, -2, 8, 15), WOOD), (box(3, 14, 14, 4), WOOD), (box(5, 11, 10, 3), GOLD))
    x, y = put(2, 4, (box(6, 12, 8, 12), WOOD), (box(4, 10, 12, 3), GOLD), (lambda q: q.ell(5, 1, 10, 10, WHITE), PURPLE))
    p.rect(x + 7, y + 3, 3, 2, WHITE)
    x, y = put(3, 4, (lambda q: q.ell(3, 5, 14, 14, WHITE), WOOD), (box(6, 3, 8, 4), WOOD), (box(5, 1, 10, 3), WOOD))
    p.line([(x + 12, y + 8), (x + 10, y + 11), (x + 13, y + 13), (x + 11, y + 16)], GOLD[1])
    x, y = put(4, 4, (box(2, 14, 15, 4), PURPLE), (box(4, 9, 13, 4), (RUGL, RUGL, RUG)), (box(2, 4, 14, 4), GOLD))
    for i, w in ((14, 11), (9, 9), (4, 10)):
        p.rect(x + 6, y + i + 1, w - 1, 2, WHITE)
    x, y = put(5, 4, (box(2, 9, 16, 9), WOOD), (box(2, 3, 16, 6), WOOD), (box(3, 3, 2, 15), GOLD), (box(15, 3, 2, 15), GOLD), (box(8, 7, 4, 5), GOLD))
    p.rect(x + 9, y + 9, 2, 2, K)
    put(6, 4, (box(2, 1, 16, 9), WOOD), (box(4, 3, 12, 6), DARK), (box(2, 10, 16, 8), WOOD), (box(3, 10, 2, 8), GOLD), (box(15, 10, 2, 8), GOLD))
    x, y = put(7, 4, (box(8, 11, 4, 7), WOOD), (box(2, 2, 16, 10), WOOD))
    p.rect(x + 5, y + 5, 10, 1, WOOD[2]); p.rect(x + 5, y + 8, 7, 1, WOOD[2])
    # Terraria's torch, burning the dark's colour
    for k in range(4):
        s = (0, 1, 0, -1)[k]
        x, y = put(k, 5, (box(8, 10, 4, 7), WOOD), (box(5, 16, 10, 2), GOLD), (lambda q: q.poly([(5, 8), (7, 4), (10 + s, 1), (12, 4), (14, 8), (12, 11), (7, 11)], WHITE), PURPLE))
        p.rect(x + 8, y + 7, 3, 3, WHITE); p.dot(x + 9 + s, y + 5, WHITE)
    # the door
    x, y = 6 * T, 5 * T
    p.rect(x, y, 2 * T, T, K)
    for i, a in ((0, 2), (1, 21)):
        layer(p, lambda q: q.rect(x + a, y + 1, 17, 18, WHITE), WOOD); layer(p, lambda q: q.rect(x + a + 4, y + 4, 9, 12, WHITE), WOOD)
        layer(p, lambda q: q.rect(x + (15 if i == 0 else 23), y + 9, 2, 3, WHITE), GOLD)
    return p


def room(sheet_im, rows, foes=(), zoom=3, hero=None):
    """The way TileSkin.cs puts a room together, to look at a tileset without the game."""
    H, W = len(rows), max(map(len, rows))
    at = lambda x, y: rows[y][x] if 0 <= y < H and 0 <= x < len(rows[y]) else '#'
    wall = lambda x, y: at(x, y) == '#'
    cell = lambda a, b: sheet_im.crop((a * T, b * T, a * T + T, b * T + T))
    out = Image.new('RGBA', (W * T, H * T), (14, 10, 30, 255))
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
    tileset(p, os.path.join(out, 'House.png'), 24)
    if len(sys.argv) > 1:
        F = os.path.join(HERE, '..', '..', 'DarkWorld', 'Foes') + '/'
        rows = ["####################", "####################", "####################", "###..t........t..###", "###...rrrrrrrr...###", "#..o..rrrrrrrr..o..#", "#.....rrrrrrrr.....#",
                "#..b..rrrrrrrr..p..#", "#.....rrrrrrrr..c..#", "####...........#####", "####..i.....B..#####", "####################"]
        room(p.im, rows, [(F + 'Clock.png', 0, 200, 132, False), (F + 'Chair.png', 0, 120, 165, False), (F + 'Mimic.png', 0, 290, 165, False), (F + 'Slime.png', 2, 110, 232, False), (F + 'Zombie.png', 2, 240, 235, False), (F + 'Eye.png', 0, 185, 205, False)]).save(sys.argv[1])
