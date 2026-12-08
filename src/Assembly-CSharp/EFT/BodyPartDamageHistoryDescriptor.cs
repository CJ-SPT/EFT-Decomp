// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C66")]
[GenerateBinarySerialization]
public sealed class BodyPartDamageHistoryDescriptor
{
    [Serializable]
    [Token(Token = "0x2001C67")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A624")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A625")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DamageStats, DamageStatsDescriptor> _003C_003E9__2_0;

        [Token(Token = "0x600BC45")]
        [Address(RVA = "0x8F8480", Offset = "0x8F6E80", VA = "0x1808F8480")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC45 token=0x600BC45 RVA=0x8F8480");
        }

        [Token(Token = "0x600BC46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC46 token=0x600BC46 RVA=0x6C2000");
        }

        [Token(Token = "0x600BC47")]
        [Address(RVA = "0x8F8520", Offset = "0x8F6F20", VA = "0x1808F8520")]
        internal DamageStatsDescriptor _003C_002Ector_003Eb__2_0(DamageStats damage)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC47 token=0x600BC47 RVA=0x8F8520");
        }
    }

    [Token(Token = "0x400A623")]
    [FieldOffset(Offset = "0x10")]
    public List<DamageStatsDescriptor> DamageList;

    [Token(Token = "0x600BC42")]
    [Address(RVA = "0x8F8050", Offset = "0x8F6A50", VA = "0x1808F8050")]
    public BodyPartDamageHistoryDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC42 token=0x600BC42 RVA=0x8F8050");
    }

    [Token(Token = "0x600BC43")]
    [Address(RVA = "0x8F8110", Offset = "0x8F6B10", VA = "0x1808F8110")]
    public BodyPartDamageHistoryDescriptor(IEnumerable<DamageStats> bodyPartDamage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC43 token=0x600BC43 RVA=0x8F8110");
    }

    [Token(Token = "0x600BC44")]
    [Address(RVA = "0x8F8370", Offset = "0x8F6D70", VA = "0x1808F8370")]
    public BodyPartDamageHistoryDescriptor(IEnumerable<DamageStatsDescriptor> bodyPartDamage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC44 token=0x600BC44 RVA=0x8F8370");
    }
}
