"""Torii Gates and Lanterns adapter for the shared Timberborn Dev Tests launcher.

Finds tbtest.py through the TIMBERBORN_DEV_TESTS_ROOT environment variable, else the TIMBERBORN_DEV_TESTS_ROOT property
in the untracked DevTests/DevTests.local.props, which the DevTests build reads too.
"""
from pathlib import Path
import os
import re
import runpy
import sys

ROOT = Path(__file__).resolve().parents[1]
LOCAL_PROPS = ROOT / "DevTests" / "DevTests.local.props"


def harness_root():
    if os.environ.get("TIMBERBORN_DEV_TESTS_ROOT"):
        return Path(os.environ["TIMBERBORN_DEV_TESTS_ROOT"])
    if LOCAL_PROPS.is_file():
        match = re.search(r"<TIMBERBORN_DEV_TESTS_ROOT>(.*?)</TIMBERBORN_DEV_TESTS_ROOT>", LOCAL_PROPS.read_text(encoding="utf-8"))
        if match:
            return Path(match.group(1).strip())
    sys.exit("shared harness location not set: set the TIMBERBORN_DEV_TESTS_ROOT environment variable, or a "
             f"TIMBERBORN_DEV_TESTS_ROOT property in {LOCAL_PROPS}, to the Templates checkout's tools/timberborn-dev-tests")


if __name__ == "__main__":
    launcher = harness_root() / "tbtest.py"
    if not launcher.is_file():
        sys.exit(f"shared harness not found: {launcher}; point TIMBERBORN_DEV_TESTS_ROOT at tools/timberborn-dev-tests")
    sys.argv = [str(launcher), "--config", str(ROOT / "DevTests" / "devtests.json")] + sys.argv[1:]
    runpy.run_path(str(launcher), run_name="__main__")
