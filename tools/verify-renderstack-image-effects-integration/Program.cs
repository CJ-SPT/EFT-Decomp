using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class Failure : Exception { }

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + ": " + string.Join(",", Boundary.Calls));
    }

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            checks++;
            return;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static T Field<T>(object value, string name) =>
        (T)value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private sealed class Presenter : IPresenter
    {
        public Vector2Int Size = new(640, 480);
        public Vector2Int ScreenSize => Size;

        public void Dispose() { }

        public void SetUpscaler(IUpscaler value) { }

        public void Render() { }

        public void PostRender() { }
    }

    private sealed class Upscaler : IUpscaler
    {
        public DynamicRenderTarget HighResTarget { get; set; }
        public DynamicRenderTarget LowResTarget { get; set; }
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;
        public InjectionPoint InjectionPoint { get; set; }

        public bool IsEmpty() => false;

        public void PrepareRender(FeatureContext context) { }

        public void Render(FeatureContext context) { }

        public void Dispose() { }

        public void NotifySizeChanged(Vector2Int size) { }
    }

    private sealed class Effect : IImageEffect
    {
        public bool IsEnabled { get; set; } = true;
        public RenderResult Result;
        public Action Callback;
        public readonly List<(RenderTexture Source, RenderTexture Destination)> Inputs = new();
        public readonly List<Vector2Int> Sizes = new();
        public int Disposed;

        public RenderResult Render(ImageEffectContext context)
        {
            Inputs.Add((context.Source, context.Destination));
            Boundary.Hit("effect.render");
            Callback?.Invoke();
            return Result;
        }

        public void NotifySizeChanged(Vector2Int size)
        {
            Sizes.Add(size);
            Boundary.Hit("effect.notify");
        }

        public void Dispose()
        {
            Disposed++;
            Boundary.Hit("effect.dispose");
        }
    }

    private sealed class Setup
    {
        public readonly Camera Camera = new() { Hdr = true };
        public readonly Presenter Presenter = new();
        public readonly InjectionPoint Before = new(),
            Up = new(),
            After = new();
        public readonly FeatureContext Context;
        public readonly Upscaler Upscaler;

        public Setup()
        {
            Camera.name = "effects camera";
            var profile = RenderOrderProfile.Create<RenderOrderProfile>(
                new[] { new InjectionEventData(CameraEvent.BeforeGBuffer, new[] { Before, Up, After }) }
            );
            Context = new FeatureContext(
                new CameraInfo(Camera, new RenderStackStructure.Data.CameraType(), Presenter),
                profile,
                new CameraOutputSettings(.3f, 500f, 60f, false, CameraClearFlags.Color, 0),
                Presenter
            );
            Upscaler = new()
            {
                InjectionPoint = Up,
                LowResTarget = new DynamicRenderTarget("low", RenderTextureFormat.ARGB32, new(80, 60)),
                HighResTarget = new DynamicRenderTarget("high", RenderTextureFormat.ARGBHalf, new(160, 120)),
            };
            Context.SetUpscaler(Upscaler);
            Boundary.Reset();
        }
    }

    private static void ConnectedTargets()
    {
        foreach (bool after in new[] { false, true })
        {
            Setup setup = new();
            ImageEffects effects = new(setup.Context, after ? setup.After : setup.Before);
            CommandBuffer buffer = Field<CommandBuffer>(effects, "_commandBuffer");
            RenderTexture first = Field<RenderTexture>(effects, "_tex1"),
                second = Field<RenderTexture>(effects, "_tex2");
            Check(
                buffer.RecordedName == "[rs] Image Effects" && setup.Camera.Buffers.Any(p => ReferenceEquals(p.Buffer, buffer)),
                "actual context/order attachment and name prefix"
            );
            Check(first.width == (after ? 160 : 80) && first.height == (after ? 120 : 60), "actual upscaler-relative target descriptor");
            Check(first.Format == RenderTextureFormat.ARGBHalf && first.Depth == 24, "actual descriptor format/depth");
            Check(
                ReferenceEquals(effects.Context.Camera, setup.Camera)
                    && ReferenceEquals(effects.Context.TargetPool, setup.Context.TargetPool),
                "actual effect-context nested getters"
            );
            Effect skip = new() { Result = RenderResult.Skip },
                execute = new();
            effects.Add(skip);
            effects.Add(execute);
            Boundary.Reset();
            effects.Render();
            object expectedSource = after ? (object)(RenderTexture)setup.Upscaler.HighResTarget : BuiltinRenderTextureType.CurrentActive;
            object expectedTarget = after ? (object)(RenderTexture)setup.Upscaler.HighResTarget : BuiltinRenderTextureType.CameraTarget;
            Check(
                Equals(buffer.Blits[0].Source, expectedSource) && ReferenceEquals(buffer.Blits[0].Destination, first),
                "actual context source selection"
            );
            Check(
                ReferenceEquals(skip.Inputs[0].Source, first) && ReferenceEquals(execute.Inputs[0].Source, first),
                "Skip retains source into next effect"
            );
            Check(
                ReferenceEquals(buffer.Blits.Last().Source, second) && Equals(buffer.Blits.Last().Destination, expectedTarget),
                "actual context output target and final swap"
            );
            Check(
                Boundary.Calls.Count(s => s.StartsWith("begin:")) == 2 && Boundary.Calls.Count(s => s.StartsWith("end:")) == 2,
                "actual profiler-cache/sample connection"
            );
            setup.Upscaler.HighResTarget.ReCreate(new(320, 240));
            setup.Upscaler.LowResTarget.ReCreate(new(100, 75));
            Boundary.Reset();
            effects.NotifySizeChanged();
            Check(
                first.Destroyed && second.Destroyed && !first.Allocated && !second.Allocated,
                "actual Utils release/destroy both old textures"
            );
            Check(
                skip.Sizes.Single().x == (after ? 320 : 100) && execute.Sizes.Single().y == (after ? 240 : 75),
                "actual descriptor change reaches all effects"
            );
            Check(
                Field<RenderTexture>(effects, "_tex1").Allocated && Field<RenderTexture>(effects, "_tex2").Allocated,
                "actual replacement resources created"
            );
            Boundary.Reset();
            effects.Dispose();
            Check(skip.Disposed == 1 && execute.Disposed == 1 && buffer.Disposed, "actual disposal callbacks and buffer");
            Check(!setup.Camera.Buffers.Any(p => ReferenceEquals(p.Buffer, buffer)), "actual order removes camera buffer");
            Check(
                Field<RenderTexture>(effects, "_tex1") == null && Field<RenderTexture>(effects, "_tex2") == null,
                "actual lifetime helper clears ref fields"
            );
            setup.Context.Dispose();
        }
    }

    private static void ConnectedFailures()
    {
        Setup setup = new();
        ImageEffects effects = new(setup.Context, setup.After);
        CommandBuffer buffer = Field<CommandBuffer>(effects, "_commandBuffer");
        Effect throwing = new() { Callback = () => throw new Failure() };
        effects.Add(throwing);
        Boundary.Reset();
        Throws<Failure>(effects.Render, "actual-context effect failure");
        Check(
            Boundary.Calls.Any(c => c.StartsWith("begin:")) && !Boundary.Calls.Any(c => c.StartsWith("end:")),
            "sample remains open on callback failure"
        );
        Check(
            buffer.Blits.Count == 1 && setup.Camera.Buffers.Any(p => ReferenceEquals(p.Buffer, buffer)),
            "render failure retains initial copy and attachment"
        );
        throwing.Callback = null;
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("camera.remove:"))
                throw new Failure();
        };
        Throws<Failure>(effects.Dispose, "actual order removal failure");
        Check(
            throwing.Disposed == 1 && Field<List<IImageEffect>>(effects, "_imageEffects").Count == 0,
            "effect cleanup completes before failed native boundary"
        );
        Check(Field<RenderTexture>(effects, "_tex1") == null && !buffer.Disposed, "resources cleared but buffer disposal skipped");
        Check(setup.Camera.Buffers.Any(p => ReferenceEquals(p.Buffer, buffer)), "engine removal callback failure leaves attachment");
        Boundary.Reset();
        effects.Dispose();
        Check(buffer.Disposed, "retry disposes buffer after prior container removal");
        Setup rebuilding = new();
        ImageEffects selected = new(rebuilding.Context, rebuilding.Before);
        RenderTexture old = Field<RenderTexture>(selected, "_tex1");
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "texture.create")
                throw new Failure();
        };
        Throws<Failure>(selected.CreateTextures, "actual Create boundary failure");
        Check(
            old.Destroyed && Field<RenderTexture>(selected, "_tex1") != null && Field<RenderTexture>(selected, "_tex2") != null,
            "actual old destruction and both publications before failed Create"
        );
        Check(
            !Field<RenderTexture>(selected, "_tex1").Allocated && !Field<RenderTexture>(selected, "_tex2").Allocated,
            "failed Create leaves uncreated replacements"
        );
        Boundary.Reset();
        int before = RenderTexture.Created.Count;
        Throws<KeyNotFoundException>(
            () => _ = new ImageEffects(rebuilding.Context, new InjectionPoint()),
            "unregistered point constructor failure"
        );
        Check(RenderTexture.Created.Count == before, "descriptor order lookup fails before new target publication");
        Boundary.Reset();
    }

    private static void Main()
    {
        ConnectedTargets();
        ConnectedFailures();
        Console.WriteLine("RENDERSTACK_IMAGE_EFFECTS_INTEGRATION_OK checks=" + checks);
    }
}
