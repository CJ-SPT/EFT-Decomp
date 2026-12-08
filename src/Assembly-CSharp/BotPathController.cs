// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x200052E")]
public class BotPathController : BotData
{
    [Token(Token = "0x200052F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass72_0
    {
        [Token(Token = "0x4001CA5")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 centerAvoid;

        [Token(Token = "0x4001CA6")]
        [FieldOffset(Offset = "0x20")]
        public List<Vector3> subAvoids;

        [Token(Token = "0x60026F0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass72_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F0 token=0x60026F0 RVA=0x6C2000");
        }

        [Token(Token = "0x60026F1")]
        [Address(RVA = "0x1ADE660", Offset = "0x1ADD060", VA = "0x181ADE660")]
        internal float _003CTryReplacePathAround_003Eg__ClosetsToAvoidSingle_007C0(List<Vector3> path)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F1 token=0x60026F1 RVA=0x1ADE660");
        }

        [Token(Token = "0x60026F2")]
        [Address(RVA = "0x1ADE830", Offset = "0x1ADD230", VA = "0x181ADE830")]
        internal float _003CTryReplacePathAround_003Eg__ClosetsToAvoidMany_007C1(List<Vector3> path)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026F2 token=0x60026F2 RVA=0x1ADE830");
        }
    }

    [Token(Token = "0x4001C8F")]
    [FieldOffset(Offset = "0x18")]
    public Action<int, Vector3[]> onPathCornerChanged;

    [Token(Token = "0x4001C90")]
    [FieldOffset(Offset = "0x20")]
    private string _pathStack;

    [Token(Token = "0x4001C91")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string CallstackPathComeFrom__BackingField;

    [Token(Token = "0x4001C92")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float PlayerRemainingDist__BackingField;

    [Token(Token = "0x4001C93")]
    [FieldOffset(Offset = "0x38")]
    private readonly DebugPathController _debugPathController;

    [Token(Token = "0x4001C94")]
    [FieldOffset(Offset = "0x40")]
    private AbstractBotPath _lastPath;

    [Token(Token = "0x4001C95")]
    [FieldOffset(Offset = "0x48")]
    private AbstractBotPath _curPath;

    [Token(Token = "0x4001C96")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _lastDestination;

    [Token(Token = "0x4001C97")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 _prevCorner;

    [Token(Token = "0x4001C98")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _currentCorner;

    [Token(Token = "0x4001C99")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private float LastPathSetTime__BackingField;

    [Token(Token = "0x4001C9A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private float LastEndPathTime__BackingField;

    [Token(Token = "0x4001C9B")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<bool> m_OnWayChanged;

    [Token(Token = "0x4001C9C")]
    [FieldOffset(Offset = "0x88")]
    public Vector3 StopPos;

    [Token(Token = "0x4001C9D")]
    private const float SDIST_FROM_MINE = 25f;

    [Token(Token = "0x4001C9E")]
    [FieldOffset(Offset = "0x94")]
    private float OFFSET_TO_AVOID;

    [Token(Token = "0x4001C9F")]
    [FieldOffset(Offset = "0x0")]
    private static NavMeshPath path1;

    [Token(Token = "0x4001CA0")]
    [FieldOffset(Offset = "0x8")]
    private static NavMeshPath path2;

    [Token(Token = "0x4001CA1")]
    [FieldOffset(Offset = "0x10")]
    private static NavMeshPath path3;

    [Token(Token = "0x4001CA2")]
    [FieldOffset(Offset = "0x18")]
    private static NavMeshPath path1_2;

    [Token(Token = "0x4001CA3")]
    [FieldOffset(Offset = "0x20")]
    private static NavMeshPath path2_2;

    [Token(Token = "0x4001CA4")]
    [FieldOffset(Offset = "0x98")]
    private float PointTooClose;

    [Token(Token = "0x17000631")]
    public string CallstackPathComeFrom
    {
        [Token(Token = "0x60026BE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026BE nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CallstackPathComeFrom__BackingField;
        }
        [Token(Token = "0x60026BF")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026BF token=0x60026BF RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000632")]
    public float PlayerRemainingDist
    {
        [Token(Token = "0x60026C0")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026C0 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRemainingDist__BackingField;
        }
        [Token(Token = "0x60026C1")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060026C1 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRemainingDist__BackingField = value;
        }
    }

    [Token(Token = "0x17000633")]
    public float LastPathSetTime
    {
        [Token(Token = "0x60026C2")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026C2 nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPathSetTime__BackingField;
        }
        [Token(Token = "0x60026C3")]
        [Address(RVA = "0x1ADA110", Offset = "0x1AD8B10", VA = "0x181ADA110")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060026C3 nativeRVA=0x1ADA110.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastPathSetTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000634")]
    public float LastEndPathTime
    {
        [Token(Token = "0x60026C4")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026C4 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastEndPathTime__BackingField;
        }
        [Token(Token = "0x60026C5")]
        [Address(RVA = "0x1271540", Offset = "0x126FF40", VA = "0x181271540")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060026C5 nativeRVA=0x1271540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastEndPathTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000635")]
    public Vector3 PrevCorner
    {
        [Token(Token = "0x60026C6")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026C6 token=0x60026C6 RVA=0xEDC830"); }
    }

    [Token(Token = "0x17000636")]
    public bool HavePath
    {
        [Token(Token = "0x60026C7")]
        [Address(RVA = "0x8B53E0", Offset = "0x8B3DE0", VA = "0x1808B53E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026C7 token=0x60026C7 RVA=0x8B53E0"); }
    }

    [Token(Token = "0x17000637")]
    public Vector3? TargetPoint
    {
        [Token(Token = "0x60026CA")]
        [Address(RVA = "0x1ADA360", Offset = "0x1AD8D60", VA = "0x181ADA360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026CA token=0x60026CA RVA=0x1ADA360"); }
    }

    [Token(Token = "0x17000638")]
    public AbstractBotPath CurPath
    {
        [Token(Token = "0x60026CB")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060026CB nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curPath;
        }
        [Token(Token = "0x60026CC")]
        [Address(RVA = "0x1ADA430", Offset = "0x1AD8E30", VA = "0x181ADA430")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026CC token=0x60026CC RVA=0x1ADA430"); }
    }

    [Token(Token = "0x17000639")]
    public Vector3 CurrentCornerPoint
    {
        [Token(Token = "0x60026CD")]
        [Address(RVA = "0x1ADA6D0", Offset = "0x1AD90D0", VA = "0x181ADA6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026CD token=0x60026CD RVA=0x1ADA6D0"); }
    }

    [Token(Token = "0x1700063A")]
    public string PathStack
    {
        [Token(Token = "0x60026CE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060026CE nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pathStack;
        }
    }

    [Token(Token = "0x14000046")]
    public event Action<bool> OnWayChanged
    {
        [Token(Token = "0x60026C8")]
        [Address(RVA = "0x1ADA120", Offset = "0x1AD8B20", VA = "0x181ADA120")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026C8 token=0x60026C8 RVA=0x1ADA120"); }
        [Token(Token = "0x60026C9")]
        [Address(RVA = "0x1ADA240", Offset = "0x1AD8C40", VA = "0x181ADA240")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026C9 token=0x60026C9 RVA=0x1ADA240"); }
    }

    [Token(Token = "0x60026BD")]
    [Address(RVA = "0x1AD9F60", Offset = "0x1AD8960", VA = "0x181AD9F60")]
    private static Vector3 TooCloseToMyGroup(BotOwner bot, Vector3 p, Vector3 safePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026BD token=0x60026BD RVA=0x1AD9F60");
    }

    [Token(Token = "0x60026CF")]
    [Address(RVA = "0x1ADA6F0", Offset = "0x1AD90F0", VA = "0x181ADA6F0")]
    public BotPathController(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026CF token=0x60026CF RVA=0x1ADA6F0");
    }

    [Token(Token = "0x60026D0")]
    [Address(RVA = "0x1ADA8B0", Offset = "0x1AD92B0", VA = "0x181ADA8B0")]
    public void SetPath(Vector3[] pathCorners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D0 token=0x60026D0 RVA=0x1ADA8B0");
    }

    [Token(Token = "0x60026D1")]
    [Address(RVA = "0x1ADA980", Offset = "0x1AD9380", VA = "0x181ADA980")]
    public void IncCornerIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D1 token=0x60026D1 RVA=0x1ADA980");
    }

    [Token(Token = "0x60026D2")]
    [Address(RVA = "0x1ADAA20", Offset = "0x1AD9420", VA = "0x181ADAA20")]
    public void OnEndInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D2 token=0x60026D2 RVA=0x1ADAA20");
    }

    [Token(Token = "0x60026D3")]
    [Address(RVA = "0x1ADAAE0", Offset = "0x1AD94E0", VA = "0x181ADAAE0")]
    public void GoToPointNoWay(Vector3? trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D3 token=0x60026D3 RVA=0x1ADAAE0");
    }

    [Token(Token = "0x60026D4")]
    [Address(RVA = "0x1ADAC50", Offset = "0x1AD9650", VA = "0x181ADAC50")]
    public void GoToByWay(Vector3[] way, float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D4 token=0x60026D4 RVA=0x1ADAC50");
    }

    [Token(Token = "0x60026D5")]
    [Address(RVA = "0x1ADAD30", Offset = "0x1AD9730", VA = "0x181ADAD30")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D5 token=0x60026D5 RVA=0x1ADAD30");
    }

    [Token(Token = "0x60026D6")]
    [Address(RVA = "0x1ADAEF0", Offset = "0x1AD98F0", VA = "0x181ADAEF0")]
    public void DrawSelectedGizmosWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D6 token=0x60026D6 RVA=0x1ADAEF0");
    }

    [Token(Token = "0x60026D7")]
    [Address(RVA = "0x1ADB0C0", Offset = "0x1AD9AC0", VA = "0x181ADB0C0")]
    public void DrawSelectedGizmosLastWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D7 token=0x60026D7 RVA=0x1ADB0C0");
    }

    [Token(Token = "0x60026D8")]
    [Address(RVA = "0x1ADB100", Offset = "0x1AD9B00", VA = "0x181ADB100")]
    public Vector3 CurrentCorner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D8 token=0x60026D8 RVA=0x1ADB100");
    }

    [Token(Token = "0x60026D9")]
    [Address(RVA = "0x1ADB150", Offset = "0x1AD9B50", VA = "0x181ADB150")]
    public bool IsLast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026D9 token=0x60026D9 RVA=0x1ADB150");
    }

    [Token(Token = "0x60026DA")]
    [Address(RVA = "0x1ADB190", Offset = "0x1AD9B90", VA = "0x181ADB190")]
    public Vector3 LastTargetPoint(float distCoef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DA token=0x60026DA RVA=0x1ADB190");
    }

    [Token(Token = "0x60026DB")]
    [Address(RVA = "0x1ADB5F0", Offset = "0x1AD9FF0", VA = "0x181ADB5F0")]
    public bool CheckShouldMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DB token=0x60026DB RVA=0x1ADB5F0");
    }

    [Token(Token = "0x60026DC")]
    [Address(RVA = "0x1ADB7D0", Offset = "0x1ADA1D0", VA = "0x181ADB7D0")]
    public bool GoToSamePoint(Vector3 trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DC token=0x60026DC RVA=0x1ADB7D0");
    }

    [Token(Token = "0x60026DD")]
    [Address(RVA = "0xA6F590", Offset = "0xA6DF90", VA = "0x180A6F590")]
    public Vector3 LastDestination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DD token=0x60026DD RVA=0xA6F590");
    }

    [Token(Token = "0x60026DE")]
    [Address(RVA = "0x1ADB8C0", Offset = "0x1ADA2C0", VA = "0x181ADB8C0")]
    public void DebugDrawLastWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DE token=0x60026DE RVA=0x1ADB8C0");
    }

    [Token(Token = "0x60026DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ReturnToNavExtra()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026DF token=0x60026DF RVA=0x6C2000");
    }

    [Token(Token = "0x60026E0")]
    [Address(RVA = "0x1ADB8E0", Offset = "0x1ADA2E0", VA = "0x181ADB8E0")]
    public bool IsSameWay(Vector3 target, Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E0 token=0x60026E0 RVA=0x1ADB8E0");
    }

    [Token(Token = "0x60026E1")]
    [Address(RVA = "0x1ADB960", Offset = "0x1ADA360", VA = "0x181ADB960")]
    public bool IsSameWay(IAICorePointLink target, Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E1 token=0x60026E1 RVA=0x1ADB960");
    }

    [Token(Token = "0x60026E2")]
    [Address(RVA = "0x1ADB9C0", Offset = "0x1ADA3C0", VA = "0x181ADB9C0")]
    private void SetCurPath(VectorTargetBotPath combineBotPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E2 token=0x60026E2 RVA=0x1ADB9C0");
    }

    [Token(Token = "0x60026E3")]
    [Address(RVA = "0x1ADBD80", Offset = "0x1ADA780", VA = "0x181ADBD80")]
    private void PathComplete(IPathTargetPoint obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E3 token=0x60026E3 RVA=0x1ADBD80");
    }

    [Token(Token = "0x60026E4")]
    [Address(RVA = "0x1ADBDF0", Offset = "0x1ADA7F0", VA = "0x181ADBDF0")]
    private bool UnityEditorPathCheck(Vector3[] pathToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E4 token=0x60026E4 RVA=0x1ADBDF0");
    }

    [Token(Token = "0x60026E5")]
    [Address(RVA = "0x1ADC090", Offset = "0x1ADAA90", VA = "0x181ADC090")]
    public Vector3[] GetWayPoints(int maxWayPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E5 token=0x60026E5 RVA=0x1ADC090");
    }

    [Token(Token = "0x60026E6")]
    [Address(RVA = "0x1ADC1C0", Offset = "0x1ADABC0", VA = "0x181ADC1C0")]
    public bool TryReplacePathAround(Vector3 centerAvoid, [CanBeNull] List<Vector3> subAvoids, out AbstractBotPath curPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E6 token=0x60026E6 RVA=0x1ADC1C0");
    }

    [Token(Token = "0x60026E7")]
    [Address(RVA = "0x1ADCCD0", Offset = "0x1ADB6D0", VA = "0x181ADCCD0")]
    private List<Vector3> BetterPath(NavMeshPath p1, NavMeshPath p2, Vector3 fin, Func<List<Vector3>, float> avoidFund)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E7 token=0x60026E7 RVA=0x1ADCCD0");
    }

    [Token(Token = "0x60026E8")]
    [Address(RVA = "0x1ADDA90", Offset = "0x1ADC490", VA = "0x181ADDA90")]
    private List<Vector3> Merge(Vector3[] p1, Vector3[] p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E8 token=0x60026E8 RVA=0x1ADDA90");
    }

    [Token(Token = "0x60026E9")]
    [Address(RVA = "0x1ADDCA0", Offset = "0x1ADC6A0", VA = "0x181ADDCA0")]
    public static List<Vector3> TryRuildbuildWay(AbstractBotPath curPath, int curPathCurIndex, List<Vector3> firstPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026E9 token=0x60026E9 RVA=0x1ADDCA0");
    }

    [Token(Token = "0x60026EA")]
    [Address(RVA = "0x1ADDDC0", Offset = "0x1ADC7C0", VA = "0x181ADDDC0")]
    public void SetReachDist(float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026EA token=0x60026EA RVA=0x1ADDDC0");
    }

    [Token(Token = "0x60026EB")]
    [Address(RVA = "0x1ADDDE0", Offset = "0x1ADC7E0", VA = "0x181ADDDE0")]
    public bool IsPointOnCurrentWay(Vector3 point, float maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026EB token=0x60026EB RVA=0x1ADDDE0");
    }

    [Token(Token = "0x60026EC")]
    [Address(RVA = "0x1ADDEA0", Offset = "0x1ADC8A0", VA = "0x181ADDEA0")]
    public Vector3? FindPointFarThan(float dist, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026EC token=0x60026EC RVA=0x1ADDEA0");
    }

    [Token(Token = "0x60026ED")]
    [Address(RVA = "0x1ADE190", Offset = "0x1ADCB90", VA = "0x181ADE190")]
    public List<Vector3> GetCornersFromIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026ED token=0x60026ED RVA=0x1ADE190");
    }

    [Token(Token = "0x60026EE")]
    [Address(RVA = "0x1ADE1B0", Offset = "0x1ADCBB0", VA = "0x181ADE1B0")]
    public float CalculatePathLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026EE token=0x60026EE RVA=0x1ADE1B0");
    }

    [Token(Token = "0x60026EF")]
    [Address(RVA = "0x1ADE230", Offset = "0x1ADCC30", VA = "0x181ADE230")]
    static BotPathController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026EF token=0x60026EF RVA=0x1ADE230");
    }
}
