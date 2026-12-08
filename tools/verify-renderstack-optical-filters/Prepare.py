"""Derive external recording fixtures only; all selected game sources link unchanged."""
import importlib.util
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
OUTPUT=ROOT/'out/renderstack-optical-filters/fixtures'


def prepare():
    path=ROOT/'tools/verify-renderstack-antialiasing-integration/Prepare.py'
    spec=importlib.util.spec_from_file_location('tone_engine_base',path)
    base=importlib.util.module_from_spec(spec);spec.loader.exec_module(base)
    base.OUTPUT=OUTPUT;base.prepare()
    for name,before,after in [('DerivedFixtures.cs','public class Object','public partial class Object'),('DerivedCameraFixtures.cs','public class Texture : Object','public partial class Texture : Object')]:
        path=OUTPUT/name;text=path.read_text()
        if text.count(before)!=1:raise ValueError('External engine partial extension point changed')
        text=text.replace(before,after)
        if name=='DerivedCameraFixtures.cs':
            marker='''        ARGBHalf = 2,
    }'''
            if text.count(marker)!=1:raise ValueError('External render texture enum extension point changed')
            text=text.replace(marker,'''        ARGBHalf = 2,
        DefaultHDR = 9,
        RGHalf = 13,
    }''')
        path.write_text(text,encoding='utf-8',newline='\n')
    path=ROOT/'tools/verify-renderstack-camera-resources/RenderUtilsFixtures.cs';text=path.read_text()
    if text.count('public struct Color')!=1:raise ValueError('External color extension point changed')
    (OUTPUT/'DerivedRenderUtilsFixtures.cs').write_text(text.replace('public struct Color','public partial struct Color'),encoding='utf-8',newline='\n')


if __name__=='__main__':prepare()
