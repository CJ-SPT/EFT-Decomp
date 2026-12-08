// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003424")]
[JsonObject(MemberSerialization.OptIn)]
[JsonConverter(typeof(DialogConditionConverter))]
public abstract class DialogCondition : ICondition<IDialogContext>
{
    [Token(Token = "0x170033BE")]
    [JsonProperty("type")]
    public abstract EDialogConditionType Type
    {
        [Token(Token = "0x6013C62")]
        get;
    }

    [Token(Token = "0x6013C63")]
    public abstract bool Test(IDialogContext context);

    [Token(Token = "0x6013C64")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected DialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C64 token=0x6013C64 RVA=0x6C2000");
    }
}
