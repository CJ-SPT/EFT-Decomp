// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000531")]
public class BotPathFinderCorePoints : BotData
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000532")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4001CB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action errorCallback;

        [Token(Token = "0x4001CB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Vector3 from;

        [Token(Token = "0x4001CBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GroupPoint coverFrom;

        [Token(Token = "0x4001CBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IAICorePointLink coverTo;
    }

    [Token(Token = "0x4001CAA")]
    private const int PATHFIND_ERRORS_LIMIT_BEFORE_TELEPORT = 5;

    [Token(Token = "0x4001CAB")]
    private const int FAIL_CALC_PATH_TIMES = 10;

    [Token(Token = "0x4001CAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static float _lastPrintErrorLog;

    [Token(Token = "0x4001CAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public int StartsFromDebug;

    [Token(Token = "0x4001CAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public float StartsDiffDebug;

    [Token(Token = "0x4001CAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private int _pathFindErrorsInRow;

    [Token(Token = "0x4001CB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BotMover botMover;

    [Token(Token = "0x4001CB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly BotPathController _pathController;

    [Token(Token = "0x4001CB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly AICoversData _covers;

    [Token(Token = "0x4001CB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly BotMoverLogicCollector _errorCollector;

    [Token(Token = "0x4001CB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _failNavmeshTimes;

    [Token(Token = "0x4001CB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly BotMover _mover;

    [Token(Token = "0x4001CB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private int _remainLogErrorTimes;

    [Token(Token = "0x4001CB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool SlowAtTheEnd__BackingField;

    [Token(Token = "0x1700063B")]
    public bool SlowAtTheEnd
    {
        [Token(Token = "0x60026FE")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026FE nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SlowAtTheEnd__BackingField;
        }
        [Token(Token = "0x60026FF")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060026FF nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SlowAtTheEnd__BackingField = value;
        }
    }

    [Token(Token = "0x60026F3")]
    [Address(RVA = "0x1ADEBA0", Offset = "0x1ADD5A0", VA = "0x181ADEBA0")]
    public static EPathCalcResult CalculatePathFull(
        int connectionGroup,
        Vector3 from,
        IAICorePointLink coverTo,
        AICoversData covers,
        out Vector3[] path,
        [CanBeNull] Action errorCallback,
        bool mustHaveWay
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F3 token=0x60026F3 RVA=0x1ADEBA0");
    }

    [Token(Token = "0x60026F4")]
    [Address(RVA = "0x1AE0530", Offset = "0x1ADEF30", VA = "0x181AE0530")]
    public static EPathCalcResult CalculatePathFull(
        int connectionGroup,
        Vector3 from,
        Vector3 to,
        AICoversData covers,
        out Vector3[] path,
        [Optional] [DefaultParameterValue(false)] bool onlyShortTrie,
        [Optional] Action errorCallback,
        bool mustHaveWay = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F4 token=0x60026F4 RVA=0x1AE0530");
    }

    [Token(Token = "0x60026F5")]
    [Address(RVA = "0x1AE0BE0", Offset = "0x1ADF5E0", VA = "0x181AE0BE0")]
    public static void FindPathOfCoresTest(Vector3 f, Vector3 t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F5 token=0x60026F5 RVA=0x1AE0BE0");
    }

    [Token(Token = "0x60026F6")]
    [Address(RVA = "0x1AE0C60", Offset = "0x1ADF660", VA = "0x181AE0C60")]
    private static void FindPathBetweenCoreTest(AICorePoint coreFrom, AICorePoint coreTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F6 token=0x60026F6 RVA=0x1AE0C60");
    }

    [Token(Token = "0x60026F7")]
    [Address(RVA = "0x1AE12A0", Offset = "0x1ADFCA0", VA = "0x181AE12A0")]
    public static GroupPoint GetClosestPoint(AICoversData covers, Vector3 from, int connectionGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F7 token=0x60026F7 RVA=0x1AE12A0");
    }

    [Token(Token = "0x60026F8")]
    [Address(RVA = "0x1AE1990", Offset = "0x1AE0390", VA = "0x181AE1990")]
    public static GroupPoint GetClosestPointWithWay(AICoversData covers, Vector3 from, int connectionGroup, out Vector3[] corners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F8 token=0x60026F8 RVA=0x1AE1990");
    }

    [Token(Token = "0x60026F9")]
    [Address(RVA = "0x1AE2260", Offset = "0x1AE0C60", VA = "0x181AE2260")]
    private static bool FindPathOfCoresByPoints(AICorePoint from, AICorePoint to, out Vector3[] way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F9 token=0x60026F9 RVA=0x1AE2260");
    }

    [Token(Token = "0x60026FA")]
    [Address(RVA = "0x1AE25A0", Offset = "0x1AE0FA0", VA = "0x181AE25A0")]
    public static bool FindPathOfCores(AICorePoint from, AICorePoint to, out AICorePoint[] way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026FA token=0x60026FA RVA=0x1AE25A0");
    }

    [Token(Token = "0x60026FB")]
    [Address(RVA = "0x1AE25B0", Offset = "0x1AE0FB0", VA = "0x181AE25B0")]
    private static int SortByCost(AICorePoint x, AICorePoint y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026FB token=0x60026FB RVA=0x1AE25B0");
    }

    [Token(Token = "0x60026FC")]
    [Address(RVA = "0x1AE25F0", Offset = "0x1AE0FF0", VA = "0x181AE25F0")]
    public static Vector3[] LinkWays(List<Vector3[]> ways)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026FC token=0x60026FC RVA=0x1AE25F0");
    }

    [Token(Token = "0x60026FD")]
    [Address(RVA = "0x1AE27C0", Offset = "0x1AE11C0", VA = "0x181AE27C0")]
    public static bool FindPath(Vector3 f, Vector3 t, out Vector3[] corners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026FD token=0x60026FD RVA=0x1AE27C0");
    }

    [Token(Token = "0x6002700")]
    [Address(RVA = "0x1AE2A10", Offset = "0x1AE1410", VA = "0x181AE2A10")]
    public BotPathFinderCorePoints(BotOwner owner, BotMover botMover, BotPathController pathController, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002700 token=0x6002700 RVA=0x1AE2A10");
    }

    [Token(Token = "0x6002701")]
    [Address(RVA = "0x1AE2CD0", Offset = "0x1AE16D0", VA = "0x181AE2CD0")]
    private bool PreStartWay(Vector3 pos, bool slowAtTheEnd, bool getUpWithCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002701 token=0x6002701 RVA=0x1AE2CD0");
    }

    [Token(Token = "0x6002702")]
    [Address(RVA = "0x1AE2F20", Offset = "0x1AE1920", VA = "0x181AE2F20")]
    public NavMeshPathStatus GoToPosition(
        IAICorePointLink target,
        bool slowAtTheEnd,
        float reachDist,
        bool getUpWithCheck,
        bool mustHaveWay
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002702 token=0x6002702 RVA=0x1AE2F20");
    }

    [Token(Token = "0x6002703")]
    [Address(RVA = "0x1AE33F0", Offset = "0x1AE1DF0", VA = "0x181AE33F0")]
    public NavMeshPathStatus GoToPosition(
        Vector3 target,
        bool slowAtTheEnd,
        float reachDist,
        bool getUpWithCheck,
        bool mustHaveWay,
        bool onlyShortTrie = false,
        bool force = false,
        bool slowCalcUsingNativeNavMesh = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002703 token=0x6002703 RVA=0x1AE33F0");
    }

    [Token(Token = "0x6002704")]
    [Address(RVA = "0x1AE3E90", Offset = "0x1AE2890", VA = "0x181AE3E90")]
    private void ErrorLogCallback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002704 token=0x6002704 RVA=0x1AE3E90");
    }

    [Token(Token = "0x6002705")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected void CantFindWayErrorTraceLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002705 token=0x6002705 RVA=0x6C2000");
    }

    [Token(Token = "0x6002706")]
    [Address(RVA = "0x1AE4480", Offset = "0x1AE2E80", VA = "0x181AE4480")]
    private NavMeshPathStatus CheckFails(Vector3 pos, bool mustHaveWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002706 token=0x6002706 RVA=0x1AE4480");
    }

    [Token(Token = "0x6002707")]
    [Address(RVA = "0x1AE4D80", Offset = "0x1AE3780", VA = "0x181AE4D80")]
    [CompilerGenerated]
    private static void _003CCalculatePathFull_003Eg__PrintErrorLog_007C6_0(string sub, ref _003C_003Ec__DisplayClass6_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002707 token=0x6002707 RVA=0x1AE4D80");
    }
}
