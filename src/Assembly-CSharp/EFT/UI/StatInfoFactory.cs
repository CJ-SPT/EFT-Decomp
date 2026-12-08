// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Counters;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.SessionEnd;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003A75")]
public class StatInfoFactory
{
    [Token(Token = "0x2003A76")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4012E16")]
        [FieldOffset(Offset = "0x10")]
        public Handbook handbook;

        [Token(Token = "0x4012E17")]
        [FieldOffset(Offset = "0x18")]
        public string privateDogtagId;

        [Token(Token = "0x6016553")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016553 token=0x6016553 RVA=0x6C2000");
        }

        [Token(Token = "0x6016554")]
        [Address(RVA = "0x1636870", Offset = "0x1635270", VA = "0x181636870")]
        internal float _003CAddOverallStats_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016554 token=0x6016554 RVA=0x1636870");
        }
    }

    [Token(Token = "0x4012E11")]
    [FieldOffset(Offset = "0x10")]
    private readonly StatisticsSpawn.EStatisticsType _type;

    [Token(Token = "0x4012E12")]
    [FieldOffset(Offset = "0x18")]
    private readonly StaticIcons _staticIcons;

    [Token(Token = "0x4012E13")]
    [FieldOffset(Offset = "0x20")]
    private readonly Profile _profile;

    [Token(Token = "0x4012E14")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<SessionResultStatistics.StatGroup> _statGroups;

    [Token(Token = "0x4012E15")]
    [FieldOffset(Offset = "0x30")]
    private readonly CountersCollection _counters;

    [Token(Token = "0x17003992")]
    private bool Available
    {
        [Token(Token = "0x6016545")]
        [Address(RVA = "0xA53B80", Offset = "0xA52580", VA = "0x180A53B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016545 token=0x6016545 RVA=0xA53B80"); }
    }

    [Token(Token = "0x6016544")]
    [Address(RVA = "0x1630E60", Offset = "0x162F860", VA = "0x181630E60")]
    private static string GetSurvivorClassText(ProfileStats.ESurvivorClass survivorClass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016544 token=0x6016544 RVA=0x1630E60");
    }

    [Token(Token = "0x6016546")]
    [Address(RVA = "0x1630EC0", Offset = "0x162F8C0", VA = "0x181630EC0")]
    public StatInfoFactory(
        StatisticsSpawn.EStatisticsType type,
        Profile profile,
        CountersCollection counters,
        List<SessionResultStatistics.StatGroup> statGroups
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016546 token=0x6016546 RVA=0x1630EC0");
    }

    [Token(Token = "0x6016547")]
    [Address(RVA = "0x1631040", Offset = "0x162FA40", VA = "0x181631040")]
    public void AddOverallStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016547 token=0x6016547 RVA=0x1631040");
    }

    [Token(Token = "0x6016548")]
    [Address(RVA = "0x1631A10", Offset = "0x1630410", VA = "0x181631A10")]
    public void AddStandingStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016548 token=0x6016548 RVA=0x1631A10");
    }

    [Token(Token = "0x6016549")]
    [Address(RVA = "0x16321B0", Offset = "0x1630BB0", VA = "0x1816321B0")]
    public void AddHealthStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016549 token=0x6016549 RVA=0x16321B0");
    }

    [Token(Token = "0x601654A")]
    [Address(RVA = "0x1632AA0", Offset = "0x16314A0", VA = "0x181632AA0")]
    public void AddLootingStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654A token=0x601654A RVA=0x1632AA0");
    }

    [Token(Token = "0x601654B")]
    [Address(RVA = "0x1633680", Offset = "0x1632080", VA = "0x181633680")]
    public void AddBattleStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654B token=0x601654B RVA=0x1633680");
    }

    [Token(Token = "0x601654C")]
    [Address(RVA = "0x1634B10", Offset = "0x1633510", VA = "0x181634B10")]
    public void AddDailyStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654C token=0x601654C RVA=0x1634B10");
    }

    [Token(Token = "0x601654D")]
    [Address(RVA = "0x16356E0", Offset = "0x16340E0", VA = "0x1816356E0")]
    private SessionResultStatistics.StatGroup CreateStatGroup(string caption, EStatGroupId statGroupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654D token=0x601654D RVA=0x16356E0");
    }

    [Token(Token = "0x601654E")]
    [Address(RVA = "0x1635890", Offset = "0x1634290", VA = "0x181635890")]
    private void AddStatInfo(
        ICollection<ProfileStats.StatInfo> list,
        string caption,
        ProfileStats.EStatType type,
        string value,
        bool forceIgnoreZero = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654E token=0x601654E RVA=0x1635890");
    }

    [Token(Token = "0x601654F")]
    [Address(RVA = "0x1635AB0", Offset = "0x16344B0", VA = "0x181635AB0")]
    private string BodyPartName(EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601654F token=0x601654F RVA=0x1635AB0");
    }

    [Token(Token = "0x6016550")]
    [Address(RVA = "0x1635BF0", Offset = "0x16345F0", VA = "0x181635BF0")]
    private EBodyPart LeastDamagedBodyPart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016550 token=0x6016550 RVA=0x1635BF0");
    }

    [Token(Token = "0x6016551")]
    [Address(RVA = "0x1636020", Offset = "0x1634A20", VA = "0x181636020")]
    private EBodyPart GetBodyPartFromCounter(CountersCollection.Identifier key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016551 token=0x6016551 RVA=0x1636020");
    }

    [Token(Token = "0x6016552")]
    [Address(RVA = "0x1636290", Offset = "0x1634C90", VA = "0x181636290")]
    private bool TryGetFavoriteQuestType(out QuestTemplate.EStatQuestType questType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016552 token=0x6016552 RVA=0x1636290");
    }
}
