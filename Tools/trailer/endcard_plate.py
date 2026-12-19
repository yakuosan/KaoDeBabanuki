"""締め動画（3〜5秒）の上に重ねる板を描く。

使い方: python3 endcard_plate.py <variant> <v|h> <出力.png>
  variant: generic / gengoka / guilty / notext
  v = 縦 1080×1920（TikTok・インスタ）、h = 横 1920×1080（X）
動画を置く場所は透明に抜く。位置は endcard.swift と合わせる。
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont
from fontTools.ttLib import TTFont

ROOT = Path(__file__).resolve().parents[2]
FONTS = ROOT / "Assets/KaoDeBabanuki/Fonts"
DELA = str(FONTS / "DelaGothicOne-Regular.ttf")
ZEN = str(FONTS / "ZenKakuGothicNew-Black.ttf")

# SPEC 7-2 の色
SUMI, KINARI, SHU, KARASHI = "#1E1B18", "#F3E9D2", "#D2462F", "#E0B232"
DONCHO, DONCHO_LINE, SHADOW = "#5E1A1E", "#45121A", (30, 18, 8, 140)

# 上の文字。部分ごとに (文字, 色)。縦は2行、横は1行。
HOOKS = {
    "generic": [[("その顔、", SUMI)], [("ゲームなら", SUMI), ("読まれてます", SHU)]],
    "gengoka": [[("あなたの顔、", SUMI)], [("言語化", SHU), ("されます", SUMI)]],
    "guilty": [[("その顔、", SUMI)], [("ギルティ", SHU)]],
}
CTA_V = "無料・ブラウザで遊べる／プロフのリンクから"

# 動画を置く場所（endcard.swift と同じ値）
VIDEO_V = (0, 656, 1080, 1264)    # 1920×1080 を 0.5625 倍
VIDEO_H = (192, 196, 1728, 1060)  # 1920×1080 を 0.8 倍


def check_glyphs(texts):
    for path in (DELA, ZEN):
        cmap = TTFont(path).getBestCmap()
        missing = {c for t in texts for c in t if ord(c) not in cmap and not c.isspace()}
        if missing:
            sys.exit(f"{Path(path).name} に無い文字: {''.join(sorted(missing))}")


def curtain(size):
    im = Image.new("RGB", size, DONCHO)
    d = ImageDraw.Draw(im)
    for x in range(0, size[0], 72):
        d.rectangle([x, 0, x + 18, size[1]], fill=DONCHO_LINE)
    return im.filter(ImageFilter.GaussianBlur(10)).convert("RGBA")


def paper(im, box, fill):
    x0, y0, x1, y1 = box
    sh = Image.new("RGBA", im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).rectangle([x0 + 8, y0 + 12, x1 + 8, y1 + 12], fill=SHADOW)
    sh = sh.filter(ImageFilter.GaussianBlur(10))
    im.alpha_composite(sh)
    ImageDraw.Draw(im).rectangle(box, fill=fill)


def line(d, y, parts, size, font, width):
    f = ImageFont.truetype(font, size)
    w = sum(d.textlength(t, font=f) for t, _ in parts)
    x = (width - w) / 2
    for t, c in parts:
        d.text((x, y), t, font=f, fill=c)
        x += d.textlength(t, font=f)


def fit(d, parts, size, font, maxw):
    while size > 20 and sum(d.textlength(t, font=ImageFont.truetype(font, size)) for t, _ in parts) > maxw:
        size -= 2
    return size


def plate(variant, orient):
    if orient == "v":
        W, H, hole = 1080, 1920, VIDEO_V
    else:
        W, H, hole = 1920, 1080, VIDEO_H
    im = curtain((W, H))
    d = ImageDraw.Draw(im)
    hook = HOOKS.get(variant)
    if hook and orient == "v":
        # TikTok のボタンを避ける：下380px・右120pxには文字を置かない
        paper(im, (70, 250, 1010, 610), KINARI)
        d = ImageDraw.Draw(im)
        d.rectangle([70, 250, 1010, 262], fill=SHU)
        if len(hook) == 2 and len("".join(t for t, _ in hook[1])) <= 5:
            line(d, 290, hook[0], 80, DELA, W)
            line(d, 400, hook[1], fit(d, hook[1], 150, DELA, 860), DELA, W)
        else:
            line(d, 300, hook[0], fit(d, hook[0], 96, DELA, 860), DELA, W)
            line(d, 440, hook[1], fit(d, hook[1], 96, DELA, 860), DELA, W)
        line(d, 1300, [("カードは選べない。武器は", KINARI), ("顔", KARASHI), ("だけ。", KINARI)], 58, ZEN, W)
        paper(im, (90, 1395, 990, 1490), KARASHI)
        d = ImageDraw.Draw(im)
        line(d, 1415, [(CTA_V, SUMI)], 38, ZEN, W)
    elif hook:
        parts = [p for row in hook for p in row]
        paper(im, (300, 28, 1620, 172), KINARI)
        d = ImageDraw.Draw(im)
        d.rectangle([300, 28, 1620, 38], fill=SHU)
        line(d, 54, parts, fit(d, parts, 84, DELA, 1220), DELA, W)
    # 動画の枠（墨の細い縁）と、動画を置く穴
    x0, y0, x1, y1 = hole
    d.rectangle([x0 - 6, y0 - 6, x1 + 5, y1 + 5], fill=SUMI)
    d.rectangle([x0, y0, x1 - 1, y1 - 1], fill=(0, 0, 0, 0))
    return im


if __name__ == "__main__":
    variant, orient, out = sys.argv[1], sys.argv[2], sys.argv[3]
    texts = [t for row in HOOKS.get(variant, []) for t, _ in row] + [CTA_V, "カードは選べない。武器は顔だけ。"]
    check_glyphs(texts)
    plate(variant, orient).save(out)
