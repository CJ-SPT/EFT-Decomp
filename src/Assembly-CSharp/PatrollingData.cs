// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200057F")]
public class PatrollingData : BotData
{
    [Token(Token = "0x4001E1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public BotPointControl PointControl;

    [Token(Token = "0x4001E1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public PatrolPathControl PatrolPathControl;

    [Token(Token = "0x4001E1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public BotMoveByReservWay MoveByReservWay;

    [Token(Token = "0x4001E1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public IBotOwner _lastFriend;

    [Token(Token = "0x4001E20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private float _nextFriendSearch;

    [Token(Token = "0x4001E21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private float _nextTalk;

    [Token(Token = "0x4001E22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _nextTimeCanRecalc;

    [Token(Token = "0x4001E23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private PatrolStatus _status;

    [Token(Token = "0x4001E24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private PatrolStatus _prevStatus;

    [Token(Token = "0x4001E25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private float _comeTime;

    [Token(Token = "0x4001E26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _reservChoosedTime;

    [Token(Token = "0x4001E27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private bool _needUpdateNextPoint;

    [Token(Token = "0x4001E28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private PatrolLootPointsData _lootData;

    [Token(Token = "0x4001E29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private PatrolExfiltrationPointsData _exfiltrationData;

    [Token(Token = "0x4001E2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private IPatrolMove PatrolMove;

    [Token(Token = "0x4001E2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private IPatrolLook PatrolLook;

    [Token(Token = "0x4001E2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private BotObserveData _botObserveData;

    [Token(Token = "0x4001E2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly List<SuspetionPlace> _suspetionPlaces;

    [Token(Token = "0x4001E2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private float _recheckPeriod;

    [Token(Token = "0x4001E2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<PatrolPointContainer> m_OnPatrolPointCome;

    [Token(Token = "0x4001E30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<PatrolStatus> m_OnStatusChanged;

    [Token(Token = "0x4001E31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly float SpeedPatrol__BackingField;

    [Token(Token = "0x4001E32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private bool IsActivated__BackingField;

    [Token(Token = "0x4001E33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Vector3 CurTargetPoint__BackingField;

    [Token(Token = "0x4001E34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private PatrolPointChooserBasic PointChooser__BackingField;

    [Token(Token = "0x4001E35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private float ComeToPointTime__BackingField;

    [Token(Token = "0x4001E36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private bool _isMethodsInited;

    [Token(Token = "0x17000668")]
    public PatrolLootPointsData LootData
    {
        [Token(Token = "0x60028D4")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060028D4 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lootData;
        }
    }

    [Token(Token = "0x17000669")]
    public PatrolExfiltrationPointsData ExfiltrationData
    {
        [Token(Token = "0x60028D5")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060028D5 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._exfiltrationData;
        }
    }

    [Token(Token = "0x1700066A")]
    public PatrolStatus Status
    {
        [Token(Token = "0x60028DA")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x060028DA nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x60028DB")]
        [Address(RVA = "0x1B14090", Offset = "0x1B12A90", VA = "0x181B14090")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028DB token=0x60028DB RVA=0x1B14090"); }
    }

    [Token(Token = "0x1700066B")]
    public float SpeedPatrol
    {
        [Token(Token = "0x60028DC")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060028DC nativeRVA=0x87D2B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpeedPatrol__BackingField;
        }
    }

    [Token(Token = "0x1700066C")]
    public bool IsActivated
    {
        [Token(Token = "0x60028DD")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060028DD nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActivated__BackingField;
        }
        [Token(Token = "0x60028DE")]
        [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060028DE nativeRVA=0xA8CD00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActivated__BackingField = value;
        }
    }

    [Token(Token = "0x1700066D")]
    public virtual PatrolPointContainer CurPatrolPoint
    {
        [Token(Token = "0x60028DF")]
        [Address(RVA = "0x1B14180", Offset = "0x1B12B80", VA = "0x181B14180", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028DF token=0x60028DF RVA=0x1B14180"); }
    }

    [Token(Token = "0x1700066E")]
    public PatrolWay Way
    {
        [Token(Token = "0x60028E0")]
        [Address(RVA = "0xA468A0", Offset = "0xA452A0", VA = "0x180A468A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E0 token=0x60028E0 RVA=0xA468A0"); }
    }

    [Token(Token = "0x1700066F")]
    public Vector3 CurTargetPoint
    {
        [Token(Token = "0x60028E1")]
        [Address(RVA = "0x1B141A0", Offset = "0x1B12BA0", VA = "0x181B141A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E1 token=0x60028E1 RVA=0x1B141A0"); }
        [Token(Token = "0x60028E2")]
        [Address(RVA = "0x844580", Offset = "0x842F80", VA = "0x180844580")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E2 token=0x60028E2 RVA=0x844580"); }
    }

    [Token(Token = "0x17000670")]
    public PatrolPointChooserBasic PointChooser
    {
        [Token(Token = "0x60028E3")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060028E3 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointChooser__BackingField;
        }
        [Token(Token = "0x60028E4")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E4 token=0x60028E4 RVA=0x722C40"); }
    }

    [Token(Token = "0x17000671")]
    public float ComeToPointTime
    {
        [Token(Token = "0x60028E5")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060028E5 nativeRVA=0x72C4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ComeToPointTime__BackingField;
        }
        [Token(Token = "0x60028E6")]
        [Address(RVA = "0x72C500", Offset = "0x72AF00", VA = "0x18072C500")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060028E6 nativeRVA=0x72C500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ComeToPointTime__BackingField = value;
        }
    }

    [Token(Token = "0x14000049")]
    public event Action<PatrolPointContainer> OnPatrolPointCome
    {
        [Token(Token = "0x60028D6")]
        [Address(RVA = "0x1B13C10", Offset = "0x1B12610", VA = "0x181B13C10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D6 token=0x60028D6 RVA=0x1B13C10"); }
        [Token(Token = "0x60028D7")]
        [Address(RVA = "0x1B13D30", Offset = "0x1B12730", VA = "0x181B13D30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D7 token=0x60028D7 RVA=0x1B13D30"); }
    }

    [Token(Token = "0x1400004A")]
    public event Action<PatrolStatus> OnStatusChanged
    {
        [Token(Token = "0x60028D8")]
        [Address(RVA = "0x1B13E50", Offset = "0x1B12850", VA = "0x181B13E50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D8 token=0x60028D8 RVA=0x1B13E50"); }
        [Token(Token = "0x60028D9")]
        [Address(RVA = "0x1B13F70", Offset = "0x1B12970", VA = "0x181B13F70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D9 token=0x60028D9 RVA=0x1B13F70"); }
    }

    [Token(Token = "0x60028D2")]
    [Address(RVA = "0x1B138B0", Offset = "0x1B122B0", VA = "0x181B138B0")]
    public static PatrollingData Create(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D2 token=0x60028D2 RVA=0x1B138B0");
    }

    [Token(Token = "0x60028D3")]
    [Address(RVA = "0x1B13960", Offset = "0x1B12360", VA = "0x181B13960")]
    public static PatrolPointChooserBasic GetPointChooser(BotOwner bot, PatrolMode mode, [Optional] IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D3 token=0x60028D3 RVA=0x1B13960");
    }

    [Token(Token = "0x60028E7")]
    [Address(RVA = "0x1B141C0", Offset = "0x1B12BC0", VA = "0x181B141C0")]
    public PatrollingData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E7 token=0x60028E7 RVA=0x1B141C0");
    }

    [Token(Token = "0x60028E8")]
    [Address(RVA = "0x1B14570", Offset = "0x1B12F70", VA = "0x181B14570")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E8 token=0x60028E8 RVA=0x1B14570");
    }

    [Token(Token = "0x60028E9")]
    [Address(RVA = "0x1B14CB0", Offset = "0x1B136B0", VA = "0x181B14CB0")]
    public void Unpause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028E9 token=0x60028E9 RVA=0x1B14CB0");
    }

    [Token(Token = "0x60028EA")]
    [Address(RVA = "0x1B14DA0", Offset = "0x1B137A0", VA = "0x181B14DA0")]
    public void SetMode(PatrolMode mode, PatrolPointChooserBasic pointChooser)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028EA token=0x60028EA RVA=0x1B14DA0");
    }

    [Token(Token = "0x60028EB")]
    [Address(RVA = "0x1B15490", Offset = "0x1B13E90", VA = "0x181B15490")]
    public void ManualUpdate(bool canLookAround)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028EB token=0x60028EB RVA=0x1B15490");
    }

    [Token(Token = "0x60028EC")]
    [Address(RVA = "0x1B158F0", Offset = "0x1B142F0", VA = "0x181B158F0")]
    public void ReserveGoNextPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028EC token=0x60028EC RVA=0x1B158F0");
    }

    [Token(Token = "0x60028ED")]
    [Address(RVA = "0x1B15A60", Offset = "0x1B14460", VA = "0x181B15A60")]
    public void MoveUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028ED token=0x60028ED RVA=0x1B15A60");
    }

    [Token(Token = "0x60028EE")]
    [Address(RVA = "0x1B15AB0", Offset = "0x1B144B0", VA = "0x181B15AB0")]
    public void StopAndLookToPoint(Vector3 sPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028EE token=0x60028EE RVA=0x1B15AB0");
    }

    [Token(Token = "0x60028EF")]
    [Address(RVA = "0x1B15B60", Offset = "0x1B14560", VA = "0x181B15B60")]
    public void UpdateObserveWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028EF token=0x60028EF RVA=0x1B15B60");
    }

    [Token(Token = "0x60028F0")]
    [Address(RVA = "0x1B15B80", Offset = "0x1B14580", VA = "0x181B15B80")]
    public void ComeToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F0 token=0x60028F0 RVA=0x1B15B80");
    }

    [Token(Token = "0x60028F1")]
    [Address(RVA = "0x1B161A0", Offset = "0x1B14BA0", VA = "0x181B161A0")]
    public void GoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F1 token=0x60028F1 RVA=0x1B161A0");
    }

    [Token(Token = "0x60028F2")]
    [Address(RVA = "0x1B162D0", Offset = "0x1B14CD0", VA = "0x181B162D0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F2 token=0x60028F2 RVA=0x1B162D0");
    }

    [Token(Token = "0x60028F3")]
    [Address(RVA = "0x1B162F0", Offset = "0x1B14CF0", VA = "0x181B162F0")]
    public void FindNextPoint(bool withSetting, bool withoutNext, [Optional] PatrolPointFilterDelegate pointFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F3 token=0x60028F3 RVA=0x1B162F0");
    }

    [Token(Token = "0x60028F4")]
    [Address(RVA = "0x1B16340", Offset = "0x1B14D40", VA = "0x181B16340")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F4 token=0x60028F4 RVA=0x1B16340");
    }

    [Token(Token = "0x60028F5")]
    [Address(RVA = "0x1B16350", Offset = "0x1B14D50", VA = "0x181B16350")]
    public void DrawGizomsSelectedFromBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F5 token=0x60028F5 RVA=0x1B16350");
    }

    [Token(Token = "0x60028F6")]
    [Address(RVA = "0x1B16B80", Offset = "0x1B15580", VA = "0x181B16B80")]
    public void SetTargetMoveSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F6 token=0x60028F6 RVA=0x1B16B80");
    }

    [Token(Token = "0x60028F7")]
    [Address(RVA = "0x1B16BB0", Offset = "0x1B155B0", VA = "0x181B16BB0")]
    public void RefreshStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F7 token=0x60028F7 RVA=0x1B16BB0");
    }

    [Token(Token = "0x60028F8")]
    [Address(RVA = "0x1B16C10", Offset = "0x1B15610", VA = "0x181B16C10")]
    protected void PointSetted(PatrolPointContainer point, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F8 token=0x60028F8 RVA=0x1B16C10");
    }

    [Token(Token = "0x60028F9")]
    [Address(RVA = "0x1B16FF0", Offset = "0x1B159F0", VA = "0x181B16FF0")]
    private Vector3 LastTargetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028F9 token=0x60028F9 RVA=0x1B16FF0");
    }

    [Token(Token = "0x60028FA")]
    [Address(RVA = "0x1B17070", Offset = "0x1B15A70", VA = "0x181B17070")]
    private void OnPeaceChange(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FA token=0x60028FA RVA=0x1B17070");
    }

    [Token(Token = "0x60028FB")]
    [Address(RVA = "0x1226500", Offset = "0x1224F00", VA = "0x181226500")]
    private void WayChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FB token=0x60028FB RVA=0x1226500");
    }

    [Token(Token = "0x60028FC")]
    [Address(RVA = "0x1B170D0", Offset = "0x1B15AD0", VA = "0x181B170D0")]
    private void UpdateTimerRecheckStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FC token=0x60028FC RVA=0x1B170D0");
    }

    [Token(Token = "0x60028FD")]
    [Address(RVA = "0x1B172B0", Offset = "0x1B15CB0", VA = "0x181B172B0")]
    private void BossGoNextPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FD token=0x60028FD RVA=0x1B172B0");
    }

    [Token(Token = "0x60028FE")]
    [Address(RVA = "0x1B17380", Offset = "0x1B15D80", VA = "0x181B17380")]
    public void TryToTalk(bool bigDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FE token=0x60028FE RVA=0x1B17380");
    }

    [Token(Token = "0x60028FF")]
    [Address(RVA = "0x1B175A0", Offset = "0x1B15FA0", VA = "0x181B175A0")]
    private void LookToFriend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028FF token=0x60028FF RVA=0x1B175A0");
    }

    [Token(Token = "0x6002900")]
    [Address(RVA = "0x1B178C0", Offset = "0x1B162C0", VA = "0x181B178C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002900 token=0x6002900 RVA=0x1B178C0");
    }

    [Token(Token = "0x6002901")]
    [Address(RVA = "0x1B17AE0", Offset = "0x1B164E0", VA = "0x181B17AE0")]
    [CompilerGenerated]
    private void _003CComeToPoint_003Eb__67_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002901 token=0x6002901 RVA=0x1B17AE0");
    }

    [Token(Token = "0x6002902")]
    [Address(RVA = "0x1B17BB0", Offset = "0x1B165B0", VA = "0x181B17BB0")]
    [CompilerGenerated]
    private void _003CComeToPoint_003Eb__67_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002902 token=0x6002902 RVA=0x1B17BB0");
    }

    [Token(Token = "0x6002903")]
    [Address(RVA = "0x1B17C80", Offset = "0x1B16680", VA = "0x181B17C80")]
    [CompilerGenerated]
    private void _003CComeToPoint_003Eb__67_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002903 token=0x6002903 RVA=0x1B17C80");
    }

    [Token(Token = "0x6002904")]
    [Address(RVA = "0x1B17D20", Offset = "0x1B16720", VA = "0x181B17D20")]
    [CompilerGenerated]
    private void _003CComeToPoint_003Eb__67_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002904 token=0x6002904 RVA=0x1B17D20");
    }
}
