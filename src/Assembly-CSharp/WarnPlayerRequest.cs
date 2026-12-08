// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000600")]
public class WarnPlayerRequest
{
    [Token(Token = "0x40020AA")]
    private const float TIME_TO_SHOOT = 3f;

    [Token(Token = "0x40020AB")]
    private const float TIME_TO_SHOW_AND_SAY = 3f;

    [Token(Token = "0x40020AC")]
    private const int TRIGGER_DOWN_TO_COMPLETE = 3;

    [Token(Token = "0x40020AD")]
    [FieldOffset(Offset = "0x10")]
    private float _comeToPointTime;

    [Token(Token = "0x40020AE")]
    [FieldOffset(Offset = "0x14")]
    private float _nextUpdTimer;

    [Token(Token = "0x40020AF")]
    [FieldOffset(Offset = "0x18")]
    private float _sayTime;

    [Token(Token = "0x40020B0")]
    [FieldOffset(Offset = "0x1C")]
    private float _sayTime2;

    [Token(Token = "0x40020B1")]
    [FieldOffset(Offset = "0x20")]
    private int actionsDone;

    [Token(Token = "0x40020B2")]
    [FieldOffset(Offset = "0x24")]
    private int shootsDone;

    [Token(Token = "0x40020B3")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _cachedPointToShoot;

    [Token(Token = "0x40020B4")]
    [FieldOffset(Offset = "0x34")]
    private float _stayEndTime;

    [Token(Token = "0x40020B5")]
    [FieldOffset(Offset = "0x38")]
    private bool _isStopSays;

    [Token(Token = "0x40020B6")]
    [FieldOffset(Offset = "0x39")]
    private bool _isStopSays2;

    [Token(Token = "0x40020B7")]
    [FieldOffset(Offset = "0x40")]
    private EnemyInfo warnTargetEnemyInfo;

    [Token(Token = "0x40020B8")]
    [FieldOffset(Offset = "0x48")]
    private readonly float WARN_TARGET_VISION_CHECK_PERIOD;

    [Token(Token = "0x40020B9")]
    [FieldOffset(Offset = "0x4C")]
    private readonly float SDIST_TO_POSSIBLE_START_WARNING;

    [Token(Token = "0x40020BA")]
    [FieldOffset(Offset = "0x50")]
    private float _lastWarnTargetVisionCheck;

    [Token(Token = "0x40020BB")]
    [FieldOffset(Offset = "0x54")]
    private bool _cachedCheckLookToWarnTarget;

    [Token(Token = "0x40020BC")]
    [FieldOffset(Offset = "0x58")]
    private float _outDist;

    [Token(Token = "0x40020BD")]
    [FieldOffset(Offset = "0x5C")]
    private float _nextCloseCheck;

    [Token(Token = "0x40020BE")]
    [FieldOffset(Offset = "0x60")]
    private bool _isClose;

    [Token(Token = "0x40020BF")]
    [FieldOffset(Offset = "0x68")]
    private readonly PlayerWarnData _dataWarn;

    [Token(Token = "0x40020C0")]
    [FieldOffset(Offset = "0x70")]
    private int _preferableExecuter;

    [Token(Token = "0x40020C1")]
    [FieldOffset(Offset = "0x74")]
    private float _endPreferableExecuterPeriod;

    [Token(Token = "0x40020C2")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly IPlayer playerToWarn__BackingField;

    [Token(Token = "0x40020C3")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private StateWarnPlayer StateWarnPlayer__BackingField;

    [Token(Token = "0x40020C4")]
    [FieldOffset(Offset = "0x84")]
    private bool CanExecuteByMyself;

    [Token(Token = "0x40020C5")]
    [FieldOffset(Offset = "0x85")]
    private bool EndIfCantExecute;

    [Token(Token = "0x40020C6")]
    [FieldOffset(Offset = "0x88")]
    private BotOwner Executor;

    [Token(Token = "0x40020C7")]
    [FieldOffset(Offset = "0x90")]
    private float _takenTime;

    [Token(Token = "0x17000780")]
    public IPlayer playerToWarn
    {
        [Token(Token = "0x6002D97")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D97 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.playerToWarn__BackingField;
        }
    }

    [Token(Token = "0x17000781")]
    public StateWarnPlayer StateWarnPlayer
    {
        [Token(Token = "0x6002D98")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D98 nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateWarnPlayer__BackingField;
        }
        [Token(Token = "0x6002D99")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002D99 nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StateWarnPlayer__BackingField = value;
        }
    }

    [Token(Token = "0x17000782")]
    public float EndTime
    {
        [Token(Token = "0x6002D9A")]
        [Address(RVA = "0x1B850A0", Offset = "0x1B83AA0", VA = "0x181B850A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9A token=0x6002D9A RVA=0x1B850A0"); }
    }

    [Token(Token = "0x6002D9B")]
    [Address(RVA = "0x1B850C0", Offset = "0x1B83AC0", VA = "0x181B850C0")]
    public WarnPlayerRequest(BotOwner executor, IPlayer player, PlayerWarnData dataWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9B token=0x6002D9B RVA=0x1B850C0");
    }

    [Token(Token = "0x6002D9C")]
    [Address(RVA = "0x1B85630", Offset = "0x1B84030", VA = "0x181B85630")]
    public void SetWarnStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9C token=0x6002D9C RVA=0x1B85630");
    }

    [Token(Token = "0x6002D9D")]
    [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
    public Vector3 PointToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9D token=0x6002D9D RVA=0xDC7230");
    }

    [Token(Token = "0x6002D9E")]
    [Address(RVA = "0x1B856A0", Offset = "0x1B840A0", VA = "0x181B856A0")]
    private float DistToWarningDelta(BotOwner executor, IPlayer playerToWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9E token=0x6002D9E RVA=0x1B856A0");
    }

    [Token(Token = "0x6002D9F")]
    [Address(RVA = "0x1B85790", Offset = "0x1B84190", VA = "0x181B85790")]
    private float DistToWarningUsec(BotOwner executor, IPlayer playerToWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D9F token=0x6002D9F RVA=0x1B85790");
    }

    [Token(Token = "0x6002DA0")]
    [Address(RVA = "0x1B85870", Offset = "0x1B84270", VA = "0x181B85870")]
    private float DistToWarningBear(BotOwner executor, IPlayer playerToWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA0 token=0x6002DA0 RVA=0x1B85870");
    }

    [Token(Token = "0x6002DA1")]
    [Address(RVA = "0x1B85950", Offset = "0x1B84350", VA = "0x181B85950")]
    private float DistToWarning(BotOwner executor, IPlayer playerToWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA1 token=0x6002DA1 RVA=0x1B85950");
    }

    [Token(Token = "0x6002DA2")]
    [Address(RVA = "0x1B85A30", Offset = "0x1B84430", VA = "0x181B85A30")]
    public bool ShouldWarnFromCurrentPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA2 token=0x6002DA2 RVA=0x1B85A30");
    }

    [Token(Token = "0x6002DA3")]
    [Address(RVA = "0x1B85C80", Offset = "0x1B84680", VA = "0x181B85C80")]
    public bool ShallEndStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA3 token=0x6002DA3 RVA=0x1B85C80");
    }

    [Token(Token = "0x6002DA4")]
    [Address(RVA = "0x1B85DA0", Offset = "0x1B847A0", VA = "0x181B85DA0")]
    public bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA4 token=0x6002DA4 RVA=0x1B85DA0");
    }

    [Token(Token = "0x6002DA5")]
    [Address(RVA = "0x1B85ED0", Offset = "0x1B848D0", VA = "0x181B85ED0")]
    public bool UpdateSay(bool onlyRoger = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA5 token=0x6002DA5 RVA=0x1B85ED0");
    }

    [Token(Token = "0x6002DA6")]
    [Address(RVA = "0x1B86170", Offset = "0x1B84B70", VA = "0x181B86170")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA6 token=0x6002DA6 RVA=0x1B86170");
    }

    [Token(Token = "0x6002DA7")]
    [Address(RVA = "0x1B86480", Offset = "0x1B84E80", VA = "0x181B86480")]
    public void NextState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA7 token=0x6002DA7 RVA=0x1B86480");
    }

    [Token(Token = "0x6002DA8")]
    [Address(RVA = "0x1B865F0", Offset = "0x1B84FF0", VA = "0x181B865F0")]
    private bool IsDistTooFar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA8 token=0x6002DA8 RVA=0x1B865F0");
    }

    [Token(Token = "0x6002DA9")]
    [Address(RVA = "0x1B86A00", Offset = "0x1B85400", VA = "0x181B86A00")]
    private void CachePointToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DA9 token=0x6002DA9 RVA=0x1B86A00");
    }

    [Token(Token = "0x6002DAA")]
    [Address(RVA = "0x1B86B30", Offset = "0x1B85530", VA = "0x181B86B30")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DAA token=0x6002DAA RVA=0x1B86B30");
    }

    [Token(Token = "0x6002DAB")]
    [Address(RVA = "0x1B86B70", Offset = "0x1B85570", VA = "0x181B86B70")]
    private void SayMutterOrRoger(bool onlyRoger = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DAB token=0x6002DAB RVA=0x1B86B70");
    }

    [Token(Token = "0x6002DAC")]
    [Address(RVA = "0x1B86C70", Offset = "0x1B85670", VA = "0x181B86C70")]
    private void ReactBotPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DAC token=0x6002DAC RVA=0x1B86C70");
    }

    [Token(Token = "0x6002DAD")]
    [Address(RVA = "0x1B86F60", Offset = "0x1B85960", VA = "0x181B86F60")]
    private bool IsPointEnoughFarAwayFromBoss(PatrolPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DAD token=0x6002DAD RVA=0x1B86F60");
    }

    [Token(Token = "0x6002DAE")]
    [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
    private bool CheckDistToBoss()
    {
        // Reimplemented token=0x06002DAE nativeRVA=0x8C8230.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._isClose;
    }

    [Token(Token = "0x6002DAF")]
    [Address(RVA = "0x1B871A0", Offset = "0x1B85BA0", VA = "0x181B871A0")]
    private void Randomize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DAF token=0x6002DAF RVA=0x1B871A0");
    }

    [Token(Token = "0x6002DB0")]
    [Address(RVA = "0x1B87630", Offset = "0x1B86030", VA = "0x181B87630")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB0 token=0x6002DB0 RVA=0x1B87630");
    }
}
