using System;
using System.Linq;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.BloomStructure;
using RenderStackStructure.ImageEffects.FastBloomStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static partial class Program
{
    private static void FastGraphs()
    {
        foreach (int resolution in new[] { 0, 1, -5 })
        foreach (int blur in new[] { 0, 1, 99 })
        foreach (int iterations in new[] { -1, 0, 1, 2 })
        {
            var p = FastProfile();
            Set(p, "_resolution", (FastBloomProfile.Resolution)resolution);
            Set(p, "_blurType", (FastBloomProfile.BlurType)blur);
            var e = new FastBloom(p)
            {
                BlurIterations = iterations,
                BlurSize = 2,
                Threshold = .3f,
                Intensity = .8f,
            };
            var c = Context();
            Reset();
            Check(e.Render(c) == RenderResult.Execute, "fast result");
            int n = Math.Max(iterations, 0);
            var a = Calls("command.allocate.short");
            Check(a.Length == 1 + 2 * n, "fast allocation count");
            Check(
                a.All(x =>
                    (int)x[2] == 83 / (resolution == 0 ? 4 : 2)
                    && (int)x[3] == 41 / (resolution == 0 ? 4 : 2)
                    && (int)x[4] == 0
                    && (FilterMode)x[5] == FilterMode.Bilinear
                ),
                "fast integer dimensions and arguments"
            );
            Check(
                Calls("command.release").Select(x => (int)x[1]).SequenceEqual(a.Select(x => (int)x[1])),
                "fast release acquisition order"
            );
            var t = Calls("command.blit.texture.pass");
            Check(t.Length == 2 && (int)t[0][4] == 1 && (int)t[1][4] == 0, "fast prefilter/composite passes");
            Check(
                ReferenceEquals(t[0][1], c.Source)
                    && ReferenceEquals(t[1][1], c.Source)
                    && ((RenderTargetIdentifier)t[1][2]).Texture == c.Destination,
                "fast original source composite"
            );
            var b = Calls("command.blit.identifiers.pass");
            Check(
                b.Length == 2 * n
                    && b.Select(x => (int)x[4])
                        .SequenceEqual(Enumerable.Range(0, n).SelectMany(_ => new[] { blur == 0 ? 2 : 4, blur == 0 ? 3 : 5 })),
                "fast blur passes"
            );
            var v = Calls("command.vector").Select(x => (Vector4)x[2]).ToArray();
            float size = resolution == 0 ? 1 : 2;
            Check(v.Length == n + 1 && v[0].x == size && v[0].y == 0 && v[0].z == .3f && v[0].w == .8f, "initial vector");
            Check(v.Skip(1).Select(x => x.x).SequenceEqual(Enumerable.Range(0, n).Select(i => size + i)), "live iteration radius");
            Check(Boundary.Calls.IndexOf("filter:1") < Boundary.Calls.IndexOf("width.get"), "filter before dimensions");
            Check(Calls("command.allocate").Length == 0 && Calls("object.hideflags").Length == 0, "original overload no extra state");
        }
        var disabled = new FastBloom(FastProfile()) { IsEnabled = false };
        Reset();
        Check(disabled.Render(null) == RenderResult.Skip && IntegrationBoundary.Calls.Count == 0, "disabled before null context");
        var tiny = new FastBloom(FastProfile()) { BlurIterations = 0 };
        var tc = Context(-3, 1);
        Reset();
        tiny.Render(tc);
        Check((int)Calls("command.allocate.short")[0][2] == 0 && (int)Calls("command.allocate.short")[0][3] == 0, "dimensions not clamped");
    }

    private static void ClassicGraphs()
    {
        foreach (HDRBloomMode hdr in new[] { HDRBloomMode.On, HDRBloomMode.Off })
        foreach (int blend in new[] { 0, 1, 27 })
        foreach (int count in new[] { -1, 0, 1, 3 })
        {
            var p = ClassicProfile(hdr);
            Set(p, "_screenBlendMode", (BloomScreenBlendMode)blend);
            Set(p, "_bloomBlurIterations", count);
            var e = new Bloom(null, p);
            var c = Context();
            Reset();
            Check(e.Render(c) == RenderResult.Execute, "classic result");
            var f = Calls("command.allocate.descriptor");
            var a = Calls("command.allocate");
            Check(f.Length == 1 && a.Length == 4, "classic five targets");
            var d = (RenderTextureDescriptor)f[0][2];
            Check(
                d.width == 83 && d.height == 41 && d.depthBufferBits == 3 && (FilterMode)f[0][3] == FilterMode.Point,
                "original descriptor Point"
            );
            Check(
                a.Select(x => (int)x[2]).SequenceEqual(new[] { 41, 20, 20, 20 })
                    && a.Select(x => (int)x[3]).SequenceEqual(new[] { 20, 10, 10, 10 }),
                "half/quarter signed divisions"
            );
            Check(
                a.All(x =>
                    (int)x[4] == 0
                    && (FilterMode)x[5] == FilterMode.Bilinear
                    && (RenderTextureFormat)x[6] == (hdr == HDRBloomMode.On ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32)
                    && (RenderTextureReadWrite)x[7] == RenderTextureReadWrite.Default
                    && (int)x[8] == 1
                    && !(bool)x[9]
                ),
                "nine-argument allocation"
            );
            int original = (int)f[0][1],
                half = (int)a[0][1],
                quarter = (int)a[1][1],
                bright = (int)a[2][1],
                temp = (int)a[3][1];
            Check(
                Calls("command.release").Select(x => (int)x[1]).SequenceEqual(new[] { original, half, quarter, bright, temp }),
                "classic forward releases"
            );
            var passes = Calls("command.blit.identifiers.pass");
            Check(
                passes.Length == 3
                    && (int)passes[0][4] == 2
                    && (int)passes[1][4] == 2
                    && (int)passes[2][4] == (hdr == HDRBloomMode.On ? 1 : blend),
                "classic downsample/composite passes"
            );
            Check(
                ((RenderTargetIdentifier)passes[0][1]).Id == original
                    && ((RenderTargetIdentifier)passes[0][2]).Id == half
                    && ((RenderTargetIdentifier)passes[1][1]).Id == half
                    && ((RenderTargetIdentifier)passes[1][2]).Id == quarter
                    && ((RenderTargetIdentifier)passes[2][1]).Id == quarter,
                "classic graph endpoints including zero iterations"
            );
            int n = Math.Max(count, 0);
            var b = Calls("command.blit.identifiers.material");
            Check(
                b.Length == 1 + 2 * n && ((RenderTargetIdentifier)b[0][1]).Id == quarter && ((RenderTargetIdentifier)b[0][2]).Id == bright,
                "bright original three-parameter overload"
            );
            Check(
                b.Skip(1)
                    .Select(x => ((RenderTargetIdentifier)x[1]).Id)
                    .SequenceEqual(Enumerable.Range(0, n).SelectMany(i => new[] { i == 0 ? bright : quarter, temp })),
                "first bright later quarter sources"
            );
            Check(
                b.Skip(1)
                    .Select(x => ((RenderTargetIdentifier)x[2]).Id)
                    .SequenceEqual(Enumerable.Range(0, n).SelectMany(_ => new[] { temp, quarter })),
                "separable destinations"
            );
            var threshold = (Vector4)Calls("material.vector")[0][2];
            Check(
                threshold.x == .5f && threshold.y == (hdr == HDRBloomMode.On ? 1 : 2) && threshold.z == 0 && threshold.w == 0,
                "threshold vector"
            );
            var v = Calls("command.vector").Select(x => (Vector4)x[2]).ToArray();
            Check(v.Length == 2 * n, "two offsets each iteration");
            for (int i = 0; i < n; i++)
            {
                float spread = (1 + i * .5f) * 1.5f;
                Check(Same(v[2 * i].y, spread / 512) && v[2 * i].x == 0, "fixed vertical scale");
                Check(Same(v[2 * i + 1].x, spread / (83f / 41) / 512) && v[2 * i + 1].y == 0, "aspect horizontal scale");
            }
            Check(
                Calls("material.float").Any(x => (float)x[2] == .5f) && Calls("material.float").Any(x => (float)x[2] == 1),
                "mask and intensity"
            );
        }
        var disabled = ClassicProfile();
        Set(disabled, "_isEnabled", false);
        var effect = new Bloom(null, disabled);
        Reset();
        Check(effect.Render(Context()) == RenderResult.Execute, "classic render does not skip enabled");
    }
}
