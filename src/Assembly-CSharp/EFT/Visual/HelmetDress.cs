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

[Token(Token = "0x20022D8")]
public class HelmetDress : MonoBehaviour, IDress, IAddHandler, IItemRelatedView, IRemoveHandler
{
    [Token(Token = "0x400C820")]
    [FieldOffset(Offset = "0x20")]
    public Quaternion OffRotation;

    [Token(Token = "0x400C821")]
    [FieldOffset(Offset = "0x30")]
    public Quaternion OnRotation;

    [Token(Token = "0x400C822")]
    [FieldOffset(Offset = "0x40")]
    public Transform HingeTransform;

    [Token(Token = "0x400C823")]
    [FieldOffset(Offset = "0x48")]
    public HysteresisFilter Filter;

    [Token(Token = "0x400C824")]
    [FieldOffset(Offset = "0x50")]
    private Item _helmet;

    [Token(Token = "0x400C825")]
    [FieldOffset(Offset = "0x58")]
    private Slot[] _helmetSlots;

    [Token(Token = "0x400C826")]
    [FieldOffset(Offset = "0x60")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x400C827")]
    [FieldOffset(Offset = "0x68")]
    private FaceShieldComponent _currentFaceShield;

    [Token(Token = "0x400C828")]
    [FieldOffset(Offset = "0x70")]
    private Action _unsubscribe;

    [Token(Token = "0x600DF16")]
    [Address(RVA = "0xC5B8D0", Offset = "0xC5A2D0", VA = "0x180C5B8D0", Slot = "4")]
    public void Init(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF16 token=0x600DF16 RVA=0xC5B8D0");
    }

    [Token(Token = "0x600DF17")]
    [Address(RVA = "0xC5BB60", Offset = "0xC5A560", VA = "0x180C5BB60", Slot = "7")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF17 token=0x600DF17 RVA=0xC5BB60");
    }

    [Token(Token = "0x600DF18")]
    [Address(RVA = "0xC5BC00", Offset = "0xC5A600", VA = "0x180C5BC00", Slot = "6")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF18 token=0x600DF18 RVA=0xC5BC00");
    }

    [Token(Token = "0x600DF19")]
    [Address(RVA = "0xC5BCA0", Offset = "0xC5A6A0", VA = "0x180C5BCA0")]
    private void OnItemAddedOrRemoved(IContainer slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF19 token=0x600DF19 RVA=0xC5BCA0");
    }

    [Token(Token = "0x600DF1A")]
    [Address(RVA = "0xC5BD00", Offset = "0xC5A700", VA = "0x180C5BD00")]
    private void UpdateState(bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1A token=0x600DF1A RVA=0xC5BD00");
    }

    [Token(Token = "0x600DF1B")]
    [Address(RVA = "0xC5BF20", Offset = "0xC5A920", VA = "0x180C5BF20")]
    private void SetFaceShield([CanBeNull] FaceShieldComponent faceShield, bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1B token=0x600DF1B RVA=0xC5BF20");
    }

    [Token(Token = "0x600DF1C")]
    [Address(RVA = "0xC5C120", Offset = "0xC5AB20", VA = "0x180C5C120")]
    private void OnFaceShieldChanged(bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1C token=0x600DF1C RVA=0xC5C120");
    }

    [Token(Token = "0x600DF1D")]
    [Address(RVA = "0xC5C170", Offset = "0xC5AB70", VA = "0x180C5C170", Slot = "5")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1D token=0x600DF1D RVA=0xC5C170");
    }

    [Token(Token = "0x600DF1E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HelmetDress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1E token=0x600DF1E RVA=0x6C3700");
    }

    [Token(Token = "0x600DF1F")]
    [Address(RVA = "0xC5C1E0", Offset = "0xC5ABE0", VA = "0x180C5C1E0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__9_0(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF1F token=0x600DF1F RVA=0xC5C1E0");
    }

    [Token(Token = "0x600DF20")]
    [Address(RVA = "0xC5C310", Offset = "0xC5AD10", VA = "0x180C5C310")]
    [CompilerGenerated]
    private void _003CSetFaceShield_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF20 token=0x600DF20 RVA=0xC5C310");
    }
}
