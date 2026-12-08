// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x20036A9")]
public class MappedStatVariable : StatVariable
{
    [Token(Token = "0x40117F9")]
    [FieldOffset(Offset = "0x38")]
    public ValueMapping[] mappings;

    [Token(Token = "0x170036DB")]
    public override ETextGameVariableType Type
    {
        [Token(Token = "0x6014ED6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED6 token=0x6014ED6 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6014ED5")]
    [Address(RVA = "0x143DC50", Offset = "0x143C650", VA = "0x18143DC50")]
    public MappedStatVariable(MongoID id, string nameKey, ValueMapping[] mappings, bool showIfZeroValue = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED5 token=0x6014ED5 RVA=0x143DC50");
    }

    [Token(Token = "0x6014ED7")]
    [Address(RVA = "0x143DCE0", Offset = "0x143C6E0", VA = "0x18143DCE0", Slot = "5")]
    public override string GetDisplayText(int currentValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED7 token=0x6014ED7 RVA=0x143DCE0");
    }

    [Token(Token = "0x6014ED8")]
    [Address(RVA = "0x143DE60", Offset = "0x143C860", VA = "0x18143DE60")]
    public string GetLocalizedVariableValue(int currentValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED8 token=0x6014ED8 RVA=0x143DE60");
    }

    [Token(Token = "0x6014ED9")]
    [Address(RVA = "0x143DF00", Offset = "0x143C900", VA = "0x18143DF00")]
    private static ValueMapping FindMappingForValue(ValueMapping[] mappings, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ED9 token=0x6014ED9 RVA=0x143DF00");
    }
}
