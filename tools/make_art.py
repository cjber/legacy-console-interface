#!/usr/bin/env python3
"""Draw the Legacy Console Interface pixel art: slots, hearts, mana stars, panel, banner and icons.

Every sprite is placed pixel by pixel at the game's native UI resolution with a small flat palette:
no gradients, no anti-aliasing and no glow. The icon is the mod's own slot and heart sprite on a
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
    background = (41, 57, 91, 255)
    size = 40
    image = Image.new("RGBA", (size, size), background)
    pixels = image.load()
    x0 = y0 = 5
    width = height = 30
    for y in range(y0, y0 + height):
        for x in range(x0, x0 + width):
            edge_x = min(x - x0, x0 + width - 1 - x)
            edge_y = min(y - y0, y0 + height - 1 - y)
            depth = min(edge_x, edge_y)
            if depth == 0:
                color = (11, 16, 32, 255)
            elif depth == 1:
                color = (255, 224, 110, 255) if (y == y0 + 1 or x == x0 + 1) else (242, 196, 86, 255)
            elif depth == 2:
                color = (208, 156, 70, 255)
            elif depth == 3:
                color = (20, 26, 44, 255)
            elif depth == 4:
                color = (27, 42, 78, 255)
            elif depth == 5:
                color = (70, 99, 164, 255) if (y == y0 + 5 or x == x0 + 5) else (42, 63, 112, 255)
            else:
                color = (42, 63, 112, 255) if ((x + y) // 2) % 2 == 0 else (48, 71, 124, 255)
            pixels[x, y] = color
    image.alpha_composite(heart_image(HEART_RED), (11, 11))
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

    icon = icon_image()
    icon.resize((80, 80), Image.NEAREST).save(MOD / "icon.png")
    icon.resize((30, 30), Image.NEAREST).save(MOD / "icon_small.png")
    icon.resize((400, 400), Image.NEAREST).save(MEDIA / "icon-400.png")
    print("wrote interface textures and icons")


if __name__ == "__main__":
    main()
