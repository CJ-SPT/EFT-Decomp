// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;

[Token(Token = "0x2000076")]
public class GrenadeFlashScreenEffect : IImageEffect
{
    [Token(Token = "0x4000380")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int CoefId;

    [Token(Token = "0x4000381")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BlindnessCoefId;

    [Token(Token = "0x4000382")]
    [FieldOffset(Offset = "0x10")]
    private readonly GrenadeFlashScreenEffectProfile _profile;

    [Token(Token = "0x4000383")]
    [FieldOffset(Offset = "0x18")]
    private float _explosionTime;

    [Token(Token = "0x4000384")]
    [FieldOffset(Offset = "0x1C")]
    private float _flashStrength;

    [Token(Token = "0x4000385")]
    [FieldOffset(Offset = "0x20")]
    private bool _isEnabled;

    [Token(Token = "0x4000386")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float EffectStrength__BackingField;

    [Token(Token = "0x1700014C")]
    public bool IsEnabled
    {
        [Token(Token = "0x600030B")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600030B nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
        [Token(Token = "0x600030C")]
        [Address(RVA = "0x4A1AA80", Offset = "0x4A19480", VA = "0x184A1AA80", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030C token=0x600030C RVA=0x4A1AA80"); }
    }

    [Token(Token = "0x1700014D")]
    public float EffectStrength
    {
        [Token(Token = "0x600030D")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600030D nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.EffectStrength__BackingField;
        }
        [Token(Token = "0x600030E")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600030E nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.EffectStrength__BackingField = value;
        }
    }

    [Token(Token = "0x600030F")]
    [Address(RVA = "0x4A1AB30", Offset = "0x4A19530", VA = "0x184A1AB30")]
    public GrenadeFlashScreenEffect(GrenadeFlashScreenEffectProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030F token=0x600030F RVA=0x4A1AB30");
    }

    [Token(Token = "0x6000310")]
    [Address(RVA = "0x4A1ABA0", Offset = "0x4A195A0", VA = "0x184A1ABA0")]
    public void Explode(float flashStrength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000310 token=0x6000310 RVA=0x4A1ABA0");
    }

    [Token(Token = "0x6000311")]
    [Address(RVA = "0x4A1AC10", Offset = "0x4A19610", VA = "0x184A1AC10", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000311 token=0x6000311 RVA=0x4A1AC10");
    }

    [Token(Token = "0x6000312")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000312 token=0x6000312 RVA=0x6C2000");
    }

    [Token(Token = "0x6000313")]
    [Address(RVA = "0x4A1AEC0", Offset = "0x4A198C0", VA = "0x184A1AEC0")]
    static GrenadeFlashScreenEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000313 token=0x6000313 RVA=0x4A1AEC0");
    }
}
