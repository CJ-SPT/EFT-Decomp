// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200416B")]
public class BackendCounter
{
    [Token(Token = "0x4015441")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<int, int> m_OnChanged;

    [Token(Token = "0x4015442")]
    [FieldOffset(Offset = "0x18")]
    public string id;

    [Token(Token = "0x4015443")]
    [FieldOffset(Offset = "0x20")]
    public string qid;

    [Token(Token = "0x4015444")]
    [FieldOffset(Offset = "0x28")]
    private int _value;

    [Token(Token = "0x17003E31")]
    public int value
    {
        [Token(Token = "0x6018EE1")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06018EE1 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
        [Token(Token = "0x6018EE2")]
        [Address(RVA = "0x19CF640", Offset = "0x19CE040", VA = "0x1819CF640")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE2 token=0x6018EE2 RVA=0x19CF640"); }
    }

    [Token(Token = "0x14000510")]
    public event Action<int, int> OnChanged
    {
        [Token(Token = "0x6018EDF")]
        [Address(RVA = "0x19CF420", Offset = "0x19CDE20", VA = "0x1819CF420")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EDF token=0x6018EDF RVA=0x19CF420"); }
        [Token(Token = "0x6018EE0")]
        [Address(RVA = "0x19CF530", Offset = "0x19CDF30", VA = "0x1819CF530")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE0 token=0x6018EE0 RVA=0x19CF530"); }
    }

    [Token(Token = "0x6018EE3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE3 token=0x6018EE3 RVA=0x6C2000");
    }
}
