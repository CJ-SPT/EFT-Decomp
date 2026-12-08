// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TearsEffectStructure;

[Token(Token = "0x2000050")]
public class TearsEffect : IImageEffect
{
    [Token(Token = "0x4000222")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int StrengthId;

    [Token(Token = "0x4000223")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DistortionTexId;

    [Token(Token = "0x4000224")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DistortionSpeedId;

    [Token(Token = "0x4000225")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int DistortionPowerId;

    [Token(Token = "0x4000226")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int CenterOfViewId;

    [Token(Token = "0x4000227")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int EnableVignetteId;

    [Token(Token = "0x4000228")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int VignetteNoiseTexId;

    [Token(Token = "0x4000229")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int VignetteNoiseTexTillingOffsetId;

    [Token(Token = "0x400022A")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int VignetteColorFromId;

    [Token(Token = "0x400022B")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int VignetteColorToId;

    [Token(Token = "0x400022C")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int VignetteFalloffId;

    [Token(Token = "0x400022D")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int VignetteRadiusId;

    [Token(Token = "0x400022E")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int VignetteBlinkingId;

    [Token(Token = "0x400022F")]
    [FieldOffset(Offset = "0x10")]
    private readonly TearsEffectProfile _profile;

    [Token(Token = "0x4000230")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000231")]
    [FieldOffset(Offset = "0x20")]
    private float _strength;

    [Token(Token = "0x4000232")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x170000A9")]
    public bool IsEnabled
    {
        [Token(Token = "0x60001B0")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060001B0 nativeRVA=0x6C3560.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60001B1")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060001B1 nativeRVA=0x6C3570.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170000AA")]
    public float Strength
    {
        [Token(Token = "0x60001B2")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x060001B2 nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
        [Token(Token = "0x60001B3")]
        [Address(RVA = "0x205BE50", Offset = "0x205A850", VA = "0x18205BE50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B3 token=0x60001B3 RVA=0x205BE50"); }
    }

    [Token(Token = "0x170000AB")]
    public float StrengthChangeSpeed
    {
        [Token(Token = "0x60001B4")]
        [Address(RVA = "0x4A0C4A0", Offset = "0x4A0AEA0", VA = "0x184A0C4A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B4 token=0x60001B4 RVA=0x4A0C4A0"); }
    }

    [Token(Token = "0x60001B5")]
    [Address(RVA = "0x4A0C4C0", Offset = "0x4A0AEC0", VA = "0x184A0C4C0")]
    public TearsEffect(TearsEffectProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B5 token=0x60001B5 RVA=0x4A0C4C0");
    }

    [Token(Token = "0x60001B6")]
    [Address(RVA = "0x4A0C600", Offset = "0x4A0B000", VA = "0x184A0C600", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B6 token=0x60001B6 RVA=0x4A0C600");
    }

    [Token(Token = "0x60001B7")]
    [Address(RVA = "0x4A0C660", Offset = "0x4A0B060", VA = "0x184A0C660", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B7 token=0x60001B7 RVA=0x4A0C660");
    }

    [Token(Token = "0x60001B8")]
    [Address(RVA = "0x4A0CC70", Offset = "0x4A0B670", VA = "0x184A0CC70")]
    static TearsEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001B8 token=0x60001B8 RVA=0x4A0CC70");
    }
}
