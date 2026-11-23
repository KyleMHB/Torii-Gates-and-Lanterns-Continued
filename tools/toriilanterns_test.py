"""Torii Gates and Lanterns adapter for the shared Timberborn Dev Tests launcher.

Finds tbtest.py through TIMBERBORN_DEV_TESTS_ROOT, then the TIMBERBORN_DEV_TESTS_ROOT property in the untracked
DevTests/DevTests.local.props, then the Templates checkout at E:/Coding/Templates.
"""
from pathlib import Path
import os
import re
import runpy
import sys

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_ROOT = "E:/Coding/Templates/tools/timberborn-dev-tests"


def harness_root():
    if os.environ.get("TIMBERBORN_DEV_TESTS_ROOT"):
        return Path(os.environ["TIMBERBORN_DEV_TESTS_ROOT"])
    props = ROOT / "DevTests" / "DevTests.local.props"
    if props.is_file():
        match = re.search(r"<TIMBERBORN_DEV_TESTS_ROOT>(.*?)</TIMBERBORN_DEV_TESTS_ROOT>", props.read_text(encoding="utf-8"))
        if match:
            return Path(match.group(1).strip())
    return Path(DEFAULT_ROOT)


if __name__ == "__main__":
    launcher = harness_root() / "tbtest.py"
    if not launcher.is_file():
        sys.exit(f"shared harness not found: {launcher}; set TIMBERBORN_DEV_TESTS_ROOT to tools/timberborn-dev-tests")
    sys.argv = [str(launcher), "--config", str(ROOT / "DevTests" / "devtests.json")] + sys.argv[1:]
    runpy.run_path(str(launcher), run_name="__main__")
