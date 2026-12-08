// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000682")]
public static class ZigZagWayBuilder
{
    [Token(Token = "0x4002787")]
    private const float SDIST_TOO_CLOSE = 0.001f;

    [Token(Token = "0x4002788")]
    [FieldOffset(Offset = "0x0")]
    private static readonly NavMeshPath _cachePath;

    [Token(Token = "0x600311F")]
    [Address(RVA = "0x1BC70A0", Offset = "0x1BC5AA0", VA = "0x181BC70A0")]
    public static bool ModifyZigZagPercentOffset(
        Vector3[] corners,
        float offsetLength,
        float chance,
        float maxStepDistToOffset,
        float percentToSideOffset,
        out List<Vector3> modifedWay
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600311F token=0x600311F RVA=0x1BC70A0");
    }

    [Token(Token = "0x6003120")]
    [Address(RVA = "0x1BC7670", Offset = "0x1BC6070", VA = "0x181BC7670")]
    public static bool ModifyZigZagAllSteps(Vector3[] corners, float offsetLength, float sideOffset, out List<Vector3> modifedWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003120 token=0x6003120 RVA=0x1BC7670");
    }

    [Token(Token = "0x6003121")]
    [Address(RVA = "0x1BC7B70", Offset = "0x1BC6570", VA = "0x181BC7B70")]
    private static bool TryStep2(
        float maxDist,
        Vector3 p1,
        Vector3 p2,
        Vector3 p3,
        float chance100,
        float percentToSideOffset,
        Utils.SideTurn turnSide,
        List<Vector3> collectedPath,
        ref int debugIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003121 token=0x6003121 RVA=0x1BC7B70");
    }

    [Token(Token = "0x6003122")]
    [Address(RVA = "0x1BC7F00", Offset = "0x1BC6900", VA = "0x181BC7F00")]
    private static bool TryStep(
        float sideOffset,
        Vector3 p1,
        Vector3 p2,
        Vector3 p3,
        Utils.SideTurn turnSide,
        List<Vector3> collectedPath,
        ref int debugIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003122 token=0x6003122 RVA=0x1BC7F00");
    }

    [Token(Token = "0x6003123")]
    [Address(RVA = "0x1BC8200", Offset = "0x1BC6C00", VA = "0x181BC8200")]
    private static bool TestSidePoint(Vector3 p1, Vector3 p3, List<Vector3> collectedPath, ref int debugIndex, Vector3 possibleTestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003123 token=0x6003123 RVA=0x1BC8200");
    }

    [Token(Token = "0x6003124")]
    [Address(RVA = "0x1BC85C0", Offset = "0x1BC6FC0", VA = "0x181BC85C0")]
    private static bool TestWayOnSamePoints(Vector3[] path1, Vector3[] path2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003124 token=0x6003124 RVA=0x1BC85C0");
    }

    [Token(Token = "0x6003125")]
    [Address(RVA = "0x1BC86A0", Offset = "0x1BC70A0", VA = "0x181BC86A0")]
    private static bool TryPath(Vector3 from, Vector3 to, out Vector3[] path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003125 token=0x6003125 RVA=0x1BC86A0");
    }

    [Token(Token = "0x6003126")]
    [Address(RVA = "0x1BC8990", Offset = "0x1BC7390", VA = "0x181BC8990")]
    private static List<Vector3> GetDefinedPath(Vector3[] corners, float stepLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003126 token=0x6003126 RVA=0x1BC8990");
    }

    [Token(Token = "0x6003127")]
    [Address(RVA = "0x1BC8E60", Offset = "0x1BC7860", VA = "0x181BC8E60")]
    private static bool CheckOnHaveWayFrom(List<Vector3> allModifWay, Vector3 c1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003127 token=0x6003127 RVA=0x1BC8E60");
    }

    [Token(Token = "0x6003128")]
    [Address(RVA = "0x1BC9380", Offset = "0x1BC7D80", VA = "0x181BC9380")]
    static ZigZagWayBuilder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003128 token=0x6003128 RVA=0x1BC9380");
    }
}
