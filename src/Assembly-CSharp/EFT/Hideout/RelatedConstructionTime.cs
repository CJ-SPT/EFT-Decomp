// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200264E")]
public sealed class RelatedConstructionTime : RelatedData
{
    [Token(Token = "0x400D6F4")]
    [FieldOffset(Offset = "0x10")]
    public float Data;

    [Token(Token = "0x170022BD")]
    public override bool IsActive
    {
        [Token(Token = "0x600F046")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600F046 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170022BE")]
    public override EPanelType Type
    {
        [Token(Token = "0x600F047")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F047 token=0x600F047 RVA=0xB5B940"); }
    }

    [Token(Token = "0x170022BF")]
    public override object Value
    {
        [Token(Token = "0x600F048")]
        [Address(RVA = "0xDB9EF0", Offset = "0xDB88F0", VA = "0x180DB9EF0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F048 token=0x600F048 RVA=0xDB9EF0"); }
    }

    [Token(Token = "0x600F049")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RelatedConstructionTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F049 token=0x600F049 RVA=0x6C2000");
    }
}
