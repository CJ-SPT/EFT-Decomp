using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.FXAA;
using RenderStackStructure.SuperSampling;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            checks++;
            return error;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Find(object target, string name) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

    private static T Get<T>(object target, string name) => (T)Find(target, name).GetValue(target);

    private static void Set(object target, string name, object value) => Find(target, name).SetValue(target, value);

    private static object Call(object target, string name, params object[] arguments)
    {
        try
        {
            return target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments);
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }

    private static void Reset()
    {
        Boundary.Reset();
        Mathf.Floored.Clear();
    }

    private static void Ops(params string[] operations) => Check(Boundary.Calls.SequenceEqual(operations), "exact operations");

    private static void Fail(string stage) =>
        Boundary.Callback = call =>
        {
            if (call == stage)
                throw new Failure();
        };

    private static int Id(string name) => Shader.Ids[name];

    private static bool Same(float a, float b) =>
        float.IsNaN(a) ? float.IsNaN(b) : BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static FastApproximateAntialiasingSettings FxaaSettings(Texture2D[] noise = null)
    {
        FastApproximateAntialiasingSettings settings = new();
        Set(settings, "_shader", new Shader());
        Set(settings, "_injectionPoint", new InjectionPoint());
        Set(
            settings,
            "_blueNoise64",
            noise
                ?? new[]
                {
                    new Texture2D { Label = "zero" },
                    new Texture2D
                    {
                        Label = "one",
                        Width = 32,
                        Height = 16,
                    },
                }
        );
        return settings;
    }

    private static SuperSamplingSettings SamplingSettings(ESuperSamplingMode mode)
    {
        SuperSamplingSettings settings = new();
        Set(settings, "_superSamplingMode", mode);
        Set(settings, "_bicubicSamplingShader", new Shader());
        Set(settings, "_injectionPoint", new InjectionPoint());
        return settings;
    }

    private sealed class Samples : Random
    {
        public readonly Queue<double> Values = new();
        public Action Reading;

        public override double NextDouble()
        {
            Boundary.Hit("random.next");
            Reading?.Invoke();
            return Values.Dequeue();
        }
    }

    private static void NumericAndCapture()
    {
        foreach (
            (float scale, Vector2Int input, Vector2Int expected) in new[]
            {
                (.5f, new Vector2Int(3, -3), new Vector2Int(1, -2)),
                (.75f, new Vector2Int(5, -5), new Vector2Int(3, -4)),
                (-.5f, new Vector2Int(3, -3), new Vector2Int(-2, 1)),
                (-0f, new Vector2Int(int.MinValue, int.MaxValue), new Vector2Int(0, 0)),
                (1f, new Vector2Int(int.MinValue, int.MaxValue), new Vector2Int(int.MinValue, int.MinValue)),
                (2f, new Vector2Int(int.MaxValue, int.MinValue), new Vector2Int(int.MinValue, int.MinValue)),
                (float.NaN, new Vector2Int(0, 1), new Vector2Int(int.MinValue, int.MinValue)),
                (float.PositiveInfinity, new Vector2Int(0, -1), new Vector2Int(int.MinValue, int.MinValue)),
                (float.NegativeInfinity, new Vector2Int(2, -2), new Vector2Int(int.MinValue, int.MinValue)),
            }
        )
        {
            Reset();
            Check(SuperSamplingHelper.GetResampledSize(scale, input) == expected, "native floor/float32/CVTT size edge");
            Ops("math.floor", "math.floor");
            Check(
                Same(Mathf.Floored[0], input.x * scale) && Same(Mathf.Floored[1], input.y * scale),
                "caller float32 products precede conversion boundary"
            );
        }
        foreach (
            (ESuperSamplingMode mode, int bits) in new[]
            {
                (ESuperSamplingMode.DownX05, 0x3F3504F3),
                (ESuperSamplingMode.DownX075, 0x3F5DB3D7),
                (ESuperSamplingMode.SuperX2, 0x3FB504F3),
                (ESuperSamplingMode.SuperX4, 0x40000000),
            }
        )
        {
            Check(BitConverter.SingleToInt32Bits(SuperSamplingHelper.GetResampledScale(mode)) == bits, "exact positive sqrt scale bits");
        }
        foreach (int value in new[] { -1, 4, int.MinValue, int.MaxValue })
        {
            var error = Throws<ArgumentOutOfRangeException>(
                () => SuperSamplingHelper.GetResampledScale((ESuperSamplingMode)value),
                "invalid scale mode"
            );
            Check(error.ParamName == "mode" && Equals(error.ActualValue, (ESuperSamplingMode)value), "mode exception identity/value");
        }
        Camera camera = new();
        RenderTexture captureInput = new();
        CommandBuffer buffer = new() { name = "capture" };
        camera.Target = captureInput;
        Reset();
        UpscalerInput.Capture(null, camera, captureInput);
        Ops("camera.target");
        camera.Target = null;
        Reset();
        UpscalerInput.Capture(buffer, camera, captureInput);
        Ops("camera.target", "capture:blit");
        Check(
            Equals(buffer.Blits.Single().Source.Value, BuiltinRenderTextureType.CameraTarget)
                && ReferenceEquals(buffer.Blits.Single().Destination.Value, captureInput),
            "capture builtin source and exact captureInput target"
        );
        Reset();
        Throws<NullReferenceException>(
            () => UpscalerInput.Capture(null, camera, captureInput),
            "different target dereferences command after camera getter"
        );
        Ops("camera.target");
        Reset();
        Throws<NullReferenceException>(() => UpscalerInput.Capture(buffer, null, captureInput), "null camera first");
        Ops();
        camera.Destroyed = true;
        camera.Target = captureInput;
        Reset();
        UpscalerInput.Capture(null, camera, captureInput);
        Ops("camera.target");
    }

    private static void Fxaa()
    {
        FeatureContext stored = new();
        var settings = FxaaSettings();
        Reset();
        var fxaa = new FastApproximateAntialiasing(settings, stored);
        Ops("cmd.new", "cmd.name:FastApproximateAntialiasing", "block.new", "material.new", "context.add");
        Check(fxaa.DepthTextureMode == (DepthTextureMode.Depth | DepthTextureMode.MotionVectors), "FXAA depth/motion requirement");
        Check(ReferenceEquals(stored.Buffers.Single().Point, settings.InjectionPoint), "constructor attachment identity");
        var block = Get<MaterialPropertyBlock>(fxaa, "_propertyBlock");
        var command = Get<CommandBuffer>(fxaa, "_commandBuffer");
        var random = Get<Random>(fxaa, "_random");
        var expectedRandom = new Random(1234);
        Check(random.NextDouble() == expectedRandom.NextDouble(), "original deterministic seed1234");
        Samples samples = new();
        samples.Values.Enqueue(.25);
        samples.Values.Enqueue(.75);
        Set(fxaa, "_random", samples);
        Reset();
        fxaa.PrepareRender(null);
        Ops("block.float:" + Id("_RenderViewportScaleFactor"));
        Check(block.Floats[Id("_RenderViewportScaleFactor")] == 1f, "prepare viewport factor");
        FeatureContext passed = new()
        {
            Descriptor = new RenderTextureDescriptor { width = 200, height = 100 },
        };
        stored.Active = new("stored.active");
        stored.Destination = new("stored.destination");
        Reset();
        int beforeBlits = RenderStackStructure.Utils.RenderStackUtils.Blits.Count;
        fxaa.Render(passed);
        Check(passed.TargetPool.Next == 1001 && stored.TargetPool.Next == 1000, "parameter context owns temporary pool");
        var recorded = RenderStackStructure.Utils.RenderStackUtils.Blits.Skip(beforeBlits).ToArray();
        Check(
            recorded.Length == 2
                && recorded[0].Pass == 0
                && recorded[1].Pass == 1
                && Equals(recorded[0].Source.Value, "stored.active")
                && Equals(recorded[1].Destination.Value, "stored.destination"),
            "stored context source/destination and two exact passes"
        );
        Check(ReferenceEquals(block.Textures[Id("_DitheringTex")], settings.BlueNoise64[1]), "preincrement selects initial noise1");
        Vector4 vector = block.Vectors[Id("_Dithering_Coords")];
        Check(
            vector.x == 6.25f && vector.y == 6.25f && vector.z == .25f && vector.w == .75f,
            "descriptor/noise ratios and float random coordinates"
        );
        Check(
            block.Floats[Id("_LumaInAlpha")] == 1f
                && command.Commands.Contains("enable:FXAA")
                && command.Commands.Contains("disable:FXAA_KEEP_ALPHA"),
            "quality/alpha commands"
        );
        Check(
            Boundary.Calls.IndexOf("context.descriptor") < Boundary.Calls.IndexOf("FastApproximateAntialiasing:clear")
                && Boundary.Calls.IndexOf("utils.blit:0") < Boundary.Calls.IndexOf("random.next"),
            "descriptor before Clear, first pass before noise state"
        );
        Set(settings, "_fastMode", true);
        Set(settings, "_keepAlpha", true);
        samples.Values.Enqueue(.125);
        samples.Values.Enqueue(.875);
        Reset();
        fxaa.Render(passed);
        Check(
            Get<int>(fxaa, "_noiseTextureIndex") == 0 && ReferenceEquals(block.Textures[Id("_DitheringTex")], settings.BlueNoise64[0]),
            "noise wrap"
        );
        Check(
            command.Commands.Contains("enable:FXAA_LOW")
                && command.Commands.Contains("enable:FXAA_KEEP_ALPHA")
                && block.Floats[Id("_LumaInAlpha")] == 0,
            "fast and keep-alpha paths"
        );
        Reset();
        fxaa.NotifySizeChanged();
        Ops();
        Reset();
        fxaa.Dispose();
        Ops("context.remove", "FastApproximateAntialiasing:dispose", "utils.destroy");
        Check(command.Disposed && stored.Buffers.Count == 0 && Get<Material>(fxaa, "_material").Destroyed, "FXAA resource disposal");
        foreach (
            string failure in new[]
            {
                "context.active",
                "context.destination",
                "pool.get",
                "context.descriptor",
                "FastApproximateAntialiasing:clear",
                "utils.blit:0",
                "block.texture:" + Id("_DitheringTex"),
                "utils.blit:1",
            }
        )
        {
            settings = FxaaSettings();
            fxaa = new(settings, new());
            samples = new();
            samples.Values.Enqueue(.1);
            samples.Values.Enqueue(.2);
            Set(fxaa, "_random", samples);
            Reset();
            Fail(failure);
            Throws<Failure>(() => fxaa.Render(new()), "FXAA failed stage " + failure);
            Check(
                Boundary.Calls.Last() == failure && !Boundary.Calls.Any(call => call.Contains(":release:")),
                "failed FXAA does not invent temporary cleanup"
            );
        }
        settings = FxaaSettings(Array.Empty<Texture2D>());
        fxaa = new(settings, new());
        samples = new();
        samples.Values.Enqueue(0);
        samples.Values.Enqueue(0);
        Set(fxaa, "_random", samples);
        Reset();
        Throws<IndexOutOfRangeException>(() => fxaa.Render(new()), "empty noise array after random calls");
        Check(
            Boundary.Calls.Count(call => call == "random.next") == 2 && Get<int>(fxaa, "_noiseTextureIndex") == 0,
            "empty noise preserves original work/failure order"
        );
        foreach (string stage in new[] { "context.remove", "FastApproximateAntialiasing:dispose", "utils.destroy" })
        {
            fxaa = new(FxaaSettings(), new());
            Reset();
            Fail(stage);
            Throws<Failure>(fxaa.Dispose, "FXAA dispose failure " + stage);
            Check(Boundary.Calls.Last() == stage, "FXAA dispose stops at failure");
        }
    }

    private static void Sampling()
    {
        foreach (ESuperSamplingMode mode in Enum.GetValues<ESuperSamplingMode>())
        {
            var settings = SamplingSettings(mode);
            FeatureContext context = new();
            Reset();
            var upscaler = new SuperSamplingUpscaler(settings, context);
            Check(
                ReferenceEquals(upscaler.InjectionPoint, settings.InjectionPoint) && upscaler.DepthTextureMode == 0,
                "upscaler properties"
            );
            Check(
                context.Buffers.Count == 1 && context.Camera.Buffers.Count == (mode >= ESuperSamplingMode.SuperX2 ? 2 : 0),
                "mode-dependent auxiliary attachments"
            );
            Check(ReferenceEquals(Get<Camera>(upscaler, "_camera"), context.Camera), "stored camera identity");
            var low = upscaler.LowResTarget;
            var high = upscaler.HighResTarget;
            Check(high.Size == context.Size && low.Size == Get<Vector2Int>(upscaler, "_previousSize"), "initial target sizes/cache");
            Reset();
            upscaler.PrepareRender(null);
            Ops();
            Reset();
            upscaler.Render(context);
            var command = Get<CommandBuffer>(upscaler, "_superSamplingBuffer");
            Check(
                command.Blits.Count == 1
                    && command.Draws.Count == 1
                    && ReferenceEquals(command.LastTarget.Value, high.Texture)
                    && ReferenceEquals(command.GlobalTextures.Single().Value.Value, low.Texture),
                "main capture/draw target identity"
            );
            Check(
                command.Draws.Single().Pass == 0
                    && command.Draws.Single().Topology == MeshTopology.Triangles
                    && command.Draws.Single().Count == 3,
                "exact procedural draw"
            );
            Check(
                command.Draws.Single().Instances == 1 && command.Draws.Single().Properties == null,
                "original explicit draw instance/property arguments"
            );
            if (mode >= ESuperSamplingMode.SuperX2)
            {
                foreach (string name in new[] { "_cmdBufAfterForwardOpaque", "_cmdBufAfterForwardAlpha" })
                {
                    var auxiliary = Get<CommandBuffer>(upscaler, name);
                    Check(
                        ReferenceEquals(auxiliary.LastTarget.Value, high.Texture)
                            && Equals(auxiliary.GlobalTextures.Single().Value.Value, BuiltinRenderTextureType.CameraTarget),
                        "auxiliary samples builtin camera target"
                    );
                    Check(
                        auxiliary.Draws.Single().Pass == 0
                            && auxiliary.Draws.Single().Count == 3
                            && auxiliary.Draws.Single().Instances == 1
                            && auxiliary.Draws.Single().Properties == null,
                        "auxiliary draw"
                    );
                }
            }
            Reset();
            upscaler.NotifySizeChanged(new(91, 73));
            Check(
                high.Size == new Vector2Int(91, 73) && low.Size == Get<Vector2Int>(upscaler, "_previousSize"),
                "Notify uses explicit high size and stored-context low size"
            );
            Reset();
            upscaler.Dispose();
            Check(
                low.Disposed && high.Disposed && command.Disposed && context.Buffers.Count == 0 && context.Camera.Buffers.Count == 0,
                "upscaler complete disposal"
            );
            Check(
                Boundary.Calls.IndexOf("target.dispose:SuperSampling Source Target")
                    < Boundary.Calls.IndexOf("target.dispose:SuperSampling Destination Target")
                    && Boundary.Calls.Last() == "utils.destroy",
                "low then high then commands then material"
            );
        }
        var mutable = SamplingSettings(ESuperSamplingMode.SuperX2);
        FeatureContext zero = new() { Size = new(0, 0) };
        var sameSize = new SuperSamplingUpscaler(mutable, zero);
        sameSize.Render(zero);
        Set(mutable, "_superSamplingMode", ESuperSamplingMode.DownX05);
        Reset();
        sameSize.Render(zero);
        Check(
            zero.Camera.Buffers.Count == 2 && Get<CommandBuffer>(sameSize, "_cmdBufAfterForwardOpaque").Draws.Count == 1,
            "equal size mode change retains old auxiliary buffers/commands"
        );
        Check(!Boundary.Calls.Any(call => call.StartsWith("camera.remove")), "Render updates attachments only when low size changes");
        Reset();
        sameSize.NotifySizeChanged(new(10, 10));
        Check(zero.Camera.Buffers.Count == 0, "Notify always updates attachments");
        FeatureContext stored = new();
        mutable = SamplingSettings(ESuperSamplingMode.DownX05);
        var sampling = new SuperSamplingUpscaler(mutable, stored);
        FeatureContext passed = new() { Size = new(10, 10) };
        Reset();
        sampling.Render(passed);
        Check(
            sampling.LowResTarget.Size == new Vector2Int(7, 7) && sampling.HighResTarget.Size == stored.Size,
            "Render low size uses passed context and leaves high target"
        );
        foreach (bool notify in new[] { false, true })
        {
            mutable = SamplingSettings(ESuperSamplingMode.DownX05);
            stored = new();
            sampling = new(mutable, stored);
            Vector2Int previous = Get<Vector2Int>(sampling, "_previousSize");
            Set(mutable, "_superSamplingMode", ESuperSamplingMode.SuperX2);
            Reset();
            Fail("camera.add:AfterForwardOpaque");
            if (notify)
                Throws<Failure>(() => sampling.NotifySizeChanged(new(100, 80)), "Notify attachment failure");
            else
                Throws<Failure>(() => sampling.Render(stored), "Render attachment failure");
            Check(
                Get<ESuperSamplingMode>(sampling, "_currentSuperSamplingMode") == ESuperSamplingMode.SuperX2,
                "mode publication precedes attachment failure"
            );
            Check(
                (Get<Vector2Int>(sampling, "_previousSize") == previous) == !notify,
                "different Render/Notify previous-size publication points"
            );
        }
    }

    private static void FailureAndCallbackEdges()
    {
        Reset();
        var defaults = new FastApproximateAntialiasingSettings();
        Check(
            defaults.BlueNoise64 == null
                && !defaults.FastMode
                && !defaults.KeepAlpha
                && defaults.Shader == null
                && defaults.InjectionPoint == null,
            "FXAA settings retain serialized defaults"
        );
        Ops();
        Reset();
        var samplingDefaults = new SuperSamplingSettings();
        Check(
            samplingDefaults.SuperSamplingMode == ESuperSamplingMode.DownX05
                && samplingDefaults.BicubicSamplingShader == null
                && samplingDefaults.InjectionPoint == null
                && samplingDefaults.IsSupported(),
            "sampling settings defaults and original supported leaf"
        );
        Ops();
        Reset();
        Throws<NullReferenceException>(
            () => new FastApproximateAntialiasing(null, new()),
            "null FXAA settings after buffer/block allocations"
        );
        Ops("cmd.new", "cmd.name:FastApproximateAntialiasing", "block.new");
        Reset();
        Throws<NullReferenceException>(() => new SuperSamplingUpscaler(null, new()), "null sampling settings before resources");
        Ops();
        var invalid = SamplingSettings((ESuperSamplingMode)4);
        Reset();
        Throws<ArgumentOutOfRangeException>(
            () => new SuperSamplingUpscaler(invalid, new()),
            "invalid mode after material/command allocation"
        );
        Ops("material.new", "cmd.new", "cmd.name:SuperSampling");
        foreach (string failure in new[] { "cmd.new", "cmd.name:FastApproximateAntialiasing", "block.new", "material.new", "context.add" })
        {
            var settings = FxaaSettings();
            Reset();
            Fail(failure);
            Throws<Failure>(() => settings.Create(new()), "FXAA factory failed constructor stage " + failure);
            Check(
                Boundary.Calls.Last() == failure
                    && !Boundary.Calls.Contains("utils.destroy")
                    && !Boundary.Calls.Any(value => value.EndsWith(":dispose")),
                "FXAA factory adds no cleanup"
            );
        }
        foreach (
            string failure in new[]
            {
                "material.new",
                "cmd.new",
                "cmd.name:SuperSampling",
                "context.size",
                "target.new:SuperSampling Source Target",
                "target.new:SuperSampling Destination Target",
                "context.add",
            }
        )
        {
            var settings = SamplingSettings(ESuperSamplingMode.DownX05);
            Reset();
            Fail(failure);
            Throws<Failure>(() => settings.Create(new()), "sampling factory failed constructor stage " + failure);
            Check(
                Boundary.Calls.Last() == failure
                    && !Boundary.Calls.Contains("utils.destroy")
                    && !Boundary.Calls.Any(value => value.StartsWith("target.dispose:")),
                "sampling factory adds no cleanup"
            );
        }
        Reset();
        var fxaaSettings = FxaaSettings();
        FeatureContext context = new();
        var fxaa = (FastApproximateAntialiasing)fxaaSettings.Create(context);
        Check(
            ReferenceEquals(Get<FastApproximateAntialiasingSettings>(fxaa, "_settings"), fxaaSettings),
            "FXAA factory forwards this identity"
        );
        var originalNoise = fxaaSettings.BlueNoise64;
        Samples samples = new();
        samples.Values.Enqueue(.2);
        samples.Values.Enqueue(.3);
        samples.Reading = () => Set(fxaaSettings, "_blueNoise64", new[] { new Texture2D { Label = "replacement" } });
        Set(fxaa, "_random", samples);
        Reset();
        Boundary.Callback = call =>
        {
            if (call == "utils.blit:0")
                Set(fxaaSettings, "_keepAlpha", true);
        };
        fxaa.Render(context);
        var block = Get<MaterialPropertyBlock>(fxaa, "_propertyBlock");
        Check(
            ReferenceEquals(block.Textures[Id("_DitheringTex")], originalNoise[1]),
            "noise array snapshot survives random callback replacement"
        );
        Check(
            block.Floats[Id("_LumaInAlpha")] == 1f
                && Get<CommandBuffer>(fxaa, "_commandBuffer").Commands.Contains("enable:FXAA_KEEP_ALPHA"),
            "alpha settings reread after first pass callback"
        );
        fxaaSettings = FxaaSettings();
        fxaa = new(fxaaSettings, context);
        Set(fxaaSettings, "_blueNoise64", null);
        Reset();
        Throws<NullReferenceException>(() => fxaa.Render(context), "null noise after index publication");
        Check(
            Get<int>(fxaa, "_noiseTextureIndex") == 1 && !Boundary.Calls.Contains("random.next"),
            "null noise preserves index increment before length failure"
        );
        fxaaSettings = FxaaSettings();
        fxaa = new(fxaaSettings, context);
        Set(fxaa, "_noiseTextureIndex", int.MaxValue);
        samples = new();
        samples.Values.Enqueue(0);
        samples.Values.Enqueue(0);
        Set(fxaa, "_random", samples);
        Reset();
        Throws<IndexOutOfRangeException>(() => fxaa.Render(context), "native unchecked noise increment overflow");
        Check(
            Get<int>(fxaa, "_noiseTextureIndex") == int.MinValue && Boundary.Calls.Count(value => value == "random.next") == 2,
            "overflow does not add negative-index normalization"
        );
        var settings2 = SamplingSettings(ESuperSamplingMode.SuperX2);
        context = new();
        var sampling = (SuperSamplingUpscaler)settings2.Create(context);
        Check(
            ReferenceEquals(Get<SuperSamplingSettings>(sampling, "_superSamplingSettings"), settings2),
            "sampling factory forwards this identity"
        );
        Reset();
        Throws<NullReferenceException>(
            () => Call(sampling, "Resample", null, null, null),
            "resample dispatch reaches active upscale buffers"
        );
        Ops("[rs] SuperSampling AfterForwardOpaque:clear");
        Set(sampling, "_cmdBufAfterForwardOpaque", null);
        Set(sampling, "_cmdBufAfterForwardAlpha", null);
        Set(sampling, "_superSamplingBuffer", null);
        Reset();
        Call(sampling, "Upscale", null, null, null);
        Call(sampling, "Downscale", null, null, null);
        Ops();
        Set(sampling, "_currentSuperSamplingMode", (ESuperSamplingMode)4);
        var badMode = Throws<ArgumentOutOfRangeException>(
            () => Call(sampling, "Resample", null, null, null),
            "resample invalid mode without dereferencing targets"
        );
        Check(badMode.ParamName == null && badMode.ActualValue == null, "resample default exception differs from scale exception");
        Check(
            Throws<ArgumentOutOfRangeException>(
                () => Call(sampling, "GetNewSize", (ESuperSamplingMode)4, null),
                "invalid mode before context access"
            ).ParamName == "mode",
            "GetNewSize preserves helper exception"
        );
        foreach (
            string stage in new[]
            {
                "context.remove",
                "target.dispose:SuperSampling Source Target",
                "target.dispose:SuperSampling Destination Target",
                "SuperSampling:dispose",
                "camera.remove:AfterForwardOpaque",
                "[rs] SuperSampling AfterForwardOpaque:dispose",
                "utils.destroy",
            }
        )
        {
            Reset();
            sampling = new(SamplingSettings(ESuperSamplingMode.SuperX2), new());
            Reset();
            Fail(stage);
            Throws<Failure>(sampling.Dispose, "sampling disposal failure " + stage);
            Check(Boundary.Calls.Last() == stage, "sampling disposal stops at each failure boundary");
        }
    }

    private static void Main()
    {
        RuntimeHelpers.RunClassConstructor(typeof(FastApproximateAntialiasing).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(SuperSamplingUpscaler).TypeHandle);
        Check(
            Shader.Ids.Keys.SequenceEqual(
                new[] { "_DitheringTex", "_Dithering_Coords", "_LumaInAlpha", "_RenderViewportScaleFactor", "_MainTex" }
            ),
            "ordered static property names"
        );
        Check(
            (int)DepthTextureMode.None == 0 && (int)DepthTextureMode.Depth == 1 && (int)DepthTextureMode.MotionVectors == 4,
            "original native depth enum values"
        );
        Check((int)FilterMode.Bilinear == 1 && (int)MeshTopology.Triangles == 0, "original native filter/topology enum values");
        Check(
            (int)CameraEvent.AfterForwardOpaque == 11 && (int)CameraEvent.AfterForwardAlpha == 17,
            "original native auxiliary camera event values"
        );
        Check(
            (int)BuiltinRenderTextureType.CameraTarget == 2 && (int)BuiltinRenderTextureType.CurrentActive == 1,
            "original native builtin render target values"
        );
        Check(
            (int)ESuperSamplingMode.DownX05 == 0
                && (int)ESuperSamplingMode.DownX075 == 1
                && (int)ESuperSamplingMode.SuperX2 == 2
                && (int)ESuperSamplingMode.SuperX4 == 3,
            "original native sampling mode values"
        );
        var draw = typeof(CommandBuffer).GetMethod("DrawProcedural").GetParameters();
        Check(
            draw.Select(parameter => parameter.Name)
                .SequenceEqual(new[] { "matrix", "material", "shaderPass", "topology", "vertexCount", "instanceCount", "properties" })
                && draw.All(parameter => !parameter.IsOptional),
            "exact original seven-argument DrawProcedural boundary"
        );
        NumericAndCapture();
        Fxaa();
        Sampling();
        FailureAndCallbackEdges();
        Console.WriteLine("RENDERSTACK_RESAMPLING_OK checks=" + checks);
    }
}
