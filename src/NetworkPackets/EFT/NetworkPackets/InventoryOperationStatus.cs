// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000017")]
public struct InventoryOperationStatus
{
    [Token(Token = "0x400007D")]
    [FieldOffset(Offset = "0x0")]
    public ushort Id;

    [Token(Token = "0x400007E")]
    [FieldOffset(Offset = "0x4")]
    public EOperationStatus Status;

    [Token(Token = "0x400007F")]
    [FieldOffset(Offset = "0x8")]
    public string Error;

    [Token(Token = "0x4000080")]
    [FieldOffset(Offset = "0x10")]
    public int InventoryHashSum;

    [Token(Token = "0x4000081")]
    [FieldOffset(Offset = "0x14")]
    public bool BadBeforeExecuting;

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x486F9D0", Offset = "0x486E3D0", VA = "0x18486F9D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x486F9D0");
    }
}
