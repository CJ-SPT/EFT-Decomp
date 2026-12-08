// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200017F")]
public class AttackMovingTactical : TaclicalMoveNode
{
    [Token(Token = "0x4000862")]
    [FieldOffset(Offset = "0xB0")]
    public float DangerTime;

    [Token(Token = "0x4000863")]
    [FieldOffset(Offset = "0xB8")]
    protected readonly Aiming _aiming;

    [Token(Token = "0x4000864")]
    [FieldOffset(Offset = "0xC0")]
    private float _updatePointTimer;

    [Token(Token = "0x17000274")]
    protected override float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER
    {
        [Token(Token = "0x600095C")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095C token=0x600095C RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000275")]
    protected override float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER
    {
        [Token(Token = "0x600095D")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095D token=0x600095D RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000276")]
    protected virtual float CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER
    {
        [Token(Token = "0x600095E")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095E token=0x600095E RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000277")]
    protected virtual float CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER
    {
        [Token(Token = "0x600095F")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095F token=0x600095F RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x6000960")]
    [Address(RVA = "0x1CDC6E0", Offset = "0x1CDB0E0", VA = "0x181CDC6E0")]
    public AttackMovingTactical(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000960 token=0x6000960 RVA=0x1CDC6E0");
    }

    [Token(Token = "0x6000961")]
    [Address(RVA = "0x1CDC790", Offset = "0x1CDB190", VA = "0x181CDC790", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000961 token=0x6000961 RVA=0x1CDC790");
    }

    [Token(Token = "0x6000962")]
    [Address(RVA = "0x1CDC8A0", Offset = "0x1CDB2A0", VA = "0x181CDC8A0", Slot = "28")]
    protected override void LookSimple()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000962 token=0x6000962 RVA=0x1CDC8A0");
    }

    [Token(Token = "0x6000963")]
    [Address(RVA = "0x1CDC8E0", Offset = "0x1CDB2E0", VA = "0x181CDC8E0", Slot = "34")]
    protected virtual Aiming GetAiming(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000963 token=0x6000963 RVA=0x1CDC8E0");
    }

    [Token(Token = "0x6000964")]
    [Address(RVA = "0x1CDC940", Offset = "0x1CDB340", VA = "0x181CDC940", Slot = "35")]
    protected virtual void AimingAndShoot(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000964 token=0x6000964 RVA=0x1CDC940");
    }

    [Token(Token = "0x6000965")]
    [Address(RVA = "0x1CDCB10", Offset = "0x1CDB510", VA = "0x181CDCB10")]
    protected void RestartFindTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000965 token=0x6000965 RVA=0x1CDCB10");
    }
}
