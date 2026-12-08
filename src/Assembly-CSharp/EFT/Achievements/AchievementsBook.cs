// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042B8")]
public sealed class AchievementsBook : ConditionalBook<Achievement>, IDisposable
{
    [Token(Token = "0x20042B9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4015883")]
        [FieldOffset(Offset = "0x10")]
        public AchievementTemplate template;

        [Token(Token = "0x601951B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951B token=0x601951B RVA=0x6C2000");
        }

        [Token(Token = "0x601951C")]
        [Address(RVA = "0x1A1F410", Offset = "0x1A1DE10", VA = "0x181A1F410")]
        internal bool _003CCreateAchievement_003Eb__0(KeyValuePair<MongoID, int> s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951C token=0x601951C RVA=0x1A1F410");
        }
    }

    [Token(Token = "0x20042BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4015884")]
        [FieldOffset(Offset = "0x10")]
        public AchievementTemplate template;

        [Token(Token = "0x601951D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951D token=0x601951D RVA=0x6C2000");
        }

        [Token(Token = "0x601951E")]
        [Address(RVA = "0x1A1F510", Offset = "0x1A1DF10", VA = "0x181A1F510")]
        internal bool _003CTryCreateAchievement_003Eb__0(Achievement existingAchievement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951E token=0x601951E RVA=0x1A1F510");
        }
    }

    [Token(Token = "0x20042BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4015885")]
        [FieldOffset(Offset = "0x10")]
        public AchievementsBook _003C_003E4__this;

        [Token(Token = "0x4015886")]
        [FieldOffset(Offset = "0x18")]
        public int i;

        [Token(Token = "0x4015887")]
        [FieldOffset(Offset = "0x20")]
        public Func<AchievementTemplate, bool> _003C_003E9__0;

        [Token(Token = "0x601951F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951F token=0x601951F RVA=0x6C2000");
        }

        [Token(Token = "0x6019520")]
        [Address(RVA = "0x1A1F580", Offset = "0x1A1DF80", VA = "0x181A1F580")]
        internal bool _003CRemoveConditionalsWithoutTemplate_003Eb__0(AchievementTemplate x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019520 token=0x6019520 RVA=0x1A1F580");
        }
    }

    [Token(Token = "0x4015881")]
    [FieldOffset(Offset = "0x88")]
    private readonly Dictionary<MongoID, int> _completedStatuses;

    [Token(Token = "0x4015882")]
    [FieldOffset(Offset = "0x90")]
    private readonly Dictionary<MongoID, float> _globalProgressData;

    [Token(Token = "0x6019513")]
    [Address(RVA = "0x1A1E4D0", Offset = "0x1A1CED0", VA = "0x181A1E4D0")]
    public AchievementsBook(
        string profileId,
        EPlayerSide profileGroup,
        Dictionary<MongoID, int> achievementsData,
        Dictionary<MongoID, float> globalProgressData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019513 token=0x6019513 RVA=0x1A1E4D0");
    }

    [Token(Token = "0x6019514")]
    [Address(RVA = "0x1A1E600", Offset = "0x1A1D000", VA = "0x181A1E600")]
    private void CreateAchievement(AchievementTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019514 token=0x6019514 RVA=0x1A1E600");
    }

    [Token(Token = "0x6019515")]
    [Address(RVA = "0x1A1E7E0", Offset = "0x1A1D1E0", VA = "0x181A1E7E0", Slot = "33")]
    public override void LoadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019515 token=0x6019515 RVA=0x1A1E7E0");
    }

    [Token(Token = "0x6019516")]
    [Address(RVA = "0x1A1EB70", Offset = "0x1A1D570", VA = "0x181A1EB70")]
    private AchievementStatusData CreateStatus(int unlockDate, AchievementTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019516 token=0x6019516 RVA=0x1A1EB70");
    }

    [Token(Token = "0x6019517")]
    [Address(RVA = "0x1A1EE60", Offset = "0x1A1D860", VA = "0x181A1EE60")]
    private void TryCreateAchievement(AchievementTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019517 token=0x6019517 RVA=0x1A1EE60");
    }

    [Token(Token = "0x6019518")]
    [Address(RVA = "0x1A1EF90", Offset = "0x1A1D990", VA = "0x181A1EF90")]
    private Achievement CreateAchievement(
        AchievementTemplate template,
        AchievementStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019518 token=0x6019518 RVA=0x1A1EF90");
    }

    [Token(Token = "0x6019519")]
    [Address(RVA = "0x1A1F010", Offset = "0x1A1DA10", VA = "0x181A1F010", Slot = "34")]
    public override void RemoveConditionalsWithoutTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019519 token=0x6019519 RVA=0x1A1F010");
    }

    [Token(Token = "0x601951A")]
    [Address(RVA = "0x1A1F230", Offset = "0x1A1DC30", VA = "0x181A1F230", Slot = "35")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601951A token=0x601951A RVA=0x1A1F230");
    }
}
