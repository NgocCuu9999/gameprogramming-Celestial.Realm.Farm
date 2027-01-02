"""Vẽ lại toàn bộ hình do dự án tự tạo và ghi vào thư mục Assets.

    python make.py            vẽ tất cả
    python make.py herbs      chỉ 200 linh dược, yêu quái, loài vật và bảng số liệu
    python make.py extra      24 loài của bốn nhóm mới và bảng số liệu của chúng
    python make.py figures    cư dân, trấn thủ, pháp bảo, hình trận, khiên đỡ sét, linh tinh, đất vỡ và đan độ kiếp
    python make.py icons | props | garden | summit
"""
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image

import catalog
import creatures
import icons
import props
from pixel import Canvas
from plants import seedling

ROOT = Path(__file__).resolve().parents[2]
ART = ROOT / 'Assets/Resources/Art'
CELL, SIDE = 192, 8
FAMILIES = ('leaf', 'root', 'mush', 'tree', 'shoot', 'vine', 'grain', 'lotus', 'cactus', 'crystal', 'bulb', 'flame')


def small(index):
    """Ô thứ index của bộ ảnh chung: 200 linh dược, 12 cây non, 11 yêu quái, 16 khung hình thú."""
    n = index
    if n < 200:
        return catalog.paint(catalog.HERBS[n], n + 3)
    c, n = Canvas(index), n - 200
    if n < 12:
        seedling(c, FAMILIES[n])
    elif n < 23:
        creatures.MONSTERS[n - 12](c)
    else:
        creatures.ANIMALS[(n - 23) // 2][1](c, (n - 23) % 2)
    return c.image()


def bleed(rgba):
    """Màu của điểm trong suốt lấy theo điểm kề, để viền không bị sẫm khi thu nhỏ."""
    out = rgba.copy()
    solid = out[..., 3] > 0
    for _ in range(4):
        for axis, step in ((0, 1), (0, -1), (1, 1), (1, -1)):
            near, colour = np.roll(solid, step, axis), np.roll(out[..., :3], step, axis)
            take = near & ~solid
            out[take, :3] = colour[take]
            solid = solid | take
    return out


def herbs(pool):
    count = 200 + 12 + len(creatures.MONSTERS) + 2 * len(creatures.ANIMALS)
    cells = list(pool.map(small, range(count), chunksize=12))
    for page in range(4):
        sheet = np.zeros((SIDE * CELL, SIDE * CELL, 4), np.uint8)
        for i, cell in enumerate(cells[page * 64:page * 64 + 64]):
            y, x = i // SIDE * CELL, i % SIDE * CELL
            sheet[y:y + CELL, x:x + CELL] = bleed(cell)
        Image.fromarray(sheet).save(ART / f'Herbs{page}.png', optimize=True)
    rows = []
    for i, row in enumerate(catalog.HERBS):
        cost, price, seconds, exp, points = catalog.numbers(i + 2, row)
        rows.append(f'            new Herb("{row.name}", "{row.note}", {cost}, {price}, {seconds}, {exp}, {points}, '
                    f'{row.rank}, {row.season}, {FAMILIES.index(row.family)}, {str(row.night).lower()}),')
    (ROOT / 'Assets/Scripts/Core/HerbTable.cs').write_text(
        '// Tệp này do ArtSource/draw/make.py ghi ra. Sửa danh mục trong ArtSource/draw/catalog.py rồi chạy lại.\n'
        'namespace CelestialFarm\n{\n    static class HerbTable\n    {\n'
        '        // Tên, công dụng, giá hạt, giá bán, giây, kinh nghiệm, điểm, phẩm, mùa ưa, họ cây non, cây đêm\n'
        '        public static readonly Herb[] New =\n        {\n' + '\n'.join(rows).rstrip(',') +
        '\n        };\n    }\n}\n', encoding='utf-8')


def extra(pool):
    import valley
    sheet = np.zeros((3 * CELL, SIDE * CELL, 4), np.uint8)
    rows = []
    for i, (row, level) in enumerate(zip(valley.CROPS, valley.LEVELS)):
        cell = catalog.paint(row, 203 + i)
        y, x = i // SIDE * CELL, i % SIDE * CELL
        sheet[y:y + CELL, x:x + CELL] = bleed(cell)
        cost, price, seconds, exp, points = catalog.numbers(level, row)
        rows.append(f'            new Herb("{row.name}", "{row.note}", {cost}, {price}, {seconds}, {exp}, {points}, '
                    f'{row.rank}, {row.season}, {FAMILIES.index(row.family)}, {str(row.night).lower()}),')
    Image.fromarray(sheet).save(ART / 'HerbsValley.png', optimize=True)
    (ROOT / 'Assets/Scripts/Core/ValleyTable.cs').write_text(
        '// Sinh từ ArtSource/draw/valley.py bằng make.py extra.\n'
        'namespace CelestialFarm\n{\n    static class ValleyTable\n    {\n'
        '        public static readonly Herb[] New =\n        {\n' + '\n'.join(rows).rstrip(',') +
        '\n        };\n    }\n}\n', encoding='utf-8')


def figures(pool):
    from spirits import sprite
    sheet = np.zeros((8 * CELL, SIDE * CELL, 4), np.uint8)
    for i, cell in enumerate(pool.map(sprite, range(60), chunksize=5)):
        y, x = i // SIDE * CELL, i % SIDE * CELL
        sheet[y:y + CELL, x:x + CELL] = bleed(cell)
    Image.fromarray(sheet).save(ART / 'Spirits.png', optimize=True)


def icon(index):
    c = Canvas(index + 1, 48, 48)
    icons.ICONS[index][1](c)
    return bleed(c.image())


def write_icons(pool):
    sheet = np.zeros((5 * 96, 8 * 96, 4), np.uint8)
    for i, cell in enumerate(pool.map(icon, range(len(icons.ICONS)))):
        sheet[i // 8 * 96:i // 8 * 96 + 96, i % 8 * 96:i % 8 * 96 + 96] = cell
    Image.fromarray(sheet).save(ART / 'Icons.png', optimize=True)


def prop(name):
    w, h, draw = props.PROPS[name]
    c = Canvas(list(props.PROPS).index(name) + 1, w, h)
    draw(c)
    return name, bleed(c.image())


def write_props(pool):
    folder = ROOT / 'Assets/Art/Props'
    folder.mkdir(parents=True, exist_ok=True)
    for name, picture in pool.map(prop, props.PROPS):
        Image.fromarray(picture).save(folder / f'{name}.png', optimize=True)


def write_garden(_):
    import garden
    Image.fromarray(garden.build(ROOT / 'ArtSource/Garden-goc.png')).save(ART / 'Garden.png', optimize=True)


def write_summit(_):
    import summit
    Image.fromarray(summit.build()).save(ART / 'Summit.png', optimize=True)


STEPS = dict(herbs=herbs, extra=extra, figures=figures, icons=write_icons, props=write_props, garden=write_garden, summit=write_summit)

if __name__ == '__main__':
    with ProcessPoolExecutor(6) as pool:
        for name in sys.argv[1:] or STEPS:
            STEPS[name](pool)
            print('done', name, flush=True)
