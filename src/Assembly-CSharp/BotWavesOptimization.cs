// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200011B")]
public static class BotWavesOptimization
{
    [Token(Token = "0x200011C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x40006C2")]
        [FieldOffset(Offset = "0x10")]
        public CountTypeBotWave countTypeBotWave;

        [Token(Token = "0x600075A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075A token=0x600075A RVA=0x6C2000");
        }

        [Token(Token = "0x600075B")]
        [Address(RVA = "0x1B4DE80", Offset = "0x1B4C880", VA = "0x181B4DE80")]
        internal bool _003COptimizeBotWavesSimple_003Eb__0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075B token=0x600075B RVA=0x1B4DE80");
        }
    }

    [Token(Token = "0x200011D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x40006C3")]
        [FieldOffset(Offset = "0x10")]
        public CountTypeBotWave botWave;

        [Token(Token = "0x600075C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075C token=0x600075C RVA=0x6C2000");
        }

        [Token(Token = "0x600075D")]
        [Address(RVA = "0x1B4DE80", Offset = "0x1B4C880", VA = "0x181B4DE80")]
        internal bool _003COptimizeBotWaves_003Eb__0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075D token=0x600075D RVA=0x1B4DE80");
        }

        [Token(Token = "0x600075E")]
        [Address(RVA = "0x1B4DE80", Offset = "0x1B4C880", VA = "0x181B4DE80")]
        internal bool _003COptimizeBotWaves_003Eb__1(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075E token=0x600075E RVA=0x1B4DE80");
        }
    }

    [Token(Token = "0x200011E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40006C4")]
        [FieldOffset(Offset = "0x10")]
        public WildSpawnType role;

        [Token(Token = "0x40006C5")]
        [FieldOffset(Offset = "0x14")]
        public BotDifficulty difficulty;

        [Token(Token = "0x600075F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075F token=0x600075F RVA=0x6C2000");
        }

        [Token(Token = "0x6000760")]
        [Address(RVA = "0x1B4DEC0", Offset = "0x1B4C8C0", VA = "0x181B4DEC0")]
        internal bool _003CMarkAsDelayed_003Eb__0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000760 token=0x6000760 RVA=0x1B4DEC0");
        }
    }

    [Token(Token = "0x40006BF")]
    private const int BACKEND_MAX = 55;

    [Token(Token = "0x40006C0")]
    private const int PER_ROLE_LIMIT = 30;

    [Token(Token = "0x40006C1")]
    private const int MAX_MARKSMANS_AMOUNT = 10;

    [Token(Token = "0x6000754")]
    [Address(RVA = "0x1713C90", Offset = "0x1712690", VA = "0x181713C90")]
    public static List<CountTypeBotWave> OptimizeBotWavesSimple(List<CountTypeBotWave> wavesProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000754 token=0x6000754 RVA=0x1713C90");
    }

    [Token(Token = "0x6000755")]
    [Address(RVA = "0x1713FE0", Offset = "0x17129E0", VA = "0x181713FE0")]
    public static List<CountTypeBotWave> OptimizeBotWaves(List<CountTypeBotWave> wavesProfiles, out List<CountTypeBotWave> delayed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000755 token=0x6000755 RVA=0x1713FE0");
    }

    [Token(Token = "0x6000756")]
    [Address(RVA = "0x1715150", Offset = "0x1713B50", VA = "0x181715150")]
    private static void CutOffLimit(List<CountTypeBotWave> array, List<CountTypeBotWave> delayed, int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000756 token=0x6000756 RVA=0x1715150");
    }

    [Token(Token = "0x6000757")]
    [Address(RVA = "0x1715420", Offset = "0x1713E20", VA = "0x181715420")]
    private static void ReduceBotsAmountByType(
        List<CountTypeBotWave> array,
        List<CountTypeBotWave> delayed,
        WildSpawnType role,
        int maxAmount,
        int maxReduce
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000757 token=0x6000757 RVA=0x1715420");
    }

    [Token(Token = "0x6000758")]
    [Address(RVA = "0x1715900", Offset = "0x1714300", VA = "0x181715900")]
    private static void ReduceBotsAmount(
        List<CountTypeBotWave> array,
        List<CountTypeBotWave> delayed,
        float coeff,
        ref int delta,
        ref int targetDelta,
        bool alignLast
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000758 token=0x6000758 RVA=0x1715900");
    }

    [Token(Token = "0x6000759")]
    [Address(RVA = "0x1715AA0", Offset = "0x17144A0", VA = "0x181715AA0")]
    private static void MarkAsDelayed(WildSpawnType role, BotDifficulty difficulty, int count, List<CountTypeBotWave> delayed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000759 token=0x6000759 RVA=0x1715AA0");
    }
}
