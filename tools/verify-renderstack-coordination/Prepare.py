"""Derive only external recording fixtures; never rewrite original game sources."""
from pathlib import Path

HERE = Path(__file__).resolve().parent
INPUTS = HERE.parent / 'verify-renderstack-feature-context'


def prepare():
    for name in ['Fixtures.cs', 'CameraFixtures.cs', 'ContextFixtures.cs']:
        text = (INPUTS / name).read_text()
        if name == 'Fixtures.cs':
            before='public static class Shader'
            if text.count(before)!=1:raise ValueError('Shader fixture changed')
            text=text.replace(before,'public static partial class Shader')
        if name == 'CameraFixtures.cs':
            before = 'public sealed class RenderTexture : Texture'
            if text.count(before) != 1:
                raise ValueError('external texture fixture shape changed')
            text = text.replace(before, 'public sealed partial class RenderTexture : Texture')
        if name == 'CameraFixtures.cs':
            before='public struct Vector2Int : IEquatable<Vector2Int>'
            if text.count(before)!=1:raise ValueError('Vector2Int fixture changed')
            text=text.replace(before,'public partial struct Vector2Int : IEquatable<Vector2Int>')
            before='''                Boundary.Hit("camera.nonJittered");
                return NonJittered;
            }
        }'''
            after='''                Boundary.Hit("camera.nonJittered");
                return NonJittered;
            }
            set
            {
                Boundary.Hit("camera.nonJittered.set");
                NonJittered = value;
            }
        }'''
            if text.count(before)!=1:raise ValueError('Projection fixture changed')
            text=text.replace(before,after)
        if name == 'ContextFixtures.cs':
            before = 'public readonly struct RenderTargetIdentifier'
            if text.count(before) != 1:
                raise ValueError('external target identifier fixture shape changed')
            text = text.replace(before, 'public readonly partial struct RenderTargetIdentifier')
            if text.count('            Keywords.Clear();') != 1:
                raise ValueError('external command Clear fixture shape changed')
            text = text.replace('            Keywords.Clear();', '            Keywords.Clear();\n            Blits.Clear();\n            Samples.Clear();')
        (HERE / ('Derived' + name)).write_text(text.rstrip() + '\n', encoding='utf-8', newline='\n')


if __name__ == '__main__':
    prepare()
