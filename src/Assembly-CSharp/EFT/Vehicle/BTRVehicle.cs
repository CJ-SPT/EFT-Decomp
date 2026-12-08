// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x2003225")]
public sealed class BTRVehicle : VehicleBase
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003226")]
    [CompilerGenerated]
    private struct _003C_003CInteractInternal_003Eg__BusyState_007C70_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4010425")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010426")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010427")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRVehicle _003C_003E4__this;

        [Token(Token = "0x4010428")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013091")]
        [Address(RVA = "0x11F1A20", Offset = "0x11F0420", VA = "0x1811F1A20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013091 token=0x6013091 RVA=0x11F1A20");
        }

        [Token(Token = "0x6013092")]
        [Address(RVA = "0x11F1D50", Offset = "0x11F0750", VA = "0x1811F1D50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013092 token=0x6013092 RVA=0x11F1D50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003227")]
    [CompilerGenerated]
    private struct _003C_003CInteractInternal_003Eg__BusyState_007C70_1_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4010429")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401042A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401042B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BTRVehicle _003C_003E4__this;

        [Token(Token = "0x401042C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013093")]
        [Address(RVA = "0x11F1DB0", Offset = "0x11F07B0", VA = "0x1811F1DB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013093 token=0x6013093 RVA=0x11F1DB0");
        }

        [Token(Token = "0x6013094")]
        [Address(RVA = "0x11F20E0", Offset = "0x11F0AE0", VA = "0x1811F20E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013094 token=0x6013094 RVA=0x11F20E0");
        }
    }

    [Token(Token = "0x4010406")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [SerializeField]
    private float _explosionDistance;

    [Token(Token = "0x4010407")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1BC")]
    public float ExplosionDistanceSqr;

    [Token(Token = "0x4010408")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    public Transform bodyViewRoot;

    [Token(Token = "0x4010409")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public BTRTurretServer BTRTurret;

    [Token(Token = "0x401040A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    public Vector3 botPosition;

    [Token(Token = "0x401040B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DC")]
    [Header("SLOTS INFO")]
    public byte LeftSideState;

    [Token(Token = "0x401040C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DD")]
    public byte LeftSlot0State;

    [Token(Token = "0x401040D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DE")]
    public byte LeftSlot1State;

    [Token(Token = "0x401040E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DF")]
    public byte RightSideState;

    [Token(Token = "0x401040F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    public byte RightSlot0State;

    [Token(Token = "0x4010410")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E1")]
    public byte RightSlot1State;

    [Token(Token = "0x4010411")]
    private const int BTR_DOOR_BUSY_DURATION_MS = 2000;

    [Token(Token = "0x4010412")]
    private const float ENEMY_PLAYERS_NEAR_BTR_RANGE_SQR = 900f;

    [Token(Token = "0x4010413")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [SerializeField]
    private List<BTRPassenger> _passengers;

    [Token(Token = "0x4010414")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private readonly List<Player> _blackListPlayers;

    [Token(Token = "0x4010415")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private readonly List<string> _blackListGroups;

    [Token(Token = "0x4010416")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private readonly List<BTRPassenger> _goOutList;

    [Token(Token = "0x4010417")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [SerializeField]
    private Transform _leftSlot0Point;

    [Token(Token = "0x4010418")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [SerializeField]
    private Transform _leftSlot1Point;

    [Token(Token = "0x4010419")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [SerializeField]
    private Transform _rightSlot0Point;

    [Token(Token = "0x401041A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    [SerializeField]
    private Transform _rightSlot1Point;

    [Token(Token = "0x401041B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [Header("BOX KILLER")]
    [SerializeField]
    private BoxCollider _killCollider;

    [Token(Token = "0x401041C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    [SerializeField]
    private LayerMask _playerLayer;

    [Token(Token = "0x401041D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private OverlapBoxCollider _overlapBoxCollider;

    [Token(Token = "0x401041E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [CompilerGenerated]
    private Action<Player> m_OnPlayerAdded;

    [Token(Token = "0x401041F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [CompilerGenerated]
    private Action<Player> m_OnPlayerRemoved;

    [Token(Token = "0x4010420")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [CompilerGenerated]
    private Action<Player> m_OnHitFromPlayer;

    [Token(Token = "0x4010421")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [CompilerGenerated]
    private Action<byte, byte, bool> m_GoInEvent;

    [Token(Token = "0x4010422")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [CompilerGenerated]
    private Action m_GoOutEvent;

    [Token(Token = "0x4010423")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [SerializeField]
    private string _offlineLayerMaskName;

    [Token(Token = "0x4010424")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [SerializeField]
    private List<BallisticCollider> _ballisticColliders;

    [Token(Token = "0x170030DD")]
    public IReadOnlyList<BTRPassenger> Passengers
    {
        [Token(Token = "0x601305E")]
        [Address(RVA = "0x809D60", Offset = "0x808760", VA = "0x180809D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601305E token=0x601305E RVA=0x809D60"); }
    }

    [Token(Token = "0x140003D3")]
    public event Action<Player> OnPlayerAdded
    {
        [Token(Token = "0x601305F")]
        [Address(RVA = "0x11EBEE0", Offset = "0x11EA8E0", VA = "0x1811EBEE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601305F token=0x601305F RVA=0x11EBEE0"); }
        [Token(Token = "0x6013060")]
        [Address(RVA = "0x11EC000", Offset = "0x11EAA00", VA = "0x1811EC000")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013060 token=0x6013060 RVA=0x11EC000"); }
    }

    [Token(Token = "0x140003D4")]
    public event Action<Player> OnPlayerRemoved
    {
        [Token(Token = "0x6013061")]
        [Address(RVA = "0x11EC120", Offset = "0x11EAB20", VA = "0x1811EC120")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013061 token=0x6013061 RVA=0x11EC120"); }
        [Token(Token = "0x6013062")]
        [Address(RVA = "0x11EC240", Offset = "0x11EAC40", VA = "0x1811EC240")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013062 token=0x6013062 RVA=0x11EC240"); }
    }

    [Token(Token = "0x140003D5")]
    public event Action<Player> OnHitFromPlayer
    {
        [Token(Token = "0x6013063")]
        [Address(RVA = "0x11EC360", Offset = "0x11EAD60", VA = "0x1811EC360")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013063 token=0x6013063 RVA=0x11EC360"); }
        [Token(Token = "0x6013064")]
        [Address(RVA = "0x11EC480", Offset = "0x11EAE80", VA = "0x1811EC480")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013064 token=0x6013064 RVA=0x11EC480"); }
    }

    [Token(Token = "0x140003D6")]
    public event Action<byte, byte, bool> GoInEvent
    {
        [Token(Token = "0x6013065")]
        [Address(RVA = "0x11EC5A0", Offset = "0x11EAFA0", VA = "0x1811EC5A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013065 token=0x6013065 RVA=0x11EC5A0"); }
        [Token(Token = "0x6013066")]
        [Address(RVA = "0x11EC6C0", Offset = "0x11EB0C0", VA = "0x1811EC6C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013066 token=0x6013066 RVA=0x11EC6C0"); }
    }

    [Token(Token = "0x140003D7")]
    public event Action GoOutEvent
    {
        [Token(Token = "0x6013067")]
        [Address(RVA = "0x11EC7E0", Offset = "0x11EB1E0", VA = "0x1811EC7E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013067 token=0x6013067 RVA=0x11EC7E0"); }
        [Token(Token = "0x6013068")]
        [Address(RVA = "0x11EC8E0", Offset = "0x11EB2E0", VA = "0x1811EC8E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013068 token=0x6013068 RVA=0x11EC8E0"); }
    }

    [Token(Token = "0x601305D")]
    [Address(RVA = "0x11EBEC0", Offset = "0x11EA8C0", VA = "0x1811EBEC0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601305D token=0x601305D RVA=0x11EBEC0");
    }

    [Token(Token = "0x6013069")]
    [Address(RVA = "0x11EC9E0", Offset = "0x11EB3E0", VA = "0x1811EC9E0", Slot = "18")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013069 token=0x6013069 RVA=0x11EC9E0");
    }

    [Token(Token = "0x601306A")]
    [Address(RVA = "0x11ECE40", Offset = "0x11EB840", VA = "0x1811ECE40", Slot = "19")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306A token=0x601306A RVA=0x11ECE40");
    }

    [Token(Token = "0x601306B")]
    [Address(RVA = "0x11ED190", Offset = "0x11EBB90", VA = "0x1811ED190", Slot = "22")]
    protected override void ExtractPassengers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306B token=0x601306B RVA=0x11ED190");
    }

    [Token(Token = "0x601306C")]
    [Address(RVA = "0x11ED1A0", Offset = "0x11EBBA0", VA = "0x1811ED1A0")]
    private void DisableRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306C token=0x601306C RVA=0x11ED1A0");
    }

    [Token(Token = "0x601306D")]
    [Address(RVA = "0x11ED300", Offset = "0x11EBD00", VA = "0x1811ED300")]
    private void HitPedestrian(Collider targetCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306D token=0x601306D RVA=0x11ED300");
    }

    [Token(Token = "0x601306E")]
    [Address(RVA = "0x11ED6F0", Offset = "0x11EC0F0", VA = "0x1811ED6F0")]
    private DamageInfo GetBtrDamage(IPlayer player, BodyPartCollider partCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306E token=0x601306E RVA=0x11ED6F0");
    }

    [Token(Token = "0x601306F")]
    [Address(RVA = "0x11EDAE0", Offset = "0x11EC4E0", VA = "0x1811EDAE0")]
    private void ApplyHitFromBtr(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601306F token=0x601306F RVA=0x11EDAE0");
    }

    [Token(Token = "0x6013070")]
    [Address(RVA = "0x11EDDB0", Offset = "0x11EC7B0", VA = "0x1811EDDB0", Slot = "21")]
    public override void HitFromPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013070 token=0x6013070 RVA=0x11EDDB0");
    }

    [Token(Token = "0x6013071")]
    [Address(RVA = "0x11EDF80", Offset = "0x11EC980", VA = "0x1811EDF80", Slot = "20")]
    protected override bool IsDoorsClosed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013071 token=0x6013071 RVA=0x11EDF80");
    }

    [Token(Token = "0x6013072")]
    [Address(RVA = "0x11EDFA0", Offset = "0x11EC9A0", VA = "0x1811EDFA0")]
    public bool IsPassenger(IPlayer player, out BTRPassenger passengerInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013072 token=0x6013072 RVA=0x11EDFA0");
    }

    [Token(Token = "0x6013073")]
    [Address(RVA = "0x11EE310", Offset = "0x11ECD10", VA = "0x1811EE310")]
    public bool IsInBlackList(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013073 token=0x6013073 RVA=0x11EE310");
    }

    [Token(Token = "0x6013074")]
    [Address(RVA = "0x11EE750", Offset = "0x11ED150", VA = "0x1811EE750")]
    private bool CanInteract(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013074 token=0x6013074 RVA=0x11EE750");
    }

    [Token(Token = "0x6013075")]
    [Address(RVA = "0x11EE7C0", Offset = "0x11ED1C0", VA = "0x1811EE7C0")]
    public void AddPlayerToBlackList(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013075 token=0x6013075 RVA=0x11EE7C0");
    }

    [Token(Token = "0x6013076")]
    [Address(RVA = "0x11EE8F0", Offset = "0x11ED2F0", VA = "0x1811EE8F0")]
    public void RemoveFromBlackList(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013076 token=0x6013076 RVA=0x11EE8F0");
    }

    [Token(Token = "0x6013077")]
    [Address(RVA = "0x11EE950", Offset = "0x11ED350", VA = "0x1811EE950")]
    public void ClearBlacklist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013077 token=0x6013077 RVA=0x11EE950");
    }

    [Token(Token = "0x6013078")]
    [Address(RVA = "0x11EEA00", Offset = "0x11ED400", VA = "0x1811EEA00")]
    public void GoOutFromServer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013078 token=0x6013078 RVA=0x11EEA00");
    }

    [Token(Token = "0x6013079")]
    [Address(RVA = "0x11EEA40", Offset = "0x11ED440", VA = "0x1811EEA40")]
    public void EveryoneGoOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013079 token=0x6013079 RVA=0x11EEA40");
    }

    [Token(Token = "0x601307A")]
    [Address(RVA = "0x11EEC00", Offset = "0x11ED600", VA = "0x1811EEC00")]
    private void AddPassenger(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307A token=0x601307A RVA=0x11EEC00");
    }

    [Token(Token = "0x601307B")]
    [Address(RVA = "0x11EED50", Offset = "0x11ED750", VA = "0x1811EED50")]
    private void RemovePassenger(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307B token=0x601307B RVA=0x11EED50");
    }

    [Token(Token = "0x601307C")]
    [Address(RVA = "0x11EEFB0", Offset = "0x11ED9B0", VA = "0x1811EEFB0")]
    private void AddToGoOutList(BTRPassenger passenger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307C token=0x601307C RVA=0x11EEFB0");
    }

    [Token(Token = "0x601307D")]
    [Address(RVA = "0x11EF030", Offset = "0x11EDA30", VA = "0x1811EF030")]
    private void RemoveFromGoOutList(BTRPassenger passenger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307D token=0x601307D RVA=0x11EF030");
    }

    [Token(Token = "0x601307E")]
    [Address(RVA = "0x11EF0C0", Offset = "0x11EDAC0", VA = "0x1811EF0C0")]
    private void ProcessGoOutList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307E token=0x601307E RVA=0x11EF0C0");
    }

    [Token(Token = "0x601307F")]
    [Address(RVA = "0x11EF390", Offset = "0x11EDD90", VA = "0x1811EF390")]
    public Transform GetPoint(BTRPassenger passenger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601307F token=0x601307F RVA=0x11EF390");
    }

    [Token(Token = "0x6013080")]
    [Address(RVA = "0x11EF3F0", Offset = "0x11EDDF0", VA = "0x1811EF3F0")]
    private void ApplyPoint(BTRPassenger passenger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013080 token=0x6013080 RVA=0x11EF3F0");
    }

    [Token(Token = "0x6013081")]
    [Address(RVA = "0x11EF5E0", Offset = "0x11EDFE0", VA = "0x1811EF5E0")]
    private EBtrInteractionStatus TryPassengerGoOut(BTRPassenger passenger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013081 token=0x6013081 RVA=0x11EF5E0");
    }

    [Token(Token = "0x6013082")]
    [Address(RVA = "0x11EF640", Offset = "0x11EE040", VA = "0x1811EF640")]
    public void Interact(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013082 token=0x6013082 RVA=0x11EF640");
    }

    [Token(Token = "0x6013083")]
    [Address(RVA = "0x11EF6E0", Offset = "0x11EE0E0", VA = "0x1811EF6E0")]
    private EBtrInteractionStatus InteractInternal(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013083 token=0x6013083 RVA=0x11EF6E0");
    }

    [Token(Token = "0x6013084")]
    [Address(RVA = "0x11EFDF0", Offset = "0x11EE7F0", VA = "0x1811EFDF0")]
    private EBtrInteractionStatus ProcessSlot(Player player, InteractWithBtrPacket packet, ref byte slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013084 token=0x6013084 RVA=0x11EFDF0");
    }

    [Token(Token = "0x6013085")]
    [Address(RVA = "0x11F0200", Offset = "0x11EEC00", VA = "0x1811F0200")]
    private void SetPlayerFlags(Player player, bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013085 token=0x6013085 RVA=0x11F0200");
    }

    [Token(Token = "0x6013086")]
    [Address(RVA = "0x11F03A0", Offset = "0x11EEDA0", VA = "0x1811F03A0")]
    private void SetSlotWoInteraction(BTRPassenger passenger, byte state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013086 token=0x6013086 RVA=0x11F03A0");
    }

    [Token(Token = "0x6013087")]
    [Address(RVA = "0x11F04A0", Offset = "0x11EEEA0", VA = "0x1811F04A0")]
    private void ProcessSlot(byte slot, ref byte slot0, ref byte slot1, byte state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013087 token=0x6013087 RVA=0x11F04A0");
    }

    [Token(Token = "0x6013088")]
    [Address(RVA = "0x11F0510", Offset = "0x11EEF10", VA = "0x1811F0510")]
    private void SendNotificationToClient(Player player, EBtrInteractionStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013088 token=0x6013088 RVA=0x11F0510");
    }

    [Token(Token = "0x6013089")]
    [Address(RVA = "0x11F0590", Offset = "0x11EEF90", VA = "0x1811F0590", Slot = "23")]
    protected override void OnIncomingToDestination(string pathID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013089 token=0x6013089 RVA=0x11F0590");
    }

    [Token(Token = "0x601308A")]
    [Address(RVA = "0x11F0670", Offset = "0x11EF070", VA = "0x1811F0670")]
    private bool IsAnyPassengerInGroupWithAggressor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308A token=0x601308A RVA=0x11F0670");
    }

    [Token(Token = "0x601308B")]
    [Address(RVA = "0x11F0A10", Offset = "0x11EF410", VA = "0x1811F0A10")]
    private bool IsAnyEnemyNearBtrInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308B token=0x601308B RVA=0x11F0A10");
    }

    [Token(Token = "0x601308C")]
    [Address(RVA = "0x11F0F50", Offset = "0x11EF950", VA = "0x1811F0F50")]
    private void SetVehicleTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308C token=0x601308C RVA=0x11F0F50");
    }

    [Token(Token = "0x601308D")]
    [Address(RVA = "0x11F1080", Offset = "0x11EFA80", VA = "0x1811F1080")]
    private void SetOfflineLayerMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308D token=0x601308D RVA=0x11F1080");
    }

    [Token(Token = "0x601308E")]
    [Address(RVA = "0x11F13D0", Offset = "0x11EFDD0", VA = "0x1811F13D0")]
    public BTRVehicle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308E token=0x601308E RVA=0x11F13D0");
    }

    [Token(Token = "0x601308F")]
    [Address(RVA = "0x11F16C0", Offset = "0x11F00C0", VA = "0x1811F16C0")]
    [AsyncStateMachine(typeof(_003C_003CInteractInternal_003Eg__BusyState_007C70_0_003Ed))]
    [CompilerGenerated]
    private Task _003CInteractInternal_003Eg__BusyState_007C70_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601308F token=0x601308F RVA=0x11F16C0");
    }

    [Token(Token = "0x6013090")]
    [Address(RVA = "0x11F1870", Offset = "0x11F0270", VA = "0x1811F1870")]
    [AsyncStateMachine(typeof(_003C_003CInteractInternal_003Eg__BusyState_007C70_1_003Ed))]
    [CompilerGenerated]
    private Task _003CInteractInternal_003Eg__BusyState_007C70_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013090 token=0x6013090 RVA=0x11F1870");
    }
}
