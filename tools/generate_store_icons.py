#!/usr/bin/env python3
"""Generate original, procedural store and launcher art for Monkey Prank in the Zoo.

Run from the project root:
    python3 tools/generate_store_icons.py              # launcher icons + store art
    python3 tools/generate_store_icons.py --store-only # only the 512 icon + feature graphic

The store icon is a chunky monkey face with a banana, an ink outline, and a warm
sunset background so it still reads at 48x48. The feature graphic reuses the
painted loading-screen key art and adds the wordmark in the display font.

Both pieces are generated from code; replace them with commissioned art later and
keep the same file names so the Unity icon assignment and Play listing keep working.
"""
from __future__ import annotations

import argparse
import math
import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ICON_DIR = os.path.join(ROOT, "Assets", "_Project", "StoreIcons")
STORE_DIR = os.path.join(ROOT, "StoreAssets")
KEY_ART = os.path.join(ROOT, "Assets", "_Project", "Resources", "ZooChaos", "UI", "LoadingKeyArt.png")
FONT_DIR = os.path.join(ROOT, "tools", "fonts")

FONT_REGULAR = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_UI_BOLD = "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf"
FONT_DISPLAY = os.path.join(FONT_DIR, "TitanOne-Regular.ttf")

LEGACY_SIZES = (192, 144, 96, 72, 48, 36)
ADAPTIVE_SIZES = (432, 324, 216, 162, 108, 81)

# Toy Diorama palette (docs/VISUAL_UPGRADE_PLAN.md section 3).
INK = (42, 36, 28)
CREAM = (255, 246, 229)
PAPER = (255, 255, 255)
BANANA = (255, 201, 60)
BANANA_LIGHT = (255, 228, 138)
BANANA_DARK = (214, 154, 30)
TANGERINE = (255, 140, 66)
TANGERINE_DARK = (214, 94, 38)
LEAF = (46, 139, 87)
LEAF_DARK = (28, 94, 60)
FUR_DARK = (74, 42, 24)
FUR = (139, 91, 46)
FUR_LIGHT = (180, 124, 72)
FACE = (236, 196, 150)
FACE_LIGHT = (252, 225, 190)
EYE_WHITE = (255, 253, 246)
PUPIL = (30, 22, 18)
BERRY = (230, 76, 76)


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


def add_glow(img: Image.Image, cx: float, cy: float, radius: float, color: tuple[int, int, int], strength: int = 40) -> None:
    glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    steps = 30
    for i in range(steps, 0, -1):
        r = radius * i / steps
        a = int(6 + strength * (1 - i / steps))
        gd.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(*color, a))
    glow = glow.filter(ImageFilter.GaussianBlur(img.size[0] / 26))
    if img.mode == "RGBA":
        img.alpha_composite(glow)
    else:
        img.paste(Image.alpha_composite(img.convert("RGBA"), glow).convert("RGB"), (0, 0))


def sunburst(img: Image.Image, cx: float, cy: float, radius: float, color: tuple[int, int, int]) -> None:
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    for i in range(12):
        start = math.radians(i * 30 - 8)
        end = math.radians(i * 30 + 8)
        points = [(cx, cy)]
        for a in (start, end):
            points.append((cx + math.cos(a) * radius, cy + math.sin(a) * radius))
        d.polygon(points, fill=(*color, 26 if i % 2 == 0 else 12))
    layer = layer.filter(ImageFilter.GaussianBlur(img.size[0] / 90))
    base = img if img.mode == "RGBA" else img.convert("RGBA")
    base.alpha_composite(layer)
    if img.mode != "RGBA":
        img.paste(base.convert("RGB"), (0, 0))


def leaf_shape(draw: ImageDraw.ImageDraw, cx: float, cy: float, rx: float, ry: float,
               angle: float, fill: tuple[int, int, int], outline: tuple[int, int, int],
               outline_width: int) -> None:
    """Rotated elliptical leaf with a chunky ink outline."""
    pad = int(outline_width * 2 + 6)
    w = int(rx * 2 + pad * 2)
    h = int(ry * 2 + pad * 2)
    layer = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    ox, oy = w / 2, h / 2
    ld.ellipse([ox - rx, oy - ry, ox + rx, oy + ry], fill=(*fill, 255),
               outline=(*outline, 255), width=max(1, outline_width))
    layer = layer.rotate(angle, resample=Image.BICUBIC, expand=True)
    draw._image.alpha_composite(layer, (int(cx - layer.width / 2), int(cy - layer.height / 2)))


def make_background(size: int) -> Image.Image:
    big = size * 3
    img = Image.new("RGBA", (big, big), (0, 0, 0, 0))

    # Warm sunset wash.
    warm = vertical_gradient(big, (255, 224, 120), (255, 132, 58)).convert("RGBA")
    img.alpha_composite(warm)

    # Soft cream glow behind the head and a faint sunburst for energy.
    add_glow(img, big * 0.5, big * 0.40, big * 0.52, (255, 248, 210), strength=46)
    sunburst(img, big * 0.5, big * 0.44, big * 0.78, (255, 255, 245))

    draw = ImageDraw.Draw(img)

    # Chunky corner foliage, kept well outside the 66% adaptive safe circle.
    leaf_shape(draw, big * 0.01, big * 0.10, big * 0.26, big * 0.10, 30, LEAF_DARK, INK, int(big * 0.008))
    leaf_shape(draw, big * 0.99, big * 0.08, big * 0.24, big * 0.09, -26, LEAF_DARK, INK, int(big * 0.008))
    leaf_shape(draw, big * 0.02, big * 0.94, big * 0.28, big * 0.11, -18, LEAF_DARK, INK, int(big * 0.008))
    leaf_shape(draw, big * 0.99, big * 0.95, big * 0.26, big * 0.10, 22, LEAF_DARK, INK, int(big * 0.008))

    # Warm vignette at the bottom to seat the head.
    shade = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shade)
    sd.ellipse([-big * 0.3, big * 0.58, big * 1.3, big * 1.55], fill=(150, 60, 20, 54))
    shade = shade.filter(ImageFilter.GaussianBlur(big / 20))
    img.alpha_composite(shade)

    return img.resize((size, size), Image.LANCZOS)


def _ellipse_with_outline(draw: ImageDraw.ImageDraw, box: list[float], fill: tuple[int, int, int],
                          outline: tuple[int, int, int], width: float) -> None:
    draw.ellipse(box, fill=(*outline, 255))
    inner = [box[0] + width, box[1] + width, box[2] - width, box[3] - width]
    if inner[2] > inner[0] and inner[3] > inner[1]:
        draw.ellipse(inner, fill=(*fill, 255))


def _crescent(cx: float, cy: float, outer: float, inner: float,
              start_deg: float = 195, end_deg: float = 345, steps: int = 56) -> list[tuple[float, float]]:
    points: list[tuple[float, float]] = []
    for i in range(steps + 1):
        a = math.radians(start_deg + (end_deg - start_deg) * i / steps)
        points.append((cx + math.cos(a) * outer, cy + math.sin(a) * outer))
    for i in range(steps + 1):
        a = math.radians(end_deg - (end_deg - start_deg) * i / steps)
        points.append((cx + math.cos(a) * inner, cy + math.sin(a) * inner))
    return points


def draw_banana(layer: Image.Image, cx: float, cy: float, radius: float, thickness: float,
                outline: float) -> None:
    """Bold banana crescent with a thick ink outline, ridge, and cream highlight."""
    d = ImageDraw.Draw(layer)
    inner = max(radius * 0.24, radius - thickness)

    # Ink silhouette, then the yellow body inset on both edges.
    d.polygon(_crescent(cx, cy, radius + outline, inner - outline), fill=(*INK, 255))
    d.polygon(_crescent(cx, cy, radius, inner), fill=(*BANANA, 255))

    # Ridges/highlights follow the crescent rather than sitting on top of it.
    ridge_r = inner + thickness * 0.28
    highlight_r = radius - thickness * 0.24
    points = _crescent(cx, cy, ridge_r, ridge_r - thickness * 0.10, 205, 335, 40)
    d.line(points, fill=(*BANANA_DARK, 230), width=max(2, int(thickness * 0.14)), joint="curve")
    points = _crescent(cx, cy, highlight_r, highlight_r - thickness * 0.09, 214, 302, 40)
    d.line(points, fill=(*BANANA_LIGHT, 240), width=max(2, int(thickness * 0.12)), joint="curve")

    # Dark tip on the right; the crescent itself reads as the fruit.
    tip_r = thickness * 0.22
    tx = cx + math.cos(math.radians(345)) * (radius - thickness * 0.5)
    ty = cy + math.sin(math.radians(345)) * (radius - thickness * 0.5)
    d.ellipse([tx - tip_r - outline * 0.3, ty - tip_r - outline * 0.3,
               tx + tip_r + outline * 0.3, ty + tip_r + outline * 0.3], fill=(*INK, 255))
    d.ellipse([tx - tip_r, ty - tip_r, tx + tip_r, ty + tip_r], fill=(*BANANA_DARK, 255))


def draw_monkey(img: Image.Image, scale: float, with_banana: bool = True) -> None:
    """Draw a chunky monkey face centred on img; scale is the head diameter fraction."""
    s = img.size[0]
    big = s * 4
    layer = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    cx, cy = big * 0.5, big * 0.50
    head = big * scale
    head_r = head * 0.5

    # Thick ink outline width, in supersampled pixels.
    ow = head_r * 0.090
    thin = ow * 0.58

    # Soft contact shadow behind the head.
    shadow = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.ellipse([cx - head_r * 1.10, cy - head_r * 0.86 + head_r * 0.18,
                cx + head_r * 1.10, cy + head_r * 0.98 + head_r * 0.18],
               fill=(42, 20, 8, 80))
    shadow = shadow.filter(ImageFilter.GaussianBlur(big / 46))
    layer.alpha_composite(shadow)

    # Ears behind the head, each with a thick outline and a tan inner ear.
    ear_r = head_r * 0.34
    ear_dx = head_r * 0.88
    for sign in (-1, 1):
        ex = cx + sign * ear_dx
        ey = cy - head_r * 0.04
        _ellipse_with_outline(d, [ex - ear_r, ey - ear_r, ex + ear_r, ey + ear_r],
                              FUR, INK, ow)
        inner_r = ear_r * 0.56
        d.ellipse([ex - inner_r, ey - inner_r, ex + inner_r, ey + inner_r],
                  fill=(*FUR_LIGHT, 255))

    # Head: slightly wider than tall for a chunky silhouette.
    head_w = head_r * 1.04
    head_h = head_r * 0.99
    _ellipse_with_outline(d, [cx - head_w, cy - head_h, cx + head_w, cy + head_h],
                          FUR, INK, ow)

    # Brow tuft / hair cap.
    d.arc([cx - head_w * 0.92, cy - head_h * 0.98, cx + head_w * 0.92, cy + head_h * 0.10],
          start=188, end=352, fill=(*FUR_DARK, 255), width=int(head_r * 0.11))

    # Cream face patch.
    face_w = head_r * 1.36
    face_h = head_r * 1.16
    face_cy = cy + head_r * 0.16
    _ellipse_with_outline(d, [cx - face_w / 2, face_cy - face_h / 2,
                              cx + face_w / 2, face_cy + face_h / 2], FACE, INK, thin)

    # Lighter muzzle below the eyes.
    muzzle_w = head_r * 1.02
    muzzle_h = head_r * 0.62
    muzzle_cy = cy + head_r * 0.34
    d.ellipse([cx - muzzle_w / 2, muzzle_cy - muzzle_h / 2,
               cx + muzzle_w / 2, muzzle_cy + muzzle_h / 2], fill=(*FACE_LIGHT, 255))

    # Eyes: big and glossy.
    eye_dx = head_r * 0.32
    eye_w = head_r * 0.36
    eye_h = head_r * 0.43
    eye_cy = cy - head_r * 0.09
    for sign in (-1, 1):
        ex = cx + sign * eye_dx
        _ellipse_with_outline(d, [ex - eye_w / 2, eye_cy - eye_h / 2,
                                  ex + eye_w / 2, eye_cy + eye_h / 2], EYE_WHITE, INK, thin * 0.72)
        pupil_r = eye_w * 0.30
        px = ex + sign * eye_w * 0.04
        py = eye_cy + eye_h * 0.07
        d.ellipse([px - pupil_r, py - pupil_r, px + pupil_r, py + pupil_r], fill=(*PUPIL, 255))
        highlight_r = pupil_r * 0.36
        hx = px - pupil_r * 0.36
        hy = py - pupil_r * 0.42
        d.ellipse([hx - highlight_r, hy - highlight_r, hx + highlight_r, hy + highlight_r],
                  fill=(255, 255, 255, 242))
        spark_r = pupil_r * 0.16
        d.ellipse([px + pupil_r * 0.30 - spark_r, py + pupil_r * 0.22 - spark_r,
                   px + pupil_r * 0.30 + spark_r, py + pupil_r * 0.22 + spark_r],
                  fill=(255, 255, 255, 210))

    # Cheek dots.
    for sign in (-1, 1):
        d.ellipse([cx + sign * head_r * 0.56 - head_r * 0.085, cy + head_r * 0.30 - head_r * 0.055,
                   cx + sign * head_r * 0.56 + head_r * 0.085, cy + head_r * 0.30 + head_r * 0.055],
                  fill=(*BERRY, 70))

    # Nostrils.
    nose_y = cy + head_r * 0.30
    for sign in (-1, 1):
        nx = cx + sign * head_r * 0.095
        d.ellipse([nx - head_r * 0.038, nose_y - head_r * 0.026,
                   nx + head_r * 0.038, nose_y + head_r * 0.026], fill=(*FUR_DARK, 255))

    # Smile: a wide ink arc with rounded ends.
    smile_box = [cx - head_r * 0.30, cy + head_r * 0.22,
                 cx + head_r * 0.30, cy + head_r * 0.47]
    d.arc(smile_box, start=18, end=162, fill=(*INK, 255), width=int(head_r * 0.050))

    # Two chunky leaves on top, offset for a cheeky silhouette.
    leaf_shape(d, cx + head_r * 0.04, cy - head_r * 1.00, head_r * 0.26, head_r * 0.10,
               -28, LEAF, INK, int(thin * 0.85))
    leaf_shape(d, cx - head_r * 0.12, cy - head_r * 0.94, head_r * 0.22, head_r * 0.085,
               18, LEAF_DARK, INK, int(thin * 0.85))

    if with_banana:
        draw_banana(layer, cx + head_r * 0.70, cy + head_r * 0.75,
                    head_r * 0.55, head_r * 0.27, ow * 0.92)

    layer = layer.resize((s, s), Image.LANCZOS)
    img.alpha_composite(layer)


def make_legacy(size: int) -> Image.Image:
    img = make_background(size)
    draw_monkey(img, 0.72)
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


def _fit_text(font_path: str, size: int) -> ImageFont.FreeTypeFont:
    try:
        return ImageFont.truetype(font_path, size)
    except OSError:
        return ImageFont.truetype(FONT_BOLD, size)


def _horizontal_scrim(img: Image.Image, stop: float = 0.62) -> None:
    """Darken the left edge so the wordmark stays legible over painted art."""
    w, h = img.size
    scrim = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = scrim.load()
    for x in range(w):
        t = min(1.0, x / (w * stop))
        alpha = int(212 * (1 - t) ** 1.55)
        for y in range(h):
            px[x, y] = (26, 20, 12, alpha)
    img.alpha_composite(scrim)


def make_feature_graphic() -> Image.Image:
    w, h = 2048, 1000  # 2x, downsampled to 1024x500 for clean type.
    if os.path.exists(KEY_ART):
        art = Image.open(KEY_ART).convert("RGB")
        # Crop the 16:9 render to the 2.048:1 feature-graphic ratio.
        crop_h = int(art.width / (w / h))
        top = max(0, (art.height - crop_h) // 2 - 8)
        art = art.crop((0, top, art.width, min(art.height, top + crop_h)))
        img = art.resize((w, h), Image.LANCZOS).convert("RGBA")
    else:
        img = vertical_gradient(h, (255, 148, 76), (40, 74, 54)).convert("RGBA").resize((w, h), Image.LANCZOS)
        add_glow(img, w * 0.72, h * 0.46, h * 0.68, (255, 220, 150), strength=50)

    # Warm grade and a soft vignette.
    warm = Image.new("RGBA", (w, h), (255, 122, 48, 18))
    img.alpha_composite(warm)
    vignette = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    vd = ImageDraw.Draw(vignette)
    vd.rectangle([0, 0, w, h], outline=(26, 20, 12, 0), width=0)
    # Simple top/bottom shade bars via a blurred ellipse.
    vd.ellipse([-w * 0.25, h * 0.62, w * 1.25, h * 1.55], fill=(26, 20, 12, 90))
    vignette = vignette.filter(ImageFilter.GaussianBlur(h / 14))
    img.alpha_composite(vignette)

    _horizontal_scrim(img, 0.60)

    # Wordmark.
    display = _fit_text(FONT_DISPLAY, 160)
    subtitle = _fit_text(FONT_DISPLAY, 96)
    tagline = _fit_text(FONT_UI_BOLD, 38)
    small = _fit_text(FONT_REGULAR, 34)

    d = ImageDraw.Draw(img)
    x = 96
    y = 92
    line_gap = 194

    def outlined(text: str, pos: tuple[int, int], font: ImageFont.FreeTypeFont,
                 fill: tuple[int, int, int], stroke: int = 15) -> None:
        d.text((pos[0] + 5, pos[1] + 14), text, font=font, fill=(26, 20, 12, 120),
               stroke_width=stroke, stroke_fill=(26, 20, 12, 120))
        d.text(pos, text, font=font, fill=(*fill, 255), stroke_width=stroke, stroke_fill=(*INK, 255))

    # Banana accent bar.
    d.rounded_rectangle([58, 96, 76, 666], radius=9, fill=(*BANANA, 255))
    d.rounded_rectangle([58, 96, 76, 666], radius=9, outline=(*INK, 255), width=5)

    outlined("MONKEY", (x, y), display, CREAM)
    outlined("PRANK", (x, y + line_gap), display, CREAM)
    outlined("IN THE ZOO", (x + 4, y + line_gap * 2 - 8), subtitle, BANANA, stroke=10)

    d.text((x + 6, 642), "SNEAK. PRANK. CAUSE CHAOS.", font=tagline, fill=(*CREAM, 255),
           stroke_width=4, stroke_fill=(*INK, 255))
    d.text((x + 6, 700), "12 WILD WORLDS  ·  PLAY OFFLINE", font=small, fill=(*CREAM, 232),
           stroke_width=3, stroke_fill=(*INK, 210))

    return img.convert("RGB").resize((1024, 500), Image.LANCZOS)


def save(img: Image.Image, path: str) -> None:
    os.makedirs(os.path.dirname(path), exist_ok=True)
    img.save(path, "PNG", optimize=True)


def main() -> None:
    parser = argparse.ArgumentParser(description="Generate store and launcher art.")
    parser.add_argument("--store-only", action="store_true",
                        help="Only write StoreIcon_512.png and FeatureGraphic_1024x500.png.")
    args = parser.parse_args()

    if not args.store_only:
        for size in LEGACY_SIZES:
            save(make_legacy(size), os.path.join(ICON_DIR, f"Icon_Legacy_{size}.png"))
            save(make_legacy(size), os.path.join(ICON_DIR, f"Icon_Round_{size}.png"))
        for size in ADAPTIVE_SIZES:
            save(make_adaptive_background(size), os.path.join(ICON_DIR, f"Icon_Adaptive_Background_{size}.png"))
            save(make_adaptive_foreground(size), os.path.join(ICON_DIR, f"Icon_Adaptive_Foreground_{size}.png"))
        save(make_legacy(1024), os.path.join(ICON_DIR, "AppIcon_1024.png"))
        print(f"Wrote launcher icons to {ICON_DIR}")

    save(make_store_icon(512), os.path.join(STORE_DIR, "StoreIcon_512.png"))
    save(make_feature_graphic(), os.path.join(STORE_DIR, "FeatureGraphic_1024x500.png"))
    print(f"Wrote store assets to {STORE_DIR}")


if __name__ == "__main__":
    main()
