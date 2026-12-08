// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003422")]
public sealed class CurrentTraderCondition : DialogCondition
{
    [Token(Token = "0x4010AD9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID TraderId__BackingField;

    [Token(Token = "0x170033BC")]
    [JsonProperty("traderId")]
    public MongoID TraderId
    {
        [Token(Token = "0x6013C5E")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5E token=0x6013C5E RVA=0x7FA000"); }
        [Token(Token = "0x6013C5F")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5F token=0x6013C5F RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033BD")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C60")]
        [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C60 token=0x6013C60 RVA=0xD47590"); }
    }

    [Token(Token = "0x6013C5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CurrentTraderCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5C token=0x6013C5C RVA=0x6C2000");
    }

    [Token(Token = "0x6013C5D")]
    [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
    public CurrentTraderCondition(MongoID traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C5D token=0x6013C5D RVA=0x7FA020");
    }

    [Token(Token = "0x6013C61")]
    [Address(RVA = "0x129AFF0", Offset = "0x12999F0", VA = "0x18129AFF0", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C61 token=0x6013C61 RVA=0x129AFF0");
    }
}
