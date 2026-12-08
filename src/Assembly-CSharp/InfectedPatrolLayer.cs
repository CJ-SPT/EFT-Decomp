// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000410")]
public class InfectedPatrolLayer : BaseLogicLayer
{
    [Token(Token = "0x4001508")]
    [FieldOffset(Offset = "0x90")]
    private CustomNavigationPoint _cachedTargetPoint;

    [Token(Token = "0x4001509")]
    [FieldOffset(Offset = "0x98")]
    private float _talk;

    [Token(Token = "0x6001CCB")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public InfectedPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCB token=0x6001CCB RVA=0xF206C0");
    }

    [Token(Token = "0x6001CCC")]
    [Address(RVA = "0x13EB4A0", Offset = "0x13E9EA0", VA = "0x1813EB4A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCC token=0x6001CCC RVA=0x13EB4A0");
    }

    [Token(Token = "0x6001CCD")]
    [Address(RVA = "0x13EB630", Offset = "0x13EA030", VA = "0x1813EB630", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCD token=0x6001CCD RVA=0x13EB630");
    }

    [Token(Token = "0x6001CCE")]
    [Address(RVA = "0x13EB780", Offset = "0x13EA180", VA = "0x1813EB780", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCE token=0x6001CCE RVA=0x13EB780");
    }

    [Token(Token = "0x6001CCF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCF token=0x6001CCF RVA=0xF21D40");
    }

    [Token(Token = "0x6001CD0")]
    [Address(RVA = "0x13EB900", Offset = "0x13EA300", VA = "0x1813EB900", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CD0 token=0x6001CD0 RVA=0x13EB900");
    }

    [Token(Token = "0x6001CD1")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001CD1 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001CD2")]
    [Address(RVA = "0x13EBD80", Offset = "0x13EA780", VA = "0x1813EBD80", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CD2 token=0x6001CD2 RVA=0x13EBD80");
    }
}
