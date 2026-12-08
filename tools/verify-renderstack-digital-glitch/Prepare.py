"""Derive external recording fixtures only; game sources remain direct links."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
INPUT=ROOT/'tools/verify-renderstack-camera-resources'
OUTPUT=ROOT/'out/renderstack-digital-glitch/fixtures'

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
            text=replace(text,'public class Object\n','public partial class Object\n')
            text=replace(text,'public static implicit operator bool(Object o) => o is not null && !o.Destroyed;','public static implicit operator bool(Object o) { GlitchBoundary.Hit("object.live", o); return o is not null && !o.Destroyed; }')
        elif name=='CameraFixtures.cs':
            text=replace(text,'public static class Mathf','public static partial class Mathf')
            text=replace(text,'public sealed class RenderTexture : Texture','public sealed partial class RenderTexture : Texture')
            text=replace(text,'public class Texture : Object','public partial class Texture : Object')
            text=replace(text,'public struct Vector3\n','public partial struct Vector3\n')
            text=replace(text,'public struct Vector4\n','public partial struct Vector4\n')
            text=replace(text,'public readonly struct RenderTargetIdentifier','public readonly partial struct RenderTargetIdentifier')
            text=replace(text,'Point = 0,','Point = 0,\n        Bilinear = 1,')
        else:
            text=replace(text,'public struct Color\n','public partial struct Color\n')
            text=replace(text,'RenderUtilsBoundary.Hit("block.texture", this, nameID, value);','ColorBoundary.Hit("block.texture", this, nameID, value);')
        (OUTPUT/('Derived'+name)).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')

    text=(ROOT/'tools/verify-renderstack-color-correction/Fixtures.cs').read_text()
    text=replace(text,'public class Texture2D : Texture','public partial class Texture2D : Texture')
    text=replace(text,'public class AnimationCurve\n','public partial class AnimationCurve\n')
    text=replace(text,'ARGB32 = 5,','RGBA32 = 4,\n        ARGB32 = 5,')
    text=replace(text,'public sealed class ImageEffectContext','public sealed partial class ImageEffectContext')
    text=replace(text,'public CommandBuffer CommandBuffer { get; set; }','private CommandBuffer command; public CommandBuffer CommandBuffer { get { GlitchBoundary.Hit("context.command", this); return command; } set => command = value; }')
    text=replace(text,'public RenderTexture Source { get; set; }','private RenderTexture source; public RenderTexture Source { get { GlitchBoundary.Hit("context.source", this); return source; } set => source = value; }')
    text=replace(text,'public RenderTexture Destination { get; set; }','private RenderTexture destination; public RenderTexture Destination { get { GlitchBoundary.Hit("context.destination", this); return destination; } set => destination = value; }')
    (OUTPUT/'DerivedColorBoundaryFixtures.cs').write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')

if __name__=='__main__':prepare()
