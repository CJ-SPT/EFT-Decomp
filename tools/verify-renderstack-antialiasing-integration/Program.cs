using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.FXAA;
using RenderStackStructure.SuperSampling;
using RenderStackStructure.TAA;
using RenderStackStructure.Utils;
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

    private static void Throws<T>(Action work, string label)
        where T : Exception
    {
        try
        {
            work();
        }
        catch (T)
        {
            checks++;
            return;
        }
        throw new Exception("Missing " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Field(object target, string name) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    private static T Get<T>(object target, string name) => (T)Field(target, name).GetValue(target);

    private static void Set(object target, string name, object value) => Field(target, name).SetValue(target, value);

    private static Mesh Mesh =>
        (Mesh)typeof(RenderStackUtils).GetField("s_FullscreenTriangle", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);

    private static void ClearMesh() =>
        typeof(RenderStackUtils).GetField("s_FullscreenTriangle", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);

    private static int Id(string name) => IntegrationBoundary.Ids[name];

    private static void Reset()
    {
        Boundary.Reset();
        IntegrationBoundary.Calls.Clear();
        RenderUtilsBoundary.Calls.Clear();
    }

    private static object[][] Engine(string name) =>
        RenderUtilsBoundary.Calls.Where(c => c.Operation == name).Select(c => c.Arguments).ToArray();

    private static object[][] External(string name) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == name).Select(c => c.Arguments).ToArray();

    private static int At(string name) => Boundary.Calls.IndexOf(name);

    private static bool Before(string a, string b) => At(a) >= 0 && At(b) > At(a);

    private static FeatureContext Context() =>
        new()
        {
            Camera = new Camera
            {
                PixelWidth = 128,
                PixelHeight = 64,
                Aspect = 2f,
                Projection = Matrix4x4.identity,
                NonJittered = Matrix4x4.identity,
                Velocity = new Vector3(3f, 4f, 0f),
            },
        };

    private static TemporalAntialiasingSettings TaaSettings()
    {
        TemporalAntialiasingSettings settings = new();
        Set(settings, "_shader", new Shader());
        Set(settings, "_copyShader", new Shader());
        Set(settings, "_injectionPoint", new InjectionPoint());
        return settings;
    }

    private static FastApproximateAntialiasingSettings FxaaSettings()
    {
        FastApproximateAntialiasingSettings settings = new();
        Set(settings, "_shader", new Shader());
        Set(settings, "_injectionPoint", new InjectionPoint());
        Set(settings, "_blueNoise64", new[] { new Texture2D(64, 64), new Texture2D(32, 16) });
        Set(settings, "_fastMode", true);
        Set(settings, "_keepAlpha", true);
        return settings;
    }

    private static SuperSamplingSettings SamplingSettings(ESuperSamplingMode mode)
    {
        SuperSamplingSettings settings = new();
        Set(settings, "_bicubicSamplingShader", new Shader());
        Set(settings, "_injectionPoint", new InjectionPoint());
        Set(settings, "_superSamplingMode", mode);
        return settings;
    }

    private static void TaaCommandGraph()
    {
        ClearMesh();
        FeatureContext context = Context();
        TemporalAntialiasing taa = new(TaaSettings(), context);
        context.Camera.gameObject.Tag = "MainCamera";
        Reset();
        taa.PrepareRender(context);
        JitterMath jitter = Get<JitterMath>(taa, "_jitterMath");
        Vector4 shaderJitter = (Vector4)External("shader.vector").Single()[1];
        Check(
            shaderJitter.x == jitter.JitterPixelSpace.x / 64f && shaderJitter.y == jitter.JitterPixelSpace.y / 32f,
            "actual UV utility connects TAA pixel jitter to normalized shader offsets"
        );
        Check(
            context.Camera.Projection.m02 == shaderJitter.x && context.Camera.Projection.m12 == shaderJitter.y,
            "actual jitter projection reaches engine setter"
        );
        Check(Before("aa.engine:camera.projection.set", "aa.engine:camera.transparent"), "projection precedes transparent flag");
        Reset();
        taa.Render(context);
        RenderTexture[] history = Get<RenderTexture[]>(taa, "_historyTextures");
        object[][] draws = Engine("command.drawmesh");
        Check(External("texture.temporary.get").Length == 2 && draws.Length == 3, "first TAA frame copies two histories then solves");
        Check(
            Engine("mesh.ctor").Length == 1 && Engine("mesh.setvertices").Length == 1 && Engine("mesh.upload").Length == 1,
            "actual shared mesh factory populates once"
        );
        Check(draws.All(d => ReferenceEquals(d[1], Mesh)), "history copies and solver share actual cached mesh");
        Check(
            draws.Take(2).All(d => ReferenceEquals(d[3], Get<Material>(taa, "_copyMaterial")) && (int)d[5] == 0 && d[6] == null),
            "private history copy uses copy material/null block"
        );
        Check(
            ReferenceEquals(draws[2][3], Get<Material>(taa, "_material")) && (int)draws[2][5] == 0,
            "actual MRT helper preserves solver pass/material"
        );
        object[] mrt = Engine("command.targets").Single();
        RenderTargetIdentifier[] colors = (RenderTargetIdentifier[])mrt[1];
        RenderTargetIdentifier depth = (RenderTargetIdentifier)mrt[2];
        Check(
            colors.Length == 2 && colors[0].Id == depth.Id && ReferenceEquals(colors[1].Texture, history[0]),
            "solver MRT colors and temporary depth"
        );
        Check(
            Engine("command.viewprojection").Length == 0 && Engine("command.clear.target").Length == 0,
            "MRT path preserves matrices and no-clear request"
        );
        Check(
            Engine("command.globaltexture.element")
                .All(c => (int)c[1] == Id("_MainTex") && (RenderTextureSubElement)c[3] == RenderTextureSubElement.Default),
            "history and utility bind exact main texture subelement"
        );
        Check(ReferenceEquals(Engine("block.texture").Single()[2], history[1]), "history read differs from MRT history write");
        Check(
            (float)External("block.float").Single(c => (int)c[1] == Id("_MoveSpeed"))[2] == 5f,
            "velocity magnitude reaches actual caller block"
        );
        Check(!Get<bool>(taa, "_doResetHistory") && Get<int>(taa, "_historyPingPong") == 1, "successful release commits reset and ping");
        Check(
            Before("utils.engine:command.targets", "aa.engine:command.blit")
                && Before("aa.engine:command.blit", "aa.engine:command.temporary.release"),
            "MRT draw then destination blit then temporary release"
        );
        Mesh mesh = Mesh;
        Reset();
        taa.Render(context);
        Check(
            External("texture.temporary.get").Length == 0 && Engine("command.drawmesh").Length == 1,
            "stable history avoids extra copies"
        );
        Check(ReferenceEquals(mesh, Mesh) && Engine("mesh.ctor").Length == 0, "stable frame reuses cached actual mesh");
        colors = (RenderTargetIdentifier[])Engine("command.targets").Single()[1];
        Check(
            ReferenceEquals(colors[1].Texture, history[1]) && ReferenceEquals(Engine("block.texture").Single()[2], history[0]),
            "second frame swaps history roles"
        );
        Reset();
        taa.Dispose();
        Check(history.All(t => t == null) && context.Buffers.Count == 0, "actual disposal releases histories and removes registration");
        Check(
            Get<Material>(taa, "_material").Destroyed && Get<Material>(taa, "_copyMaterial").Destroyed,
            "actual SafeDestroy reaches both material boundaries"
        );
    }

    private static void TaaFailures()
    {
        ClearMesh();
        FeatureContext context = Context();
        TemporalAntialiasing taa = new(TaaSettings(), context);
        Reset();
        Boundary.Callback = c =>
        {
            if (c == "utils.engine:mesh.setuvs")
                throw new Failure();
        };
        Throws<Failure>(() => taa.Render(context), "actual mesh population failure");
        Mesh partial = Mesh;
        Check(
            partial != null && Engine("mesh.setvertices").Length == 1 && Engine("mesh.upload").Length == 0,
            "mesh cache publishes before population finishes"
        );
        Check(
            Get<RenderTexture[]>(taa, "_historyTextures")[1] != null && Get<RenderTexture[]>(taa, "_historyTextures")[0] == null,
            "history publishes before copy mesh failure"
        );
        Check(
            Get<bool>(taa, "_doResetHistory") && Get<int>(taa, "_historyPingPong") == 0,
            "failed initial history leaves reset and ping uncommitted"
        );
        Reset();
        taa.Render(context);
        Check(
            ReferenceEquals(partial, Mesh) && Engine("mesh.ctor").Length == 0 && Engine("command.drawmesh").Length == 3,
            "retry exposes same partially populated live mesh"
        );
        RenderTexture[] histories = Get<RenderTexture[]>(taa, "_historyTextures");
        RenderTexture old = histories[0];
        context.OutputSize = new Vector2Int(256, 128);
        context.Descriptor.width = 256;
        context.Descriptor.height = 128;
        Reset();
        Boundary.Callback = c =>
        {
            if (c == "utils.engine:command.drawmesh")
                throw new Failure();
        };
        Throws<Failure>(() => taa.Render(context), "resize copy draw failure");
        Check(!ReferenceEquals(histories[0], old) && histories[0].width == 256, "replacement history publishes before copy draw");
        Check(External("texture.temporary.release").Length == 0, "failed resize copy does not release old history");
        Check(
            Get<int>(taa, "_historyPingPong") == 1 && External("command.temporary.get").Length == 0,
            "resize failure aborts before solver and ping commit"
        );
        Reset();
        taa.Render(context);
        Check(
            External("texture.temporary.get").Length == 1 && External("texture.temporary.release").Length == 1,
            "retry retains first replacement and resizes second history"
        );
        Reset();
        taa.Dispose();
        context = Context();
        taa = new TemporalAntialiasing(TaaSettings(), context);
        Reset();
        Boundary.Callback = c =>
        {
            if (c == "utils.engine:command.targets")
                throw new Failure();
        };
        Throws<Failure>(() => taa.Render(context), "actual MRT target boundary failure");
        Check(
            Get<int>(taa, "_historyPingPong") == 1 && Get<bool>(taa, "_doResetHistory"),
            "solver failure occurs after history ping but before reset commit"
        );
        Check(
            External("command.temporary.get").Length == 1 && External("command.temporary.release").Length == 0,
            "MRT failure keeps original missing cleanup"
        );
        Reset();
        taa.Dispose();
    }

    private static void FxaaCommandGraph()
    {
        ClearMesh();
        FeatureContext context = Context();
        FastApproximateAntialiasingSettings settings = FxaaSettings();
        FastApproximateAntialiasing fxaa = new(settings, context);
        Reset();
        fxaa.Render(context);
        object[][] draws = Engine("command.drawmesh");
        Check(draws.Length == 2 && (int)draws[0][5] == 0 && (int)draws[1][5] == 1, "actual FXAA helper executes luma then final pass");
        Check(
            Engine("command.targets").Length == 0 && Engine("command.target.loadstore").Length == 2,
            "FXAA uses single RTI helper rather than MRT"
        );
        Check(
            Engine("command.target.loadstore")
                .All(c =>
                    (RenderBufferLoadAction)c[2] == RenderBufferLoadAction.DontCare
                    && (RenderBufferStoreAction)c[3] == RenderBufferStoreAction.Store
                ),
            "FXAA target load/store values"
        );
        RenderTargetIdentifier input = (RenderTargetIdentifier)Engine("command.globaltexture.element")[0][2];
        RenderTargetIdentifier temporary = (RenderTargetIdentifier)Engine("command.globaltexture.element")[1][2];
        Check(
            input.Id == context.Active.Id && temporary.Id == (int)External("command.temporary.get").Single()[1],
            "actual helper connects source through temporary texture"
        );
        Check(
            ((RenderTargetIdentifier)Engine("command.target.loadstore")[1][1]).Id == context.Target.Id,
            "final helper writes caller destination"
        );
        Texture2D noise = settings.BlueNoise64[1];
        Check(
            ReferenceEquals(Engine("block.texture").Single()[2], noise) && Get<int>(fxaa, "_noiseTextureIndex") == 1,
            "FXAA first noise index retained through actual helper"
        );
        Vector4 coords = (Vector4)External("block.vector").Single()[2];
        Random random = new(1234);
        Check(
            coords.x == 4f && coords.y == 4f && coords.z == (float)random.NextDouble() && coords.w == (float)random.NextDouble(),
            "seeded noise arguments and descriptor ratios"
        );
        Check(
            (float)External("block.float").Single(c => (int)c[1] == Id("_LumaInAlpha"))[2] == 0f,
            "keep alpha selects original luma value"
        );
        Check(
            Engine("command.keyword.enable").Length == 2 && External("command.temporary.release").Length == 1,
            "keywords precede successful caller release"
        );
        Mesh shared = Mesh;
        TemporalAntialiasing taa = new(TaaSettings(), context);
        Reset();
        taa.Render(context);
        Check(
            ReferenceEquals(shared, Mesh)
                && Engine("mesh.ctor").Length == 0
                && Engine("command.drawmesh").All(c => ReferenceEquals(c[1], shared)),
            "actual TAA and FXAA share one Utils mesh cache"
        );
        Reset();
        taa.Dispose();
        Reset();
        int calls = 0;
        Boundary.Callback = c =>
        {
            if (c == "utils.engine:command.drawmesh" && ++calls == 2)
                throw new Failure();
        };
        Throws<Failure>(() => fxaa.Render(context), "FXAA final helper draw failure");
        Check(
            External("command.temporary.release").Length == 0 && Get<int>(fxaa, "_noiseTextureIndex") == 0,
            "FXAA failure retains consumed noise and omits cleanup"
        );
        Reset();
        fxaa.Dispose();
        Check(context.Buffers.Count == 0 && Get<Material>(fxaa, "_material").Destroyed, "FXAA disposal uses actual SafeDestroy");
    }

    private static void SamplingCommandGraph()
    {
        FeatureContext context = Context();
        SuperSamplingSettings settings = SamplingSettings(ESuperSamplingMode.SuperX2);
        SuperSamplingUpscaler upscaler = new(settings, context);
        DynamicRenderTarget low = upscaler.LowResTarget,
            high = upscaler.HighResTarget;
        RenderTexture lowTexture = low,
            highTexture = high;
        Check(
            low.Size == new Vector2Int(181, 90) && high.Size == context.ScreenSize,
            "actual DynamicTarget allocation connects floor-based dimensions"
        );
        Check(
            context.Camera.Buffers.Count == 2 && context.Buffers.Count == 1,
            "super mode registers both camera stages and primary command"
        );
        Reset();
        upscaler.Render(context);
        object[][] draws = Engine("command.drawprocedural");
        Check(
            draws.Length == 3 && draws.All(c => (int)c[5] == 3 && (int)c[6] == 1 && c[7] == null),
            "upscale emits exact seven-argument procedural draws"
        );
        Check(
            Engine("command.target").All(c => ReferenceEquals(((RenderTargetIdentifier)c[1]).Texture, highTexture)),
            "all upscale stages write actual high target"
        );
        object[][] binds = Engine("command.globaltexture");
        Check(
            binds.Take(2).All(c => ((RenderTargetIdentifier)c[2]).Builtin)
                && ReferenceEquals(((RenderTargetIdentifier)binds[2][2]).Texture, lowTexture),
            "aux stages sample camera target and primary samples actual low target"
        );
        object[] capture = External("command.blit").Single();
        Check(
            ((RenderTargetIdentifier)capture[1]).Builtin && ReferenceEquals(((RenderTargetIdentifier)capture[2]).Texture, lowTexture),
            "actual Capture blits built-in camera into low target"
        );
        context.Camera.Target = lowTexture;
        Reset();
        upscaler.Render(context);
        Check(External("command.blit").Length == 0, "Capture identity check skips identical target");
        Set(settings, "_superSamplingMode", ESuperSamplingMode.DownX05);
        Reset();
        upscaler.Render(context);
        Check(low.Size == new Vector2Int(90, 45) && high.Size == new Vector2Int(128, 64), "downscale resizes actual low target only");
        Check(
            context.Camera.Buffers.Count == 0 && Engine("command.drawprocedural").Length == 1,
            "downscale removes aux stages and emits primary draw only"
        );
        Check(
            Before("texture.release", "width.set:90") && Before("height.set:45", "texture.create"),
            "actual target recreate preserves release/set/create order"
        );
        context.ScreenSize = new Vector2Int(200, 100);
        Reset();
        upscaler.NotifySizeChanged(new Vector2Int(256, 128));
        Check(
            low.Size == new Vector2Int(141, 70) && high.Size == new Vector2Int(256, 128),
            "notify connects low mode dimensions and high explicit dimensions"
        );
        Reset();
        UpscalerInput.Capture(null, context.Camera, lowTexture);
        Check(External("command.blit").Length == 0, "identical input tolerates null command");
        context.Camera.Target = null;
        Throws<NullReferenceException>(
            () => UpscalerInput.Capture(null, context.Camera, lowTexture),
            "different input dereferences command"
        );
        Reset();
        upscaler.Dispose();
        Check(
            Get<RenderTexture>(low, "_renderTexture") == null && Get<RenderTexture>(high, "_renderTexture") == null,
            "actual Release clears both target texture fields"
        );
        Check(
            lowTexture.Destroyed && highTexture.Destroyed && Get<Material>(upscaler, "_material").Destroyed,
            "actual target and material lifetime reaches SafeDestroy"
        );
        context = Context();
        upscaler = new SuperSamplingUpscaler(SamplingSettings(ESuperSamplingMode.SuperX4), context);
        low = upscaler.LowResTarget;
        high = upscaler.HighResTarget;
        Reset();
        int releases = 0;
        Boundary.Callback = c =>
        {
            if (c == "texture.release" && ++releases == 2)
                throw new Failure();
        };
        Throws<Failure>(upscaler.Dispose, "high target release failure");
        Check(
            Get<RenderTexture>(low, "_renderTexture") == null && Get<RenderTexture>(high, "_renderTexture") != null,
            "low release remains committed before high failure"
        );
        Check(
            context.Buffers.Count == 0 && context.Camera.Buffers.Count == 2 && External("command.dispose").Length == 0,
            "target failure follows unregister and precedes command/aux cleanup"
        );
        Check(!Get<Material>(upscaler, "_material").Destroyed, "target failure aborts material destruction");
        Reset();
        upscaler.Dispose();
        Check(context.Camera.Buffers.Count == 0, "retry finishes remaining actual cleanup");
    }

    private static void Main()
    {
        TaaCommandGraph();
        TaaFailures();
        FxaaCommandGraph();
        SamplingCommandGraph();
        Console.WriteLine("RENDERSTACK_ANTIALIASING_INTEGRATION_OK checks=" + checks);
    }
}
