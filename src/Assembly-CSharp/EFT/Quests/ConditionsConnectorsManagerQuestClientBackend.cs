// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004290")]
public sealed class ConditionsConnectorsManagerQuestClientBackend : ConditionsConnectorsManagerClientBackend<Quest>
{
    [Serializable]
    [Token(Token = "0x2004291")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40157E7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40157E8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ConditionProgressChecker, double> _003C_003E9__5_0;

        [Token(Token = "0x601944C")]
        [Address(RVA = "0x1A0D450", Offset = "0x1A0BE50", VA = "0x181A0D450")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944C token=0x601944C RVA=0x1A0D450");
        }

        [Token(Token = "0x601944D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944D token=0x601944D RVA=0x6C2000");
        }

        [Token(Token = "0x601944E")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
        internal double _003CConnectConditionAchievement_003Eb__5_0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944E token=0x601944E RVA=0x7D5FC0");
        }
    }

    [Token(Token = "0x2004292")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x40157E9")]
        [FieldOffset(Offset = "0x10")]
        public Achievement achievement;

        [Token(Token = "0x40157EA")]
        [FieldOffset(Offset = "0x18")]
        public ConditionsConnectorsManagerQuestClientBackend _003C_003E4__this;

        [Token(Token = "0x40157EB")]
        [FieldOffset(Offset = "0x20")]
        public Quest conditional;

        [Token(Token = "0x40157EC")]
        [FieldOffset(Offset = "0x28")]
        public EQuestStatus status;

        [Token(Token = "0x40157ED")]
        [FieldOffset(Offset = "0x30")]
        public ConditionAchievementUnlocked condition;

        [Token(Token = "0x601944F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944F token=0x601944F RVA=0x6C2000");
        }

        [Token(Token = "0x6019450")]
        [Address(RVA = "0x1A0D4F0", Offset = "0x1A0BEF0", VA = "0x181A0D4F0")]
        internal void _003CConnectConditionAchievement_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019450 token=0x6019450 RVA=0x1A0D4F0");
        }

        [Token(Token = "0x6019451")]
        [Address(RVA = "0x1A0D5A0", Offset = "0x1A0BFA0", VA = "0x181A0D5A0")]
        internal void _003CConnectConditionAchievement_003Eg__OnQuestStatusChanged_007C2(Achievement _, bool __)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019451 token=0x6019451 RVA=0x1A0D5A0");
        }

        [Token(Token = "0x6019452")]
        [Address(RVA = "0x1A0D610", Offset = "0x1A0C010", VA = "0x181A0D610")]
        internal double _003CConnectConditionAchievement_003Eg__ConditionValueChangedGetter_007C3(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019452 token=0x6019452 RVA=0x1A0D610");
        }
    }

    [Token(Token = "0x40157E6")]
    [FieldOffset(Offset = "0x50")]
    private readonly AchievementsBook _achievementsBook;

    [Token(Token = "0x6019447")]
    [Address(RVA = "0x1A0C850", Offset = "0x1A0B250", VA = "0x181A0C850")]
    public ConditionsConnectorsManagerQuestClientBackend(
        Profile profile,
        InventoryController inventoryController,
        QuestBook conditionalBook,
        AchievementsBook achievementsBook,
        IQuestSession session,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019447 token=0x6019447 RVA=0x1A0C850");
    }

    [Token(Token = "0x6019448")]
    [Address(RVA = "0x1A0C930", Offset = "0x1A0B330", VA = "0x181A0C930", Slot = "6")]
    protected override void InvokeConditionsConnector(Quest conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019448 token=0x6019448 RVA=0x1A0C930");
    }

    [Token(Token = "0x6019449")]
    [Address(RVA = "0x1A0CB40", Offset = "0x1A0B540", VA = "0x181A0CB40", Slot = "8")]
    protected override int GetItemsForConditionCount(Inventory inventory, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019449 token=0x6019449 RVA=0x1A0CB40");
    }

    [Token(Token = "0x601944A")]
    [Address(RVA = "0x1A0CD80", Offset = "0x1A0B780", VA = "0x181A0CD80", Slot = "7")]
    protected override int GetFindItemConditionCount(Quest quest, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944A token=0x601944A RVA=0x1A0CD80");
    }

    [Token(Token = "0x601944B")]
    [Address(RVA = "0x1A0CE60", Offset = "0x1A0B860", VA = "0x181A0CE60")]
    private void ConnectConditionAchievement(Quest conditional, EQuestStatus status, ConditionAchievementUnlocked condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601944B token=0x601944B RVA=0x1A0CE60");
    }
}
