// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x20031F7")]
[DefaultExecutionOrder(1)]
public class BTRSide : MonoBehaviour, IInteractive
{
    [Token(Token = "0x20031F8")]
    public enum EState : byte
    {
        [Token(Token = "0x40102D8")]
        Free,

        [Token(Token = "0x40102D9")]
        Busy,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031F9")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass51_0
    {
        [Token(Token = "0x40102DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public (ObservedPlayerView player, int place) passenger;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031FA")]
    [CompilerGenerated]
    private struct _003CProcessApproach_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x40102DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40102DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40102DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Vector3 start;

        [Token(Token = "0x40102DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Vector3 target;

        [Token(Token = "0x40102DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Player player;

        [Token(Token = "0x40102E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BTRSide _003C_003E4__this;

        [Token(Token = "0x40102E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ApproachState _003CapproachState_003E5__2;

        [Token(Token = "0x40102E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012F73")]
        [Address(RVA = "0x11D0A20", Offset = "0x11CF420", VA = "0x1811D0A20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F73 token=0x6012F73 RVA=0x11D0A20");
        }

        [Token(Token = "0x6012F74")]
        [Address(RVA = "0x11D0F10", Offset = "0x11CF910", VA = "0x1811D0F10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F74 token=0x6012F74 RVA=0x11D0F10");
        }
    }

    [Token(Token = "0x40102C9")]
    private const int MAX_PLACES = 2;

    [Token(Token = "0x40102CA")]
    private const float PLAYER_IN_RANGE_DISTANCE_SQR = 3f;

    [Token(Token = "0x40102CB")]
    private const float MAX_CAMERA_SHAKE = 0.05f;

    [Token(Token = "0x40102CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _interactionDistanceSqr;

    [Token(Token = "0x40102CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _startPoint;

    [Token(Token = "0x40102CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _goInPoint;

    [Token(Token = "0x40102CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _goOutPoint;

    [Token(Token = "0x40102D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private BTRPlace[] _btrPlaces;

    [Token(Token = "0x40102D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private BTRDoor[] _doors;

    [Token(Token = "0x40102D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private EState _state;

    [Token(Token = "0x40102D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<EState, EState> m_OnStateChanged;

    [Token(Token = "0x40102D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private BTRView BtrView__BackingField;

    [Token(Token = "0x40102D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private (Player player, int place) _localPassenger;

    [Token(Token = "0x40102D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly List<(ObservedPlayerView player, int place)> _observedPassengers;

    [Token(Token = "0x170030CA")]
    public EState State
    {
        [Token(Token = "0x6012F48")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        get
        {
            // Reimplemented token=0x06012F48 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._state;
        }
        [Token(Token = "0x6012F49")]
        [Address(RVA = "0x11CD6E0", Offset = "0x11CC0E0", VA = "0x1811CD6E0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F49 token=0x6012F49 RVA=0x11CD6E0"); }
    }

    [Token(Token = "0x170030CB")]
    public BTRView BtrView
    {
        [Token(Token = "0x6012F4C")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F4C nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrView__BackingField;
        }
        [Token(Token = "0x6012F4D")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F4D token=0x6012F4D RVA=0x7227D0"); }
    }

    [Token(Token = "0x140003D0")]
    public event Action<EState, EState> OnStateChanged
    {
        [Token(Token = "0x6012F4A")]
        [Address(RVA = "0x11CD740", Offset = "0x11CC140", VA = "0x1811CD740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F4A token=0x6012F4A RVA=0x11CD740"); }
        [Token(Token = "0x6012F4B")]
        [Address(RVA = "0x11CD850", Offset = "0x11CC250", VA = "0x1811CD850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F4B token=0x6012F4B RVA=0x11CD850"); }
    }

    [Token(Token = "0x6012F4E")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    public void Init(BTRView btrView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F4E token=0x6012F4E RVA=0x7227D0");
    }

    [Token(Token = "0x6012F4F")]
    [Address(RVA = "0x11CD960", Offset = "0x11CC360", VA = "0x1811CD960")]
    public void SyncStateFromServer(byte state, byte place0State, byte place1State)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F4F token=0x6012F4F RVA=0x11CD960");
    }

    [Token(Token = "0x6012F50")]
    [Address(RVA = "0x11CDA50", Offset = "0x11CC450", VA = "0x1811CDA50")]
    public bool[] SideInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F50 token=0x6012F50 RVA=0x11CDA50");
    }

    [Token(Token = "0x6012F51")]
    [Address(RVA = "0x11CDB10", Offset = "0x11CC510", VA = "0x1811CDB10")]
    public bool TryGetPlace(out byte placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F51 token=0x6012F51 RVA=0x11CDB10");
    }

    [Token(Token = "0x6012F52")]
    [Address(RVA = "0x11CDC80", Offset = "0x11CC680", VA = "0x1811CDC80")]
    public bool TryGetCachedPlace(out byte placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F52 token=0x6012F52 RVA=0x11CDC80");
    }

    [Token(Token = "0x6012F53")]
    [Address(RVA = "0x11CDE30", Offset = "0x11CC830", VA = "0x1811CDE30")]
    public bool DistanceCheck(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F53 token=0x6012F53 RVA=0x11CDE30");
    }

    [Token(Token = "0x6012F54")]
    [Address(RVA = "0x11CDF50", Offset = "0x11CC950", VA = "0x1811CDF50")]
    public InteractWithBtrPacket GetInteractWithBtrPacket(byte placeId, EInteractionType interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F54 token=0x6012F54 RVA=0x11CDF50");
    }

    [Token(Token = "0x6012F55")]
    [Address(RVA = "0x11CDFA0", Offset = "0x11CC9A0", VA = "0x1811CDFA0")]
    private bool TryGetApproachState(Player player, out ApproachState approachState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F55 token=0x6012F55 RVA=0x11CDFA0");
    }

    [Token(Token = "0x6012F56")]
    [Address(RVA = "0x11CE100", Offset = "0x11CCB00", VA = "0x1811CE100")]
    [AsyncStateMachine(typeof(_003CProcessApproach_003Ed__31))]
    public Task ProcessApproach(Player player, Vector3 start, Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F56 token=0x6012F56 RVA=0x11CE100");
    }

    [Token(Token = "0x6012F57")]
    [Address(RVA = "0x11CE370", Offset = "0x11CCD70", VA = "0x1811CE370")]
    private void InitDoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F57 token=0x6012F57 RVA=0x11CE370");
    }

    [Token(Token = "0x6012F58")]
    [Address(RVA = "0x11CE410", Offset = "0x11CCE10", VA = "0x1811CE410")]
    private void DeinitDoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F58 token=0x6012F58 RVA=0x11CE410");
    }

    [Token(Token = "0x6012F59")]
    [Address(RVA = "0x11CE480", Offset = "0x11CCE80", VA = "0x1811CE480")]
    private void UseDoor(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F59 token=0x6012F59 RVA=0x11CE480");
    }

    [Token(Token = "0x6012F5A")]
    [Address(RVA = "0x11CE5B0", Offset = "0x11CCFB0", VA = "0x1811CE5B0")]
    public bool IsPlayerInRange(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5A token=0x6012F5A RVA=0x11CE5B0");
    }

    [Token(Token = "0x6012F5B")]
    [Address(RVA = "0x11CE710", Offset = "0x11CD110", VA = "0x1811CE710")]
    private void SubscribeOnPlaces(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5B token=0x6012F5B RVA=0x11CE710");
    }

    [Token(Token = "0x6012F5C")]
    [Address(RVA = "0x11CE820", Offset = "0x11CD220", VA = "0x1811CE820")]
    private void SubscribeOnSideState(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5C token=0x6012F5C RVA=0x11CE820");
    }

    [Token(Token = "0x6012F5D")]
    [Address(RVA = "0x11CEA80", Offset = "0x11CD480", VA = "0x1811CEA80")]
    private void StateChanged(EState previousState, EState newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5D token=0x6012F5D RVA=0x11CEA80");
    }

    [Token(Token = "0x6012F5E")]
    [Address(RVA = "0x11CEBB0", Offset = "0x11CD5B0", VA = "0x1811CEBB0")]
    private void PlaceUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5E token=0x6012F5E RVA=0x11CEBB0");
    }

    [Token(Token = "0x6012F5F")]
    [Address(RVA = "0x11CEBD0", Offset = "0x11CD5D0", VA = "0x1811CEBD0")]
    public void AddPassenger(Player player, int placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F5F token=0x6012F5F RVA=0x11CEBD0");
    }

    [Token(Token = "0x6012F60")]
    [Address(RVA = "0x11CED40", Offset = "0x11CD740", VA = "0x1811CED40")]
    public void AddPassenger(ObservedPlayerView player, int placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F60 token=0x6012F60 RVA=0x11CED40");
    }

    [Token(Token = "0x6012F61")]
    [Address(RVA = "0x11CEE80", Offset = "0x11CD880", VA = "0x1811CEE80")]
    private void ResetPlayerTransform(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F61 token=0x6012F61 RVA=0x11CEE80");
    }

    [Token(Token = "0x6012F62")]
    [Address(RVA = "0x11CF0B0", Offset = "0x11CDAB0", VA = "0x1811CF0B0")]
    public void RemovePassenger(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F62 token=0x6012F62 RVA=0x11CF0B0");
    }

    [Token(Token = "0x6012F63")]
    [Address(RVA = "0x11CF100", Offset = "0x11CDB00", VA = "0x1811CF100")]
    public void RemovePassenger(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F63 token=0x6012F63 RVA=0x11CF100");
    }

    [Token(Token = "0x6012F64")]
    [Address(RVA = "0x11CF460", Offset = "0x11CDE60", VA = "0x1811CF460")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F64 token=0x6012F64 RVA=0x11CF460");
    }

    [Token(Token = "0x6012F65")]
    [Address(RVA = "0x11CF5A0", Offset = "0x11CDFA0", VA = "0x1811CF5A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F65 token=0x6012F65 RVA=0x11CF5A0");
    }

    [Token(Token = "0x6012F66")]
    [Address(RVA = "0x11CF6C0", Offset = "0x11CE0C0", VA = "0x1811CF6C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F66 token=0x6012F66 RVA=0x11CF6C0");
    }

    [Token(Token = "0x6012F67")]
    [Address(RVA = "0x11CF6D0", Offset = "0x11CE0D0", VA = "0x1811CF6D0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F67 token=0x6012F67 RVA=0x11CF6D0");
    }

    [Token(Token = "0x6012F68")]
    [Address(RVA = "0x11CF6E0", Offset = "0x11CE0E0", VA = "0x1811CF6E0")]
    private void ApplyLocalPassenger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F68 token=0x6012F68 RVA=0x11CF6E0");
    }

    [Token(Token = "0x6012F69")]
    [Address(RVA = "0x11CFAB0", Offset = "0x11CE4B0", VA = "0x1811CFAB0")]
    public void ApplyPlayerRotation(MovementContext movementContext, Vector3 start, Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F69 token=0x6012F69 RVA=0x11CFAB0");
    }

    [Token(Token = "0x6012F6A")]
    [Address(RVA = "0x11CFB50", Offset = "0x11CE550", VA = "0x1811CFB50")]
    private void ApplyObservedPassengers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6A token=0x6012F6A RVA=0x11CFB50");
    }

    [Token(Token = "0x6012F6B")]
    [Address(RVA = "0x11CFEA0", Offset = "0x11CE8A0", VA = "0x1811CFEA0")]
    private Vector3 PlacePosition(int placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6B token=0x6012F6B RVA=0x11CFEA0");
    }

    [Token(Token = "0x6012F6C")]
    [Address(RVA = "0x11CFFA0", Offset = "0x11CE9A0", VA = "0x1811CFFA0")]
    public (Vector3, Vector3) GoInPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6C token=0x6012F6C RVA=0x11CFFA0");
    }

    [Token(Token = "0x6012F6D")]
    [Address(RVA = "0x11D0150", Offset = "0x11CEB50", VA = "0x1811D0150")]
    public (Vector3, Vector3) GoOutPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6D token=0x6012F6D RVA=0x11D0150");
    }

    [Token(Token = "0x6012F6E")]
    [Address(RVA = "0x11D0300", Offset = "0x11CED00", VA = "0x1811D0300")]
    public BTRSide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6E token=0x6012F6E RVA=0x11D0300");
    }

    [Token(Token = "0x6012F6F")]
    [Address(RVA = "0x11D0400", Offset = "0x11CEE00", VA = "0x1811D0400")]
    [CompilerGenerated]
    private void _003CApplyLocalPassenger_003Eg__ApplyLocalPositionHard_007C49_0(Vector3 targetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F6F token=0x6012F6F RVA=0x11D0400");
    }

    [Token(Token = "0x6012F70")]
    [Address(RVA = "0x11D0450", Offset = "0x11CEE50", VA = "0x1811D0450")]
    [CompilerGenerated]
    private void _003CApplyLocalPassenger_003Eg__ApplyLocalRotation_007C49_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F70 token=0x6012F70 RVA=0x11D0450");
    }

    [Token(Token = "0x6012F71")]
    [Address(RVA = "0x11D0540", Offset = "0x11CEF40", VA = "0x1811D0540")]
    [CompilerGenerated]
    private void _003CApplyLocalPassenger_003Eg__ApplyCameraShake_007C49_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F71 token=0x6012F71 RVA=0x11D0540");
    }

    [Token(Token = "0x6012F72")]
    [Address(RVA = "0x11D0620", Offset = "0x11CF020", VA = "0x1811D0620")]
    [CompilerGenerated]
    private void _003CApplyObservedPassengers_003Eg__ApplyObservedPositionAndRotationHard_007C51_0(
        Vector3 targetPosition,
        ref _003C_003Ec__DisplayClass51_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F72 token=0x6012F72 RVA=0x11D0620");
    }
}
