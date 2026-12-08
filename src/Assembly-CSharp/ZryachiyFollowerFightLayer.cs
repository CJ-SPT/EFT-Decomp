// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x200047F")]
public class ZryachiyFollowerFightLayer : ZryachiyAbstractLayer
{
    [Token(Token = "0x40017C8")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastTimeHitTarget;

    [Token(Token = "0x40017C9")]
    [FieldOffset(Offset = "0xB4")]
    private bool _doNoHitTransition;

    [Token(Token = "0x40017CA")]
    [FieldOffset(Offset = "0xB5")]
    private bool _comeToClose;

    [Token(Token = "0x17000588")]
    private float _lastTimeShootTarget
    {
        [Token(Token = "0x60021DC")]
        [Address(RVA = "0x1A39C00", Offset = "0x1A38600", VA = "0x181A39C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DC token=0x60021DC RVA=0x1A39C00"); }
    }

    [Token(Token = "0x60021DD")]
    [Address(RVA = "0x1A3BFB0", Offset = "0x1A3A9B0", VA = "0x181A3BFB0")]
    public ZryachiyFollowerFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DD token=0x60021DD RVA=0x1A3BFB0");
    }

    [Token(Token = "0x60021DE")]
    [Address(RVA = "0x1A3C0D0", Offset = "0x1A3AAD0", VA = "0x181A3C0D0")]
    private void OnHitTarget(IPlayer arg1, DamageInfo arg2, EBodyPart arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DE token=0x60021DE RVA=0x1A3C0D0");
    }

    [Token(Token = "0x60021DF")]
    [Address(RVA = "0x1A3C130", Offset = "0x1A3AB30", VA = "0x181A3C130")]
    private void OnKillTarget(string arg1, DamageInfo arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DF token=0x60021DF RVA=0x1A3C130");
    }

    [Token(Token = "0x60021E0")]
    [Address(RVA = "0x1A3C180", Offset = "0x1A3AB80", VA = "0x181A3C180", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E0 token=0x60021E0 RVA=0x1A3C180");
    }

    [Token(Token = "0x60021E1")]
    [Address(RVA = "0x1A3C2A0", Offset = "0x1A3ACA0", VA = "0x181A3C2A0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E1 token=0x60021E1 RVA=0x1A3C2A0");
    }

    [Token(Token = "0x60021E2")]
    [Address(RVA = "0x1A3C330", Offset = "0x1A3AD30", VA = "0x181A3C330", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E2 token=0x60021E2 RVA=0x1A3C330");
    }

    [Token(Token = "0x60021E3")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E3 token=0x60021E3 RVA=0xF29F60");
    }

    [Token(Token = "0x60021E4")]
    [Address(RVA = "0x1A3C4E0", Offset = "0x1A3AEE0", VA = "0x181A3C4E0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E4 token=0x60021E4 RVA=0x1A3C4E0");
    }

    [Token(Token = "0x60021E5")]
    [Address(RVA = "0x1A3C520", Offset = "0x1A3AF20", VA = "0x181A3C520", Slot = "39")]
    protected override AICoreActionEnd EndCrawlNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E5 token=0x60021E5 RVA=0x1A3C520");
    }

    [Token(Token = "0x60021E6")]
    [Address(RVA = "0x1A3C620", Offset = "0x1A3B020", VA = "0x181A3C620", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E6 token=0x60021E6 RVA=0x1A3C620");
    }

    [Token(Token = "0x60021E7")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E7 token=0x60021E7 RVA=0x1254FC0");
    }
}
