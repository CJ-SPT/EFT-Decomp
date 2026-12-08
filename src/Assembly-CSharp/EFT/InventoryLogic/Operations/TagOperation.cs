// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003198")]
public sealed class TagOperation : AbstractAsyncOperation<SetTagResult>
{
    [Serializable]
    [Token(Token = "0x2003199")]
    public sealed class TagCommand : CommandWithOwner
    {
        [Token(Token = "0x4010172")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010173")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010174")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("TagName")]
        public string TagName;

        [Token(Token = "0x4010175")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("TagColor")]
        public int TagColor;

        [Token(Token = "0x6012D72")]
        [Address(RVA = "0x11A7F50", Offset = "0x11A6950", VA = "0x1811A7F50")]
        public TagCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D72 token=0x6012D72 RVA=0x11A7F50");
        }
    }

    [Token(Token = "0x401016F")]
    [FieldOffset(Offset = "0x68")]
    private readonly TagComponent _tag;

    [Token(Token = "0x4010170")]
    [FieldOffset(Offset = "0x70")]
    private readonly string _name;

    [Token(Token = "0x4010171")]
    [FieldOffset(Offset = "0x78")]
    private readonly int _color;

    [Token(Token = "0x6012D6E")]
    [Address(RVA = "0x11A7A40", Offset = "0x11A6440", VA = "0x1811A7A40")]
    public TagOperation(ushort id, ItemController controller, SetTagResult tagResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6E token=0x6012D6E RVA=0x11A7A40");
    }

    [Token(Token = "0x6012D6F")]
    [Address(RVA = "0x11A7B80", Offset = "0x11A6580", VA = "0x1811A7B80", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6F token=0x6012D6F RVA=0x11A7B80");
    }

    [Token(Token = "0x6012D70")]
    [Address(RVA = "0x11A7C70", Offset = "0x11A6670", VA = "0x1811A7C70", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D70 token=0x6012D70 RVA=0x11A7C70");
    }

    [Token(Token = "0x6012D71")]
    [Address(RVA = "0x11A7DB0", Offset = "0x11A67B0", VA = "0x1811A7DB0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D71 token=0x6012D71 RVA=0x11A7DB0");
    }
}
