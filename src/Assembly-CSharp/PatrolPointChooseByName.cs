// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200053F")]
public class PatrolPointChooseByName : PatrolPointChooserBasic
{
    [Token(Token = "0x4001D01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected IGetProfileData _data;

    [Token(Token = "0x4001D02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected string _nameId;

    [Token(Token = "0x6002749")]
    [Address(RVA = "0x1AEA5A0", Offset = "0x1AE8FA0", VA = "0x181AEA5A0")]
    public PatrolPointChooseByName(BotOwner owner, IGetProfileData data, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002749 token=0x6002749 RVA=0x1AEA5A0");
    }

    [Token(Token = "0x600274A")]
    [Address(RVA = "0x1AEA6C0", Offset = "0x1AE90C0", VA = "0x181AEA6C0", Slot = "5")]
    public override PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600274A token=0x600274A RVA=0x1AEA6C0");
    }

    [Token(Token = "0x600274B")]
    [Address(RVA = "0x1AEA770", Offset = "0x1AE9170", VA = "0x181AEA770", Slot = "7")]
    public override bool IsWaySuitableByNameId(string nameId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600274B token=0x600274B RVA=0x1AEA770");
    }

    [Token(Token = "0x600274C")]
    [Address(RVA = "0x1AEA7B0", Offset = "0x1AE91B0", VA = "0x181AEA7B0", Slot = "8")]
    protected override bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600274C token=0x600274C RVA=0x1AEA7B0");
    }

    [Token(Token = "0x600274D")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
    protected virtual string GetDebugName()
    {
        // Reimplemented token=0x0600274D nativeRVA=0x78C440.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._nameId;
    }

    [Token(Token = "0x600274E")]
    [Address(RVA = "0x1AEAEC0", Offset = "0x1AE98C0", VA = "0x181AEAEC0")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__5_0(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600274E token=0x600274E RVA=0x1AEAEC0");
    }
}
