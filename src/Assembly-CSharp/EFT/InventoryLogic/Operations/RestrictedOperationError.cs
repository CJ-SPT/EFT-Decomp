// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003130")]
public abstract class RestrictedOperationError : Error
{
    [Token(Token = "0x401004A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Type _descriptorType;

    [Token(Token = "0x1700303A")]
    protected abstract string Description
    {
        [Token(Token = "0x6012BEB")]
        get;
    }

    [Token(Token = "0x6012BEC")]
    [Address(RVA = "0x118BE00", Offset = "0x118A800", VA = "0x18118BE00")]
    protected RestrictedOperationError(InventoryOperationDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BEC token=0x6012BEC RVA=0x118BE00");
    }

    [Token(Token = "0x6012BED")]
    [Address(RVA = "0x118BEC0", Offset = "0x118A8C0", VA = "0x18118BEC0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BED token=0x6012BED RVA=0x118BEC0");
    }
}
