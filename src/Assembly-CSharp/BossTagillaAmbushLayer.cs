// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200045F")]
public class BossTagillaAmbushLayer : BossTagillaAbstractLayer
{
    [Token(Token = "0x400171D")]
    private const float NEAR_SAVAGE_SQR_DIST = 10000f;

    [Token(Token = "0x400171E")]
    private const float SAVAGE_CHECK_PERIOD = 4f;

    [Token(Token = "0x400171F")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastSavageCheckTime;

    [Token(Token = "0x4001720")]
    [FieldOffset(Offset = "0xB4")]
    private bool _haveNearSavageTarget;

    [Token(Token = "0x4001721")]
    [FieldOffset(Offset = "0xB8")]
    private float _periodRecheck;

    [Token(Token = "0x4001722")]
    [FieldOffset(Offset = "0xBC")]
    private float _loseEnemyTime;

    [Token(Token = "0x60020A2")]
    [Address(RVA = "0x18A3EB0", Offset = "0x18A28B0", VA = "0x1818A3EB0")]
    public BossTagillaAmbushLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A2 token=0x60020A2 RVA=0x18A3EB0");
    }

    [Token(Token = "0x60020A3")]
    [Address(RVA = "0x18A3ED0", Offset = "0x18A28D0", VA = "0x1818A3ED0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A3 token=0x60020A3 RVA=0x18A3ED0");
    }

    [Token(Token = "0x60020A4")]
    [Address(RVA = "0x18A3F10", Offset = "0x18A2910", VA = "0x1818A3F10", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A4 token=0x60020A4 RVA=0x18A3F10");
    }

    [Token(Token = "0x60020A5")]
    [Address(RVA = "0x18A4460", Offset = "0x18A2E60", VA = "0x1818A4460")]
    private void TryRecheckAmbushPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A5 token=0x60020A5 RVA=0x18A4460");
    }

    [Token(Token = "0x60020A6")]
    [Address(RVA = "0x18A4670", Offset = "0x18A3070", VA = "0x1818A4670")]
    private bool HaveAmbush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A6 token=0x60020A6 RVA=0x18A4670");
    }

    [Token(Token = "0x60020A7")]
    [Address(RVA = "0x18A46A0", Offset = "0x18A30A0", VA = "0x1818A46A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A7 token=0x60020A7 RVA=0x18A46A0");
    }

    [Token(Token = "0x60020A8")]
    [Address(RVA = "0x18A4C40", Offset = "0x18A3640", VA = "0x1818A4C40", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A8 token=0x60020A8 RVA=0x18A4C40");
    }

    [Token(Token = "0x60020A9")]
    [Address(RVA = "0x18A5070", Offset = "0x18A3A70", VA = "0x1818A5070", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A9 token=0x60020A9 RVA=0x18A5070");
    }

    [Token(Token = "0x60020AA")]
    [Address(RVA = "0x18A5290", Offset = "0x18A3C90", VA = "0x1818A5290", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AA token=0x60020AA RVA=0x18A5290");
    }

    [Token(Token = "0x60020AB")]
    [Address(RVA = "0x18A5570", Offset = "0x18A3F70", VA = "0x1818A5570")]
    [CompilerGenerated]
    private void _003CTryRecheckAmbushPeriod_003Eb__9_0(CustomNavigationPoint navigationPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AB token=0x60020AB RVA=0x18A5570");
    }
}
