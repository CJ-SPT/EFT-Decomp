// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042B5")]
public sealed class AchievementStatusData
{
    [Token(Token = "0x401586A")]
    [FieldOffset(Offset = "0x10")]
    public string TemplateId;

    [Token(Token = "0x401586B")]
    [FieldOffset(Offset = "0x18")]
    public int UnlockDate;

    [Token(Token = "0x401586C")]
    [FieldOffset(Offset = "0x1C")]
    public float GlobalProgressPercent;

    [Token(Token = "0x401586D")]
    [FieldOffset(Offset = "0x20")]
    public EQuestStatus Status;

    [Token(Token = "0x60194F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AchievementStatusData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F0 token=0x60194F0 RVA=0x6C2000");
    }

    [Token(Token = "0x60194F1")]
    [Address(RVA = "0x1A1DC30", Offset = "0x1A1C630", VA = "0x181A1DC30")]
    public AchievementStatusData(string tid, int unlockDate, float globalProgressPercent, EQuestStatus status = EQuestStatus.Started)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F1 token=0x60194F1 RVA=0x1A1DC30");
    }
}
