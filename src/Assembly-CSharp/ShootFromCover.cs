// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001C8")]
public class ShootFromCover : ShootFromPlace
{
    [Token(Token = "0x40008E1")]
    public const float WAIT_FOR_TILT = 0.6f;

    [Token(Token = "0x40008E2")]
    public const float BOT_CLOSE = 0.14f;

    [Token(Token = "0x40008E3")]
    public const float LAY_CHECK_DELTA = 6f;

    [Token(Token = "0x40008E4")]
    private const float DIST_TO_STOP_RELOAD = 32f;

    [Token(Token = "0x40008E5")]
    private const float MIN_TIME_TO_BE_AT_SHOOT = 0.5f;

    [Token(Token = "0x40008E6")]
    private const float PERIOD_PERSON_SEEN_TIME_TOLEAVE_COVER = 3f;

    [Token(Token = "0x40008E7")]
    [FieldOffset(Offset = "0x40")]
    public ShootFromCoverType ShootType;

    [Token(Token = "0x40008E8")]
    [FieldOffset(Offset = "0x44")]
    private float _nextPossibleCheckLay;

    [Token(Token = "0x40008E9")]
    [FieldOffset(Offset = "0x48")]
    private bool isMoving;

    [Token(Token = "0x1700029D")]
    protected CustomNavigationPoint CovPoint
    {
        [Token(Token = "0x6000A64")]
        [Address(RVA = "0x8BEA00", Offset = "0x8BD400", VA = "0x1808BEA00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A64 token=0x6000A64 RVA=0x8BEA00"); }
    }

    [Token(Token = "0x6000A65")]
    [Address(RVA = "0x1E60500", Offset = "0x1E5EF00", VA = "0x181E60500")]
    public ShootFromCover(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A65 token=0x6000A65 RVA=0x1E60500");
    }

    [Token(Token = "0x6000A66")]
    [Address(RVA = "0x1E60510", Offset = "0x1E5EF10", VA = "0x181E60510", Slot = "7")]
    public override void UpdateNodeByBrain(ShootHoldResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A66 token=0x6000A66 RVA=0x1E60510");
    }

    [Token(Token = "0x6000A67")]
    [Address(RVA = "0x1E605E0", Offset = "0x1E5EFE0", VA = "0x181E605E0")]
    public void UpdateUseCover(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A67 token=0x6000A67 RVA=0x1E605E0");
    }

    [Token(Token = "0x6000A68")]
    [Address(RVA = "0x1E60720", Offset = "0x1E5F120", VA = "0x181E60720")]
    protected bool UpdateMove(bool updateVisibility)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A68 token=0x6000A68 RVA=0x1E60720");
    }

    [Token(Token = "0x6000A69")]
    [Address(RVA = "0x1E60AF0", Offset = "0x1E5F4F0", VA = "0x181E60AF0", Slot = "8")]
    protected virtual bool CoveringUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A69 token=0x6000A69 RVA=0x1E60AF0");
    }

    [Token(Token = "0x6000A6A")]
    [Address(RVA = "0x1E60DB0", Offset = "0x1E5F7B0", VA = "0x181E60DB0", Slot = "9")]
    protected virtual bool ShootStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6A token=0x6000A6A RVA=0x1E60DB0");
    }

    [Token(Token = "0x6000A6B")]
    [Address(RVA = "0x1E60F10", Offset = "0x1E5F910", VA = "0x181E60F10")]
    protected void UpdateMoveToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6B token=0x6000A6B RVA=0x1E60F10");
    }

    [Token(Token = "0x6000A6C")]
    [Address(RVA = "0x1E61230", Offset = "0x1E5FC30", VA = "0x181E61230", Slot = "10")]
    protected virtual void UpdateMoveToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6C token=0x6000A6C RVA=0x1E61230");
    }

    [Token(Token = "0x6000A6D")]
    [Address(RVA = "0x1E61A70", Offset = "0x1E60470", VA = "0x181E61A70")]
    private bool TryCheckLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6D token=0x6000A6D RVA=0x1E61A70");
    }

    [Token(Token = "0x6000A6E")]
    [Address(RVA = "0x1E61C40", Offset = "0x1E60640", VA = "0x181E61C40")]
    private bool CanShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6E token=0x6000A6E RVA=0x1E61C40");
    }

    [Token(Token = "0x6000A6F")]
    [Address(RVA = "0x1E61D90", Offset = "0x1E60790", VA = "0x181E61D90")]
    private void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6F token=0x6000A6F RVA=0x1E61D90");
    }

    [Token(Token = "0x6000A70")]
    [Address(RVA = "0x1E61E10", Offset = "0x1E60810", VA = "0x181E61E10")]
    private void CheckCanUseCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A70 token=0x6000A70 RVA=0x1E61E10");
    }

    [Token(Token = "0x6000A71")]
    [Address(RVA = "0x1E61F80", Offset = "0x1E60980", VA = "0x181E61F80")]
    private bool UpdateInCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A71 token=0x6000A71 RVA=0x1E61F80");
    }
}
