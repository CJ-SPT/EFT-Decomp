// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000317")]
public interface ICoversData
{
    [Token(Token = "0x170004A2")]
    int ConnectionGroupId
    {
        [Token(Token = "0x60013E0")]
        get;
    }

    [Token(Token = "0x170004A3")]
    CustomNavigationPoint LastCustomNavigationPoint
    {
        [Token(Token = "0x60013E1")]
        get;
    }

    [Token(Token = "0x60013DE")]
    CustomNavigationPoint FindClosestPoint(
        Vector3 dataCenterPos,
        [Optional] [DefaultParameterValue(false)] bool noRestrictions,
        [Optional] [CanBeNull] Func<GroupPoint, bool> goodFunc
    );

    [Token(Token = "0x60013DF")]
    CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy);

    [Token(Token = "0x60013E2")]
    GroupPoint GetClosest(Vector3 center, int connectionGroupId);

    [Token(Token = "0x60013E3")]
    GroupPoint GetClosestByClosestsVoxeles(Vector3 center);
}
