// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001CA")]
public class ShootFromPlace : BaseNode<ShootHoldResultParams>
{
    [Token(Token = "0x40008EB")]
    [FieldOffset(Offset = "0x18")]
    public bool CanLay;

    [Token(Token = "0x40008EC")]
    [FieldOffset(Offset = "0x20")]
    protected readonly Aiming _aiming;

    [Token(Token = "0x40008ED")]
    [FieldOffset(Offset = "0x28")]
    protected readonly ShallThrowGrenade _grenadeThrowNode;

    [Token(Token = "0x40008EE")]
    [FieldOffset(Offset = "0x30")]
    private float _nextGetUpCheck;

    [Token(Token = "0x40008EF")]
    [FieldOffset(Offset = "0x34")]
    private float _nextChangePos;

    [Token(Token = "0x40008F0")]
    [FieldOffset(Offset = "0x38")]
    private float _nextCheckDistPos;

    [Token(Token = "0x1700029E")]
    private float _dontUseStop
    {
        [Token(Token = "0x6000A73")]
        [Address(RVA = "0x1E62320", Offset = "0x1E60D20", VA = "0x181E62320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A73 token=0x6000A73 RVA=0x1E62320"); }
    }

    [Token(Token = "0x6000A74")]
    [Address(RVA = "0x1E62350", Offset = "0x1E60D50", VA = "0x181E62350")]
    public ShootFromPlace(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A74 token=0x6000A74 RVA=0x1E62350");
    }

    [Token(Token = "0x6000A75")]
    [Address(RVA = "0x1E62530", Offset = "0x1E60F30", VA = "0x181E62530", Slot = "7")]
    public override void UpdateNodeByBrain(ShootHoldResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A75 token=0x6000A75 RVA=0x1E62530");
    }

    [Token(Token = "0x6000A76")]
    [Address(RVA = "0x1E62570", Offset = "0x1E60F70", VA = "0x181E62570")]
    protected void UpdateShootFromPlace(ShootHoldResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A76 token=0x6000A76 RVA=0x1E62570");
    }

    [Token(Token = "0x6000A77")]
    [Address(RVA = "0x1E62C40", Offset = "0x1E61640", VA = "0x181E62C40")]
    protected bool ShouldChangePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A77 token=0x6000A77 RVA=0x1E62C40");
    }

    [Token(Token = "0x6000A78")]
    [Address(RVA = "0x1E62CB0", Offset = "0x1E616B0", VA = "0x181E62CB0")]
    private void CheckCanShoot(ShootHoldResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A78 token=0x6000A78 RVA=0x1E62CB0");
    }
}
