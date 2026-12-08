// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000141")]
public class CoverSearchDataWithPrefDist : CoverSearchData
{
    [Token(Token = "0x400077B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly float _preferedDist;

    [Token(Token = "0x6000822")]
    [Address(RVA = "0x1B5DF60", Offset = "0x1B5C960", VA = "0x181B5DF60")]
    public CoverSearchDataWithPrefDist(
        float prefDist,
        Vector3 centerPos,
        BotOwner bot,
        CoverShootType shootType,
        float maxDistSqr,
        float minDistSqr,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        Vector3? closeFriendCover,
        Vector3? pointToBeClose,
        ECheckSHootHide CheckShootHide,
        CoverSearchDefenceData coverSearchDefenceData,
        [Optional] [DefaultParameterValue(0)] PointsArrayType arrayType,
        [Optional] [DefaultParameterValue(true)] bool useSelfFindPoint,
        [Optional] int? placeInfo,
        [Optional] int? maxIterations
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000822 token=0x6000822 RVA=0x1B5DF60");
    }

    [Token(Token = "0x6000823")]
    [Address(RVA = "0x1B5E0F0", Offset = "0x1B5CAF0", VA = "0x181B5E0F0", Slot = "4")]
    public override float CalcPowerOnlyDistToBot(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000823 token=0x6000823 RVA=0x1B5E0F0");
    }
}
