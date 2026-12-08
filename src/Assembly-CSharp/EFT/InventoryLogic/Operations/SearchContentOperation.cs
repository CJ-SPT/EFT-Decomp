// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003181")]
public abstract class SearchContentOperation : AbstractOperation
{
    [Token(Token = "0x401010B")]
    [FieldOffset(Offset = "0x40")]
    internal readonly SearchableItem Item;

    [Token(Token = "0x401010C")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private DateTime StartTime__BackingField;

    [Token(Token = "0x17003063")]
    public DateTime StartTime
    {
        [Token(Token = "0x6012D01")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D01 token=0x6012D01 RVA=0x718780"); }
        [Token(Token = "0x6012D02")]
        [Address(RVA = "0x73CBE0", Offset = "0x73B5E0", VA = "0x18073CBE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D02 token=0x6012D02 RVA=0x73CBE0"); }
    }

    [Token(Token = "0x6012CFA")]
    [Address(RVA = "0x119EA60", Offset = "0x119D460", VA = "0x18119EA60")]
    protected SearchContentOperation(ushort id, ItemController controller, SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CFA token=0x6012CFA RVA=0x119EA60");
    }

    [Token(Token = "0x6012CFB")]
    [Address(RVA = "0x119EB10", Offset = "0x119D510", VA = "0x18119EB10")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CFB token=0x6012CFB RVA=0x119EB10");
    }

    [Token(Token = "0x6012CFC")]
    public abstract void Terminate();

    [Token(Token = "0x6012CFD")]
    [Address(RVA = "0x119EB60", Offset = "0x119D560", VA = "0x18119EB60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CFD token=0x6012CFD RVA=0x119EB60");
    }

    [Token(Token = "0x6012CFE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CFE token=0x6012CFE RVA=0x6C2000");
    }

    [Token(Token = "0x6012CFF")]
    [Address(RVA = "0x119ED60", Offset = "0x119D760", VA = "0x18119ED60", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CFF token=0x6012CFF RVA=0x119ED60");
    }

    [Token(Token = "0x6012D00")]
    [Address(RVA = "0x119EE80", Offset = "0x119D880", VA = "0x18119EE80", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D00 token=0x6012D00 RVA=0x119EE80");
    }
}
