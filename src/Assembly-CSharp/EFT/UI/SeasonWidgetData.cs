// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.SeasonalRewards;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003771")]
public readonly struct SeasonWidgetData
{
    [Token(Token = "0x4011CCC")]
    [FieldOffset(Offset = "0x0")]
    public readonly int BattlePassCompleted;

    [Token(Token = "0x4011CCD")]
    [FieldOffset(Offset = "0x4")]
    public readonly int BattlePassTotal;

    [Token(Token = "0x4011CCE")]
    [FieldOffset(Offset = "0x8")]
    public readonly int AvailableSeasonalRewards;

    [Token(Token = "0x60153F0")]
    [Address(RVA = "0x149F2A0", Offset = "0x149DCA0", VA = "0x18149F2A0")]
    private SeasonWidgetData(int battlePassCompleted, int battlePassTotal, int availableSeasonalRewards)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F0 token=0x60153F0 RVA=0x149F2A0");
    }

    [Token(Token = "0x60153F1")]
    [Address(RVA = "0x149F2B0", Offset = "0x149DCB0", VA = "0x18149F2B0")]
    public static SeasonWidgetData From(Profile profile, SeasonalRewardController seasonalRewardController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F1 token=0x60153F1 RVA=0x149F2B0");
    }

    [Token(Token = "0x60153F2")]
    [Address(RVA = "0x149F820", Offset = "0x149E220", VA = "0x18149F820")]
    public static SeasonWidgetData From(OtherPlayerProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F2 token=0x60153F2 RVA=0x149F820");
    }
}
