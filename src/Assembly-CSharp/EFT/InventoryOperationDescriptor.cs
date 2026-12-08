// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200194D")]
[GenerateBinarySerialization]
public abstract class InventoryOperationDescriptor : IOperationInfo
{
    [Token(Token = "0x40094DC")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ushort OperationId__BackingField;

    [Token(Token = "0x40094DD")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private MongoID OwnerId__BackingField;

    [Token(Token = "0x17001856")]
    public ushort OperationId
    {
        [Token(Token = "0x6009FCD")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009FCD nativeRVA=0x760300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OperationId__BackingField;
        }
        [Token(Token = "0x6009FCE")]
        [Address(RVA = "0x760310", Offset = "0x75ED10", VA = "0x180760310")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FCE token=0x6009FCE RVA=0x760310"); }
    }

    [Token(Token = "0x17001857")]
    public MongoID OwnerId
    {
        [Token(Token = "0x6009FCF")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FCF token=0x6009FCF RVA=0x760320"); }
        [Token(Token = "0x6009FD0")]
        [Address(RVA = "0x760340", Offset = "0x75ED40", VA = "0x180760340")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FD0 token=0x6009FD0 RVA=0x760340"); }
    }

    [Token(Token = "0x17001858")]
    public IOperationInfo Operation
    {
        [Token(Token = "0x6009FD1")]
        [Address(RVA = "0x7603B0", Offset = "0x75EDB0", VA = "0x1807603B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FD1 token=0x6009FD1 RVA=0x7603B0"); }
    }

    [Token(Token = "0x6009FD2")]
    public abstract OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player);

    [Token(Token = "0x6009FD3")]
    [Address(RVA = "0x760490", Offset = "0x75EE90", VA = "0x180760490", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FD3 token=0x6009FD3 RVA=0x760490");
    }

    [Token(Token = "0x6009FD4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected InventoryOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FD4 token=0x6009FD4 RVA=0x6C2000");
    }
}
