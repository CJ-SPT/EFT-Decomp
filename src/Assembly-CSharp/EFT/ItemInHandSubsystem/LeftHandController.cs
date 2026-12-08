// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ItemInHandSubsystem;

[Token(Token = "0x20028D6")]
public class LeftHandController : ILeftHandController
{
    [Token(Token = "0x400E404")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item, Transform, bool> m_OnTakeOrRemoveItem;

    [Token(Token = "0x400E405")]
    [FieldOffset(Offset = "0x18")]
    private readonly PlayerAnimator _playerAnimator;

    [Token(Token = "0x400E406")]
    [FieldOffset(Offset = "0x20")]
    private readonly ILeftHandInteractionEvents _events;

    [Token(Token = "0x400E407")]
    [FieldOffset(Offset = "0x28")]
    private readonly Transform _handBone;

    [Token(Token = "0x400E408")]
    [FieldOffset(Offset = "0x30")]
    private Item _item;

    [Token(Token = "0x400E409")]
    [FieldOffset(Offset = "0x38")]
    private Transform _leftHandItem;

    [Token(Token = "0x400E40A")]
    [FieldOffset(Offset = "0x40")]
    private bool _isUsingHand;

    [Token(Token = "0x400E40B")]
    [FieldOffset(Offset = "0x41")]
    private bool _inAction;

    [Token(Token = "0x400E40C")]
    [FieldOffset(Offset = "0x42")]
    private bool _isRemovingItem;

    [Token(Token = "0x400E40D")]
    [FieldOffset(Offset = "0x43")]
    private bool _busy;

    [Token(Token = "0x400E40E")]
    [FieldOffset(Offset = "0x44")]
    private bool _removeNotified;

    [Token(Token = "0x400E40F")]
    [FieldOffset(Offset = "0x45")]
    private bool _hasForcedRemove;

    [Token(Token = "0x400E410")]
    [FieldOffset(Offset = "0x48")]
    private float _forcedRemoveSpeed;

    [Token(Token = "0x170026AA")]
    public bool IsUsing
    {
        [Token(Token = "0x601007F")]
        [Address(RVA = "0xECE7A0", Offset = "0xECD1A0", VA = "0x180ECE7A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601007F token=0x601007F RVA=0xECE7A0"); }
    }

    [Token(Token = "0x170026AB")]
    public bool InAction
    {
        [Token(Token = "0x6010080")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "7")]
        get
        {
            // Reimplemented token=0x06010080 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inAction;
        }
    }

    [Token(Token = "0x14000328")]
    public event Action<Item, Transform, bool> OnTakeOrRemoveItem
    {
        [Token(Token = "0x601007D")]
        [Address(RVA = "0xECE580", Offset = "0xECCF80", VA = "0x180ECE580", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601007D token=0x601007D RVA=0xECE580"); }
        [Token(Token = "0x601007E")]
        [Address(RVA = "0xECE690", Offset = "0xECD090", VA = "0x180ECE690", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601007E token=0x601007E RVA=0xECE690"); }
    }

    [Token(Token = "0x601007C")]
    [Address(RVA = "0xECE470", Offset = "0xECCE70", VA = "0x180ECE470")]
    public LeftHandController(PlayerAnimator animator, ILeftHandInteractionEvents events, Transform handBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601007C token=0x601007C RVA=0xECE470");
    }

    [Token(Token = "0x6010081")]
    [Address(RVA = "0xECE7B0", Offset = "0xECD1B0", VA = "0x180ECE7B0", Slot = "8")]
    public void ToggleHand(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010081 token=0x6010081 RVA=0xECE7B0");
    }

    [Token(Token = "0x6010082")]
    [Address(RVA = "0xECE840", Offset = "0xECD240", VA = "0x180ECE840", Slot = "9")]
    public void RemoveItem(float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010082 token=0x6010082 RVA=0xECE840");
    }

    [Token(Token = "0x6010083")]
    [Address(RVA = "0xECE870", Offset = "0xECD270", VA = "0x180ECE870")]
    private void BeginTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010083 token=0x6010083 RVA=0xECE870");
    }

    [Token(Token = "0x6010084")]
    [Address(RVA = "0xECE890", Offset = "0xECD290", VA = "0x180ECE890")]
    private void BeginRemove(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010084 token=0x6010084 RVA=0xECE890");
    }

    [Token(Token = "0x6010085")]
    [Address(RVA = "0xECE980", Offset = "0xECD380", VA = "0x180ECE980")]
    private void SetLeftHandInAnimator(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010085 token=0x6010085 RVA=0xECE980");
    }

    [Token(Token = "0x6010086")]
    [Address(RVA = "0xECEA60", Offset = "0xECD460", VA = "0x180ECEA60")]
    private void SetRemoveSpeedInAnimator(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010086 token=0x6010086 RVA=0xECEA60");
    }

    [Token(Token = "0x6010087")]
    [Address(RVA = "0xECEB30", Offset = "0xECD530", VA = "0x180ECEB30")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010087 token=0x6010087 RVA=0xECEB30");
    }

    [Token(Token = "0x6010088")]
    [Address(RVA = "0xECECF0", Offset = "0xECD6F0", VA = "0x180ECECF0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010088 token=0x6010088 RVA=0xECECF0");
    }

    [Token(Token = "0x6010089")]
    [Address(RVA = "0xECEEB0", Offset = "0xECD8B0", VA = "0x180ECEEB0")]
    private void OnTakeItem(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010089 token=0x6010089 RVA=0xECEEB0");
    }

    [Token(Token = "0x601008A")]
    [Address(RVA = "0xECF0A0", Offset = "0xECDAA0", VA = "0x180ECF0A0")]
    private void OnRemoveItem(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008A token=0x601008A RVA=0xECF0A0");
    }

    [Token(Token = "0x601008B")]
    [Address(RVA = "0xECF0C0", Offset = "0xECDAC0", VA = "0x180ECF0C0")]
    private void StartAction(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008B token=0x601008B RVA=0xECF0C0");
    }

    [Token(Token = "0x601008C")]
    [Address(RVA = "0xECF0D0", Offset = "0xECDAD0", VA = "0x180ECF0D0")]
    private void EndAction(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008C token=0x601008C RVA=0xECF0D0");
    }

    [Token(Token = "0x601008D")]
    [Address(RVA = "0xECF120", Offset = "0xECDB20", VA = "0x180ECF120")]
    private void NotifyItemRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008D token=0x601008D RVA=0xECF120");
    }

    [Token(Token = "0x601008E")]
    [Address(RVA = "0xECF2E0", Offset = "0xECDCE0", VA = "0x180ECF2E0")]
    private void CreateItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008E token=0x601008E RVA=0xECF2E0");
    }

    [Token(Token = "0x601008F")]
    [Address(RVA = "0xECF490", Offset = "0xECDE90", VA = "0x180ECF490")]
    private void SetItemInHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601008F token=0x601008F RVA=0xECF490");
    }

    [Token(Token = "0x6010090")]
    [Address(RVA = "0xECF840", Offset = "0xECE240", VA = "0x180ECF840")]
    private void DestroyItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010090 token=0x6010090 RVA=0xECF840");
    }

    [Token(Token = "0x6010091")]
    [Address(RVA = "0xECF9C0", Offset = "0xECE3C0", VA = "0x180ECF9C0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010091 token=0x6010091 RVA=0xECF9C0");
    }
}
