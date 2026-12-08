// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BD8")]
public class CustomItem : MonoBehaviour
{
    [Token(Token = "0x2000BD9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4004720")]
        [FieldOffset(Offset = "0x10")]
        public Slot currentSlot;

        [Token(Token = "0x4004721")]
        [FieldOffset(Offset = "0x18")]
        public CustomItem _003C_003E4__this;

        [Token(Token = "0x6005446")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005446 token=0x6005446 RVA=0x6C2000");
        }

        [Token(Token = "0x6005447")]
        [Address(RVA = "0x1EC85C0", Offset = "0x1EC6FC0", VA = "0x181EC85C0")]
        internal void _003CInit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005447 token=0x6005447 RVA=0x1EC85C0");
        }
    }

    [Token(Token = "0x400471A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private MeshFilter _meshFilter;

    [Token(Token = "0x400471B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomItemData _data;

    [Token(Token = "0x400471C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private EClippingCustoms _itemType;

    [Token(Token = "0x400471D")]
    [FieldOffset(Offset = "0x40")]
    private CompositeDisposable _unsubscribe;

    [Token(Token = "0x400471E")]
    [FieldOffset(Offset = "0x0")]
    public static Dictionary<EClippingCustoms, EquipmentSlot[]> InterestSlots;

    [Token(Token = "0x400471F")]
    [FieldOffset(Offset = "0x48")]
    private PlayerBody _playerBody;

    [Token(Token = "0x600543D")]
    [Address(RVA = "0x1EC77C0", Offset = "0x1EC61C0", VA = "0x181EC77C0")]
    public void Init(PlayerBody playerBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543D token=0x600543D RVA=0x1EC77C0");
    }

    [Token(Token = "0x600543E")]
    [Address(RVA = "0x1EC7CC0", Offset = "0x1EC66C0", VA = "0x181EC7CC0")]
    private void ProceedItemChanged(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543E token=0x600543E RVA=0x1EC7CC0");
    }

    [Token(Token = "0x600543F")]
    [Address(RVA = "0x1EC7F50", Offset = "0x1EC6950", VA = "0x181EC7F50")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600543F token=0x600543F RVA=0x1EC7F50");
    }

    [Token(Token = "0x6005440")]
    [Address(RVA = "0x1EC7F50", Offset = "0x1EC6950", VA = "0x181EC7F50")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005440 token=0x6005440 RVA=0x1EC7F50");
    }

    [Token(Token = "0x6005441")]
    [Address(RVA = "0x1EC7FD0", Offset = "0x1EC69D0", VA = "0x181EC7FD0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005441 token=0x6005441 RVA=0x1EC7FD0");
    }

    [Token(Token = "0x6005442")]
    [Address(RVA = "0x1EC8110", Offset = "0x1EC6B10", VA = "0x181EC8110")]
    private bool NeedCustom(EClippingCustoms customs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005442 token=0x6005442 RVA=0x1EC8110");
    }

    [Token(Token = "0x6005443")]
    [Address(RVA = "0x1EC8130", Offset = "0x1EC6B30", VA = "0x181EC8130")]
    private void SetIsCustom(bool isCustom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005443 token=0x6005443 RVA=0x1EC8130");
    }

    [Token(Token = "0x6005444")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CustomItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005444 token=0x6005444 RVA=0x6C3700");
    }

    [Token(Token = "0x6005445")]
    [Address(RVA = "0x1EC82D0", Offset = "0x1EC6CD0", VA = "0x181EC82D0")]
    static CustomItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005445 token=0x6005445 RVA=0x1EC82D0");
    }
}
