#!/usr/bin/env python3
"""Generate original, procedural store/launcher art for Monkey Prank in the Zoo.

Run from the project root:
    python3 tools/generate_store_icons.py

The output is intentionally flat and readable at launcher sizes. Replace the
PNGs with commissioned art later; keep the same file names so the Unity icon
assignment keeps working.
"""
from __future__ import annotations

import math
import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ICON_DIR = os.path.join(ROOT, "Assets", "_Project", "StoreIcons")
STORE_DIR = os.path.join(ROOT, "StoreAssets")
FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_REGULAR = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"

LEGACY_SIZES = (192, 144, 96, 72, 48, 36)
ADAPTIVE_SIZES = (432, 324, 216, 162, 108, 81)

FUR_DARK = (72, 40, 21)
FUR = (137, 88, 42)
FUR_LIGHT = (177, 121, 68)
FACE = (235, 194, 149)
FACE_LIGHT = (250, 222, 188)
EYE_WHITE = (255, 253, 246)
PUPIL = (30, 22, 18)
BANANA = (255, 206, 64)
BANANA_DARK = (214, 154, 30)


def lerp(a: tuple[int, int, int], b: tuple[int, int, int], t: float) -> tuple[int, int, int]:
    return (
        int(a[0] + (b[0] - a[0]) * t),
        int(a[1] + (b[1] - a[1]) * t),
        int(a[2] + (b[2] - a[2]) * t),
    )


def vertical_gradient(size: int, top: tuple[int, int, int], bottom: tuple[int, int, int]) -> Image.Image:
    img = Image.new("RGB", (size, size))
    draw = ImageDraw.Draw(img)
    for y in range(size):
        draw.line([(0, y), (size, y)], fill=lerp(top, bottom, y / max(1, size - 1)))
    return img


def add_glow(img: Image.Image, cx: float, cy: float, radius: float, color: tuple[int, int, int]) -> None:
    glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    steps = 28
    for i in range(steps, 0, -1):
        r = radius * i / steps
        a = int(10 + 34 * (1 - i / steps))
        gd.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(*color, a))
    glow = glow.filter(ImageFilter.GaussianBlur(img.size[0] / 32))
    img.alpha_composite(glow) if img.mode == "RGBA" else img.paste(
        Image.alpha_composite(img.convert("RGBA"), glow).convert("RGB"), (0, 0)
    )


def leaf(draw: ImageDraw.ImageDraw, cx: float, cy: float, rx: float, ry: float, angle: float, color: tuple[int, int, int], alpha: int) -> None:
    layer = Image.new("RGBA", (int(rx * 2 + 4), int(ry * 2 + 4)), (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    ld.ellipse([2, 2, rx * 2, ry * 2], fill=(*color, alpha))
    layer = layer.rotate(angle, resample=Image.BICUBIC, expand=True)
    # Paste using the layer's own alpha mask.
    base = draw._image
    base.alpha_composite(layer, (int(cx - layer.width / 2), int(cy - layer.height / 2)))


def make_background(size: int) -> Image.Image:
    big = size * 3
    img = vertical_gradient(big, (28, 94, 63), (7, 31, 23)).convert("RGBA")
    add_glow(img, big * 0.5, big * 0.44, big * 0.46, (72, 168, 106))
    draw = ImageDraw.Draw(img)

    # Jungle silhouettes around the edges, well outside the safe circle.
    leaf(draw, big * 0.03, big * 0.12, big * 0.30, big * 0.115, 34, (10, 46, 31), 210)
    leaf(draw, big * 0.97, big * 0.10, big * 0.28, big * 0.10, -28, (12, 52, 35), 200)
    leaf(draw, big * 0.02, big * 0.88, big * 0.32, big * 0.12, -22, (9, 43, 29), 220)
    leaf(draw, big * 0.98, big * 0.90, big * 0.30, big * 0.11, 26, (11, 49, 33), 210)
    leaf(draw, big * 0.18, big * 0.98, big * 0.22, big * 0.08, 12, (14, 58, 39), 160)

    # Warm vignette at the bottom.
    shade = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shade)
    sd.ellipse([-big * 0.3, big * 0.55, big * 1.3, big * 1.5], fill=(0, 0, 0, 70))
    shade = shade.filter(ImageFilter.GaussianBlur(big / 18))
    img.alpha_composite(shade)

    return img.resize((size, size), Image.LANCZOS)


def draw_monkey(img: Image.Image, scale: float, with_banana: bool = True) -> None:
    """Draw a monkey face centred on img; scale is the head diameter fraction."""
    s = img.size[0]
    big = s * 4
    layer = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    cx, cy = big * 0.5, big * 0.47
    head = big * scale
    head_r = head * 0.5

    # Ears behind the head.
    ear_r = head_r * 0.34
    ear_dx = head_r * 0.92
    for sign in (-1, 1):
        ex = cx + sign * ear_dx
        d.ellipse([ex - ear_r, cy - ear_r, ex + ear_r, cy + ear_r], fill=FUR_DARK)
        d.ellipse(
            [ex - ear_r * 0.62, cy - ear_r * 0.62, ex + ear_r * 0.62, cy + ear_r * 0.62],
            fill=FUR_LIGHT,
        )

    # Head and face patch.
    d.ellipse([cx - head_r, cy - head_r, cx + head_r, cy + head_r], fill=FUR_DARK)
    d.ellipse(
        [cx - head_r * 0.96, cy - head_r * 0.96, cx + head_r * 0.96, cy + head_r * 0.96],
        fill=FUR,
    )
    face_w = head_r * 1.34
    face_h = head_r * 1.16
    face_cy = cy + head_r * 0.16
    d.ellipse(
        [cx - face_w / 2, face_cy - face_h / 2, cx + face_w / 2, face_cy + face_h / 2],
        fill=FACE,
    )
    # Lighter muzzle below the eyes.
    muzzle_w = head_r * 1.02
    muzzle_h = head_r * 0.62
    d.ellipse(
        [cx - muzzle_w / 2, cy + head_r * 0.08, cx + muzzle_w / 2, cy + head_r * 0.08 + muzzle_h],
        fill=FACE_LIGHT,
    )

    # Eyes.
    eye_dx = head_r * 0.35
    eye_w = head_r * 0.34
    eye_h = head_r * 0.42
    eye_cy = cy - head_r * 0.10
    for sign in (-1, 1):
        ex = cx + sign * eye_dx
        d.ellipse([ex - eye_w / 2, eye_cy - eye_h / 2, ex + eye_w / 2, eye_cy + eye_h / 2], fill=EYE_WHITE)
        pupil_r = eye_w * 0.27
        px = ex + sign * eye_w * 0.05
        py = eye_cy + eye_h * 0.08
        d.ellipse([px - pupil_r, py - pupil_r, px + pupil_r, py + pupil_r], fill=PUPIL)
        highlight_r = pupil_r * 0.34
        hx = px - pupil_r * 0.38
        hy = py - pupil_r * 0.40
        d.ellipse([hx - highlight_r, hy - highlight_r, hx + highlight_r, hy + highlight_r], fill=(255, 255, 255, 235))

    # Nostrils.
    nose_y = cy + head_r * 0.30
    for sign in (-1, 1):
        nx = cx + sign * head_r * 0.09
        d.ellipse([nx - head_r * 0.035, nose_y - head_r * 0.022, nx + head_r * 0.035, nose_y + head_r * 0.022], fill=FUR_DARK)

    # Smile.
    smile_box = [
        cx - head_r * 0.30,
        cy + head_r * 0.30,
        cx + head_r * 0.30,
        cy + head_r * 0.56,
    ]
    d.arc(smile_box, start=18, end=162, fill=FUR_DARK, width=max(2, int(head_r * 0.055)))

    # A small leaf tuft on top.
    leaf(d, cx + head_r * 0.02, cy - head_r * 0.98, head_r * 0.22, head_r * 0.08, -28, (54, 148, 76), 255)
    leaf(d, cx - head_r * 0.10, cy - head_r * 0.94, head_r * 0.20, head_r * 0.07, 18, (40, 122, 62), 255)

    if with_banana:
        # Banana crescent in the lower right, clear of the face.
        b_cx = cx + head_r * 0.72
        b_cy = cy + head_r * 0.86
        b_r = head_r * 0.52
        banana = Image.new("RGBA", (big, big), (0, 0, 0, 0))
        bd = ImageDraw.Draw(banana)
        bd.arc(
            [b_cx - b_r, b_cy - b_r, b_cx + b_r, b_cy + b_r],
            start=198,
            end=342,
            fill=BANANA,
            width=max(3, int(head_r * 0.18)),
        )
        bd.arc(
            [b_cx - b_r, b_cy - b_r, b_cx + b_r, b_cy + b_r],
            start=202,
            end=338,
            fill=BANANA_DARK,
            width=max(1, int(head_r * 0.035)),
        )
        layer.alpha_composite(banana)

    layer = layer.resize((s, s), Image.LANCZOS)
    img.alpha_composite(layer)


def make_legacy(size: int) -> Image.Image:
    img = make_background(size)
    draw_monkey(img, 0.74)
    return img


def make_adaptive_background(size: int) -> Image.Image:
    return make_background(size)


def make_adaptive_foreground(size: int) -> Image.Image:
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    # Keep all content inside the 66% adaptive-icon safe circle.
    draw_monkey(img, 0.52)
    return img


def make_store_icon(size: int = 512) -> Image.Image:
    return make_legacy(size).convert("RGB")


def make_feature_graphic() -> Image.Image:
    w, h = 1024, 500
    img = vertical_gradient(h, (20, 78, 54), (7, 30, 22)).convert("RGBA").resize((w, h), Image.LANCZOS)
    add_glow(img, w * 0.72, h * 0.46, h * 0.68, (64, 158, 98))

    # Leafy corners.
    d = ImageDraw.Draw(img)
    leaf(d, w * 0.02, h * 0.08, 230, 82, 26, (10, 46, 31), 220)
    leaf(d, w * 0.98, h * 0.06, 210, 74, -24, (12, 52, 35), 210)
    leaf(d, w * 0.04, h * 0.96, 260, 88, -18, (9, 43, 29), 220)
    leaf(d, w * 0.98, h * 0.96, 240, 80, 20, (11, 49, 33), 210)

    # Monkey on the right, clear of the text column.
    monkey_size = 370
    monkey = Image.new("RGBA", (monkey_size, monkey_size), (0, 0, 0, 0))
    draw_monkey(monkey, 0.72)
    img.alpha_composite(monkey, (w - monkey_size - 18, int((h - monkey_size) / 2) + 8))

    # Text block on the left. The title is stacked so it stays clear of the
    # monkey and remains legible at Play's small feature-graphic sizes.
    td = ImageDraw.Draw(img)
    title_font = ImageFont.truetype(FONT_BOLD, 82)
    sub_font = ImageFont.truetype(FONT_BOLD, 28)
    tag_font = ImageFont.truetype(FONT_REGULAR, 25)

    x = 56
    td.rounded_rectangle([x, 92, x + 14, 356], radius=7, fill=(255, 205, 64, 255))
    td.text((x + 38, 62), "MONKEY", font=title_font, fill=(255, 247, 225, 255))
    td.text((x + 38, 136), "PRANK", font=title_font, fill=(255, 247, 225, 255))
    td.text((x + 40, 226), "IN THE ZOO", font=sub_font, fill=(255, 206, 64, 255))
    td.text((x + 40, 276), "Sneak. Prank. Cause glorious chaos.", font=tag_font, fill=(220, 239, 224, 255))
    td.text((x + 40, 320), "12 handcrafted worlds  ·  offline play", font=tag_font, fill=(190, 222, 199, 255))

    return img.convert("RGB")


def save(img: Image.Image, path: str) -> None:
    os.makedirs(os.path.dirname(path), exist_ok=True)
    img.save(path, "PNG", optimize=True)


def main() -> None:
    for size in LEGACY_SIZES:
        save(make_legacy(size), os.path.join(ICON_DIR, f"Icon_Legacy_{size}.png"))
        save(make_legacy(size), os.path.join(ICON_DIR, f"Icon_Round_{size}.png"))
    for size in ADAPTIVE_SIZES:
        save(make_adaptive_background(size), os.path.join(ICON_DIR, f"Icon_Adaptive_Background_{size}.png"))
        save(make_adaptive_foreground(size), os.path.join(ICON_DIR, f"Icon_Adaptive_Foreground_{size}.png"))

    save(make_legacy(1024), os.path.join(ICON_DIR, "AppIcon_1024.png"))
    save(make_store_icon(512), os.path.join(STORE_DIR, "StoreIcon_512.png"))
    save(make_feature_graphic(), os.path.join(STORE_DIR, "FeatureGraphic_1024x500.png"))
    print(f"Wrote launcher icons to {ICON_DIR}")
    print(f"Wrote store assets to {STORE_DIR}")


if __name__ == "__main__":
    main()
