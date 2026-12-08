// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BlendStructure;

[Token(Token = "0x20000CE")]
public class Blend : IImageEffect
{
    [Token(Token = "0x4000684")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OverlayTexId;

    [Token(Token = "0x4000685")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AmountId;

    [Token(Token = "0x4000686")]
    [FieldOffset(Offset = "0x10")]
    private readonly BlendProfile _profile;

    [Token(Token = "0x4000687")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000688")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000689")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Amount__BackingField;

    [Token(Token = "0x17000285")]
    public bool IsEnabled
    {
        [Token(Token = "0x60005B6")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060005B6 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60005B7")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060005B7 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000286")]
    public float Amount
    {
        [Token(Token = "0x60005B8")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060005B8 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Amount__BackingField;
        }
        [Token(Token = "0x60005B9")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060005B9 nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Amount__BackingField = value;
        }
    }

    [Token(Token = "0x60005BA")]
    [Address(RVA = "0x4AAEE00", Offset = "0x4AAD800", VA = "0x184AAEE00")]
    public Blend(BlendProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005BA token=0x60005BA RVA=0x4AAEE00");
    }

    [Token(Token = "0x60005BB")]
    [Address(RVA = "0x4AAEF60", Offset = "0x4AAD960", VA = "0x184AAEF60", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005BB token=0x60005BB RVA=0x4AAEF60");
    }

    [Token(Token = "0x60005BC")]
    [Address(RVA = "0x4AAEFC0", Offset = "0x4AAD9C0", VA = "0x184AAEFC0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005BC token=0x60005BC RVA=0x4AAEFC0");
    }

    [Token(Token = "0x60005BD")]
    [Address(RVA = "0x4AAF1B0", Offset = "0x4AADBB0", VA = "0x184AAF1B0")]
    static Blend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005BD token=0x60005BD RVA=0x4AAF1B0");
    }
}
