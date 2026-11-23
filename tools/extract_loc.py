"""Copy selected rows from the original mod's localisation file into a 1.1 CSV in the deploy folder.

The author's text must not be committed while permission is pending (ticket 01), so the build reads it from the research
clone at deploy time. Usage: extract_loc.py <source.txt> <dest.csv> <key> [<key> ...]

Each selected line is parsed on its own, because the source has a malformed row elsewhere. Rows are written with the three
columns the game's enUS validator expects (ID,Text,Comment), with no blank lines.
"""
import csv
import io
import sys
from pathlib import Path


def main(source, dest, keys):
    wanted = set(keys)
    rows = {}
    for line in Path(source).read_text(encoding="utf-8-sig").splitlines():
        key = line.split(",", 1)[0]
        if key in wanted:
            fields = next(csv.reader([line]))
            rows[key] = fields[1].strip() if len(fields) > 1 else ""
    missing = [k for k in keys if k not in rows]
    if missing:
        sys.exit("extract_loc: keys not found in " + source + ": " + ", ".join(missing))
    out = io.StringIO()
    writer = csv.writer(out, lineterminator="\n", quoting=csv.QUOTE_MINIMAL)
    writer.writerow(["ID", "Text", "Comment"])
    for key in keys:
        writer.writerow([key, rows[key], ""])
    Path(dest).parent.mkdir(parents=True, exist_ok=True)
    Path(dest).write_text(out.getvalue().rstrip("\n"), encoding="utf-8")


if __name__ == "__main__":
    if len(sys.argv) < 4:
        sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2], sys.argv[3:])
