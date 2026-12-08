// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F1B")]
public sealed class AreaStageSerializer : ISerializer<Stage>
{
    [Serializable]
    [Token(Token = "0x2001F1C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B644")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B645")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BonusDescriptor, Bonus> _003C_003E9__10_0;

        [Token(Token = "0x400B646")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Bonus, BonusDescriptor> _003C_003E9__11_0;

        [Token(Token = "0x600C893")]
        [Address(RVA = "0xA89940", Offset = "0xA88340", VA = "0x180A89940")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C893 token=0x600C893 RVA=0xA89940");
        }

        [Token(Token = "0x600C894")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C894 token=0x600C894 RVA=0x6C2000");
        }

        [Token(Token = "0x600C895")]
        [Address(RVA = "0x8F3FB0", Offset = "0x8F29B0", VA = "0x1808F3FB0")]
        internal Bonus _003CDeserialize_003Eb__10_0(BonusDescriptor bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C895 token=0x600C895 RVA=0x8F3FB0");
        }

        [Token(Token = "0x600C896")]
        [Address(RVA = "0xA899E0", Offset = "0xA883E0", VA = "0x180A899E0")]
        internal BonusDescriptor _003CSerialize_003Eb__11_0(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C896 token=0x600C896 RVA=0xA899E0");
        }
    }

    [Token(Token = "0x400B63A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("requirements")]
    private Requirement[] _requirements;

    [Token(Token = "0x400B63B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("bonuses")]
    private BonusDescriptor[] _bonusDescriptors;

    [Token(Token = "0x400B63C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("constructionTime")]
    private float _constructionTime;

    [Token(Token = "0x400B63D")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("boost")]
    private Requirement[] _boost;

    [Token(Token = "0x400B63E")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("fuelSupply")]
    private FuelConsumption[] _fuelSupply;

    [Token(Token = "0x400B63F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("improvements")]
    private Improvement[] _improvements;

    [Token(Token = "0x400B640")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("startTime")]
    private double _startTime;

    [Token(Token = "0x400B641")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("autoUpgrade")]
    private bool _autoUpgrade;

    [Token(Token = "0x400B642")]
    [FieldOffset(Offset = "0x49")]
    [JsonProperty("displayInterface")]
    private bool _displayInterface;

    [Token(Token = "0x400B643")]
    [FieldOffset(Offset = "0x50")]
    private List<Bonus> _bonuses;

    [Token(Token = "0x600C890")]
    [Address(RVA = "0xA88960", Offset = "0xA87360", VA = "0x180A88960", Slot = "4")]
    public Stage Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C890 token=0x600C890 RVA=0xA88960");
    }

    [Token(Token = "0x600C891")]
    [Address(RVA = "0xA89480", Offset = "0xA87E80", VA = "0x180A89480", Slot = "5")]
    public object Serialize(Stage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C891 token=0x600C891 RVA=0xA89480");
    }

    [Token(Token = "0x600C892")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AreaStageSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C892 token=0x600C892 RVA=0x6C2000");
    }
}
