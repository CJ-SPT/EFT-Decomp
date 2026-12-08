// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200266E")]
public sealed class TraderUnlockRequirement : TraderRequirement
{
    [Token(Token = "0x400D75A")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("traderId")]
    public string TraderId;

    [Token(Token = "0x170022F8")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0DA")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DA token=0x600F0DA RVA=0x90B070"); }
    }

    [Token(Token = "0x600F0DB")]
    [Address(RVA = "0xDBF0A0", Offset = "0xDBDAA0", VA = "0x180DBF0A0", Slot = "6")]
    public override void Test(IEnumerable<Profile.TraderInfo> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DB token=0x600F0DB RVA=0xDBF0A0");
    }

    [Token(Token = "0x600F0DC")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public TraderUnlockRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DC token=0x600F0DC RVA=0xDBE1E0");
    }

    [Token(Token = "0x600F0DD")]
    [Address(RVA = "0xDBF200", Offset = "0xDBDC00", VA = "0x180DBF200")]
    [CompilerGenerated]
    private bool _003CTest_003Eb__3_0(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DD token=0x600F0DD RVA=0xDBF200");
    }
}
