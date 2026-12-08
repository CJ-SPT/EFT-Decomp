// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002672")]
public sealed class HealthRequirement : Requirement
{
    [Token(Token = "0x400D75F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Energy")]
    private int _energyValue;

    [Token(Token = "0x400D760")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("Hydration")]
    private int _hydrationValue;

    [Token(Token = "0x400D761")]
    [FieldOffset(Offset = "0x40")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x170022FC")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0E7")]
        [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E7 token=0x600F0E7 RVA=0xC9E750"); }
    }

    [Token(Token = "0x170022FD")]
    public override bool Fulfilled
    {
        [Token(Token = "0x600F0E8")]
        [Address(RVA = "0xDBF4F0", Offset = "0xDBDEF0", VA = "0x180DBF4F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E8 token=0x600F0E8 RVA=0xDBF4F0"); }
    }

    [Token(Token = "0x600F0E9")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void Test(OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E9 token=0x600F0E9 RVA=0x7397B0");
    }

    [Token(Token = "0x600F0EA")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public HealthRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0EA token=0x600F0EA RVA=0xDBE1E0");
    }
}
