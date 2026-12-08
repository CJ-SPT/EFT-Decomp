// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200032A")]
public class BotDoorOpener
{
    [Token(Token = "0x200032B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x400106F")]
        [FieldOffset(Offset = "0x10")]
        public BotDoorOpener _003C_003E4__this;

        [Token(Token = "0x4001070")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 pointLookForward;

        [Token(Token = "0x4001071")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 pointAfterDoor;

        [Token(Token = "0x4001072")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 firstLookDirection;

        [Token(Token = "0x4001073")]
        [FieldOffset(Offset = "0x3C")]
        public float magnitude;

        [Token(Token = "0x4001074")]
        [FieldOffset(Offset = "0x40")]
        public Vector3 secondLookDirection;

        [Token(Token = "0x4001075")]
        [FieldOffset(Offset = "0x50")]
        public Action _003C_003E9__3;

        [Token(Token = "0x4001076")]
        [FieldOffset(Offset = "0x58")]
        public Action _003C_003E9__2;

        [Token(Token = "0x4001077")]
        [FieldOffset(Offset = "0x60")]
        public Action _003C_003E9__1;

        [Token(Token = "0x600145A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145A token=0x600145A RVA=0x6C2000");
        }

        [Token(Token = "0x600145B")]
        [Address(RVA = "0x8CC2A0", Offset = "0x8CACA0", VA = "0x1808CC2A0")]
        internal void _003CRunEnteringDoorSequence_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145B token=0x600145B RVA=0x8CC2A0");
        }

        [Token(Token = "0x600145C")]
        [Address(RVA = "0x8CC560", Offset = "0x8CAF60", VA = "0x1808CC560")]
        internal void _003CRunEnteringDoorSequence_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145C token=0x600145C RVA=0x8CC560");
        }

        [Token(Token = "0x600145D")]
        [Address(RVA = "0x8CC9D0", Offset = "0x8CB3D0", VA = "0x1808CC9D0")]
        internal void _003CRunEnteringDoorSequence_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145D token=0x600145D RVA=0x8CC9D0");
        }

        [Token(Token = "0x600145E")]
        [Address(RVA = "0x8CCE40", Offset = "0x8CB840", VA = "0x1808CCE40")]
        internal void _003CRunEnteringDoorSequence_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145E token=0x600145E RVA=0x8CCE40");
        }
    }

    [Token(Token = "0x400104E")]
    public const float DIR_SIDE_MAX_SQRT = 4f;

    [Token(Token = "0x400104F")]
    public const float MAX_DIST_SQR = 4f;

    [Token(Token = "0x4001050")]
    private const float CHECK_RUN_DIST_SQR = 27.039997f;

    [Token(Token = "0x4001051")]
    private const float INTERACT_PERIOD_BREACH = 2.7f;

    [Token(Token = "0x4001052")]
    private const float OPEN_DIST_SQR = 16f;

    [Token(Token = "0x4001053")]
    private const float PERIOD_DOOR_OPEN = 3f;

    [Token(Token = "0x4001054")]
    private const float PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT = 15f;

    [Token(Token = "0x4001055")]
    private const float STOP_SPRINT_DIST_SQR = 27.039997f;

    [Token(Token = "0x4001056")]
    private const float STOP_SPRINT_PERIOD = 4f;

    [Token(Token = "0x4001057")]
    private const float DIST_TO_INTERACT = 0.3f;

    [Token(Token = "0x4001058")]
    private const float DIST_SQR_TO_INTERACT = 0.09f;

    [Token(Token = "0x4001059")]
    [FieldOffset(Offset = "0x10")]
    public bool NearDoor;

    [Token(Token = "0x400105A")]
    [FieldOffset(Offset = "0x14")]
    public DoorInteractionStatus _lastFrameDoorInteractionStatus;

    [Token(Token = "0x400105B")]
    [FieldOffset(Offset = "0x18")]
    private NavMeshDoorLink _currentDoorLink;

    [Token(Token = "0x400105C")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotOwner _owner;

    [Token(Token = "0x400105D")]
    [FieldOffset(Offset = "0x28")]
    private float _traversingEnd;

    [Token(Token = "0x400105E")]
    [FieldOffset(Offset = "0x2C")]
    private float _searchCloseDoorTime;

    [Token(Token = "0x400105F")]
    [FieldOffset(Offset = "0x30")]
    private float _comeToDoorLast;

    [Token(Token = "0x4001060")]
    [FieldOffset(Offset = "0x34")]
    private float _nextWaitInteractedDoor;

    [Token(Token = "0x4001061")]
    [FieldOffset(Offset = "0x38")]
    private bool _shallStartInteract;

    [Token(Token = "0x4001062")]
    [FieldOffset(Offset = "0x3C")]
    private float _nextStartStop;

    [Token(Token = "0x4001063")]
    [FieldOffset(Offset = "0x40")]
    private float _refreshWayPeriod;

    [Token(Token = "0x4001064")]
    [FieldOffset(Offset = "0x44")]
    private bool _doBreach;

    [Token(Token = "0x4001065")]
    [FieldOffset(Offset = "0x45")]
    private bool _breachRolledForCurrentDoor;

    [Token(Token = "0x4001066")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _interactPosition;

    [Token(Token = "0x4001067")]
    [FieldOffset(Offset = "0x54")]
    private bool _enteringDoorSequence;

    [Token(Token = "0x4001068")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnEndInteract;

    [Token(Token = "0x4001069")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool Interacting__BackingField;

    [Token(Token = "0x400106A")]
    [FieldOffset(Offset = "0x68")]
    private Door _lastInteractingDoor;

    [Token(Token = "0x400106B")]
    [FieldOffset(Offset = "0x70")]
    private EDoorState _lastInteractingDoorState;

    [Token(Token = "0x400106C")]
    [FieldOffset(Offset = "0x74")]
    private float _prevFrameSDistToDoorInteractionPoint;

    [Token(Token = "0x400106D")]
    [FieldOffset(Offset = "0x78")]
    private float _lastSDistToDoorInteractPointUpdateTime;

    [Token(Token = "0x400106E")]
    [FieldOffset(Offset = "0x7C")]
    private float _nextWantPassCheck;

    [Token(Token = "0x170004AE")]
    public Vector3 LookPoint
    {
        [Token(Token = "0x6001442")]
        [Address(RVA = "0x8C7E40", Offset = "0x8C6840", VA = "0x1808C7E40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001442 token=0x6001442 RVA=0x8C7E40"); }
    }

    [Token(Token = "0x170004AF")]
    public bool HaveDoorToOpen
    {
        [Token(Token = "0x6001443")]
        [Address(RVA = "0x8C8120", Offset = "0x8C6B20", VA = "0x1808C8120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001443 token=0x6001443 RVA=0x8C8120"); }
    }

    [Token(Token = "0x170004B0")]
    private float InteractPeriodStandart
    {
        [Token(Token = "0x6001444")]
        [Address(RVA = "0x8C81F0", Offset = "0x8C6BF0", VA = "0x1808C81F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001444 token=0x6001444 RVA=0x8C81F0"); }
    }

    [Token(Token = "0x170004B1")]
    public bool Interacting
    {
        [Token(Token = "0x6001445")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001445 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Interacting__BackingField;
        }
        [Token(Token = "0x6001446")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001446 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Interacting__BackingField = value;
        }
    }

    [Token(Token = "0x1400002F")]
    public event Action OnEndInteract
    {
        [Token(Token = "0x6001440")]
        [Address(RVA = "0x8C7C60", Offset = "0x8C6660", VA = "0x1808C7C60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001440 token=0x6001440 RVA=0x8C7C60"); }
        [Token(Token = "0x6001441")]
        [Address(RVA = "0x8C7D50", Offset = "0x8C6750", VA = "0x1808C7D50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001441 token=0x6001441 RVA=0x8C7D50"); }
    }

    [Token(Token = "0x6001447")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public BotDoorOpener(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001447 token=0x6001447 RVA=0x710A20");
    }

    [Token(Token = "0x6001448")]
    [Address(RVA = "0x8C8240", Offset = "0x8C6C40", VA = "0x1808C8240")]
    private float GetNextWantPassCheckPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001448 token=0x6001448 RVA=0x8C8240");
    }

    [Token(Token = "0x6001449")]
    [Address(RVA = "0x8C82F0", Offset = "0x8C6CF0", VA = "0x1808C82F0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001449 token=0x6001449 RVA=0x8C82F0");
    }

    [Token(Token = "0x600144A")]
    [Address(RVA = "0x8C8B00", Offset = "0x8C7500", VA = "0x1808C8B00")]
    public DoorInteractionStatus UpdateDoorInteractionStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144A token=0x600144A RVA=0x8C8B00");
    }

    [Token(Token = "0x600144B")]
    [Address(RVA = "0x8C8D20", Offset = "0x8C7720", VA = "0x1808C8D20")]
    public bool DogFightHaveNearestDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144B token=0x600144B RVA=0x8C8D20");
    }

    [Token(Token = "0x600144C")]
    [Address(RVA = "0x8C8F20", Offset = "0x8C7920", VA = "0x1808C8F20")]
    private void WaitForDoorOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144C token=0x600144C RVA=0x8C8F20");
    }

    [Token(Token = "0x600144D")]
    [Address(RVA = "0x8C9180", Offset = "0x8C7B80", VA = "0x1808C9180")]
    private List<NavMeshDoorLink> FindCurrentDoorLinks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144D token=0x600144D RVA=0x8C9180");
    }

    [Token(Token = "0x600144E")]
    [Address(RVA = "0x8C9330", Offset = "0x8C7D30", VA = "0x1808C9330")]
    private bool TryPassCurrentDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144E token=0x600144E RVA=0x8C9330");
    }

    [Token(Token = "0x600144F")]
    [Address(RVA = "0x8C9880", Offset = "0x8C8280", VA = "0x1808C9880")]
    private bool SearchCloseDoor(List<NavMeshDoorLink> cellDoorLinks, out bool wantPass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144F token=0x600144F RVA=0x8C9880");
    }

    [Token(Token = "0x6001450")]
    [Address(RVA = "0x8CA340", Offset = "0x8C8D40", VA = "0x1808CA340")]
    public void TraverseDoorLink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001450 token=0x6001450 RVA=0x8CA340");
    }

    [Token(Token = "0x6001451")]
    [Address(RVA = "0x8CA350", Offset = "0x8C8D50", VA = "0x1808CA350")]
    public void Interact(Door door, EInteractionType Etype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001451 token=0x6001451 RVA=0x8CA350");
    }

    [Token(Token = "0x6001452")]
    [Address(RVA = "0x8CA670", Offset = "0x8C9070", VA = "0x1808CA670")]
    private float GetSDistToDoor(NavMeshDoorLink doorLink)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001452 token=0x6001452 RVA=0x8CA670");
    }

    [Token(Token = "0x6001453")]
    [Address(RVA = "0x8CA760", Offset = "0x8C9160", VA = "0x1808CA760")]
    private NavMeshDoorLink GetClosestLink(List<NavMeshDoorLink> list, NavMeshDoorLink exclude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001453 token=0x6001453 RVA=0x8CA760");
    }

    [Token(Token = "0x6001454")]
    [Address(RVA = "0x8CAA50", Offset = "0x8C9450", VA = "0x1808CAA50")]
    private bool CheckCanRun(NavMeshDoorLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001454 token=0x6001454 RVA=0x8CAA50");
    }

    [Token(Token = "0x6001455")]
    [Address(RVA = "0x8CAEA0", Offset = "0x8C98A0", VA = "0x1808CAEA0")]
    private float GetDelayBeforeOpenDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001455 token=0x6001455 RVA=0x8CAEA0");
    }

    [Token(Token = "0x6001456")]
    [Address(RVA = "0x8CAEB0", Offset = "0x8C98B0", VA = "0x1808CAEB0")]
    private void RunEnteringDoorSequence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001456 token=0x6001456 RVA=0x8CAEB0");
    }

    [Token(Token = "0x6001457")]
    [Address(RVA = "0x8CB730", Offset = "0x8CA130", VA = "0x1808CB730")]
    private void InteractionWithDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001457 token=0x6001457 RVA=0x8CB730");
    }

    [Token(Token = "0x6001458")]
    [Address(RVA = "0x8CBAE0", Offset = "0x8CA4E0", VA = "0x1808CBAE0")]
    private bool ForcedNotClose(NavMeshDoorLink infoStruct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001458 token=0x6001458 RVA=0x8CBAE0");
    }

    [Token(Token = "0x6001459")]
    [Address(RVA = "0x8CBB80", Offset = "0x8CA580", VA = "0x1808CBB80")]
    private bool WantPassTheDoor(Vector3 goTo, NavMeshDoorLink infoStruct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001459 token=0x6001459 RVA=0x8CBB80");
    }
}
