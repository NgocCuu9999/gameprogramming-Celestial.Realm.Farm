"""Các dáng cây. Mỗi hàm dựng một họ cây từ tham số, nên mỗi linh dược có hình riêng mà vẫn cùng một nét vẽ."""
import math

from pixel import Canvas, ramp

G = dict(fresh='57A63C', deep='2F7F43', sea='2B8573', olive='86963A', pine='1F6350', lime='A2C63C', mist='86AE98',
         ice='7FC3D2', plum='6C4687', wine='9C3B49', rust='B9662F', gold='CFA437', night='34406F', ink='3E4A58',
         jade='46B68A', moss='6C8A3B')
C = dict(white='EEEAE0', cream='F5E2B4', gold='F2B93B', amber='E9912E', orange='EA6A2C', red='D8392F', crimson='A9243C',
         pink='F28FAE', rose='DC557F', magenta='C044A0', violet='8655C6', purple='6440A4', indigo='4A54BE', blue='3E83DA',
         sky='72C8EE', cyan='4CD0CC', teal='2BA092', jade='52CC9F', lime='A9D94E', black='453D55', silver='BCC7D4',
         brown='8E5C35', ivory='E9D9B0', lemon='F7E35A', coral='F47A63', blood='7E1A2B')
WOOD = '8A5B38'


def G_(name):
    return G.get(name) or C.get(name, name)


def C_(name):
    return C.get(name) or G.get(name, name)


# ---- pieces shared by several families
def tuft(c, leaf, n=9, long=34, wide=4.6, spread=78, x=48, y=87, cut=0., droop=.34, front=True, tone=0.):
    leaf = G_(leaf)
    order = sorted(range(n), key=lambda i: -abs(i - (n - 1) / 2))
    for i in order:
        a = -spread + 2 * spread * i / (n - 1) + c.vary(4)
        up = 1 - abs(a) / 150
        c.leaf(x + a * .05, y - 1, a, long * (.82 + .3 * up) + c.vary(2.5), wide, leaf, droop, -.06 + tone, cut=cut)
    if front:
        for a in (-62, 58, -34, 30, 2):
            c.leaf(x + a * .06, y + 1, a + c.vary(5), long * .62, wide * 1.02, leaf, droop + .12, .08 + tone, cut=cut)


def stem(c, x0, y0, x1, y1, colour='fresh', width=1.5, bend=0.):
    mx, my = (x0 + x1) / 2 + bend, (y0 + y1) / 2
    c.stroke([(x0, y0), (mx, my), (x1, y1)], width, G_(colour), 'stem')


def daisy(c, x, y, r, petal, heart='gold', n=8, wide=.36, squash=.92, rows=1, turn=None, core=.33, shape='petal', line='soft',
          tip=0.):
    petal, heart = C_(petal), C_(heart)
    turn = c.vary(180) if turn is None else turn
    with c.group(petal):
        for row in range(rows):
            reach = r * (1 - .25 * row)
            count = max(4, n - row)
            for k in sorted(range(count), key=lambda k: math.sin(math.radians(turn + 360 / count * (k + .5 * row)))):
                a = math.radians(turn + 360 / count * (k + .5 * row))
                dx, dy = math.cos(a), math.sin(a) * squash
                light = -.10 * dx - .13 * dy + .06 * row
                c.stroke([(x + dx * r * .12, y + dy * r * .12), (x + dx * reach * .56, y + dy * reach * .56),
                          (x + dx * reach, y + dy * reach)], reach * wide, petal, shape, .10 + light, 0, line, tip=tip)
    if core:
        c.ball(x, y, r * core, r * core * squash, heart, gloss=r > 8, line='soft')


def bells(c, x, y, r, colour, lean=0., heart='lemon'):
    a = math.radians(lean)
    dx, dy = math.sin(a), math.cos(a)
    c.stroke([(x, y), (x + dx * r, y + dy * r), (x + dx * r * 1.9, y + dy * r * 1.9)], r * .92, C_(colour), 'bell', .06)
    ex, ey = x + dx * r * 1.92, y + dy * r * 1.92
    c.ball(ex, ey, r * .82, r * .30, C_(colour), -lean, -.26, False, None)
    c.dots([(ex, ey + 1), (ex + 1, ey + 1)], C_(heart), 5)


def spike(c, x0, y0, x1, y1, r, colour, n=9, columns=3):
    with c.group(C_(colour)):
        for k in range(n):
            t = k / (n - 1)
            size = r * (1 - .62 * t)
            x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            for j in range(columns if t < .85 else 1):
                off = (j - (columns - 1) / 2) * size * 1.05 if t < .85 else 0
                c.ball(x + off, y + abs(off) * .28 + c.vary(.5), size * .74, size * .74, C_(colour),
                       tone=.05 - .05 * off / max(1, r) + .10 * t, gloss=False, line='soft')


def cluster(c, x, y, r, colour, n=16, size=2.6, heart=None, squash=1.):
    """A round head made of many small florets."""
    with c.group(C_(colour)):
        for k in range(n):
            d = math.sqrt((k + .5) / n)
            a = k * 2.39996
            px, py = x + math.cos(a) * d * r, y + math.sin(a) * d * r * squash
            c.ball(px, py, size, size, C_(colour), tone=-.12 * (px - x) / r - .15 * (py - y) / r, gloss=False, line='soft')
            if heart:
                c.dots([(px, py)], C_(heart), 5)


def foliage(c, x, y, rx, ry, colour, n=26, size=4.2, tone=0.):
    with c.group(G_(colour)):
        for k in range(n):
            d = math.sqrt((k + .6) / n)
            a = k * 2.39996 + 1
            px, py = x + math.cos(a) * d * rx, y + math.sin(a) * d * ry
            light = -.16 * (px - x) / rx - .24 * (py - y) / ry + tone
            c.ball(px, py, size * (1.12 - .25 * d), size * .86, G_(colour), c.vary(30), light, False, 'soft', flat=.25)


def fruit(c, x, y, r, colour, leaf=None, long=1.):
    c.ball(x, y, r, r * long, C_(colour))
    if leaf:
        c.leaf(x, y - r * long, 38, r * 1.3, r * .42, G_(leaf), 0)


# ---- families
def herb(c, leaf='fresh', flower=None, kind='daisy', heads=3, r=11, wide=4.6, n=9, long=33, heart='gold', petals=8,
         cut=0., stalk=None, spread=78, droop=.34, rows=1, berry=None, size=3.1):
    """Bụi lá mọc sát đất với vài cành hoa."""
    spots = {1: [(48, 24)], 2: [(36, 27), (61, 21)], 3: [(47, 18), (28, 33), (69, 32)],
             4: [(41, 17), (60, 22), (25, 36), (72, 38)],
             5: [(48, 15), (30, 25), (67, 24), (20, 42), (77, 42)],
             7: [(48, 13), (32, 19), (64, 19), (21, 32), (75, 32), (40, 32), (57, 33)]}[heads] if flower else []
    tuft(c, leaf, n, long, wide, spread, cut=cut, droop=droop, front=False)
    for x, y in spots:
        stem(c, 48 + (x - 48) * .12, 84, x, y + 3, stalk or leaf, 1.5, (x - 48) * .18)
    for a in (-62, 58, -34, 30, 2):
        c.leaf(48 + a * .06, 88, a + c.vary(5), long * .62, wide * 1.02, G_(leaf), droop + .12, .08, cut=cut)
    for x, y in sorted(spots, key=lambda s: s[1]):
        x, y = x + c.vary(1.5), y + c.vary(1.5)
        if kind == 'daisy':
            daisy(c, x, y, r, flower, heart, petals, rows=rows)
        elif kind == 'star':
            daisy(c, x, y, r, flower, heart, petals, .30, shape='leaf', core=.24, rows=rows)
        elif kind == 'bell':
            bells(c, x, y - r * .5, r * .72, flower, (x - 48) * .7, heart)
        elif kind == 'ball':
            cluster(c, x, y, r, flower, 17, r * .27, heart)
        elif kind == 'orb':
            c.ball(x, y, r * .62, None, C_(flower))
        elif kind == 'spike':
            spike(c, x, y + 20, x + (x - 48) * .12, y - 9, r * .52, flower)
        elif kind == 'puff':
            puff(c, x, y, r, flower)
        elif kind == 'flame':
            flame(c, x, y + r, r * .8, r * 2.3, flower, heart)
        elif kind == 'trumpet':
            lily(c, x, y, r, flower, heart, turn=(x - 48) * 2)
    if berry:
        for x, y in ((37, 74), (58, 77), (48, 69), (68, 70), (27, 72)):
            x, y = x + c.vary(2), y + c.vary(2)
            c.ball(x, y, size, size * 1.12, C_(berry))
            if size > 4:
                c.dots([(x + dx, y + dy) for dx, dy in ((-2, 1), (1, -1), (2, 2), (0, 3))], 'cream' and C_('lemon'), 4)
                c.leaf(x, y - size * .8, 70, 4, 1.6, G_(leaf), 0, .1, 0, line='soft')
                c.leaf(x, y - size * .8, -70, 4, 1.6, G_(leaf), 0, .1, 0, line='soft')


def puff(c, x, y, r, colour):
    with c.group(C_(colour)):
        c.ball(x, y, r * .95, None, C_(colour), tone=-.05, gloss=False, line=None, flat=.6)
        for k in range(22):
            a = k * 2 * math.pi / 22
            c.lines([((x + math.cos(a) * r * .25, y + math.sin(a) * r * .25), (x + math.cos(a) * r * .92, y + math.sin(a) * r * .92))],
                    C_(colour), 5 if k % 2 else 2)
            c.dots([(x + math.cos(a) * r, y + math.sin(a) * r)], C_(colour), -5)
    c.ball(x, y, r * .22, None, WOOD, gloss=False, line=None)


def lily(c, x, y, r, colour, heart='lemon', turn=0., n=6, wide=.40, spots=None):
    colour = C_(colour)
    with c.group(colour):
        for layer in (0, 1):
            for k in range(n // 2):
                a = math.radians(turn - 90 + 360 / n * (2 * k + layer))
                dx, dy = math.cos(a), math.sin(a) * .9
                c.stroke([(x, y), (x + dx * r * .6, y + dy * r * .6), (x + dx * r - dy * r * .12, y + dy * r + r * .10)], r * wide,
                         colour, 'leaf', .08 + .07 * layer - .08 * dx - .10 * dy, .10, 'soft', tip=.18)
                if spots:
                    c.dots([(x + dx * r * q + j, y + dy * r * q) for q, j in ((.35, 1), (.45, -1), (.55, 0))], C_(spots), 1)
    for k in range(5):
        a = math.radians(turn + 72 * k + 20)
        ex, ey = x + math.cos(a) * r * .42, y + math.sin(a) * r * .40 + 1
        c.lines([((x, y), (ex, ey))], C_('cream'), 4)
        c.dots([(ex, ey), (ex + 1, ey)], C_(heart), 5 if heart != 'brown' else 1)
    c.ball(x, y, max(1.4, r * .13), None, C_('lime'), gloss=False, line=None)


def flame(c, x, y, r, long, colour='red', heart='gold'):
    """Ngọn lửa ba lớp, chân ở (x, y)."""
    colour, heart = C_(colour), C_(heart)
    with c.group(colour):
        for dx, s, k in ((-.52, .62, -.5), (.55, .66, .5), (0, 1, .12)):
            c.stroke([(x + dx * r * .7, y), (x + dx * r * 1.5, y - long * s * .5), (x + k * r * .7, y - long * s)], r * .62 * s + r * .16,
                     colour, 'flame', -.02, 0, 'soft', tip=.25)
    for dx, s in ((-.30, .42), (.32, .45), (0, .70)):
        c.stroke([(x + dx * r * .6, y - r * .1), (x + dx * r, y - long * s * .5), (x + dx * r * .3, y - long * s)], r * .42 * s + r * .08,
                 heart, 'flame', .02, 0, None, tip=.2)
    c.stroke([(x, y - r * .1), (x, y - long * .2), (x + r * .05, y - long * .40)], r * .20, C_('cream'), 'flame', .2, 0, None)


def bloom(c, leaf='fresh', flower='red', kind='peony', heart='gold', r=24, n=8, rows=3, x=48, y=35, leaves=4, accent=None, wide=None,
          stalk=None, spots=None):
    """Một bông lớn trên cành có lá."""
    leaf = G_(leaf)
    stem(c, 48, 87, x, y + r * (.1 if kind == 'lycoris' else .4), stalk or leaf, 2.1, c.vary(4))
    pairs = [(-68, 30), (66, 29), (-38, 27), (40, 26), (-85, 21), (84, 20)][:leaves]
    for a, long in pairs:
        c.leaf(48, 80 if abs(a) > 60 else 74, a, long, 6.2, leaf, .28)
    flower = C_(flower)
    if kind == 'peony':
        for row in range(rows + 1):
            reach = r * (1 - .23 * row)
            count = n - row
            with c.group(flower):
                for k in sorted(range(count), key=lambda k: math.sin(6.283 * (k + .5 * row) / count + .4)):
                    a = 6.283 * (k + .5 * row) / count + .4
                    dx, dy = math.cos(a), math.sin(a) * .9
                    c.stroke([(x, y), (x + dx * reach * .5, y + dy * reach * .5), (x + dx * reach, y + dy * reach)], reach * (.44 + .03 * row),
                             flower, 'petal', .02 + .05 * row - .10 * dx - .14 * dy, 0, 'soft', tip=.12)
        cluster(c, x, y, r * .17, heart, 8, 1.7)
    elif kind == 'rose':
        daisy(c, x, y, r, flower, heart, 6, .56, .92, 1, 15, 0)
        daisy(c, x, y + 1, r * .74, flower, heart, 5, .60, .92, 1, 50, 0)
        for k, s in enumerate((.50, .37, .25, .13)):
            c.ball(x + (1 if k % 2 else -1) * r * .05, y - r * .02 * k, r * s, r * s * .92, flower, tone=-.10 + .10 * k, gloss=False,
                   line='soft')
        c.dots([(x, y - 1)], flower, 0)
    elif kind == 'mum':
        for row in range(rows):
            daisy(c, x, y, r * (1 - .22 * row), flower, heart, n * 2 - row * 2, .17, .92, 1, row * 9, 0)
        cluster(c, x, y, r * .20, accent or heart, 9, 1.6)
    elif kind == 'sun':
        daisy(c, x, y, r, flower, heart, 15, .19, .95, 2, 0, 0)
        c.ball(x, y, r * .50, r * .48, C_(heart), gloss=False, pattern=lambda u, v, z: .10 * (((u * 9).astype(int) + (v * 9).astype(int)) % 2)
               - .16 * (u * u + v * v > .55))
    elif kind == 'lily':
        lily(c, x, y, r, flower, heart, 0, 6, wide or .40, spots)
    elif kind == 'star':
        daisy(c, x, y, r, flower, heart, n, wide or .28, .95, rows, -90, .17, 'leaf', tip=.2)
    elif kind == 'poppy':
        daisy(c, x, y, r, flower, heart, 4, .72, .9, 1, 45, 0)
        c.ball(x, y, r * .25, None, C_(heart), gloss=False)
        for k in range(12):
            a = 6.283 * k / 12
            c.dots([(x + math.cos(a) * r * .38, y + math.sin(a) * r * .35)], C_(accent or 'lemon'), 5)
    elif kind == 'tulip':
        for dx, tone in ((-.52, -.02), (.52, -.10), (0, .10)):
            c.stroke([(x, y + r * .75), (x + dx * r * .95, y + r * .05), (x + dx * r * .72, y - r * .85)], r * .46, flower, 'leaf', tone, .05,
                     'soft' if dx == 0 else 'hard')
    elif kind == 'lycoris':
        for k in range(11):
            a = math.radians(-180 + 18 * k)
            dx, dy = math.cos(a), math.sin(a)
            c.stroke([(x, y + 4), (x + dx * r * .70, y + dy * r * .86), (x + dx * r * 1.10, y + dy * r * .50 + 2),
                      (x + dx * r * .92, y + dy * r * .16 + 6)], 2.4, flower, 'leaf', .06, 0, 'soft')
        for k in range(8):
            a = math.radians(-168 + 22 * k)
            ex, ey = x + math.cos(a) * r * 1.30, y + math.sin(a) * r * 1.12 - 1
            c.lines([((x, y + 3), (x + math.cos(a) * r * .8, y + math.sin(a) * r)), ((x + math.cos(a) * r * .8, y + math.sin(a) * r), (ex, ey))],
                    flower, -4)
            c.dots([(ex, ey), (ex + 1, ey), (ex, ey - 1)], C_(heart), -5)
    elif kind == 'orchid':
        butterfly(c, x, y, r, flower, heart, accent)
    elif kind == 'hydrangea':
        cluster(c, x, y + 2, r, flower, 34, r * .19, heart, .84)
    elif kind == 'protea':
        for row in range(3):
            for k in range(9 - row):
                a = math.radians(-90 + (k - (8 - row) / 2) * (21 - row * 4))
                dx, dy = math.cos(a), math.sin(a)
                s = r * (1.15 - .16 * row)
                c.stroke([(x, y + r * .55), (x + dx * s * .55, y + r * .55 + dy * s * .6), (x + dx * s, y + r * .55 + dy * s * 1.25)], r * .17, flower,
                         'leaf', -.06 + .07 * row, .10, 'hard' if row == 0 else 'soft', tip=.15)
        cluster(c, x, y + r * .05, r * .46, heart, 18, 2.2)
    elif kind == 'eye':
        daisy(c, x, y, r, flower, heart, n, .34, .92, 2, 0, 0, 'leaf')
        c.ball(x, y, r * .44, None, C_('white'), gloss=False)
        c.ball(x + 1, y, r * .27, None, C_(heart), gloss=False, line='soft')
        c.ball(x + 1, y, r * .13, r * .24, '20182A', gloss=False, line=None)
        c.dots([(x - 2, y - 3), (x - 1, y - 3), (x - 2, y - 2)], C_('white'), 5)
    elif kind == 'skull':
        daisy(c, x, y, r, flower, heart, n, .34, .92, 2, 10, 0, 'leaf')
        c.ball(x, y + r * .30, r * .26, r * .20, C_('ivory'), gloss=False)
        c.ball(x, y - 1, r * .40, r * .36, C_('ivory'))
        for sx in (-1, 1):
            c.ball(x + sx * r * .16, y + .5, r * .11, r * .12, C_(heart), gloss=False, line=None)
        c.lines([((x - 2, y + r * .33), (x - 2, y + r * .42)), ((x + 2, y + r * .33), (x + 2, y + r * .42)), ((x, y + r * .33), (x, y + r * .42))],
                C_('brown'), 0)


def butterfly(c, x, y, r, colour, heart='gold', lip=None, spots=None):
    colour = C_(colour)
    with c.group(colour):
        c.leaf(x, y, 0, r * .95, r * .30, colour, 0, .06, .08, 'petal', 'soft')
        for s in (-1, 1):
            c.leaf(x, y, s * 142, r * .95, r * .27, colour, 0, -.02, .08, 'petal', 'soft')
        for s in (-1, 1):
            c.stroke([(x, y), (x + s * r * .55, y - r * .16), (x + s * r * 1.02, y - r * .18)], r * .50, colour, 'petal', .10 - .05 * s, .10, 'soft')
    c.leaf(x, y, 180, r * .52, r * .21, C_(lip or 'magenta'), 0, .04, 0, 'petal', 'soft')
    c.ball(x, y - 1, max(1.6, r * .13), None, C_(heart), gloss=False, line=None)


def orchid(c, leaf='deep', flower='pink', heart='gold', lip='magenta', heads=4, r=10, spots=None):
    leaf = G_(leaf)
    for a, long in ((-76, 32), (74, 31), (-52, 34), (50, 33), (-24, 24), (22, 24)):
        c.leaf(48, 87, a, long, 5.4, leaf, .5)
    path = [(48, 84), (44, 54), (50, 28), (72, 16)]
    c.stroke(path, 1.5, leaf, 'stem')
    for x, y in [(72, 20), (56, 28), (45, 43), (33, 27), (62, 47)][:heads]:
        c.lines([((47, y + 6), (x, y))], leaf, -2)
        butterfly(c, x, y, r + c.vary(.6), flower, heart, lip)


def lotus(c, flower='pink', heart='gold', r=29, pad='sea', rows=3, y=52, tips=None, seeds=False, wide=.27):
    """Đài sen nhìn nghiêng trên hai lá tròn."""
    pad = G_(pad)
    stem(c, 48, 90, 48, y + 14, 'pine', 2.2)
    for x, py, rx, turn in ((23, 77, 20, -7), (73, 78, 20, 6)):
        c.ball(x, py, rx, 8.6, pad, turn, .02, False, flat=.3, pattern=lambda u, v, z: .10 * (abs(v) < .10) + .07 * (abs(u - v * .7) < .07) -
               .10 * (u * u + v * v > .80))
    flower = C_(flower)
    x, base = 48, y + 15
    sets = [[(-46, 1.02), (46, 1.02), (-22, 1.14), (22, 1.14), (0, 1.2)], [(-74, .96), (74, .96), (-36, .98), (36, .98), (-12, .98), (12, .98)],
            [(-92, .84), (92, .84), (-60, .82), (60, .82), (-30, .74), (30, .74), (0, .68)]][-rows:]
    for row, petals in enumerate(sets):
        if row == len(sets) - 1:
            for k in range(9):
                a = math.radians(-90 + (k - 4) * 13)
                c.lines([((x, base - r * .5), (x + math.cos(a) * r * .48, base - r * .32 + math.sin(a) * r * .62))], C_(heart), 4)
            cluster(c, x, base - r * .70, r * .22, heart, 9, 2.1)
        for a, s in petals:
            c.leaf(x + a * .05, base, a, r * s * 1.12, r * wide, C_(tips) if tips and row == 0 else flower, -.10 if abs(a) > 50 else 0,
                   -.07 + .08 * row, .09, 'petal' if row else 'leaf', tip=.10)


def fungus(c, kind='fan', cap='red', stalk='brown', rim='gold', spots=None, heads=3, r=20, grass='moss', face=None):
    """Nấm và linh chi."""
    cap, stalk = C_(cap), C_(stalk)
    if kind == 'fan':
        spots_ = [(45, 34, r * 1.38, r * .74, -8), (72, 56, r * .84, r * .46, 8), (24, 64, r * .60, r * .36, -14)][:heads]
        for x, y, rx, ry, turn in spots_:
            c.stroke([(48 + (x - 48) * .30, 88), (48 + (x - 48) * .42, (y + 88) / 2 + 6), (x + 2, y)], 4.6 if rx > 20 else 3.1, stalk, 'stem', -.04)
        for x, y, rx, ry, turn in reversed(spots_):
            c.ball(x, y + 2, rx, ry, C_(rim), turn, -.05, False)
            c.ball(x, y - .5, rx * .97, ry * .90, cap, turn, .02, True, None,
                   pattern=lambda u, v, z: .13 * ((((u * u + (v - .5) ** 2) ** .5 * 6.2) % 1) > .62) + .05)
    elif kind == 'toad':
        places = {1: [(48, 40, 1)], 2: [(42, 38, 1), (68, 60, .62)], 3: [(46, 32, .92), (71, 55, .66), (25, 60, .56)],
                  5: [(47, 26, .60), (30, 40, .52), (66, 41, .54), (20, 59, .42), (78, 60, .42)]}[heads]
        for x, y, s in places:
            c.stroke([(48 + (x - 48) * .5, 88), (48 + (x - 48) * .72, (y + 88) / 2), (x, y)], r * .24 * s + 1.4, stalk, 'even', .12)
        for x, y, s in reversed(places):
            rx, ry = r * 1.18 * s, r * .92 * s
            c.ball(x, y + ry * .24, rx * .92, ry * .34, C_(rim), 0, -.06, False)
            dome(c, x, y + ry * .24, rx, ry, cap, spots)
            if face:
                for sx in (-1, 1):
                    c.ball(x + sx * rx * .36, y - ry * .18, rx * .17, ry * .22, C_(face), sx * 20, gloss=False, line='soft')
                    c.dots([(x + sx * rx * .36, y - ry * .14)], '20182A', 0)
                c.stroke([(x - rx * .34, y + ry * .06), (x, y + ry * .16), (x + rx * .34, y + ry * .06)], 1.3, C_(face), 'even', 0, 0, 'soft')
    elif kind == 'shelf':
        for k, (x, y, rx) in enumerate(((60, 26, 17), (36, 36, 20), (62, 48, 22), (33, 60, 23), (62, 72, 21))):
            c.ball(x, y, rx, rx * .42, C_(rim), 5 - 10 * (k % 2), -.04, False)
            c.ball(x, y - 1, rx * .93, rx * .33, cap, 5 - 10 * (k % 2), .02, False, None,
                   pattern=lambda u, v, z: .17 * (((u * u + (v - .6) ** 2) ** .5 * 5 % 1) > .55))
    elif kind == 'frill':
        for ring, (n, d) in enumerate(((11, 27), (9, 18), (6, 9), (1, 0))):
            for k in range(n):
                a = 6.283 * k / n + ring * .4
                c.ball(48 + math.cos(a) * d, 62 + math.sin(a) * d * .68, 8.5 - ring * .6, 6.2, cap, math.degrees(a), -.10 + .08 * ring, False, 'soft',
                       flat=.4)
    elif kind == 'coral':
        for a in (-52, -34, -15, 4, 22, 40, 58):
            ex, ey = 48 + math.sin(math.radians(a)) * 38, 88 - math.cos(math.radians(a)) * 54
            c.stroke([(48, 88), (48 + (ex - 48) * .4, 88 + (ey - 88) * .55), (ex, ey)], 4.4, cap, 'even', .02)
            for q in (.58, .78):
                bx, by = 48 + (ex - 48) * q, 88 + (ey - 88) * q
                c.stroke([(bx, by), (bx + 5 * (1 if a > 4 else -1), by - 7), (bx + 7 * (1 if a > 4 else -1), by - 13)], 2.5, cap, 'even', .08, 0, 'soft')
    elif kind == 'lump':
        with c.group(cap):
            for x, y, s in ((30, 66, 17), (66, 66, 18), (48, 54, 22), (22, 78, 13), (75, 79, 13), (48, 77, 19)):
                c.ball(x, y, s, s * .84, cap, tone=.02, line='soft')
        for x, y, s in ((41, 52, 6.4), (61, 62, 5), (29, 68, 4.4)):
            c.ball(x, y, s, s * .8, C_('white'), gloss=False)
            c.ball(x + 1, y, s * .5, s * .55, C_(rim), gloss=False, line=None)
            c.dots([(x + 1, y)], '20182A', 0)
    if grass and kind != 'lump':
        for a in (-72, 70, -46, 44, -20, 16):
            c.leaf(48 + a * .16, 89, a, 15 + c.vary(3), 3.1, G_(grass), .4, .02)


def dome(c, x, y, rx, ry, colour, spots=None):
    """Half of a ball, flat side down."""
    before = c.alpha.copy(), c.rgb.copy()
    c.ball(x, y, rx, ry, colour)
    keep = c.y > y + ry * .12
    a, rgb = before
    c.alpha[keep], c.rgb[keep] = a[keep], rgb[keep]
    c.stroke([(x - rx * .97, y + ry * .06), (x, y + ry * .20), (x + rx * .97, y + ry * .06)], 1.7, colour, 'even', -.12, 0, 'hard')
    if spots:
        for u, v, s in ((-.42, -.50, .17), (.20, -.68, .14), (.52, -.30, .15), (-.04, -.28, .16), (-.72, -.16, .10), (.80, -.05, .08)):
            c.ball(x + u * rx, y + v * ry, max(1.3, s * rx), max(1.1, s * rx * .8), C_(spots), gloss=False, line=None, flat=.8, tone=.15)


def root(c, body='ivory', leaf='fresh', berry='red', kind='man', wide=8.5, flower=None):
    """Sâm và củ: phần củ lộ trên mặt đất để dễ nhận ra."""
    body = C_(body)
    if kind == 'man':
        for x0, y0, x1, y1, x2, y2, w in ((45, 66, 35, 77, 30, 91, 4.6), (52, 66, 61, 78, 65, 91, 4.4), (43, 54, 30, 60, 22, 70, 3.2),
                                          (53, 53, 66, 59, 75, 67, 3.1), (48, 70, 49, 80, 47, 92, 3.2)):
            c.stroke([(x0, y0), (x1, y1), (x2, y2)], w, body, 'root', .02)
        c.stroke([(48, 41), (47, 54), (48, 74)], wide, body, 'round', .04)
        for y in (48, 53, 59, 65):
            c.lines([((43 + (y % 3), y), (47 + (y % 4), y + .6))], body, 1)
        for x0, y0, x1, y1 in ((30, 90, 26, 94), (65, 90, 70, 94), (22, 70, 17, 74), (75, 67, 80, 72)):
            c.lines([((x0, y0), (x1, y1))], body, -2)
        top = 42
    elif kind == 'tuber':
        for x, y, rx, ry, a in ((34, 72, 15, 11, -14), (63, 74, 16, 12, 10), (48, 62, 15, 12, 0)):
            c.ball(x, y, rx, ry, body, a, gloss=False, pattern=lambda u, v, z: -.10 * (((u * 4.2) % 1) < .16))
        for x, y in ((23, 81), (76, 83), (48, 82)):
            c.lines([((x, y), (x - 4, y + 8)), ((x, y), (x + 4, y + 9))], body, -1)
        top = 52
    else:      # claw
        for a in (-58, -30, 0, 28, 56):
            r = math.radians(a)
            c.stroke([(48, 56), (48 + math.sin(r) * 20, 56 + math.cos(r) * 20), (48 + math.sin(r) * 30 + a * .05, 58 + math.cos(r) * 35)], 5.6, body,
                     'root', .02)
        c.ball(48, 54, 13, 10, body, gloss=False)
        top = 47
    for a, long in ((-66, 27), (64, 27), (-34, 30), (33, 30), (0, 31)):
        x, y = 48 + math.sin(math.radians(a)) * long * .62, top - 6 - math.cos(math.radians(a)) * long * .52
        c.lines([((48, top), (x, y))], G_(leaf), -2)
        for b in (-46, 46, 0):
            c.leaf(x, y, a * .8 + b, 14 if b else 17, 4.4, G_(leaf), .2, .04 if b else .08)
    if berry:
        stem(c, 48, top, 48, 15, leaf, 1.3)
        cluster(c, 48, 13, 6.4, berry, 10, 2.5)
    if flower:
        for x, y in ((40, 18), (56, 14), (48, 8)):
            daisy(c, x, y, 7, flower, 'gold', 5)


def radish(c, body='red', leaf='fresh', tip='white', long=34, wide=13):
    """Củ cải và cà rốt."""
    for a, n in ((-46, 36), (44, 35), (-22, 42), (20, 42), (0, 40)):
        c.leaf(48 + a * .06, 53, a, n, 6.4, G_(leaf), .22, cut=5)
    c.stroke([(48, 48), (48, 48 + long * .5), (49, 50 + long)], wide, C_(body), 'root', .04)
    c.ball(48, 58, wide * 1.06, wide * .86, C_(body), line=None)
    if tip:
        c.stroke([(48.5, 50 + long * .62), (49, 52 + long * .8), (49, 52 + long)], wide * .36, C_(tip), 'root', .1, 0, None)
    c.lines([((49, 52 + long), (51, 57 + long))], C_(tip or body), -2)


def bush(c, leaf='fresh', fruit_='red', kind='berry', n=9, r=3.6, wood=WOOD, flower=None, leafsize=5.2, heart='gold'):
    """Bụi có cành, quả hoặc hoa nhỏ."""
    for x in (-13, -5, 5, 13):
        c.stroke([(48, 89), (48 + x * .8, 74), (48 + x * 1.7, 56)], 2.3, wood, 'stem')
    rng = c.rng
    spots = [(48 + math.cos(k * 2.4) * math.sqrt((k + .5) / 26) * 34, 50 + math.sin(k * 2.4) * math.sqrt((k + .5) / 26) * 29) for k in range(26)]
    for x, y in sorted(spots, key=lambda s: -abs(s[0] - 48) - abs(s[1] - 50)):
        a = math.degrees(math.atan2(x - 48, 62 - y)) + rng.uniform(-26, 26)
        c.leaf(x - math.sin(math.radians(a)) * 5, y + math.cos(math.radians(a)) * 5, a, 15, leafsize, G_(leaf), .2,
               -.10 + .16 * (60 - y) / 60 - .08 * (x - 48) / 40)
    hang = [(33, 42), (62, 40), (48, 31), (24, 57), (72, 56), (43, 56), (58, 62), (36, 70), (66, 73), (50, 45), (20, 44), (77, 43)][:n]
    for x, y in hang:
        x, y = x + rng.uniform(-2, 2), y + rng.uniform(-2, 2)
        if kind == 'berry':
            c.ball(x, y, r, None, C_(fruit_))
        elif kind == 'pepper':
            c.stroke([(x, y - 4), (x + 1, y + r * 1.4), (x + 3, y + r * 3.1)], r * .84, C_(fruit_), 'root', .06)
            c.ball(x, y - 4, r * .5, r * .4, G_(leaf), gloss=False, line='soft')
        elif kind == 'pod':
            c.stroke([(x - 4, y - 5), (x + 1, y + 3), (x + 1, y + 13)], 3.2, C_(fruit_), 'leaf', .06)
            c.dots([(x - 1, y - 1), (x + 1, y + 3), (x + 1, y + 8)], C_(fruit_), 5)
        elif kind == 'flower':
            daisy(c, x, y, r, flower or fruit_, heart, 5, .46)
        elif kind == 'bunch':
            cluster(c, x, y, r, fruit_, 9, r * .40)
        elif kind == 'star':
            daisy(c, x, y, r, fruit_, heart, 5, .40, shape='leaf', core=.25)
        elif kind == 'rosehip':
            c.ball(x, y, r * .9, r * 1.2, C_(fruit_))
            c.dots([(x, y + r * 1.2), (x - 1, y + r * 1.3), (x + 1, y + r * 1.3)], WOOD, 1)


def tree(c, leaf='deep', fruit_=None, kind='round', wood=WOOD, r=4, n=7, flower=None, heart='gold', second=None, tone=0.):
    """Cây nhỏ thân uốn như bonsai."""
    c.stroke([(47, 91), (43, 74), (51, 58), (47, 40)], 6.4, wood, 'stem')
    c.stroke([(47, 66), (34, 56), (25, 47)], 3.2, wood, 'stem')
    c.stroke([(50, 60), (62, 52), (71, 45)], 3.0, wood, 'stem')
    for a in (-40, 38, -16):
        c.stroke([(47, 88), (47 + a * .30, 91), (47 + a * .52, 93)], 2.4, wood, 'root')
    if kind == 'round':
        crown = [(24, 44, 16, 11), (72, 42, 16, 11), (36, 29, 18, 13), (61, 27, 18, 13), (48, 19, 17, 11), (48, 40, 16, 9)]
    elif kind == 'pine':
        crown = [(26, 50, 17, 6), (70, 46, 18, 6), (36, 34, 19, 7), (62, 30, 17, 6), (48, 18, 18, 7)]
    elif kind == 'fan':
        crown = [(20, 40, 13, 9), (76, 38, 13, 9), (34, 24, 16, 10), (62, 22, 16, 10), (48, 13, 14, 8), (48, 34, 18, 9)]
    else:
        crown = [(28, 42, 20, 14), (68, 40, 20, 14), (48, 26, 25, 17)]
    for i, (x, y, rx, ry) in enumerate(crown):
        foliage(c, x, y, rx, ry, second if second and i % 2 else leaf, 26 if kind != 'pine' else 20, 4.4 if kind != 'pine' else 3.8, tone)
    hang = [(28, 47), (66, 46), (40, 34), (59, 31), (49, 20), (76, 38), (20, 40), (47, 47), (33, 23), (67, 22), (55, 42)][:n]
    for x, y in hang:
        x, y = x + c.vary(2), y + c.vary(2)
        if flower:
            daisy(c, x, y, r, flower, heart, 5, .48)
        elif fruit_:
            fruit(c, x, y, r, fruit_ if not isinstance(fruit_, tuple) else fruit_[hang.index((min(hang, key=lambda h: abs(h[0] - x) + abs(h[1] - y)))) % len(fruit_)])


def bamboo(c, colour='fresh', leaf='deep', n=4, node=None, spark=None):
    colour, node = G_(colour), node or 'E9F0C4'
    for i, (x, top, w) in enumerate(((31, 24, 3.6), (64, 18, 3.8), (47, 8, 4.4), (76, 34, 3.1), (19, 40, 3.0))[:n]):
        lean = (x - 48) * .08
        y, k = 90, 0
        while y > top:
            up = max(top, y - 15.5)
            c.stroke([(x + lean * k, y), (x + lean * (k + .5), (y + up) / 2), (x + lean * (k + 1), up + 1)], w, colour, 'even', .02 + .02 * (i % 2))
            c.lines([((x + lean * (k + 1) - w + 1, up + 1), (x + lean * (k + 1) + w - 1, up + 1))], C_(node), 4)
            y, k = up, k + 1
    for x, y, s in ((47, 12, 1), (64, 24, 1), (31, 30, 1), (74, 40, .8), (22, 48, .8), (56, 44, .8)):
        for a in (-104, -72, 76, 108, -40, 42):
            c.leaf(x, y, a, 15 * s + c.vary(2), 3.3, G_(leaf), .35, .04, .14)
    if spark:
        for x, y in ((36, 52), (58, 60), (70, 30), (26, 34)):
            c.lines([((x, y), (x + 3, y + 4)), ((x + 3, y + 4), (x, y + 6)), ((x, y + 6), (x + 4, y + 12))], C_(spark), -5)


def vine(c, leaf='fresh', fruit_=None, kind='gourd', colour='jade', r=9, second=None, poles=True, eyes=None):
    """Dây leo trên giàn tre."""
    wood = 'A97B46'
    if poles:
        for x in (17, 79):
            c.stroke([(x, 91), (x, 50), (x, 9)], 2.5, wood, 'even')
        for y in (17, 46):
            c.stroke([(10, y), (48, y - 1), (86, y)], 2.2, wood, 'even')
    c.stroke([(28, 90), (19, 66), (30, 44), (22, 22), (48, 14), (76, 20)], 1.9, G_(leaf), 'even')
    c.stroke([(30, 46), (52, 42), (76, 48)], 1.6, G_(leaf), 'even')
    for x, y, a in ((22, 24, -40), (34, 13, 10), (50, 14, -30), (66, 13, 30), (78, 24, 60), (27, 45, -60), (42, 42, 20), (57, 44, -20), (74, 47, 50),
                    (21, 64, -50), (28, 78, 40)):
        c.leaf(x, y + 4, a + c.vary(12), 14, 6.8, G_(leaf), .2, .03, cut=0)
    colour = C_(colour)
    if kind == 'gourd':
        for x, y, s in ((40, 34, .82), (62, 54, 1.1), (34, 66, .74)):
            c.lines([((x, y - r * 1.5 * s), (x, y - r * 2.1 * s))], G_(leaf), -2)
            with c.group(colour):
                c.ball(x, y - r * .72 * s, r * .60 * s, r * .66 * s, colour, line=None)
                c.ball(x, y + r * .44 * s, r * 1.02 * s, r * .98 * s, colour, line='soft')
            c.stroke([(x - r * .5 * s, y - r * .24 * s), (x, y - r * .14 * s), (x + r * .5 * s, y - r * .24 * s)], 1.1, C_(second or 'red'), 'even', .05, 0,
                     None)
    elif kind == 'rain':      # Hoa rủ
        for x, y, s in ((22, 26, 1), (36, 20, 1.15), (50, 22, 1.25), (64, 20, 1.1), (77, 27, .95), (43, 48, .8), (60, 49, .85)):
            spike(c, x, y, x, y + 28 * s, r * .52, colour, 8)
    elif kind == 'grape':
        for x, y, s in ((36, 30, 1), (61, 33, 1.1), (47, 58, 1)):
            with c.group(colour):
                for row, count in enumerate((4, 4, 3, 2, 1)):
                    for k in range(count):
                        c.ball(x + (k - (count - 1) / 2) * 5.1 * s, y + row * 4.7 * s, 3 * s, None, colour, line='soft')
    elif kind == 'long':      # Khổ qua
        for x, y, s in ((37, 28, .9), (61, 34, 1.15), (45, 58, .8)):
            c.stroke([(x, y), (x + 2, y + 14 * s), (x, y + 29 * s)], 6 * s, colour, 'round', .04)
            c.dots([(x + dx, y + dy) for dy in range(4, int(26 * s), 3) for dx in (-3, 0, 3)], colour, 5)
    elif kind == 'flower':
        for x, y in ((28, 32), (46, 22), (66, 28), (36, 54), (58, 56), (76, 40), (22, 74)):
            daisy(c, x, y, r, colour, second or 'gold', 5, .42)
    elif kind == 'cluster':
        for x, y, s in ((26, 30, .9), (42, 24, 1), (62, 28, 1), (76, 34, .8), (46, 54, .95), (64, 56, .85), (29, 62, .8)):
            for k in range(6):
                c.ball(x + (-2.4 if k % 2 else 2.4), y + k * 3.6 * s, 2.9 * s, None, colour, line='soft')
    elif kind == 'eyes':
        for x, y, s in ((36, 32, 1), (62, 36, 1.15), (46, 60, .95)):
            c.ball(x, y, r * s, r * .9 * s, colour)
            c.ball(x, y, r * .62 * s, None, C_('white'), gloss=False, line='soft')
            c.ball(x, y, r * .30 * s, r * .52 * s, C_(second or 'gold'), gloss=False, line=None)
            c.dots([(x, y), (x, y - 1), (x, y + 1)], '20182A', 0)


def melon(c, body='green', stripe=-.14, leaf='fresh', kind='pumpkin', r=23, second=None, flower='gold'):
    """Quả lớn nằm trên đất."""
    body = C_(body)
    for a, long in ((-74, 34), (72, 34), (-46, 30), (44, 30)):
        c.leaf(48, 76, a, long, 8.2, G_(leaf), .25, cut=0)
    y = 66
    if kind == 'pumpkin':
        with c.group(body):
            for dx, rx, tone in ((-.72, .42, -.06), (.72, .42, -.14), (-.40, .50, .0), (.42, .50, -.07), (0, .52, .05)):
                c.ball(48 + dx * r, y, rx * r, r * .84, body, tone=tone, gloss=dx == 0, line='soft')
    elif kind == 'stripe':
        c.ball(48, y, r * 1.12, r * .92, body, pattern=lambda u, v, z: stripe * ((((u / (z + .55)) * 3.1 + .12 * (v * 9 % 2)) % 1) > .55))
    elif kind == 'net':
        c.ball(48, y, r, r * .95, body, pattern=lambda u, v, z: .16 * ((((u + v) * 5 % 1) < .20) | (((u - v) * 5 % 1) < .20)))
    c.stroke([(48, y - r * .78), (50, y - r * 1.05), (57, y - r * 1.25)], 2.6, G_('moss'), 'even')
    c.leaf(50, y - r * .85, -58, 21, 7.5, G_(leaf), .2, .06)
    c.leaf(52, y - r * .85, 52, 19, 7, G_(leaf), .2, .04)
    if flower:
        daisy(c, 22, 60, 8, flower, 'amber', 5, .48)


def grain(c, leaf='lime', ear='gold', kind='wheat', n=5, ears=None):
    ear = C_(ear)
    if kind == 'corn':
        c.stroke([(48, 90), (47, 55), (49, 14)], 3.4, G_(leaf), 'stem')
        for a, y, long in ((-52, 74, 38), (50, 68, 38), (-46, 52, 32), (48, 44, 30), (-30, 32, 24), (32, 28, 22)):
            c.leaf(48, y, a, long, 5, G_(leaf), .62)
        for x, y, a in ((61, 50, 20), (34, 60, -20)):
            dx = math.sin(math.radians(a))
            c.stroke([(x - dx * 14, y + 14), (x, y), (x + dx * 14, y - 15)], 6.6, ear, 'round', .06)
            c.dots([(x + dx * t + s, y - t) for t in range(-10, 12, 3) for s in (-3, 0, 3)], ear, 1)
            c.leaf(x - dx * 15, y + 16, a - 24, 24, 5, G_(leaf), 0, .02)
            c.leaf(x - dx * 15, y + 16, a + 24, 23, 5, G_(leaf), 0, .08)
        for a in (-34, -12, 12, 34):
            c.leaf(49, 16, a, 15, 1.7, ear, .4, .05, 0)
        return
    heads = [(48, 12, 0), (32, 18, -9), (64, 17, 9), (20, 31, -17), (77, 30, 17), (40, 27, -4), (57, 28, 5)][:n]
    if kind == 'rice':
        heads = [(48 + (x - 48) * .72, y, lean) for x, y, lean in heads]
    for x, y, lean in heads:
        c.stroke([(48 + (x - 48) * .28, 90), (48 + (x - 48) * .62, 60), (x, y + 12)], 1.5, G_(leaf), 'stem')
    for a in (-64, 62, -38, 36):
        c.leaf(48, 88, a, 34, 3.6, G_(leaf), .6)
    shades = [C_(e) for e in ears] if ears else None
    for i, (x, y, lean) in enumerate(sorted(heads, key=lambda h: h[1])):
        if shades:
            ear = shades[i % len(shades)]
        if kind == 'wheat':
            with c.group(ear):
                for k in range(6):
                    yy = y + 22 - k * 4.1
                    for s in (-1, 1):
                        c.leaf(x + s * .8 + lean * .05 * k, yy, s * 34 + lean, 8.4, 2.5, ear, 0, .06 + .04 * (s < 0), 0, 'leaf', 'soft')
                c.leaf(x + lean * .3, y + 1, lean, 9, 2.4, ear, 0, .12, 0, 'leaf', 'soft')
            for s in (-26, -9, 9, 26):
                a = math.radians(lean + s)
                c.lines([((x, y + 3), (x + math.sin(a) * 13, y + 3 - math.cos(a) * 13))], ear, -4)
        elif kind == 'rice':
            s = 1 if x >= 48 else -1
            path = [(x, y + 12), (x + s * 6, y + 5), (x + s * 13, y + 12), (x + s * 16, y + 26)]
            c.stroke(path, 1.2, G_(leaf), 'even')
            with c.group(ear):
                for k in range(9):
                    t = k / 8
                    px = x + s * (4 + 13 * t ** .8)
                    py = y + 7 + 22 * t * t - 2 * math.sin(t * 3)
                    c.ball(px - 2.4 * (k % 2), py + 2.5, 2.1, 3.1, ear, -s * 25, .06, False, 'soft')
        elif kind == 'millet':
            cluster(c, x, y + 8, 7.4, ear, 20, 2.3, None, 1.45)


def cabbage(c, leaf='fresh', core='lime', kind='head', r=25):
    leaf, core = G_(leaf), G_(core)
    if kind == 'head':
        for a, s in ((-82, 1.14), (82, 1.14), (-52, 1.22), (52, 1.22), (-20, 1.2), (20, 1.2)):
            c.leaf(48, 81, a, r * 1.48 * s, r * .54, leaf, .02, -.02, .20, 'petal')
        c.ball(48, 62, r * .92, r * .86, core, gloss=False, tone=.05,
               pattern=lambda u, v, z: .14 * (abs(u + .10 * v) < .05) + .10 * (abs(u - .45 * (v + .9)) < .05) + .10 * (abs(u + .45 * (v + .9)) < .05))
        for a, s in ((-62, .92), (60, .9)):
            c.leaf(48 + a * .10, 88, a, r * 1.10 * s, r * .46, leaf, -.35, .07, .20, 'petal')
    else:      # bok choy
        for a, s in ((-44, 1), (43, 1), (-24, 1.16), (23, 1.16), (0, 1.22)):
            long = r * 2.2 * s
            rad = math.radians(a)
            c.leaf(48 + math.sin(rad) * long * .30, 86 - math.cos(rad) * long * .34, a, long * .72, r * .46, leaf, .08, 0, .20, 'petal')
            c.stroke([(48 + a * .10, 89), (48 + math.sin(rad) * long * .24, 88 - math.cos(rad) * long * .28),
                      (48 + math.sin(rad) * long * .50, 88 - math.cos(rad) * long * .60)], r * .22, core, 'stem', .10)


def succulent(c, leaf='mist', kind='aloe', tip=None, flower=None, spine='cream', n=9):
    leaf = G_(leaf)
    if kind == 'aloe':
        for i in sorted(range(n), key=lambda i: -abs(i - (n - 1) / 2)):
            a = -78 + 156 * i / (n - 1)
            long = 50 - abs(a) * .17
            c.leaf(48 + a * .07, 88, a, long, 6, leaf, .10, -.02, 0, 'blade')
            rad = math.radians(a)
            c.dots([(48 + math.sin(rad) * long * q + (2 if k % 2 else -2), 87 - math.cos(rad) * long * q) for k, q in enumerate((.2, .32, .44, .56, .68))],
                   C_(tip or 'white'), 5)
        if flower:
            stem(c, 48, 70, 50, 22, 'moss', 1.8)
            spike(c, 50, 32, 51, 8, 5, flower)
    elif kind == 'rosette':
        for row, (m, d) in enumerate(((11, 31), (9, 24), (7, 16), (5, 9))):
            for k in sorted(range(m), key=lambda k: math.sin(6.283 * (k + .5 * row) / m)):
                a = 6.283 * (k + .5 * row) / m
                dx, dy = math.cos(a), math.sin(a) * .70
                c.stroke([(48, 62), (48 + dx * d * .6, 62 + dy * d * .6), (48 + dx * d, 62 + dy * d)], 6.6 - row * .7, leaf, 'petal',
                         -.10 + .09 * row, 0, 'hard' if row < 3 else 'soft', tip=.10)
                if tip:
                    c.dots([(48 + dx * (d - 1), 62 + dy * (d - 1)), (48 + dx * (d - 2), 62 + dy * (d - 2))], C_(tip), 4)
    elif kind == 'column':
        for x0, y0, x1, y1, x2, y2, w in ((46, 62, 26, 60, 25, 38, 6.4), (52, 52, 71, 50, 72, 27, 6.2)):
            c.stroke([(x0, y0), (x1, y1), (x2, y2)], w, leaf, 'even', .0)
        c.stroke([(48, 91), (48, 50), (48, 14)], 11, leaf, 'even', .02)
        for x in (42, 48, 54):
            c.lines([((x, 18), (x, 88))], leaf, 1 if x != 48 else 4)
        c.dots([(x + dx, y) for x in (42, 48, 54) for y in range(20, 88, 8) for dx in (0, 1)], C_(spine), 5)
        c.dots([(25, y) for y in range(40, 58, 5)] + [(72, y) for y in range(30, 48, 5)], C_(spine), 5)
        for x, y in ((48, 12), (25, 36), (72, 25)):
            daisy(c, x, y, 7.5, flower or 'pink', 'gold', 7, .40)
    elif kind == 'barrel':
        with c.group(leaf):
            c.ball(48, 62, 30, 26, leaf, gloss=False, pattern=lambda u, v, z: .22 * ((((u / (z + .4)) * 3.4) % 1) > .5) - .08)
        for k in range(-3, 4):
            for y in range(42, 86, 7):
                x = 48 + k * 8.6 * math.sqrt(max(0, 1 - ((y - 62) / 27) ** 2))
                c.dots([(x, y), (x + 1, y), (x - 1, y - 1), (x + 2, y - 1)], C_(spine), 5)
        for x, y in ((38, 36), (58, 36), (48, 31)):
            daisy(c, x, y, 7, flower or 'gold', 'amber', 7, .40)
    elif kind == 'dragon':
        for pts in ([(48, 90), (46, 62), (30, 40), (18, 46)], [(48, 90), (50, 60), (64, 36), (80, 42)], [(48, 88), (48, 56), (47, 18)]):
            c.stroke(pts, 5.6, leaf, 'even', .02, .14)
        for x, y, s in ((20, 56, 1), (77, 54, 1.05), (47, 24, 1.1)):
            c.ball(x, y, 9.5 * s, 11 * s, C_(flower or 'rose'))
            for a, dx, dy in ((-30, -5, 2), (30, 5, 2), (-20, -4, -5), (22, 4, -5), (0, 0, 7)):
                c.leaf(x + dx * s, y + dy * s, a, 7 * s, 2.3, C_('lime'), 0, .05, 0, line='soft')


def fern(c, leaf='deep', n=7, long=50, tip=None, eye=None, spread=62):
    leaf = G_(leaf)
    for i in sorted(range(n), key=lambda i: -abs(i - (n - 1) / 2)):
        a = -spread + 2 * spread * i / max(1, n - 1) + c.vary(3)
        rad = math.radians(a)
        size = long * (1 - abs(a) / 420)
        dx, dy = math.sin(rad), -math.cos(rad)
        axis = [(48, 88), (48 + dx * size * .55, 88 + dy * size * .6 - 4), (48 + dx * size * 1.05, 88 + dy * size + abs(a) * .16)]
        c.stroke(axis, 1.3, leaf, 'stem', -.08)
        for k in range(2, 11):
            t = k / 11
            px = (1 - t) ** 2 * axis[0][0] + 2 * t * (1 - t) * axis[1][0] + t * t * axis[2][0]
            py = (1 - t) ** 2 * axis[0][1] + 2 * t * (1 - t) * axis[1][1] + t * t * axis[2][1]
            s = 11.5 * math.sin(math.pi * (t * .86 + .12)) ** .8
            for side in (-62, 62):
                c.leaf(px, py, a + side + a * .3 * t, s, 2.2, leaf, .12, .02 + .06 * t, 0, 'leaf', 'soft')
        ex, ey = axis[2]
        if eye:
            c.ball(ex, ey, 6.4, 7.6, C_(eye[0]), a, gloss=False)
            c.ball(ex, ey + 1, 4, 4.8, C_(eye[1]), a, gloss=False, line=None)
            c.ball(ex, ey + 1.6, 2, 2.4, C_(eye[2]), gloss=False, line=None)
        elif tip:
            c.leaf(ex - dx * 4, ey - dy * 4, a, 12, 3.4, C_(tip), .1, .06, 0)


def crystal(c, colour='violet', kind='shards', rock='6B6A78', second=None, leaf=None):
    colour = C_(colour)

    def shard(x, y, a, long, w, tint):
        r_ = math.radians(a)
        ux, uy = math.sin(r_), -math.cos(r_)
        nx, ny = -uy, ux
        p = lambda t, s: (x + ux * long * t + nx * w * s, y + uy * long * t + ny * w * s)
        c.facet([p(0, -1), p(.74, -1), p(1, 0), p(.74, 1), p(0, 1)], .5, tint)
        c.facet([p(0, -1), p(.74, -1), p(.70, -.32), p(0, -.32)], .76, tint, None, .12)
        c.facet([p(0, -.32), p(.70, -.32), p(.70, .42), p(0, .42)], .52, tint, None, .18)
        c.facet([p(0, .42), p(.70, .42), p(.74, 1), p(0, 1)], .24, tint, None, .10)
        c.facet([p(.74, -1), p(1, 0), p(.70, -.32)], .98, tint, None)
        c.facet([p(.70, -.32), p(1, 0), p(.70, .42)], .72, tint, None)
        c.facet([p(.70, .42), p(1, 0), p(.74, 1)], .40, tint, None)

    if kind == 'shards':
        for x, a, long, w in ((36, -34, 40, 6), (61, 33, 42, 6), (42, -14, 58, 7), (57, 14, 54, 6.5), (49, 0, 70, 8), (29, -52, 26, 5), (68, 52, 27, 5)):
            shard(x, 84, a, long, w, C_(second) if second and w < 6.4 else colour)
        for x, y, s in ((26, 87, 8), (70, 87, 9), (48, 88, 11), (37, 89, 7), (60, 89, 7)):
            c.ball(x, y, s, s * .52, rock, gloss=False)
    else:       # flower with faceted petals
        stem(c, 48, 88, 48, 46, leaf or 'ice', 2.2)
        for a in (-60, 58):
            c.leaf(48, 80, a, 27, 5.4, G_(leaf or 'ice'), .1)
        for row, (n, d, w) in enumerate(((8, 31, 6.4), (6, 20, 5.2))):
            for k in sorted(range(n), key=lambda k: math.sin(6.283 * (k + .5 * row) / n - 1.57)):
                a = 6.283 * (k + .5 * row) / n - 1.57
                ux, uy = math.cos(a), math.sin(a)
                nx, ny = -uy, ux
                p = lambda t, s: (48 + ux * d * t + nx * w * s, 38 + uy * d * t + ny * w * s)
                tint = C_(second) if second and row else colour
                c.facet([p(.08, 0), p(.58, -1), p(1, 0), p(.58, 1)], .5, tint)
                bright = -ux * .5 - uy * .6
                c.facet([p(.08, 0), p(.58, -1), p(1, 0)], .60 + .22 * bright, tint, None)
                c.facet([p(.08, 0), p(.58, 1), p(1, 0)], .38 + .22 * bright, tint, None)
        c.ball(48, 38, 5, None, C_('cream'))


def blaze(c, colour='red', heart='gold', leaf='rust', kind='torch', heads=3):
    """Cây có hoa là ngọn lửa."""
    if kind == 'torch':
        tuft(c, leaf, 7, 27, 4.4, 80, front=False)
        spots = {1: [(48, 56, 1.55)], 3: [(48, 46, 1.2), (24, 60, .8), (73, 59, .82)], 5: [(48, 42, 1.05), (28, 50, .8), (69, 49, .8), (16, 68, .6), (81, 67, .6)]}[heads]
        for x, y, s in spots:
            stem(c, 48 + (x - 48) * .15, 88, x, y, leaf, 1.8, (x - 48) * .2)
        for x, y, s in sorted(spots, key=lambda q: q[2]):
            flame(c, x, y + 4, 12 * s, 36 * s, colour, heart)
    else:       # grass of flames
        for a in (-76, 74, -54, 52, -33, 31, -14, 12, 0):
            long = 60 - abs(a) * .42
            c.leaf(48 + a * .10, 89, a, long, 5.4, C_(colour), -.12, -.06, 0, 'flame', tip=.30)
            c.leaf(48 + a * .10, 88, a, long * .58, 2.8, C_(heart), -.10, .05, 0, 'flame', None, tip=.2)


def bellstalk(c, leaf='deep', flower='white', kind='arch', heart='lemon', n=6, r=5.4):
    """Hoa chuông treo dọc một cành cong."""
    for a, long in ((-34, 58), (-62, 40), (30, 34)):
        c.leaf(44, 88, a, long, 8.6, G_(leaf), .22)
    path = [(48, 88), (50, 52), (60, 26), (80, 20)] if kind == 'arch' else [(50, 88), (51, 50), (50, 10)]
    c.stroke(path, 1.7, G_(leaf), 'stem')
    if kind == 'arch':
        for x, y in ((52, 50), (56, 38), (62, 29), (70, 23), (79, 21))[:n]:
            c.lines([((x, y), (x + 2, y + 4))], G_(leaf), -2)
            bells(c, x + 2, y + 4, r, flower, 6, heart)
    else:
        for k in range(n):
            y = 18 + k * 9
            s = 1 if k % 2 else -1
            c.lines([((50, y), (50 + s * 7, y + 2))], G_(leaf), -2)
            bells(c, 50 + s * 8, y + 2, r * (.72 + .07 * k), flower, s * 24, heart)


def reeds(c, leaf='fresh', head='brown', kind='cattail', n=4):
    tuft(c, leaf, 11, 58, 3.6, 46, droop=.25, front=False)
    for x, y in ((40, 20), (58, 14), (28, 32), (70, 28))[:n]:
        stem(c, 48 + (x - 48) * .3, 88, x, y, leaf, 1.4)
        if kind == 'cattail':
            c.stroke([(x, y + 17), (x, y + 8), (x, y - 1)], 3.9, C_(head), 'even', .02)
            c.lines([((x, y - 2), (x, y - 7))], C_(head), -4)
        elif kind == 'tail':
            s = 1 if x > 48 else -1
            c.stroke([(x - s * 2, y + 18), (x, y + 4), (x + s * 11, y - 4), (x + s * 17, y + 4)], 5.6, C_(head), 'flame', .10, 0, tip=.12)
        elif kind == 'plume':
            spike(c, x, y + 20, x, y - 9, 5, head, 9)
    for a in (-60, 58, -30, 28):
        c.leaf(48, 89, a, 25, 3.8, G_(leaf), .5, .06)


def trap(c, kind='jaw', colour='red', leaf='fresh', teeth='cream', second='lime'):
    """Cây bắt mồi."""
    colour = C_(colour)
    if kind == 'jaw':
        for a in (-76, 74, -50, 48):
            c.leaf(48, 88, a, 31, 7, G_(leaf), .3)
        c.stroke([(48, 88), (40, 66), (47, 48)], 3.6, G_(leaf), 'even')
        with c.group(colour):
            c.ball(48, 50, 26, 15, colour, 8, -.10, False)
            c.ball(47, 27, 27, 17, colour, -14)
        c.ball(48, 41, 22, 9, C_('blood'), -4, -.18, False, None, flat=.5)
        for k in range(7):
            x = 28 + k * 6.6
            c.facet([(x - 2.4, 33 - k * .9), (x + 2.4, 33 - k * .9), (x, 41 - k * .7)], .82, C_(teeth), 'soft')
            c.facet([(x - 2.4, 48 + k * .3), (x + 2.4, 48 + k * .3), (x, 40.5 + k * .3)], .72, C_(teeth), 'soft')
        for x, y, s in ((36, 22, 3.6), (54, 16, 4.2), (63, 25, 2.8), (44, 30, 2.4)):
            c.ball(x, y, s, s * .8, C_(second), gloss=False, line=None)
    else:
        for a in (-70, 68, -30):
            c.leaf(48, 88, a, 36, 6, G_(leaf), .3)
        for x, y, s in ((34, 40, 1), (63, 32, 1.12)):
            c.stroke([(48, 88), (x - 2, 84), (x, y + 30 * s)], 2, G_(leaf), 'even')
            c.stroke([(x, y + 38 * s), (x, y + 18 * s), (x, y)], 10.5 * s, colour, 'bell', .0)
            c.ball(x, y - 1, 11 * s, 4.2 * s, C_('blood'), 0, -.1, False)
            c.ball(x + 3, y - 10 * s, 10 * s, 6.4 * s, C_(second), 14)
            c.dots([(x + dx, y + dy) for dx, dy in ((-3, 12), (2, 18), (-2, 24), (4, 10), (1, 29))], C_(second), 4)


def fingers(c, colour='gold', leaf='deep'):
    """Phật thủ: quả xòe như bàn tay."""
    c.stroke([(48, 6), (49, 14), (47, 24)], 3, WOOD, 'even')
    for a, long in ((-78, 32), (76, 32), (-48, 26), (48, 26)):
        c.leaf(48, 18, a, long, 7.4, G_(leaf), .3)
    colour = C_(colour)
    for a, long, w in ((-38, 48, 5.2), (38, 47, 5.2), (-22, 58, 5.8), (22, 58, 5.8), (0, 62, 6.2), (-9, 54, 5), (11, 55, 5)):
        r = math.radians(a)
        c.stroke([(48 + a * .16, 28), (48 + math.sin(r) * long * .64, 28 + math.cos(r) * long * .56), (48 + math.sin(r) * long * .70, 28 + math.cos(r) * long)],
                 w, colour, 'even', .02, 0)
    c.ball(48, 32, 16, 12, colour, line='soft')


def pineapple(c, body='amber', leaf='sea'):
    for a in (-80, 78, -58, 56):
        c.leaf(48, 88, a, 38, 4.6, G_(leaf), .28)
    c.ball(48, 60, 17, 22, C_(body), gloss=False, pattern=lambda u, v, z: -.20 * ((((u * 1.1 + v) * 3.1) % 1 < .16) | (((u * 1.1 - v) * 3.1) % 1 < .16)))
    for a, long in ((-52, 22), (50, 22), (-30, 28), (28, 28), (-10, 32), (9, 32)):
        c.leaf(48, 40, a, long, 4.2, G_(leaf), .22, .04)


def twin(c, left='red', right='blue', leaf='deep'):
    """Hai bông trên một cành."""
    stem(c, 48, 88, 48, 58, leaf, 2.4)
    stem(c, 48, 62, 27, 36, leaf, 1.9, -5)
    stem(c, 48, 62, 69, 34, leaf, 1.9, 5)
    for a in (-72, 70, -40, 38):
        c.leaf(48, 86, a, 28, 5.8, G_(leaf), .3)
    for x, y, tint in ((27, 33, left), (69, 31, right)):
        daisy(c, x, y, 19, tint, 'cream', 8, .36, .92, 2, 12, .20)


def orbtree(c, wood='4A3A52', first='black', second='white', leaf='plum', glow='cream'):
    """Cây cổ mang những quả sáng, dùng cho bậc quý nhất."""
    c.stroke([(48, 92), (42, 72), (52, 54), (47, 34)], 8.4, wood, 'stem')
    for pts, w in (([(46, 66), (30, 54), (17, 40)], 4), ([(50, 58), (66, 48), (80, 34)], 4), ([(49, 46), (36, 30), (32, 14)], 3.2), ([(48, 42), (60, 28), (65, 12)], 3.2)):
        c.stroke(pts, w, wood, 'stem')
    for a in (-56, 54, -26, 24):
        c.stroke([(47, 88), (47 + a * .32, 91), (47 + a * .6, 94)], 2.8, wood, 'root')
    for x, y, rx, ry in ((18, 36, 13, 8), (79, 31, 13, 8), (33, 13, 13, 8), (64, 11, 14, 8), (48, 26, 13, 8)):
        foliage(c, x, y, rx, ry, leaf, 18, 3.8)
    for k, (x, y) in enumerate(((17, 48), (79, 44), (36, 28), (62, 27), (48, 40), (30, 60), (68, 60))):
        c.lines([((x, y - 9), (x, y - 5))], wood, -2)
        c.ball(x, y, 5.4, None, C_(first if k % 2 == 0 else second))


def globe(c, wood='7A5636', leaf='jade', second='lime', star='lemon'):
    """Thế Giới Thụ và Kiến Mộc: tán cực lớn, rễ xòe."""
    for a in (-74, 72, -46, 44, -18, 16):
        c.stroke([(48, 80), (48 + a * .34, 88), (48 + a * .62, 94)], 4, wood, 'root')
    c.stroke([(48, 92), (45, 66), (48, 36)], 12, wood, 'stem')
    for x in (43, 48, 52):
        c.lines([((x, 56), (x - 1, 88))], wood, 1)
    c.stroke([(46, 60), (28, 50), (18, 38)], 4.6, wood, 'stem')
    c.stroke([(50, 58), (68, 48), (78, 36)], 4.6, wood, 'stem')
    for i, (x, y, rx, ry) in enumerate(((18, 38, 13, 10), (78, 37, 13, 10), (29, 22, 17, 12), (67, 21, 17, 12), (48, 40, 20, 10), (48, 15, 21, 11), (48, 28, 20, 11))):
        foliage(c, x, y, rx, ry, second if i in (2, 5) else leaf, 28, 4.4, .03 * (i > 2))
    for x, y in ((20, 34), (34, 18), (50, 10), (66, 18), (78, 35), (44, 34), (59, 36), (28, 42), (69, 44)):
        c.ball(x, y, 2.5, None, C_(star), line='soft')


def stonebloom(c, colours=('red', 'gold', 'violet'), leaf='mist', rock='7A7886'):
    """Ba bông nở từ một phiến đá."""
    for x, y, tint in ((26, 34, colours[0]), (70, 32, colours[2]), (48, 20, colours[1])):
        stem(c, 48 + (x - 48) * .25, 72, x, y, leaf, 1.9, (x - 48) * .2)
        c.leaf(48 + (x - 48) * .6, y + 22, 50 if x > 48 else -50, 16, 4, G_(leaf), .2)
    for x, y, tint in ((26, 34, colours[0]), (70, 32, colours[2]), (48, 20, colours[1])):
        daisy(c, x, y, 14, tint, 'cream', 7, .40, .92, 2, 12, .24)
    c.facet([(20, 90), (24, 74), (38, 66), (60, 65), (74, 73), (78, 90)], .46, rock)
    c.facet([(24, 74), (38, 66), (60, 65), (52, 74)], .80, rock, None)
    c.facet([(24, 74), (52, 74), (46, 90), (20, 90)], .56, rock, None)
    c.facet([(52, 74), (60, 65), (74, 73), (66, 80)], .62, rock, None)
    for x, y in ((30, 80), (31, 81), (32, 82), (33, 82), (60, 82), (61, 83), (61, 84)):
        c.dots([(x, y)], rock, 0)
    for a in (-70, 68, -48, 46):
        c.leaf(48 + a * .34, 91, a, 13, 3, G_('moss'), .4)


def whorl(c, leaf='fresh', flower='lime', heart='purple'):
    """Bảy lá một hoa."""
    stem(c, 48, 88, 48, 52, 'plum', 2)
    for k in sorted(range(7), key=lambda k: math.sin(6.283 * k / 7 - 1.2)):
        a = 6.283 * k / 7 - 1.2
        dx, dy = math.cos(a), math.sin(a) * .52
        c.stroke([(48, 54), (48 + dx * 21, 52 + dy * 21), (48 + dx * 38, 57 + dy * 36)], 7.4, G_(leaf), 'leaf', .02 - .10 * dx - .1 * dy, .18)
    stem(c, 48, 54, 48, 26, leaf, 1.7)
    daisy(c, 48, 24, 17, flower, heart, 6, .27, .8, 1, 0, .24, 'leaf')
    for k in range(9):
        a = 6.283 * k / 9
        c.lines([((48 + math.cos(a) * 4, 24 + math.sin(a) * 3), (48 + math.cos(a) * 14, 23 + math.sin(a) * 10))], C_('lemon'), 4)
    c.ball(48, 23, 4.4, 4, C_(heart))


# ---- cây non theo họ
def seedling(c, family):
    if family == 'leaf':
        stem(c, 48, 88, 48, 62, 'fresh', 1.8)
        for a, n in ((-58, 25), (56, 25), (-14, 20), (16, 19)):
            c.leaf(48, 70 if abs(a) > 40 else 64, a, n, 6, G['fresh'], .2, .04)
    elif family == 'root':
        for a, n in ((-50, 28), (48, 28), (-24, 34), (22, 34), (0, 37)):
            c.leaf(48 + a * .05, 88, a, n, 5, G['fresh'], .3, .03, cut=5)
        c.ball(48, 87, 7, 4.6, C['ivory'], gloss=False)
    elif family == 'mush':
        for x, y, s in ((48, 62, 1), (33, 74, .7), (64, 73, .74)):
            c.stroke([(x, 89), (x, y)], 4.4 * s, C['ivory'], 'even', .1)
            c.ball(x, y, 11 * s, 9 * s, 'C98A5A')
        for a in (-70, 68):
            c.leaf(48, 89, a, 20, 3, G['moss'], .4)
    elif family == 'tree':
        c.stroke([(48, 89), (46, 70), (49, 46)], 2.6, WOOD, 'stem')
        for x, y, a in ((47, 74, -58), (47, 70, 56), (48, 60, -44), (48, 57, 46), (49, 48, -18), (49, 47, 22)):
            c.leaf(x, y, a, 20, 5.4, G['fresh'], .2, .04)
    elif family == 'shoot':
        for x, h, w in ((48, 46, 7.6), (32, 28, 5.6), (65, 32, 5.8)):
            c.stroke([(x, 89), (x, 89 - h * .5), (x, 89 - h)], w, 'B08A4A', 'blade', .02)
            for k in range(3):
                y = 87 - h * (.12 + .22 * k)
                c.leaf(x - w * .4, y, 12, h * .36, w * .46, 'C9A35C', 0, .03, 0, 'blade', 'soft')
            c.leaf(x, 89 - h * .86, -14, h * .26, 2, G['fresh'], 0, .1, 0)
            c.leaf(x, 89 - h * .86, 16, h * .26, 2, G['fresh'], 0, .1, 0)
    elif family == 'vine':
        c.stroke([(48, 91), (48, 60), (48, 30)], 2, 'A97B46', 'even')
        c.stroke([(48, 88), (40, 76), (54, 64), (42, 52), (51, 42), (47, 34)], 1.6, G['fresh'], 'even')
        for x, y, a in ((42, 76, -56), (54, 66, 58), (43, 54, -50), (51, 43, 50), (47, 35, -8)):
            c.leaf(x, y, a, 16, 6, G['fresh'], .2, .04)
    elif family == 'grain':
        for a, n in ((-34, 34), (32, 34), (-18, 42), (17, 42), (-5, 48), (7, 45)):
            c.leaf(48 + a * .16, 89, a, n, 2.8, G['lime'], .3, .03)
    elif family == 'lotus':
        for x, y, r in ((30, 80, 15), (66, 81, 16), (49, 73, 13)):
            c.ball(x, y, r, r * .42, G['sea'], gloss=False, flat=.3, pattern=lambda u, v, z: .12 * (abs(v) < .12) + .08 * (abs(u) < .06))
        stem(c, 49, 73, 50, 48, 'pine', 1.8)
        c.ball(50, 45, 6, 9, C['pink'])
    elif family == 'cactus':
        c.ball(48, 74, 16, 15, G['fresh'], gloss=False, pattern=lambda u, v, z: .18 * ((((u / (z + .4)) * 2.6) % 1) > .5) - .06)
        c.dots([(x, y) for x in (38, 48, 58) for y in (66, 73, 80)], C['cream'], 5)
        daisy(c, 48, 58, 6, 'pink', 'gold', 6)
    elif family == 'crystal':
        for pts, tone in (([(40, 88), (36, 68), (40, 60), (45, 68), (46, 88)], .62), ([(47, 88), (48, 60), (53, 50), (58, 60), (57, 88)], .74),
                          ([(57, 88), (62, 74), (67, 69), (69, 76), (66, 88)], .46)):
            c.facet(pts, tone, C['violet'], slope=.3)
        for x in (38, 48, 58, 66):
            c.ball(x, 88, 6, 3.6, '6B6A78', gloss=False)
    elif family == 'bulb':
        for a, n in ((-30, 34), (28, 34), (-10, 44), (10, 42)):
            c.leaf(48 + a * .10, 84, a, n, 4.6, G['deep'], .1, .03)
        c.ball(48, 84, 9, 7, C['brown'], gloss=False)
    elif family == 'flame':
        for a, n in ((-46, 24), (44, 24)):
            c.leaf(48, 88, a, n, 5, G['rust'], .2)
        flame(c, 48, 84, 9, 34, 'orange', 'lemon')
