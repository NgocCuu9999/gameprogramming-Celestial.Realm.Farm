"""Takes the white fox out of the two generated pictures that showed it. Everything else stays as it was generated.

usage: python retouch.py title <generated Dawn.png> <result.png>
       python retouch.py items <generated Items.png> <result.png>

Title: the robe is continued along its own edge first. Clouds and meadow are then grown over the rest,
patch by patch, out of the clouds and the grass next to the fox. No pixel comes from another picture.
Items: the cell of the fox is left empty, so the other fifteen pictures keep their places.
"""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

# All positions were measured in a window of the picture that was enlarged four times.
LEFT, TOP, ZOOM = 780, 420, 4
FOX = [(590, 384), (640, 372), (668, 350), (728, 338), (800, 276), (818, 288), (818, 340), (900, 322), (900, 360), (868, 440), (872, 500),
       (850, 530), (905, 570), (925, 585), (920, 540), (945, 470), (985, 432), (1003, 420), (1020, 424), (1095, 424), (1142, 450), (1136, 476), (1100, 484),
       (1130, 545), (1142, 640), (1124, 712), (1080, 775), (1040, 790), (960, 786), (760, 794), (668, 786), (648, 752), (658, 690), (636, 600),
       (606, 570), (606, 520), (640, 496), (600, 440)]
HORIZON = [(0, 690), (430, 676), (600, 664), (700, 652), (800, 655), (900, 642), (1000, 648), (1100, 640), (1300, 650)]
# The left edge of the robe: seen down to the tail, continued behind it.
SEEN = [(1108, 300), (1085, 340), (1064, 385), (1049, 416)]
HIDDEN = [(1049, 416), (1026, 470), (1006, 530), (990, 590), (981, 640), (979, 690), (986, 724)]
SKIRT = HIDDEN + [(1060, 733), (1130, 738), (1205, 735), (1205, 416)]


def at(points):
    return [((x / ZOOM) + LEFT, (y / ZOOM) + TOP) for x, y in points]


def edge(points, y):
    xs, ys = zip(*at(points))
    return np.interp(y, ys, xs)


def outline(size, points, grow=0):
    mask = Image.new('L', size, 0)
    ImageDraw.Draw(mask).polygon(at(points), fill=255)
    if grow:
        mask = mask.filter(ImageFilter.MaxFilter(grow))
    return np.asarray(mask) > 127


def hem(pic, hole):
    """The sunlit edge and the fold next to it run on behind the tail. Every row is measured from the edge."""
    first, last = int(at(SEEN)[0][1]) + 6, int(at(SEEN)[-1][1]) - 2
    low, high = last + 1, int(at(HIDDEN)[-1][1]) + 1
    for y in range(low, high + 1):
        row = last - (last - first) * (y - low) / (high - low)
        start, origin = edge(HIDDEN if y >= at(HIDDEN)[0][1] else SEEN, y), edge(SEEN, row)
        a, part = int(row), row - int(row)
        for x in range(int(np.floor(start)) - 1, int(start) + 17):
            if not hole[y, x]:
                continue
            column = origin + x - start
            b, rest = int(np.floor(column)), column - np.floor(column)
            colour = sum(pic[a + i, b + k] * abs(1 - i - part) * abs(1 - k - rest) for i in (0, 1) for k in (0, 1))
            # Darker towards the meadow, like the part of the robe that can be seen.
            pic[y, x] = colour * (1 - .45 * max(0.0, (y - (high - 30)) / 30))
            hole[y, x] = False


def grow(pic, hole, source, stop, patch, slack=.12, seed=3):
    """Fills the hole from its edge inwards with good patches of the source. What lies under "stop" is not looked at.
    With more slack a patch may match less well, which keeps the same one from being used over and over."""
    random = np.random.default_rng(seed)
    ys, xs = np.nonzero(source)
    offsets = np.arange(-patch, patch + 1)
    dy, dx = np.meshgrid(offsets, offsets, indexing='ij')
    whole = source[ys[:, None, None] + dy, xs[:, None, None] + dx].all(axis=(1, 2))
    ys, xs = ys[whole], xs[whole]
    library = pic[ys[:, None, None] + dy, xs[:, None, None] + dx].astype(np.float32)
    weight = np.exp(-(dy ** 2 + dx ** 2) / (2 * (patch * .8) ** 2)).astype(np.float32)
    core = dy ** 2 + dx ** 2 <= (patch * .62) ** 2
    usable = ~hole & ~stop
    while hole.any():
        near = np.zeros(hole.shape, bool)
        for axis in (0, 1):
            for way in (-1, 1):
                near |= np.roll(usable, way, axis)
        rim = np.argwhere(hole & near)
        if not len(rim):
            rim = np.argwhere(hole)
        # The place with the most known neighbours goes first.
        count = np.array([usable[y - patch:y + patch + 1, x - patch:x + patch + 1].sum() for y, x in rim])
        y, x = rim[int(np.argmax(count + random.random(len(count)) * .5))]
        box = (slice(y - patch, y + patch + 1), slice(x - patch, x + patch + 1))
        have = usable[box] * weight
        seen = have > 0
        cost = (((library[:, seen] - pic[box][seen].astype(np.float32)) ** 2).sum(axis=2) * have[seen]).sum(axis=1)
        best = np.argpartition(cost, 24)[:24]
        chosen = library[random.choice(best[cost[best] <= cost[best].min() * (1 + slack) + 1])]
        take = hole[box] & core
        pic[box][take] = chosen[take]
        usable[box] |= take
        hole[box] &= ~core


def title(name, result):
    picture = Image.open(name).convert('RGB')
    pic = np.asarray(picture).astype(float)
    size = picture.size
    fox = outline(size, FOX, 5)
    yy, xx = np.mgrid[0:size[1], 0:size[0]]
    # Tufts of grass stand out against the clouds.
    random = np.random.default_rng(11)
    tufts = np.repeat(random.choice([0, 0, 0, 1, 1, 2, 3], size[0] // 2 + 1), 2)[:size[0]]
    line = (np.interp(xx[0], *zip(*at(HORIZON))) - tufts)[None, :]
    above = yy < line
    skirt = outline(size, SKIRT) & fox
    cloth = (xx > LEFT + 281) & (xx < LEFT + 302) & (yy > TOP + 92) & (yy < TOP + 180) & ~fox
    hole = skirt.copy()
    hem(pic, hole)
    grow(pic, hole, cloth, np.zeros(hole.shape, bool), 3)
    figure = xx >= np.array([edge(SEEN, y) if y < at(SEEN)[-1][1] else edge(HIDDEN, y) for y in range(size[1])])[:, None] - 2
    clouds = (xx > LEFT - 40) & (xx < LEFT + 250) & (yy > TOP + 62) & (yy < TOP + 146) & ~fox & ~figure
    meadow = (xx > LEFT + 108) & (xx < LEFT + 300) & (yy > line + 2) & (yy < TOP + 216) & ~fox & ~outline(size, SKIRT, 7)
    meadow &= ~((xx > LEFT + 285) & (yy < TOP + 200))
    grow(pic, fox & ~skirt & above, clouds, figure | ~above, 6)
    grow(pic, fox & ~skirt & ~above, meadow, figure & (yy < TOP + 183) | above, 6, .4)
    Image.fromarray(np.clip(pic, 0, 255).astype('uint8')).save(result, optimize=True)


def items(name, result):
    picture = Image.open(name).convert('RGBA')
    wide, high = picture.size
    row, column = 3, 1
    box = tuple(round(v) for v in (column * wide / 4, row * high / 4, (column + 1) * wide / 4, (row + 1) * high / 4))
    picture.paste((0, 0, 0, 0), box)
    picture.save(result, optimize=True)


if __name__ == '__main__':
    {'title': title, 'items': items}[sys.argv[1]](*sys.argv[2:])
