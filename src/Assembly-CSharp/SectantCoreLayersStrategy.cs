// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004C3")]
public abstract class SectantCoreLayersStrategy : StrategyLayersWithCorePositions
{
    [Token(Token = "0x17000590")]
    public abstract BotOwner Bot
    {
        [Token(Token = "0x6002334")]
        get;
    }

    [Token(Token = "0x6002335")]
    [Address(RVA = "0x1A80820", Offset = "0x1A7F220", VA = "0x181A80820")]
    protected SectantCoreLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002335 token=0x6002335 RVA=0x1A80820");
    }

    [Token(Token = "0x6002336")]
    public abstract void SetBoss(BossSectantPriest sectantPriest);

    [Token(Token = "0x6002337")]
    public abstract void SetAttackWithDelay(float minDelayToSupportSec);

    [Token(Token = "0x6002338")]
    public abstract bool IsCurShootAndRun();

    [Token(Token = "0x6002339")]
    public abstract bool TryChangeToMelee();
}
