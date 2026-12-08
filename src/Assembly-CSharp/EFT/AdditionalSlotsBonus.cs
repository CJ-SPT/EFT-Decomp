// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001834")]
public sealed class AdditionalSlotsBonus : SumBonus
{
    [Token(Token = "0x40090EA")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("filter")]
    public List<MongoID> Filters;

    [Token(Token = "0x170017AF")]
    public override EBonusType BonusType
    {
        [Token(Token = "0x6009ABC")]
        [Address(RVA = "0xF0EE30", Offset = "0xF0D830", VA = "0x180F0EE30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ABC token=0x6009ABC RVA=0xF0EE30"); }
    }

    [Token(Token = "0x170017B0")]
    public int NumberOfSlots
    {
        [Token(Token = "0x6009ABD")]
        [Address(RVA = "0x2541C30", Offset = "0x2540630", VA = "0x182541C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ABD token=0x6009ABD RVA=0x2541C30"); }
    }

    [Token(Token = "0x6009ABE")]
    [Address(RVA = "0x2541C40", Offset = "0x2540640", VA = "0x182541C40")]
    public AdditionalSlotsBonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ABE token=0x6009ABE RVA=0x2541C40");
    }

    [Token(Token = "0x6009ABF")]
    [Address(RVA = "0x2541D30", Offset = "0x2540730", VA = "0x182541D30")]
    public void Add(GlobalConfiguration.HideoutManagement.AdditionalEliteSlots eliteSlots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ABF token=0x6009ABF RVA=0x2541D30");
    }

    [Token(Token = "0x6009AC0")]
    [Address(RVA = "0x2541D60", Offset = "0x2540760", VA = "0x182541D60", Slot = "11")]
    public override void Add(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC0 token=0x6009AC0 RVA=0x2541D60");
    }

    [Token(Token = "0x6009AC1")]
    [Address(RVA = "0x2541EA0", Offset = "0x25408A0", VA = "0x182541EA0", Slot = "12")]
    public override BonusDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC1 token=0x6009AC1 RVA=0x2541EA0");
    }

    [Token(Token = "0x6009AC2")]
    [Address(RVA = "0x2541FD0", Offset = "0x25409D0", VA = "0x182541FD0")]
    [CompilerGenerated]
    private bool _003CAdd_003Eb__7_0(MongoID filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC2 token=0x6009AC2 RVA=0x2541FD0");
    }
}
