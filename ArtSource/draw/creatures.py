"""Yêu quái và thú nhỏ trong vườn, cùng bộ vẽ với linh dược."""
from plants import *


def eyes(c, x, y, gap, r=3.4, iris='lemon', angry=0., pupil='20182A', white=None):
    for s in (-1, 1):
        if white:
            c.ball(x + s * gap, y, r * 1.5, r * 1.6, C_(white), gloss=False, line='soft')
        c.ball(x + s * gap, y, r, r * 1.12, C_(iris), gloss=False, line='soft' if not white else None, flat=.6, tone=.16)
        c.ball(x + s * gap, y + r * .1, r * .42, r * .78, pupil, gloss=False, line=None, tone=-.3)
        if angry:
            c.stroke([(x + s * (gap - r * 1.2), y - r * .55), (x + s * gap, y - r * 1.2), (x + s * (gap + r * 1.5), y - r * 1.2 - angry)], 1.4, '20182A',
                     'even', -.2, 0, None)


def mouth(c, x, y, w, h=4, teeth=2, colour='4A1626', fang='cream'):
    c.ball(x, y, w, h, colour, gloss=False, line='soft', tone=-.15, flat=.6)
    for k in range(teeth):
        dx = (k - (teeth - 1) / 2) * w * 1.1
        c.facet([(x + dx - 1.8, y - h * .8), (x + dx + 1.8, y - h * .8), (x + dx, y + h * .35)], .9, C_(fang), None)


def ember(c):       # Hỏa Linh
    for x, y, s in ((20, 58, .5), (78, 50, .55), (72, 80, .38)):
        flame(c, x, y, 8 * s, 26 * s, 'orange', 'lemon')
    flame(c, 48, 82, 28, 72, 'red', 'orange')
    c.ball(48, 64, 23, 20, 'E86A2A', gloss=False, line=None)
    c.ball(48, 69, 16, 12, 'F6B23C', gloss=False, line=None, flat=.5)
    eyes(c, 48, 60, 9, 4.2, 'lemon', 2)
    mouth(c, 48, 73, 9, 5, 2)


def droplet(c):     # Thủy Yêu
    c.ball(48, 90, 33, 5, '2F6E9E', gloss=False, flat=.6)
    c.stroke([(48, 44), (45, 24), (52, 7)], 19, '4FA8E0', 'flame', .05, 0, 'hard')
    c.ball(48, 58, 31, 31, '4FA8E0', pattern=lambda u, v, z: .10 * (np_ring(u, v, .72)))
    for x, y, r in ((30, 72, 4), (64, 76, 5), (70, 46, 3.4), (37, 82, 3)):
        c.ball(x, y, r, None, '9ADCF6', gloss=False, line=None, flat=.3)
    eyes(c, 46, 56, 11, 5, 'white', 1.5, '1B2B55')
    c.stroke([(37, 72), (46, 76), (57, 71)], 1.8, '1B3F70', 'even', -.1, 0, None)
    for s in (-1, 1):
        c.stroke([(48 + s * 28, 60), (48 + s * 38, 52), (48 + s * 42, 62)], 5, '4FA8E0', 'flame', .05)


def np_ring(u, v, r):
    d = u * u + v * v
    return (d > r) & (d < r + .12)


def toad(c):        # Độc Thiềm
    for s in (-1, 1):
        c.stroke([(48 + s * 20, 74), (48 + s * 37, 72), (48 + s * 34, 90)], 7.4, '5E7F2E', 'even')
        c.ball(48 + s * 35, 90, 9, 3.6, '5E7F2E', gloss=False)
    c.ball(48, 68, 33, 24, '7A9A34')
    c.ball(48, 78, 23, 13, 'D9D08A', gloss=False, line=None)
    for s in (-1, 1):
        c.ball(48 + s * 17, 42, 10.5, 10, '7A9A34')
        c.ball(48 + s * 17, 41, 7, 7, C['amber'], gloss=False, line='soft', tone=.1)
        c.ball(48 + s * 17, 42, 5, 1.9, '20182A', gloss=False, line=None, tone=-.3)
    c.stroke([(24, 62), (48, 69), (72, 62)], 1.6, '33471C', 'even', -.2, 0, None)
    for x, y, r in ((27, 58, 4), (67, 56, 4.6), (74, 70, 3.6), (22, 72, 3.2), (48, 52, 4), (38, 58, 2.4)):
        c.ball(x, y, r, None, C['violet'])
    for x in (38, 58):
        c.ball(x, 91, 7, 3.4, '7A9A34', gloss=False)


def bat(c):         # Huyết Bức
    for s in (-1, 1):
        c.facet([(48 + s * 8, 44), (48 + s * 26, 22), (48 + s * 47, 26), (48 + s * 40, 46), (48 + s * 26, 60), (48 + s * 10, 62)], .42, '8E2B3C')
        for x, y in ((47, 27), (43, 45), (28, 60)):
            c.stroke([(48 + s * 12, 46), (48 + s * (12 + x) * .5, (44 + y) * .5 - 4), (48 + s * x, y)], 1.5, '5A1A2C', 'stem', .08, 0, None)
        c.facet([(48 + s * 6, 34), (48 + s * 17, 12), (48 + s * 19, 36)], .55, '6E2438')
        c.facet([(48 + s * 9, 32), (48 + s * 15.5, 18), (48 + s * 16, 34)], .8, C['pink'], None)
    c.ball(48, 52, 18, 21, '6E2438')
    c.ball(48, 62, 11, 10, 'B4566A', gloss=False, line=None, flat=.3)
    eyes(c, 48, 46, 7.5, 3.9, 'lemon', 2)
    mouth(c, 48, 57, 7, 3.4, 2)
    for s in (-1, 1):
        c.stroke([(48 + s * 6, 71), (48 + s * 7, 77), (48 + s * 9, 81)], 2, '3E1524', 'stem')


def golem(c):       # Thạch Quỷ
    rock = '8A8794'
    for s in (-1, 1):
        c.facet([(48 + s * 7, 70), (48 + s * 23, 70), (48 + s * 25, 90), (48 + s * 5, 90)], .40, rock)
        c.facet([(48 + s * 26, 40), (48 + s * 40, 42), (48 + s * 45, 66), (48 + s * 38, 76), (48 + s * 28, 70)], .44 - .06 * s, rock)
        c.facet([(48 + s * 27, 41), (48 + s * 40, 42), (48 + s * 37, 52), (48 + s * 28, 52)], .74 - .08 * s, rock, None)
    c.facet([(20, 40), (30, 22), (64, 20), (77, 38), (74, 68), (60, 78), (32, 78), (22, 66)], .50, rock)
    c.facet([(20, 40), (30, 22), (64, 20), (77, 38), (54, 36), (36, 38)], .84, rock, None)
    c.facet([(54, 36), (77, 38), (74, 68), (60, 78), (56, 60)], .30, rock, None)
    c.facet([(20, 40), (36, 38), (34, 60), (22, 66)], .62, rock, None)
    c.lines([((40, 24), (44, 34)), ((44, 34), (40, 40)), ((62, 64), (56, 70)), ((56, 70), (58, 77))], rock, 0)
    for x, y in ((28, 24), (34, 21), (41, 20), (62, 20), (68, 26)):
        c.ball(x, y, 5.4, 3.4, C['lime'], gloss=False, line='soft')
    eyes(c, 46, 48, 11, 4.4, 'orange', 2.4)
    c.stroke([(34, 65), (46, 62), (58, 66)], 2.2, '3A3844', 'even', -.2, 0, None)


def stump(c):       # Mộc Yêu
    bark = '7C5230'
    for a in (-64, 62, -30, 28):
        c.stroke([(48, 80), (48 + a * .36, 86), (48 + a * .62, 92)], 5, bark, 'root')
    for s in (-1, 1):
        c.stroke([(48 + s * 16, 56), (48 + s * 34, 48), (48 + s * 40, 30)], 5, bark, 'stem')
        for a, x, y in ((s * 18, 40, 32), (s * 62, 39, 36), (s * -30, 38, 38)):
            c.leaf(48 + s * x, y, a, 17, 5, G['fresh'], .2)
    c.stroke([(48, 92), (47, 62), (48, 30)], 22, bark, 'even', .02)
    c.ball(48, 30, 21, 8, 'D2A15E', gloss=False, pattern=lambda u, v, z: -.16 * (((u * u + v * v) ** .5 * 3.4 % 1) > .62))
    for x0, y0, x1, y1 in ((33, 42, 32, 60), (62, 40, 64, 58), (38, 80, 37, 90), (58, 78, 60, 90)):
        c.lines([((x0, y0), (x1, y1))], bark, 0)
    eyes(c, 48, 54, 9.5, 4.6, 'lime', 2.4)
    mouth(c, 48, 71, 11, 6, 3, '2E1710')
    for a in (-34, 6, 36):
        c.leaf(48, 25, a, 18, 5, G['lime'], .2)


def frost(c):       # Băng Phách
    c.stroke([(48, 34), (42, 66), (52, 93)], 22, 'A9E4F2', 'flame', .02)
    for s in (-1, 1):
        c.stroke([(48 + s * 12, 54), (48 + s * 32, 58), (48 + s * 40, 44)], 6, 'A9E4F2', 'flame', .06)
        for dx, dy, t in ((36, 42, .9), (43, 45, .6)):
            c.facet([(48 + s * dx - 2.4, dy + 4), (48 + s * dx, dy - 10), (48 + s * dx + 2.4, dy + 4)], t, C['sky'])
    for x, h, w in ((30, 20, 5), (40, 28, 6), (50, 32, 6), (60, 26, 6), (68, 17, 5)):
        c.facet([(x - w, 38), (x - w * .3, 38 - h), (x + w, 38)], .80, C['sky'], slope=.4)
    c.ball(48, 46, 22, 17, 'D3F2FA', gloss=False)
    eyes(c, 48, 46, 9, 4.4, 'blue', 1.6, '10224A')
    c.stroke([(42, 57), (48, 55), (54, 57)], 1.4, '3A6E9A', 'even', -.1, 0, None)


def spider(c):      # Hắc Thù
    body = '3A3350'
    for s in (-1, 1):
        for y0, kx, ky, ex, ey in ((52, 28, 26, 41, 54), (56, 32, 42, 43, 74), (62, 30, 60, 40, 90), (66, 22, 74, 28, 93)):
            c.stroke([(48 + s * 10, y0), (48 + s * kx, ky), (48 + s * ex, ey)], 2.5, body, 'stem', .04)
    c.ball(48, 46, 24, 22, body)
    c.facet([(48, 34), (56, 46), (48, 58), (40, 46)], .6, C['red'], 'soft')
    c.ball(48, 71, 16, 12.5, body)
    for x, y, r in ((41, 68, 3.6), (55, 68, 3.6), (35, 72, 2.1), (61, 72, 2.1), (45, 75, 1.8), (51, 75, 1.8)):
        c.ball(x, y, r, None, C['red'], gloss=False, line=None, tone=.12)
        c.dots([(x - 1, y - 1)], C['cream'], 5)
    for s in (-1, 1):
        c.facet([(48 + s * 3, 81), (48 + s * 8, 81), (48 + s * 5, 90)], .85, C['ivory'])


def bones(c):       # Cốt Yêu
    robe = '4E4468'
    c.stroke([(48, 46), (45, 72), (50, 94)], 27, robe, 'flame', -.02)
    for s in (-1, 1):
        c.stroke([(48 + s * 14, 58), (48 + s * 32, 62), (48 + s * 40, 50)], 6, robe, 'flame')
        for a in (-26, 0, 24):
            c.stroke([(48 + s * 39, 51), (48 + s * (41 + a * .1), 45), (48 + s * (42 + a * .2), 39)], 1.4, C['ivory'], 'even')
    c.ball(48, 48, 13, 8, C['ivory'], gloss=False)
    c.ball(48, 34, 23, 21, C['ivory'])
    c.facet([(37, 46), (59, 46), (57, 58), (39, 58)], .6, C['ivory'])
    for s in (-1, 1):
        c.ball(48 + s * 9, 35, 6.6, 7.2, '241A33', gloss=False, line=None, tone=-.3)
        c.ball(48 + s * 9, 36, 2.6, 3.2, C['cyan'], gloss=False, line=None, tone=.2)
    c.facet([(48, 42), (45, 48), (51, 48)], .05, '241A33', None)
    c.lines([((x, 51), (x, 57)) for x in (42, 46, 50, 54)], '6E5C44', 0)
    c.lines([((56, 16), (52, 22)), ((52, 22), (56, 27))], '8E7A5A', 0)


def thunder(c):     # Lôi Thú
    fur, dark = '5A6BC4', '2E3566'
    c.stroke([(74, 62), (86, 50), (80, 34), (87, 20)], 7, fur, 'flame')
    for x, s in ((34, 0), (44, 0), (64, 0), (73, 0)):
        c.stroke([(x, 70), (x - 1, 80), (x - 3, 91)], 5, dark if x in (44, 64) else fur, 'even')
        c.ball(x - 4, 91, 5.6, 3, dark if x in (44, 64) else fur, gloss=False)
    c.ball(55, 62, 26, 16, fur)
    c.ball(52, 70, 17, 8, 'C9D3F6', gloss=False, line=None, flat=.3)
    for a, x, y, n in ((-24, 40, 42, 21), (4, 47, 42, 22), (28, 54, 45, 20), (52, 58, 50, 18)):
        c.leaf(x, y, a, n, 6, C['lemon'], 0, .05, 0, 'flame')
    c.ball(31, 46, 19, 17, fur)
    for s, x in ((-1, 20), (1, 40)):
        c.facet([(x - 6, 36), (x + s * 2, 15), (x + 7, 35)], .62, fur)
        c.facet([(x - 3, 34), (x + s * 2, 21), (x + 4, 34)], .8, C['pink'], None)
    c.ball(24, 54, 10, 7, 'C9D3F6', gloss=False, line='soft')
    c.ball(17, 51, 3.2, 2.4, '20182A', gloss=False, line=None)
    eyes(c, 28, 44, 8, 3.4, 'lemon', 1.8)
    for x0, y0 in ((62, 54), (72, 58)):
        c.lines([((x0, y0), (x0 - 4, y0 + 6)), ((x0 - 4, y0 + 6), (x0 + 1, y0 + 7)), ((x0 + 1, y0 + 7), (x0 - 3, y0 + 14))], C['lemon'], 5)
    c.facet([(19, 58), (23, 58), (21, 64)], .9, C['cream'], 'soft')


def demonflower(c): # Yêu Hoa
    for a in (-74, 72, -40, 38):
        c.stroke([(48, 86), (48 + a * .42, 74), (48 + a * .62, 92 - abs(a) * .10)], 4, G['deep'], 'root')
    c.stroke([(48, 90), (42, 72), (48, 52)], 5.4, G['deep'], 'even')
    for a in (-64, 62):
        c.leaf(46, 78, a, 26, 7, G['deep'], .3)
    daisy(c, 48, 40, 37, 'magenta', 'wine', 9, .34, .92, 1, 10, 0)
    daisy(c, 48, 40, 27, 'pink', 'wine', 7, .36, .92, 1, 34, 0)
    c.ball(48, 41, 17, 16, 'F2D45C', gloss=False)
    eyes(c, 48, 37, 7, 3.8, 'red', 2)
    mouth(c, 48, 48, 9, 5, 3)


MONSTERS = (ember, droplet, toad, bat, golem, stump, frost, spider, bones, thunder, demonflower)


# ---- thú hiền, hai khung hình; quay mặt sang trái
def rabbit(c, frame):
    fur, up = 'F1ECE2', 6 if frame else 0
    c.ball(70, 70 - up, 6, 6, fur, gloss=False)
    c.ball(56, 70 - up, 18, 15 - up * .3, fur, gloss=False)
    c.ball(60, 84 - up * 1.4, 12, 4.6, fur, -18 if frame else 0, gloss=False)
    c.ball(40, 85 - up * .6, 6.4, 3.6, fur, 14 if frame else 0, gloss=False)
    for x, a in ((40, -10), (47, 12)):
        c.leaf(x, 46 - up, a + (22 if frame else 0), 27, 5, fur, 0, .02, 0, 'round')
        c.leaf(x, 44 - up, a + (22 if frame else 0), 20, 2.2, C['pink'], 0, 0, 0, 'round', None)
    c.ball(36, 56 - up, 13.5, 12, fur, gloss=False)
    c.ball(31, 54 - up, 2.1, 2.7, '2A2030', gloss=False, line=None, tone=-.2)
    c.ball(24, 58 - up, 1.8, 1.4, C['rose'], gloss=False, line=None)
    c.ball(34, 61 - up, 2.6, 1.6, C['pink'], gloss=False, line=None, flat=1)


def chicken(c, frame):
    body = 'F4E3BD' if frame < 2 else 'C9743A'
    peck = frame % 2
    for x in (52, 60):
        c.lines([((x, 78), (x, 90)), ((x, 90), (x - 5, 91))], C['amber'], -3)
    for a in (40, 62, 82):
        c.leaf(68, 62, a, 23, 5, 'B9672F' if frame < 2 else '39523E', -.5)
    c.ball(56, 66, 20, 16, body, gloss=False)
    c.leaf(50, 64, 104, 24, 9, body, 0, -.08, .1, 'petal')
    hx, hy = (30, 72) if peck else (38, 42)
    c.stroke([(44, 62), ((44 + hx) / 2 - 1, (60 + hy) / 2), (hx, hy)], 8, body, 'even')
    c.ball(hx, hy, 9.4, 8.6, body, gloss=False)
    for k, (dx, dy) in enumerate(((-3, -9), (1, -11), (5, -9))):
        c.ball(hx + dx, hy + dy, 3, 3.2, C['red'], gloss=False)
    c.facet([(hx - 8, hy - 1), (hx - 16, hy + 2), (hx - 8, hy + 4)], .7, C['amber'])
    c.ball(hx - 6, hy + 7, 2.4, 3.6, C['red'], gloss=False)
    c.ball(hx - 3, hy - 1, 1.7, 2, '2A2030', gloss=False, line=None, tone=-.2)


def crane(c, frame):
    white = 'F5F3EE'
    for x, d in ((50, -4 if frame else 0), (57, 5 if frame else 0)):
        c.stroke([(x, 66), (x + d * .5, 78), (x + d, 92)], 1.3, '4A4652', 'even')
        c.lines([((x + d, 92), (x + d - 5, 93))], '4A4652', -2)
    c.stroke([(74, 58), (84, 60), (92, 68)], 8, '2C2836', 'flame')
    c.stroke([(36, 56), (56, 52), (84, 62)], 15, white, 'leaf')
    c.leaf(50, 52, 104, 34, 8, white, 0, -.06, .1, 'petal')
    c.stroke([(42, 54), (28, 46), (34, 28), (29, 16)], 3.4, white, 'even')
    c.stroke([(34, 40), (34, 30), (31, 22)], 2.6, '2C2836', 'even', 0, 0, None)
    c.ball(28, 14, 5.6, 4.8, white, gloss=False)
    c.ball(28, 10.4, 3.6, 1.8, C['red'], gloss=False, line=None)
    c.stroke([(24, 14), (15, 17), (8, 20)], 1.7, C['amber'], 'stem')
    c.dots([(26, 14), (26, 13)], '2A2030', 0)


def butterfly_(c, frame, tint='sky'):
    spread = (1, .45)[frame]
    for s in (-1, 1):
        c.leaf(48, 48, s * 52 * spread + s * 8, 34 * (.6 + .4 * spread), 13 * (.4 + .6 * spread), C[tint], 0, .05, .1, 'petal')
        c.leaf(48, 52, s * 122 * (.7 + .3 * spread), 25 * (.6 + .4 * spread), 10 * (.4 + .6 * spread), C[tint], 0, -.05, .1, 'petal')
        c.ball(48 + s * 22 * spread, 34, 4 * spread, 4, C['cream'], gloss=False, line=None)
    c.stroke([(48, 38), (48, 50), (48, 66)], 2.6, '3A2E44', 'even')
    c.lines([((47, 38), (42, 28)), ((49, 38), (54, 28))], '3A2E44', -1)


def koi(c, frame, tint='orange'):
    bend = 5 if frame else -5
    c.stroke([(72, 48), (84, 44 + bend), (93, 36 + bend * 2)], 5, 'F7EFE4', 'flame')
    c.stroke([(72, 48), (84, 52 + bend), (93, 60 + bend * 2)], 5, 'F7EFE4', 'flame')
    c.leaf(38, 44, 40, 18, 5, 'F7EFE4', 0)
    c.leaf(38, 52, 140, 18, 5, 'F7EFE4', 0)
    c.stroke([(16, 48), (44, 48), (76, 48 + bend * .4)], 12, 'F7EFE4', 'round')
    for x, y, rx, ry in ((27, 46, 7, 7), (47, 50, 9, 7), (65, 47, 6, 5)):
        c.ball(x, y, rx, ry, C[tint], gloss=False, line=None, flat=.5)
    for y in (43, 53):
        c.dots([(19, y), (20, y)], '2A2030', 0)


ANIMALS = (('Thỏ', lambda c, f: rabbit(c, f)), ('Gà mái', lambda c, f: chicken(c, f)), ('Gà trống', lambda c, f: chicken(c, f + 2)),
           ('Hạc', lambda c, f: crane(c, f)), ('Bướm xanh', lambda c, f: butterfly_(c, f, 'sky')), ('Bướm vàng', lambda c, f: butterfly_(c, f, 'gold')),
           ('Cá koi cam', lambda c, f: koi(c, f, 'orange')), ('Cá koi đỏ', lambda c, f: koi(c, f, 'red')))
