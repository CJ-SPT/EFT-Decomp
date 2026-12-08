// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033EC")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class ProgressDialogData
{
    [Token(Token = "0x4010A33")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("traderId")]
    public MongoID TraderId;

    [Token(Token = "0x4010A34")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("dialogueId")]
    public MongoID DialogId;

    [Token(Token = "0x4010A35")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("nodeId")]
    public MongoID LineId;

    [Token(Token = "0x4010A36")]
    [FieldOffset(Offset = "0x58")]
    public readonly IReadOnlyCollection<ItemsCount> ItemsToHandover;

    [Token(Token = "0x6013B17")]
    [Address(RVA = "0x128B2F0", Offset = "0x1289CF0", VA = "0x18128B2F0")]
    public ProgressDialogData(MongoID traderId, MongoID dialogId, MongoID lineId, IReadOnlyCollection<ItemsCount> itemsToHandover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B17 token=0x6013B17 RVA=0x128B2F0");
    }
}
