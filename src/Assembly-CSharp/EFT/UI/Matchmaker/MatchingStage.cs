// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E87")]
public static class MatchingStage
{
    [Token(Token = "0x4014388")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EMatchingStageGroup, EMatchingStage[]> _groupStages;

    [Token(Token = "0x4014389")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<EMatchingStage> _chaoticServerStages;

    [Token(Token = "0x401438A")]
    [FieldOffset(Offset = "0x10")]
    private static readonly List<EMatchingStageGroup> _unskippableStageGroups;

    [Token(Token = "0x17003C0E")]
    public static int GroupsCount
    {
        [Token(Token = "0x6017CBC")]
        [Address(RVA = "0x181FD50", Offset = "0x181E750", VA = "0x18181FD50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBC token=0x6017CBC RVA=0x181FD50"); }
    }

    [Token(Token = "0x6017CBD")]
    [Address(RVA = "0x181FE70", Offset = "0x181E870", VA = "0x18181FE70")]
    public static string GetStageLocaleKey(EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBD token=0x6017CBD RVA=0x181FE70");
    }

    [Token(Token = "0x6017CBE")]
    [Address(RVA = "0x181FF10", Offset = "0x181E910", VA = "0x18181FF10")]
    public static bool IsServerStage(EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBE token=0x6017CBE RVA=0x181FF10");
    }

    [Token(Token = "0x6017CBF")]
    [Address(RVA = "0x181FFE0", Offset = "0x181E9E0", VA = "0x18181FFE0")]
    public static bool IsUnskippableStageGroup(EMatchingStageGroup stageGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBF token=0x6017CBF RVA=0x181FFE0");
    }

    [Token(Token = "0x6017CC0")]
    [Address(RVA = "0x18200B0", Offset = "0x181EAB0", VA = "0x1818200B0")]
    public static EMatchingStageGroup? GetGroup(EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC0 token=0x6017CC0 RVA=0x18200B0");
    }

    [Token(Token = "0x6017CC1")]
    [Address(RVA = "0x18203B0", Offset = "0x181EDB0", VA = "0x1818203B0")]
    public static EMatchingStageGroup[] GetGroupsBetween(EMatchingStageGroup startGroup, EMatchingStageGroup endGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC1 token=0x6017CC1 RVA=0x18203B0");
    }

    [Token(Token = "0x6017CC2")]
    [Address(RVA = "0x18206D0", Offset = "0x181F0D0", VA = "0x1818206D0")]
    public static bool IsLastStageInGroup(EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC2 token=0x6017CC2 RVA=0x18206D0");
    }

    [Token(Token = "0x6017CC3")]
    [Address(RVA = "0x18207D0", Offset = "0x181F1D0", VA = "0x1818207D0")]
    public static EMatchingStage ConvertInitLevelProgressToMatchingStage(InitLevelProgress pr, bool isLoot = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC3 token=0x6017CC3 RVA=0x18207D0");
    }

    [Token(Token = "0x6017CC4")]
    [Address(RVA = "0x1820860", Offset = "0x181F260", VA = "0x181820860")]
    static MatchingStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC4 token=0x6017CC4 RVA=0x1820860");
    }
}
