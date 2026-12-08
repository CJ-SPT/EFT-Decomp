// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Interactive;
using EFT.UI;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200186C")]
[ScriptOrder(-500)]
public abstract class AbstractGame : MonoBehaviour, IGame, IDisposable
{
    [Token(Token = "0x200186D")]
    [CompilerGenerated]
    private sealed class _003CLateFixedUpdateWorker_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400917E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400917F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AbstractGame _003C_003E4__this;

        [Token(Token = "0x170017E0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6009BCD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCD token=0x6009BCD RVA=0x765DD0"); }
        }

        [Token(Token = "0x170017E1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6009BCF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCF token=0x6009BCF RVA=0x765DD0"); }
        }

        [Token(Token = "0x6009BCA")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLateFixedUpdateWorker_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCA token=0x6009BCA RVA=0x6C2010");
        }

        [Token(Token = "0x6009BCB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCB token=0x6009BCB RVA=0x6C2000");
        }

        [Token(Token = "0x6009BCC")]
        [Address(RVA = "0x254E1F0", Offset = "0x254CBF0", VA = "0x18254E1F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCC token=0x6009BCC RVA=0x254E1F0");
        }

        [Token(Token = "0x6009BCE")]
        [Address(RVA = "0x254E2D0", Offset = "0x254CCD0", VA = "0x18254E2D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BCE token=0x6009BCE RVA=0x254E2D0");
        }
    }

    [Token(Token = "0x4009170")]
    protected const string HALLOWEEN_PREFAB_PATH = "Prefabs/HALLOWEEN_CONTROLLER";

    [Token(Token = "0x4009171")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _lateUpdateIsOkPrevFrame;

    [Token(Token = "0x4009172")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly WaitForFixedUpdate _waitForFixedUpdate;

    [Token(Token = "0x4009173")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x4009174")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool ReadyToPlay__BackingField;

    [Token(Token = "0x4009175")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private GameStatus Status__BackingField;

    [Token(Token = "0x4009176")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private GameTimer GameTimer__BackingField;

    [Token(Token = "0x4009177")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private EGameType GameType__BackingField;

    [Token(Token = "0x4009178")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private float _cachedPastTime;

    [Token(Token = "0x4009179")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _pastTimeCached;

    [Token(Token = "0x400917A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private EUpdateQueue UpdateQueue__BackingField;

    [Token(Token = "0x400917B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<EGameType> m_OnGameTypeSetted;

    [Token(Token = "0x400917C")]
    public const float MAX_FIXED_DELTA_TIME = 0.05f;

    [Token(Token = "0x400917D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<EMatchingStage, float?> m_OnMatchingStatusChanged;

    [Token(Token = "0x170017CF")]
    public bool ReadyToPlay
    {
        [Token(Token = "0x6009BA5")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BA5 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReadyToPlay__BackingField;
        }
        [Token(Token = "0x6009BA6")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06009BA6 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReadyToPlay__BackingField = value;
        }
    }

    [Token(Token = "0x170017D0")]
    public GameStatus Status
    {
        [Token(Token = "0x6009BA7")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BA7 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x6009BA8")]
        [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06009BA8 nativeRVA=0x871A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x170017D1")]
    public GameTimer GameTimer
    {
        [Token(Token = "0x6009BA9")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BA9 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameTimer__BackingField;
        }
        [Token(Token = "0x6009BAA")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BAA token=0x6009BAA RVA=0x7397B0"); }
    }

    [Token(Token = "0x170017D2")]
    public EGameType GameType
    {
        [Token(Token = "0x6009BAB")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BAB nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameType__BackingField;
        }
        [Token(Token = "0x6009BAC")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06009BAC nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameType__BackingField = value;
        }
    }

    [Token(Token = "0x170017D3")]
    public virtual bool IsFastReconnect
    {
        [Token(Token = "0x6009BAD")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        get
        {
            // Reimplemented token=0x06009BAD nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170017D4")]
    public float PastTime
    {
        [Token(Token = "0x6009BAE")]
        [Address(RVA = "0x254CCA0", Offset = "0x254B6A0", VA = "0x18254CCA0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BAE token=0x6009BAE RVA=0x254CCA0"); }
    }

    [Token(Token = "0x170017D5")]
    public EUpdateQueue UpdateQueue
    {
        [Token(Token = "0x6009BAF")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BAF nativeRVA=0xDBE320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateQueue__BackingField;
        }
        [Token(Token = "0x6009BB0")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009BB0 nativeRVA=0xDBE330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdateQueue__BackingField = value;
        }
    }

    [Token(Token = "0x170017D6")]
    public float FixedDeltaTime
    {
        [Token(Token = "0x6009BB3")]
        [Address(RVA = "0x254CFA0", Offset = "0x254B9A0", VA = "0x18254CFA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB3 token=0x6009BB3 RVA=0x254CFA0"); }
        [Token(Token = "0x6009BB4")]
        [Address(RVA = "0x254CFF0", Offset = "0x254B9F0", VA = "0x18254CFF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB4 token=0x6009BB4 RVA=0x254CFF0"); }
    }

    [Token(Token = "0x170017D7")]
    public virtual float LastServerTimeStamp
    {
        [Token(Token = "0x6009BB5")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB5 token=0x6009BB5 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x170017D8")]
    public virtual int LastServerFrameId
    {
        [Token(Token = "0x6009BB6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06009BB6 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x170017D9")]
    public abstract string LocationObjectId
    {
        [Token(Token = "0x6009BB7")]
        get;
    }

    [Token(Token = "0x170017DA")]
    public abstract string LocationId
    {
        [Token(Token = "0x6009BB8")]
        get;
    }

    [Token(Token = "0x170017DB")]
    public bool InRaid
    {
        [Token(Token = "0x6009BB9")]
        [Address(RVA = "0x254D250", Offset = "0x254BC50", VA = "0x18254D250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB9 token=0x6009BB9 RVA=0x254D250"); }
    }

    [Token(Token = "0x170017DC")]
    protected abstract GameUI GameUi
    {
        [Token(Token = "0x6009BBA")]
        get;
    }

    [Token(Token = "0x170017DD")]
    protected abstract string ProfileId
    {
        [Token(Token = "0x6009BBB")]
        get;
    }

    [Token(Token = "0x170017DE")]
    protected abstract int RaidID
    {
        [Token(Token = "0x6009BBC")]
        get;
    }

    [Token(Token = "0x170017DF")]
    public virtual int LocalRaidId
    {
        [Token(Token = "0x6009BBD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06009BBD nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x140001A0")]
    public static event Action<EGameType> OnGameTypeSetted
    {
        [Token(Token = "0x6009BB1")]
        [Address(RVA = "0x254CD40", Offset = "0x254B740", VA = "0x18254CD40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB1 token=0x6009BB1 RVA=0x254CD40"); }
        [Token(Token = "0x6009BB2")]
        [Address(RVA = "0x254CE70", Offset = "0x254B870", VA = "0x18254CE70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BB2 token=0x6009BB2 RVA=0x254CE70"); }
    }

    [Token(Token = "0x140001A1")]
    public event Action<EMatchingStage, float?> OnMatchingStatusChanged
    {
        [Token(Token = "0x6009BBE")]
        [Address(RVA = "0x254D2D0", Offset = "0x254BCD0", VA = "0x18254D2D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BBE token=0x6009BBE RVA=0x254D2D0"); }
        [Token(Token = "0x6009BBF")]
        [Address(RVA = "0x254D3E0", Offset = "0x254BDE0", VA = "0x18254D3E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BBF token=0x6009BBF RVA=0x254D3E0"); }
    }

    [Token(Token = "0x6009B9F")]
    protected static TGame Create<TGame>(EUpdateQueue updateQueue, [Optional] TimeSpan? sessionTime, string goName = "GAME")
        where TGame : AbstractGame
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B9F token=0x6009B9F RVA=unavailable");
    }

    [Token(Token = "0x6009BA0")]
    [Address(RVA = "0x254CB10", Offset = "0x254B510", VA = "0x18254CB10", Slot = "9")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BA0 token=0x6009BA0 RVA=0x254CB10");
    }

    [Token(Token = "0x6009BA1")]
    [Address(RVA = "0x254CBC0", Offset = "0x254B5C0", VA = "0x18254CBC0")]
    [IteratorStateMachine(typeof(_003CLateFixedUpdateWorker_003Ed__5))]
    private IEnumerator LateFixedUpdateWorker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BA1 token=0x6009BA1 RVA=0x254CBC0");
    }

    [Token(Token = "0x6009BA2")]
    [Address(RVA = "0x254CC60", Offset = "0x254B660", VA = "0x18254CC60", Slot = "10")]
    protected virtual void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BA2 token=0x6009BA2 RVA=0x254CC60");
    }

    [Token(Token = "0x6009BA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected virtual void LateFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BA3 token=0x6009BA3 RVA=0x6C2000");
    }

    [Token(Token = "0x6009BA4")]
    [Address(RVA = "0xE6AE30", Offset = "0xE69830", VA = "0x180E6AE30", Slot = "12")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BA4 token=0x6009BA4 RVA=0xE6AE30");
    }

    [Token(Token = "0x6009BC0")]
    [Address(RVA = "0x254D4F0", Offset = "0x254BEF0", VA = "0x18254D4F0")]
    protected void ShowNewSecretExit(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC0 token=0x6009BC0 RVA=0x254D4F0");
    }

    [Token(Token = "0x6009BC1")]
    [Address(RVA = "0x254D610", Offset = "0x254C010", VA = "0x18254D610")]
    protected void UpdateExfiltrationUi(ExfiltrationPoint point, bool contains, bool initial = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC1 token=0x6009BC1 RVA=0x254D610");
    }

    [Token(Token = "0x6009BC2")]
    [Address(RVA = "0x254DA90", Offset = "0x254C490", VA = "0x18254DA90")]
    protected void OnEpInteraction(ExfiltrationPoint point, bool entered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC2 token=0x6009BC2 RVA=0x254DA90");
    }

    [Token(Token = "0x6009BC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected virtual void SetMatchmakerStatus(EMatchingStage stage, [Optional] float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC3 token=0x6009BC3 RVA=0x6C2000");
    }

    [Token(Token = "0x6009BC4")]
    [Address(RVA = "0xB22500", Offset = "0xB20F00", VA = "0x180B22500")]
    protected void InvokeMatchingStatusChanged(EMatchingStage stage, [Optional] float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC4 token=0x6009BC4 RVA=0xB22500");
    }

    [Token(Token = "0x6009BC5")]
    [Address(RVA = "0x254DEC0", Offset = "0x254C8C0", VA = "0x18254DEC0")]
    protected void SetFixedWeather(FixedWeatherLocationConfig cfg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC5 token=0x6009BC5 RVA=0x254DEC0");
    }

    [Token(Token = "0x6009BC6")]
    [Address(RVA = "0x254DF90", Offset = "0x254C990", VA = "0x18254DF90")]
    protected AbstractGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC6 token=0x6009BC6 RVA=0x254DF90");
    }

    [Token(Token = "0x6009BC7")]
    [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "4")]
    private GameObject EFT_002EIGame_002Eget_gameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC7 token=0x6009BC7 RVA=0x1229920");
    }

    [Token(Token = "0x6009BC8")]
    [Address(RVA = "0x254E130", Offset = "0x254CB30", VA = "0x18254E130")]
    [CompilerGenerated]
    private bool _003COnEpInteraction_003Eb__66_0(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC8 token=0x6009BC8 RVA=0x254E130");
    }

    [Token(Token = "0x6009BC9")]
    [Address(RVA = "0x254E170", Offset = "0x254CB70", VA = "0x18254E170")]
    [CompilerGenerated]
    private bool _003COnEpInteraction_003Eb__66_1(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BC9 token=0x6009BC9 RVA=0x254E170");
    }
}
