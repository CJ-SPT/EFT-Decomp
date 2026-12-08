// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D7")]
public sealed class BackendCurrentTraderConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109E4")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MongoID TraderId__BackingField;

    [Token(Token = "0x1700332C")]
    [JsonProperty("traderId")]
    public MongoID TraderId
    {
        [Token(Token = "0x6013A97")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A97 token=0x6013A97 RVA=0x90B890"); }
        [Token(Token = "0x6013A98")]
        [Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A98 token=0x6013A98 RVA=0x11942C0"); }
    }

    [Token(Token = "0x1700332D")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013A99")]
        [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A99 token=0x6013A99 RVA=0xB5BCB0"); }
    }

    [Token(Token = "0x6013A9A")]
    [Address(RVA = "0x1284020", Offset = "0x1282A20", VA = "0x181284020", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A9A token=0x6013A9A RVA=0x1284020");
    }

    [Token(Token = "0x6013A9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendCurrentTraderConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A9B token=0x6013A9B RVA=0x6C2000");
    }
}
