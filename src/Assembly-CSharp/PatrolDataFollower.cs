// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000567")]
public class PatrolDataFollower : BotData
{
    [Token(Token = "0x4001DA9")]
    [FieldOffset(Offset = "0x18")]
    private PatrolFollowerAIBase followerAIBase;

    [Token(Token = "0x4001DAA")]
    [FieldOffset(Offset = "0x20")]
    private PatrolFollowerPlayer followerPlayerBase;

    [Token(Token = "0x4001DAB")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _index;

    [Token(Token = "0x4001DAC")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3? _safeTarget;

    [Token(Token = "0x4001DAD")]
    [FieldOffset(Offset = "0x3C")]
    private float _endStopTime;

    [Token(Token = "0x4001DAE")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsInited__BackingField;

    [Token(Token = "0x4001DAF")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private readonly bool IsMainWay__BackingField;

    [Token(Token = "0x1700065A")]
    public bool IsInited
    {
        [Token(Token = "0x6002848")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002848 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInited__BackingField;
        }
        [Token(Token = "0x6002849")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002849 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInited__BackingField = value;
        }
    }

    [Token(Token = "0x1700065B")]
    public bool IsMainWay
    {
        [Token(Token = "0x600284A")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600284A nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMainWay__BackingField;
        }
    }

    [Token(Token = "0x1700065C")]
    public int Index
    {
        [Token(Token = "0x600284B")]
        [Address(RVA = "0x1B062F0", Offset = "0x1B04CF0", VA = "0x181B062F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600284B token=0x600284B RVA=0x1B062F0"); }
    }

    [Token(Token = "0x1700065D")]
    public bool HaveProblems
    {
        [Token(Token = "0x600284C")]
        [Address(RVA = "0x1B06320", Offset = "0x1B04D20", VA = "0x181B06320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600284C token=0x600284C RVA=0x1B06320"); }
        [Token(Token = "0x600284D")]
        [Address(RVA = "0x1B06350", Offset = "0x1B04D50", VA = "0x181B06350")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600284D token=0x600284D RVA=0x1B06350"); }
    }

    [Token(Token = "0x600284E")]
    [Address(RVA = "0x1B06370", Offset = "0x1B04D70", VA = "0x181B06370")]
    public PatrolDataFollower(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600284E token=0x600284E RVA=0x1B06370");
    }

    [Token(Token = "0x600284F")]
    [Address(RVA = "0x1B063D0", Offset = "0x1B04DD0", VA = "0x181B063D0")]
    public void Init(PatrolFollowerType followerType, PatrolMoveBossStayAtPlace simple)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600284F token=0x600284F RVA=0x1B063D0");
    }

    [Token(Token = "0x6002850")]
    [Address(RVA = "0x1B06520", Offset = "0x1B04F20", VA = "0x181B06520")]
    public void Init(PatrolFollowerType followerType, PatrolMoveSimple bossPatrolMoveSimple)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002850 token=0x6002850 RVA=0x1B06520");
    }

    [Token(Token = "0x6002851")]
    [Address(RVA = "0x1B06880", Offset = "0x1B05280", VA = "0x181B06880")]
    public void InitPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002851 token=0x6002851 RVA=0x1B06880");
    }

    [Token(Token = "0x6002852")]
    [Address(RVA = "0x1B06A60", Offset = "0x1B05460", VA = "0x181B06A60")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002852 token=0x6002852 RVA=0x1B06A60");
    }

    [Token(Token = "0x6002853")]
    [Address(RVA = "0x1B06A80", Offset = "0x1B05480", VA = "0x181B06A80")]
    public bool SetTarget(FollowerPatrolTargetStruct trg, Vector3? lookSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002853 token=0x6002853 RVA=0x1B06A80");
    }

    [Token(Token = "0x6002854")]
    [Address(RVA = "0x1B06B60", Offset = "0x1B05560", VA = "0x181B06B60")]
    public void SetProblemsSomebody(bool trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002854 token=0x6002854 RVA=0x1B06B60");
    }

    [Token(Token = "0x6002855")]
    [Address(RVA = "0x1B06B70", Offset = "0x1B05570", VA = "0x181B06B70")]
    public void StopFor(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002855 token=0x6002855 RVA=0x1B06B70");
    }

    [Token(Token = "0x6002856")]
    [Address(RVA = "0x1B06BE0", Offset = "0x1B055E0", VA = "0x181B06BE0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002856 token=0x6002856 RVA=0x1B06BE0");
    }

    [Token(Token = "0x6002857")]
    [Address(RVA = "0x1B06DA0", Offset = "0x1B057A0", VA = "0x181B06DA0")]
    public void SetPeruit(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002857 token=0x6002857 RVA=0x1B06DA0");
    }

    [Token(Token = "0x6002858")]
    [Address(RVA = "0x1B06E00", Offset = "0x1B05800", VA = "0x181B06E00")]
    public void SetFolloweType(bool front)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002858 token=0x6002858 RVA=0x1B06E00");
    }

    [Token(Token = "0x6002859")]
    [Address(RVA = "0x1B06E20", Offset = "0x1B05820", VA = "0x181B06E20")]
    public void SetCloseToTarget(bool closeToPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002859 token=0x6002859 RVA=0x1B06E20");
    }

    [Token(Token = "0x600285A")]
    [Address(RVA = "0x1B06E30", Offset = "0x1B05830", VA = "0x181B06E30")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600285A token=0x600285A RVA=0x1B06E30");
    }

    [Token(Token = "0x600285B")]
    [Address(RVA = "0x1B06E50", Offset = "0x1B05850", VA = "0x181B06E50")]
    private void SetTargetFromSafe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600285B token=0x600285B RVA=0x1B06E50");
    }

    [Token(Token = "0x600285C")]
    [Address(RVA = "0x1B06FA0", Offset = "0x1B059A0", VA = "0x181B06FA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600285C token=0x600285C RVA=0x1B06FA0");
    }
}
