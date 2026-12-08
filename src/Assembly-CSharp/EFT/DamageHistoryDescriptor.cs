// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C68")]
[GenerateBinarySerialization]
public sealed class DamageHistoryDescriptor
{
    [Serializable]
    [Token(Token = "0x2001C69")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A62A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A62B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EBodyPart, BodyPartDamageHistoryDescriptor>, EBodyPart> _003C_003E9__6_0;

        [Token(Token = "0x400A62C")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EBodyPart, BodyPartDamageHistoryDescriptor>, List<DamageStatsDescriptor>> _003C_003E9__6_1;

        [Token(Token = "0x400A62D")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<EBodyPart, List<DamageStatsDescriptor>>, EBodyPart> _003C_003E9__7_0;

        [Token(Token = "0x400A62E")]
        [FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<EBodyPart, List<DamageStatsDescriptor>>, BodyPartDamageHistoryDescriptor> _003C_003E9__7_1;

        [Token(Token = "0x600BC4C")]
        [Address(RVA = "0x8F9250", Offset = "0x8F7C50", VA = "0x1808F9250")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4C token=0x600BC4C RVA=0x8F9250");
        }

        [Token(Token = "0x600BC4D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4D token=0x600BC4D RVA=0x6C2000");
        }

        [Token(Token = "0x600BC4E")]
        [Address(RVA = "0x8F92F0", Offset = "0x8F7CF0", VA = "0x1808F92F0")]
        internal EBodyPart _003COnJSONSerializing_003Eb__6_0(KeyValuePair<EBodyPart, BodyPartDamageHistoryDescriptor> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4E token=0x600BC4E RVA=0x8F92F0");
        }

        [Token(Token = "0x600BC4F")]
        [Address(RVA = "0x8F9330", Offset = "0x8F7D30", VA = "0x1808F9330")]
        internal List<DamageStatsDescriptor> _003COnJSONSerializing_003Eb__6_1(
            KeyValuePair<EBodyPart, BodyPartDamageHistoryDescriptor> pair
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4F token=0x600BC4F RVA=0x8F9330");
        }

        [Token(Token = "0x600BC50")]
        [Address(RVA = "0x8F9380", Offset = "0x8F7D80", VA = "0x1808F9380")]
        internal EBodyPart _003COnJSONDeserialized_003Eb__7_0(KeyValuePair<EBodyPart, List<DamageStatsDescriptor>> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC50 token=0x600BC50 RVA=0x8F9380");
        }

        [Token(Token = "0x600BC51")]
        [Address(RVA = "0x8F93C0", Offset = "0x8F7DC0", VA = "0x1808F93C0")]
        internal BodyPartDamageHistoryDescriptor _003COnJSONDeserialized_003Eb__7_1(
            KeyValuePair<EBodyPart, List<DamageStatsDescriptor>> pair
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC51 token=0x600BC51 RVA=0x8F93C0");
        }
    }

    [Token(Token = "0x400A626")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("LethalDamagePart")]
    public EBodyPart LethalDamagePart;

    [Token(Token = "0x400A627")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("LethalDamage")]
    [EFT.BinarySerialization.Nullable]
    public DamageStatsDescriptor LethalDamage;

    [Token(Token = "0x400A628")]
    [FieldOffset(Offset = "0x20")]
    [JsonIgnore]
    public Dictionary<EBodyPart, BodyPartDamageHistoryDescriptor> BodyParts;

    [Token(Token = "0x400A629")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("BodyParts")]
    [IgnoreBinarySerialization]
    private Dictionary<EBodyPart, List<DamageStatsDescriptor>> _jsonBodyParts;

    [Token(Token = "0x600BC48")]
    [Address(RVA = "0x8F85E0", Offset = "0x8F6FE0", VA = "0x1808F85E0")]
    public DamageHistoryDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC48 token=0x600BC48 RVA=0x8F85E0");
    }

    [Token(Token = "0x600BC49")]
    [Address(RVA = "0x8F8740", Offset = "0x8F7140", VA = "0x1808F8740")]
    public DamageHistoryDescriptor(DamageHistory damageHistory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC49 token=0x600BC49 RVA=0x8F8740");
    }

    [Token(Token = "0x600BC4A")]
    [Address(RVA = "0x8F8C50", Offset = "0x8F7650", VA = "0x1808F8C50")]
    [OnSerializing]
    private void OnJSONSerializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4A token=0x600BC4A RVA=0x8F8C50");
    }

    [Token(Token = "0x600BC4B")]
    [Address(RVA = "0x8F8F50", Offset = "0x8F7950", VA = "0x1808F8F50")]
    [OnDeserialized]
    private void OnJSONDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC4B token=0x600BC4B RVA=0x8F8F50");
    }
}
