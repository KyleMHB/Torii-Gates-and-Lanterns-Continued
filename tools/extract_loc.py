"""Convert the original mod's four localisation files into 1.1 CSVs in the deploy folder, fixing their defects.

The author's and translators' text must not be committed while permission is pending (ticket 01), so the build reads it
from the research clone at deploy time. Usage: extract_loc.py <source_dir> <mod_dir>

Reads <source_dir>/{enUS,jaJP,deDE,ruRU}.txt and writes <mod_dir>/Localizations/<lang>_ToriiLanterns.csv. The game takes
the language from the file name before the first "_". enUS sets the keys: a key found only in another language is never
shown, so the script rejects it.

Transforms, each a defect in the original files:
- A text field that starts with a doubled quote and has an odd number of quotes has lost its opening quote, and gets it
  back (enUS GardenLantern.Flavor).
- Literal `\\u201E`-style escapes (15 in deDE) become the real characters.
- Only the Text column is kept. This drops translator comments, including the ruRU IronToriiGate.Description comment
  whose unquoted comma split the row into four fields.
- Text is trimmed (ruRU PrimitiveToriiGate.DisplayName has a leading space; the enUS validator rejects edge spaces).
- Keys no 1.1 spec references are dropped (the removed ForwardFacingBench and the tool-group descriptions).
  The tool-group names stay: the Moddable Tool Groups sub-groups show them.

Then tools/loc_overrides/<lang>.csv (ID,Text) replaces or adds rows: the enUS "lanterns" group name capitalised, typo
and grammar fixes in deDE and ruRU, their missing PaperLantern and settings keys, and the whole zhCN translation, which
the original never had.

Missing translations are left out on purpose: LocalizationLoader.GetLocalization falls back to the enUS text for a mod
key missing from another language, so players see English, not the raw key.
"""
import csv
import io
import re
import sys
from pathlib import Path

LANGUAGES = ["enUS", "jaJP", "deDE", "ruRU", "zhCN"]
# The port's own corrections and additions, keyed like the original's rows and applied over them. zhCN exists only here.
OVERRIDES_DIR = Path(__file__).parent / "loc_overrides"
DROPPED_KEYS = {
    "minorunara.Lantern.ForwardFacingBench.DisplayName",
    "minorunara.Lantern.ForwardFacingBench.Description",
    "minorunara.Lantern.ForwardFacingBench.Flavor",
    "minorunara.Lantern.LanternCategory.Description",
    "minorunara.ToriiGates.ToriiCategory.Description",
}
ESCAPE = re.compile(r"\\u([0-9A-Fa-f]{4})")


def repair_line(line):
    key, sep, rest = line.partition(",")
    # An odd number of quotes with the field starting `""` means the field's own opening quote is missing.
    if rest.startswith('""') and rest.count('"') % 2:
        rest = '"' + rest
    return key + sep + rest


def read_rows(path):
    rows = {}
    # Each line is parsed on its own so one malformed row cannot swallow the rows after it.
    for line in path.read_text(encoding="utf-8-sig").splitlines()[1:]:
        if not line.strip():
            continue
        fields = next(csv.reader([repair_line(line)]))
        key = fields[0].strip()
        text = fields[1] if len(fields) > 1 else ""
        text = ESCAPE.sub(lambda m: chr(int(m.group(1), 16)), text).strip()
        if key not in DROPPED_KEYS and text:
            rows[key] = text
    return rows


def read_overrides(lang):
    path = OVERRIDES_DIR / f"{lang}.csv"
    if not path.exists():
        return {}
    with path.open(encoding="utf-8-sig", newline="") as f:
        return {row["ID"].strip(): row["Text"].strip() for row in csv.DictReader(f)}


def write_csv(dest, rows):
    out = io.StringIO()
    writer = csv.writer(out, lineterminator="\n", quoting=csv.QUOTE_MINIMAL)
    writer.writerow(["ID", "Text", "Comment"])
    for key, text in rows.items():
        writer.writerow([key, text, ""])
    dest.parent.mkdir(parents=True, exist_ok=True)
    # No trailing newline: the enUS validator reports an empty line otherwise.
    dest.write_text(out.getvalue().rstrip("\n"), encoding="utf-8", newline="\n")


def main(source_dir, mod_dir):
    source_dir, mod_dir = Path(source_dir), Path(mod_dir)
    english = read_rows(source_dir / "enUS.txt")
    for lang in LANGUAGES:
        source = source_dir / f"{lang}.txt"
        rows = english if lang == "enUS" else (read_rows(source) if source.exists() else {})
        rows.update(read_overrides(lang))
        unknown = [k for k in rows if k not in english]
        if unknown:
            sys.exit(f"extract_loc: {lang} has keys missing from enUS: " + ", ".join(unknown))
        # enUS order, so the four files line up when compared.
        write_csv(mod_dir / "Localizations" / f"{lang}_ToriiLanterns.csv", {k: rows[k] for k in english if k in rows})


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2])
