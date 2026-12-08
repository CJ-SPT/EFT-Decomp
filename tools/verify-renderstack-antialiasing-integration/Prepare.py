"""Derive only external engine recording fixtures; actual game source is linked unchanged."""
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
INPUT=ROOT/'tools/verify-renderstack-camera-resources'
OUTPUT=ROOT/'out/renderstack-antialiasing-integration/fixtures'


def replace(text,before,after):
    if text.count(before)!=1:raise ValueError('Frozen external fixture extension point changed: '+before)
    return text.replace(before,after)


def prepare():
    OUTPUT.mkdir(parents=True,exist_ok=True)
    for name in ['Fixtures.cs','CameraFixtures.cs']:
        text=(INPUT/name).read_text()
        if name=='Fixtures.cs':
            text=replace(text,'public static class Shader','public partial class Shader : Object')
            text=replace(text,'return 71;','return IntegrationBoundary.Id(name);')
        else:
            for before,after in [('public struct Vector2\n','public partial struct Vector2\n'),('public struct Vector3\n','public partial struct Vector3\n'),
                ('public static class Mathf','public static partial class Mathf'),('public sealed class RenderTexture : Texture','public sealed partial class RenderTexture : Texture'),
                ('public readonly struct RenderTargetIdentifier','public readonly partial struct RenderTargetIdentifier')]:
                text=replace(text,before,after)
            text=replace(text,'public enum FilterMode\n    {\n        Point = 0,\n    }','public enum FilterMode\n    {\n        Point = 0,\n        Bilinear = 1,\n        Trilinear = 2,\n    }')
            text=replace(text,'public readonly UnityEngine.Texture Texture;','public readonly UnityEngine.Texture Texture;\n        public readonly int Id;\n        public readonly bool Builtin;')
            before='''                Boundary.Hit("camera.projection");
                return Projection;
            }
        }'''
            after='''                Boundary.Hit("camera.projection");
                return Projection;
            }
            set
            {
                IntegrationBoundary.Hit("camera.projection.set", this, value);
                Projection = value;
            }
        }'''
            text=replace(text,before,after)
        (OUTPUT/('Derived'+name)).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':prepare()
