// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Achievements;
using EFT.Counters;
using EFT.Quests;
using Il2CppDummyDll;

[Token(Token = "0x2000C9D")]
public static class FinalStatsDataProvider
{
    [Serializable]
    [Token(Token = "0x2000C9E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004B6F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004B70")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, Mastering>, int> _003C_003E9__1_0;

        [Token(Token = "0x60057BE")]
        [Address(RVA = "0x1F1CF20", Offset = "0x1F1B920", VA = "0x181F1CF20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BE token=0x60057BE RVA=0x1F1CF20");
        }

        [Token(Token = "0x60057BF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BF token=0x60057BF RVA=0x6C2000");
        }

        [Token(Token = "0x60057C0")]
        [Address(RVA = "0x1F1CFC0", Offset = "0x1F1B9C0", VA = "0x181F1CFC0")]
        internal int _003CGetFavoriteWeapon_003Eb__1_0(KeyValuePair<string, Mastering> mastering)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057C0 token=0x60057C0 RVA=0x1F1CFC0");
        }
    }

    [Token(Token = "0x60057B7")]
    [Address(RVA = "0x1F1B590", Offset = "0x1F19F90", VA = "0x181F1B590")]
    public static FinalStatisticsScreen.FinalStatsArgs CreateFinalStatsArgs(
        Profile profile,
        AchievementsController achievementsController,
        QuestController questController,
        IEftSession session,
        EGameMode mode,
        EndingElement finalEnding,
        EFinalType finalType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B7 token=0x60057B7 RVA=0x1F1B590");
    }

    [Token(Token = "0x60057B8")]
    [Address(RVA = "0x1F1C260", Offset = "0x1F1AC60", VA = "0x181F1C260")]
    private static string GetFavoriteWeapon(Profile profile, out int maxKills)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B8 token=0x60057B8 RVA=0x1F1C260");
    }

    [Token(Token = "0x60057B9")]
    [Address(RVA = "0x1F1C4E0", Offset = "0x1F1AEE0", VA = "0x181F1C4E0")]
    public static FinalStatisticsScreen.FinalStatsArgs CreateTestData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057B9 token=0x60057B9 RVA=0x1F1C4E0");
    }

    [Token(Token = "0x60057BA")]
    [Address(RVA = "0x1F1C930", Offset = "0x1F1B330", VA = "0x181F1C930")]
    private static void FillPlayerInfo(ref FinalStatisticsScreen.FinalStatsArgs args, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BA token=0x60057BA RVA=0x1F1C930");
    }

    [Token(Token = "0x60057BB")]
    [Address(RVA = "0x1F1CBC0", Offset = "0x1F1B5C0", VA = "0x181F1CBC0")]
    private static string GetGameEdition(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BB token=0x60057BB RVA=0x1F1CBC0");
    }

    [Token(Token = "0x60057BC")]
    [Address(RVA = "0x1F1CCB0", Offset = "0x1F1B6B0", VA = "0x181F1CCB0")]
    private static void FillCombatStats(ref FinalStatisticsScreen.FinalStatsArgs args, CountersCollection counters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BC token=0x60057BC RVA=0x1F1CCB0");
    }

    [Token(Token = "0x60057BD")]
    [Address(RVA = "0x1F1CE60", Offset = "0x1F1B860", VA = "0x181F1CE60")]
    private static float CalculateKillDeathRatio(CountersCollection counters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057BD token=0x60057BD RVA=0x1F1CE60");
    }
}
