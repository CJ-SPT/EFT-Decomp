// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x20036A8")]
public abstract class StatVariable
{
    [Token(Token = "0x40117F6")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x40117F7")]
    [FieldOffset(Offset = "0x28")]
    public readonly string NameKey;

    [Token(Token = "0x40117F8")]
    [FieldOffset(Offset = "0x30")]
    public readonly bool ShowIfZeroValue;

    [Token(Token = "0x170036DA")]
    public abstract ETextGameVariableType Type
    {
        [Token(Token = "0x6014ED2")]
        get;
    }

    [Token(Token = "0x6014ED1")]
    [Address(RVA = "0x143DAD0", Offset = "0x143C4D0", VA = "0x18143DAD0")]
    protected StatVariable(MongoID id, string nameKey, bool showIfZeroValue = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED1 token=0x6014ED1 RVA=0x143DAD0");
    }

    [Token(Token = "0x6014ED3")]
    public abstract string GetDisplayText(int currentValue);

    [Token(Token = "0x6014ED4")]
    [Address(RVA = "0x143DBA0", Offset = "0x143C5A0", VA = "0x18143DBA0")]
    protected string GetDisplayName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED4 token=0x6014ED4 RVA=0x143DBA0");
    }
}
