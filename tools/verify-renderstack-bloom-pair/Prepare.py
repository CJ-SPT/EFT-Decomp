"""Derive external engine fixtures only; selected game sources remain unchanged."""
import importlib.util
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
OUTPUT=ROOT/'out/renderstack-bloom-pair/fixtures'
def prepare():
    path=ROOT/'tools/verify-renderstack-ultimate-bloom/Prepare.py'
    spec=importlib.util.spec_from_file_location('bloom_pair_engine_base',path)
    base=importlib.util.module_from_spec(spec);spec.loader.exec_module(base);base.OUTPUT=OUTPUT;base.prepare()
if __name__=='__main__':prepare()
