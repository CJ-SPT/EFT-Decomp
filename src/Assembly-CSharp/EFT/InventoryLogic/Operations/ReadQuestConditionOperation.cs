// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003170")]
public sealed class ReadQuestConditionOperation : AbstractOperation
{
    [Token(Token = "0x2003171")]
    public sealed class ReadQuestConditionCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40100ED")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("id")]
        public MongoID ConditionId;

        [Token(Token = "0x1700305C")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012CC9")]
            [Address(RVA = "0x119B660", Offset = "0x119A060", VA = "0x18119B660")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC9 token=0x6012CC9 RVA=0x119B660"); }
        }

        [Token(Token = "0x6012CCA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ReadQuestConditionCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CCA token=0x6012CCA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40100EB")]
    [FieldOffset(Offset = "0x40")]
    private readonly Condition _condition;

    [Token(Token = "0x40100EC")]
    [FieldOffset(Offset = "0x48")]
    private readonly Profile _profile;

    [Token(Token = "0x6012CC4")]
    [Address(RVA = "0x119B310", Offset = "0x1199D10", VA = "0x18119B310")]
    public ReadQuestConditionOperation(ushort id, Condition condition, Profile profile, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC4 token=0x6012CC4 RVA=0x119B310");
    }

    [Token(Token = "0x6012CC5")]
    [Address(RVA = "0x119B3F0", Offset = "0x1199DF0", VA = "0x18119B3F0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC5 token=0x6012CC5 RVA=0x119B3F0");
    }

    [Token(Token = "0x6012CC6")]
    [Address(RVA = "0x119B4C0", Offset = "0x1199EC0", VA = "0x18119B4C0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC6 token=0x6012CC6 RVA=0x119B4C0");
    }

    [Token(Token = "0x6012CC7")]
    [Address(RVA = "0x119B590", Offset = "0x1199F90", VA = "0x18119B590", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC7 token=0x6012CC7 RVA=0x119B590");
    }

    [Token(Token = "0x6012CC8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC8 token=0x6012CC8 RVA=0x6C2000");
    }
}
