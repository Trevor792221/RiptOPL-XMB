#!/usr/bin/env python3
"""make_titles.py GameIndex.yaml titles.txt: PCSX2's game list as "SLUS_203.12 Title" lines, sorted by ID.

English names where the list has them, in plain ASCII, since they become file names on the PS2."""
import re, sys, unicodedata
import yaml

SWAP = {"’": "'", "‘": "'", "“": '"', "”": '"', "–": "-", "—": "-", "―": "-", "～": "-", "〜": "-", "・": " ", "×": "x", "™": "", "®": "", "©": "",
        "ß": "ss", "æ": "ae", "Æ": "AE", "ø": "o", "Ø": "O", "œ": "oe", "Œ": "OE", "ł": "l", "Ł": "L", "ð": "d", "þ": "th", "…": "...",
        "★": " ", "☆": " ", "♪": " ", "♥": " ", "♡": " ", "°": " ", "º": "o", "ª": "a", "¡": "", "¿": ""}


def plain(text):
    text = "".join(SWAP.get(c, c) for c in text)
    text = unicodedata.normalize("NFKD", text)
    return " ".join("".join(c for c in text if " " <= c <= "~").split())


def main(source, target):
    games = yaml.load(open(source, encoding="utf-8"), Loader=getattr(yaml, "CSafeLoader", yaml.SafeLoader))
    lines, dropped = [], []
    for serial, game in games.items():
        m = re.fullmatch(r"([A-Z]{4})-(\d{3})(\d{2})", serial)
        name = plain(str(game.get("name-en") or game.get("name") or ""))
        if not m or not re.search(r"[A-Za-z0-9]", name):
            dropped.append(serial)
            continue
        lines.append(f"{m[1]}_{m[2]}.{m[3]} {name[:110].rstrip()}\n")
    lines.sort()
    open(target, "w", newline="").writelines(lines)
    print(len(lines), "titles,", len(dropped), "left out:", dropped[:20])


main(*sys.argv[1:])
