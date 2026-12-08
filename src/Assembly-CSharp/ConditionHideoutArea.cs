// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

[Token(Token = "0x200096B")]
[Obfuscation(Exclude = true)]
public sealed class ConditionHideoutArea : Condition
{
    [Token(Token = "0x400378E")]
    [FieldOffset(Offset = "0xE0")]
    [JsonProperty("area")]
    public EAreaType Area;

    [Token(Token = "0x17000AEC")]
    [JsonProperty("areaType")]
    private int _area
    {
        [Token(Token = "0x600443E")]
        [Address(RVA = "0x729AC0", Offset = "0x7284C0", VA = "0x180729AC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443E token=0x600443E RVA=0x729AC0"); }
    }

    [Token(Token = "0x17000AED")]
    public override string FormattedDescription
    {
        [Token(Token = "0x600443F")]
        [Address(RVA = "0x1D85430", Offset = "0x1D83E30", VA = "0x181D85430", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443F token=0x600443F RVA=0x1D85430"); }
    }

    [Token(Token = "0x6004440")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionHideoutArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004440 token=0x6004440 RVA=0x19D0F40");
    }
}
