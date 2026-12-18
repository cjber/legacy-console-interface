#!/usr/bin/env python3
"""Draw the Legacy Console Interface pixel art: slots, hearts, mana stars, panel, banner and icons.

Every sprite is placed pixel by pixel at the game's native UI resolution with a small flat palette:
no gradients, no anti-aliasing and no glow. The icon is the mod's own heart sprite on a
plain background, scaled with nearest-neighbour so the pixels stay crisp.
"""
from __future__ import annotations

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
MOD = ROOT / "LegacyConsoleInterface"
COMMON = MOD / "Common"
MEDIA = ROOT / "media"

HEART_RED = {
    "o": (59, 13, 24, 255),
    "s": (142, 31, 49, 255),
    "m": (214, 50, 70, 255),
    "l": (244, 91, 106, 255),
    "h": (255, 154, 160, 255),
}
HEART_GOLD = {
    "o": (63, 36, 8, 255),
    "s": (164, 93, 16, 255),
    "m": (232, 162, 30, 255),
    "l": (255, 210, 74, 255),
    "h": (255, 240, 160, 255),
}
HEART_EMPTY = {
    "o": (12, 19, 34, 255),
    "s": (27, 39, 64, 255),
    "m": (37, 56, 87, 255),
    "l": (53, 80, 122, 255),
    "h": (71, 106, 154, 255),
}
STAR_BLUE = {
    "o": (10, 31, 68, 255),
    "s": (18, 69, 143, 255),
    "m": (31, 122, 214, 255),
    "l": (86, 200, 255, 255),
    "h": (200, 244, 255, 255),
}
STAR_EMPTY = {
    "o": (12, 19, 34, 255),
    "s": (26, 41, 68, 255),
    "m": (35, 57, 92, 255),
    "l": (49, 80, 126, 255),
    "h": (66, 101, 150, 255),
}

SLOT = {
    "o": (10, 14, 26, 255),
    "D": (84, 60, 26, 255),
    "M": (146, 102, 44, 255),
    "L": (208, 156, 70, 255),
    "H": (240, 202, 110, 255),
    "s": (18, 25, 44, 255),
    "a": (27, 42, 78, 255),
    "b": (42, 63, 112, 255),
    "c": (54, 80, 138, 255),
    "d": (70, 99, 164, 255),
}

PANEL = {
    "o": (11, 16, 32, 255),
    "H": (242, 204, 104, 255),
    "L": (208, 156, 70, 255),
    "M": (146, 102, 44, 255),
    "D": (84, 60, 26, 255),
    "s": (20, 26, 44, 255),
    "l": (109, 144, 208, 255),
    "m": (72, 106, 168, 255),
    "d": (46, 74, 124, 255),
    "k": (36, 58, 100, 255),
    "i": (16, 26, 48, 255),
    "f": (20, 35, 63, 242),
    "g": (22, 38, 68, 242),
}

# Hand placed 18 by 18 star mask for clean five point symmetry.
STAR_ROWS = [
    "..................",
    "..................",
    "........##........",
    "........##........",
    "........##........",
    ".......####.......",
    ".......####.......",
    ".################.",
    "..##############..",
    "...############...",
    ".....########.....",
    ".....########.....",
    ".....########.....",
    ".....########.....",
    "....####..####....",
    "....##......##....",
    "....#........#....",
    "..................",
]

HEART_EXTENTS = {
    1: [(4, 6), (11, 13)],
    2: [(3, 14)],
    3: [(2, 15)],
    4: [(1, 16)],
    5: [(1, 16)],
    6: [(1, 16)],
    7: [(1, 16)],
    8: [(1, 16)],
    9: [(2, 15)],
    10: [(2, 15)],
    11: [(3, 14)],
    12: [(4, 13)],
    13: [(5, 12)],
    14: [(6, 11)],
    15: [(7, 10)],
    16: [(8, 9)],
}


def outline_of(mask: set[tuple[int, int]], size: int = 18) -> set[tuple[int, int]]:
    outline: set[tuple[int, int]] = set()
    for x, y in mask:
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1), (-1, -1), (1, -1), (-1, 1), (1, 1)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < size and 0 <= ny < size and (nx, ny) not in mask:
                outline.add((nx, ny))
    return outline


def heart_image(palette: dict[str, tuple[int, int, int, int]]) -> Image.Image:
    mask: set[tuple[int, int]] = set()
    for y, ranges in HEART_EXTENTS.items():
        for start, end in ranges:
            for x in range(start, end + 1):
                mask.add((x, y))
    image = Image.new("RGBA", (18, 18), (0, 0, 0, 0))
    pixels = image.load()
    for x, y in outline_of(mask):
        pixels[x, y] = palette["o"]
    for x, y in mask:
        if (y <= 5 and 2 <= x <= 7) or (y <= 4 and x <= 14):
            color = "h" if (y <= 3 and x <= 6) else "l"
        elif x + y <= 15:
            color = "l"
        elif x + y >= 23 or y >= 13:
            color = "s"
        else:
            color = "m"
        pixels[x, y] = palette[color]
    return image


def star_image(palette: dict[str, tuple[int, int, int, int]]) -> Image.Image:
    mask = {
        (x, y)
        for y, row in enumerate(STAR_ROWS)
        for x, value in enumerate(row)
        if value == "#"
    }
    image = Image.new("RGBA", (18, 18), (0, 0, 0, 0))
    pixels = image.load()
    for x, y in outline_of(mask):
        pixels[x, y] = palette["o"]
    for x, y in mask:
        if y <= 5 or (x <= 7 and y <= 9):
            color = "h" if (y <= 4 and x <= 9) else "l"
        elif x + y >= 21 or y >= 13:
            color = "s"
        elif x + y <= 16:
            color = "l"
        else:
            color = "m"
        pixels[x, y] = palette[color]
    return image


def slot_image() -> Image.Image:
    size = 38
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    for y in range(size):
        for x in range(size):
            edge_x = min(x, size - 1 - x)
            edge_y = min(y, size - 1 - y)
            depth = min(edge_x, edge_y)
            if edge_x + edge_y < 2:
                continue
            if depth == 0:
                color = "o"
            elif depth == 1:
                if (y == 1 or x == 1) and x < size - 2 and y < size - 2:
                    color = "H"
                elif y == size - 2 or x == size - 2:
                    color = "D" if (x > y or y == size - 2) else "M"
                else:
                    color = "L"
            elif depth == 2:
                color = "M" if x + y < size - 1 else "D"
            elif depth == 3:
                color = "s"
            elif depth == 4:
                color = "a" if (y == 4 or x == 4) else "d"
            else:
                if y == 5 or x == 5:
                    color = "a"
                elif y == size - 6 or x == size - 6:
                    color = "c"
                else:
                    color = "b"
            pixels[x, y] = SLOT[color]
    return image


def selected_frame_image() -> Image.Image:
    size = 44
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    for y in range(size):
        for x in range(size):
            edge_x = min(x, size - 1 - x)
            edge_y = min(y, size - 1 - y)
            depth = min(edge_x, edge_y)
            if edge_x + edge_y < 3 or depth >= 4:
                continue
            if depth == 0:
                color = "o"
            elif depth == 1:
                color = "H" if (x < size / 2 and y <= 2) or (y < size / 2 and x <= 2) else ("L" if x < size / 2 or y < size / 2 else "M")
            elif depth == 2:
                color = "L" if (x < size / 2 and y <= 3) or (y < size / 2 and x <= 3) else "M"
            else:
                color = "D"
            pixels[x, y] = SLOT[color]
    return image


def panel_image() -> Image.Image:
    size = 32
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    for y in range(size):
        for x in range(size):
            edge_x = min(x, size - 1 - x)
            edge_y = min(y, size - 1 - y)
            depth = min(edge_x, edge_y)
            if edge_x + edge_y < 2:
                continue
            if depth == 0:
                color = "o"
            elif depth == 1:
                color = "H" if (y == 1 or x == 1) else "L"
            elif depth == 2:
                color = "L" if (y == 2 or x == 2) else "M"
            elif depth == 3:
                color = "M" if (y == 3 or x == 3) else "D"
            elif depth == 4:
                color = "D" if (y == 4 or x == 4) else "s"
            elif depth == 5:
                color = "l" if (y == 5 or x == 5) else "d"
            elif depth == 6:
                color = "m" if (y == 6 or x == 6) else "k"
            elif depth == 7:
                color = "s"
            else:
                color = "f" if ((x + y) // 2) % 2 == 0 else "g"
            pixels[x, y] = PANEL[color]
    return image


def banner_image() -> Image.Image:
    size = 16
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    for y in range(size):
        for x in range(size):
            edge_x = min(x, size - 1 - x)
            edge_y = min(y, size - 1 - y)
            depth = min(edge_x, edge_y)
            if edge_x + edge_y < 2:
                continue
            if depth == 0:
                color = "o"
            elif depth == 1:
                color = "H" if (y == 1 or x == 1) else "L"
            elif depth == 2:
                color = "M" if (y == 2 or x == 2) else "D"
            else:
                color = "s"
            pixels[x, y] = PANEL[color]
    return image


def trim_image() -> Image.Image:
    image = Image.new("RGBA", (16, 4), (0, 0, 0, 0))
    pixels = image.load()
    for x in range(16):
        pixels[x, 0] = PANEL["o"]
        pixels[x, 1] = PANEL["H"]
        pixels[x, 2] = PANEL["M"]
        pixels[x, 3] = PANEL["s"]
    return image


def icon_image() -> Image.Image:
    """The mod's own heart sprite, doubled, on a plain navy field: one subject, no frame."""
    background = (41, 57, 91, 255)
    size = 40
    image = Image.new("RGBA", (size, size), background)
    heart = heart_image(HEART_RED)
    box = heart.getbbox()
    heart = heart.crop(box).resize((heart.crop(box).width * 2, heart.crop(box).height * 2), Image.NEAREST)
    image.alpha_composite(heart, ((size - heart.width) // 2, (size - heart.height) // 2))
    return image


ACH = {
    "o": (11, 16, 32, 255),
    "H": (242, 204, 104, 255),
    "P": (255, 232, 150, 255),
    "L": (208, 156, 70, 255),
    "M": (146, 102, 44, 255),
    "D": (84, 60, 26, 255),
    "w": (236, 244, 255, 255),
    "b": (178, 200, 232, 255),
    "s": (110, 138, 190, 255),
    "n": (64, 90, 144, 255),
    "r": (214, 50, 70, 255),
    "R": (142, 31, 49, 255),
    "c": (150, 226, 255, 255),
    "d": (70, 168, 230, 255),
    "e": (28, 98, 176, 255),
    "a": (20, 35, 63, 255),
    "k": (27, 42, 78, 255),
    "g": (96, 104, 124, 255),
    "G": (60, 68, 90, 255),
    "F": (36, 42, 60, 255),
}


def draw_line(canvas: dict[tuple[int, int], str], start: tuple[int, int], end: tuple[int, int], key: str) -> None:
    (x0, y0), (x1, y1) = start, end
    steps = max(abs(x1 - x0), abs(y1 - y0))
    for i in range(steps + 1):
        t = i / steps if steps else 0
        canvas[(round(x0 + (x1 - x0) * t), round(y0 + (y1 - y0) * t))] = key


def canvas_image(canvas: dict[tuple[int, int], str], size: int, outline: bool = True) -> Image.Image:
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    if outline:
        for x, y in outline_of(set(canvas), size):
            pixels[x, y] = ACH["o"]
    for (x, y), key in canvas.items():
        if 0 <= x < size and 0 <= y < size:
            pixels[x, y] = ACH[key]
    return image


def spans_to_canvas(spans: list[tuple[int, int, int]], pick) -> dict[tuple[int, int], str]:
    return {(x, y): pick(x, y, x0, x1) for y, x0, x1 in spans for x in range(x0, x1 + 1)}


def emblem_slayer() -> Image.Image:
    c: dict[tuple[int, int], str] = {}
    for dx, key in ((0, "w"), (1, "b")):
        draw_line(c, (16 + dx, 2), (7 + dx, 11), key)
    draw_line(c, (17, 3), (8, 12), "s")
    draw_line(c, (4, 9), (11, 16), "H")
    draw_line(c, (5, 10), (12, 17), "L")
    draw_line(c, (7, 13), (3, 17), "M")
    draw_line(c, (8, 14), (4, 18), "D")
    c[(2, 18)] = "P"
    c[(3, 18)] = "H"
    c[(2, 19)] = "L"
    return canvas_image(c, 22)


def emblem_collector() -> Image.Image:
    spans = [(3, 6, 15), (4, 5, 16), (5, 4, 17), (6, 3, 18), (7, 3, 18), (8, 4, 17), (9, 5, 16),
             (10, 6, 15), (11, 7, 14), (12, 8, 13), (13, 9, 12), (14, 10, 11)]

    def pick(x: int, y: int, x0: int, x1: int) -> str:
        if y <= 5:
            return "c" if x < 11 else "d"
        if y <= 8:
            return "w" if y == 6 and x in (7, 8) else ("d" if x < 8 else ("c" if x < 14 else "e"))
        return "d" if x < 11 else "e"
    return canvas_image(spans_to_canvas(spans, pick), 22)


def emblem_explorer() -> Image.Image:
    c: dict[tuple[int, int], str] = {}
    cx = cy = 10.5
    for y in range(22):
        for x in range(22):
            d = ((x - cx) ** 2 + (y - cy) ** 2) ** 0.5
            if d <= 9.4:
                c[(x, y)] = "H" if d >= 8.0 and x + y < 21 else ("M" if d >= 8.0 else "k")
    for step in range(8):
        c[(10 - (step // 2), 3 + step)] = "r"
        c[(11 + (step // 2), 3 + step)] = "r"
    for step in range(8):
        c[(10 - (3 - step // 2), 10 + step)] = "w"
        c[(11 + (3 - step // 2), 10 + step)] = "w"
    for x, y in ((10, 10), (11, 10), (10, 11), (11, 11)):
        c[(x, y)] = "P"
    return canvas_image(c, 22)


def emblem_challenger() -> Image.Image:
    spans = [(2, 4, 17), (3, 4, 17), (4, 4, 17), (5, 4, 17), (6, 4, 17), (7, 4, 17), (8, 4, 17),
             (9, 5, 16), (10, 5, 16), (11, 6, 15), (12, 6, 15), (13, 7, 14), (14, 8, 13), (15, 9, 12), (16, 10, 11)]

    def pick(x: int, y: int, x0: int, x1: int) -> str:
        if x <= x0 + 1 or y == 2:
            return "b"
        if x >= x1 - 1:
            return "n"
        return "s"
    c = spans_to_canvas(spans, pick)
    for y in range(4, 12):
        c[(10, y)] = "H"
        c[(11, y)] = "L"
    for x in range(7, 15):
        c[(x, 6)] = "H"
        c[(x, 7)] = "L"
    return canvas_image(c, 22)


def emblem_generic() -> Image.Image:
    star = star_image({"o": ACH["M"], "s": ACH["L"], "m": ACH["H"], "l": ACH["P"], "h": ACH["w"]})
    image = Image.new("RGBA", (22, 22), (0, 0, 0, 0))
    star = star.convert("RGBA")
    pixels = star.load()
    for y in range(18):
        for x in range(18):
            if pixels[x, y] == ACH["M"]:
                pixels[x, y] = ACH["o"]
    image.alpha_composite(star, (2, 2))
    return image


def badge_image(unlocked: bool) -> Image.Image:
    """The 40 px badge frame: a bevelled octagon with a navy centre, gold when unlocked and steel when locked."""
    ramp = ("H", "L", "M", "D") if unlocked else ("g", "g", "G", "F")
    size = 40
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    cut = 6
    for y in range(size):
        for x in range(size):
            ex = min(x, size - 1 - x)
            ey = min(y, size - 1 - y)
            if ex + ey < cut:
                continue
            depth = min(ex, ey, (ex + ey - cut) // 2) if ex + ey < cut + 8 else min(ex, ey)
            if depth == 0 or ex + ey == cut:
                key = "o"
            elif depth == 1:
                key = ramp[0] if x + y < size else ramp[1]
            elif depth == 2:
                key = ramp[2] if x + y < size else ramp[3]
            else:
                key = "k" if (x + y) % 2 == 0 else "a"
                if not unlocked:
                    key = "a"
            pixels[x, y] = ACH[key]
    return image


LOCK_ROWS = [
    "...oooo...",
    "..oggggo..",
    "..og..go..",
    "..og..go..",
    ".oooooooo.",
    ".owwwwwwo.",
    ".owwwwwso.",
    ".owwoosso.",
    ".owwoosso.",
    ".owwwssso.",
    ".oossssso.",
    "..oooooo..",
]

COIN_ROWS = [
    "....oooooo....",
    "..ooPPPPHHoo..",
    ".oPPHHHHHHLLo.",
    ".oPHHLLLLHLLo.",
    "oPHHLMMMMLHLLo",
    "oPHLMLLLLMLHLo",
    "oHHLMLHHLMLLMo",
    "oHHLMLHHLMLLMo",
    "oHLLMLLLLMLMMo",
    "oHLLLMMMMLLMDo",
    ".oLLLLLLLLMDo.",
    ".oLMLLLLMMDDo.",
    "..ooMMMMDDoo..",
    "....oooooo....",
]


def rows_image(rows: list[str]) -> Image.Image:
    width = len(rows[0])
    assert all(len(row) == width for row in rows), "ragged sprite rows"
    image = Image.new("RGBA", (width, len(rows)), (0, 0, 0, 0))
    pixels = image.load()
    for y, row in enumerate(rows):
        for x, key in enumerate(row):
            if key != ".":
                pixels[x, y] = ACH[key]
    return image


def toast_image() -> Image.Image:
    size = 16
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    pixels = image.load()
    for y in range(size):
        for x in range(size):
            ex = min(x, size - 1 - x)
            ey = min(y, size - 1 - y)
            if ex + ey < 2:
                continue
            depth = min(ex, ey)
            if depth == 0:
                key = "o"
            elif depth == 1:
                key = "P" if (y == 1 or x == 1) else "H"
            elif depth == 2:
                key = "H" if (y == 2 or x == 2) else "L"
            elif depth == 3:
                key = "M" if (y == 3 or x == 3) else "D"
            else:
                key = "a"
            pixels[x, y] = ACH[key]
    return image


def main() -> None:
    COMMON.mkdir(parents=True, exist_ok=True)
    MEDIA.mkdir(parents=True, exist_ok=True)
    slot_image().save(COMMON / "LegacySlot.png")
    selected_frame_image().save(COMMON / "LegacySlotSelected.png")
    heart_image(HEART_RED).save(COMMON / "HeartRed.png")
    heart_image(HEART_GOLD).save(COMMON / "HeartGold.png")
    heart_image(HEART_EMPTY).save(COMMON / "HeartEmpty.png")
    star_image(STAR_BLUE).save(COMMON / "StarBlue.png")
    star_image(STAR_EMPTY).save(COMMON / "StarEmpty.png")
    panel_image().save(COMMON / "LegacyPanel.png")
    banner_image().save(COMMON / "LegacyBanner.png")
    trim_image().save(COMMON / "LegacyTrim.png")
    badge_image(True).save(COMMON / "AchBadge.png")
    badge_image(False).save(COMMON / "AchBadgeLocked.png")
    emblem_generic().save(COMMON / "AchEmblemNone.png")
    emblem_slayer().save(COMMON / "AchEmblemSlayer.png")
    emblem_collector().save(COMMON / "AchEmblemCollector.png")
    emblem_explorer().save(COMMON / "AchEmblemExplorer.png")
    emblem_challenger().save(COMMON / "AchEmblemChallenger.png")
    rows_image(LOCK_ROWS).save(COMMON / "AchLock.png")
    rows_image(COIN_ROWS).save(COMMON / "AchPoints.png")
    toast_image().save(COMMON / "AchToast.png")

    icon = icon_image()
    icon.resize((80, 80), Image.NEAREST).save(MOD / "icon.png")
    icon.resize((30, 30), Image.NEAREST).save(MOD / "icon_small.png")
    icon.resize((400, 400), Image.NEAREST).save(MEDIA / "icon-400.png")
    print("wrote interface textures and icons")


if __name__ == "__main__":
    main()
