"""Derive external recording fixtures only; game sources remain direct links."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
INPUT=ROOT/'tools/verify-renderstack-camera-resources'
OUTPUT=ROOT/'out/renderstack-color-correction/fixtures'

def replace(text,before,after):
    if text.count(before)!=1:raise ValueError('External fixture extension point changed: '+before)
    return text.replace(before,after)

def prepare():
    OUTPUT.mkdir(parents=True,exist_ok=True)
    for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']:
        text=(INPUT/name).read_text()
        if name=='Fixtures.cs':
            text=replace(text,'public static class Shader','public class Shader : Object')
            text=replace(text,'return 71;','return ColorBoundary.Id(name);')
        elif name=='CameraFixtures.cs':
            text=replace(text,'public static class Mathf','public static partial class Mathf')
            text=replace(text,'public class Texture : Object','public partial class Texture : Object')
        else:
            text=replace(text,'public struct Color\n','public partial struct Color\n')
        (OUTPUT/('Derived'+name)).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')

if __name__=='__main__':prepare()
