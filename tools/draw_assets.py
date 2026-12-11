"""Rebuild the original pixel art. Run with Python and Pillow."""
from pathlib import Path
from random import Random

from PIL import Image, ImageColor, ImageDraw, ImageFont, ImageOps


ROOT = Path(__file__).resolve().parents[1] / "Textures"
INK, EDGE, STEEL, LIGHT = "#19191c", "#343337", "#545757", "#878579"
SOIL, DIRT, BEAM = "#49332a", "#73503b", "#9d7252"
LEAF, MOSS, TIP, LAMP = "#33513e", "#507150", "#81965d", "#d0b779"
CINDER, EMBER = "#875452", "#c17a69"
BRASS, GOLD, METAL = "#a47b45", "#e4b46a", "#58716b"


def new(size):
    image = Image.new("RGBA", size)
    return image, ImageDraw.Draw(image)


def save(image, name, size=None):
    path = ROOT / (name + ".png")
    path.parent.mkdir(parents=True, exist_ok=True)
    if size:
        image = image.resize(size, Image.Resampling.NEAREST)
    image.save(path)


def bed(draw, x, y, width, deep=4):
    draw.polygon([(x, y + deep), (x + 4, y), (x + width - 3, y),
                  (x + width, y + deep), (x + width, y + deep + 5),
                  (x, y + deep + 5)], fill=INK)
    draw.polygon([(x + 2, y + deep), (x + 5, y + 1), (x + width - 4, y + 1),
                  (x + width - 2, y + deep)], fill=DIRT)
    draw.rectangle((x + 2, y + deep + 1, x + width - 2, y + deep + 3), fill=STEEL)
    draw.line((x + 2, y + deep + 1, x + width - 2, y + deep + 1), fill=LIGHT)
    for offset in range(5, width - 3, 5):
        draw.point((x + offset, y + 2 + offset % 2), fill=SOIL)


def cellar(level):
    image, draw = new((256, 48))
    draw.rectangle((0, 0, 255, 47), fill=INK)
    draw.rectangle((1, 1, 254, 31), fill="#302b28")
    draw.polygon([(0, 35), (41, 28), (214, 28), (255, 36), (255, 47), (0, 47)],
                 fill="#403a34")
    rng = Random(231)
    for y in range(5, 28, 6):
        for x in range(-8 + (y % 4) * 4, 253, 12):
            draw.rectangle((x, y, x + 10, y + 3),
                           fill=rng.choice(("#403630", "#3b332f", "#372f2e", "#4a3e34")))
    for x in range(6, 251, 48):
        draw.line((128 + (x - 128) // 2, 29, x, 47), fill="#2a2827")
    for x, y in ((10, 4), (239, 4)):
        draw.rectangle((x, y, x + 6, 33), fill=INK)
        draw.line((x + 2, y, x + 2, 32), fill=STEEL)
    draw.line((13, 5, 242, 5), fill=INK, width=3)
    draw.line((13, 4, 242, 4), fill=STEEL)
    draw.rectangle((22, 7, 47, 33), fill=INK)
    draw.rectangle((24, 9, 45, 31), fill=EDGE)
    for y in range(11, 33, 5):
        draw.line((25, y, 44, y), fill=INK)
        draw.line((26, y + 1, 43, y + 1), fill=STEEL)
    draw.rectangle((39, 21, 42, 23), fill=BEAM)
    for x in (74, 128, 191):
        draw.line((x, 6, x, 12), fill=INK, width=2)
        draw.rectangle((x - 8, 12, x + 8, 15), fill=INK)
        draw.line((x - 6, 14, x + 6, 14), fill=LAMP if level else EDGE)
        if level:
            overlay, flare = new((256, 48))
            flare.polygon([(x - 6, 15), (x + 6, 15), (x + 24, 40), (x - 24, 40)],
                          fill=(210, 173, 95, 29))
            image.alpha_composite(overlay)
    if level:
        for index in range(level * 2):
            x = 56 + 28 * index
            bed(draw, x, 34, 23)
    else:
        draw.rectangle((91, 21, 163, 28), fill=INK)
        draw.rectangle((93, 22, 161, 27), fill=STEEL)
        for x in range(94, 157, 8):
            draw.line((x, 27, x + 5, 22), fill=LAMP, width=3)
    draw.line((1, 46, 254, 46), fill=EDGE)
    save(image, f"Paper/cellar_{level}", (512, 96))


def tray():
    image, draw = new((64, 64))
    draw.ellipse((4, 49, 61, 59), fill=(18, 12, 12, 100))
    draw.polygon([(3, 42), (16, 32), (60, 33), (61, 46), (53, 56), (5, 56)], fill=INK)
    draw.polygon([(5, 42), (17, 34), (57, 35), (50, 44)], fill=BRASS)
    draw.polygon([(10, 41), (19, 35), (54, 36), (49, 42)], fill=SOIL, outline=INK)
    draw.polygon([(53, 45), (59, 38), (59, 46), (53, 54)], fill="#344744")
    draw.rectangle((6, 45, 50, 53), fill=METAL)
    draw.line((6, 45, 50, 45), fill=GOLD)
    draw.line((7, 51, 49, 51), fill="#38443d")
    for x in (7, 25, 47):
        draw.rectangle((x, 45, x + 2, 54), fill=BRASS, outline=EDGE)
        draw.point((x + 1, 47), fill=GOLD)
    for x, y in ((19, 39), (22, 37), (33, 40), (36, 36), (42, 38), (48, 37), (14, 40)):
        draw.line((x, y, x + 2, y), fill=DIRT)
    draw.rectangle((33, 47, 42, 51), fill="#31372e", outline=INK)
    draw.line((35, 48, 39, 48), fill=BRASS)
    return image


def garden_sprite(crop, stage, foliage, highlight, fruit, form):
    image, draw = new((64, 64))
    rng = Random(crop)
    draw.ellipse((5, 54, 60, 63), fill=(25, 14, 14, 58))
    stems = [(26, 57, 19, -4), (41, 58, 15, 5)]
    if stage >= 2:
        stems = [(17, 55, 33, -6), (29, 53, 40, -4), (46, 55, 33, 5), (37, 59, 44, 2)]

    for x, y, height, bend in stems:
        top = y - height - (5 if stage == 3 else 0)
        if form == "cap":
            top = y - height // 2
            width = 4 + stage * 2
            draw.line((x, y, x + bend, top + 1), fill=SOIL, width=5)
            draw.line((x - 1, y - 2, x + bend - 1, top), fill="#d5b68f", width=2)
            draw.ellipse((x + bend - width, top - width // 2, x + bend + width, top + 4), fill=foliage, outline=INK)
            draw.line((x + bend - width + 2, top + 2, x + bend + width - 2, top + 2), fill=fruit)
            for dx, dy in ((-3, 0), (0, -2), (3, 0)):
                draw.point((x + bend + dx, top + dy), fill=highlight)
            continue

        draw.line((x, y, x + bend, top), fill=INK, width=4)
        draw.line((x - 1, y - 1, x + bend, top), fill=highlight, width=1)
        for index in range(stage + 2):
            end_y = y - 6 - index * ((y - top - 4) // (stage + 2))
            begin_x = x + bend * (y - end_y) // (y - top)
            span = (7 + stage * 2 - index // 2) * (-1 if (index + x) % 2 else 1)
            tip_x = begin_x + span
            tip_y = end_y - (7 if form == "blade" else rng.randint(2, 5))
            middle_x = begin_x + span // 2
            draw.polygon([(begin_x, end_y), (middle_x, tip_y - 2), (tip_x, tip_y),
                          (tip_x, tip_y + 3), (middle_x, end_y + 1)], fill=foliage, outline=INK)
            draw.line((begin_x, end_y, tip_x, tip_y), fill=highlight)
            draw.point((middle_x, tip_y), fill=fruit if form == "blade" else highlight)
            if stage != 3 or index % 2 == 0:
                continue
            if form == "pod":
                draw.polygon([(middle_x - 2, end_y - 1), (middle_x + 2, end_y - 2), (middle_x + 4, end_y + 3),
                              (middle_x + 1, end_y + 7), (middle_x - 2, end_y + 5)], fill=fruit, outline=INK)
                draw.line((middle_x, end_y, middle_x + 1, end_y + 4), fill="#f0c699")
            else:
                radius = 3 if form == "boll" else 2
                draw.ellipse((middle_x - radius, end_y, middle_x + radius, end_y + radius * 2), fill=fruit, outline=INK)
                draw.point((middle_x, end_y + 1), fill="#f5d6ac")
    return image


def crop_art():
    variants = {
        "fillerweed": (LEAF, TIP, "#b0a96b", "blade"),
        "nutrifruit": (MOSS, "#9aa76a", "#c67452", "berry"),
        "kotton": ("#58795b", "#96a364", "#dfd3b6", "boll"),
        "dream_cap": ("#826e8c", "#d4abbd", "#b78d89", "cap"),
        "coffee": ("#3d6148", "#81955a", "#ac5347", "berry"),
        "glasspod": ("#436d69", "#8fb596", "#89bcaa", "pod"),
        "cinderveil": ("#6e5048", "#ab7864", "#d97155", "pod"),
    }
    base = tray()
    save(base, "Paper/stage_0")
    for crop, palette in variants.items():
        for stage in range(1, 4):
            foliage = garden_sprite(crop, stage, *palette)
            save(room_foliage(crop, stage, *palette), f"Paper/plant_{crop}_{stage}")
            card = base.copy()
            card.alpha_composite(foliage.resize((52, 48), Image.Resampling.NEAREST), (5, -4))
            save(card, f"Paper/stage_{crop}_{stage}")


def blend(a, b, weight):
    return tuple(round(x + (y - x) * weight) for x, y in zip(ImageColor.getrgb(a), ImageColor.getrgb(b)))


def room_foliage(crop, stage, foliage, highlight, fruit, form):
    image, draw = new((256, 256))
    rng = Random(f"{crop}-{stage}")
    stems = [(100, 222, 66, -17), (156, 229, 48, 16)]
    if stage >= 2:
        stems = [(77, 212, 124, -22), (145, 211, 154, 9), (178, 221, 110, 22), (121, 233, 131, -12)]
    shade = blend(foliage, INK, .42)
    sun = blend(foliage, highlight, .70)
    for x, y, height, bend in stems:
        draw.ellipse((x - 21, y - 5, x + 23, y + 6), fill=(24, 16, 10, 48))
        draw.ellipse((x - 8, y - 4, x + 12, y + 3), fill=(22, 16, 12, 118))
    for x, y, height, bend in stems:
        height += 12 if stage == 3 else 0
        top = y - height
        crown = x + bend
        if form == "cap":
            top = y - height // 2
            width = 17 + 3 * stage
            draw.line((x, y, crown, top), fill=SOIL, width=13)
            draw.line((x - 3, y - 3, crown - 2, top), fill="#d5b68f", width=5)
            draw.ellipse((crown - width, top - width // 2, crown + width, top + 13),
                         fill=foliage, outline=INK, width=2)
            draw.arc((crown - width + 3, top - width // 2 + 3, crown + width - 3, top + 8), 185, 322,
                     fill=highlight, width=2)
            draw.ellipse((crown - width, top + 4, crown + width, top + 15), fill=fruit, outline=INK)
            for dx in range(-width + 4, width - 3, 5):
                draw.line((crown + dx, top + 11, crown + dx // 2, top + 8), fill=shade)
                fleck_y = top - 4 + rng.randrange(-4, 3)
                draw.ellipse((crown + dx - 1, fleck_y, crown + dx + 1, fleck_y + 1), fill=sun)
            continue

        knee = (x + bend // 4, y - height // 2)
        draw.line([(x, y), knee, (crown, top)], fill=shade, width=7)
        draw.line([(x - 2, y - 1), (knee[0] - 2, knee[1]), (crown, top)], fill=highlight, width=2)
        tiers = 2 if stage == 1 else 4
        for tier in range(tiers):
            lift = (tier + 1) / (tiers + .8)
            base_y = round(y - height * lift)
            base_x = round(x + bend * lift * lift)
            for side in (-1, 1):
                reach = (30 + stage * 2 - 3 * tier + rng.randrange(-5, 6)) * side
                rise = rng.randrange(8, 24) + (9 if form == "blade" else 0)
                tip = (base_x + reach, base_y - rise)
                mid = (base_x + reach // 2, base_y - rise // 2)
                spread = 4 if form == "blade" else 9 + rng.randrange(-2, 4)
                root = (base_x, base_y + (2 if side == 1 else 0))
                upper = (mid[0], mid[1] - spread)
                lower = (mid[0] + side * 4, mid[1] + spread)
                shoulder = (base_x + reach // 4, base_y - rise // 4 - spread // 2)
                draw.polygon([root, shoulder, upper, tip, lower], fill=shade, outline=INK)
                draw.polygon([root, shoulder, upper, tip, mid], fill=foliage)
                draw.line([shoulder, upper, tip], fill=sun, width=2)
                draw.line([root, mid, tip], fill=sun)
                for vein in (1, 2, 3):
                    vx = mid[0] + reach * (vein - 2) // 7
                    vy = mid[1] - rise * (vein - 2) // 7
                    draw.line((vx, vy, vx + side * 3, vy - spread // 2), fill=highlight)
                    draw.point((vx + side * 4, vy + spread // 2), fill=foliage)
                if stage != 3 or tier % 2 == 0:
                    continue
                fx, fy = mid[0], mid[1] + 8
                if form == "pod":
                    draw.polygon([(fx - 5, fy - 3), (fx + 4, fy - 8), (fx + 8, fy + 5), (fx + 2, fy + 16),
                                  (fx - 5, fy + 10)], fill=fruit, outline=INK)
                    draw.line((fx + 2, fy - 4, fx + 4, fy + 4, fx + 1, fy + 12), fill="#ead5a9", width=2)
                else:
                    radius = 8 if form == "boll" else 6
                    draw.ellipse((fx - radius, fy - radius, fx + radius, fy + radius), fill=fruit, outline=shade)
                    draw.arc((fx - radius + 1, fy - radius + 1, fx + radius - 1, fy + radius - 1), 195, 295,
                             fill="#f1d7ad", width=2)
    return image


def stock_art():
    for crop, palette in (("glasspod", ("#416768", "#769d96", "#bcd2a2")),
                          ("cinderveil", ("#703d41", "#a45b59", "#d28b6e"))):
        shadow, color, bright = palette
        image, draw = new((32, 32))
        draw.polygon([(8, 4), (22, 4), (24, 25), (21, 28), (8, 27), (6, 23)],
                     fill=shadow, outline=INK)
        draw.polygon([(8, 6), (19, 6), (21, 24), (8, 24)], fill=color)
        draw.rectangle((9, 12, 19, 20), fill=INK)
        draw.ellipse((11, 14, 17, 18), fill=bright)
        draw.line((9, 7, 19, 7), fill=bright)
        save(image, f"Items/btc_{crop}_seed", (16, 16))
        image, draw = new((32, 32))
        for x, y in ((8, 13), (16, 8), (20, 17), (11, 20)):
            draw.polygon([(x - 3, y + 4), (x - 4, y), (x + 2, y - 4),
                          (x + 5, y - 3), (x + 6, y + 1), (x + 1, y + 6)],
                         fill=shadow, outline=INK)
            draw.line((x - 2, y, x + 3, y - 2), fill=color, width=2)
            draw.point((x + 1, y - 2), fill=bright)
        save(image, f"Items/btc_{crop}", (16, 16))


def equipment():
    for name in ("cistern", "pump", "locker", "crates", "cutter", "seeder", "task_lamp",
                 "array", "tank_extension", "locker_extension", "crate_extension"):
        image, draw = new((56, 56))
        draw.ellipse((4, 45, 52, 52), fill=(18, 12, 12, 110))
        if name in ("cistern", "tank_extension"):
            draw.line((36, 11, 36, 6, 47, 6, 47, 43), fill=INK, width=7)
            draw.line((36, 11, 36, 6, 46, 6, 46, 43), fill=BRASS, width=3)
            draw.rounded_rectangle((9, 8, 41, 47), radius=7, fill=METAL, outline=INK, width=2)
            draw.rounded_rectangle((13, 12, 35, 40), radius=5, fill="#344e46", outline=INK)
            draw.rectangle((16, 25, 32, 38), fill="#6c8764")
            draw.line((16, 25, 32, 25), fill="#bbc68a")
            draw.line((16, 17, 16, 38), fill="#abb4a0", width=2)
            draw.rectangle((10, 11, 40, 15), fill=BRASS, outline=EDGE)
            draw.rectangle((10, 39, 40, 44), fill=BRASS, outline=EDGE)
            for x in (13, 22, 30, 37):
                draw.point((x, 13), fill=GOLD)
                draw.point((x, 41), fill=GOLD)
            draw.ellipse((40, 31, 51, 42), fill=INK, outline=CINDER, width=2)
            draw.line((45, 33, 45, 40), fill=EMBER)
        elif name in ("locker", "crates", "locker_extension", "crate_extension"):
            crate = "crate" in name
            top = 23 if crate else 9
            draw.polygon([(6, top + 8), (16, top), (48, top), (50, top + 32), (43, 48), (6, 48)],
                         fill=EDGE, outline=INK)
            draw.polygon([(8, top + 7), (17, top + 1), (47, top + 1), (39, top + 7)], fill=BEAM if crate else LIGHT)
            draw.rectangle((8, top + 9, 40, 45), fill=DIRT if crate else METAL)
            draw.line((41, top + 8, 41, 46), fill=BRASS)
            for y in range(top + 12, 44, 9):
                draw.rectangle((12, y, 37, y + 6), fill=SOIL if crate else "#344744", outline=EDGE)
                draw.line((13, y, 36, y), fill=BEAM if crate else "#819083")
                draw.rectangle((19, y + 2, 28, y + 4), fill=BRASS, outline=INK)
                draw.line((21, y + 2, 26, y + 2), fill=GOLD)
            for x in (9, 38):
                draw.point((x, 44), fill=GOLD)
                draw.point((x, top + 9), fill=GOLD)
        elif name in ("task_lamp", "array"):
            bright = GOLD if name == "task_lamp" else "#c2daa9"
            for x in (13, 43):
                draw.line((x, 6, x, 18), fill=INK, width=4)
                draw.line((x, 6, x, 18), fill=BRASS)
            draw.polygon([(5, 30), (13, 17), (44, 15), (51, 23), (49, 30), (10, 37)], fill=METAL, outline=INK)
            draw.polygon([(8, 29), (46, 23), (49, 26), (10, 34)], fill=bright, outline=BRASS)
            draw.line((10, 31, 47, 25), fill="#fff1c5", width=2)
            for x in (16, 22, 29, 36, 42):
                y = 18 - (x - 16) // 10
                draw.line((x, y + 2, x - 2, y + 8), fill=EDGE, width=2)
                draw.point((x, y + 1), fill=BRASS)
            if name == "array":
                draw.line((12, 38, 48, 32), fill=bright, width=2)
            draw.polygon([(12, 36), (49, 29), (53, 47), (3, 48)], fill=(197, 149, 77, 32))
        elif name == "pump":
            draw.line((9, 35, 9, 45, 46, 45, 46, 19, 36, 19), fill=INK, width=7)
            draw.line((9, 35, 9, 45, 46, 45, 46, 19, 36, 19), fill=BRASS, width=3)
            draw.rounded_rectangle((11, 20, 38, 42), radius=5, fill=METAL, outline=INK, width=2)
            draw.ellipse((14, 23, 31, 40), fill=STEEL, outline=BRASS, width=2)
            draw.ellipse((18, 27, 27, 36), fill=EDGE, outline=INK)
            draw.line((22, 26, 22, 36), fill=LIGHT)
            draw.line((17, 31, 27, 31), fill=LIGHT)
            draw.ellipse((31, 9, 44, 22), fill=LAMP, outline=INK, width=2)
            draw.line((37, 16, 40, 13), fill=INK)
            draw.point((34, 15), fill=CINDER)
        elif name == "cutter":
            draw.rectangle((8, 21, 44, 45), fill=METAL, outline=INK, width=2)
            draw.polygon([(8, 22), (14, 11), (46, 11), (51, 23), (41, 27)], fill=STEEL, outline=INK)
            draw.line((13, 21, 43, 21), fill=EMBER, width=2)
            draw.rectangle((11, 29, 41, 41), fill=EDGE, outline=INK)
            for x in range(13, 40, 6):
                draw.polygon([(x, 30), (x + 4, 30), (x + 2, 37)], fill=LIGHT, outline=INK)
            draw.line((12, 41, 41, 41), fill=BRASS)
        else:
            draw.rectangle((10, 33, 45, 46), fill=METAL, outline=INK, width=2)
            draw.polygon([(9, 11), (45, 11), (40, 26), (32, 32), (24, 32), (13, 23)], fill=BRASS, outline=INK)
            draw.polygon([(10, 11), (19, 7), (38, 7), (45, 11), (36, 16), (18, 16)], fill=SOIL, outline=INK)
            draw.line((11, 12, 18, 16, 35, 16, 44, 12), fill=GOLD)
            draw.line((16, 19, 23, 26, 28, 29), fill=GOLD)
            for x, y in ((18, 11), (24, 10), (28, 13), (31, 10), (36, 12)):
                draw.point((x, y), fill=LAMP)
            draw.line((21, 37, 21, 42, 34, 42, 34, 37), fill=INK, width=4)
            draw.line((21, 38, 21, 41, 34, 41, 34, 38), fill=GOLD)
        if "extension" in name:
            draw.rectangle((39, 38, 52, 51), fill="#374d48", outline=BRASS)
            draw.line((42, 44, 49, 44), fill=GOLD, width=2)
            draw.line((46, 41, 46, 48), fill=GOLD, width=2)
        save(image, "Paper/" + name)


def furnishings():
    image, draw = new((180, 250))
    # Traced in source-image pixels. The foreground rail interrupts the right edge.
    outlines = [
        [(264, 186), (264, 91), (260, 74), (250, 62), (237, 56), (148, 57), (130, 62),
         (118, 74), (113, 90), (115, 251), (121, 266), (136, 279), (151, 283), (226, 282)],
    ]
    for outline in outlines:
        points = [(x - 103, y - 44) for x, y in outline]
        draw.line(points, fill=(219, 159, 78, 70), width=6, joint="curve")
        draw.line(points, fill=(248, 219, 160, 194), width=2, joint="curve")
    save(image, "Paper/door_highlight")

    image, draw = new((640, 960))
    draw.rounded_rectangle((0, 0, 639, 959), radius=13, fill="#262821", outline=INK, width=3)
    rng = Random(621)
    for y in range(13, 947):
        toned = round(4 * (1 - y / 960))
        draw.line((12, y, 627, y), fill=(36 + toned, 38 + toned, 32 + toned))
    for _ in range(8300):
        x, y = rng.randrange(12, 628), rng.randrange(14, 946)
        draw.point((x, y), fill=rng.choice(("#292b24", "#252721", "#272922", "#282a24")))
    draw.rounded_rectangle((4, 4, 635, 955), radius=10, outline="#806552", width=2)
    draw.rounded_rectangle((7, 7, 632, 952), radius=7, outline="#464940", width=2)
    draw.line((13, 51, 626, 51), fill="#785e45")
    for x in (13, 626):
        for y in (24, 935):
            draw.ellipse((x - 3, y - 3, x + 3, y + 3), fill="#43382d", outline="#9a7e58")
            draw.line((x - 1, y + 1, x + 1, y - 1), fill="#b79b71")
    save(image, "Paper/control_bezel")


def workshop_preview():
    size = 1280
    with Image.open(ROOT / "Paper/scene_growroom.png") as scene:
        illustration = scene.crop((29, 0, 1111, scene.height)).convert("RGB")
    image = ImageOps.fit(illustration, (size, size), Image.Resampling.LANCZOS, centering=(.5, .15))
    veil = Image.new("L", (1, size))
    veil.putdata([round(245 * max(0, (y - 470) / (size - 470)) ** .79) for y in range(size)])
    image.paste("#171414", (0, 0, size, size), veil.resize(image.size, Image.Resampling.NEAREST))
    draw = ImageDraw.Draw(image)
    corner = 26
    for inset, color, weight in ((29, "#221916", 7), (35, "#977352", 2)):
        far = size - 1 - inset
        points = [(inset + corner, inset), (far - corner, inset), (far, inset + corner),
                  (far, far - corner), (far - corner, far), (inset + corner, far),
                  (inset, far - corner), (inset, inset + corner), (inset + corner, inset)]
        draw.line(points, fill=color, width=weight)
    for x in (74, size - 74):
        for y in (75, size - 75):
            draw.ellipse((x - 6, y - 6, x + 6, y + 6), fill="#332623", outline="#ae916b", width=2)
            draw.line((x - 2, y + 2, x + 2, y - 2), fill="#cdb088", width=2)

    def centered_title(value, y, font_size, color):
        font = ImageFont.load_default(size=font_size)
        draw.text((size // 2, y + 6), value, anchor="mm", font=font, fill="#181313",
                  stroke_width=4, stroke_fill="#181313")
        draw.text((size // 2, y), value, anchor="mm", font=font, fill=color,
                  stroke_width=1, stroke_fill=color)

    centered_title("B E L O W   T H E", 853, 66, "#dfad70")
    centered_title("COUNTER", 989, 175, "#f6dfb4")
    draw.line((133, 1114, 1147, 1114), fill="#98724e", width=2)
    draw.text((size // 2, 1167), "A PROBABLY STOLEN EXPANSION", anchor="mm",
              font=ImageFont.load_default(size=33), fill="#d5ba95")
    path = ROOT.parent / "workshop" / "preview.png"
    image.quantize(colors=256).save(path, optimize=True)


def showcase_images():
    destination = ROOT.parent / "docs" / "assets"
    destination.mkdir(parents=True, exist_ok=True)
    for room in ("sealed", "growroom", "expanded"):
        with Image.open(ROOT / f"Paper/scene_{room}.png") as illustration:
            size = (1280, 720) if room == "growroom" else (960, 540)
            illustration.convert("RGB").resize(size, Image.Resampling.LANCZOS).save(
                destination / f"{room}.webp", quality=87, method=6)


for room_level in range(4):
    cellar(room_level)
crop_art()
stock_art()
equipment()
furnishings()
workshop_preview()
showcase_images()
