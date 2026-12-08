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
using Audio.Vehicles.BTR;
using EFT.Ballistics;
using EFT.GlobalEvents;
using EFT.InputSystem;
using EFT.NextObservedPlayer;
using EFT.Vehicle.Vehicles;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x20031FD")]
public sealed class BTRView : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031FE")]
    [CompilerGenerated]
    private struct _003CCloseBtrScreen_003Ed__106 : IAsyncStateMachine
    {
        [Token(Token = "0x401031D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401031E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401031F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Player player;

        [Token(Token = "0x4010320")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FAF")]
        [Address(RVA = "0x11D6300", Offset = "0x11D4D00", VA = "0x1811D6300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAF token=0x6012FAF RVA=0x11D6300");
        }

        [Token(Token = "0x6012FB0")]
        [Address(RVA = "0x11D6720", Offset = "0x11D5120", VA = "0x1811D6720", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB0 token=0x6012FB0 RVA=0x11D6720");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031FF")]
    [CompilerGenerated]
    private struct _003CGoIn_003Ed__100 : IAsyncStateMachine
    {
        [Token(Token = "0x4010321")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010322")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010323")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x4010324")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Player player;

        [Token(Token = "0x4010325")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool fast;

        [Token(Token = "0x4010326")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BTRSide side;

        [Token(Token = "0x4010327")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public byte placeId;

        [Token(Token = "0x4010328")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4010329")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FB1")]
        [Address(RVA = "0x11D6780", Offset = "0x11D5180", VA = "0x1811D6780", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB1 token=0x6012FB1 RVA=0x11D6780");
        }

        [Token(Token = "0x6012FB2")]
        [Address(RVA = "0x11D72E0", Offset = "0x11D5CE0", VA = "0x1811D72E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB2 token=0x6012FB2 RVA=0x11D72E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003200")]
    [CompilerGenerated]
    private struct _003CGoIn_003Ed__101 : IAsyncStateMachine
    {
        [Token(Token = "0x401032A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401032B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401032C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x401032D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerView player;

        [Token(Token = "0x401032E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool fast;

        [Token(Token = "0x401032F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BTRSide side;

        [Token(Token = "0x4010330")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public byte placeId;

        [Token(Token = "0x4010331")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4010332")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FB3")]
        [Address(RVA = "0x11D7340", Offset = "0x11D5D40", VA = "0x1811D7340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB3 token=0x6012FB3 RVA=0x11D7340");
        }

        [Token(Token = "0x6012FB4")]
        [Address(RVA = "0x11D7B40", Offset = "0x11D6540", VA = "0x1811D7B40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB4 token=0x6012FB4 RVA=0x11D7B40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003201")]
    [CompilerGenerated]
    private struct _003CGoInAnimation_003Ed__104 : IAsyncStateMachine
    {
        [Token(Token = "0x4010333")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010334")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010335")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerAnimator animator;

        [Token(Token = "0x4010336")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool fast;

        [Token(Token = "0x4010337")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x4010338")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken token;

        [Token(Token = "0x4010339")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FB5")]
        [Address(RVA = "0x11D7C00", Offset = "0x11D6600", VA = "0x1811D7C00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB5 token=0x6012FB5 RVA=0x11D7C00");
        }

        [Token(Token = "0x6012FB6")]
        [Address(RVA = "0x11D8020", Offset = "0x11D6A20", VA = "0x1811D8020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB6 token=0x6012FB6 RVA=0x11D8020");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003202")]
    [CompilerGenerated]
    private struct _003CGoOut_003Ed__102 : IAsyncStateMachine
    {
        [Token(Token = "0x401033A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401033B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401033C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x401033D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Player player;

        [Token(Token = "0x401033E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool fast;

        [Token(Token = "0x401033F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BTRSide side;

        [Token(Token = "0x4010340")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4010341")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FB7")]
        [Address(RVA = "0x11D8080", Offset = "0x11D6A80", VA = "0x1811D8080", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB7 token=0x6012FB7 RVA=0x11D8080");
        }

        [Token(Token = "0x6012FB8")]
        [Address(RVA = "0x11D8BE0", Offset = "0x11D75E0", VA = "0x1811D8BE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB8 token=0x6012FB8 RVA=0x11D8BE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003203")]
    [CompilerGenerated]
    private struct _003CGoOut_003Ed__103 : IAsyncStateMachine
    {
        [Token(Token = "0x4010342")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010343")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010344")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x4010345")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerView player;

        [Token(Token = "0x4010346")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool fast;

        [Token(Token = "0x4010347")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BTRSide side;

        [Token(Token = "0x4010348")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FB9")]
        [Address(RVA = "0x11D8C40", Offset = "0x11D7640", VA = "0x1811D8C40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FB9 token=0x6012FB9 RVA=0x11D8C40");
        }

        [Token(Token = "0x6012FBA")]
        [Address(RVA = "0x11D9260", Offset = "0x11D7C60", VA = "0x1811D9260", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBA token=0x6012FBA RVA=0x11D9260");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003204")]
    [CompilerGenerated]
    private struct _003CGoOutAnimation_003Ed__105 : IAsyncStateMachine
    {
        [Token(Token = "0x4010349")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401034A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401034B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerAnimator animator;

        [Token(Token = "0x401034C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool fast;

        [Token(Token = "0x401034D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool observed;

        [Token(Token = "0x401034E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x401034F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken token;

        [Token(Token = "0x4010350")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FBB")]
        [Address(RVA = "0x11D92C0", Offset = "0x11D7CC0", VA = "0x1811D92C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBB token=0x6012FBB RVA=0x11D92C0");
        }

        [Token(Token = "0x6012FBC")]
        [Address(RVA = "0x11D96E0", Offset = "0x11D80E0", VA = "0x1811D96E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBC token=0x6012FBC RVA=0x11D96E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003205")]
    [CompilerGenerated]
    private struct _003CInteraction_003Ed__96 : IAsyncStateMachine
    {
        [Token(Token = "0x4010351")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x4010354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InteractWithBtrPacket packet;

        [Token(Token = "0x4010355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Player player;

        [Token(Token = "0x4010356")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FBD")]
        [Address(RVA = "0x11D9740", Offset = "0x11D8140", VA = "0x1811D9740", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBD token=0x6012FBD RVA=0x11D9740");
        }

        [Token(Token = "0x6012FBE")]
        [Address(RVA = "0x11D9AA0", Offset = "0x11D84A0", VA = "0x1811D9AA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBE token=0x6012FBE RVA=0x11D9AA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003206")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x4010357")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010358")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010359")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRView _003C_003E4__this;

        [Token(Token = "0x401035A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private BtrViewReadyEvent _003CsyncEvent_003E5__2;

        [Token(Token = "0x401035B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012FBF")]
        [Address(RVA = "0x11D9B00", Offset = "0x11D8500", VA = "0x1811D9B00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FBF token=0x6012FBF RVA=0x11D9B00");
        }

        [Token(Token = "0x6012FC0")]
        [Address(RVA = "0x11DA790", Offset = "0x11D9190", VA = "0x1811DA790", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC0 token=0x6012FC0 RVA=0x11DA790");
        }
    }

    [Token(Token = "0x40102E9")]
    private const int MAX_SIDES = 2;

    [Token(Token = "0x40102EA")]
    private const int APPROACH_DURATION_MS = 300;

    [Token(Token = "0x40102EB")]
    private const float PLAYER_IN_RANGE_DISTANCE_SQR = 64f;

    [Token(Token = "0x40102EC")]
    private const int TIME_TO_SHOW_TIMER_ON_STOP = 10;

    [Token(Token = "0x40102ED")]
    private const int OBSERVED_SYNC_PERIOD_MS = 300;

    [Token(Token = "0x40102EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BTRSide[] _btrSides;

    [Token(Token = "0x40102EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(1f, 2f)]
    private float _goInLookElevation;

    [Token(Token = "0x40102F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(1f, 2f)]
    private float _goOutLookElevation;

    [Token(Token = "0x40102F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _goInDurationMs;

    [Token(Token = "0x40102F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [SerializeField]
    private int _goOutDurationMs;

    [Token(Token = "0x40102F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BtrSoundController _soundController;

    [Token(Token = "0x40102F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private List<ECommand> _disabledInput;

    [Token(Token = "0x40102F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private BallisticColliderComposer _ballisticCollider;

    [Token(Token = "0x40102F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private BallisticHitReactor _hitReactor;

    [Token(Token = "0x40102F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<IPlayer, CancellationTokenSource> _playerTokenSources;

    [Token(Token = "0x40102F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public BTRTurretView turret;

    [Token(Token = "0x40102F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public VehicleSuspension suspension;

    [Token(Token = "0x40102FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Transform PhysicsRoot;

    [Token(Token = "0x40102FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private TransformInterpolator _interpolator;

    [Token(Token = "0x40102FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private float CurrentSpeed__BackingField;

    [Token(Token = "0x40102FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private float MoveSpeed__BackingField;

    [Token(Token = "0x40102FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool PlaceUpdated__BackingField;

    [Token(Token = "0x40102FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<EBtrState> m_OnStateChanged;

    [Token(Token = "0x4010300")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public float inertiaSuspension;

    [Token(Token = "0x4010301")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private EBtrState _btrState;

    [Token(Token = "0x4010302")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9D")]
    private bool _isPlayerInRange;

    [Token(Token = "0x4010303")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9E")]
    private EBtrState _lastBtrStateInRange;

    [Token(Token = "0x4010304")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private EPlayerBtrState _lastPlayerStateInRange;

    [Token(Token = "0x4010305")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private BTRSide _lastRangedSide;

    [Token(Token = "0x4010306")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public EVehicleRouteState RouteState;

    [Token(Token = "0x4010307")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB1")]
    public bool enableSyncPosition;

    [Token(Token = "0x4010308")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB2")]
    public EVehicleMoveDirection VehicleMoveDirection;

    [Token(Token = "0x4010309")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private Vector3 _previousPosition;

    [Token(Token = "0x401030A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public float ActivateSuspensionTime;

    [Token(Token = "0x401030B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private float _fallFactor;

    [Token(Token = "0x401030C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Vector3 _angleReset;

    [Token(Token = "0x401030D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Transform _cachedTransform;

    [Token(Token = "0x401030E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private int _timeToEndPause;

    [Token(Token = "0x401030F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private bool _needToNotify;

    [Token(Token = "0x4010310")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private int? _btrBotId;

    [Token(Token = "0x4010311")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _offlineGame;

    [Token(Token = "0x4010312")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF1")]
    private bool _viewVisible;

    [Token(Token = "0x4010313")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public VehicleWheelsBase leftWheel1;

    [Token(Token = "0x4010314")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public VehicleWheelsBase leftWheel2;

    [Token(Token = "0x4010315")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public VehicleWheelsBase leftWheel3;

    [Token(Token = "0x4010316")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public VehicleWheelsBase leftWheel4;

    [Token(Token = "0x4010317")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public VehicleWheelsBase rightWheel1;

    [Token(Token = "0x4010318")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public VehicleWheelsBase rightWheel2;

    [Token(Token = "0x4010319")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public VehicleWheelsBase rightWheel3;

    [Token(Token = "0x401031A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public VehicleWheelsBase rightWheel4;

    [Token(Token = "0x401031B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Quaternion TargetRotation__BackingField;

    [Token(Token = "0x401031C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Action _unsubscribeOnDispose;

    [Token(Token = "0x170030CD")]
    public float CurrentSpeed
    {
        [Token(Token = "0x6012F7B")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F7B nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentSpeed__BackingField;
        }
        [Token(Token = "0x6012F7C")]
        [Address(RVA = "0x11D1180", Offset = "0x11CFB80", VA = "0x1811D1180")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012F7C nativeRVA=0x11D1180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x170030CE")]
    public float MoveSpeed
    {
        [Token(Token = "0x6012F7D")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F7D nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoveSpeed__BackingField;
        }
        [Token(Token = "0x6012F7E")]
        [Address(RVA = "0xA53B70", Offset = "0xA52570", VA = "0x180A53B70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012F7E nativeRVA=0xA53B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MoveSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x170030CF")]
    public int TimeToEndPause
    {
        [Token(Token = "0x6012F7F")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        get
        {
            // Reimplemented token=0x06012F7F nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._timeToEndPause;
        }
        [Token(Token = "0x6012F80")]
        [Address(RVA = "0x11D1190", Offset = "0x11CFB90", VA = "0x1811D1190")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F80 token=0x6012F80 RVA=0x11D1190"); }
    }

    [Token(Token = "0x170030D0")]
    public bool IsMyPlayerInRange
    {
        [Token(Token = "0x6012F81")]
        [Address(RVA = "0xDC9AB0", Offset = "0xDC84B0", VA = "0x180DC9AB0")]
        get
        {
            // Reimplemented token=0x06012F81 nativeRVA=0xDC9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isPlayerInRange;
        }
    }

    [Token(Token = "0x170030D1")]
    public bool PlaceUpdated
    {
        [Token(Token = "0x6012F82")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F82 nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlaceUpdated__BackingField;
        }
        [Token(Token = "0x6012F83")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06012F83 nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlaceUpdated__BackingField = value;
        }
    }

    [Token(Token = "0x170030D2")]
    public EBtrState BtrState
    {
        [Token(Token = "0x6012F86")]
        [Address(RVA = "0xDC9A00", Offset = "0xDC8400", VA = "0x180DC9A00")]
        get
        {
            // Reimplemented token=0x06012F86 nativeRVA=0xDC9A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._btrState;
        }
        [Token(Token = "0x6012F87")]
        [Address(RVA = "0x11D1460", Offset = "0x11CFE60", VA = "0x1811D1460")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F87 token=0x6012F87 RVA=0x11D1460"); }
    }

    [Token(Token = "0x170030D3")]
    public Quaternion TargetRotation
    {
        [Token(Token = "0x6012F88")]
        [Address(RVA = "0x11D14A0", Offset = "0x11CFEA0", VA = "0x1811D14A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F88 token=0x6012F88 RVA=0x11D14A0"); }
        [Token(Token = "0x6012F89")]
        [Address(RVA = "0x11D14B0", Offset = "0x11CFEB0", VA = "0x1811D14B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F89 token=0x6012F89 RVA=0x11D14B0"); }
    }

    [Token(Token = "0x140003D2")]
    public event Action<EBtrState> OnStateChanged
    {
        [Token(Token = "0x6012F84")]
        [Address(RVA = "0x11D1220", Offset = "0x11CFC20", VA = "0x1811D1220")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F84 token=0x6012F84 RVA=0x11D1220"); }
        [Token(Token = "0x6012F85")]
        [Address(RVA = "0x11D1340", Offset = "0x11CFD40", VA = "0x1811D1340")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F85 token=0x6012F85 RVA=0x11D1340"); }
    }

    [Token(Token = "0x6012F8A")]
    [Address(RVA = "0x11D14C0", Offset = "0x11CFEC0", VA = "0x1811D14C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8A token=0x6012F8A RVA=0x11D14C0");
    }

    [Token(Token = "0x6012F8B")]
    [Address(RVA = "0x11D1700", Offset = "0x11D0100", VA = "0x1811D1700")]
    [AsyncStateMachine(typeof(_003CStartTask_003Ed__75))]
    private Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8B token=0x6012F8B RVA=0x11D1700");
    }

    [Token(Token = "0x6012F8C")]
    [Address(RVA = "0x11D18B0", Offset = "0x11D02B0", VA = "0x1811D18B0")]
    private void OnSpawnOnThePathEvent(BtrSpawnOnThePathEvent spawnEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8C token=0x6012F8C RVA=0x11D18B0");
    }

    [Token(Token = "0x6012F8D")]
    [Address(RVA = "0x11D1970", Offset = "0x11D0370", VA = "0x1811D1970")]
    private void SetVehicleTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8D token=0x6012F8D RVA=0x11D1970");
    }

    [Token(Token = "0x6012F8E")]
    [Address(RVA = "0x11D1AA0", Offset = "0x11D04A0", VA = "0x1811D1AA0")]
    private void InitializeSoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8E token=0x6012F8E RVA=0x11D1AA0");
    }

    [Token(Token = "0x6012F8F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnBtrHitLocal(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F8F token=0x6012F8F RVA=0x6C2000");
    }

    [Token(Token = "0x6012F90")]
    [Address(RVA = "0x11D1AE0", Offset = "0x11D04E0", VA = "0x1811D1AE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F90 token=0x6012F90 RVA=0x11D1AE0");
    }

    [Token(Token = "0x6012F91")]
    [Address(RVA = "0x11D1D20", Offset = "0x11D0720", VA = "0x1811D1D20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F91 token=0x6012F91 RVA=0x11D1D20");
    }

    [Token(Token = "0x6012F92")]
    [Address(RVA = "0x11D27C0", Offset = "0x11D11C0", VA = "0x1811D27C0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F92 token=0x6012F92 RVA=0x11D27C0");
    }

    [Token(Token = "0x6012F93")]
    [Address(RVA = "0x11D28E0", Offset = "0x11D12E0", VA = "0x1811D28E0")]
    private void OnBeforeRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F93 token=0x6012F93 RVA=0x11D28E0");
    }

    [Token(Token = "0x6012F94")]
    [Address(RVA = "0x11D2950", Offset = "0x11D1350", VA = "0x1811D2950")]
    public void InitWheelsData(BTRGlobalSettings btrGlobalSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F94 token=0x6012F94 RVA=0x11D2950");
    }

    [Token(Token = "0x6012F95")]
    [Address(RVA = "0x11D2EC0", Offset = "0x11D18C0", VA = "0x1811D2EC0")]
    private void LerpMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F95 token=0x6012F95 RVA=0x11D2EC0");
    }

    [Token(Token = "0x6012F96")]
    [Address(RVA = "0x11D2FE0", Offset = "0x11D19E0", VA = "0x1811D2FE0")]
    private void RotateWheels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F96 token=0x6012F96 RVA=0x11D2FE0");
    }

    [Token(Token = "0x6012F97")]
    [Address(RVA = "0x11D32D0", Offset = "0x11D1CD0", VA = "0x1811D32D0")]
    private void PlayerInSideRange(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F97 token=0x6012F97 RVA=0x11D32D0");
    }

    [Token(Token = "0x6012F98")]
    [Address(RVA = "0x11D38F0", Offset = "0x11D22F0", VA = "0x1811D38F0")]
    private void PlayerInRange(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F98 token=0x6012F98 RVA=0x11D38F0");
    }

    [Token(Token = "0x6012F99")]
    [Address(RVA = "0x11D3B40", Offset = "0x11D2540", VA = "0x1811D3B40")]
    private void OnPlayerInRange(bool inRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F99 token=0x6012F99 RVA=0x11D3B40");
    }

    [Token(Token = "0x6012F9A")]
    [Address(RVA = "0x11D3BB0", Offset = "0x11D25B0", VA = "0x1811D3BB0")]
    public void SyncViewFromServer(ref ShapshotBTRMessage packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9A token=0x6012F9A RVA=0x11D3BB0");
    }

    [Token(Token = "0x6012F9B")]
    [Address(RVA = "0x11D40A0", Offset = "0x11D2AA0", VA = "0x1811D40A0")]
    public void OpenTransferItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9B token=0x6012F9B RVA=0x11D40A0");
    }

    [Token(Token = "0x6012F9C")]
    [Address(RVA = "0x11D42B0", Offset = "0x11D2CB0", VA = "0x1811D42B0")]
    private bool[][] SidesInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9C token=0x6012F9C RVA=0x11D42B0");
    }

    [Token(Token = "0x6012F9D")]
    [Address(RVA = "0x11D43D0", Offset = "0x11D2DD0", VA = "0x1811D43D0")]
    private bool[][] SidesInfo(BTRSide relativeSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9D token=0x6012F9D RVA=0x11D43D0");
    }

    [Token(Token = "0x6012F9E")]
    [Address(RVA = "0x11D44C0", Offset = "0x11D2EC0", VA = "0x1811D44C0")]
    public BTRSide GetBtrSide(byte sideId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9E token=0x6012F9E RVA=0x11D44C0");
    }

    [Token(Token = "0x6012F9F")]
    [Address(RVA = "0x11D44F0", Offset = "0x11D2EF0", VA = "0x1811D44F0")]
    public byte GetSideId(BTRSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F9F token=0x6012F9F RVA=0x11D44F0");
    }

    [Token(Token = "0x6012FA0")]
    [Address(RVA = "0x11D46C0", Offset = "0x11D30C0", VA = "0x1811D46C0")]
    [AsyncStateMachine(typeof(_003CInteraction_003Ed__96))]
    public Task Interaction(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA0 token=0x6012FA0 RVA=0x11D46C0");
    }

    [Token(Token = "0x6012FA1")]
    [Address(RVA = "0x11D4900", Offset = "0x11D3300", VA = "0x1811D4900")]
    public void Interaction(ObservedPlayerView player, BtrGoInInteractionMessage interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA1 token=0x6012FA1 RVA=0x11D4900");
    }

    [Token(Token = "0x6012FA2")]
    [Address(RVA = "0x11D4A70", Offset = "0x11D3470", VA = "0x1811D4A70")]
    public void Interaction(ObservedPlayerView player, BtrGoOutInteractionMessage interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA2 token=0x6012FA2 RVA=0x11D4A70");
    }

    [Token(Token = "0x6012FA3")]
    [Address(RVA = "0x11D4BE0", Offset = "0x11D35E0", VA = "0x1811D4BE0")]
    private CancellationToken PlayerToken(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA3 token=0x6012FA3 RVA=0x11D4BE0");
    }

    [Token(Token = "0x6012FA4")]
    [Address(RVA = "0x11D4D60", Offset = "0x11D3760", VA = "0x1811D4D60")]
    [AsyncStateMachine(typeof(_003CGoIn_003Ed__100))]
    public Task GoIn(Player player, BTRSide side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA4 token=0x6012FA4 RVA=0x11D4D60");
    }

    [Token(Token = "0x6012FA5")]
    [Address(RVA = "0x11D5000", Offset = "0x11D3A00", VA = "0x1811D5000")]
    [AsyncStateMachine(typeof(_003CGoIn_003Ed__101))]
    private Task GoIn(ObservedPlayerView player, BTRSide side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA5 token=0x6012FA5 RVA=0x11D5000");
    }

    [Token(Token = "0x6012FA6")]
    [Address(RVA = "0x11D52A0", Offset = "0x11D3CA0", VA = "0x1811D52A0")]
    [AsyncStateMachine(typeof(_003CGoOut_003Ed__102))]
    public Task GoOut(Player player, BTRSide side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA6 token=0x6012FA6 RVA=0x11D52A0");
    }

    [Token(Token = "0x6012FA7")]
    [Address(RVA = "0x11D5520", Offset = "0x11D3F20", VA = "0x1811D5520")]
    [AsyncStateMachine(typeof(_003CGoOut_003Ed__103))]
    private Task GoOut(ObservedPlayerView player, BTRSide side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA7 token=0x6012FA7 RVA=0x11D5520");
    }

    [Token(Token = "0x6012FA8")]
    [Address(RVA = "0x11D57A0", Offset = "0x11D41A0", VA = "0x1811D57A0")]
    [AsyncStateMachine(typeof(_003CGoInAnimation_003Ed__104))]
    private Task GoInAnimation(PlayerAnimator animator, bool fast, bool observed, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA8 token=0x6012FA8 RVA=0x11D57A0");
    }

    [Token(Token = "0x6012FA9")]
    [Address(RVA = "0x11D5A30", Offset = "0x11D4430", VA = "0x1811D5A30")]
    [AsyncStateMachine(typeof(_003CGoOutAnimation_003Ed__105))]
    private Task GoOutAnimation(PlayerAnimator animator, bool fast, bool observed, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FA9 token=0x6012FA9 RVA=0x11D5A30");
    }

    [Token(Token = "0x6012FAA")]
    [Address(RVA = "0x11D5CC0", Offset = "0x11D46C0", VA = "0x1811D5CC0")]
    [AsyncStateMachine(typeof(_003CCloseBtrScreen_003Ed__106))]
    private Task CloseBtrScreen(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAA token=0x6012FAA RVA=0x11D5CC0");
    }

    [Token(Token = "0x6012FAB")]
    [Address(RVA = "0x11D5E70", Offset = "0x11D4870", VA = "0x1811D5E70")]
    private int GetBusyPlacesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAB token=0x6012FAB RVA=0x11D5E70");
    }

    [Token(Token = "0x6012FAC")]
    [Address(RVA = "0x11D5F10", Offset = "0x11D4910", VA = "0x1811D5F10")]
    private void HideView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAC token=0x6012FAC RVA=0x11D5F10");
    }

    [Token(Token = "0x6012FAD")]
    [Address(RVA = "0x11D5F40", Offset = "0x11D4940", VA = "0x1811D5F40")]
    private void ShowView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAD token=0x6012FAD RVA=0x11D5F40");
    }

    [Token(Token = "0x6012FAE")]
    [Address(RVA = "0x11D6100", Offset = "0x11D4B00", VA = "0x1811D6100")]
    public BTRView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FAE token=0x6012FAE RVA=0x11D6100");
    }
}
