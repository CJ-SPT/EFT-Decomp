// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.NoiseGlitchStructure;

[Token(Token = "0x2000063")]
public class NoiseGlitch : INoiseGlitch, IImageEffect
{
    [Token(Token = "0x4000300")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _clipThreshold;

    [Token(Token = "0x4000301")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _dropoutIntensity;

    [Token(Token = "0x4000302")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000303")]
    [FieldOffset(Offset = "0x18")]
    private readonly AnimationCurve _clipCurve;

    [Token(Token = "0x4000304")]
    [FieldOffset(Offset = "0x20")]
    private readonly AnimationCurve _dropoutCurve;

    [Token(Token = "0x4000305")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4000306")]
    [FieldOffset(Offset = "0x30")]
    private float _time;

    [Token(Token = "0x4000307")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000308")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnRenderTextureCreated;

    [Token(Token = "0x4000309")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool BlitToScreen__BackingField;

    [Token(Token = "0x17000110")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000277")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000277 nativeRVA=0xA1E640.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000278")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650", Slot = "8")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000278 nativeRVA=0xA1E650.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000111")]
    public RenderTexture RenderTexture
    {
        [Token(Token = "0x6000279")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000279 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderTexture;
        }
    }

    [Token(Token = "0x17000112")]
    public bool BlitToScreen
    {
        [Token(Token = "0x600027C")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600027C nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlitToScreen__BackingField;
        }
        [Token(Token = "0x600027D")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600027D nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlitToScreen__BackingField = value;
        }
    }

    [Token(Token = "0x14000002")]
    public event Action OnRenderTextureCreated
    {
        [Token(Token = "0x600027A")]
        [Address(RVA = "0x4A14670", Offset = "0x4A13070", VA = "0x184A14670", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027A token=0x600027A RVA=0x4A14670"); }
        [Token(Token = "0x600027B")]
        [Address(RVA = "0x4A14760", Offset = "0x4A13160", VA = "0x184A14760", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027B token=0x600027B RVA=0x4A14760"); }
    }

    [Token(Token = "0x600027E")]
    [Address(RVA = "0x4A14850", Offset = "0x4A13250", VA = "0x184A14850")]
    public NoiseGlitch(NoiseGlitchProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027E token=0x600027E RVA=0x4A14850");
    }

    [Token(Token = "0x600027F")]
    [Address(RVA = "0x4A149D0", Offset = "0x4A133D0", VA = "0x184A149D0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027F token=0x600027F RVA=0x4A149D0");
    }

    [Token(Token = "0x6000280")]
    [Address(RVA = "0x4A14A40", Offset = "0x4A13440", VA = "0x184A14A40", Slot = "9")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000280 token=0x6000280 RVA=0x4A14A40");
    }

    [Token(Token = "0x6000281")]
    [Address(RVA = "0x4A14DC0", Offset = "0x4A137C0", VA = "0x184A14DC0")]
    private void RecreateRT(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000281 token=0x6000281 RVA=0x4A14DC0");
    }

    [Token(Token = "0x6000282")]
    [Address(RVA = "0x4A15130", Offset = "0x4A13B30", VA = "0x184A15130")]
    static NoiseGlitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000282 token=0x6000282 RVA=0x4A15130");
    }
}
