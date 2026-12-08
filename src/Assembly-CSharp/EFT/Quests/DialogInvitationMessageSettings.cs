// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Dialogs;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x2004268")]
public class DialogInvitationMessageSettings
{
    [Token(Token = "0x4015757")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("isEnabled")]
    public bool IsEnabled;

    [Token(Token = "0x4015758")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("fromTraderId")]
    public string FromTraderId;

    [Token(Token = "0x4015759")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("entryPoint")]
    public EDialogEntryPoint EntryPoint;

    [Token(Token = "0x401575A")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("whileAvailableMessageText")]
    public string TraderMessageLocaleKey;

    [Token(Token = "0x401575B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("dialogId")]
    public MongoID? DialogId;

    [Token(Token = "0x6019391")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DialogInvitationMessageSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019391 token=0x6019391 RVA=0x6C2000");
    }
}
