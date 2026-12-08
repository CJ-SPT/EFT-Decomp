// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000935")]
public class IdlePlayerInertia
{
    [Token(Token = "0x4003614")]
    [FieldOffset(Offset = "0x10")]
    private MovementContext MovementContext;

    [Token(Token = "0x4003615")]
    [FieldOffset(Offset = "0x18")]
    private float _sideBackSpeed;

    [Token(Token = "0x4003616")]
    [FieldOffset(Offset = "0x1C")]
    private bool _isStepOut;

    [Token(Token = "0x17000A7A")]
    protected float SideBackSpeed
    {
        [Token(Token = "0x600429B")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600429B nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sideBackSpeed;
        }
        [Token(Token = "0x600429C")]
        [Address(RVA = "0x1D65DF0", Offset = "0x1D647F0", VA = "0x181D65DF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600429C token=0x600429C RVA=0x1D65DF0"); }
    }

    [Token(Token = "0x17000A7B")]
    private float BaseSidebackSpeed
    {
        [Token(Token = "0x600429D")]
        [Address(RVA = "0x1D65E40", Offset = "0x1D64840", VA = "0x181D65E40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600429D token=0x600429D RVA=0x1D65E40"); }
    }

    [Token(Token = "0x17000A7C")]
    private float SideBackSpeedAcceleration
    {
        [Token(Token = "0x600429E")]
        [Address(RVA = "0x1D65E90", Offset = "0x1D64890", VA = "0x181D65E90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600429E token=0x600429E RVA=0x1D65E90"); }
    }

    [Token(Token = "0x17000A7D")]
    private float MaxSidebackSpeed
    {
        [Token(Token = "0x600429F")]
        [Address(RVA = "0x1D65EE0", Offset = "0x1D648E0", VA = "0x181D65EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600429F token=0x600429F RVA=0x1D65EE0"); }
    }

    [Token(Token = "0x60042A0")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void Init(MovementContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A0 token=0x60042A0 RVA=0x700780");
    }

    [Token(Token = "0x60042A1")]
    [Address(RVA = "0x1D65F00", Offset = "0x1D64900", VA = "0x181D65F00")]
    public void Enter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A1 token=0x60042A1 RVA=0x1D65F00");
    }

    [Token(Token = "0x60042A2")]
    [Address(RVA = "0x1D65F80", Offset = "0x1D64980", VA = "0x181D65F80")]
    public void ProcessAnimatorStep(float deltaTime, EStateType Type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A2 token=0x60042A2 RVA=0x1D65F80");
    }

    [Token(Token = "0x60042A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public IdlePlayerInertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042A3 token=0x60042A3 RVA=0x6C2000");
    }
}
