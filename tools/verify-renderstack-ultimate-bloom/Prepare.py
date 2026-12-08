"""Derive external engine fixtures only; every selected game source is linked unchanged."""
import importlib.util
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
OUTPUT=ROOT/'out/renderstack-ultimate-bloom/fixtures'

def prepare():
    path=ROOT/'tools/verify-renderstack-tone-mapping/Prepare.py'
    spec=importlib.util.spec_from_file_location('bloom_engine_base',path)
    base=importlib.util.module_from_spec(spec);spec.loader.exec_module(base);base.OUTPUT=OUTPUT;base.prepare()
    path=ROOT/'tools/verify-renderstack-tone-mapping/Extensions.cs';text=path.read_text()
    for before,after in [('public sealed class Texture2D : Texture','public sealed partial class Texture2D : Texture'),('DontSave = 52,','DontSave = 52,\n        HideAndDontSave = 61,')]:
        if text.count(before)!=1:raise ValueError('Exact external fixture extension point changed: '+before)
        text=text.replace(before,after)
    (OUTPUT/'DerivedExtensions.cs').write_text(text,encoding='utf-8',newline='\n')

if __name__=='__main__':prepare()
