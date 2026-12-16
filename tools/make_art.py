#!/usr/bin/env python3
"""Draws the mod's own interface textures, logo and mod icons. Needs Pillow."""
from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
MOD = ROOT / "LegacyConsoleInterface"
COMMON = MOD / "Common"
MEDIA = ROOT / "media"


def vertical_gradient(size: tuple[int, int], top: tuple[int, int, int, int], bottom: tuple[int, int, int, int]) -> Image.Image:
    width, height = size
    image = Image.new("RGBA", size)
    pixels = image.load()
    for y in range(height):
        t = y / max(1, height - 1)
        color = tuple(int(round(top[i] + (bottom[i] - top[i]) * t)) for i in range(4))
        for x in range(width):
            pixels[x, y] = color
    return image


def rounded_mask(size: tuple[int, int], box: tuple[float, float, float, float], radius: float, scale: int = 1) -> Image.Image:
    mask = Image.new("L", size, 0)
    draw = ImageDraw.Draw(mask)
    draw.rounded_rectangle(
        tuple(int(round(value * scale)) for value in box),
        radius=int(round(radius * scale)),
        fill=255,
    )
    return mask


def slot_texture(size: int = 48, selected: bool = False) -> Image.Image:
    s = 4
    n = size * s
    image = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    if selected:
        glow = Image.new("RGBA", (n, n), (0, 0, 0, 0))
        glow_draw = ImageDraw.Draw(glow)
        inset = 3 * s
        glow_draw.rounded_rectangle(
            (inset, inset, n - inset, n - inset),
            radius=11 * s,
            outline=(255, 196, 62, 150),
            width=5 * s,
        )
        glow = glow.filter(ImageFilter.GaussianBlur(3 * s))
        image.alpha_composite(glow)
        draw = ImageDraw.Draw(image)
        outer = (3 * s, 3 * s, n - 3 * s, n - 3 * s)
        draw.rounded_rectangle(outer, radius=11 * s, outline=(107, 57, 8, 255), width=4 * s)
        draw.rounded_rectangle(
            (5 * s, 5 * s, n - 5 * s, n - 5 * s),
            radius=9 * s,
            outline=(255, 214, 88, 255),
            width=3 * s,
        )
        draw.rounded_rectangle(
            (7 * s, 7 * s, n - 7 * s, n - 7 * s),
            radius=8 * s,
            outline=(255, 244, 176, 220),
            width=s,
        )
        return image.resize((size, size), Image.LANCZOS)

    outer = (s, s, n - s, n - s)
    radius = 9 * s
    outer_mask = rounded_mask((n, n), (1, 1, size - 1, size - 1), 9, s)
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle(outer, radius=radius, fill=(8, 15, 30, 250))
    fill_mask = rounded_mask((n, n), (3, 3, size - 3, size - 3), 7, s)
    gradient = vertical_gradient((n, n), (96, 136, 190, 255), (35, 58, 100, 255))
    layer = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    layer.paste(gradient, (0, 0), fill_mask)
    image.alpha_composite(layer)
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle(
        (5 * s, 5 * s, n - 5 * s, n - 5 * s),
        radius=6 * s,
        outline=(172, 208, 255, 95),
        width=s,
    )
    draw.line((9 * s, 41 * s, n - 9 * s, 41 * s), fill=(10, 22, 46, 110), width=s)
    return image.resize((size, size), Image.LANCZOS)


def heart_points(cx: float, cy: float, scale: float, count: int = 160) -> list[tuple[float, float]]:
    points: list[tuple[float, float]] = []
    for index in range(count):
        t = 2 * math.pi * index / count
        x = 16 * math.sin(t) ** 3
        y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
        points.append((cx + x * scale, cy - y * scale))
    return points


def star_points(cx: float, cy: float, outer: float, inner: float, count: int = 10) -> list[tuple[float, float]]:
    points: list[tuple[float, float]] = []
    for index in range(count * 2):
        radius = outer if index % 2 == 0 else inner
        angle = -math.pi / 2 + index * math.pi / count
        points.append((cx + math.cos(angle) * radius, cy + math.sin(angle) * radius))
    return points


def draw_resource_icon(size: int, kind: str, empty: bool = False) -> Image.Image:
    s = 8
    n = size * s
    image = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    if kind == "heart":
        if empty:
            outer_color = (7, 13, 26, 255)
            inner_top, inner_bottom = (32, 52, 84, 255), (14, 25, 45, 255)
            highlight = (71, 102, 150, 130)
        else:
            outer_color = (86, 18, 27, 255)
            inner_top, inner_bottom = (255, 107, 112, 255), (211, 47, 67, 255)
            highlight = (255, 194, 194, 150)
        outer = heart_points(n * 0.5, n * 0.45, n / 47.0)
        draw.polygon(outer, fill=outer_color)
        inner = heart_points(n * 0.5, n * 0.45, n / 52.0)
        mask = Image.new("L", (n, n), 0)
        ImageDraw.Draw(mask).polygon(inner, fill=255)
        gradient = vertical_gradient((n, n), inner_top, inner_bottom)
        layer = Image.new("RGBA", (n, n), (0, 0, 0, 0))
        layer.paste(gradient, (0, 0), mask)
        image.alpha_composite(layer)
        gloss = Image.new("RGBA", (n, n), (0, 0, 0, 0))
        gloss_draw = ImageDraw.Draw(gloss)
        gloss_draw.ellipse((n * 0.24, n * 0.23, n * 0.44, n * 0.38), fill=highlight)
        gloss.putalpha(Image.composite(gloss.getchannel("A"), Image.new("L", (n, n), 0), mask))
        image.alpha_composite(gloss)
    else:
        if empty:
            outer_color = (7, 13, 26, 255)
            inner_top, inner_bottom = (30, 50, 82, 255), (13, 24, 44, 255)
            highlight = (74, 108, 156, 120)
        else:
            outer_color = (9, 37, 80, 255)
            inner_top, inner_bottom = (147, 220, 255, 255), (48, 126, 226, 255)
            highlight = (224, 244, 255, 170)
        outer = star_points(n * 0.5, n * 0.5, n * 0.49, n * 0.235)
        draw.polygon(outer, fill=outer_color)
        inner = star_points(n * 0.5, n * 0.5, n * 0.425, n * 0.2)
        mask = Image.new("L", (n, n), 0)
        ImageDraw.Draw(mask).polygon(inner, fill=255)
        gradient = vertical_gradient((n, n), inner_top, inner_bottom)
        layer = Image.new("RGBA", (n, n), (0, 0, 0, 0))
        layer.paste(gradient, (0, 0), mask)
        image.alpha_composite(layer)
        gloss = Image.new("RGBA", (n, n), (0, 0, 0, 0))
        ImageDraw.Draw(gloss).ellipse((n * 0.35, n * 0.26, n * 0.5, n * 0.42), fill=highlight)
        gloss.putalpha(Image.composite(gloss.getchannel("A"), Image.new("L", (n, n), 0), mask))
        image.alpha_composite(gloss)
    return image.resize((size, size), Image.LANCZOS)


def make_icons() -> None:
    s = 2
    size = 400
    n = size * s
    image = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)

    # Rounded background with vertical gradient.
    bg_mask = rounded_mask((n, n), (0, 0, size, size), 72, s)
    gradient = vertical_gradient((n, n), (38, 75, 132, 255), (9, 20, 42, 255))
    image.paste(gradient, (0, 0), bg_mask)

    # Side light streaks for depth.
    streaks = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    streak_draw = ImageDraw.Draw(streaks)
    streak_draw.polygon([(0, 0), (n * 0.55, 0), (0, n * 0.72)], fill=(150, 200, 255, 18))
    streak_draw.polygon([(n, n * 0.25), (n, n), (n * 0.35, n)], fill=(120, 170, 255, 12))
    streaks.putalpha(Image.composite(streaks.getchannel("A"), Image.new("L", (n, n), 0), bg_mask))
    image.alpha_composite(streaks)

    # Scanline pattern.
    scan = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    scan_draw = ImageDraw.Draw(scan)
    for y in range(20, size, 22):
        scan_draw.line((0, y * s, n, y * s), fill=(255, 255, 255, 11), width=s)
    scan.putalpha(Image.composite(scan.getchannel("A"), Image.new("L", (n, n), 0), bg_mask))
    image.alpha_composite(scan)

    # Outer panel border and gold line.
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((6 * s, 6 * s, (size - 6) * s, (size - 6) * s), radius=66 * s, outline=(96, 145, 214, 255), width=3 * s)
    draw.rounded_rectangle((14 * s, 14 * s, (size - 14) * s, (size - 14) * s), radius=58 * s, outline=(255, 206, 84, 130), width=1 * s)

    # Legacy hotbar slots along the middle left.
    slot = 58
    gap = 8
    count = 4
    start_x = 34
    slot_y = 168
    items = ["pickaxe", "sword", "dirt", "torch"]
    for index in range(count):
        x = start_x + index * (slot + gap)
        tile = slot_texture(slot).resize((slot * s, slot * s), Image.LANCZOS)
        image.alpha_composite(tile, (x * s, slot_y * s))
        draw = ImageDraw.Draw(image)
        cx = (x + slot / 2) * s
        cy = (slot_y + slot / 2) * s
        if items[index] == "pickaxe":
            draw.line((cx - 12 * s, cy + 12 * s, cx + 10 * s, cy - 10 * s), fill=(150, 96, 54, 255), width=4 * s)
            draw.arc((cx - 4 * s, cy - 20 * s, cx + 24 * s, cy + 8 * s), 190, 330, fill=(103, 196, 226, 255), width=4 * s)
            draw.line((cx - 12 * s, cy + 12 * s, cx - 15 * s, cy + 15 * s), fill=(96, 60, 34, 255), width=4 * s)
        elif items[index] == "sword":
            draw.line((cx, cy + 14 * s, cx, cy - 14 * s), fill=(222, 233, 246, 255), width=4 * s)
            draw.polygon([(cx, cy - 19 * s), (cx - 4 * s, cy - 10 * s), (cx + 4 * s, cy - 10 * s)], fill=(245, 250, 255, 255))
            draw.line((cx - 9 * s, cy + 5 * s, cx + 9 * s, cy + 5 * s), fill=(215, 176, 92, 255), width=3 * s)
            draw.line((cx, cy + 5 * s, cx, cy + 16 * s), fill=(116, 72, 40, 255), width=3 * s)
        elif items[index] == "dirt":
            draw.rounded_rectangle((cx - 13 * s, cy - 9 * s, cx + 13 * s, cy + 13 * s), radius=2 * s, fill=(129, 88, 56, 255), outline=(68, 44, 28, 255), width=2 * s)
            draw.rectangle((cx - 12 * s, cy - 9 * s, cx + 12 * s, cy - 4 * s), fill=(91, 173, 76, 255))
        else:
            draw.line((cx, cy + 15 * s, cx, cy - 2 * s), fill=(122, 80, 46, 255), width=4 * s)
            draw.polygon([(cx, cy - 19 * s), (cx - 7 * s, cy - 6 * s), (cx, cy + 1 * s), (cx + 7 * s, cy - 6 * s)], fill=(255, 154, 54, 255))
            draw.polygon([(cx, cy - 14 * s), (cx - 3 * s, cy - 6 * s), (cx, cy - 2 * s), (cx + 3 * s, cy - 6 * s)], fill=(255, 235, 130, 255))

    # Gold selected frame around the second slot.
    selected_x = start_x + (slot + gap)
    selected = slot_texture(64, selected=True).resize((76 * s, 76 * s), Image.LANCZOS)
    image.alpha_composite(selected, ((selected_x - 9) * s, (slot_y - 9) * s))

    # Right side health heart and mana stars.
    heart = draw_resource_icon(72, "heart").resize((72 * s, 72 * s), Image.LANCZOS)
    image.alpha_composite(heart, (298 * s, 58 * s))
    star1 = draw_resource_icon(52, "star").resize((52 * s, 52 * s), Image.LANCZOS)
    image.alpha_composite(star1, (296 * s, 146 * s))
    star2 = draw_resource_icon(40, "star", empty=True).resize((40 * s, 40 * s), Image.LANCZOS)
    image.alpha_composite(star2, (334 * s, 204 * s))

    # Bottom title bar hint.
    draw = ImageDraw.Draw(image)
    draw.rectangle((32 * s, 306 * s, 368 * s, 308 * s), fill=(255, 206, 84, 200))
    for dot in range(5):
        x = 150 + dot * 22
        fill = (255, 214, 100, 255) if dot == 1 else (128, 170, 226, 150)
        draw.rounded_rectangle((x * s, 328 * s, (x + 14) * s, 338 * s), radius=3 * s, fill=fill)

    # Gold corner brackets.
    inset = 24
    length = 30
    width = 4
    for (cx, cy, dx, dy) in [
        (inset, inset, 1, 1),
        (size - inset, inset, -1, 1),
        (inset, size - inset, 1, -1),
        (size - inset, size - inset, -1, -1),
    ]:
        draw.rectangle((min(cx * s, (cx + dx * length) * s), min(cy * s, (cy + dy * width) * s), max(cx * s, (cx + dx * length) * s), max(cy * s, (cy + dy * width) * s)), fill=(255, 214, 100, 255))
        draw.rectangle((min(cx * s, (cx + dx * width) * s), min(cy * s, (cy + dy * length) * s), max(cx * s, (cx + dx * width) * s), max(cy * s, (cy + dy * length) * s)), fill=(255, 214, 100, 255))

    logo = image.resize((size, size), Image.LANCZOS)
    # Clear the transparent corners after resizing.
    mask = rounded_mask((size, size), (0, 0, size, size), 72)
    logo.putalpha(Image.composite(logo.getchannel("A"), Image.new("L", (size, size), 0), mask))
    MEDIA.mkdir(parents=True, exist_ok=True)
    logo.save(MEDIA / "icon-400.png")
    logo.resize((80, 80), Image.LANCZOS).save(MOD / "icon.png")
    logo.resize((30, 30), Image.LANCZOS).save(MOD / "icon_small.png")


def main() -> None:
    COMMON.mkdir(parents=True, exist_ok=True)
    slot_texture(48).save(COMMON / "LegacySlot.png")
    slot_texture(48, selected=True).save(COMMON / "LegacySlotSelected.png")
    draw_resource_icon(18, "heart").save(COMMON / "HeartRed.png")
    gold = draw_resource_icon(18, "heart")
    # Recolor the filled heart to Life Fruit gold.
    pixels = gold.load()
    for y in range(18):
        for x in range(18):
            r, g, b, a = pixels[x, y]
            if a == 0:
                continue
            if r > 150 and g < 160:
                pixels[x, y] = (min(255, int(r * 1.02)), min(255, int(g * 1.58 + 30)), max(0, int(b * 0.48)), a)
    gold.save(COMMON / "HeartGold.png")
    draw_resource_icon(18, "heart", empty=True).save(COMMON / "HeartEmpty.png")
    draw_resource_icon(18, "star").save(COMMON / "StarBlue.png")
    draw_resource_icon(18, "star", empty=True).save(COMMON / "StarEmpty.png")
    make_icons()
    print("generated interface textures and icons")


if __name__ == "__main__":
    main()
