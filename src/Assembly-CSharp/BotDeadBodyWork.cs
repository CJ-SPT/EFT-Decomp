// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000324")]
public class BotDeadBodyWork : BotData
{
    [Token(Token = "0x2000325")]
    private enum ELookState
    {
        [Token(Token = "0x4001038")]
        Initial,

        [Token(Token = "0x4001039")]
        Loot,

        [Token(Token = "0x400103A")]
        DropBodyVest,

        [Token(Token = "0x400103B")]
        DropBodyBackpack,

        [Token(Token = "0x400103C")]
        Exit,
    }

    [Token(Token = "0x400101D")]
    private const float MOVEITEM_TRANSACTION_DELAY = 1f;

    [Token(Token = "0x400101E")]
    [FieldOffset(Offset = "0x18")]
    private List<DeadBody> _bodies;

    [Token(Token = "0x400101F")]
    [FieldOffset(Offset = "0x20")]
    private float _nextCheckClose;

    [Token(Token = "0x4001020")]
    [FieldOffset(Offset = "0x24")]
    private float _nextPosibleGo;

    [Token(Token = "0x4001021")]
    [FieldOffset(Offset = "0x28")]
    private float _nextCheckBody;

    [Token(Token = "0x4001022")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextShallStopCheck;

    [Token(Token = "0x4001023")]
    [FieldOffset(Offset = "0x30")]
    private float _lastBodyDistCheck;

    [Token(Token = "0x4001024")]
    [FieldOffset(Offset = "0x34")]
    private float _leaveBodyTime;

    [Token(Token = "0x4001025")]
    [FieldOffset(Offset = "0x38")]
    private bool _lookInProgress;

    [Token(Token = "0x4001026")]
    [FieldOffset(Offset = "0x39")]
    private bool _lastDesicion;

    [Token(Token = "0x4001027")]
    [FieldOffset(Offset = "0x40")]
    private DeadBody _activeBody;

    [Token(Token = "0x4001028")]
    [FieldOffset(Offset = "0x48")]
    private bool _isStay;

    [Token(Token = "0x4001029")]
    [FieldOffset(Offset = "0x4C")]
    private ELookState _curLookState;

    [Token(Token = "0x400102A")]
    [FieldOffset(Offset = "0x50")]
    private float _unpauseTime;

    [Token(Token = "0x400102B")]
    [FieldOffset(Offset = "0x58")]
    private List<Item> _itemsCache;

    [Token(Token = "0x400102C")]
    [FieldOffset(Offset = "0x60")]
    private List<CompoundItem> _containersCache;

    [Token(Token = "0x400102D")]
    [FieldOffset(Offset = "0x68")]
    private List<(float Weight, Item Item)> _weightedItems;

    [Token(Token = "0x400102E")]
    [FieldOffset(Offset = "0x70")]
    private int _takeItemsLeft;

    [Token(Token = "0x400102F")]
    [FieldOffset(Offset = "0x74")]
    private int _curItemIndex;

    [Token(Token = "0x4001030")]
    [FieldOffset(Offset = "0x78")]
    private Task<IResult> _moveItemTask;

    [Token(Token = "0x4001031")]
    [FieldOffset(Offset = "0x80")]
    private CancellationTokenSource _lootTokenSource;

    [Token(Token = "0x4001032")]
    [FieldOffset(Offset = "0x88")]
    private Task _lootTask;

    [Token(Token = "0x4001033")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _cachedOffset;

    [Token(Token = "0x4001034")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<float> m_OnStartLookToBody;

    [Token(Token = "0x4001035")]
    public const float LOOK_TO_CLOSE_SAFE_SDIST = 0.0225f;

    [Token(Token = "0x4001036")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private bool ShallUse__BackingField;

    [Token(Token = "0x170004AA")]
    private float LOOK_PERIOD
    {
        [Token(Token = "0x6001420")]
        [Address(RVA = "0x8C3ED0", Offset = "0x8C28D0", VA = "0x1808C3ED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001420 token=0x6001420 RVA=0x8C3ED0"); }
    }

    [Token(Token = "0x170004AB")]
    public bool ShallUse
    {
        [Token(Token = "0x6001421")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001421 nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallUse__BackingField;
        }
        [Token(Token = "0x6001422")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001422 nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallUse__BackingField = value;
        }
    }

    [Token(Token = "0x170004AC")]
    private bool ShallLeave
    {
        [Token(Token = "0x6001423")]
        [Address(RVA = "0x8C3F30", Offset = "0x8C2930", VA = "0x1808C3F30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001423 token=0x6001423 RVA=0x8C3F30"); }
    }

    [Token(Token = "0x1400002E")]
    public event Action<float> OnStartLookToBody
    {
        [Token(Token = "0x600141E")]
        [Address(RVA = "0x8C3C90", Offset = "0x8C2690", VA = "0x1808C3C90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141E token=0x600141E RVA=0x8C3C90"); }
        [Token(Token = "0x600141F")]
        [Address(RVA = "0x8C3DB0", Offset = "0x8C27B0", VA = "0x1808C3DB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141F token=0x600141F RVA=0x8C3DB0"); }
    }

    [Token(Token = "0x6001424")]
    [Address(RVA = "0x8C3F50", Offset = "0x8C2950", VA = "0x1808C3F50")]
    public BotDeadBodyWork(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001424 token=0x6001424 RVA=0x8C3F50");
    }

    [Token(Token = "0x6001425")]
    [Address(RVA = "0x8C4480", Offset = "0x8C2E80", VA = "0x1808C4480")]
    public static void LookToLoot(BotOwner bot, Vector3 posLoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001425 token=0x6001425 RVA=0x8C4480");
    }

    [Token(Token = "0x6001426")]
    [Address(RVA = "0x8C46F0", Offset = "0x8C30F0", VA = "0x1808C46F0")]
    private void StartLook(DeadBody body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001426 token=0x6001426 RVA=0x8C46F0");
    }

    [Token(Token = "0x6001427")]
    [Address(RVA = "0x8C4CA0", Offset = "0x8C36A0", VA = "0x1808C4CA0")]
    private void SetPauseFor(float pTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001427 token=0x6001427 RVA=0x8C4CA0");
    }

    [Token(Token = "0x6001428")]
    [Address(RVA = "0x8C4D10", Offset = "0x8C3710", VA = "0x1808C4D10")]
    public bool HaveBody(out Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001428 token=0x6001428 RVA=0x8C4D10");
    }

    [Token(Token = "0x6001429")]
    [Address(RVA = "0x8C4DB0", Offset = "0x8C37B0", VA = "0x1808C4DB0")]
    private void UpdateLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001429 token=0x6001429 RVA=0x8C4DB0");
    }

    [Token(Token = "0x600142A")]
    [Address(RVA = "0x8C54E0", Offset = "0x8C3EE0", VA = "0x1808C54E0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142A token=0x600142A RVA=0x8C54E0");
    }

    [Token(Token = "0x600142B")]
    [Address(RVA = "0x8C5690", Offset = "0x8C4090", VA = "0x1808C5690")]
    public void UpdateCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142B token=0x600142B RVA=0x8C5690");
    }

    [Token(Token = "0x600142C")]
    [Address(RVA = "0x8C56F0", Offset = "0x8C40F0", VA = "0x1808C56F0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142C token=0x600142C RVA=0x8C56F0");
    }

    [Token(Token = "0x600142D")]
    [Address(RVA = "0x8C5880", Offset = "0x8C4280", VA = "0x1808C5880")]
    protected bool IsClose(out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142D token=0x600142D RVA=0x8C5880");
    }

    [Token(Token = "0x600142E")]
    [Address(RVA = "0x8C5AC0", Offset = "0x8C44C0", VA = "0x1808C5AC0")]
    private void ShallStopUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142E token=0x600142E RVA=0x8C5AC0");
    }

    [Token(Token = "0x600142F")]
    [Address(RVA = "0x8C5D30", Offset = "0x8C4730", VA = "0x1808C5D30")]
    private void CheckBodies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600142F token=0x600142F RVA=0x8C5D30");
    }

    [Token(Token = "0x6001430")]
    [Address(RVA = "0x8C64C0", Offset = "0x8C4EC0", VA = "0x1808C64C0")]
    private void LeaveBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001430 token=0x6001430 RVA=0x8C64C0");
    }

    [Token(Token = "0x6001431")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void LookToBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001431 token=0x6001431 RVA=0x6C2000");
    }

    [Token(Token = "0x6001432")]
    [Address(RVA = "0x8C6570", Offset = "0x8C4F70", VA = "0x1808C6570")]
    private void UseSurgialKit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001432 token=0x6001432 RVA=0x8C6570");
    }

    [Token(Token = "0x6001433")]
    [Address(RVA = "0x8C6660", Offset = "0x8C5060", VA = "0x1808C6660")]
    private void FirstTimeUsed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001433 token=0x6001433 RVA=0x8C6660");
    }

    [Token(Token = "0x6001434")]
    [Address(RVA = "0x8C6740", Offset = "0x8C5140", VA = "0x1808C6740")]
    private void TryGoTo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001434 token=0x6001434 RVA=0x8C6740");
    }

    [Token(Token = "0x6001435")]
    [Address(RVA = "0x8C6BF0", Offset = "0x8C55F0", VA = "0x1808C6BF0")]
    public void CancelLootingProcessIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001435 token=0x6001435 RVA=0x8C6BF0");
    }

    [Token(Token = "0x6001436")]
    [Address(RVA = "0x8C6D50", Offset = "0x8C5750", VA = "0x1808C6D50")]
    [CompilerGenerated]
    private void _003CFirstTimeUsed_003Eb__51_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001436 token=0x6001436 RVA=0x8C6D50");
    }
}
