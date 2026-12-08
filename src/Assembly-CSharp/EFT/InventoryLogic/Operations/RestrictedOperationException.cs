// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003131")]
public abstract class RestrictedOperationException : NotImplementedException
{
    [Token(Token = "0x401004B")]
    [FieldOffset(Offset = "0x90")]
    private readonly Type _operationType;

    [Token(Token = "0x1700303B")]
    public override string Message
    {
        [Token(Token = "0x6012BEE")]
        [Address(RVA = "0x118BF30", Offset = "0x118A930", VA = "0x18118BF30", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BEE token=0x6012BEE RVA=0x118BF30"); }
    }

    [Token(Token = "0x1700303C")]
    protected abstract string Description
    {
        [Token(Token = "0x6012BEF")]
        get;
    }

    [Token(Token = "0x6012BF0")]
    [Address(RVA = "0x118BF90", Offset = "0x118A990", VA = "0x18118BF90")]
    protected RestrictedOperationException(IInventoryOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BF0 token=0x6012BF0 RVA=0x118BF90");
    }
}
