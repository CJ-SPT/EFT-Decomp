// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000517")]
public class BotMoveToEnemyData : BotData
{
    [Token(Token = "0x4001BFF")]
    private const float SDIST_TOO_CLOSE = 4f;

    [Token(Token = "0x4001C00")]
    private const float SMAPLE_DIST = 2.6f;

    [Token(Token = "0x4001C01")]
    private const float TOOFAR_BASE_PATH_DIST = 2f;

    [Token(Token = "0x4001C02")]
    [FieldOffset(Offset = "0x18")]
    private NavMeshPath _path;

    [Token(Token = "0x60025AE")]
    [Address(RVA = "0x1AC2230", Offset = "0x1AC0C30", VA = "0x181AC2230")]
    public BotMoveToEnemyData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AE token=0x60025AE RVA=0x1AC2230");
    }

    [Token(Token = "0x60025AF")]
    [Address(RVA = "0x1AC2370", Offset = "0x1AC0D70", VA = "0x181AC2370")]
    public bool TryMoveToEnemy(Vector3 targetPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AF token=0x60025AF RVA=0x1AC2370");
    }

    [Token(Token = "0x60025B0")]
    [Address(RVA = "0x1AC2D00", Offset = "0x1AC1700", VA = "0x181AC2D00")]
    public bool ShallRecalWay(out Vector3 lastPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B0 token=0x60025B0 RVA=0x1AC2D00");
    }

    [Token(Token = "0x60025B1")]
    [Address(RVA = "0x1AC2F40", Offset = "0x1AC1940", VA = "0x181AC2F40")]
    private bool CanShootAtEndCurWay(Vector3 shootTargetPoint, out Vector3 curTargetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B1 token=0x60025B1 RVA=0x1AC2F40");
    }

    [Token(Token = "0x60025B2")]
    [Address(RVA = "0x1AC32B0", Offset = "0x1AC1CB0", VA = "0x181AC32B0")]
    public bool CanMoveTo(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B2 token=0x60025B2 RVA=0x1AC32B0");
    }
}
