// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA5")]
public sealed class SplitOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x2001AA6")]
    private sealed class SplitIdGenerator : IDatabaseIdGenerator
    {
        [Token(Token = "0x4009BF7")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly MongoID NextId__BackingField;

        [Token(Token = "0x170019D2")]
        public MongoID NextId
        {
            [Token(Token = "0x600AED1")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000", Slot = "4")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED1 token=0x600AED1 RVA=0x7FA000"); }
        }

        [Token(Token = "0x600AED2")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        public SplitIdGenerator(MongoID id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED2 token=0x600AED2 RVA=0x7FA020");
        }

        [Token(Token = "0x600AED3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void RollBack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED3 token=0x600AED3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4009BF2")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BF3")]
    [FieldOffset(Offset = "0x38")]
    public string CloneId;

    [Token(Token = "0x4009BF4")]
    [FieldOffset(Offset = "0x40")]
    public ItemAddressDescriptor From;

    [Token(Token = "0x4009BF5")]
    [FieldOffset(Offset = "0x48")]
    public ItemAddressDescriptor To;

    [Token(Token = "0x4009BF6")]
    [FieldOffset(Offset = "0x50")]
    public int Count;

    [Token(Token = "0x600AECE")]
    [Address(RVA = "0x7F95C0", Offset = "0x7F7FC0", VA = "0x1807F95C0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECE token=0x600AECE RVA=0x7F95C0");
    }

    [Token(Token = "0x600AECF")]
    [Address(RVA = "0x7F9D70", Offset = "0x7F8770", VA = "0x1807F9D70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECF token=0x600AECF RVA=0x7F9D70");
    }

    [Token(Token = "0x600AED0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SplitOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED0 token=0x600AED0 RVA=0x6C2000");
    }
}
