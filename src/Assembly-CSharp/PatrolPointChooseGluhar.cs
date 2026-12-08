// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.MovingPlatforms;
using Il2CppDummyDll;

[Token(Token = "0x2000540")]
public class PatrolPointChooseGluhar : PatrolPointChooseByName
{
    [Token(Token = "0x4001D03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly string _nameAlt;

    [Token(Token = "0x4001D04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _alternativeMode;

    [Token(Token = "0x4001D05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly IBossToFollow _bossToFollow;

    [Token(Token = "0x600274F")]
    [Address(RVA = "0x1AEAFE0", Offset = "0x1AE99E0", VA = "0x181AEAFE0")]
    public PatrolPointChooseGluhar(BotOwner owner, IGetProfileData data, string name, string nameAlt, IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600274F token=0x600274F RVA=0x1AEAFE0");
    }

    [Token(Token = "0x6002750")]
    [Address(RVA = "0x1AEB350", Offset = "0x1AE9D50", VA = "0x181AEB350", Slot = "5")]
    public override PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002750 token=0x6002750 RVA=0x1AEB350");
    }

    [Token(Token = "0x6002751")]
    [Address(RVA = "0x1AEB510", Offset = "0x1AE9F10", VA = "0x181AEB510", Slot = "7")]
    public override bool IsWaySuitableByNameId(string nameId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002751 token=0x6002751 RVA=0x1AEB510");
    }

    [Token(Token = "0x6002752")]
    [Address(RVA = "0x1AEB560", Offset = "0x1AE9F60", VA = "0x181AEB560", Slot = "8")]
    protected override bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002752 token=0x6002752 RVA=0x1AEB560");
    }

    [Token(Token = "0x6002753")]
    [Address(RVA = "0x1AEB8E0", Offset = "0x1AEA2E0", VA = "0x181AEB8E0", Slot = "10")]
    protected override string GetDebugName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002753 token=0x6002753 RVA=0x1AEB8E0");
    }

    [Token(Token = "0x6002754")]
    [Address(RVA = "0x1AEB8F0", Offset = "0x1AEA2F0", VA = "0x181AEB8F0", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002754 token=0x6002754 RVA=0x1AEB8F0");
    }

    [Token(Token = "0x6002755")]
    [Address(RVA = "0x1AEB9C0", Offset = "0x1AEA3C0", VA = "0x181AEB9C0")]
    private PatrolPointContainer FindClosestToBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002755 token=0x6002755 RVA=0x1AEB9C0");
    }

    [Token(Token = "0x6002756")]
    [Address(RVA = "0x1AEBD00", Offset = "0x1AEA700", VA = "0x181AEBD00")]
    private PatrolPointContainer ClosestAtCurrentWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002756 token=0x6002756 RVA=0x1AEBD00");
    }

    [Token(Token = "0x6002757")]
    [Address(RVA = "0x1AEC330", Offset = "0x1AEAD30", VA = "0x181AEC330")]
    private void OnTrainCome(Locomotive.ETravelState obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002757 token=0x6002757 RVA=0x1AEC330");
    }

    [Token(Token = "0x6002758")]
    [Address(RVA = "0x1AEC390", Offset = "0x1AEAD90", VA = "0x181AEC390")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__6_0(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002758 token=0x6002758 RVA=0x1AEC390");
    }
}
