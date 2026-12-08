// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000185")]
public abstract class FlankMove : MoveNode<CoreActionResultParamsFlankMove>
{
    [Token(Token = "0x2000186")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4000875")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 flankPoint;

        [Token(Token = "0x4000876")]
        [FieldOffset(Offset = "0x1C")]
        public float _sDSafeSide;

        [Token(Token = "0x6000978")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000978 token=0x6000978 RVA=0x6C2000");
        }

        [Token(Token = "0x6000979")]
        [Address(RVA = "0x1CE0180", Offset = "0x1CDEB80", VA = "0x181CE0180")]
        internal bool _003CCalcFlankWayTo_003Eg__GoodPoint_007C0(GroupPoint arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000979 token=0x6000979 RVA=0x1CE0180");
        }
    }

    [Token(Token = "0x2000187")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4000877")]
        [FieldOffset(Offset = "0x10")]
        public FlankMove _003C_003E4__this;

        [Token(Token = "0x4000878")]
        [FieldOffset(Offset = "0x18")]
        public EnemyInfo enemy;

        [Token(Token = "0x600097A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600097A token=0x600097A RVA=0x6C2000");
        }

        [Token(Token = "0x600097B")]
        [Address(RVA = "0x1CE01E0", Offset = "0x1CDEBE0", VA = "0x181CE01E0")]
        internal bool _003CTryMoveFlank_003Eg__GoodPoint_007C0(GroupPoint arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600097B token=0x600097B RVA=0x1CE01E0");
        }
    }

    [Token(Token = "0x400086E")]
    [FieldOffset(Offset = "0x28")]
    private NavMeshPath _path;

    [Token(Token = "0x400086F")]
    [FieldOffset(Offset = "0x30")]
    private CustomNavigationPoint _middlePoint;

    [Token(Token = "0x4000870")]
    [FieldOffset(Offset = "0x38")]
    private float _nextPeriodFindSub;

    [Token(Token = "0x4000871")]
    [FieldOffset(Offset = "0x3C")]
    private float _updatePointTimer;

    [Token(Token = "0x4000872")]
    [FieldOffset(Offset = "0x40")]
    private EStealthMove _eStealthMove;

    [Token(Token = "0x4000873")]
    [FieldOffset(Offset = "0x44")]
    private float _sDSafeSide;

    [Token(Token = "0x4000874")]
    [FieldOffset(Offset = "0x48")]
    private AIPeriodAction _findCover;

    [Token(Token = "0x6000970")]
    [Address(RVA = "0x1CDD570", Offset = "0x1CDBF70", VA = "0x181CDD570")]
    protected FlankMove(BotOwner bot, float enemyMinDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000970 token=0x6000970 RVA=0x1CDD570");
    }

    [Token(Token = "0x6000971")]
    [Address(RVA = "0x1CDD7C0", Offset = "0x1CDC1C0", VA = "0x181CDD7C0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParamsFlankMove data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000971 token=0x6000971 RVA=0x1CDD7C0");
    }

    [Token(Token = "0x6000972")]
    [Address(RVA = "0x1CDD8F0", Offset = "0x1CDC2F0", VA = "0x181CDD8F0")]
    private void UpdateState(CoreActionResultParamsFlankMove data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000972 token=0x6000972 RVA=0x1CDD8F0");
    }

    [Token(Token = "0x6000973")]
    [Address(RVA = "0x1CDDE60", Offset = "0x1CDC860", VA = "0x181CDDE60")]
    private void RestartFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000973 token=0x6000973 RVA=0x1CDDE60");
    }

    [Token(Token = "0x6000974")]
    [Address(RVA = "0x1CDDF30", Offset = "0x1CDC930", VA = "0x181CDDF30")]
    private void SetState(EStealthMove eStealthMove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000974 token=0x6000974 RVA=0x1CDDF30");
    }

    [Token(Token = "0x6000975")]
    [Address(RVA = "0x1CDDFF0", Offset = "0x1CDC9F0", VA = "0x181CDDFF0")]
    private void MoveToMainTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000975 token=0x6000975 RVA=0x1CDDFF0");
    }

    [Token(Token = "0x6000976")]
    [Address(RVA = "0x1CDE270", Offset = "0x1CDCC70", VA = "0x181CDE270")]
    public static bool CalcFlankWayTo(
        Vector3 flankPoint,
        Vector3 from,
        Vector3 enemy,
        BotOwner asker,
        out Vector3[] resultWay,
        out Vector3? middlePoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000976 token=0x6000976 RVA=0x1CDE270");
    }

    [Token(Token = "0x6000977")]
    [Address(RVA = "0x1CDF210", Offset = "0x1CDDC10", VA = "0x181CDF210")]
    private bool TryMoveFlank(CoreActionResultParamsFlankMove data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000977 token=0x6000977 RVA=0x1CDF210");
    }
}
