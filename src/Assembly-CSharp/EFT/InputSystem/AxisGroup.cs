// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InputSystem;

[Serializable]
[Token(Token = "0x200230E")]
public sealed class AxisGroup
{
    [Serializable]
    [Token(Token = "0x200230F")]
    public sealed class AxisPair
    {
        [Token(Token = "0x400C8EB")]
        [FieldOffset(Offset = "0x10")]
        public InputSource positive;

        [Token(Token = "0x400C8EC")]
        [FieldOffset(Offset = "0x18")]
        public InputSource negative;

        [Token(Token = "0x600E04E")]
        [Address(RVA = "0xC6A400", Offset = "0xC68E00", VA = "0x180C6A400")]
        public AxisPair Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04E token=0x600E04E RVA=0xC6A400");
        }

        [Token(Token = "0x600E04F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AxisPair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04F token=0x600E04F RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2002310")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C8ED")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C8EE")]
        [FieldOffset(Offset = "0x8")]
        public static Converter<AxisPair, AxisPair> _003C_003E9__6_0;

        [Token(Token = "0x600E050")]
        [Address(RVA = "0xC6A540", Offset = "0xC68F40", VA = "0x180C6A540")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E050 token=0x600E050 RVA=0xC6A540");
        }

        [Token(Token = "0x600E051")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E051 token=0x600E051 RVA=0x6C2000");
        }

        [Token(Token = "0x600E052")]
        [Address(RVA = "0xC6A5E0", Offset = "0xC68FE0", VA = "0x180C6A5E0")]
        internal AxisPair _003CClone_003Eb__6_0(AxisPair x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E052 token=0x600E052 RVA=0xC6A5E0");
        }
    }

    [Token(Token = "0x400C8E6")]
    [FieldOffset(Offset = "0x10")]
    public EAxis axisName;

    [Token(Token = "0x400C8E7")]
    [FieldOffset(Offset = "0x18")]
    public List<AxisPair> pairs;

    [Token(Token = "0x400C8E8")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool isInverted;

    [Token(Token = "0x400C8E9")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public float gravity;

    [Token(Token = "0x400C8EA")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool snapToZero;

    [Token(Token = "0x600E047")]
    [Address(RVA = "0xC69D30", Offset = "0xC68730", VA = "0x180C69D30")]
    public AxisGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E047 token=0x600E047 RVA=0xC69D30");
    }

    [Token(Token = "0x600E048")]
    [Address(RVA = "0xC6A010", Offset = "0xC68A10", VA = "0x180C6A010", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E048 token=0x600E048 RVA=0xC6A010");
    }

    [Token(Token = "0x600E049")]
    [Address(RVA = "0xC6A020", Offset = "0xC68A20", VA = "0x180C6A020", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E049 token=0x600E049 RVA=0xC6A020");
    }

    [Token(Token = "0x600E04A")]
    [Address(RVA = "0xC6A090", Offset = "0xC68A90", VA = "0x180C6A090")]
    public bool Equals(AxisGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04A token=0x600E04A RVA=0xC6A090");
    }

    [Token(Token = "0x600E04B")]
    [Address(RVA = "0xC6A300", Offset = "0xC68D00", VA = "0x180C6A300")]
    public static bool EqualityCheck(AxisGroup x, AxisGroup y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04B token=0x600E04B RVA=0xC6A300");
    }

    [Token(Token = "0x600E04C")]
    [Address(RVA = "0xC6A320", Offset = "0xC68D20", VA = "0x180C6A320")]
    public static AxisGroup CopyItem(AxisGroup item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04C token=0x600E04C RVA=0xC6A320");
    }

    [Token(Token = "0x600E04D")]
    [Address(RVA = "0xC6A340", Offset = "0xC68D40", VA = "0x180C6A340")]
    public AxisGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E04D token=0x600E04D RVA=0xC6A340");
    }
}
