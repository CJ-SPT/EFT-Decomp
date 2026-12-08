// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000601")]
public struct BotAimTarget
{
    [Token(Token = "0x40020C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public Vector3 Point;

    [Token(Token = "0x40020C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    public bool AttackEnemy;

    [Token(Token = "0x40020CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public ELookObstacleType BotToTargetObstacleType;

    [Token(Token = "0x6002DB1")]
    [Address(RVA = "0x1B87860", Offset = "0x1B86260", VA = "0x181B87860")]
    public BotAimTarget(
        Vector3 point,
        [Optional] [DefaultParameterValue(false)] bool attackEnemy,
        [Optional] [MetadataOffset(Offset = "0x104BA0")] ELookObstacleType botToTargetObstacleType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB1 token=0x6002DB1 RVA=0x1B87860");
    }

    [Token(Token = "0x6002DB2")]
    [Address(RVA = "0x1B87880", Offset = "0x1B86280", VA = "0x181B87880")]
    public static BotAimTarget Enemy(
        Vector3 point,
        [Optional] [MetadataOffset(Offset = "0x104BA1")] ELookObstacleType botToTargetObstacleType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB2 token=0x6002DB2 RVA=0x1B87880");
    }

    [Token(Token = "0x6002DB3")]
    [Address(RVA = "0x1B878B0", Offset = "0x1B862B0", VA = "0x181B878B0")]
    public static BotAimTarget? From(
        Vector3? point,
        [Optional] [DefaultParameterValue(false)] bool attackEnemy,
        [Optional] [MetadataOffset(Offset = "0x104BA3")] ELookObstacleType botToTargetObstacleType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB3 token=0x6002DB3 RVA=0x1B878B0");
    }
}
