// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000594")]
public class BotSuppressShoot : BotSuppressData
{
    [Token(Token = "0x4001E9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _shoots;

    [Token(Token = "0x4001E9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private bool _canShootLastTime;

    [Token(Token = "0x4001EA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _nextShootTimeCheck;

    [Token(Token = "0x4001EA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private List<Vector3> _points;

    [Token(Token = "0x4001EA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private int _shootIndex;

    [Token(Token = "0x4001EA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private int _limitShots;

    [Token(Token = "0x600298B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotSuppressShoot([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298B token=0x600298B RVA=0x700780");
    }

    [Token(Token = "0x600298C")]
    [Address(RVA = "0x1B21DE0", Offset = "0x1B207E0", VA = "0x181B21DE0")]
    public bool Init(EnemyInfo enemyToSupress, [Optional] CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298C token=0x600298C RVA=0x1B21DE0");
    }

    [Token(Token = "0x600298D")]
    [Address(RVA = "0x1B21E50", Offset = "0x1B20850", VA = "0x181B21E50")]
    public bool InitToPoint(Vector3 point, [Optional] CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298D token=0x600298D RVA=0x1B21E50");
    }

    [Token(Token = "0x600298E")]
    [Address(RVA = "0x1B22030", Offset = "0x1B20A30", VA = "0x181B22030")]
    public bool InitToPoints(List<Vector3> point, [Optional] CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298E token=0x600298E RVA=0x1B22030");
    }

    [Token(Token = "0x600298F")]
    [Address(RVA = "0x1B221A0", Offset = "0x1B20BA0", VA = "0x181B221A0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298F token=0x600298F RVA=0x1B221A0");
    }

    [Token(Token = "0x6002990")]
    [Address(RVA = "0x1B22250", Offset = "0x1B20C50", VA = "0x181B22250")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002990 token=0x6002990 RVA=0x1B22250");
    }

    [Token(Token = "0x6002991")]
    [Address(RVA = "0x1B22300", Offset = "0x1B20D00", VA = "0x181B22300")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002991 token=0x6002991 RVA=0x1B22300");
    }

    [Token(Token = "0x6002992")]
    [Address(RVA = "0x1B22470", Offset = "0x1B20E70", VA = "0x181B22470", Slot = "6")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002992 token=0x6002992 RVA=0x1B22470");
    }
}
