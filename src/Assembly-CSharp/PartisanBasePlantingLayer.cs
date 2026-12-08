// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000431")]
public abstract class PartisanBasePlantingLayer : BaseLogicLayer
{
    [Token(Token = "0x400158B")]
    [FieldOffset(Offset = "0x90")]
    private AvoidDangerLayer _avoidLayerToCheck;

    [Token(Token = "0x400158C")]
    [FieldOffset(Offset = "0x98")]
    protected bool _haveNoGrenades;

    [Token(Token = "0x400158D")]
    [FieldOffset(Offset = "0x9C")]
    private float PERIOD_POSSIBLE_RUN;

    [Token(Token = "0x400158E")]
    [FieldOffset(Offset = "0xA0")]
    private float SDIST_TO_RUN;

    [Token(Token = "0x400158F")]
    [FieldOffset(Offset = "0xA4")]
    private float PERIOD_MINE_PLANT_TO_RUN;

    [Token(Token = "0x4001590")]
    [FieldOffset(Offset = "0xA8")]
    protected float _lastStartRun;

    [Token(Token = "0x4001591")]
    [FieldOffset(Offset = "0xAC")]
    protected bool _lastMoveStealth;

    [Token(Token = "0x6001E27")]
    [Address(RVA = "0x157A660", Offset = "0x1579060", VA = "0x18157A660")]
    protected PartisanBasePlantingLayer(BotOwner bot, int priority, AvoidDangerLayer avoidDangerLayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E27 token=0x6001E27 RVA=0x157A660");
    }

    [Token(Token = "0x6001E28")]
    [Address(RVA = "0x157A700", Offset = "0x1579100", VA = "0x18157A700", Slot = "35")]
    protected override AICoreActionEnd EndPlantMine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E28 token=0x6001E28 RVA=0x157A700");
    }

    [Token(Token = "0x6001E29")]
    [Address(RVA = "0x157A780", Offset = "0x1579180", VA = "0x18157A780")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> MoveStealthOrRun(string info, CustomNavigationPoint target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E29 token=0x6001E29 RVA=0x157A780");
    }

    [Token(Token = "0x6001E2A")]
    [Address(RVA = "0x157A860", Offset = "0x1579260", VA = "0x18157A860", Slot = "59")]
    protected override AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E2A token=0x6001E2A RVA=0x157A860");
    }

    [Token(Token = "0x6001E2B")]
    [Address(RVA = "0x157A950", Offset = "0x1579350", VA = "0x18157A950", Slot = "58")]
    protected override AICoreActionEnd EndGoSomePointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E2B token=0x6001E2B RVA=0x157A950");
    }

    [Token(Token = "0x6001E2C")]
    [Address(RVA = "0x157AA40", Offset = "0x1579440", VA = "0x18157AA40")]
    protected bool WannaRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E2C token=0x6001E2C RVA=0x157AA40");
    }

    [Token(Token = "0x6001E2D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E2D token=0x6001E2D RVA=0xF21D40");
    }

    [Token(Token = "0x6001E2E")]
    [Address(RVA = "0x157AC10", Offset = "0x1579610", VA = "0x18157AC10")]
    protected bool CanUseCauseAvoid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E2E token=0x6001E2E RVA=0x157AC10");
    }
}
