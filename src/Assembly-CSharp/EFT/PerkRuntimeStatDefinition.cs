// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BA2")]
public readonly struct PerkRuntimeStatDefinition
{
    [Token(Token = "0x400A0BE")]
    [FieldOffset(Offset = "0x0")]
    public readonly EPerkRuntimeStatId Id;

    [Token(Token = "0x400A0BF")]
    [FieldOffset(Offset = "0x1")]
    public readonly bool IsDefined;

    [Token(Token = "0x400A0C0")]
    [FieldOffset(Offset = "0x2")]
    private readonly EPerkRuntimeValueKind _kind;

    [Token(Token = "0x400A0C1")]
    [FieldOffset(Offset = "0x4")]
    private readonly float _defaultNumericValue;

    [Token(Token = "0x400A0C2")]
    [FieldOffset(Offset = "0x8")]
    private readonly bool _defaultBoolValue;

    [Token(Token = "0x600B510")]
    [Address(RVA = "0x86E030", Offset = "0x86CA30", VA = "0x18086E030")]
    private PerkRuntimeStatDefinition(EPerkRuntimeStatId id, EPerkRuntimeValueKind kind, float defaultNumericValue, bool defaultBoolValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B510 token=0x600B510 RVA=0x86E030");
    }

    [Token(Token = "0x600B511")]
    [Address(RVA = "0x86E050", Offset = "0x86CA50", VA = "0x18086E050")]
    public static PerkRuntimeStatDefinition Numeric(EPerkRuntimeStatId id, float defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B511 token=0x600B511 RVA=0x86E050");
    }

    [Token(Token = "0x600B512")]
    [Address(RVA = "0x86E070", Offset = "0x86CA70", VA = "0x18086E070")]
    public static PerkRuntimeStatDefinition Bool(EPerkRuntimeStatId id, bool defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B512 token=0x600B512 RVA=0x86E070");
    }

    [Token(Token = "0x600B513")]
    [Address(RVA = "0x86E090", Offset = "0x86CA90", VA = "0x18086E090")]
    public PerkRuntimeValue CreateValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B513 token=0x600B513 RVA=0x86E090");
    }
}
