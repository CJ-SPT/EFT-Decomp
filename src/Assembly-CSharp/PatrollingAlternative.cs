// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001BA")]
public class PatrollingAlternative : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x40008C3")]
    [FieldOffset(Offset = "0x28")]
    public bool CanLookAround;

    [Token(Token = "0x40008C4")]
    [FieldOffset(Offset = "0x30")]
    private readonly StayNode Stay;

    [Token(Token = "0x40008C5")]
    [FieldOffset(Offset = "0x38")]
    private readonly GoToResrevPlace Move;

    [Token(Token = "0x40008C6")]
    [FieldOffset(Offset = "0x40")]
    private readonly AimingToReservWay ShootToTarget;

    [Token(Token = "0x40008C7")]
    [FieldOffset(Offset = "0x48")]
    private readonly PatrolTakeItemsNode Looting;

    [Token(Token = "0x40008C8")]
    [FieldOffset(Offset = "0x50")]
    private readonly PatrolDropItemsNode Drop;

    [Token(Token = "0x6000A3E")]
    [Address(RVA = "0x1CEE3B0", Offset = "0x1CECDB0", VA = "0x181CEE3B0")]
    public PatrollingAlternative(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A3E token=0x6000A3E RVA=0x1CEE3B0");
    }

    [Token(Token = "0x6000A3F")]
    [Address(RVA = "0x1CEE6E0", Offset = "0x1CED0E0", VA = "0x181CEE6E0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A3F token=0x6000A3F RVA=0x1CEE6E0");
    }
}
