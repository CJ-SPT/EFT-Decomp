// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002A1")]
public class NavGraphBuilderCachePathes
{
    [Serializable]
    [Token(Token = "0x20002A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000D6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000D6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<NavGraphEditorPathValue, float> _003C_003E9__2_0;

        [Token(Token = "0x6000F5E")]
        [Address(RVA = "0x22CE230", Offset = "0x22CCC30", VA = "0x1822CE230")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5E token=0x6000F5E RVA=0x22CE230");
        }

        [Token(Token = "0x6000F5F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5F token=0x6000F5F RVA=0x6C2000");
        }

        [Token(Token = "0x6000F60")]
        [Address(RVA = "0x14559B0", Offset = "0x14543B0", VA = "0x1814559B0")]
        internal float _003CCheckOnCrossVoxel_003Eb__2_0(NavGraphEditorPathValue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F60 token=0x6000F60 RVA=0x14559B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20002A3")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x4000D6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool withDebug;
    }

    [Token(Token = "0x4000D6A")]
    public const int MAX_ITERATION = 10;

    [Token(Token = "0x6000F58")]
    [Address(RVA = "0x22CCA80", Offset = "0x22CB480", VA = "0x1822CCA80")]
    public static void CachePathesToVoxel(NavGraphVoxel navGraphVoxel, bool withDebug = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F58 token=0x6000F58 RVA=0x22CCA80");
    }

    [Token(Token = "0x6000F59")]
    [Address(RVA = "0x22CCDC0", Offset = "0x22CB7C0", VA = "0x1822CCDC0")]
    private static void CheckOnCrossVoxel(NavGraphVoxel navGraphVoxel, List<NavGraphEditorPathValue> list, bool withDebug = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F59 token=0x6000F59 RVA=0x22CCDC0");
    }

    [Token(Token = "0x6000F5A")]
    [Address(RVA = "0x22CD880", Offset = "0x22CC280", VA = "0x1822CD880")]
    private static bool IsLineCrossBox(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 tmp1, Vector3 tmp2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5A token=0x6000F5A RVA=0x22CD880");
    }

    [Token(Token = "0x6000F5B")]
    [Address(RVA = "0x22CDD40", Offset = "0x22CC740", VA = "0x1822CDD40")]
    private static void CollectByDist(
        NavGraphEditorPoint point,
        HashSet<int> usedPath,
        HashSet<NavGraphEditorPathValue> navGraphEditorPaths,
        float curDist,
        float maxDist,
        int iteration,
        bool withDebug = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5B token=0x6000F5B RVA=0x22CDD40");
    }

    [Token(Token = "0x6000F5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NavGraphBuilderCachePathes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5C token=0x6000F5C RVA=0x6C2000");
    }

    [Token(Token = "0x6000F5D")]
    [Address(RVA = "0x22CE070", Offset = "0x22CCA70", VA = "0x1822CE070")]
    [CompilerGenerated]
    private static void _003CCachePathesToVoxel_003Eg__PathesFromPoints_007C1_0(
        NavGraphVoxel voxel,
        HashSet<int> usedPathes,
        HashSet<NavGraphEditorPathValue> navGraphEditorPaths,
        ref _003C_003Ec__DisplayClass1_0 P_3
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5D token=0x6000F5D RVA=0x22CE070");
    }
}
