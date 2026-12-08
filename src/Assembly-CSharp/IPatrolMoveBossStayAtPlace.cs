// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000573")]
public interface IPatrolMoveBossStayAtPlace
{
    [Token(Token = "0x17000667")]
    Vector3? PointForBoss
    {
        [Token(Token = "0x600289B")]
        get;
    }

    [Token(Token = "0x14000048")]
    event Action OnPositionsRecalculated;

    [Token(Token = "0x600289C")]
    Dictionary<IBotOwner, Vector3> FollowersPositions();

    [Token(Token = "0x600289D")]
    void SetFollowersPositions();

    [Token(Token = "0x600289E")]
    Vector3 GetTargetToLook();
}
