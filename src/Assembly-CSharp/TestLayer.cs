// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000466")]
public class TestLayer : BaseLogicLayer
{
    [Token(Token = "0x4001769")]
    [FieldOffset(Offset = "0x90")]
    private bool _run;

    [Token(Token = "0x400176A")]
    [FieldOffset(Offset = "0x91")]
    private bool _test;

    [Token(Token = "0x6002108")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public TestLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002108 token=0x6002108 RVA=0xF206C0");
    }

    [Token(Token = "0x6002109")]
    [Address(RVA = "0x1A28180", Offset = "0x1A26B80", VA = "0x181A28180", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002109 token=0x6002109 RVA=0x1A28180");
    }

    [Token(Token = "0x600210A")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600210A token=0x600210A RVA=0x1254FC0");
    }

    [Token(Token = "0x600210B")]
    [Address(RVA = "0x13E05C0", Offset = "0x13DEFC0", VA = "0x1813E05C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600210B token=0x600210B RVA=0x13E05C0");
    }

    [Token(Token = "0x600210C")]
    [Address(RVA = "0xF300D0", Offset = "0xF2EAD0", VA = "0x180F300D0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600210C token=0x600210C RVA=0xF300D0");
    }

    [Token(Token = "0x600210D")]
    [Address(RVA = "0x1A28200", Offset = "0x1A26C00", VA = "0x181A28200", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600210D token=0x600210D RVA=0x1A28200");
    }

    [Token(Token = "0x600210E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x0600210E nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600210F")]
    [Address(RVA = "0x1A28740", Offset = "0x1A27140", VA = "0x181A28740", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600210F token=0x600210F RVA=0x1A28740");
    }
}
