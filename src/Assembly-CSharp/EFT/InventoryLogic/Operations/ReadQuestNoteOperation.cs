// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003176")]
public sealed class ReadQuestNoteOperation : AbstractOperation
{
    [Token(Token = "0x2003177")]
    public sealed class ReadQuestNoteCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40100F5")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("noteId")]
        public MongoID NoteId;

        [Token(Token = "0x1700305E")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012CDB")]
            [Address(RVA = "0x119C960", Offset = "0x119B360", VA = "0x18119C960")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDB token=0x6012CDB RVA=0x119C960"); }
        }

        [Token(Token = "0x6012CDC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ReadQuestNoteCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDC token=0x6012CDC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40100F3")]
    [FieldOffset(Offset = "0x40")]
    private readonly QuestNote _note;

    [Token(Token = "0x40100F4")]
    [FieldOffset(Offset = "0x48")]
    private readonly Profile _profile;

    [Token(Token = "0x6012CD6")]
    [Address(RVA = "0x119B310", Offset = "0x1199D10", VA = "0x18119B310")]
    public ReadQuestNoteOperation(ushort id, QuestNote note, Profile profile, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD6 token=0x6012CD6 RVA=0x119B310");
    }

    [Token(Token = "0x6012CD7")]
    [Address(RVA = "0x119C700", Offset = "0x119B100", VA = "0x18119C700", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD7 token=0x6012CD7 RVA=0x119C700");
    }

    [Token(Token = "0x6012CD8")]
    [Address(RVA = "0x119C7A0", Offset = "0x119B1A0", VA = "0x18119C7A0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD8 token=0x6012CD8 RVA=0x119C7A0");
    }

    [Token(Token = "0x6012CD9")]
    [Address(RVA = "0x119C880", Offset = "0x119B280", VA = "0x18119C880", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD9 token=0x6012CD9 RVA=0x119C880");
    }

    [Token(Token = "0x6012CDA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDA token=0x6012CDA RVA=0x6C2000");
    }
}
