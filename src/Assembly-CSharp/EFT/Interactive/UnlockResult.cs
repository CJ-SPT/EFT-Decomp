// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Interactive;

[Token(Token = "0x2003552")]
public sealed class UnlockResult : InteractionResult, IOperationResult, IRollable
{
    [Token(Token = "0x40110EC")]
    [FieldOffset(Offset = "0x18")]
    public readonly KeyComponent Key;

    [Token(Token = "0x40110ED")]
    [FieldOffset(Offset = "0x20")]
    public readonly bool Succeed;

    [Token(Token = "0x40110EE")]
    [FieldOffset(Offset = "0x21")]
    public readonly bool KeyChargeConsumed;

    [Token(Token = "0x40110EF")]
    [FieldOffset(Offset = "0x28")]
    private readonly ItemAddress _from;

    [Token(Token = "0x40110F0")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    private readonly DiscardResult _discardResult;

    [Token(Token = "0x6014713")]
    [Address(RVA = "0x13808F0", Offset = "0x137F2F0", VA = "0x1813808F0")]
    public UnlockResult([CanBeNull] KeyComponent key, [CanBeNull] DiscardResult discardResult, bool succeed, bool keyChargeConsumed = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014713 token=0x6014713 RVA=0x13808F0");
    }

    [Token(Token = "0x6014714")]
    [Address(RVA = "0x1380A80", Offset = "0x137F480", VA = "0x181380A80", Slot = "6")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014714 token=0x6014714 RVA=0x1380A80");
    }

    [Token(Token = "0x6014715")]
    [Address(RVA = "0x1380AC0", Offset = "0x137F4C0", VA = "0x181380AC0", Slot = "4")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014715 token=0x6014715 RVA=0x1380AC0");
    }

    [Token(Token = "0x6014716")]
    [Address(RVA = "0x1380C00", Offset = "0x137F600", VA = "0x181380C00", Slot = "5")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014716 token=0x6014716 RVA=0x1380C00");
    }
}
