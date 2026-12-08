// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RadialBlurStructure;

[Token(Token = "0x200005C")]
public class RadialBlur : IImageEffect
{
    [Token(Token = "0x40002C7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int AmountId;

    [Token(Token = "0x40002C8")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CenterId;

    [Token(Token = "0x40002C9")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SamplesId;

    [Token(Token = "0x40002CA")]
    [FieldOffset(Offset = "0x10")]
    private readonly RadialBlurProfile _profile;

    [Token(Token = "0x40002CB")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40002CC")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40002CD")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Amount__BackingField;

    [Token(Token = "0x40002CE")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float MaxAmount__BackingField;

    [Token(Token = "0x170000F7")]
    public bool IsEnabled
    {
        [Token(Token = "0x600023B")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600023B nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600023C")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600023C nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170000F8")]
    public float Amount
    {
        [Token(Token = "0x600023D")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600023D nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Amount__BackingField;
        }
        [Token(Token = "0x600023E")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600023E nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Amount__BackingField = value;
        }
    }

    [Token(Token = "0x170000F9")]
    public float MaxAmount
    {
        [Token(Token = "0x600023F")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600023F nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MaxAmount__BackingField;
        }
        [Token(Token = "0x6000240")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000240 nativeRVA=0x8BCB60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.MaxAmount__BackingField = value;
        }
    }

    [Token(Token = "0x6000241")]
    [Address(RVA = "0x4A114F0", Offset = "0x4A0FEF0", VA = "0x184A114F0")]
    public RadialBlur(RadialBlurProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000241 token=0x6000241 RVA=0x4A114F0");
    }

    [Token(Token = "0x6000242")]
    [Address(RVA = "0x4A11660", Offset = "0x4A10060", VA = "0x184A11660", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000242 token=0x6000242 RVA=0x4A11660");
    }

    [Token(Token = "0x6000243")]
    [Address(RVA = "0x4A116C0", Offset = "0x4A100C0", VA = "0x184A116C0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000243 token=0x6000243 RVA=0x4A116C0");
    }

    [Token(Token = "0x6000244")]
    [Address(RVA = "0x4A118D0", Offset = "0x4A102D0", VA = "0x184A118D0")]
    static RadialBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000244 token=0x6000244 RVA=0x4A118D0");
    }
}
