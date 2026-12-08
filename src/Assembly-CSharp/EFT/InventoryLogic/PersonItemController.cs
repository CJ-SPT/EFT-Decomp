// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FCE")]
public abstract class PersonItemController : ItemController
{
    [Token(Token = "0x400FB36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public readonly EPlayerSide Side;

    [Token(Token = "0x6012433")]
    [Address(RVA = "0x110AF60", Offset = "0x1109960", VA = "0x18110AF60")]
    protected PersonItemController(
        Item rootItem,
        EPlayerSide side,
        string profileId,
        string name,
        [Optional] [DefaultParameterValue(true)] bool canBeLocalized,
        [Optional] [MetadataOffset(Offset = "0x10FA6E")] EOwnerType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012433 token=0x6012433 RVA=0x110AF60");
    }
}
