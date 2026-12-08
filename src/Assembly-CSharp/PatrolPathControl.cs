// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000570")]
public class PatrolPathControl : BotData
{
    [Token(Token = "0x4001DE9")]
    [FieldOffset(Offset = "0x18")]
    private PatrolPointContainer FromPoint;

    [Token(Token = "0x4001DEA")]
    [FieldOffset(Offset = "0x20")]
    private PatrolPointContainer ToPoint;

    [Token(Token = "0x4001DEB")]
    [FieldOffset(Offset = "0x28")]
    private Vector3[] _totalWay;

    [Token(Token = "0x4001DEC")]
    [FieldOffset(Offset = "0x30")]
    private bool _shallRun;

    [Token(Token = "0x600288A")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public PatrolPathControl(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288A token=0x600288A RVA=0x700780");
    }

    [Token(Token = "0x600288B")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void ComeToPoint(PatrolPointContainer point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288B token=0x600288B RVA=0x759C30");
    }

    [Token(Token = "0x600288C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288C token=0x600288C RVA=0x6C2000");
    }

    [Token(Token = "0x600288D")]
    [Address(RVA = "0x1B0C9C0", Offset = "0x1B0B3C0", VA = "0x181B0C9C0")]
    public void RefreshGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288D token=0x600288D RVA=0x1B0C9C0");
    }

    [Token(Token = "0x600288E")]
    [Address(RVA = "0x1B0CB10", Offset = "0x1B0B510", VA = "0x181B0CB10")]
    public NavMeshPathStatus GoToPoint(PatrolPointContainer point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288E token=0x600288E RVA=0x1B0CB10");
    }

    [Token(Token = "0x600288F")]
    [Address(RVA = "0x1B0CD60", Offset = "0x1B0B760", VA = "0x181B0CD60")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600288F token=0x600288F RVA=0x1B0CD60");
    }

    [Token(Token = "0x6002890")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002890 token=0x6002890 RVA=0x6C2000");
    }
}
