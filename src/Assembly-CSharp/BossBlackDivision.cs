// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D3")]
public class BossBlackDivision : ABossLogic
{
    [Token(Token = "0x20002D4")]
    public enum EBlackDivisionLogic
    {
        [Token(Token = "0x4000EA3")]
        defence,

        [Token(Token = "0x4000EA4")]
        assault,

        [Token(Token = "0x4000EA5")]
        flank,

        [Token(Token = "0x4000EA6")]
        supressAssault,
    }

    [Token(Token = "0x4000E7B")]
    [FieldOffset(Offset = "0x20")]
    private EBlackDivisionLogic _status;

    [Token(Token = "0x4000E7C")]
    [FieldOffset(Offset = "0x24")]
    private float _lastStatusChnage;

    [Token(Token = "0x4000E7D")]
    [FieldOffset(Offset = "0x28")]
    private float CONTROL_BUILDING_DISTANCE;

    [Token(Token = "0x4000E7E")]
    [FieldOffset(Offset = "0x2C")]
    private float _atBuildingCheck;

    [Token(Token = "0x4000E7F")]
    [FieldOffset(Offset = "0x30")]
    public bool InFight;

    [Token(Token = "0x4000E80")]
    [FieldOffset(Offset = "0x31")]
    public bool _noAttackAi;

    [Token(Token = "0x4000E81")]
    [FieldOffset(Offset = "0x32")]
    private bool _lastAtBuilding;

    [Token(Token = "0x4000E82")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 _areaCenter;

    [Token(Token = "0x4000E83")]
    [FieldOffset(Offset = "0x40")]
    private BossBlackDivisionSuppress _suppress;

    [Token(Token = "0x4000E84")]
    [FieldOffset(Offset = "0x48")]
    private BossBlackDivisionPatrol _patrol;

    [Token(Token = "0x4000E85")]
    [FieldOffset(Offset = "0x50")]
    private int _areaId;

    [Token(Token = "0x4000E86")]
    private const float TIME_TO_PERSUIT = 80f;

    [Token(Token = "0x4000E87")]
    private const float SDIST_TO_WORK_WITH_BODY = 400f;

    [Token(Token = "0x4000E88")]
    private const float IS_RUN_CHECK_TOO_LONG_CHECK_TIME = 15f;

    [Token(Token = "0x4000E89")]
    private const float ENEMY_NOT_SEE_TO_ATTACK = 9f;

    [Token(Token = "0x4000E8A")]
    private const float ENEMY_NOT_SEE_TO_ATTACK_MAX = 40f;

    [Token(Token = "0x4000E8B")]
    private const float SDIST_TO_SUPPRESS_FROM_ATTACK = 10000f;

    [Token(Token = "0x4000E8C")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 _lastEnemyPos;

    [Token(Token = "0x4000E8D")]
    [FieldOffset(Offset = "0x60")]
    private int _lastEnemyId;

    [Token(Token = "0x4000E8E")]
    [FieldOffset(Offset = "0x64")]
    private float _lastEnemyCheck;

    [Token(Token = "0x4000E8F")]
    [FieldOffset(Offset = "0x68")]
    private float _lastChnageStatusToAssault;

    [Token(Token = "0x4000E90")]
    [FieldOffset(Offset = "0x6C")]
    public bool IsEnemyRun;

    [Token(Token = "0x4000E91")]
    [FieldOffset(Offset = "0x6D")]
    private bool _isUnderAttack;

    [Token(Token = "0x4000E92")]
    [FieldOffset(Offset = "0x70")]
    private float _endUnderAttack;

    [Token(Token = "0x4000E93")]
    [FieldOffset(Offset = "0x74")]
    private float _nextCheck;

    [Token(Token = "0x4000E94")]
    [FieldOffset(Offset = "0x78")]
    private AIPeriodAction _enemyRunCheck;

    [Token(Token = "0x4000E95")]
    [FieldOffset(Offset = "0x80")]
    private AIPeriodAction _assaultCheck;

    [Token(Token = "0x4000E96")]
    [FieldOffset(Offset = "0x88")]
    private AIPeriodAction _canStartAssaultTackticCheck;

    [Token(Token = "0x4000E97")]
    [FieldOffset(Offset = "0x90")]
    private AIPeriodAction _flankCheck;

    [Token(Token = "0x4000E98")]
    [FieldOffset(Offset = "0x98")]
    private AIPeriodAction _deadBodyCheck;

    [Token(Token = "0x4000E99")]
    [FieldOffset(Offset = "0xA0")]
    private IBotOwner _botWithBody;

    [Token(Token = "0x4000E9A")]
    [FieldOffset(Offset = "0xA8")]
    private Dictionary<IBotOwner, FloatContainer> _readyToAttack;

    [Token(Token = "0x4000E9B")]
    private const float ASSAULT_DELTA_NO_SEE_TO_ATTACK = 5f;

    [Token(Token = "0x4000E9C")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<BossBlackDivision, IPlayer> m_OnDoDefence;

    [Token(Token = "0x4000E9D")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<BossBlackDivision, IPlayer> m_OnDoAssault;

    [Token(Token = "0x4000E9E")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<BossBlackDivision, IPlayer> m_OnDoFlank;

    [Token(Token = "0x4000E9F")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action<BossBlackDivision, IPlayer> m_OnDoSuppressAssault;

    [Token(Token = "0x4000EA0")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Vector3? FlankPoint__BackingField;

    [Token(Token = "0x4000EA1")]
    [FieldOffset(Offset = "0xE0")]
    private bool _havePlaceToDef;

    [Token(Token = "0x17000426")]
    public bool UnderAttack
    {
        [Token(Token = "0x60010CA")]
        [Address(RVA = "0x8F0EA0", Offset = "0x8EF8A0", VA = "0x1808F0EA0")]
        get
        {
            // Reimplemented token=0x060010CA nativeRVA=0x8F0EA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isUnderAttack;
        }
    }

    [Token(Token = "0x17000427")]
    public int AreaId
    {
        [Token(Token = "0x60010CB")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get
        {
            // Reimplemented token=0x060010CB nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaId;
        }
    }

    [Token(Token = "0x17000428")]
    public Vector3 AreaCenter
    {
        [Token(Token = "0x60010CC")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010CC token=0x60010CC RVA=0xDC7250"); }
    }

    [Token(Token = "0x17000429")]
    public BossBlackDivisionPatrol Patrol
    {
        [Token(Token = "0x60010CD")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060010CD nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._patrol;
        }
    }

    [Token(Token = "0x1700042A")]
    public BotsGroup Group
    {
        [Token(Token = "0x60010D6")]
        [Address(RVA = "0x244C680", Offset = "0x244B080", VA = "0x18244C680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D6 token=0x60010D6 RVA=0x244C680"); }
    }

    [Token(Token = "0x1700042B")]
    private BotBlackDivisionController _controller
    {
        [Token(Token = "0x60010D7")]
        [Address(RVA = "0x244C6A0", Offset = "0x244B0A0", VA = "0x18244C6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D7 token=0x60010D7 RVA=0x244C6A0"); }
    }

    [Token(Token = "0x1700042C")]
    public Vector3? FlankPoint
    {
        [Token(Token = "0x60010D8")]
        [Address(RVA = "0x244C6E0", Offset = "0x244B0E0", VA = "0x18244C6E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D8 token=0x60010D8 RVA=0x244C6E0"); }
        [Token(Token = "0x60010D9")]
        [Address(RVA = "0x244C6F0", Offset = "0x244B0F0", VA = "0x18244C6F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D9 token=0x60010D9 RVA=0x244C6F0"); }
    }

    [Token(Token = "0x1700042D")]
    public bool HavePlaceToDef
    {
        [Token(Token = "0x60010DA")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0")]
        get
        {
            // Reimplemented token=0x060010DA nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._havePlaceToDef;
        }
    }

    [Token(Token = "0x1700042E")]
    public EBlackDivisionLogic Status
    {
        [Token(Token = "0x60010DB")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060010DB nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x60010DC")]
        [Address(RVA = "0x244C700", Offset = "0x244B100", VA = "0x18244C700")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DC token=0x60010DC RVA=0x244C700"); }
    }

    [Token(Token = "0x14000017")]
    public event Action<BossBlackDivision, IPlayer> OnDoDefence
    {
        [Token(Token = "0x60010CE")]
        [Address(RVA = "0x244BD80", Offset = "0x244A780", VA = "0x18244BD80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010CE token=0x60010CE RVA=0x244BD80"); }
        [Token(Token = "0x60010CF")]
        [Address(RVA = "0x244BEA0", Offset = "0x244A8A0", VA = "0x18244BEA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010CF token=0x60010CF RVA=0x244BEA0"); }
    }

    [Token(Token = "0x14000018")]
    public event Action<BossBlackDivision, IPlayer> OnDoAssault
    {
        [Token(Token = "0x60010D0")]
        [Address(RVA = "0x244BFC0", Offset = "0x244A9C0", VA = "0x18244BFC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D0 token=0x60010D0 RVA=0x244BFC0"); }
        [Token(Token = "0x60010D1")]
        [Address(RVA = "0x244C0E0", Offset = "0x244AAE0", VA = "0x18244C0E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D1 token=0x60010D1 RVA=0x244C0E0"); }
    }

    [Token(Token = "0x14000019")]
    public event Action<BossBlackDivision, IPlayer> OnDoFlank
    {
        [Token(Token = "0x60010D2")]
        [Address(RVA = "0x244C200", Offset = "0x244AC00", VA = "0x18244C200")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D2 token=0x60010D2 RVA=0x244C200"); }
        [Token(Token = "0x60010D3")]
        [Address(RVA = "0x244C320", Offset = "0x244AD20", VA = "0x18244C320")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D3 token=0x60010D3 RVA=0x244C320"); }
    }

    [Token(Token = "0x1400001A")]
    public event Action<BossBlackDivision, IPlayer> OnDoSuppressAssault
    {
        [Token(Token = "0x60010D4")]
        [Address(RVA = "0x244C440", Offset = "0x244AE40", VA = "0x18244C440")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D4 token=0x60010D4 RVA=0x244C440"); }
        [Token(Token = "0x60010D5")]
        [Address(RVA = "0x244C560", Offset = "0x244AF60", VA = "0x18244C560")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D5 token=0x60010D5 RVA=0x244C560"); }
    }

    [Token(Token = "0x60010DD")]
    [Address(RVA = "0x244C770", Offset = "0x244B170", VA = "0x18244C770", Slot = "9")]
    public override void CopyData(ABossLogic bossBossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DD token=0x60010DD RVA=0x244C770");
    }

    [Token(Token = "0x60010DE")]
    [Address(RVA = "0x244C8E0", Offset = "0x244B2E0", VA = "0x18244C8E0")]
    public bool CanDoPersuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DE token=0x60010DE RVA=0x244C8E0");
    }

    [Token(Token = "0x60010DF")]
    [Address(RVA = "0x244C9B0", Offset = "0x244B3B0", VA = "0x18244C9B0")]
    public bool HaveDeadBody(out Vector3 posDeadBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DF token=0x60010DF RVA=0x244C9B0");
    }

    [Token(Token = "0x60010E0")]
    [Address(RVA = "0x244CC40", Offset = "0x244B640", VA = "0x18244CC40")]
    private void PeriodCheckOnDeadBodies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E0 token=0x60010E0 RVA=0x244CC40");
    }

    [Token(Token = "0x60010E1")]
    [Address(RVA = "0x244CF60", Offset = "0x244B960", VA = "0x18244CF60")]
    public BossBlackDivision(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E1 token=0x60010E1 RVA=0x244CF60");
    }

    [Token(Token = "0x60010E2")]
    [Address(RVA = "0x244D750", Offset = "0x244C150", VA = "0x18244D750")]
    private bool DistEnemyCheckOnControlBuilding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E2 token=0x60010E2 RVA=0x244D750");
    }

    [Token(Token = "0x60010E3")]
    [Address(RVA = "0x244D790", Offset = "0x244C190", VA = "0x18244D790")]
    private void TryFoundAIPlaceToDef()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E3 token=0x60010E3 RVA=0x244D790");
    }

    [Token(Token = "0x60010E4")]
    [Address(RVA = "0x244D7A0", Offset = "0x244C1A0", VA = "0x18244D7A0")]
    private void TryFoundArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E4 token=0x60010E4 RVA=0x244D7A0");
    }

    [Token(Token = "0x60010E5")]
    [Address(RVA = "0x244D9B0", Offset = "0x244C3B0", VA = "0x18244D9B0")]
    private void FoundAreaCOntrols(AIPlaceInfo aiPlaceInfo, AIPlaceInfoLogicBlackDivision infoLogicBlack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E5 token=0x60010E5 RVA=0x244D9B0");
    }

    [Token(Token = "0x60010E6")]
    [Address(RVA = "0x244DC60", Offset = "0x244C660", VA = "0x18244DC60")]
    private void CanStartAssaultTackticCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E6 token=0x60010E6 RVA=0x244DC60");
    }

    [Token(Token = "0x60010E7")]
    [Address(RVA = "0x244DDD0", Offset = "0x244C7D0", VA = "0x18244DDD0", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E7 token=0x60010E7 RVA=0x244DDD0");
    }

    [Token(Token = "0x60010E8")]
    [Address(RVA = "0x244DF60", Offset = "0x244C960", VA = "0x18244DF60")]
    private void FlankPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E8 token=0x60010E8 RVA=0x244DF60");
    }

    [Token(Token = "0x60010E9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void AssaultPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E9 token=0x60010E9 RVA=0x6C2000");
    }

    [Token(Token = "0x60010EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EA token=0x60010EA RVA=0x6C2000");
    }

    [Token(Token = "0x60010EB")]
    [Address(RVA = "0x244E0F0", Offset = "0x244CAF0", VA = "0x18244E0F0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EB token=0x60010EB RVA=0x244E0F0");
    }

    [Token(Token = "0x60010EC")]
    [Address(RVA = "0x244E2F0", Offset = "0x244CCF0", VA = "0x18244E2F0")]
    private void UpdateLogicsChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EC token=0x60010EC RVA=0x244E2F0");
    }

    [Token(Token = "0x60010ED")]
    [Address(RVA = "0x244E400", Offset = "0x244CE00", VA = "0x18244E400")]
    private void UpdateFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010ED token=0x60010ED RVA=0x244E400");
    }

    [Token(Token = "0x60010EE")]
    [Address(RVA = "0x244E430", Offset = "0x244CE30", VA = "0x18244E430")]
    private void UpdateAssaultChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EE token=0x60010EE RVA=0x244E430");
    }

    [Token(Token = "0x60010EF")]
    [Address(RVA = "0x244E470", Offset = "0x244CE70", VA = "0x18244E470")]
    private void UpdateDefenceChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010EF token=0x60010EF RVA=0x244E470");
    }

    [Token(Token = "0x60010F0")]
    [Address(RVA = "0x244E4C0", Offset = "0x244CEC0", VA = "0x18244E4C0")]
    private void PeriodAskHelp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F0 token=0x60010F0 RVA=0x244E4C0");
    }

    [Token(Token = "0x60010F1")]
    [Address(RVA = "0x244E9A0", Offset = "0x244D3A0", VA = "0x18244E9A0")]
    private void IsEnemyRunCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F1 token=0x60010F1 RVA=0x244E9A0");
    }

    [Token(Token = "0x60010F2")]
    [Address(RVA = "0x244EB50", Offset = "0x244D550", VA = "0x18244EB50")]
    public bool CanStartAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F2 token=0x60010F2 RVA=0x244EB50");
    }

    [Token(Token = "0x60010F3")]
    [Address(RVA = "0x244ED30", Offset = "0x244D730", VA = "0x18244ED30")]
    public void BecomeUnderAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F3 token=0x60010F3 RVA=0x244ED30");
    }

    [Token(Token = "0x60010F4")]
    [Address(RVA = "0x244EDD0", Offset = "0x244D7D0", VA = "0x18244EDD0")]
    private bool IsReadyToAssault(IBotOwner mem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F4 token=0x60010F4 RVA=0x244EDD0");
    }

    [Token(Token = "0x60010F5")]
    [Address(RVA = "0x244EEB0", Offset = "0x244D8B0", VA = "0x18244EEB0")]
    public void ReadyToAttack(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F5 token=0x60010F5 RVA=0x244EEB0");
    }

    [Token(Token = "0x60010F6")]
    [Address(RVA = "0x244EFB0", Offset = "0x244D9B0", VA = "0x18244EFB0")]
    public void DoDefence(int objCoverGroupId, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F6 token=0x60010F6 RVA=0x244EFB0");
    }

    [Token(Token = "0x60010F7")]
    [Address(RVA = "0x244F190", Offset = "0x244DB90", VA = "0x18244F190")]
    public void DoAssaultSuppress(int objCoverGroupId, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F7 token=0x60010F7 RVA=0x244F190");
    }

    [Token(Token = "0x60010F8")]
    [Address(RVA = "0x244F380", Offset = "0x244DD80", VA = "0x18244F380")]
    public void DoAssault(int objCoverGroupId, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F8 token=0x60010F8 RVA=0x244F380");
    }

    [Token(Token = "0x60010F9")]
    [Address(RVA = "0x244F5C0", Offset = "0x244DFC0", VA = "0x18244F5C0")]
    public void DoFlank(int coverGroupId, IPlayer trg, Vector3? flankPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F9 token=0x60010F9 RVA=0x244F5C0");
    }

    [Token(Token = "0x60010FA")]
    [Address(RVA = "0x244F830", Offset = "0x244E230", VA = "0x18244F830", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FA token=0x60010FA RVA=0x244F830");
    }

    [Token(Token = "0x60010FB")]
    [Address(RVA = "0x244F8E0", Offset = "0x244E2E0", VA = "0x18244F8E0")]
    private void OnMemberRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FB token=0x60010FB RVA=0x244F8E0");
    }

    [Token(Token = "0x60010FC")]
    [Address(RVA = "0x244F950", Offset = "0x244E350", VA = "0x18244F950")]
    public bool CanGoWithSupperss(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FC token=0x60010FC RVA=0x244F950");
    }

    [Token(Token = "0x60010FD")]
    [Address(RVA = "0x244F970", Offset = "0x244E370", VA = "0x18244F970")]
    public void StartWithSup(int ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FD token=0x60010FD RVA=0x244F970");
    }

    [Token(Token = "0x60010FE")]
    [Address(RVA = "0x244FB00", Offset = "0x244E500", VA = "0x18244FB00")]
    public void StopWithSup(int ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FE token=0x60010FE RVA=0x244FB00");
    }

    [Token(Token = "0x60010FF")]
    [Address(RVA = "0x244FB60", Offset = "0x244E560", VA = "0x18244FB60")]
    public bool ShouldControlBuilding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010FF token=0x60010FF RVA=0x244FB60");
    }
}
