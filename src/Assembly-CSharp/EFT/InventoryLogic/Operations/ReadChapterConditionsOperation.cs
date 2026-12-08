// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200316C")]
public sealed class ReadChapterConditionsOperation : AbstractOperation
{
    [Token(Token = "0x200316D")]
    [Flags]
    public enum EChapterConditionType
    {
        [Token(Token = "0x40100E6")]
        Main = 1,

        [Token(Token = "0x40100E7")]
        Optional = 2,

        [Token(Token = "0x40100E8")]
        All = Main | Optional,
    }

    [Token(Token = "0x200316E")]
    public sealed class ReadChapterConditionsCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40100E9")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("id")]
        public MongoID ConditionId;

        [Token(Token = "0x1700305B")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012CC0")]
            [Address(RVA = "0x119ACF0", Offset = "0x11996F0", VA = "0x18119ACF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC0 token=0x6012CC0 RVA=0x119ACF0"); }
        }

        [Token(Token = "0x6012CC1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ReadChapterConditionsCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CC1 token=0x6012CC1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40100E1")]
    [FieldOffset(Offset = "0x40")]
    private readonly QuestChapter _chapter;

    [Token(Token = "0x40100E2")]
    [FieldOffset(Offset = "0x48")]
    private readonly Profile _profile;

    [Token(Token = "0x40100E3")]
    [FieldOffset(Offset = "0x50")]
    private readonly EChapterConditionType _type;

    [Token(Token = "0x40100E4")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<MongoID> _unreadConditions;

    [Token(Token = "0x6012CBA")]
    [Address(RVA = "0x119A000", Offset = "0x1198A00", VA = "0x18119A000")]
    public ReadChapterConditionsOperation(
        ushort id,
        QuestChapter chapter,
        Profile profile,
        ItemController itemController,
        QuestBook questBook,
        EChapterConditionType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBA token=0x6012CBA RVA=0x119A000");
    }

    [Token(Token = "0x6012CBB")]
    [Address(RVA = "0x119A5C0", Offset = "0x1198FC0", VA = "0x18119A5C0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBB token=0x6012CBB RVA=0x119A5C0");
    }

    [Token(Token = "0x6012CBC")]
    [Address(RVA = "0x119A810", Offset = "0x1199210", VA = "0x18119A810", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBC token=0x6012CBC RVA=0x119A810");
    }

    [Token(Token = "0x6012CBD")]
    [Address(RVA = "0x119A950", Offset = "0x1199350", VA = "0x18119A950", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBD token=0x6012CBD RVA=0x119A950");
    }

    [Token(Token = "0x6012CBE")]
    [Address(RVA = "0x119A990", Offset = "0x1199390", VA = "0x18119A990", Slot = "11")]
    public override IEnumerable<BaseInventoryCommand> ToBaseInventoryCommands(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBE token=0x6012CBE RVA=0x119A990");
    }

    [Token(Token = "0x6012CBF")]
    [Address(RVA = "0x119AC80", Offset = "0x1199680", VA = "0x18119AC80", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CBF token=0x6012CBF RVA=0x119AC80");
    }
}
