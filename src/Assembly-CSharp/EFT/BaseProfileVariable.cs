// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C12")]
public abstract class BaseProfileVariable
{
    [Token(Token = "0x400A418")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<int> m_OnValueChanged;

    [Token(Token = "0x14000216")]
    public event Action<int> OnValueChanged
    {
        [Token(Token = "0x600BAD7")]
        [Address(RVA = "0x8E3510", Offset = "0x8E1F10", VA = "0x1808E3510")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD7 token=0x600BAD7 RVA=0x8E3510"); }
        [Token(Token = "0x600BAD8")]
        [Address(RVA = "0x8E3620", Offset = "0x8E2020", VA = "0x1808E3620")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD8 token=0x600BAD8 RVA=0x8E3620"); }
    }

    [Token(Token = "0x600BAD5")]
    public abstract int GetValue();

    [Token(Token = "0x600BAD6")]
    public abstract void SetValue(int value);

    [Token(Token = "0x600BAD9")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    protected void InvokeOnValueChanged(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAD9 token=0x600BAD9 RVA=0x8E3730");
    }

    [Token(Token = "0x600BADA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseProfileVariable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BADA token=0x600BADA RVA=0x6C2000");
    }
}
