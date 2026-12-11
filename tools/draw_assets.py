"""Rebuild the original pixel art. Run with Python and Pillow."""
from pathlib import Path
from random import Random

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1] / "Textures"
INK, EDGE, STEEL, LIGHT = "#19191c", "#343337", "#545757", "#878579"
SOIL, DIRT, BEAM = "#49332a", "#73503b", "#9d7252"
LEAF, MOSS, TIP, LAMP = "#33513e", "#507150", "#81965d", "#d0b779"
CINDER, EMBER = "#875452", "#c17a69"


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


def sprout(draw, x, y, stage, foliage=MOSS, fruit=LAMP):
    if stage == 0:
        return
    height = 4 + 3 * stage
    draw.line((x, y, x + 1, y - height), fill=INK, width=3)
    draw.line((x, y, x + 1, y - height), fill=LEAF)
    for index in range(stage + 1):
        dx = (-1 if index % 2 == 0 else 1) * (3 + index)
        yy = y - 3 - 3 * index
        draw.polygon([(x, yy + 1), (x + dx, yy - 3), (x + dx, yy),
                      (x + dx // 2, yy + 2)], fill=foliage, outline=INK)
        draw.point((x + dx, yy - 2), fill=TIP if foliage == MOSS else foliage)
        if stage == 3 and index < 3:
            draw.rectangle((x + dx // 2 - 1, yy, x + dx // 2 + 1, yy + 3),
                           fill=fruit, outline=INK)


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


def crop_art():
    variants = {"fillerweed": (MOSS, TIP), "nutrifruit": (MOSS, EMBER), "kotton": (MOSS, "#dfd3b6"),
                "dream_cap": ("#8d7395", "#b7a0be"), "coffee": (LEAF, CINDER),
                "glasspod": ("#609193", "#a8c9b3"), "cinderveil": (CINDER, EMBER)}
    for stage in range(4):
        for crop, (foliage, fruit) in variants.items():
            image, draw = new((32, 32))
            bed(draw, 3, 22, 25, 4)
            if crop == "dream_cap" and stage:
                for x, rise in ((10, 5 + stage), (20, 7 + 2 * stage)):
                    y = 24 - rise
                    draw.rectangle((x - 1, y + 2, x + 1, 24), fill=BEAM, outline=INK)
                    draw.ellipse((x - 2 - stage, y - 2, x + 2 + stage, y + 3),
                                 fill=foliage, outline=INK)
                    draw.point((x, y), fill=fruit)
            else:
                sprout(draw, 12, 24, stage, foliage, fruit)
                sprout(draw, 22, 25, max(0, stage - 1), foliage, fruit)
            if stage or crop == "fillerweed":
                save(image, f"Paper/stage_{crop}_{stage}" if stage else "Paper/stage_0", (64, 64))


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
    names = ("cistern", "pump", "locker", "crates", "cutter", "seeder", "task_lamp",
             "array", "tank_extension", "locker_extension", "crate_extension")
    for index, name in enumerate(names):
        image, draw = new((24, 24))
        if name in ("cistern", "tank_extension"):
            draw.rounded_rectangle((5, 3, 18, 20), radius=3, fill=STEEL, outline=INK, width=2)
            draw.line((8, 6, 8, 17), fill=LIGHT, width=2)
            draw.rectangle((5, 9, 18, 12), fill=EDGE)
            draw.rectangle((11, 10, 15, 11), fill="#72939a")
        elif name in ("locker", "crates", "locker_extension", "crate_extension"):
            shade = DIRT if "crate" in name else STEEL
            draw.polygon([(3, 7), (7, 3), (19, 3), (21, 7), (21, 21), (3, 21)],
                         fill=shade, outline=INK)
            draw.rectangle((6, 8, 18, 18), outline=INK)
            draw.line((7, 4, 18, 4), fill=LIGHT)
            draw.rectangle((10, 10, 14, 12), fill=LAMP)
        elif name in ("task_lamp", "array"):
            draw.line((11, 2, 11, 7), fill=STEEL, width=2)
            draw.polygon([(3, 13), (7, 7), (17, 7), (21, 13)], fill=STEEL, outline=INK)
            draw.line((4, 12, 20, 12), fill=LAMP if name == "task_lamp" else EMBER, width=2)
            for x in (6, 12, 18):
                draw.line((x, 15, x, 19), fill=BEAM)
        else:
            draw.rectangle((4, 5, 20, 18), fill=STEEL, outline=INK, width=2)
            draw.rectangle((7, 8, 16, 12), fill=EDGE)
            draw.line((7, 19, 7, 21, 17, 21, 17, 16), fill=DIRT, width=2)
            draw.rectangle((8 + index % 3, 9, 12 + index % 3, 10), fill=LAMP)
            draw.line((5, 4, 17, 4), fill=LIGHT)
        if "extension" in name:
            draw.line((17, 17, 23, 17), fill=TIP)
            draw.line((20, 14, 20, 20), fill=TIP)
        save(image, "Paper/" + name, (48, 48))


def workshop_preview():
    image = Image.new("RGB", (256, 256), "#23232d")
    draw = ImageDraw.Draw(image)
    draw.rectangle((8, 8, 247, 247), outline=STEEL)
    draw.line((20, 72, 235, 72), fill=LAMP)
    draw.line((20, 214, 235, 214), fill=STEEL)
    draw.text((128, 27), "BELOW THE", anchor="mm", font=ImageFont.load_default(size=22), fill=LAMP)
    draw.text((128, 52), "COUNTER", anchor="mm", font=ImageFont.load_default(size=32), fill="#e1cf9e")
    draw.polygon([(43, 82), (211, 82), (234, 205), (20, 205)], fill="#34332e")
    draw.line((128, 74, 128, 92), fill=STEEL, width=3)
    draw.rectangle((103, 91, 154, 100), fill=EDGE)
    draw.line((107, 100, 150, 100), fill=LAMP, width=2)
    draw.polygon([(107, 102), (150, 102), (186, 190), (71, 190)], fill="#524739")
    plant = Image.open(ROOT / "Paper/stage_glasspod_3.png").resize((100, 100), Image.Resampling.NEAREST)
    image.paste(plant, (78, 105), plant)
    draw.text((128, 231), "A PROBABLY STOLEN MOD", anchor="mm",
              font=ImageFont.load_default(size=12), fill="#a8b8ac")
    path = ROOT.parent / "workshop" / "preview.png"
    path.parent.mkdir(parents=True, exist_ok=True)
    image.resize((512, 512), Image.Resampling.NEAREST).save(path)


for room_level in range(4):
    cellar(room_level)
crop_art()
stock_art()
equipment()
workshop_preview()
