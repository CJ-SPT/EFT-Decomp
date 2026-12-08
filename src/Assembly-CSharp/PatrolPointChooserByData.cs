// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200054B")]
public class PatrolPointChooserByData : PatrolPointChooserBasic
{
    [Token(Token = "0x4001D1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IGetProfileData _data;

    [Token(Token = "0x6002795")]
    [Address(RVA = "0x1AF3780", Offset = "0x1AF2180", VA = "0x181AF3780")]
    public PatrolPointChooserByData(BotOwner owner, IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002795 token=0x6002795 RVA=0x1AF3780");
    }

    [Token(Token = "0x6002796")]
    [Address(RVA = "0x1AF37F0", Offset = "0x1AF21F0", VA = "0x181AF37F0", Slot = "5")]
    public override PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002796 token=0x6002796 RVA=0x1AF37F0");
    }

    [Token(Token = "0x6002797")]
    [Address(RVA = "0x1AF38A0", Offset = "0x1AF22A0", VA = "0x181AF38A0", Slot = "8")]
    protected override bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002797 token=0x6002797 RVA=0x1AF38A0");
    }

    [Token(Token = "0x6002798")]
    [Address(RVA = "0x1AF3BA0", Offset = "0x1AF25A0", VA = "0x181AF3BA0")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__3_0(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002798 token=0x6002798 RVA=0x1AF3BA0");
    }
}
