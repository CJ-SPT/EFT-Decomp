// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022DF")]
public class NightVisionMount : MonoBehaviour, IDress, IAddHandler, IItemRelatedView, IRemoveHandler
{
    [Token(Token = "0x400C837")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CurveRotator _rotator;

    [Token(Token = "0x400C838")]
    [FieldOffset(Offset = "0x28")]
    private Item _mount;

    [Token(Token = "0x400C839")]
    [FieldOffset(Offset = "0x30")]
    private Slot[] _mountSlots;

    [Token(Token = "0x400C83A")]
    [FieldOffset(Offset = "0x38")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x400C83B")]
    [FieldOffset(Offset = "0x40")]
    private TogglableComponent _currentNightVision;

    [Token(Token = "0x400C83C")]
    [FieldOffset(Offset = "0x48")]
    private Action _visorsSubscription;

    [Token(Token = "0x600DF41")]
    [Address(RVA = "0xC5E080", Offset = "0xC5CA80", VA = "0x180C5E080", Slot = "4")]
    public void Init(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF41 token=0x600DF41 RVA=0xC5E080");
    }

    [Token(Token = "0x600DF42")]
    [Address(RVA = "0xC5E1C0", Offset = "0xC5CBC0", VA = "0x180C5E1C0", Slot = "7")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF42 token=0x600DF42 RVA=0xC5E1C0");
    }

    [Token(Token = "0x600DF43")]
    [Address(RVA = "0xC5E260", Offset = "0xC5CC60", VA = "0x180C5E260", Slot = "6")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF43 token=0x600DF43 RVA=0xC5E260");
    }

    [Token(Token = "0x600DF44")]
    [Address(RVA = "0xC5E300", Offset = "0xC5CD00", VA = "0x180C5E300")]
    private void OnItemAddedOrRemoved(IContainer slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF44 token=0x600DF44 RVA=0xC5E300");
    }

    [Token(Token = "0x600DF45")]
    [Address(RVA = "0xC5E360", Offset = "0xC5CD60", VA = "0x180C5E360")]
    private void UpdateState(bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF45 token=0x600DF45 RVA=0xC5E360");
    }

    [Token(Token = "0x600DF46")]
    [Address(RVA = "0xC5E5C0", Offset = "0xC5CFC0", VA = "0x180C5E5C0")]
    private void SetNightVision([CanBeNull] TogglableComponent togglableComponent, bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF46 token=0x600DF46 RVA=0xC5E5C0");
    }

    [Token(Token = "0x600DF47")]
    [Address(RVA = "0xC5E760", Offset = "0xC5D160", VA = "0x180C5E760")]
    private void OnVisorsChanged(bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF47 token=0x600DF47 RVA=0xC5E760");
    }

    [Token(Token = "0x600DF48")]
    [Address(RVA = "0xC5EA10", Offset = "0xC5D410", VA = "0x180C5EA10", Slot = "5")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF48 token=0x600DF48 RVA=0xC5EA10");
    }

    [Token(Token = "0x600DF49")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NightVisionMount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF49 token=0x600DF49 RVA=0x6C3700");
    }

    [Token(Token = "0x600DF4A")]
    [Address(RVA = "0xC5EA80", Offset = "0xC5D480", VA = "0x180C5EA80")]
    [CompilerGenerated]
    private void _003CSetNightVision_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF4A token=0x600DF4A RVA=0xC5EA80");
    }
}
