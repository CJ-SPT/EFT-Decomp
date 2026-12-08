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
[Token(Token = "0x200266F")]
public sealed class TraderLoyaltyRequirement : TraderRequirement
{
    [Token(Token = "0x400D75B")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("loyaltyLevel")]
    public int LoyaltyLevel;

    [Token(Token = "0x400D75C")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("traderId")]
    public string TraderId;

    [Token(Token = "0x170022F9")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0DE")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DE token=0x600F0DE RVA=0xB5B940"); }
    }

    [Token(Token = "0x600F0DF")]
    [Address(RVA = "0xDBF260", Offset = "0xDBDC60", VA = "0x180DBF260", Slot = "6")]
    public override void Test(IEnumerable<Profile.TraderInfo> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0DF token=0x600F0DF RVA=0xDBF260");
    }

    [Token(Token = "0x600F0E0")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public TraderLoyaltyRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E0 token=0x600F0E0 RVA=0xDBE1E0");
    }

    [Token(Token = "0x600F0E1")]
    [Address(RVA = "0xDBF370", Offset = "0xDBDD70", VA = "0x180DBF370")]
    [CompilerGenerated]
    private bool _003CTest_003Eb__4_0(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E1 token=0x600F0E1 RVA=0xDBF370");
    }
}
