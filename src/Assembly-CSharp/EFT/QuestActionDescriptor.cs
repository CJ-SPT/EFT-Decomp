// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D16")]
public abstract class QuestActionDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x400AAEB")]
    [FieldOffset(Offset = "0x30")]
    public string QuestId;

    [Token(Token = "0x600BFC7")]
    [Address(RVA = "0x951F00", Offset = "0x950900", VA = "0x180951F00", Slot = "6")]
    public sealed override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC7 token=0x600BFC7 RVA=0x951F00");
    }

    [Token(Token = "0x600BFC8")]
    protected abstract OperationCreationResult<AbstractOperation> ToQuestOperation(Player player);

    [Token(Token = "0x600BFC9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected QuestActionDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC9 token=0x600BFC9 RVA=0x6C2000");
    }
}
