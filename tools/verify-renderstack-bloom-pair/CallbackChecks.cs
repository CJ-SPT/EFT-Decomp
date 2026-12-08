using System;
using System.Linq;
using RenderStackStructure.ImageEffects.BloomStructure;
using RenderStackStructure.ImageEffects.FastBloomStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static partial class Program
{
    private static void CallbackChecks()
    {
        var fast = new FastBloom(FastProfile()) { BlurIterations = 0 };
        var context = Context();
        var oldCommand = context.CommandBuffer;
        var newCommand = new CommandBuffer();
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.vector")
                Set(context, "CommandBuffer__BackingField", newCommand);
        };
        fast.Render(context);
        Check(ReferenceEquals(Calls("command.vector")[0][0], oldCommand), "fast first command receiver captured");
        Check(
            IntegrationBoundary
                .Calls.Where(x => x.Operation.StartsWith("command.") && x.Operation != "command.vector")
                .All(x => ReferenceEquals(x.Arguments[0], newCommand)),
            "fast later commands reload context"
        );

        context = Context();
        var newSource = new RenderTexture(200, 12, 0, RenderTextureFormat.ARGB32);
        Reset();
        bool changed = false;
        Boundary.Callback = op =>
        {
            if (!changed && op == "width.get")
            {
                changed = true;
                context.Prepare(newSource, context.Destination);
            }
        };
        fast.Render(context);
        Check(
            (int)Calls("command.allocate.short")[0][2] == 20 && (int)Calls("command.allocate.short")[0][3] == 3,
            "fast width then fresh source height"
        );
        Check(ReferenceEquals(Calls("command.blit.texture.pass")[0][1], newSource), "fast source reload after dimensions");

        Reset();
        var profile = ClassicProfile();
        Set(profile, "_bloomBlurIterations", 0);
        var classic = new Bloom(null, profile);
        Set(profile, "_hdr", (HDRBloomMode)0);
        context = Context();
        Reset();
        classic.Render(context);
        Check(
            Calls("command.allocate").All(a => (RenderTextureFormat)a[6] == RenderTextureFormat.ARGB32),
            "classic HDR validation occurs only at construction"
        );
        Check(
            (int)Calls("command.blit.identifiers.pass").Last()[4] == (int)profile.ScreenBlendMode,
            "runtime non-On HDR keeps configured blend"
        );

        context = Context();
        newSource = new RenderTexture(200, 100, 7, RenderTextureFormat.ARGBHalf);
        Reset();
        changed = false;
        Boundary.Callback = op =>
        {
            if (!changed && op == "property.id:_TargetPool1")
            {
                changed = true;
                context.Prepare(newSource, context.Destination);
            }
        };
        classic.Render(context);
        var descriptor = (RenderTextureDescriptor)Calls("command.allocate.descriptor")[0][2];
        Check(
            changed && descriptor.width == 200 && descriptor.height == 100 && descriptor.depthBufferBits == 7,
            "classic descriptor reads live source after ID callbacks"
        );
        Check(
            (int)Calls("command.allocate")[0][2] == 41 && (int)Calls("command.allocate")[0][3] == 20,
            "classic small dimensions remain earlier snapshot"
        );
        Check(ReferenceEquals(Calls("command.blit.texture")[0][1], newSource), "classic copy reads live source");

        Reset();
        int attempts = 0;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "material.ctor" && ++attempts == 2)
                throw new Failure();
        };
        Throws<Failure>(() => new Bloom(null, ClassicProfile()), "classic second material constructor failure");
        Check(attempts == 2 && Calls("material.ctor").Length == 1, "constructor failure stops third allocation");
        Check(!Boundary.Calls.Any(op => op.StartsWith("destroy:")), "constructor failure has no invented cleanup");
        Reset();
    }
}
