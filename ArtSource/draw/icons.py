"""Biểu tượng giao diện 48 x 48 điểm ảnh gốc."""
import numpy as np

from plants import *
from props import BRONZE, SLATE, STONE, WOODY


def cloud(c, x, y, s, colour='EAF1F7', tone=0.):
    with c.group('5B6B86'):
        for dx, dy, r in ((-12, 3, 7), (12, 3, 7), (-4, -4, 9), (7, -2, 8), (0, 4, 8)):
            c.ball(x + dx * s, y + dy * s, r * s, r * s * .86, colour, gloss=False, line=None, tone=tone, flat=.2)


def sunny(c, x=24, y=24, r=10, rays=8, tint='gold'):
    for k in range(rays):
        a = 2 * math.pi * k / rays
        c.stroke([(x + math.cos(a) * r * 1.25, y + math.sin(a) * r * 1.25), (x + math.cos(a) * r * 1.95, y + math.sin(a) * r * 1.95)], 2, C_(tint), 'leaf', .1)
    c.ball(x, y, r, None, C_(tint))


def moon(c):
    c.ball(24, 24, 17, None, 'F4E9B8', gloss=False)
    hole = np.hypot(c.x - 32, c.y - 19) < 14.5
    c.alpha[hole] = False
    edge = grow_(hole) & c.alpha
    c.rgb[edge] = ramp('F4E9B8').line
    for x, y in ((34, 14), (39, 26), (30, 24)):
        c.lines([((x - 2, y), (x + 2, y)), ((x, y - 2), (x, y + 2))], C['lemon'], -5)


def grow_(m):
    from pixel import grow
    return grow(m)


def rain(c, storm=False):
    cloud(c, 24, 17, 1.12, '9FB2C8' if not storm else '6C7490')
    for x, y in ((13, 32), (21, 37), (29, 32), (36, 37)) if not storm else ((12, 34), (36, 35)):
        c.stroke([(x + 2, y - 4), (x - 1, y + 4)], 1.6, C['sky'], 'root', .1)
    if storm:
        c.facet([(26, 24), (18, 36), (24, 36)], .8, C['lemon'])
        c.facet([(23, 33), (30, 33), (20, 46)], .7, C['lemon'])


def mist(c):
    sunny(c, 24, 15, 7, 8, 'cream')
    for y, x0, x1 in ((24, 8, 38), (31, 12, 43), (38, 5, 34)):
        c.stroke([(x0, y), ((x0 + x1) / 2, y - 2), (x1, y)], 2.4, 'CFE6E8', 'even', .1)


def heat(c):
    sunny(c, 24, 24, 11, 12, 'orange')
    c.ball(24, 24, 7, None, C['lemon'], gloss=False, line=None)


def wind(c, tint='BFE3D6'):
    for y, x1, r in ((15, 32, 5), (25, 37, 5.5), (35, 28, 4.6)):
        c.stroke([(5, y), (18, y - 1), (x1, y)], 2, tint, 'even', .08)
        a = [(x1 + math.sin(q) * r, y - r + math.cos(q) * r) for q in np.linspace(0, 4.2, 9)]
        c.stroke(a, 1.9, tint, 'even', .08)


def snow(c, big=True):
    for k in range(6):
        a = math.pi / 3 * k + math.pi / 6
        ux, uy = math.cos(a), math.sin(a)
        c.stroke([(24, 24), (24 + ux * 10, 24 + uy * 10), (24 + ux * 19, 24 + uy * 19)], 1.9, 'A9DDF2', 'even', .1)
        for d in (11, 15):
            for s in (-1, 1):
                b = a + s * 1.0
                c.stroke([(24 + ux * d, 24 + uy * d), (24 + ux * d + math.cos(b) * 6, 24 + uy * d + math.sin(b) * 6)], 1.4, 'A9DDF2', 'even', .1)
    c.ball(24, 24, 4, None, C['white'])


def blossom(c):
    daisy(c, 24, 24, 19, 'pink', 'gold', 5, .52, 1, 1, -90, .26)


def lotus_icon(c):
    for a, s in ((-70, .9), (70, .9), (-38, 1.05), (38, 1.05), (0, 1.1)):
        c.leaf(24, 38, a, 27 * s, 6.4, C['rose'], 0, -.02, .1, 'petal')
    c.ball(24, 41, 15, 3.6, G['sea'], gloss=False)


def maple(c):
    for a, s in ((-100, .8), (100, .8), (-52, 1.05), (52, 1.05), (0, 1.15)):
        c.leaf(24, 29, a, 21 * s, 6.4, 'E2652B', 0, 0, .12, 'leaf')
    c.stroke([(24, 29), (25, 38), (22, 45)], 1.7, WOODY, 'stem')


def bone(c):        # Căn Cốt
    with c.group(C['red']):
        c.ball(16, 18, 9.4, None, C['red'], line=None)
        c.ball(32, 18, 9.4, None, C['red'], gloss=False, line=None)
        c.facet([(7.6, 22), (40.4, 22), (24, 42)], .46, C['red'], None)
        c.ball(24, 23, 11, 9, C['red'], gloss=False, line=None)


def core(c):        # Linh Lực
    for k in range(3):
        a = [(24 + 19 * math.cos(q + k * 2.1), 24 + 8 * math.sin(q + k * 2.1)) for q in np.linspace(0, 1.7, 8)]
        c.stroke(a, 1.8, C['cyan'], 'leaf', .1)
    c.ball(24, 24, 9.4, None, C['blue'])
    c.ball(24, 24, 5, None, C['cyan'], gloss=False, line=None)
    for x, y in ((10, 11), (38, 12), (37, 38), (11, 37)):
        c.lines([((x - 2, y), (x + 2, y)), ((x, y - 2), (x, y + 2))], C['cyan'], -5)


def shield(c):      # Hộ Thể
    c.stroke([(24, 5), (24, 22), (24, 44)], 17, 'C9A24A', 'round', 0)
    c.stroke([(24, 9), (24, 22), (24, 40)], 13, '3F7F6E', 'round', .04, 0, 'soft')
    c.facet([(24, 13), (32, 23), (24, 34), (16, 23)], .7, C['gold'], 'soft')
    c.ball(24, 23, 4, None, C['cream'], gloss=False)


def boot(c):        # Thân Pháp
    c.stroke([(26, 7), (25, 22), (24, 32)], 7.4, '6E8FC0', 'even')
    c.stroke([(27, 35), (17, 36), (8, 37)], 6, '6E8FC0', 'even')
    c.stroke([(33, 42), (20, 43), (6, 42)], 2.4, C['cream'], 'even')
    c.stroke([(18, 10), (26, 11), (34, 10)], 3, C['gold'], 'even')
    for y, n in ((15, 13), (21, 11), (27, 9)):
        c.leaf(31, y, 72, n, 3.4, C['white'], -.6, .05)


def eye(c):         # Ngộ Tính
    c.stroke([(4, 26), (24, 25), (44, 26)], 12, C['cream'], 'round', .1)
    c.ball(24, 25, 9, None, C['violet'], gloss=False, line='soft')
    c.ball(24, 25, 4, None, '20182A', gloss=False, line=None, tone=-.2)
    c.dots([(21, 22), (22, 22), (21, 23)], C['white'], 5)
    for a in (-40, 0, 40):
        c.leaf(24 + a * .3, 10, a, 8, 2, C['gold'], 0, .1, 0)


def sprout(c):      # Linh Căn
    c.ball(24, 41, 15, 5, WOODY, gloss=False)
    c.stroke([(24, 40), (24, 28), (24, 20)], 2.2, G['fresh'], 'stem')
    for a, n in ((-54, 21), (52, 21), (0, 17)):
        c.leaf(24, 24 if a else 20, a, n, 6.4, G['fresh'], .2, .04)
    for k in (-1, 1):
        c.lines([((24 + k * 6, 43), (24 + k * 10, 47))], C['cyan'], -4)


def book(c):        # Dược Phổ
    c.facet([(7, 9), (38, 6), (41, 38), (10, 42)], .45, '2F7A5E')
    c.facet([(38, 6), (42, 9), (45, 40), (41, 38)], .85, C['cream'])
    c.facet([(10, 42), (41, 38), (45, 40), (14, 45)], .75, C['cream'])
    c.facet([(12, 13), (33, 11), (35, 34), (14, 37)], .58, '2F7A5E', 'soft')
    c.leaf(23, 32, -34, 15, 4.4, C['lime'], .1, .06)
    c.leaf(24, 32, 30, 15, 4.4, C['lime'], .1, .06)
    c.leaf(23.5, 30, 0, 14, 4, C['lemon'], 0, .06)


def cauldron(c):    # Luyện đan
    flame(c, 24, 46, 8, 15, 'orange', 'lemon')
    for x in (12, 36):
        c.stroke([(x, 33), (x + (x - 24) * .16, 44)], 2.8, BRONZE, 'even')
    c.ball(24, 27, 17, 11, BRONZE)
    c.ball(24, 17, 14, 4, '5A4024', gloss=False)
    c.ball(24, 13, 9, 5, BRONZE)
    c.ball(24, 7, 3, None, C['gold'])


def fountain(c):    # Linh Tuyền
    c.ball(24, 37, 20, 8, STONE, gloss=False)
    c.ball(24, 35, 15, 5, C['cyan'], gloss=False, flat=.5)
    c.stroke([(24, 6), (24, 18), (24, 34)], 8, C['cyan'], 'petal')
    c.dots([(21, 24), (21, 25), (20, 26)], C['white'], 5)


def hut(c):         # Tọa thiền
    c.ball(24, 41, 18, 5, C['gold'], gloss=False)
    c.facet([(13, 40), (24, 18), (35, 40)], .55, '4F79B0')
    c.ball(24, 14, 7, 7.4, 'F0C9A0', gloss=False)
    c.ball(24, 9, 7, 4.4, '2A2030', gloss=False, line=None)
    c.ball(24, 4, 3, None, '2A2030', gloss=False)
    c.stroke([(14, 34), (24, 37), (34, 34)], 3, '6E9AD0', 'even')
    c.lines([((20, 15), (22, 15)), ((26, 15), (28, 15))], '2A2030', 0)


def orders(c):      # Đơn hàng
    c.stroke([(6, 9), (24, 8), (42, 9)], 3.4, C['red'], 'even')
    c.facet([(9, 11), (39, 11), (39, 38), (9, 38)], .72, 'F4E7C3')
    c.stroke([(6, 40), (24, 40), (42, 40)], 3.4, C['red'], 'even')
    for y, x1 in ((17, 34), (22, 31), (27, 34)):
        c.lines([((14, y), (x1, y))], '8A6A48', 1)
    c.ball(32, 32, 4, None, C['red'], gloss=False, line='soft')


def orrery(c):      # Thiên thời
    c.ball(24, 24, 20, None, '243A66', gloss=False)
    c.ball(24, 24, 20, None, '243A66', gloss=False, line=None, flat=.8, tone=-.1)
    c.ball(15, 22, 7, None, C['gold'], line='soft')
    c.ball(33, 25, 6.4, None, 'E9E3C4', line='soft', gloss=False)
    for x, y in ((25, 10), (30, 13), (22, 38), (31, 37), (12, 34), (37, 16)):
        c.dots([(x, y)], C['lemon'], 5)


def ghost(c):       # Yêu quái
    with c.group(C['violet']):
        c.ball(24, 22, 16, 16, C['violet'], line=None)
        for x in (12, 24, 36):
            c.stroke([(x, 24), (x, 36), (x - 2, 44)], 5.4, C['violet'], 'stem', -.04, 0, None)
    for s in (-1, 1):
        c.facet([(24 + s * 10, 10), (24 + s * 17, 2), (24 + s * 15, 15)], .7, C['magenta'])
        c.facet([(24 + s * 3, 22), (24 + s * 11, 17), (24 + s * 10, 26)], .95, C['lemon'], 'soft')
    c.stroke([(17, 31), (24, 34), (31, 31)], 1.7, '20182A', 'even', -.2, 0, None)


def star(c):        # Điểm
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        b0, b1 = a - math.pi / 5, a + math.pi / 5
        c.facet([(24, 25), (24 + 9 * math.cos(b0), 25 + 9 * math.sin(b0)), (24 + 20 * math.cos(a), 25 + 20 * math.sin(a))], .74, C['gold'])
        c.facet([(24, 25), (24 + 20 * math.cos(a), 25 + 20 * math.sin(a)), (24 + 9 * math.cos(b1), 25 + 9 * math.sin(b1))], .48, C['gold'])


def essence(c):     # Kinh nghiệm
    c.facet([(24, 3), (38, 20), (24, 45), (10, 20)], .5, C['jade'])
    c.facet([(24, 3), (24, 20), (10, 20)], .86, C['jade'], None)
    c.facet([(24, 3), (38, 20), (24, 20)], .66, C['jade'], None)
    c.facet([(10, 20), (24, 20), (24, 45)], .60, C['jade'], None)
    c.facet([(24, 20), (38, 20), (24, 45)], .30, C['jade'], None)


def sword(c):       # Trấn yêu
    c.stroke([(41, 6), (27, 20), (15, 32)], 4, C['silver'], 'even', .05)
    c.lines([((40, 8), (16, 32))], C['white'], 5)
    c.stroke([(9, 26), (15, 32), (22, 38)], 2.6, C['gold'], 'even')
    c.stroke([(13, 34), (9, 38), (6, 42)], 2.8, C['crimson'], 'even')
    c.ball(6, 42, 3, None, C['gold'])


def lock(c):
    c.stroke([(15, 24), (15, 11), (24, 6), (33, 11), (33, 24)], 3, SLATE, 'even')
    c.facet([(9, 22), (39, 22), (38, 42), (10, 42)], .55, C['gold'])
    c.ball(24, 30, 4, None, '3A2A1A', gloss=False, line=None)
    c.stroke([(24, 31), (24, 38)], 2, '3A2A1A', 'even', -.2, 0, None)


def pouch(c):       # Túi hạt
    c.ball(24, 30, 16, 14, 'B98549')
    c.facet([(15, 7), (33, 7), (29, 18), (19, 18)], .62, 'B98549')
    c.stroke([(15, 17), (24, 19), (33, 17)], 2.4, C['red'], 'even')
    c.ball(24, 31, 9.4, 8, 'F0DDB0', gloss=False, line='soft', flat=.5)


def shovel(c):      # Nhổ cây
    c.stroke([(40, 6), (28, 19), (18, 29)], 2.6, WOODY, 'even')
    c.stroke([(35, 4), (40, 6), (43, 11)], 2.4, WOODY, 'even')
    c.stroke([(22, 25), (14, 33), (6, 43)], 7.4, C['silver'], 'petal')


def gift(c):
    c.facet([(8, 20), (40, 20), (38, 43), (10, 43)], .5, C['red'])
    c.facet([(5, 13), (43, 13), (43, 21), (5, 21)], .66, C['red'])
    c.stroke([(24, 13), (24, 28), (24, 43)], 3.2, C['gold'], 'even')
    for s in (-1, 1):
        c.leaf(24, 13, s * 58, 14, 4, C['gold'], 0, .05)


def crown(c):       # Yêu Vương
    for x, h in ((12, 20), (24, 27), (36, 20)):
        c.facet([(x - 7, 36), (x, 36 - h), (x + 7, 36)], .66, C['gold'])
        c.ball(x, 36 - h, 2.6, None, C['red'], gloss=False)
    c.facet([(6, 30), (42, 30), (40, 41), (8, 41)], .5, C['gold'])
    for x, t in ((14, 'jade'), (24, 'red'), (34, 'jade')):
        c.ball(x, 36, 2.6, None, C[t], gloss=False, line='soft')


def arrow(c):
    c.facet([(30, 6), (36, 12), (19, 24), (12, 24)], .7, C['gold'])
    c.facet([(12, 24), (19, 24), (36, 36), (30, 42)], .46, C['gold'])


def plus(c):
    c.facet([(20, 8), (28, 8), (28, 40), (20, 40)], .6, C['lime'])
    c.facet([(8, 20), (40, 20), (40, 28), (8, 28)], .6, C['lime'])
    c.facet([(20, 9), (28, 9), (28, 39), (20, 39)], .6, C['lime'], None)


def blade(c, hilt, tip, tint, wide):
    """Một thanh kiếm mũi nhọn từ chuôi đến mũi: hai mặt lưỡi, chắn tay và cán."""
    n = math.dist(hilt, tip)
    ux, uy = (tip[0] - hilt[0]) / n, (tip[1] - hilt[1]) / n
    at = lambda d, side=0.: (hilt[0] + ux * d - uy * side, hilt[1] + uy * d + ux * side)
    for side, light in ((-1, .82), (1, .5)):
        c.facet([at(10), at(10, side * wide), at(n - wide * 2, side * wide), at(n)], light, C[tint])
    c.stroke([at(10, -wide * 1.9), at(10), at(10, wide * 1.9)], 2.5, C['gold'], 'even')
    c.stroke([at(9), at(6), at(3)], 2.7, C['crimson'], 'even')
    c.ball(*at(1.4), 2.4, None, C['gold'])


def ride(c):        # Ngự kiếm: thanh kiếm bay ngang trên mây, kéo theo gió
    for y, x0, x1 in ((8, 9, 23), (14, 3, 15)):
        c.stroke([(x0, y), ((x0 + x1) / 2, y - 1), (x1, y)], 2, 'BFE3D6', 'even', .08)
    cloud(c, 24, 38, .9, 'E4F1F6')
    blade(c, (3, 27), (46, 17), 'silver', 4.4)


def volley(c):      # Phi kiếm: ba thanh kiếm xòe ra
    blade(c, (18, 44), (6, 11), 'cyan', 3.7)
    blade(c, (30, 44), (42, 11), 'cyan', 3.7)
    blade(c, (24, 46), (24, 3), 'silver', 4)


def double(c):      # Phân thân: một người và bóng của mình
    def person(x, robe, hair, skin, sash):
        c.facet([(x - 10, 45), (x - 5, 21), (x + 5, 21), (x + 10, 45)], .55, robe)
        c.stroke([(x - 7, 33), (x, 35), (x + 7, 33)], 2.6, sash, 'even')
        c.ball(x, 14, 6.6, 7, skin, gloss=False)
        c.ball(x, 9.4, 6.6, 4.4, hair, gloss=False, line=None)
        c.ball(x, 4.4, 2.8, None, hair, gloss=False)
    person(34, '8FDCCB', '5FB5A6', 'CDF3E8', 'DDFBF2')
    person(17, '3F7F6E', '2A2030', 'F0C9A0', C['gold'])


# Thứ tự này phải khớp enum Glyph trong Art.cs
ICONS = (
    ('Clear', lambda c: sunny(c)), ('Cloudy', lambda c: (sunny(c, 32, 14, 7, 8), cloud(c, 21, 28, 1.15))), ('Rain', rain), ('Storm', lambda c: rain(c, True)),
    ('Mist', mist), ('Heat', heat), ('Gale', wind), ('Snow', snow),
    ('Spring', blossom), ('Summer', lotus_icon), ('Autumn', maple), ('Winter', snow), ('Sun', lambda c: sunny(c, tint='amber')), ('Moon', moon),
    ('Body', bone), ('Power', core), ('Guard', shield), ('Agility', boot), ('Insight', eye), ('Root', sprout),
    ('Book', book), ('Cauldron', cauldron), ('Fountain', fountain), ('Meditate', hut), ('Orders', orders), ('Sky', orrery), ('Monster', ghost),
    ('Star', star), ('Essence', essence), ('Sword', sword), ('Lock', lock), ('Pouch', pouch), ('Shovel', shovel), ('Gift', gift), ('Crown', crown),
    ('Arrow', arrow), ('Plus', plus), ('Ride', ride), ('Volley', volley), ('Double', double),
)
