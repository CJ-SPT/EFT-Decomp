// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000467")]
public class TestSecondLayer : BaseLogicLayer
{
    [Token(Token = "0x400176B")]
    [FieldOffset(Offset = "0x90")]
    private bool _run;

    [Token(Token = "0x400176C")]
    [FieldOffset(Offset = "0x91")]
    private bool _test;

    [Token(Token = "0x6002110")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public TestSecondLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002110 token=0x6002110 RVA=0xF206C0");
    }

    [Token(Token = "0x6002111")]
    [Address(RVA = "0x1A28780", Offset = "0x1A27180", VA = "0x181A28780", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002111 token=0x6002111 RVA=0x1A28780");
    }

    [Token(Token = "0x6002112")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002112 token=0x6002112 RVA=0x1254FC0");
    }

    [Token(Token = "0x6002113")]
    [Address(RVA = "0x13E05C0", Offset = "0x13DEFC0", VA = "0x1813E05C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002113 token=0x6002113 RVA=0x13E05C0");
    }

    [Token(Token = "0x6002114")]
    [Address(RVA = "0xF300D0", Offset = "0xF2EAD0", VA = "0x180F300D0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002114 token=0x6002114 RVA=0xF300D0");
    }

    [Token(Token = "0x6002115")]
    [Address(RVA = "0x1A28800", Offset = "0x1A27200", VA = "0x181A28800", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002115 token=0x6002115 RVA=0x1A28800");
    }

    [Token(Token = "0x6002116")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06002116 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6002117")]
    [Address(RVA = "0x1A28D40", Offset = "0x1A27740", VA = "0x181A28D40", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002117 token=0x6002117 RVA=0x1A28D40");
    }
}
