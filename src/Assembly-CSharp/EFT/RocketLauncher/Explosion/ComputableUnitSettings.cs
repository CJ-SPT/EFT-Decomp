// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x200415B")]
public class ComputableUnitSettings : IComputableUnitSettings
{
    [Token(Token = "0x4015425")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Size__BackingField;

    [Token(Token = "0x4015426")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private ComputableUnitType Type__BackingField;

    [Token(Token = "0x4015427")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Vector2 UnitDamage__BackingField;

    [Token(Token = "0x17003E0C")]
    public float Size
    {
        [Token(Token = "0x6018E8B")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018E8B nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Size__BackingField;
        }
        [Token(Token = "0x6018E8C")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018E8C nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Size__BackingField = value;
        }
    }

    [Token(Token = "0x17003E0D")]
    public ComputableUnitType Type
    {
        [Token(Token = "0x6018E8D")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018E8D nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x6018E8E")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018E8E nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x17003E0E")]
    public Vector2 UnitDamage
    {
        [Token(Token = "0x6018E8F")]
        [Address(RVA = "0x10EF090", Offset = "0x10EDA90", VA = "0x1810EF090", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E8F token=0x6018E8F RVA=0x10EF090"); }
        [Token(Token = "0x6018E90")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E90 token=0x6018E90 RVA=0xE105A0"); }
    }

    [Token(Token = "0x6018E91")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ComputableUnitSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E91 token=0x6018E91 RVA=0x6C2000");
    }
}
