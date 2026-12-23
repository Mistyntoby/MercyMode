"""The house chapter's tileset (DarkWorld/Tiles/House.png). The layout is the one every chapter's tileset has: see LAYOUT."""
import os, sys, random
from darkart import *

LAYOUT = """20 x 20 cells, 8 across:
row 0  0-3 floor; 4-5 floor with something on it (rare); 6-7 floor beside a wall's foot (in its shadow)
row 1  0-3 wall face, upper half; 4 the same with a window or picture (rare); 5-7 carpet, top row (corner, edge, corner)
row 2  0-3 wall face, lower half; 4 lower half under the window;              5-7 carpet, middle row
row 3  0 top of a wall, just above its face; 1 wall with floor to its left; 2 with floor to its right; 3 with floor above; 4 plain;  5-7 carpet, bottom row
row 4  0 crate; 1 pillar, lower half; 2 pillar, upper half; 3-4 two solid bits of furniture; 5 chest; 6 chest, open; 7 sign
row 5  0-3 light on a stand, four frames; 4-5 backdrop (what's past the walls, tiled); 6-7 door, shut: left, right"""
T = 20
INK = '#0c0818'


def tiles():
    p = Pix(T * 8, T * 6)
    r = random.Random(7)

    # ---- floor: giant polished planks, Terraria's wood at a Lightner's size, gone the colour of the dark
    F, FL, FD, SEAM = '#33225c', '#412d70', '#2a1b4e', '#1c1138'

    def floor(cx, cy, k):
        x, y = cx * T, cy * T
        p.rect(x, y, T, T, F)
        for j in range(2):
            p.rect(x, y + j * 10, T, 10, F if (j + k) % 2 else FD)
            p.rect(x, y + j * 10, T, 1, FL); p.rect(x, y + j * 10 + 9, T, 1, SEAM)
            e = (3 + k * 7 + j * 9) % 18
            p.rect(x + e, y + j * 10, 1, 10, SEAM); p.rect(x + e + 1, y + j * 10 + 1, 1, 8, FL)
            for _ in range(2):
                gx, gy = r.randrange(1, 13), r.randrange(3, 7)
                p.rect(x + gx, y + j * 10 + gy, r.randrange(3, 7), 1, SEAM if r.random() < .5 else FL)
            p.dot(x + (e + 3) % T, y + j * 10 + 2, '#7a5cc0'); p.dot(x + (e + 3) % T, y + j * 10 + 7, '#7a5cc0')
    for k in range(4):
        floor(k, 0, k)
    floor(4, 0, 1); floor(5, 0, 2)
    # a dropped button, a dropped key
    p.ell(4 * T + 7, 8, 7, 6, '#e8465f'); p.dot(4 * T + 9, 10, INK); p.dot(4 * T + 11, 10, INK); p.rect(4 * T + 8, 8, 4, 1, '#ff9aa8')
    p.art(5 * T + 5, 8, ['.aaa.......', 'a...aaaaaaa', 'a...a...a.a', '.aaa....b.b'], {'a': '#ffc93c', 'b': '#b87418'})
    for k in range(2):
        floor(6 + k, 0, k)
        p.im.alpha_composite(Image.new('RGBA', (T, 6), (12, 6, 30, 130)), ((6 + k) * T, 0))

    # ---- wall: wallpaper above, wainscot below, a gold rail between
    P1, P2, PL = '#5b2f8f', '#4d267c', '#a064e0'
    W, WL, WD, WS = '#a4603f', '#e09a62', '#6c3830', '#3f2030'
    G, GL = '#ffc93c', '#fff0a0'

    def upper(x, y, k):
        p.rect(x, y, T, T, P1)
        for i in range(0, T, 10):
            p.rect(x + i, y, 5, T, P2)
        # paper pattern: hearts and leaves, by turns
        a, b = (['a.a', 'aaa', '.a.'], ['.a.', 'aaa', '.a.'])
        p.art(x + 6, y + 6, a if k % 2 else b, {'a': PL}); p.art(x + 16, y + 13, b if k % 2 else a, {'a': PL})
        p.art(x + 16, y + 3, ['a'], {'a': PL}); p.art(x + 7, y + 15, ['a'], {'a': PL})
        p.rect(x, y, T, 2, W); p.rect(x, y, T, 1, WL); p.rect(x, y + 2, T, 1, '#2e1650')
        p.rect(x, y + 18, T, 2, G); p.rect(x, y + 18, T, 1, GL)

    def lower(x, y, k):
        p.rect(x, y, T, T, W); p.rect(x, y, T, 1, WS)
        p.rect(x, y, 1, 16, WL); p.rect(x + 19, y, 1, 16, WD)
        p.rect(x + 3, y + 3, 14, 10, WD); p.rect(x + 4, y + 4, 13, 9, WL); p.rect(x + 4, y + 4, 12, 8, W)
        if k % 2:
            p.art(x + 7, y + 6, ['..a..', '.aaa.', 'aaaaa', '.aaa.', '..a..'], {'a': WD})
        else:
            p.rect(x + 6, y + 6, 5, 1, WD); p.rect(x + 9, y + 9, 5, 1, WD)
        p.rect(x, y + 15, T, 4, WD); p.rect(x, y + 15, T, 1, WL); p.rect(x, y + 19, T, 1, WS)
    for k in range(4):
        upper(k * T, T, k); lower(k * T, 2 * T, k)
    # a window onto the Light World's sky
    upper(4 * T, T, 0); lower(4 * T, 2 * T, 1)
    p.rect(4 * T + 3, T + 3, 14, 14, G); p.rect(4 * T + 4, T + 4, 12, 12, '#18205c')
    p.rect(4 * T + 4, T + 11, 12, 5, '#2c3f9a'); p.ell(4 * T + 10, T + 5, 5, 5, '#fff4c8'); p.dot(4 * T + 6, T + 6, '#ffffff'); p.dot(4 * T + 8, T + 9, '#ffffff')
    p.rect(4 * T + 9, T + 4, 1, 12, G); p.rect(4 * T + 4, T + 10, 12, 1, G)

    # ---- carpet: nine pieces
    C, CL, CD = '#a81c50', '#d83a6c', '#7c1040'
    for j in range(3):
        for i in range(3):
            x, y = (5 + i) * T, (1 + j) * T
            p.rect(x, y, T, T, C)
            for a, b in ((5, 5), (15, 15)):
                p.art(x + a - 2, y + b - 2, ['..a..', '.a.a.', 'a...a', '.a.a.', '..a..'], {'a': CL})
            for a, b in ((15, 5), (5, 15)):
                p.rect(x + a, y + b, 1, 1, CD)
            for side, (bx, by, bw, bh, gx, gy, gw, gh) in {
                    'l': (0, 0, 3, T, 1, 0, 1, T), 'r': (17, 0, 3, T, 18, 0, 1, T), 't': (0, 0, T, 3, 0, 1, T, 1), 'b': (0, 16, T, 4, 0, 17, T, 1)}.items():
                if (side == 'l' and i == 0) or (side == 'r' and i == 2) or (side == 't' and j == 0) or (side == 'b' and j == 2):
                    p.rect(x + bx, y + by, bw, bh, CD); p.rect(x + gx, y + gy, gw, gh, G)
    # (gold lines meet at the corners instead of crossing)
    for i, x in ((0, 5 * T), (2, 7 * T + 18)):
        p.rect(x if i == 0 else x + 1, T, 1, 1, CD)

    # ---- tops of walls: Terraria's grey brick from above, nearly black, a lit edge where they end
    B, BL, BD, E, EL = '#17122c', '#241c42', '#0e0a1e', '#8a5cff', '#c8b0ff'
    def top(x, y):
        p.rect(x, y, T, T, B)
        for j in range(4):
            p.rect(x, y + j * 5 + 4, T, 1, BD)
            p.rect(x + (4 if j % 2 else 14), y + j * 5, 1, 5, BD); p.rect(x + (5 if j % 2 else 15), y + j * 5, 5, 1, BL)
    for i in range(5):
        top(i * T, 3 * T)
    p.rect(0, 3 * T + 17, T, 3, E); p.rect(0, 3 * T + 17, T, 1, EL)
    p.rect(T, 3 * T, 3, T, E); p.rect(T, 3 * T, 1, T, EL)
    p.rect(3 * T - 3, 3 * T, 3, T, E); p.rect(3 * T - 1, 3 * T, 1, T, EL)
    p.rect(3 * T, 3 * T, T, 3, E); p.rect(3 * T, 3 * T, T, 1, EL)

    # ---- things that stand on the floor (drawn alone, outlined, on nothing)
    def put(cx, cy, draw, line=True):
        q = Pix(T, T); draw(q)
        if line:
            q.outline(INK)
        p.im.paste(q.im, (cx * T, cy * T))

    def crate(q):
        q.rect(2, 2, 16, 16, W); q.rect(2, 2, 16, 5, WL); q.rect(2, 7, 16, 1, WS); q.rect(2, 8, 2, 10, WL); q.rect(16, 8, 2, 10, WD); q.rect(2, 16, 16, 2, WD)
        q.line([(5, 9), (14, 15)], WD, 2); q.rect(8, 2, 4, 6, G); q.rect(8, 2, 4, 1, GL)
    put(0, 4, crate)
    def low(q):
        q.rect(6, 0, 8, 12, W); q.rect(6, 0, 2, 12, WL); q.rect(12, 0, 2, 12, WD); q.rect(4, 11, 12, 3, G); q.rect(4, 11, 12, 1, GL); q.rect(3, 14, 14, 4, W); q.rect(3, 14, 14, 1, WL); q.rect(3, 17, 14, 1, WS)
    put(1, 4, low)
    def high(q):
        q.ell(5, 1, 10, 9, '#8a5cff'); q.rect(7, 3, 3, 2, '#e4d8ff'); q.rect(4, 10, 12, 3, G); q.rect(4, 10, 12, 1, GL); q.rect(6, 13, 8, 7, W); q.rect(6, 13, 2, 7, WL); q.rect(12, 13, 2, 7, WD)
    put(2, 4, high)
    p.rect(2 * T + 5, 5 * T - 1, 1, 1, INK); p.rect(2 * T + 14, 5 * T - 1, 1, 1, INK); p.rect(2 * T + 6, 5 * T - 1, 8, 1, W)
    def pot(q):   # Terraria's clay pot, mended with gold
        q.ell(3, 5, 14, 14, '#b05a48'); q.rect(6, 1, 8, 5, '#b05a48'); q.rect(5, 1, 10, 2, '#e08a6a'); q.ell(5, 7, 5, 6, '#e08a6a'); q.rect(5, 16, 10, 2, '#74322e'); q.line([(11, 5), (13, 9), (11, 12), (14, 16)], G)
    put(3, 4, pot)
    def books(q):
        for i, (col, lit, w, x) in enumerate((('#3f6cff', '#8cb0ff', 14, 3), ('#e0345c', '#ff8aa0', 12, 5), ('#2fb88a', '#90f0c8', 14, 2))):
            y = 13 - i * 5; q.rect(x, y, w, 5, col); q.rect(x, y, w, 1, lit); q.rect(x + 2, y + 2, w - 2, 2, '#fff4dc')
    put(4, 4, books)
    def box(q):
        q.rect(2, 8, 16, 10, W); q.rect(2, 8, 16, 1, WL); q.rect(2, 16, 16, 2, WD); q.poly([(2, 7), (4, 3), (15, 3), (17, 7)], WL); q.rect(2, 7, 16, 1, WS); q.rect(8, 3, 4, 15, '#8088a8'); q.rect(8, 3, 1, 15, '#cdd6ee'); q.rect(8, 8, 4, 4, G); q.rect(9, 9, 2, 2, INK)
    put(5, 4, box)
    def opened(q):
        q.rect(2, 1, 16, 7, WD); q.rect(3, 2, 14, 6, '#1a0e24'); q.rect(2, 8, 16, 10, W); q.rect(2, 8, 16, 1, WL); q.rect(2, 16, 16, 2, WD); q.rect(8, 9, 4, 9, '#8088a8'); q.rect(8, 9, 1, 9, '#cdd6ee')
    put(6, 4, opened)
    def sign(q):
        q.rect(9, 11, 2, 7, W); q.rect(2, 2, 16, 10, W); q.rect(2, 2, 16, 1, WL); q.rect(2, 11, 16, 1, WD); q.rect(4, 5, 12, 1, WS); q.rect(4, 8, 8, 1, WS)
    put(7, 4, sign)
    # Terraria's torch, burning the dark's colour
    for k in range(4):
        def torch(q, k=k):
            q.rect(9, 10, 2, 8, W); q.rect(9, 10, 1, 8, WL); q.rect(6, 17, 8, 2, G); q.rect(7, 9, 6, 2, G)
            s = (0, 1, 0, -1)[k]
            q.poly([(6, 9), (7, 5), (10 + s, 1), (13, 5), (13, 9)], '#5a35e0'); q.poly([(8, 9), (9, 5), (10 + s, 3), (11, 6), (12, 9)], '#a98cff'); q.rect(9, 7, 2, 2, '#ffffff')
        put(k, 5, torch)
    # past the walls: rafters in the dark
    for k in (4, 5):
        x, y = k * T, 5 * T
        p.rect(x, y, T, T, '#0a0716'); p.rect(x, y + (4 if k == 4 else 14), T, 1, '#15102a'); p.rect(x + (6 if k == 4 else 15), y, 1, T, '#15102a')
    for k, x in ((0, 6 * T), (1, 7 * T)):
        y = 5 * T
        p.rect(x, y, T, T, WS); p.rect(x + (2 if k == 0 else 0), y + 2, 18, 18, W); p.rect(x + (2 if k == 0 else 0), y + 2, 18, 1, WL)
        p.rect(x + (5 if k == 0 else 3), y + 5, 12, 11, WD); p.rect(x + (6 if k == 0 else 4), y + 6, 10, 9, W)
        p.ell(x + (15 if k == 0 else 1), y + 9, 4, 4, G)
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
                    put(cell(4 if x % 7 == 3 else n % 4, 2), x, y)
                elif not wall(x, y + 2) and wall(x, y + 1):
                    put(cell(4 if x % 7 == 3 else n % 4, 1), x, y)
                else:
                    put(cell(4, 3), x, y)
                    face = lambda a, b: wall(a, b) and (not wall(a, b + 1) or not wall(a, b + 2))
                    if face(x, y + 1): put(crop(cell(0, 3), 0, 17, 20, 3), x, y)
                    if not wall(x, y - 1): put(crop(cell(3, 3), 0, 0, 20, 3), x, y)
                    if not wall(x - 1, y) or face(x - 1, y): put(crop(cell(1, 3), 0, 0, 3, 20), x, y)
                    if not wall(x + 1, y) or face(x + 1, y): put(crop(cell(2, 3), 17, 0, 3, 20), x, y)
                continue
            if ch == 'r' or ch == 'P':
                rug = lambda a, b: at(a, b) in 'rP'
                i = 5 if not rug(x - 1, y) else 7 if not rug(x + 1, y) else 6
                j = 1 if not rug(x, y - 1) else 3 if not rug(x, y + 1) else 2
                put(cell(i, j), x, y)
            else:
                put(cell(6 + n % 2, 0) if wall(x, y - 1) else cell(4 + n % 2 if n % 23 == 5 else n % 4, 0), x, y)
            if ch in 'Bbpot'.replace('o', '') + 'cit':
                later.append((x, y, cell(*{'B': (0, 4), 'b': (4, 4), 'p': (3, 4), 'c': (5, 4), 'i': (7, 4), 't': (0, 5)}[ch])))
            if ch == 'o':
                later.append((x, y - 1, cell(2, 4))); later.append((x, y, cell(1, 4)))
    for x, y, im in later:
        put(im, x, y)
    glow = Image.new('RGBA', out.size, (0, 0, 0, 0))
    for x, y, im in later:
        if im.tobytes() == cell(0, 5).tobytes():
            for rad, a in ((34, 22), (22, 26), (12, 30)):
                g = Image.new('RGBA', out.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse([x * T + 10 - rad, y * T + 6 - rad, x * T + 10 + rad, y * T + 6 + rad], fill=(150, 110, 255, a)); glow = Image.alpha_composite(glow, g)
    out = Image.alpha_composite(out, glow)
    for path, frame, fx, fy, flip in foes:
        s = Image.open(path).convert('RGBA'); h = s.height // 4
        s = s.crop((0, frame * h, s.width, frame * h + h)).resize((s.width // 2, h // 2), 0)
        if flip: s = s.transpose(0)
        ImageDraw.Draw(out).rectangle([fx - 9, fy - 2, fx + 9, fy + 1], fill=(14, 8, 30, 255))
        out.alpha_composite(s, (int(fx - s.width / 2), int(fy - s.height)))
    return out.resize((out.width * zoom, out.height * zoom), 0)


def crop(im, x, y, w, h):
    o = Image.new('RGBA', im.size, CLEAR); o.paste(im.crop((x, y, x + w, y + h)), (x, y)); return o


HERE = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    out = os.path.join(HERE, '..', '..', 'DarkWorld', 'Tiles'); os.makedirs(out, exist_ok=True)
    p = tiles()
    p.im.resize((p.w * 2, p.h * 2), 0).save(os.path.join(out, 'House.png'))
    if len(sys.argv) > 1:
        F = os.path.join(HERE, '..', '..', 'DarkWorld', 'Foes') + '/'
        rows = ["####################", "####################", "####################", "###..t........t..###", "###...rrrrrrrr...###", "#..o..rrrrrrrr..o..#", "#.....rrrrrrrr.....#",
                "#..b..rrrrrrrr..p..#", "#.....rrrrrrrr..c..#", "####...........#####", "####..i.....B..#####", "####################"]
        room(p.im, rows, [(F + 'Clock.png', 0, 200, 132, False), (F + 'Chair.png', 0, 134, 150, True), (F + 'Chest.png', 0, 268, 150, False), (F + 'Slime.png', 0, 110, 205, True), (F + 'Zombie.png', 0, 262, 200, False), (F + 'Eye.png', 0, 210, 190, False)]).save(sys.argv[1])
