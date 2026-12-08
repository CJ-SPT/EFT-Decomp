// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000159")]
public abstract class Aiming : BaseNode<AimingResultParams>
{
    [Token(Token = "0x4000816")]
    [FieldOffset(Offset = "0x18")]
    protected BotAimTarget _targetAim;

    [Token(Token = "0x4000817")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextTimeTalk;

    [Token(Token = "0x4000818")]
    [FieldOffset(Offset = "0x30")]
    protected readonly Shoot _shootNode;

    [Token(Token = "0x1700026B")]
    protected virtual bool _checkIsReady
    {
        [Token(Token = "0x60008E4")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x060008E4 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700026C")]
    public bool IsReady
    {
        [Token(Token = "0x60008E5")]
        [Address(RVA = "0x1B6DA30", Offset = "0x1B6C430", VA = "0x181B6DA30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E5 token=0x60008E5 RVA=0x1B6DA30"); }
    }

    [Token(Token = "0x60008E6")]
    [Address(RVA = "0x1B6DB20", Offset = "0x1B6C520", VA = "0x181B6DB20")]
    protected Aiming(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E6 token=0x60008E6 RVA=0x1B6DB20");
    }

    [Token(Token = "0x60008E7")]
    [Address(RVA = "0x1B6DC50", Offset = "0x1B6C650", VA = "0x181B6DC50", Slot = "7")]
    public override void UpdateNodeByBrain(AimingResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E7 token=0x60008E7 RVA=0x1B6DC50");
    }

    [Token(Token = "0x60008E8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void ReadyToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E8 token=0x60008E8 RVA=0x6C2000");
    }

    [Token(Token = "0x60008E9")]
    [Address(RVA = "0x1B6DE60", Offset = "0x1B6C860", VA = "0x181B6DE60", Slot = "10")]
    protected virtual BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008E9 token=0x60008E9 RVA=0x1B6DE60");
    }

    [Token(Token = "0x60008EA")]
    [Address(RVA = "0x1B6E290", Offset = "0x1B6CC90", VA = "0x181B6E290")]
    protected BotAimTarget? FindPointToShoot(BotAimTarget? trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008EA token=0x60008EA RVA=0x1B6E290");
    }

    [Token(Token = "0x60008EB")]
    [Address(RVA = "0x6C36D0", Offset = "0x6C20D0", VA = "0x1806C36D0")]
    private Vector3 ConvertWithMove(Vector3 part, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008EB token=0x60008EB RVA=0x6C36D0");
    }
}
