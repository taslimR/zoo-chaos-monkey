#!/usr/bin/env python3
"""Compose the eight Play Store screenshots: crop/pad to 1920x1080 and add captions.

Capture the raw gameplay frames at 1920x1080 (or any 16:9/20:9 size) into
`StoreAssets/RawScreenshots/` using the same names as the final files, then run:

    python3 tools/compose_store_screenshots.py
    python3 tools/compose_store_screenshots.py --input-dir /tmp/opencode/store_raw --thumbs

The captions use the UI kit's Liberation Sans Bold and the Toy Diorama colours.
Gameplay captions sit in a banana plaque in the bottom 15% of the frame, in the
gap between the joystick and the action cluster, so they never cover the HUD. The
main-menu caption sits in the top 15%, between the logo card and the currency pill.

Pass `--verify` (or use the default end-of-run check) to assert every output is
1920x1080 RGB with no alpha, and that each caption plaque stays inside the top or
bottom 15% band.
"""
from __future__ import annotations

import argparse
import os
from dataclasses import dataclass

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DEFAULT_INPUT = os.path.join(ROOT, "StoreAssets", "RawScreenshots")
DEFAULT_OUTPUT = os.path.join(ROOT, "StoreAssets", "Screenshots")
THUMB_DIR = os.path.join(ROOT, "StoreAssets", "Screenshots", "thumbnails")

WIDTH, HEIGHT = 1920, 1080

# Toy Diorama palette (docs/VISUAL_UPGRADE_PLAN.md section 3).
INK = (42, 36, 28, 255)          # #2A241C
CREAM = (255, 246, 229, 255)     # #FFF6E5
BANANA = (255, 201, 60, 255)     # #FFC93C
SHADOW = (26, 20, 15, 130)

CAPTION_FONT_SIZE = 64
MENU_FONT_SIZE = 56
PLAQUE_HEIGHT = 136
PLAQUE_RADIUS = 30
PLAQUE_PADDING = 56
PLAQUE_BOTTOM_MARGIN = 18
PLAQUE_TOP_MARGIN = 18


@dataclass(frozen=True)
class Shot:
    filename: str
    caption: str
    placement: str = "bottom"   # "bottom" or "top"
    center_x: int = WIDTH // 2


# Order matches the Play listing. Captions are feature claims over representative
# gameplay, never fake ratings, installs, prices, or discounts.
SHOTS = (
    Shot("01_main_menu.png", "PRANK THE ZOO", "top", 1100),
    Shot("02_entrance_plaza.png", "SNEAK PAST KEEPERS"),
    Shot("03_carnival_gate.png", "DAILY CHALLENGES"),
    Shot("04_goat_canyon.png", "UNLOCK SKINS"),
    Shot("05_rooftop_bistro.png", "MASTER EVERY LEVEL"),
    Shot("06_coral_reef.png", "MEET THE ANIMALS"),
    Shot("07_savannah.png", "CHAOS COMBOS"),
    Shot("08_reptile_swamp.png", "PLAY OFFLINE"),
)


def _first_font(*paths: str) -> str:
    for path in paths:
        if path and os.path.exists(path):
            return path
    raise FileNotFoundError("No usable bold font found for the store captions.")


def caption_font_path() -> str:
    return _first_font(
        "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
        os.path.join(ROOT, "Assets", "TextMesh Pro", "Fonts", "LiberationSans.ttf"),
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
    )


def crop_or_pad(img: Image.Image, width: int = WIDTH, height: int = HEIGHT) -> Image.Image:
    """Cover-crop to the target aspect, then resize; pad with a blurred fill if needed."""
    img = img.convert("RGB")
    scale = max(width / img.width, height / img.height)
    new_size = (max(1, round(img.width * scale)), max(1, round(img.height * scale)))
    resized = img.resize(new_size, Image.LANCZOS)

    left = (resized.width - width) // 2
    top = (resized.height - height) // 2
    if resized.width >= width and resized.height >= height:
        return resized.crop((left, top, left + width, top + height))

    # Fallback for odd inputs: contain and pad with a blurred edge fill.
    contain_scale = min(width / img.width, height / img.height)
    contain_size = (max(1, round(img.width * contain_scale)), max(1, round(img.height * contain_scale)))
    contained = img.resize(contain_size, Image.LANCZOS)
    background = Image.new("RGB", (width, height), (30, 24, 18))
    blurred = contained.resize((max(1, width // 8), max(1, height // 8)), Image.LANCZOS)
    blurred = blurred.resize((width, height), Image.LANCZOS).filter(ImageFilter.GaussianBlur(28))
    background.paste(blurred, (0, 0))
    background.paste(contained, ((width - contained.width) // 2, (height - contained.height) // 2))
    return background


def _fit_caption(font_path: str, text: str, size: int, max_width: int) -> ImageFont.FreeTypeFont:
    font = ImageFont.truetype(font_path, size)
    while size > 40:
        probe = ImageFont.truetype(font_path, size)
        bbox = probe.getbbox(text)
        if bbox[2] - bbox[0] <= max_width:
            return probe
        size -= 2
    return font


def _plaque_box(shot: Shot, text: str, font_path: str) -> tuple[list[int], ImageFont.FreeTypeFont]:
    max_text_width = 820 - PLAQUE_PADDING * 2
    font = _fit_caption(font_path, text, MENU_FONT_SIZE if shot.placement == "top" else CAPTION_FONT_SIZE,
                        max_text_width)
    bbox = font.getbbox(text)
    text_width = bbox[2] - bbox[0]
    plaque_w = text_width + PLAQUE_PADDING * 2
    height = PLAQUE_HEIGHT if shot.placement == "bottom" else 124
    if shot.placement == "top":
        top = PLAQUE_TOP_MARGIN
    else:
        top = HEIGHT - PLAQUE_BOTTOM_MARGIN - height
    left = shot.center_x - plaque_w // 2
    return [left, top, left + plaque_w, top + height], font


def draw_caption(img: Image.Image, shot: Shot) -> list[int]:
    font_path = caption_font_path()
    box, font = _plaque_box(shot, shot.caption, font_path)
    left, top, right, bottom = box

    overlay = Image.new("RGBA", img.size, (0, 0, 0, 0))

    # Soft offset shadow under the plaque.
    shadow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.rounded_rectangle([left + 6, top + 14, right + 6, bottom + 14],
                         radius=PLAQUE_RADIUS, fill=SHADOW)
    shadow = shadow.filter(ImageFilter.GaussianBlur(10))
    overlay.alpha_composite(shadow)

    d = ImageDraw.Draw(overlay)
    # Ink body, banana face, cream inner hairline, and a thin top gloss.
    d.rounded_rectangle([left, top, right, bottom], radius=PLAQUE_RADIUS, fill=INK)
    inset = 7
    inner = [left + inset, top + inset, right - inset, bottom - inset]
    d.rounded_rectangle(inner, radius=PLAQUE_RADIUS - 6, fill=BANANA)
    d.rounded_rectangle(inner, radius=PLAQUE_RADIUS - 6, outline=(255, 255, 255, 120), width=2)
    gloss = [inner[0] + 14, inner[1] + 5, inner[2] - 14, inner[1] + 17]
    d.rounded_rectangle(gloss, radius=7, fill=(255, 255, 255, 74))

    # Centre the actual glyph pixels, then add a small ink drop shadow.
    bbox = font.getbbox(shot.caption)
    text_w = bbox[2] - bbox[0]
    text_h = bbox[3] - bbox[1]
    tx = (left + right) // 2 - text_w // 2 - bbox[0]
    ty = (top + bottom) // 2 - text_h // 2 - bbox[1]
    d.text((tx, ty + 3), shot.caption, font=font, fill=(42, 36, 28, 80))
    d.text((tx, ty), shot.caption, font=font, fill=INK)

    img.alpha_composite(overlay)
    return box


def compose_one(shot: Shot, input_dir: str, output_dir: str) -> list[int]:
    src = os.path.join(input_dir, shot.filename)
    if not os.path.exists(src):
        raise FileNotFoundError(f"Missing raw screenshot: {src}")
    img = crop_or_pad(Image.open(src)).convert("RGBA")
    box = draw_caption(img, shot)
    out = os.path.join(output_dir, shot.filename)
    os.makedirs(output_dir, exist_ok=True)
    img.convert("RGB").save(out, "PNG", optimize=True)
    return box


def verify(output_dir: str) -> None:
    failures = []
    band = int(HEIGHT * 0.15)
    for shot in SHOTS:
        path = os.path.join(output_dir, shot.filename)
        if not os.path.exists(path):
            failures.append(f"{shot.filename}: missing")
            continue
        with Image.open(path) as im:
            if im.size != (WIDTH, HEIGHT):
                failures.append(f"{shot.filename}: size {im.size} != {(WIDTH, HEIGHT)}")
            if im.mode != "RGB":
                failures.append(f"{shot.filename}: mode {im.mode} != RGB")
        box, _ = _plaque_box(shot, shot.caption, caption_font_path())
        if shot.placement == "top" and not (0 <= box[1] and box[3] <= band):
            failures.append(f"{shot.filename}: top plaque {box} leaves the top 15% band")
        if shot.placement == "bottom" and not (HEIGHT - band <= box[1] and box[3] <= HEIGHT):
            failures.append(f"{shot.filename}: bottom plaque {box} leaves the bottom 15% band")
        # Gameplay plaques must stay between the joystick and action clusters.
        if shot.placement == "bottom" and not (box[0] >= 540 and box[2] <= 1480):
            failures.append(f"{shot.filename}: bottom plaque {box} enters a control cluster")
    if failures:
        raise SystemExit("Store screenshot verification failed:\n- " + "\n- ".join(failures))
    print(f"Verified {len(SHOTS)} screenshots: {WIDTH}x{HEIGHT} RGB, captions inside safe bands.")


def write_thumbnails(output_dir: str) -> None:
    os.makedirs(THUMB_DIR, exist_ok=True)
    for shot in SHOTS:
        with Image.open(os.path.join(output_dir, shot.filename)) as im:
            im.convert("RGB").resize((320, 180), Image.LANCZOS).save(
                os.path.join(THUMB_DIR, shot.filename), "PNG", optimize=True)
    print(f"Wrote 320x180 previews to {THUMB_DIR}")


def main() -> None:
    parser = argparse.ArgumentParser(description="Caption and normalise Play Store screenshots.")
    parser.add_argument("--input-dir", default=DEFAULT_INPUT)
    parser.add_argument("--output-dir", default=DEFAULT_OUTPUT)
    parser.add_argument("--thumbs", action="store_true", help="Write 320x180 previews for review.")
    parser.add_argument("--verify", action="store_true", help="Only verify existing outputs.")
    args = parser.parse_args()

    if args.verify:
        verify(args.output_dir)
        return

    for shot in SHOTS:
        box = compose_one(shot, args.input_dir, args.output_dir)
        print(f"{shot.filename:28s} {shot.caption:20s} plaque={box}")
    verify(args.output_dir)
    if args.thumbs:
        write_thumbnails(args.output_dir)


if __name__ == "__main__":
    main()
