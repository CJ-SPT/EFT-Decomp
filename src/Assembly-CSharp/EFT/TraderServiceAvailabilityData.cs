// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CEE")]
[GenerateBinarySerialization]
public sealed class TraderServiceAvailabilityData
{
    [Serializable]
    [Token(Token = "0x2001CEF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AA01")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AA02")]
        [FieldOffset(Offset = "0x8")]
        public static Func<SubService, string> _003C_003E9__8_0;

        [Token(Token = "0x400AA03")]
        [FieldOffset(Offset = "0x10")]
        public static Func<SubService, int> _003C_003E9__8_1;

        [Token(Token = "0x400AA04")]
        [FieldOffset(Offset = "0x18")]
        public static Func<SubService, string> _003C_003E9__9_0;

        [Token(Token = "0x400AA05")]
        [FieldOffset(Offset = "0x20")]
        public static Func<SubService, int> _003C_003E9__9_1;

        [Token(Token = "0x600BF1B")]
        [Address(RVA = "0x938100", Offset = "0x936B00", VA = "0x180938100")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1B token=0x600BF1B RVA=0x938100");
        }

        [Token(Token = "0x600BF1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1C token=0x600BF1C RVA=0x6C2000");
        }

        [Token(Token = "0x600BF1D")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ector_003Eb__8_0(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1D token=0x600BF1D RVA=0x9381A0");
        }

        [Token(Token = "0x600BF1E")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003C_002Ector_003Eb__8_1(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1E token=0x600BF1E RVA=0x9381C0");
        }

        [Token(Token = "0x600BF1F")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ector_003Eb__9_0(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1F token=0x600BF1F RVA=0x9381A0");
        }

        [Token(Token = "0x600BF20")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003C_002Ector_003Eb__9_1(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF20 token=0x600BF20 RVA=0x9381C0");
        }
    }

    [Token(Token = "0x400A9FA")]
    [FieldOffset(Offset = "0x10")]
    public MongoID TraderId;

    [Token(Token = "0x400A9FB")]
    [FieldOffset(Offset = "0x28")]
    public ETraderServiceType ServiceType;

    [Token(Token = "0x400A9FC")]
    [FieldOffset(Offset = "0x2C")]
    public bool CanAfford;

    [Token(Token = "0x400A9FD")]
    [FieldOffset(Offset = "0x2D")]
    public bool WasPurchasedInThisRaid;

    [Token(Token = "0x400A9FE")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<MongoID, int> ItemsToPay;

    [Token(Token = "0x400A9FF")]
    [FieldOffset(Offset = "0x38")]
    public MongoID[] UniqueItems;

    [Token(Token = "0x400AA00")]
    [FieldOffset(Offset = "0x40")]
    public Dictionary<string, int> SubServices;

    [Token(Token = "0x600BF18")]
    [Address(RVA = "0x9376F0", Offset = "0x9360F0", VA = "0x1809376F0")]
    public TraderServiceAvailabilityData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF18 token=0x600BF18 RVA=0x9376F0");
    }

    [Token(Token = "0x600BF19")]
    [Address(RVA = "0x9377B0", Offset = "0x9361B0", VA = "0x1809377B0")]
    public TraderServiceAvailabilityData(
        ETraderServiceType serviceType,
        MongoID traderId,
        bool canAfford,
        bool wasPurchasedInThisRaid,
        Dictionary<MongoID, int> itemsToPay,
        MongoID[] uniqueItems,
        IEnumerable<SubService> subServices
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF19 token=0x600BF19 RVA=0x9377B0");
    }

    [Token(Token = "0x600BF1A")]
    [Address(RVA = "0x937C50", Offset = "0x936650", VA = "0x180937C50")]
    public TraderServiceAvailabilityData(GlobalConfiguration.ServiceData serviceData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF1A token=0x600BF1A RVA=0x937C50");
    }
}
