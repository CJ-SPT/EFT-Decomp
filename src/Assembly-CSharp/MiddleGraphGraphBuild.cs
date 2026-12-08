// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000294")]
public static class MiddleGraphGraphBuild
{
    [Serializable]
    [Token(Token = "0x2000295")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000D35")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000D36")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<(int i, int j, float distSq)> _003C_003E9__2_0;

        [Token(Token = "0x4000D37")]
        [FieldOffset(Offset = "0x10")]
        public static Comparison<(int i, int j, float distSq)> _003C_003E9__3_0;

        [Token(Token = "0x4000D38")]
        [FieldOffset(Offset = "0x18")]
        public static Comparison<MiddleGraphPathOptimizationEdge> _003C_003E9__8_0;

        [Token(Token = "0x6000F0E")]
        [Address(RVA = "0x22C6D60", Offset = "0x22C5760", VA = "0x1822C6D60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0E token=0x6000F0E RVA=0x22C6D60");
        }

        [Token(Token = "0x6000F0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0F token=0x6000F0F RVA=0x6C2000");
        }

        [Token(Token = "0x6000F10")]
        [Address(RVA = "0x1F30A50", Offset = "0x1F2F450", VA = "0x181F30A50")]
        internal int _003CBuildFromIncomePoints_003Eb__2_0((int i, int j, float distSq) a, (int i, int j, float distSq) b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F10 token=0x6000F10 RVA=0x1F30A50");
        }

        [Token(Token = "0x6000F11")]
        [Address(RVA = "0x1F30A50", Offset = "0x1F2F450", VA = "0x181F30A50")]
        internal int _003CEnsureConnected_003Eb__3_0((int i, int j, float distSq) a, (int i, int j, float distSq) b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F11 token=0x6000F11 RVA=0x1F30A50");
        }

        [Token(Token = "0x6000F12")]
        [Address(RVA = "0x22C6E00", Offset = "0x22C5800", VA = "0x1822C6E00")]
        internal int _003CApplyPathOptimization_003Eb__8_0(MiddleGraphPathOptimizationEdge x, MiddleGraphPathOptimizationEdge y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F12 token=0x6000F12 RVA=0x22C6E00");
        }
    }

    [Token(Token = "0x4000D34")]
    private const string LogPrefix = "[MiddleGraphGraphBuild]";

    [Token(Token = "0x6000EFA")]
    [Address(RVA = "0x22BF1D0", Offset = "0x22BDBD0", VA = "0x1822BF1D0")]
    public static void CollectAndBuild(AIMiddleGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFA token=0x6000EFA RVA=0x22BF1D0");
    }

    [Token(Token = "0x6000EFB")]
    [Address(RVA = "0x22C18C0", Offset = "0x22C02C0", VA = "0x1822C18C0")]
    public static void BuildFromIncomePoints(AIMiddleGraphContainer container, IReadOnlyList<IMiddleGraphPointIncome> incomes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFB token=0x6000EFB RVA=0x22C18C0");
    }

    [Token(Token = "0x6000EFC")]
    [Address(RVA = "0x22C2BE0", Offset = "0x22C15E0", VA = "0x1822C2BE0")]
    private static void EnsureConnected(AIMiddleGraphContainer container, List<(Vector3 aPos, Vector3 bPos)> placedSegments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFC token=0x6000EFC RVA=0x22C2BE0");
    }

    [Token(Token = "0x6000EFD")]
    [Address(RVA = "0x22C3710", Offset = "0x22C2110", VA = "0x1822C3710")]
    private static bool TryAddEdge(
        AIMiddleGraphContainer container,
        MiddleGraphPoint a,
        MiddleGraphPoint b,
        List<(Vector3 aPos, Vector3 bPos)> placedSegments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFD token=0x6000EFD RVA=0x22C3710");
    }

    [Token(Token = "0x6000EFE")]
    [Address(RVA = "0x22C3C20", Offset = "0x22C2620", VA = "0x1822C3C20")]
    private static int ApplyMaxConnectionsPerPointPruning(
        AIMiddleGraphContainer container,
        List<(Vector3 aPos, Vector3 bPos)> placedSegments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFE token=0x6000EFE RVA=0x22C3C20");
    }

    [Token(Token = "0x6000EFF")]
    [Address(RVA = "0x22C3EE0", Offset = "0x22C28E0", VA = "0x1822C3EE0")]
    private static void RemoveSegmentFromPlaced(List<(Vector3 aPos, Vector3 bPos)> placedSegments, Vector3 aPos, Vector3 bPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFF token=0x6000EFF RVA=0x22C3EE0");
    }

    [Token(Token = "0x6000F00")]
    [Address(RVA = "0x22C4110", Offset = "0x22C2B10", VA = "0x1822C4110")]
    private static bool NearlySamePosition(Vector3 a, Vector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F00 token=0x6000F00 RVA=0x22C4110");
    }

    [Token(Token = "0x6000F01")]
    [Address(RVA = "0x22C4170", Offset = "0x22C2B70", VA = "0x1822C4170")]
    private static int ApplyPathOptimization(AIMiddleGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F01 token=0x6000F01 RVA=0x22C4170");
    }

    [Token(Token = "0x6000F02")]
    [Address(RVA = "0x22C4970", Offset = "0x22C3370", VA = "0x1822C4970")]
    private static int RemoveEdgesExceedingNavMeshDirectRatio(AIMiddleGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F02 token=0x6000F02 RVA=0x22C4970");
    }

    [Token(Token = "0x6000F03")]
    [Address(RVA = "0x22C4E30", Offset = "0x22C3830", VA = "0x1822C4E30")]
    private static int EnsureIntraConnectionGroupNavMeshBridges(
        AIMiddleGraphContainer container,
        List<(Vector3 aPos, Vector3 bPos)> placedSegments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F03 token=0x6000F03 RVA=0x22C4E30");
    }

    [Token(Token = "0x6000F04")]
    [Address(RVA = "0x22C5400", Offset = "0x22C3E00", VA = "0x1822C5400")]
    private static Dictionary<int, List<int>> BuildConnectionGroupToPointIndices(List<MiddleGraphPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F04 token=0x6000F04 RVA=0x22C5400");
    }

    [Token(Token = "0x6000F05")]
    [Address(RVA = "0x22C56B0", Offset = "0x22C40B0", VA = "0x1822C56B0")]
    private static bool TryAddBridgeEdgeIgnoreIntersection(
        AIMiddleGraphContainer container,
        MiddleGraphPoint a,
        MiddleGraphPoint b,
        List<(Vector3 aPos, Vector3 bPos)> placedSegments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F05 token=0x6000F05 RVA=0x22C56B0");
    }

    [Token(Token = "0x6000F06")]
    [Address(RVA = "0x22C5880", Offset = "0x22C4280", VA = "0x1822C5880")]
    private static float MinAbsYDifferenceBetweenEdgeEndpoints(Vector3 edge1A, Vector3 edge1B, Vector3 edge2A, Vector3 edge2B)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F06 token=0x6000F06 RVA=0x22C5880");
    }

    [Token(Token = "0x6000F07")]
    [Address(RVA = "0x22C59C0", Offset = "0x22C43C0", VA = "0x1822C59C0")]
    private static bool TryGetAverageNavMeshPathLength(Vector3 a, Vector3 b, out float avgLen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F07 token=0x6000F07 RVA=0x22C59C0");
    }

    [Token(Token = "0x6000F08")]
    [Address(RVA = "0x22C5D00", Offset = "0x22C4700", VA = "0x1822C5D00")]
    private static bool NavMeshEdgePassesDirectRatioLimit(Vector3 from, Vector3 to, float maxRatio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F08 token=0x6000F08 RVA=0x22C5D00");
    }

    [Token(Token = "0x6000F09")]
    [Address(RVA = "0x22C60C0", Offset = "0x22C4AC0", VA = "0x1822C60C0")]
    private static void RemoveBidirectionalEdge(AIMiddleGraphContainer container, MiddleGraphPoint a, MiddleGraphPoint b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F09 token=0x6000F09 RVA=0x22C60C0");
    }

    [Token(Token = "0x6000F0A")]
    [Address(RVA = "0x22C6210", Offset = "0x22C4C10", VA = "0x1822C6210")]
    private static float? TryGetShortestPathLengthBetween(AIMiddleGraphContainer container, MiddleGraphPoint from, MiddleGraphPoint to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0A token=0x6000F0A RVA=0x22C6210");
    }

    [Token(Token = "0x6000F0B")]
    [Address(RVA = "0x22C65D0", Offset = "0x22C4FD0", VA = "0x1822C65D0")]
    private static void AddBidirectionalEdge(AIMiddleGraphContainer container, MiddleGraphPoint a, MiddleGraphPoint b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0B token=0x6000F0B RVA=0x22C65D0");
    }

    [Token(Token = "0x6000F0C")]
    [Address(RVA = "0x22C68C0", Offset = "0x22C52C0", VA = "0x1822C68C0")]
    private static bool HasDirectEdge(MiddleGraphPoint a, MiddleGraphPoint b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0C token=0x6000F0C RVA=0x22C68C0");
    }

    [Token(Token = "0x6000F0D")]
    [Address(RVA = "0x22C6A70", Offset = "0x22C5470", VA = "0x1822C6A70")]
    private static bool HasCompleteNavMeshPathBothWays(Vector3 from, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0D token=0x6000F0D RVA=0x22C6A70");
    }
}
