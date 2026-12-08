// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DigitalGlitchStructure;

[Token(Token = "0x2000099")]
public class DigitalGlitch : IImageEffect
{
    [Token(Token = "0x400048C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x400048D")]
    [FieldOffset(Offset = "0x18")]
    private readonly DigitalGlitchProfile _profile;

    [Token(Token = "0x400048E")]
    [FieldOffset(Offset = "0x20")]
    private float _startTime;

    [Token(Token = "0x400048F")]
    [FieldOffset(Offset = "0x24")]
    private bool _isPlaying;

    [Token(Token = "0x4000490")]
    [FieldOffset(Offset = "0x25")]
    private bool _completionSent;

    [Token(Token = "0x4000491")]
    [FieldOffset(Offset = "0x28")]
    private int _appliedBlurQuality;

    [Token(Token = "0x4000492")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_Started;

    [Token(Token = "0x4000493")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_Completed;

    [Token(Token = "0x4000494")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_Stopped;

    [Token(Token = "0x4000495")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x170001BE")]
    public bool IsEnabled
    {
        [Token(Token = "0x600040F")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600040F nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000410")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000410 nativeRVA=0x751BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x14000004")]
    public event Action Started
    {
        [Token(Token = "0x6000409")]
        [Address(RVA = "0x4A274A0", Offset = "0x4A25EA0", VA = "0x184A274A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000409 token=0x6000409 RVA=0x4A274A0"); }
        [Token(Token = "0x600040A")]
        [Address(RVA = "0x4A27590", Offset = "0x4A25F90", VA = "0x184A27590")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040A token=0x600040A RVA=0x4A27590"); }
    }

    [Token(Token = "0x14000005")]
    public event Action Completed
    {
        [Token(Token = "0x600040B")]
        [Address(RVA = "0x4A27680", Offset = "0x4A26080", VA = "0x184A27680")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040B token=0x600040B RVA=0x4A27680"); }
        [Token(Token = "0x600040C")]
        [Address(RVA = "0x4A27770", Offset = "0x4A26170", VA = "0x184A27770")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040C token=0x600040C RVA=0x4A27770"); }
    }

    [Token(Token = "0x14000006")]
    public event Action Stopped
    {
        [Token(Token = "0x600040D")]
        [Address(RVA = "0x4A27860", Offset = "0x4A26260", VA = "0x184A27860")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040D token=0x600040D RVA=0x4A27860"); }
        [Token(Token = "0x600040E")]
        [Address(RVA = "0x4A27950", Offset = "0x4A26350", VA = "0x184A27950")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040E token=0x600040E RVA=0x4A27950"); }
    }

    [Token(Token = "0x6000411")]
    [Address(RVA = "0x4A27A40", Offset = "0x4A26440", VA = "0x184A27A40")]
    public DigitalGlitch(DigitalGlitchProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000411 token=0x6000411 RVA=0x4A27A40");
    }

    [Token(Token = "0x6000412")]
    [Address(RVA = "0x4A27B90", Offset = "0x4A26590", VA = "0x184A27B90", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000412 token=0x6000412 RVA=0x4A27B90");
    }

    [Token(Token = "0x6000413")]
    [Address(RVA = "0x4A27BF0", Offset = "0x4A265F0", VA = "0x184A27BF0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000413 token=0x6000413 RVA=0x4A27BF0");
    }

    [Token(Token = "0x6000414")]
    [Address(RVA = "0x4A28840", Offset = "0x4A27240", VA = "0x184A28840")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000414 token=0x6000414 RVA=0x4A28840");
    }

    [Token(Token = "0x6000415")]
    [Address(RVA = "0x4A288C0", Offset = "0x4A272C0", VA = "0x184A288C0")]
    public void Stop(bool invokeStoppedEvent = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000415 token=0x6000415 RVA=0x4A288C0");
    }

    [Token(Token = "0x6000416")]
    [Address(RVA = "0x4A288F0", Offset = "0x4A272F0", VA = "0x184A288F0")]
    private void StartPlayback(bool invokeStartedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000416 token=0x6000416 RVA=0x4A288F0");
    }

    [Token(Token = "0x6000417")]
    [Address(RVA = "0x4A28980", Offset = "0x4A27380", VA = "0x184A28980")]
    private void CompletePlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000417 token=0x6000417 RVA=0x4A28980");
    }

    [Token(Token = "0x6000418")]
    [Address(RVA = "0x4A289B0", Offset = "0x4A273B0", VA = "0x184A289B0")]
    private void ApplySettings(
        DigitalGlitchProfile profile,
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        float blurProgress,
        float pixelationProgress,
        float overlayProgress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000418 token=0x6000418 RVA=0x4A289B0");
    }

    [Token(Token = "0x6000419")]
    [Address(RVA = "0x4A28E00", Offset = "0x4A27800", VA = "0x184A28E00")]
    private void ApplyBlurQualityKeyword(int blurQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000419 token=0x6000419 RVA=0x4A28E00");
    }

    [Token(Token = "0x600041A")]
    [Address(RVA = "0x4A28E90", Offset = "0x4A27890", VA = "0x184A28E90")]
    private void GetActiveStages(out bool hasBlur, out bool hasPixelation, out bool hasOverlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041A token=0x600041A RVA=0x4A28E90");
    }

    [Token(Token = "0x600041B")]
    [Address(RVA = "0x4A29030", Offset = "0x4A27A30", VA = "0x184A29030")]
    private void EvaluateSequentialStageProgress(
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        bool hasOverlay,
        out float blurProgress,
        out float pixelationProgress,
        out float overlayProgress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041B token=0x600041B RVA=0x4A29030");
    }

    [Token(Token = "0x600041C")]
    [Address(RVA = "0x4A29220", Offset = "0x4A27C20", VA = "0x184A29220")]
    private float CalculateSequentialPlaybackDuration(bool hasBlur, bool hasPixelation, bool hasOverlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041C token=0x600041C RVA=0x4A29220");
    }

    [Token(Token = "0x600041D")]
    [Address(RVA = "0x4A29320", Offset = "0x4A27D20", VA = "0x184A29320")]
    private void ApplyOverlayAtlasSettings(DigitalGlitchProfile profile, float elapsed, bool hasBlur, bool hasPixelation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041D token=0x600041D RVA=0x4A29320");
    }

    [Token(Token = "0x600041E")]
    [Address(RVA = "0x4A29780", Offset = "0x4A28180", VA = "0x184A29780")]
    private float CalculateOverlayAbsoluteStartTime(bool hasBlur, bool hasPixelation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041E token=0x600041E RVA=0x4A29780");
    }
}
