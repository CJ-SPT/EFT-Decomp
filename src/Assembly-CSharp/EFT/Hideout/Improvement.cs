// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x200254C")]
public sealed class Improvement
{
    [Serializable]
    [Token(Token = "0x200254D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D20C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D20D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Bonus, BonusDescriptor> _003C_003E9__11_0;

        [Token(Token = "0x400D20E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BonusDescriptor, Bonus> _003C_003E9__12_0;

        [Token(Token = "0x600EA19")]
        [Address(RVA = "0xD204C0", Offset = "0xD1EEC0", VA = "0x180D204C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA19 token=0x600EA19 RVA=0xD204C0");
        }

        [Token(Token = "0x600EA1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1A token=0x600EA1A RVA=0x6C2000");
        }

        [Token(Token = "0x600EA1B")]
        [Address(RVA = "0xA899E0", Offset = "0xA883E0", VA = "0x180A899E0")]
        internal BonusDescriptor _003COnSerializing_003Eb__11_0(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1B token=0x600EA1B RVA=0xA899E0");
        }

        [Token(Token = "0x600EA1C")]
        [Address(RVA = "0x8F3FB0", Offset = "0x8F29B0", VA = "0x1808F3FB0")]
        internal Bonus _003COnDeserialized_003Eb__12_0(BonusDescriptor bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA1C token=0x600EA1C RVA=0x8F3FB0");
        }
    }

    [Token(Token = "0x400D205")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public string Id;

    [Token(Token = "0x400D206")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("requirements")]
    public Requirement[] Requirements;

    [Token(Token = "0x400D207")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("bonuses")]
    private BonusDescriptor[] _bonusDescriptors;

    [Token(Token = "0x400D208")]
    [FieldOffset(Offset = "0x28")]
    [JsonIgnore]
    public Bonus[] Bonuses;

    [Token(Token = "0x400D209")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("improvementTime")]
    public int ImprovementTime;

    [Token(Token = "0x400D20A")]
    [FieldOffset(Offset = "0x34")]
    [JsonIgnore]
    public bool Completed;

    [Token(Token = "0x400D20B")]
    [FieldOffset(Offset = "0x38")]
    [JsonIgnore]
    public int CompleteTimestamp;

    [Token(Token = "0x170021BF")]
    public bool Processing
    {
        [Token(Token = "0x600EA10")]
        [Address(RVA = "0xD1FDD0", Offset = "0xD1E7D0", VA = "0x180D1FDD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA10 token=0x600EA10 RVA=0xD1FDD0"); }
    }

    [Token(Token = "0x170021C0")]
    public bool Waiting
    {
        [Token(Token = "0x600EA11")]
        [Address(RVA = "0xD1FDF0", Offset = "0xD1E7F0", VA = "0x180D1FDF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA11 token=0x600EA11 RVA=0xD1FDF0"); }
    }

    [Token(Token = "0x600EA12")]
    [Address(RVA = "0xD1FE10", Offset = "0xD1E810", VA = "0x180D1FE10")]
    [OnSerializing]
    private void OnSerializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA12 token=0x600EA12 RVA=0xD1FE10");
    }

    [Token(Token = "0x600EA13")]
    [Address(RVA = "0xD200E0", Offset = "0xD1EAE0", VA = "0x180D200E0")]
    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA13 token=0x600EA13 RVA=0xD200E0");
    }

    [Token(Token = "0x600EA14")]
    [Address(RVA = "0xD203B0", Offset = "0xD1EDB0", VA = "0x180D203B0")]
    public int TimeLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA14 token=0x600EA14 RVA=0xD203B0");
    }

    [Token(Token = "0x600EA15")]
    [Address(RVA = "0xD20460", Offset = "0xD1EE60", VA = "0x180D20460")]
    public int TimePassed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA15 token=0x600EA15 RVA=0xD20460");
    }

    [Token(Token = "0x600EA16")]
    [Address(RVA = "0xD20480", Offset = "0xD1EE80", VA = "0x180D20480")]
    public void UpdateData(ImprovementData value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA16 token=0x600EA16 RVA=0xD20480");
    }

    [Token(Token = "0x600EA17")]
    [Address(RVA = "0xD204B0", Offset = "0xD1EEB0", VA = "0x180D204B0")]
    public void ClearData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA17 token=0x600EA17 RVA=0xD204B0");
    }

    [Token(Token = "0x600EA18")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Improvement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA18 token=0x600EA18 RVA=0x6C2000");
    }
}
