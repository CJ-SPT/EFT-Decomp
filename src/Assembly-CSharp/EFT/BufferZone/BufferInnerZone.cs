// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.Interactive;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.BufferZone;

[Token(Token = "0x20034D4")]
public class BufferInnerZone : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20034D5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010E8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010E8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Callback<IEmptyHandsController> _003C_003E9__60_0;

        [Token(Token = "0x60141C7")]
        [Address(RVA = "0x12F58F0", Offset = "0x12F42F0", VA = "0x1812F58F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C7 token=0x60141C7 RVA=0x12F58F0");
        }

        [Token(Token = "0x60141C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C8 token=0x60141C8 RVA=0x6C2000");
        }

        [Token(Token = "0x60141C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetEmptyHands_003Eb__60_0(Result<IEmptyHandsController> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C9 token=0x60141C9 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034D6")]
    [CompilerGenerated]
    private struct _003CAutomaticGatesClosing_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x4010E8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010E8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010E8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BufferInnerZone _003C_003E4__this;

        [Token(Token = "0x4010E90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4010E91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60141CA")]
        [Address(RVA = "0x12F5990", Offset = "0x12F4390", VA = "0x1812F5990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CA token=0x60141CA RVA=0x12F5990");
        }

        [Token(Token = "0x60141CB")]
        [Address(RVA = "0x12F5D10", Offset = "0x12F4710", VA = "0x1812F5D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CB token=0x60141CB RVA=0x12F5D10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034D7")]
    [CompilerGenerated]
    private struct _003CHandlePlayerReconnected_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4010E92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010E93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010E94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BufferInnerZone _003C_003E4__this;

        [Token(Token = "0x4010E95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IPlayer player;

        [Token(Token = "0x4010E96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int bufferZoneUsageTimeLeft;

        [Token(Token = "0x4010E97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public bool isInBufferZone;

        [Token(Token = "0x4010E98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Task onCurrentHandsControllerSpawned;

        [Token(Token = "0x4010E99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010E9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60141CC")]
        [Address(RVA = "0x12F5D70", Offset = "0x12F4770", VA = "0x1812F5D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CC token=0x60141CC RVA=0x12F5D70");
        }

        [Token(Token = "0x60141CD")]
        [Address(RVA = "0x12F6430", Offset = "0x12F4E30", VA = "0x1812F6430", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CD token=0x60141CD RVA=0x12F6430");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034D8")]
    [CompilerGenerated]
    private struct _003CTrySetLastEquippedWeapon_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x4010E9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010E9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010E9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IPlayer player;

        [Token(Token = "0x4010E9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BufferInnerZone _003C_003E4__this;

        [Token(Token = "0x4010E9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60141CE")]
        [Address(RVA = "0x12F6490", Offset = "0x12F4E90", VA = "0x1812F6490", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CE token=0x60141CE RVA=0x12F6490");
        }

        [Token(Token = "0x60141CF")]
        [Address(RVA = "0x12F6890", Offset = "0x12F5290", VA = "0x1812F6890", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141CF token=0x60141CF RVA=0x12F6890");
        }
    }

    [Token(Token = "0x4010E72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private LampController availabilityShowingLamp;

    [Token(Token = "0x4010E73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Collider _customerFilterCollider;

    [Token(Token = "0x4010E74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private PhysicsTriggerHandler enterZoneTriggerHandler;

    [Token(Token = "0x4010E75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private PhysicsTriggerHandler exitZoneTriggerHandler;

    [Token(Token = "0x4010E76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private List<PhysicsTriggerHandler> nearBufferZoneEntranceTriggerHandlers;

    [Token(Token = "0x4010E77")]
    private const int ONE_MINUTE = 60;

    [Token(Token = "0x4010E78")]
    private const int THREE_MINUTES = 180;

    [Token(Token = "0x4010E79")]
    private const int MIN_SECONDS_TO_SHOW_TIME_WARNING = 105;

    [Token(Token = "0x4010E7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly BindableList<IPlayer> _playersInZone;

    [Token(Token = "0x4010E7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly BindableList<IPlayer> _playersDeadInZone;

    [Token(Token = "0x4010E7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Dictionary<int, float> _remainingUsageTimeByPlayers;

    [Token(Token = "0x4010E7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _usageStartTimeOfCurrentUser;

    [Token(Token = "0x4010E7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private bool _enterZoneNotificationShowed;

    [Token(Token = "0x4010E7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x65")]
    private bool _kickSoonNotificationShowed;

    [Token(Token = "0x4010E80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x66")]
    private bool _threeMinutesEventThrowed;

    [Token(Token = "0x4010E81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x67")]
    private bool _minSecondsToShowWarningPassed;

    [Token(Token = "0x4010E82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private BufferOuterBattleZone _outerBattleZone;

    [Token(Token = "0x4010E83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private BufferGateSwitcher _outerGateSwitcher;

    [Token(Token = "0x4010E84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private BufferGateSwitcher _innerGateSwitcher;

    [Token(Token = "0x4010E85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private BufferGates _bufferGates;

    [Token(Token = "0x4010E86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private CancellationTokenSource _cancellationTokenSourceForAutomaticCloseGates;

    [Token(Token = "0x4010E87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Dictionary<int, bool> _playersWithAccess;

    [Token(Token = "0x4010E88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Dictionary<int, bool> _playersWithEmptyHandsCommands;

    [Token(Token = "0x4010E89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private bool IsZoneAvailableForInteractions__BackingField;

    [Token(Token = "0x4010E8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<int, bool> m_OnPlayerInZoneStatusChanged;

    [Token(Token = "0x170034EA")]
    public GlobalConfiguration.BufferZoneSettings Settings
    {
        [Token(Token = "0x60141A3")]
        [Address(RVA = "0x12F1AF0", Offset = "0x12F04F0", VA = "0x1812F1AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A3 token=0x60141A3 RVA=0x12F1AF0"); }
    }

    [Token(Token = "0x170034EB")]
    public bool HasCustomer
    {
        [Token(Token = "0x60141A4")]
        [Address(RVA = "0x12F1B10", Offset = "0x12F0510", VA = "0x1812F1B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A4 token=0x60141A4 RVA=0x12F1B10"); }
    }

    [Token(Token = "0x170034EC")]
    public float CurrentPlayerRemainingUsageTime
    {
        [Token(Token = "0x60141A5")]
        [Address(RVA = "0x12F1B60", Offset = "0x12F0560", VA = "0x1812F1B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A5 token=0x60141A5 RVA=0x12F1B60"); }
    }

    [Token(Token = "0x170034ED")]
    public bool IsZoneAvailableForInteractions
    {
        [Token(Token = "0x60141A6")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060141A6 nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsZoneAvailableForInteractions__BackingField;
        }
        [Token(Token = "0x60141A7")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060141A7 nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsZoneAvailableForInteractions__BackingField = value;
        }
    }

    [Token(Token = "0x14000414")]
    public event Action<int, bool> OnPlayerInZoneStatusChanged
    {
        [Token(Token = "0x60141A8")]
        [Address(RVA = "0x12F1BB0", Offset = "0x12F05B0", VA = "0x1812F1BB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A8 token=0x60141A8 RVA=0x12F1BB0"); }
        [Token(Token = "0x60141A9")]
        [Address(RVA = "0x12F1CD0", Offset = "0x12F06D0", VA = "0x1812F1CD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141A9 token=0x60141A9 RVA=0x12F1CD0"); }
    }

    [Token(Token = "0x60141AA")]
    [Address(RVA = "0x12F1DF0", Offset = "0x12F07F0", VA = "0x1812F1DF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AA token=0x60141AA RVA=0x12F1DF0");
    }

    [Token(Token = "0x60141AB")]
    [Address(RVA = "0x12F20B0", Offset = "0x12F0AB0", VA = "0x1812F20B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AB token=0x60141AB RVA=0x12F20B0");
    }

    [Token(Token = "0x60141AC")]
    [Address(RVA = "0x12F24E0", Offset = "0x12F0EE0", VA = "0x1812F24E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AC token=0x60141AC RVA=0x12F24E0");
    }

    [Token(Token = "0x60141AD")]
    [Address(RVA = "0x12F2860", Offset = "0x12F1260", VA = "0x1812F2860")]
    public void SetUpReferences(BufferZoneContainer bufferZoneContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AD token=0x60141AD RVA=0x12F2860");
    }

    [Token(Token = "0x60141AE")]
    [Address(RVA = "0x12F2AF0", Offset = "0x12F14F0", VA = "0x1812F2AF0")]
    private void ProcessSoonKickTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AE token=0x60141AE RVA=0x12F2AF0");
    }

    [Token(Token = "0x60141AF")]
    [Address(RVA = "0x12F2B80", Offset = "0x12F1580", VA = "0x1812F2B80")]
    public bool IsPlayerHaveAccess(int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141AF token=0x60141AF RVA=0x12F2B80");
    }

    [Token(Token = "0x60141B0")]
    [Address(RVA = "0x12F2C20", Offset = "0x12F1620", VA = "0x1812F2C20")]
    public void ChangePlayerAccessStatus(int raidID, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B0 token=0x60141B0 RVA=0x12F2C20");
    }

    [Token(Token = "0x60141B1")]
    [Address(RVA = "0x12F2E00", Offset = "0x12F1800", VA = "0x1812F2E00")]
    private bool IsPermittedItemInHands(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B1 token=0x60141B1 RVA=0x12F2E00");
    }

    [Token(Token = "0x60141B2")]
    [Address(RVA = "0x12F2F10", Offset = "0x12F1910", VA = "0x1812F2F10")]
    private void OnGateStateChagned(WorldInteractiveObject gates, EDoorState stateBefore, EDoorState stateAfter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B2 token=0x60141B2 RVA=0x12F2F10");
    }

    [Token(Token = "0x60141B3")]
    [Address(RVA = "0x12F31D0", Offset = "0x12F1BD0", VA = "0x1812F31D0")]
    private void OnInteractWithSwitch(EInteractionType interactionType, bool isOuterGateSwitcher, IPlayer interactingPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B3 token=0x60141B3 RVA=0x12F31D0");
    }

    [Token(Token = "0x60141B4")]
    [Address(RVA = "0x12F3310", Offset = "0x12F1D10", VA = "0x1812F3310")]
    private void OnEnterNearEntranceTrigger(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B4 token=0x60141B4 RVA=0x12F3310");
    }

    [Token(Token = "0x60141B5")]
    [Address(RVA = "0x12F3450", Offset = "0x12F1E50", VA = "0x1812F3450")]
    public bool IsPlayerInZone(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B5 token=0x60141B5 RVA=0x12F3450");
    }

    [Token(Token = "0x60141B6")]
    [Address(RVA = "0x12F34B0", Offset = "0x12F1EB0", VA = "0x1812F34B0")]
    public bool IsPlayerDyingInZone(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B6 token=0x60141B6 RVA=0x12F34B0");
    }

    [Token(Token = "0x60141B7")]
    [Address(RVA = "0x12F3540", Offset = "0x12F1F40", VA = "0x1812F3540")]
    public void AllowCustomerPassFilter(IPlayer iPlayer, bool allow = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B7 token=0x60141B7 RVA=0x12F3540");
    }

    [Token(Token = "0x60141B8")]
    [Address(RVA = "0x12F36E0", Offset = "0x12F20E0", VA = "0x1812F36E0")]
    public void UnallowAllCustomersToPassFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B8 token=0x60141B8 RVA=0x12F36E0");
    }

    [Token(Token = "0x60141B9")]
    [Address(RVA = "0x12F39B0", Offset = "0x12F23B0", VA = "0x1812F39B0")]
    public void ChangeZoneInteractionAvailability(bool isAvailable, EBufferZoneData changesDataType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141B9 token=0x60141B9 RVA=0x12F39B0");
    }

    [Token(Token = "0x60141BA")]
    [Address(RVA = "0x12F3B50", Offset = "0x12F2550", VA = "0x1812F3B50")]
    public float GetUserRemainingUsageTime(int playerRaidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BA token=0x60141BA RVA=0x12F3B50");
    }

    [Token(Token = "0x60141BB")]
    [Address(RVA = "0x12F3C10", Offset = "0x12F2610", VA = "0x1812F3C10")]
    private void SetUserRemainingUsageTime(int playerRaidID, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BB token=0x60141BB RVA=0x12F3C10");
    }

    [Token(Token = "0x60141BC")]
    [Address(RVA = "0x12F3CA0", Offset = "0x12F26A0", VA = "0x1812F3CA0")]
    private void ReduceCurrentCustomerUsageTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BC token=0x60141BC RVA=0x12F3CA0");
    }

    [Token(Token = "0x60141BD")]
    [Address(RVA = "0x12F3E00", Offset = "0x12F2800", VA = "0x1812F3E00")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BD token=0x60141BD RVA=0x12F3E00");
    }

    [Token(Token = "0x60141BE")]
    [Address(RVA = "0x12F3E80", Offset = "0x12F2880", VA = "0x1812F3E80")]
    [AsyncStateMachine(typeof(_003CHandlePlayerReconnected_003Ed__56))]
    public Task HandlePlayerReconnected(
        bool isInBufferZone,
        IPlayer player,
        int bufferZoneUsageTimeLeft,
        Task onCurrentHandsControllerSpawned
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BE token=0x60141BE RVA=0x12F3E80");
    }

    [Token(Token = "0x60141BF")]
    [Address(RVA = "0x12F4120", Offset = "0x12F2B20", VA = "0x1812F4120")]
    private void HandleEnterZone(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141BF token=0x60141BF RVA=0x12F4120");
    }

    [Token(Token = "0x60141C0")]
    [Address(RVA = "0x12F46F0", Offset = "0x12F30F0", VA = "0x1812F46F0")]
    private void HandleExitZone(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C0 token=0x60141C0 RVA=0x12F46F0");
    }

    [Token(Token = "0x60141C1")]
    [Address(RVA = "0x12F4A30", Offset = "0x12F3430", VA = "0x1812F4A30")]
    [AsyncStateMachine(typeof(_003CTrySetLastEquippedWeapon_003Ed__59))]
    private Task TrySetLastEquippedWeapon(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C1 token=0x60141C1 RVA=0x12F4A30");
    }

    [Token(Token = "0x60141C2")]
    [Address(RVA = "0x12F4C30", Offset = "0x12F3630", VA = "0x1812F4C30")]
    private void SetEmptyHands(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C2 token=0x60141C2 RVA=0x12F4C30");
    }

    [Token(Token = "0x60141C3")]
    [Address(RVA = "0x12F4DC0", Offset = "0x12F37C0", VA = "0x1812F4DC0")]
    public void HandlePlayerLeftZoneFromServer(int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C3 token=0x60141C3 RVA=0x12F4DC0");
    }

    [Token(Token = "0x60141C4")]
    [Address(RVA = "0x12F5050", Offset = "0x12F3A50", VA = "0x1812F5050")]
    private void OnPlayerDeadOrUnspawn(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C4 token=0x60141C4 RVA=0x12F5050");
    }

    [Token(Token = "0x60141C5")]
    [Address(RVA = "0x12F52C0", Offset = "0x12F3CC0", VA = "0x1812F52C0")]
    [AsyncStateMachine(typeof(_003CAutomaticGatesClosing_003Ed__63))]
    private Task AutomaticGatesClosing(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C5 token=0x60141C5 RVA=0x12F52C0");
    }

    [Token(Token = "0x60141C6")]
    [Address(RVA = "0x12F54C0", Offset = "0x12F3EC0", VA = "0x1812F54C0")]
    public BufferInnerZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141C6 token=0x60141C6 RVA=0x12F54C0");
    }
}
