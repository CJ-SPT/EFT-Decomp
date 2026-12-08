// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200042D")]
public class MarksmanEnemyLayer : WithCutDistLayer
{
    [Token(Token = "0x4001585")]
    [FieldOffset(Offset = "0xA8")]
    private float _nextCheckShoot;

    [Token(Token = "0x4001586")]
    [FieldOffset(Offset = "0xAC")]
    private bool _canLay;

    [Token(Token = "0x17000569")]
    private bool EnemyCanHit
    {
        [Token(Token = "0x6001E05")]
        [Address(RVA = "0x1578980", Offset = "0x1577380", VA = "0x181578980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E05 token=0x6001E05 RVA=0x1578980"); }
    }

    [Token(Token = "0x6001E06")]
    [Address(RVA = "0x1578A00", Offset = "0x1577400", VA = "0x181578A00")]
    public MarksmanEnemyLayer(BotOwner bot, int priority, bool canLay = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E06 token=0x6001E06 RVA=0x1578A00");
    }

    [Token(Token = "0x6001E07")]
    [Address(RVA = "0x1578A40", Offset = "0x1577440", VA = "0x181578A40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E07 token=0x6001E07 RVA=0x1578A40");
    }

    [Token(Token = "0x6001E08")]
    [Address(RVA = "0x1578AB0", Offset = "0x15774B0", VA = "0x181578AB0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E08 token=0x6001E08 RVA=0x1578AB0");
    }

    [Token(Token = "0x6001E09")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E09 token=0x6001E09 RVA=0xF29F60");
    }

    [Token(Token = "0x6001E0A")]
    [Address(RVA = "0x1578DC0", Offset = "0x15777C0", VA = "0x181578DC0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E0A token=0x6001E0A RVA=0x1578DC0");
    }

    [Token(Token = "0x6001E0B")]
    [Address(RVA = "0x10AA080", Offset = "0x10A8A80", VA = "0x1810AA080", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E0B token=0x6001E0B RVA=0x10AA080");
    }

    [Token(Token = "0x6001E0C")]
    [Address(RVA = "0x1578E00", Offset = "0x1577800", VA = "0x181578E00", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E0C token=0x6001E0C RVA=0x1578E00");
    }

    [Token(Token = "0x6001E0D")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E0D token=0x6001E0D RVA=0x10B7E40");
    }

    [Token(Token = "0x6001E0E")]
    [Address(RVA = "0x15790D0", Offset = "0x1577AD0", VA = "0x1815790D0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E0E token=0x6001E0E RVA=0x15790D0");
    }
}
