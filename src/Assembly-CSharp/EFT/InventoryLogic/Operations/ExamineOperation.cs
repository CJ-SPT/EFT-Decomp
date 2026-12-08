// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003157")]
public sealed class ExamineOperation : AbstractOperation
{
    [Serializable]
    [Token(Token = "0x2003158")]
    public sealed class ExamineCommand : CommandWithOwner
    {
        [Token(Token = "0x40100A7")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40100A8")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x40100A9")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private MongoID ItemTemplate__BackingField;

        [Token(Token = "0x17003041")]
        [JsonIgnore]
        public MongoID ItemTemplate
        {
            [Token(Token = "0x6012C5B")]
            [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5B token=0x6012C5B RVA=0x90B890"); }
            [Token(Token = "0x6012C5C")]
            [Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5C token=0x6012C5C RVA=0x11942C0"); }
        }

        [Token(Token = "0x6012C5D")]
        [Address(RVA = "0x1194330", Offset = "0x1192D30", VA = "0x181194330")]
        public ExamineCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5D token=0x6012C5D RVA=0x1194330");
        }
    }

    [Token(Token = "0x40100A3")]
    [FieldOffset(Offset = "0x40")]
    public readonly float ExamineTime;

    [Token(Token = "0x40100A4")]
    [FieldOffset(Offset = "0x48")]
    private readonly Item _item;

    [Token(Token = "0x40100A5")]
    [FieldOffset(Offset = "0x50")]
    private readonly IInventoryProfileInfo _profile;

    [Token(Token = "0x40100A6")]
    [FieldOffset(Offset = "0x58")]
    private ExamineItemEventArgs _eventArgs;

    [Token(Token = "0x6012C55")]
    [Address(RVA = "0x11936E0", Offset = "0x11920E0", VA = "0x1811936E0")]
    internal ExamineOperation(ushort id, ItemController controller, IInventoryProfileInfo profile, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C55 token=0x6012C55 RVA=0x11936E0");
    }

    [Token(Token = "0x6012C56")]
    [Address(RVA = "0x1193950", Offset = "0x1192350", VA = "0x181193950")]
    public void FakeExecute(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C56 token=0x6012C56 RVA=0x1193950");
    }

    [Token(Token = "0x6012C57")]
    [Address(RVA = "0x1193A30", Offset = "0x1192430", VA = "0x181193A30", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C57 token=0x6012C57 RVA=0x1193A30");
    }

    [Token(Token = "0x6012C58")]
    [Address(RVA = "0x1193C40", Offset = "0x1192640", VA = "0x181193C40", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C58 token=0x6012C58 RVA=0x1193C40");
    }

    [Token(Token = "0x6012C59")]
    [Address(RVA = "0x1193D10", Offset = "0x1192710", VA = "0x181193D10", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C59 token=0x6012C59 RVA=0x1193D10");
    }

    [Token(Token = "0x6012C5A")]
    [Address(RVA = "0x1193E40", Offset = "0x1192840", VA = "0x181193E40", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5A token=0x6012C5A RVA=0x1193E40");
    }
}
