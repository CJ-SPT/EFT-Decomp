// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004159")]
public class BackBlastSettings : IBackBlastSettings
{
    [Token(Token = "0x4015422")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float BackBlastDistance__BackingField;

    [Token(Token = "0x4015423")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private Vector2 BackBlastDamage__BackingField;

    [Token(Token = "0x4015424")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float BackBlastConeAngle__BackingField;

    [Token(Token = "0x17003E06")]
    public float BackBlastDistance
    {
        [Token(Token = "0x6018E81")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018E81 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackBlastDistance__BackingField;
        }
        [Token(Token = "0x6018E82")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018E82 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BackBlastDistance__BackingField = value;
        }
    }

    [Token(Token = "0x17003E07")]
    public Vector2 BackBlastDamage
    {
        [Token(Token = "0x6018E83")]
        [Address(RVA = "0xE17110", Offset = "0xE15B10", VA = "0x180E17110", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E83 token=0x6018E83 RVA=0xE17110"); }
        [Token(Token = "0x6018E84")]
        [Address(RVA = "0xE17130", Offset = "0xE15B30", VA = "0x180E17130")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E84 token=0x6018E84 RVA=0xE17130"); }
    }

    [Token(Token = "0x17003E08")]
    public float BackBlastConeAngle
    {
        [Token(Token = "0x6018E85")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018E85 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackBlastConeAngle__BackingField;
        }
        [Token(Token = "0x6018E86")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018E86 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BackBlastConeAngle__BackingField = value;
        }
    }

    [Token(Token = "0x6018E87")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackBlastSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E87 token=0x6018E87 RVA=0x6C2000");
    }
}
