// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030A2")]
public readonly struct GridResizeResult : IContainerResizeResult, IOperationResult, IRollable
{
    [Token(Token = "0x400FE99")]
    [FieldOffset(Offset = "0x0")]
    private readonly Grid _grid;

    [Token(Token = "0x400FE9A")]
    [FieldOffset(Offset = "0x8")]
    private readonly IntVec2 _oldSize;

    [Token(Token = "0x400FE9B")]
    [FieldOffset(Offset = "0x10")]
    private readonly IntVec2 _newSize;

    [Token(Token = "0x17002FC1")]
    public bool IsRealResize
    {
        [Token(Token = "0x6012949")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012949 token=0x6012949 RVA=0x746A10"); }
    }

    [Token(Token = "0x601294A")]
    [Address(RVA = "0x11697A0", Offset = "0x11681A0", VA = "0x1811697A0")]
    public GridResizeResult(Grid grid, IntVec2 oldSize, IntVec2 newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294A token=0x601294A RVA=0x11697A0");
    }

    [Token(Token = "0x601294B")]
    [Address(RVA = "0x1169810", Offset = "0x1168210", VA = "0x181169810", Slot = "7")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294B token=0x601294B RVA=0x1169810");
    }

    [Token(Token = "0x601294C")]
    [Address(RVA = "0x1169860", Offset = "0x1168260", VA = "0x181169860", Slot = "5")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294C token=0x601294C RVA=0x1169860");
    }

    [Token(Token = "0x601294D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294D token=0x601294D RVA=0x746A10");
    }
}
