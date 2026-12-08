// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003173")]
public sealed class ReadQuestLinkOperation : AbstractOperation
{
    [Token(Token = "0x2003174")]
    public sealed class ReadQuestLinkCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40100F1")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("id")]
        public MongoID LinkId;

        [Token(Token = "0x1700305D")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012CD2")]
            [Address(RVA = "0x119C100", Offset = "0x119AB00", VA = "0x18119C100")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD2 token=0x6012CD2 RVA=0x119C100"); }
        }

        [Token(Token = "0x6012CD3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ReadQuestLinkCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD3 token=0x6012CD3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40100EF")]
    [FieldOffset(Offset = "0x40")]
    private readonly QuestNoteLink _link;

    [Token(Token = "0x40100F0")]
    [FieldOffset(Offset = "0x48")]
    private readonly Profile _profile;

    [Token(Token = "0x6012CCD")]
    [Address(RVA = "0x119B310", Offset = "0x1199D10", VA = "0x18119B310")]
    public ReadQuestLinkOperation(ushort id, QuestNoteLink link, Profile profile, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CCD token=0x6012CCD RVA=0x119B310");
    }

    [Token(Token = "0x6012CCE")]
    [Address(RVA = "0x119B3F0", Offset = "0x1199DF0", VA = "0x18119B3F0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CCE token=0x6012CCE RVA=0x119B3F0");
    }

    [Token(Token = "0x6012CCF")]
    [Address(RVA = "0x119BF60", Offset = "0x119A960", VA = "0x18119BF60", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CCF token=0x6012CCF RVA=0x119BF60");
    }

    [Token(Token = "0x6012CD0")]
    [Address(RVA = "0x119C030", Offset = "0x119AA30", VA = "0x18119C030", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD0 token=0x6012CD0 RVA=0x119C030");
    }

    [Token(Token = "0x6012CD1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CD1 token=0x6012CD1 RVA=0x6C2000");
    }
}
