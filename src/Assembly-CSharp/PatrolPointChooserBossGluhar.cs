// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.MovingPlatforms;
using Il2CppDummyDll;

[Token(Token = "0x2000549")]
public class PatrolPointChooserBossGluhar : PatrolPointChooserBasic
{
    [Token(Token = "0x4001D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly string _nameAlt;

    [Token(Token = "0x4001D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly string _name;

    [Token(Token = "0x4001D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly IGetProfileData _data;

    [Token(Token = "0x4001D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _alternativeMode;

    [Token(Token = "0x6002787")]
    [Address(RVA = "0x1AF1E50", Offset = "0x1AF0850", VA = "0x181AF1E50")]
    public PatrolPointChooserBossGluhar(BotOwner owner, IGetProfileData data, string name, string nameAlt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002787 token=0x6002787 RVA=0x1AF1E50");
    }

    [Token(Token = "0x6002788")]
    [Address(RVA = "0x1AF2050", Offset = "0x1AF0A50", VA = "0x181AF2050", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002788 token=0x6002788 RVA=0x1AF2050");
    }

    [Token(Token = "0x6002789")]
    [Address(RVA = "0x1AF2120", Offset = "0x1AF0B20", VA = "0x181AF2120", Slot = "5")]
    public override PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002789 token=0x6002789 RVA=0x1AF2120");
    }

    [Token(Token = "0x600278A")]
    [Address(RVA = "0x1AF28C0", Offset = "0x1AF12C0", VA = "0x181AF28C0", Slot = "7")]
    public override bool IsWaySuitableByNameId(string nameTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600278A token=0x600278A RVA=0x1AF28C0");
    }

    [Token(Token = "0x600278B")]
    [Address(RVA = "0x1AF2910", Offset = "0x1AF1310", VA = "0x181AF2910", Slot = "8")]
    protected override bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600278B token=0x600278B RVA=0x1AF2910");
    }

    [Token(Token = "0x600278C")]
    [Address(RVA = "0x1AEC330", Offset = "0x1AEAD30", VA = "0x181AEC330")]
    private void OnTrainCome(Locomotive.ETravelState obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600278C token=0x600278C RVA=0x1AEC330");
    }

    [Token(Token = "0x600278D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void DebugEditorPatrolsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600278D token=0x600278D RVA=0x6C2000");
    }

    [Token(Token = "0x600278E")]
    [Address(RVA = "0x1AF2E10", Offset = "0x1AF1810", VA = "0x181AF2E10")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__8_0(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600278E token=0x600278E RVA=0x1AF2E10");
    }
}
