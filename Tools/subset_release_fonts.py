"""Regenerate the bundled display fonts after changing game text (requires fontTools)."""
from pathlib import Path
from fontTools import subset
from fontTools.ttLib import TTFont

root = Path(__file__).resolve().parents[1]
game = root / "Assets/KaoDeBabanuki"
text = set(range(0x20, 0x7f)) | set(range(0x3000, 0x3100)) | set(range(0xff01, 0xffef))
for directory, pattern in [(game / "Scripts", "*.cs"), (game / "Resources", "*.json"), (root / "Docs", "*.md")]:
    for path in directory.rglob(pattern):
        text.update(map(ord, path.read_text(encoding="utf-8")))
destination = game / "Fonts/Release"
destination.mkdir(exist_ok=True)
for name in ["ZenKakuGothicNew-Black", "DelaGothicOne-Regular", "ShipporiMinchoB1-ExtraBold"]:
    font = TTFont(game / "Fonts" / (name + ".ttf"), recalcTimestamp=False)
    options = subset.Options()
    options.name_IDs = ["*"]
    sub = subset.Subsetter(options=options)
    sub.populate(unicodes=text)
    sub.subset(font)
    # Give the derived fonts independent family and PostScript names; keep copyright and OFL records.
    family = "KaoGame " + name
    for record in font["name"].names:
        if record.nameID in (1, 3, 4, 6, 16):
            value = family.replace(" ", "") if record.nameID == 6 else family
            record.string = value.encode(record.getEncoding())
    font.save(destination / (name + ".ttf"))
