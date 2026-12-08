// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000123")]
public abstract class CoverFindLibrary
{
    [Token(Token = "0x40006DD")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<CustomNavigationPoint> _listToDel;

    [Token(Token = "0x6000779")]
    [Address(RVA = "0x1B524F0", Offset = "0x1B50EF0", VA = "0x181B524F0")]
    protected bool CheckCanOnlyShoot(
        ICoverSearchBot bot,
        CoverShootType withShoot,
        GroupPointSearchData point,
        ShootToPoint shootToPoint,
        HashSet<Vector3> carePositions,
        EditorsCoverPointDebugData dataDebug,
        CoverSearchData data
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000779 token=0x6000779 RVA=0x1B524F0");
    }

    [Token(Token = "0x600077A")]
    [Address(RVA = "0x1B52740", Offset = "0x1B51140", VA = "0x181B52740")]
    protected bool CheckCanShotHide(
        ICoverSearchBot bot,
        CoverShootType withShoot,
        GroupPointSearchData point,
        ShootToPoint shootToPoint,
        HashSet<Vector3> carePositions,
        EditorsCoverPointDebugData dataDebug,
        CoverSearchData data
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077A token=0x600077A RVA=0x1B52740");
    }

    [Token(Token = "0x600077B")]
    [Address(RVA = "0x1B52C30", Offset = "0x1B51630", VA = "0x181B52C30")]
    protected bool IsPointBehindEnemy(
        Vector3 centerPos,
        HashSet<Vector3> carePositions,
        GroupPoint point,
        EditorsCoverPointDebugData editorsCoverPointDebugData,
        CoverSearchData searchData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077B token=0x600077B RVA=0x1B52C30");
    }

    [Token(Token = "0x600077C")]
    [Address(RVA = "0x1B52EB0", Offset = "0x1B518B0", VA = "0x181B52EB0")]
    protected CustomNavigationPoint GetMax(IEnumerable<CustomNavigationPoint> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077C token=0x600077C RVA=0x1B52EB0");
    }

    [Token(Token = "0x600077D")]
    [Address(RVA = "0x1B530C0", Offset = "0x1B51AC0", VA = "0x181B530C0")]
    protected bool CheckCanOnlyHide(
        GroupPointSearchData point,
        IEnumerable<Vector3> carePositions,
        EditorsCoverPointDebugData dataDebug,
        CoverSearchData data
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077D token=0x600077D RVA=0x1B530C0");
    }

    [Token(Token = "0x600077E")]
    [Address(RVA = "0x1B531C0", Offset = "0x1B51BC0", VA = "0x181B531C0")]
    protected CoverFindLibrary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077E token=0x600077E RVA=0x1B531C0");
    }
}
