using System;
using System.Collections;
using System.Linq;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static partial class Program
{
    private static void DownUpChecks()
    {
        foreach (bool temporal in new[] { false, true })
        foreach (bool hdr in new[] { false, true })
        {
            var e = Effect();
            Call(e, "CreateMaterials");
            e.m_TemporalStableDownsampling = temporal;
            var source = Handle(700, 128, 64);
            var outputs = Handles(null, null, null);
            var curve = new DeluxeFilmicCurve();
            Reset();
            Call(e, "CachedDownsample", source, outputs, curve, hdr);
            var allocations = Calls("command.allocate");
            Check(
                allocations.Select(x => (int)x[2]).SequenceEqual(new[] { 64, 32, 16 })
                    && allocations.Select(x => (int)x[3]).SequenceEqual(new[] { 32, 16, 8 }),
                "downsample dimensions from original source"
            );
            Check(
                Calls("command.blit.identifiers.pass")
                    .Select(x => (int)x[4])
                    .SequenceEqual(temporal ? new[] { 12, 11, 11 } : new[] { 5, 0, 0 }),
                "curve then ordinary downsample passes"
            );
            var offsets = Calls("command.vector");
            Check(
                ((Vector4)offsets[0][2]).x == 1f / 128 && ((Vector4)offsets[1][2]).x == 1f / 64 && ((Vector4)offsets[2][2]).x == 1f / 32,
                "previous generated size feeds offsets"
            );
            Check(
                Calls("material.float").Length == 4
                    && Calls("material.vector").Length == 2
                    && (float)Calls("material.float").Single(x => (int)x[1] == IntegrationBoundary.Id("_MaxValue"))[2] == (hdr ? 2 : 1),
                "first curve globals and HDR boundary"
            );
            Check(
                curve.m_k != 0 && curve.m_ToeCoef.x == 0 && curve.m_ShoulderCoef.x == 0,
                "downsample StoreK does not compute coefficients"
            );
            var first = (RenderTargetIdentifier)Calls("command.blit.identifiers.pass")[0][1];
            Check(first.Id == 700 && outputs.Cast<object>().All(x => x is not null), "source then destination publication");
        }
        var effect = Effect();
        Call(effect, "CreateMaterials");
        effect.m_DirectDownSample = true;
        Set(effect, "_mBufferUsage", new[] { false, true, false });
        var target = Handles(Handle(1), Handle(2), Handle(3));
        Reset();
        Call(effect, "CachedDownsample", Handle(700, 128, 64), target, new DeluxeFilmicCurve(), true);
        Check(
            target.GetValue(0) is null && target.GetValue(1) is not null && target.GetValue(2) is null,
            "direct skipped destinations cleared"
        );
        Check(
            Calls("command.allocate").Length == 1
                && (int)Calls("command.allocate")[0][2] == 32
                && (int)Calls("command.blit.identifiers.pass").Single()[4] == 12,
            "first selected level owns curve pass"
        );
        Set(effect, "_mBufferUsage", new[] { false, false, false });
        Reset();
        Call(effect, "CachedDownsample", null, target, null, true);
        Check(
            Calls("command.allocate").Length == 0 && target.Cast<object>().All(x => x is null),
            "all direct skips tolerate unused null source"
        );
        effect.m_DirectDownSample = false;
        effect.m_TemporalStableDownsampling = false;
        var many = Array.CreateInstance(HandleType, 130);
        Reset();
        Call(effect, "CachedDownsample", Handle(700, 128, 64), many, null, true);
        Check(
            Calls("command.allocate").Length == 130 && Calls("command.allocate").Skip(30).All(x => (int)x[2] == 1 && (int)x[3] == 1),
            "Pow range/overflow CVTT sentinel retains clamp path"
        );
        effect = Effect();
        effect.m_DownscaleCount = 3;
        effect.m_AnamorphicDownscaleCount = 0;
        Call(effect, "CreateMaterials");
        Set(effect, "_mDownSamples", Handles(Handle(101), Handle(102), Handle(103)));
        var sources = Handles(Handle(201, 128, 64), Handle(202, 64, 32), Handle(203, 32, 16));
        var supplied = Handles(null, null, null);
        Reset();
        Call(effect, "CachedUpsample", sources, supplied, 128, 64, BlurSampleCount.Nine);
        var draws = Calls("command.blit.identifiers.pass");
        Check(
            draws.Length == 6
                && draws.Where((_, i) => i % 2 == 0).Select(x => ((RenderTargetIdentifier)x[1]).Id).SequenceEqual(new[] { 103, 102, 101 }),
            "upsample draws field downsample inputs"
        );
        Check(
            !draws.Any(x => ((RenderTargetIdentifier)x[1]).Id is >= 201 and <= 203) && supplied.Cast<object>().All(x => x is null),
            "source argument supplies dimensions and destination argument only count"
        );
        Check(
            ReferenceEquals(Field<object>(effect, "_mLastBloomUpsample"), Field<Array>(effect, "_mUpSamples").GetValue(0)),
            "last output publication"
        );
        effect.m_BloomUsages = new bool[8];
        Reset();
        Call(effect, "CachedUpsample", null, supplied, 128, 64, BlurSampleCount.Nine);
        Check(
            Calls("command.allocate").Length == 3
                && Calls("command.blit.texture").Length == 1
                && Calls("command.blit.identifiers.pass").Length == 2,
            "unused non-direct levels black then propagate"
        );
        effect.m_DirectUpsample = true;
        Reset();
        Call(effect, "CachedUpsample", null, supplied, 128, 64, BlurSampleCount.Nine);
        Check(
            Calls("command.allocate").Length == 0 && Field<object>(effect, "_mLastBloomUpsample") is null,
            "unused direct levels fully skip"
        );
        var retained = Handle(888);
        Set(effect, "_mLastBloomUpsample", retained);
        Set(effect, "_mUpSamples", Handles(Handle(1)));
        Reset();
        Throws<NullReferenceException>(
            () => Call(effect, "CachedUpsample", null, null, 1, 1, BlurSampleCount.Nine),
            "null destination count"
        );
        Check(
            Field<Array>(effect, "_mUpSamples").GetValue(0) is null
                && ReferenceEquals(retained, Field<object>(effect, "_mLastBloomUpsample")),
            "clear field before count failure; final output retained"
        );
        effect = Effect();
        effect.m_DownscaleCount = 1;
        effect.m_AnamorphicDownscaleCount = 0;
        Call(effect, "CreateMaterials");
        effect.m_BloomUsages[0] = false;
        var captured = Field<Array>(effect, "_mUpSamples");
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "command.allocate")
                Set(effect, "_mUpSamples", Handles());
        };
        Throws<IndexOutOfRangeException>(
            () => Call(effect, "CachedUpsample", null, Handles((object)null), 80, 40, BlurSampleCount.Nine),
            "upsample field replacement callback"
        );
        Check(
            captured.GetValue(0) is not null && Field<Array>(effect, "_mUpSamples").Length == 0,
            "allocation assigns previously captured target array"
        );
        Reset();
    }

    private static void StripeChecks()
    {
        foreach (FlareStripeType type in new[] { FlareStripeType.Anamorphic, FlareStripeType.Star, (FlareStripeType)99 })
        foreach (int passes in new[] { -1, 0, 1, 2, 3, 4 })
        foreach (
            AnamorphicDirection direction in new[] { AnamorphicDirection.Horizontal, AnamorphicDirection.Vertical, (AnamorphicDirection)7 }
        )
        {
            var e = Effect();
            e.m_DownscaleCount = 1;
            e.m_AnamorphicDownscaleCount = 1;
            e.m_AnamorphicSmallVerticalBlur = false;
            e.m_AnamorphicBlurPass = passes;
            var s = e.VolumeValue.Baseline;
            s.Direction = direction;
            s.AnamorphicIntensity = 2;
            e.VolumeValue.Baseline = s;
            Call(e, "CreateMaterials");
            Reset();
            var result = Call(e, "RenderStripe", Handles(Handle(700)), BlurSampleCount.Nine, 80, 40, type);
            bool two = type != FlareStripeType.Anamorphic;
            int expectedAlloc = passes == 1 ? (two ? 2 : 1) : 2 + (two ? Math.Max(0, passes) : 0);
            int expectedDraw = passes <= 0 ? 0 : (two ? 2 : 1) * passes + (passes > 1 && passes % 2 == 1 ? 1 : 0);
            Check(Calls("command.allocate").Length == expectedAlloc, "stripe allocation branch " + type + " " + passes);
            Check(
                Calls("command.blit.identifiers.pass").Length + Calls("command.blit.identifiers").Length == expectedDraw,
                "stripe pass parity " + type + " " + passes
            );
            Check(
                ReferenceEquals(result, Field<Array>(e, "_mAnamorphicUpscales").GetValue(0)),
                "stripe result retained even without draws"
            );
            if (passes > 0)
            {
                var offset = (Vector4)Calls("command.vector").First(x => (int)x[1] == IntegrationBoundary.Id("_OffsetInfos"))[2];
                Check(
                    offset.x == (direction == AnamorphicDirection.Vertical ? 0 : 3f / 80)
                        && offset.y == (direction == AnamorphicDirection.Vertical ? 3f / 40 : 0),
                    "stripe axis and first stretch"
                );
                Check(Calls("command.float").All(x => (float)x[2] == 2), "stripe intensity snapshot");
            }
        }
        var effect = Effect();
        effect.m_DownscaleCount = 1;
        effect.m_AnamorphicDownscaleCount = 1;
        Call(effect, "CreateMaterials");
        effect.m_DirectUpsample = true;
        effect.m_AnamorphicBloomUsages = null;
        Reset();
        Check(
            Call(effect, "RenderStripe", Handles((object)null), BlurSampleCount.Nine, 80, 40, FlareStripeType.Anamorphic) is null
                && Calls("command.allocate").Length == 0,
            "source-null direct skip precedes usage dereference"
        );
        effect = Effect();
        effect.m_DownscaleCount = 3;
        effect.m_AnamorphicDownscaleCount = 3;
        effect.m_AnamorphicBlurPass = 1;
        effect.m_AnamorphicSmallVerticalBlur = false;
        Call(effect, "CreateMaterials");
        effect.m_DirectUpsample = true;
        effect.m_AnamorphicBloomUsages = new[] { false, false, true };
        Reset();
        var output = Call(
            effect,
            "RenderStripe",
            Handles(Handle(1), Handle(2), Handle(3)),
            BlurSampleCount.Nine,
            80,
            40,
            FlareStripeType.Anamorphic
        );
        Check(
            Calls("command.allocate").Length == 1 && ReferenceEquals(output, Field<Array>(effect, "_mAnamorphicUpscales").GetValue(2)),
            "stripe scans first non-null across skipped lower slots"
        );
        effect = Effect();
        effect.m_DownscaleCount = 2;
        effect.m_AnamorphicDownscaleCount = 2;
        effect.m_AnamorphicBlurPass = 1;
        effect.m_AnamorphicSmallVerticalBlur = false;
        var current = effect.VolumeValue.Baseline;
        current.AnamorphicIntensity = 2;
        effect.VolumeValue.Baseline = current;
        Call(effect, "CreateMaterials");
        var old = effect.m_AnamorphicBloomIntensities;
        Reset();
        bool changed = false;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "command.float" && !changed)
            {
                changed = true;
                var s = effect.VolumeValue.Baseline;
                s.AnamorphicIntensity = 99;
                effect.VolumeValue.Baseline = s;
                effect.m_AnamorphicBloomIntensities = Enumerable.Repeat(99f, 8).ToArray();
                old[0] = 3;
            }
        };
        Call(effect, "RenderStripe", Handles(Handle(1), Handle(2)), BlurSampleCount.Nine, 80, 40, FlareStripeType.Anamorphic);
        Check(
            Calls("command.float").Select(x => (float)x[2]).SequenceEqual(new[] { 2f, 6f }),
            "stripe captures settings/array reference but observes original array element changes"
        );
        Reset();
        effect = Effect();
        effect.m_DownscaleCount = 1;
        effect.m_AnamorphicDownscaleCount = 1;
        effect.m_AnamorphicBloomUsages = new bool[8];
        effect.m_BloomUsages = new bool[8];
        Call(effect, "CreateMaterials");
        CommandBuffer first = Field<CommandBuffer>(effect, "_commandBuffer");
        CommandBuffer second = new();
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "texture.black")
                Set(effect, "_commandBuffer", second);
        };
        Call(effect, "RenderStripe", Handles(Handle(1)), BlurSampleCount.Nine, 80, 40, FlareStripeType.Anamorphic);
        Check(ReferenceEquals(Calls("command.blit.texture").Single()[0], second), "stripe reads command after black texture callback");
        Set(effect, "_commandBuffer", first);
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "texture.black")
                Set(effect, "_commandBuffer", second);
        };
        Call(effect, "CachedUpsample", null, Handles((object)null), 80, 40, BlurSampleCount.Nine);
        Check(ReferenceEquals(Calls("command.blit.texture").Single()[0], first), "upsample captures command before black texture callback");
        Reset();
    }

    private static void DisposeChecks()
    {
        var effect = Effect();
        Call(effect, "CreateMaterials");
        var value = effect.VolumeValue;
        int events = 0;
        value.BaselineChanged += () => events++;
        value.CurrentChanged += () => events++;
        var sampling = Field<Material>(effect, "_mSamplingMaterial");
        var combine = Field<Material>(effect, "_mCombineMaterial");
        var bright = Field<Material>(effect, "_mBrightpassMaterial");
        sampling.Label = "sampling";
        combine.Label = "combine";
        bright.Label = "bright";
        Reset();
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:"))
            {
                var s = value.Baseline;
                s.Intensity = 4;
                value.Baseline = s;
                throw new Failure();
            }
        };
        Throws<Failure>(() => effect.Dispose(), "first destruction failure");
        Check(
            events == 0
                && ReferenceEquals(sampling, Field<Material>(effect, "_mSamplingMaterial"))
                && !sampling.Destroyed
                && !combine.Destroyed
                && !bright.Destroyed,
            "events disposed before material failure; references retained"
        );
        Reset();
        effect.Dispose();
        Check(
            Boundary
                .Calls.Where(x => x.StartsWith("destroy:"))
                .SequenceEqual(new[] { "destroy:sampling:0", "destroy:combine:0", "destroy:bright:0" }),
            "destroy and clear in sampling/combine/bright order"
        );
        Check(
            Field<Material>(effect, "_mSamplingMaterial") is null
                && Field<Material>(effect, "_mCombineMaterial") is null
                && Field<Material>(effect, "_mBrightpassMaterial") is null
                && Calls("command.release").Length == 0,
            "dispose clears materials without target release"
        );
        effect = Effect();
        Call(effect, "CreateMaterials");
        var replacement = new Material(new Shader()) { Label = "replacement" };
        combine = Field<Material>(effect, "_mCombineMaterial");
        Reset();
        bool replaced = false;
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:") && !replaced)
            {
                replaced = true;
                Set(effect, "_mCombineMaterial", replacement);
            }
        };
        Call(effect, "CleanResources");
        Check(replacement.Destroyed && !combine.Destroyed, "cleanup rereads later material after callback");
        Reset();
    }
}
