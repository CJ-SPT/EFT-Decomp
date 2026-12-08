// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x20001A4")]
public abstract class TaclicalMoveNode : MoveNode<CoreActionResultParams>
{
    [Serializable]
    [Token(Token = "0x20001A5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40008B9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40008BA")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__85_0;

        [Token(Token = "0x6000A0F")]
        [Address(RVA = "0x1CEB610", Offset = "0x1CEA010", VA = "0x181CEB610")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0F token=0x6000A0F RVA=0x1CEB610");
        }

        [Token(Token = "0x6000A10")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A10 token=0x6000A10 RVA=0x6C2000");
        }

        [Token(Token = "0x6000A11")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CTryMoveToTarget_003Eb__85_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A11 token=0x6000A11 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400089D")]
    private const float COVER_DIST_GAP = 100f;

    [Token(Token = "0x400089E")]
    [FieldOffset(Offset = "0x28")]
    private float _nextCoverCheck;

    [Token(Token = "0x400089F")]
    [FieldOffset(Offset = "0x2C")]
    private ETacticalMove _sTacticalMove;

    [Token(Token = "0x40008A0")]
    [FieldOffset(Offset = "0x30")]
    private float _lastComeToMiddleCover;

    [Token(Token = "0x40008A1")]
    [FieldOffset(Offset = "0x34")]
    private float _extraEndMoveToSub;

    [Token(Token = "0x40008A2")]
    [FieldOffset(Offset = "0x38")]
    private float _lastLeaveMiddleCover;

    [Token(Token = "0x40008A3")]
    [FieldOffset(Offset = "0x3C")]
    private float _lastCheckTryToMoveTactical;

    [Token(Token = "0x40008A4")]
    [FieldOffset(Offset = "0x40")]
    private NavMeshPath _path;

    [Token(Token = "0x40008A5")]
    [FieldOffset(Offset = "0x48")]
    private NavMeshPath _pathToNext;

    [Token(Token = "0x40008A6")]
    [FieldOffset(Offset = "0x50")]
    private NavMeshPath _startCachPath;

    [Token(Token = "0x40008A7")]
    [FieldOffset(Offset = "0x58")]
    private float _goToSubPointTimeRecheck;

    [Token(Token = "0x40008A8")]
    [FieldOffset(Offset = "0x5C")]
    private float _nextStayAtCoverPeriod;

    [Token(Token = "0x40008A9")]
    [FieldOffset(Offset = "0x60")]
    private float _comeToSubCover;

    [Token(Token = "0x40008AA")]
    [FieldOffset(Offset = "0x64")]
    private float _nextPeriodFindSub;

    [Token(Token = "0x40008AB")]
    [FieldOffset(Offset = "0x68")]
    private ushort _voxelId;

    [Token(Token = "0x40008AC")]
    [FieldOffset(Offset = "0x6A")]
    protected bool _nextSubCoverLookFromIt;

    [Token(Token = "0x40008AD")]
    [FieldOffset(Offset = "0x70")]
    protected GroupPoint _middlePoint;

    [Token(Token = "0x40008AE")]
    [FieldOffset(Offset = "0x78")]
    protected CustomNavigationPoint _middlePointAsCover;

    [Token(Token = "0x40008AF")]
    [FieldOffset(Offset = "0x80")]
    private bool _goToSubPoint;

    [Token(Token = "0x40008B0")]
    [FieldOffset(Offset = "0x81")]
    private bool _stopAtSub;

    [Token(Token = "0x40008B1")]
    [FieldOffset(Offset = "0x88")]
    private HashSet<int> _usedCovers;

    [Token(Token = "0x40008B2")]
    [FieldOffset(Offset = "0x90")]
    private readonly BifacialTransform _ownerTransform;

    [Token(Token = "0x40008B3")]
    private const float REACH_DIST = 0.1f;

    [Token(Token = "0x40008B4")]
    private const float REACH_SDIST = 0.010000001f;

    [Token(Token = "0x40008B5")]
    [FieldOffset(Offset = "0x98")]
    private NavMeshPath _pathCache;

    [Token(Token = "0x40008B6")]
    [FieldOffset(Offset = "0xA0")]
    private float _chanceToShortStay;

    [Token(Token = "0x40008B7")]
    [FieldOffset(Offset = "0xA4")]
    private float _chanceToNextStopShort;

    [Token(Token = "0x40008B8")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3[] _cachePathToReturnToMainWay;

    [Token(Token = "0x17000289")]
    protected virtual float SDIST_TOO_CLOSE_TO_FINAL
    {
        [Token(Token = "0x60009E8")]
        [Address(RVA = "0x1CE7290", Offset = "0x1CE5C90", VA = "0x181CE7290", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E8 token=0x60009E8 RVA=0x1CE7290"); }
    }

    [Token(Token = "0x1700028A")]
    protected virtual float NEXT_COVER_LONG
    {
        [Token(Token = "0x60009E9")]
        [Address(RVA = "0x13A5E50", Offset = "0x13A4850", VA = "0x1813A5E50", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E9 token=0x60009E9 RVA=0x13A5E50"); }
    }

    [Token(Token = "0x1700028B")]
    protected virtual float NEXT_COVER_SHORT
    {
        [Token(Token = "0x60009EA")]
        [Address(RVA = "0x1CE72A0", Offset = "0x1CE5CA0", VA = "0x181CE72A0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EA token=0x60009EA RVA=0x1CE72A0"); }
    }

    [Token(Token = "0x1700028C")]
    protected virtual float STAY_AT_COVER_WITH_ENEMY
    {
        [Token(Token = "0x60009EB")]
        [Address(RVA = "0x1CE72A0", Offset = "0x1CE5CA0", VA = "0x181CE72A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EB token=0x60009EB RVA=0x1CE72A0"); }
    }

    [Token(Token = "0x1700028D")]
    protected virtual float ENEMY_VISIBLE_RECENTLY
    {
        [Token(Token = "0x60009EC")]
        [Address(RVA = "0x1CE0E60", Offset = "0x1CDF860", VA = "0x181CE0E60", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EC token=0x60009EC RVA=0x1CE0E60"); }
    }

    [Token(Token = "0x1700028E")]
    protected virtual float STAY_AT_COVER
    {
        [Token(Token = "0x60009ED")]
        [Address(RVA = "0x1CE72B0", Offset = "0x1CE5CB0", VA = "0x181CE72B0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009ED token=0x60009ED RVA=0x1CE72B0"); }
    }

    [Token(Token = "0x1700028F")]
    protected virtual float CHANCE_TO_SPRINT
    {
        [Token(Token = "0x60009EE")]
        [Address(RVA = "0x1CE72C0", Offset = "0x1CE5CC0", VA = "0x181CE72C0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EE token=0x60009EE RVA=0x1CE72C0"); }
    }

    [Token(Token = "0x17000290")]
    protected virtual float DIST_TO_SPRINT
    {
        [Token(Token = "0x60009EF")]
        [Address(RVA = "0x8CAEA0", Offset = "0x8C98A0", VA = "0x1808CAEA0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EF token=0x60009EF RVA=0x8CAEA0"); }
    }

    [Token(Token = "0x17000291")]
    protected virtual float DIST_TO_COVER_SPRINT_MIN
    {
        [Token(Token = "0x60009F0")]
        [Address(RVA = "0x8CAEA0", Offset = "0x8C98A0", VA = "0x1808CAEA0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F0 token=0x60009F0 RVA=0x8CAEA0"); }
    }

    [Token(Token = "0x17000292")]
    protected virtual float DIST_TO_COVER_SPRINT_MAX_OR_HIGHER
    {
        [Token(Token = "0x60009F1")]
        [Address(RVA = "0xE16F80", Offset = "0xE15980", VA = "0x180E16F80", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F1 token=0x60009F1 RVA=0xE16F80"); }
    }

    [Token(Token = "0x17000293")]
    protected virtual float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER
    {
        [Token(Token = "0x60009F2")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F2 token=0x60009F2 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000294")]
    protected virtual float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER
    {
        [Token(Token = "0x60009F3")]
        [Address(RVA = "0x1CE72D0", Offset = "0x1CE5CD0", VA = "0x181CE72D0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F3 token=0x60009F3 RVA=0x1CE72D0"); }
    }

    [Token(Token = "0x17000295")]
    protected virtual float DIST_TO_SPRINT_SQR_MIN
    {
        [Token(Token = "0x60009F4")]
        [Address(RVA = "0x1CE72B0", Offset = "0x1CE5CB0", VA = "0x181CE72B0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F4 token=0x60009F4 RVA=0x1CE72B0"); }
    }

    [Token(Token = "0x17000296")]
    protected virtual float DIST_TO_SPRINT_SQR_MAX_OR_HIGHER
    {
        [Token(Token = "0x60009F5")]
        [Address(RVA = "0x1CE72E0", Offset = "0x1CE5CE0", VA = "0x181CE72E0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F5 token=0x60009F5 RVA=0x1CE72E0"); }
    }

    [Token(Token = "0x17000297")]
    protected virtual float CHANCE_TO_SPRINT_SQR_ON_MIN_DIST_OR_LOWER
    {
        [Token(Token = "0x60009F6")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F6 token=0x60009F6 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000298")]
    protected virtual float CHANCE_TO_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER
    {
        [Token(Token = "0x60009F7")]
        [Address(RVA = "0x1CE72E0", Offset = "0x1CE5CE0", VA = "0x181CE72E0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F7 token=0x60009F7 RVA=0x1CE72E0"); }
    }

    [Token(Token = "0x17000299")]
    protected virtual float CHANCE_TO_STOP_SPRINT_SQR_ON_MIN_DIST_OR_LOWER
    {
        [Token(Token = "0x60009F8")]
        [Address(RVA = "0x13AAAE0", Offset = "0x13A94E0", VA = "0x1813AAAE0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F8 token=0x60009F8 RVA=0x13AAAE0"); }
    }

    [Token(Token = "0x1700029A")]
    protected virtual float CHANCE_TO_STOP_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER
    {
        [Token(Token = "0x60009F9")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F9 token=0x60009F9 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x1700029B")]
    protected virtual Vector3 MainTargetPosition
    {
        [Token(Token = "0x60009FA")]
        [Address(RVA = "0x1CE72F0", Offset = "0x1CE5CF0", VA = "0x181CE72F0", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FA token=0x60009FA RVA=0x1CE72F0"); }
    }

    [Token(Token = "0x60009FB")]
    [Address(RVA = "0x1CE7340", Offset = "0x1CE5D40", VA = "0x181CE7340")]
    protected TaclicalMoveNode(BotOwner bot, float chanceToShortStay, float chanceToNextStopShort)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FB token=0x60009FB RVA=0x1CE7340");
    }

    [Token(Token = "0x60009FC")]
    [Address(RVA = "0x1CE77D0", Offset = "0x1CE61D0", VA = "0x181CE77D0")]
    private void CheckSprintOnPathCornerChanged(int pathCornerIndex, Vector3[] path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FC token=0x60009FC RVA=0x1CE77D0");
    }

    [Token(Token = "0x60009FD")]
    [Address(RVA = "0x1CE79D0", Offset = "0x1CE63D0", VA = "0x181CE79D0", Slot = "27")]
    protected virtual void MoverToMainTarget(CustomNavigationPoint navigationPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FD token=0x60009FD RVA=0x1CE79D0");
    }

    [Token(Token = "0x60009FE")]
    [Address(RVA = "0x1CE7B80", Offset = "0x1CE6580", VA = "0x181CE7B80")]
    protected bool TryUseCacheWayToGo(Vector3 navigationPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FE token=0x60009FE RVA=0x1CE7B80");
    }

    [Token(Token = "0x60009FF")]
    [Address(RVA = "0x1CE8630", Offset = "0x1CE7030", VA = "0x181CE8630", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FF token=0x60009FF RVA=0x1CE8630");
    }

    [Token(Token = "0x6000A00")]
    [Address(RVA = "0x1CE8990", Offset = "0x1CE7390", VA = "0x181CE8990")]
    private void UpdateSprintAtEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A00 token=0x6000A00 RVA=0x1CE8990");
    }

    [Token(Token = "0x6000A01")]
    protected abstract void LookSimple();

    [Token(Token = "0x6000A02")]
    [Address(RVA = "0x1CE8A10", Offset = "0x1CE7410", VA = "0x181CE8A10", Slot = "29")]
    protected virtual void LookStaingAtSub()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A02 token=0x6000A02 RVA=0x1CE8A10");
    }

    [Token(Token = "0x6000A03")]
    [Address(RVA = "0x1CE8A40", Offset = "0x1CE7440", VA = "0x181CE8A40")]
    private void LookByHearingFromMiddlePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A03 token=0x6000A03 RVA=0x1CE8A40");
    }

    [Token(Token = "0x6000A04")]
    [Address(RVA = "0x1CE8AC0", Offset = "0x1CE74C0", VA = "0x181CE8AC0", Slot = "30")]
    protected virtual void UpdateLookFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A04 token=0x6000A04 RVA=0x1CE8AC0");
    }

    [Token(Token = "0x6000A05")]
    [Address(RVA = "0x1CE8C70", Offset = "0x1CE7670", VA = "0x181CE8C70", Slot = "31")]
    protected virtual void MoveToMainTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A05 token=0x6000A05 RVA=0x1CE8C70");
    }

    [Token(Token = "0x6000A06")]
    [Address(RVA = "0x1CE8FD0", Offset = "0x1CE79D0", VA = "0x181CE8FD0")]
    private void TryFindSubPointToMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A06 token=0x6000A06 RVA=0x1CE8FD0");
    }

    [Token(Token = "0x6000A07")]
    [Address(RVA = "0x1CE9C70", Offset = "0x1CE8670", VA = "0x181CE9C70")]
    private float EvaluateChanceToSprintToCover(float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A07 token=0x6000A07 RVA=0x1CE9C70");
    }

    [Token(Token = "0x6000A08")]
    [Address(RVA = "0x1CE9EC0", Offset = "0x1CE88C0", VA = "0x181CE9EC0")]
    private float EvaluateChanceToSprintPathSegment(float lengthSqr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A08 token=0x6000A08 RVA=0x1CE9EC0");
    }

    [Token(Token = "0x6000A09")]
    [Address(RVA = "0x1CEA110", Offset = "0x1CE8B10", VA = "0x181CEA110")]
    private float EvaluateChanceToStopSprintPathSegment(float lengthSqr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A09 token=0x6000A09 RVA=0x1CEA110");
    }

    [Token(Token = "0x6000A0A")]
    [Address(RVA = "0x1CEA360", Offset = "0x1CE8D60", VA = "0x181CEA360")]
    private float GetPathLengthByNavMesh(Vector3 from, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0A token=0x6000A0A RVA=0x1CEA360");
    }

    [Token(Token = "0x6000A0B")]
    [Address(RVA = "0x1CEA4D0", Offset = "0x1CE8ED0", VA = "0x181CEA4D0")]
    private void SetState(ETacticalMove st)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0B token=0x6000A0B RVA=0x1CEA4D0");
    }

    [Token(Token = "0x6000A0C")]
    [Address(RVA = "0x1CEA740", Offset = "0x1CE9140", VA = "0x181CEA740")]
    private void CheckComeToSubCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0C token=0x6000A0C RVA=0x1CEA740");
    }

    [Token(Token = "0x6000A0D")]
    [Address(RVA = "0x1CEAB70", Offset = "0x1CE9570", VA = "0x181CEAB70")]
    private void StayAtSubCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0D token=0x6000A0D RVA=0x1CEAB70");
    }

    [Token(Token = "0x6000A0E")]
    [Address(RVA = "0x1CEB170", Offset = "0x1CE9B70", VA = "0x181CEB170")]
    private void TryMoveToTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0E token=0x6000A0E RVA=0x1CEB170");
    }
}
