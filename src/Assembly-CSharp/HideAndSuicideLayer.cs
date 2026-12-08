// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x2000452")]
public class HideAndSuicideLayer : AbstractSectantLayerFight
{
    [Token(Token = "0x4001682")]
    private const float DIST_TO_SUCIDE = 10f;

    [Token(Token = "0x4001683")]
    [FieldOffset(Offset = "0x90")]
    private bool _doGrenade;

    [Token(Token = "0x4001684")]
    [FieldOffset(Offset = "0x94")]
    private float _suicidePeriod;

    [Token(Token = "0x4001685")]
    [FieldOffset(Offset = "0x98")]
    private bool _isInside;

    [Token(Token = "0x6001FD7")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public HideAndSuicideLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD7 token=0x6001FD7 RVA=0xF206C0");
    }

    [Token(Token = "0x6001FD8")]
    [Address(RVA = "0x188EAA0", Offset = "0x188D4A0", VA = "0x18188EAA0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD8 token=0x6001FD8 RVA=0x188EAA0");
    }

    [Token(Token = "0x6001FD9")]
    [Address(RVA = "0x72C1D0", Offset = "0x72ABD0", VA = "0x18072C1D0")]
    public void SetInside(bool isInside)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD9 token=0x6001FD9 RVA=0x72C1D0");
    }

    [Token(Token = "0x6001FDA")]
    [Address(RVA = "0x188EB50", Offset = "0x188D550", VA = "0x18188EB50", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDA token=0x6001FDA RVA=0x188EB50");
    }

    [Token(Token = "0x6001FDB")]
    [Address(RVA = "0x188ED50", Offset = "0x188D750", VA = "0x18188ED50", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDB token=0x6001FDB RVA=0x188ED50");
    }

    [Token(Token = "0x6001FDC")]
    [Address(RVA = "0x188EDE0", Offset = "0x188D7E0", VA = "0x18188EDE0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDC token=0x6001FDC RVA=0x188EDE0");
    }

    [Token(Token = "0x6001FDD")]
    [Address(RVA = "0x188EE20", Offset = "0x188D820", VA = "0x18188EE20", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDD token=0x6001FDD RVA=0x188EE20");
    }

    [Token(Token = "0x6001FDE")]
    [Address(RVA = "0x188EFE0", Offset = "0x188D9E0", VA = "0x18188EFE0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDE token=0x6001FDE RVA=0x188EFE0");
    }

    [Token(Token = "0x6001FDF")]
    [Address(RVA = "0x188F040", Offset = "0x188DA40", VA = "0x18188F040", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FDF token=0x6001FDF RVA=0x188F040");
    }

    [Token(Token = "0x6001FE0")]
    [Address(RVA = "0x188F180", Offset = "0x188DB80", VA = "0x18188F180")]
    private bool ShallDoSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE0 token=0x6001FE0 RVA=0x188F180");
    }

    [Token(Token = "0x6001FE1")]
    [Address(RVA = "0x188F290", Offset = "0x188DC90", VA = "0x18188F290")]
    private bool CanDoSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE1 token=0x6001FE1 RVA=0x188F290");
    }

    [Token(Token = "0x6001FE2")]
    [Address(RVA = "0x188F2F0", Offset = "0x188DCF0", VA = "0x18188F2F0")]
    private void BeingHitAction(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE2 token=0x6001FE2 RVA=0x188F2F0");
    }

    [Token(Token = "0x6001FE3")]
    [Address(RVA = "0x188F3B0", Offset = "0x188DDB0", VA = "0x18188F3B0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE3 token=0x6001FE3 RVA=0x188F3B0");
    }
}
