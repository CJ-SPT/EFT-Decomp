// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033DA")]
[JsonConverter(typeof(BackendDialogNodeConditionJsonConverter))]
public abstract class BackendDialogNodeConditionData
{
    [Token(Token = "0x20033DB")]
    [JsonConverter(typeof(EnumConverter<EConditionType>))]
    public enum EConditionType
    {
        [Token(Token = "0x40109EB")]
        [JsonEnumName("VariableValue")]
        VariableValue,

        [Token(Token = "0x40109EC")]
        [JsonEnumName("QuestStatus")]
        QuestStatus,

        [Token(Token = "0x40109ED")]
        [JsonEnumName("QuestConditionStatus")]
        QuestConditionStatus,

        [Token(Token = "0x40109EE")]
        [JsonEnumName("TraderReputation")]
        TraderReputation,

        [Token(Token = "0x40109EF")]
        [JsonEnumName("HasNewQuests")]
        HasNewQuests,

        [Token(Token = "0x40109F0")]
        [JsonEnumName("ServiceAvailable")]
        ServiceAvailable,

        [Token(Token = "0x40109F1")]
        [JsonEnumName("CurrentTrader")]
        CurrentTrader,

        [Token(Token = "0x40109F2")]
        [JsonEnumName("CompletableItem")]
        CompletableItem,
    }

    [Token(Token = "0x40109E9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x17003334")]
    [JsonProperty("id")]
    public MongoID Id
    {
        [Token(Token = "0x6013AAA")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AAA token=0x6013AAA RVA=0x7FA000"); }
        [Token(Token = "0x6013AAB")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AAB token=0x6013AAB RVA=0x7FA020"); }
    }

    [Token(Token = "0x17003335")]
    public abstract EConditionType Type
    {
        [Token(Token = "0x6013AAC")]
        get;
    }

    [Token(Token = "0x6013AAD")]
    public abstract DialogCondition ToDialogCondition();

    [Token(Token = "0x6013AAE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BackendDialogNodeConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AAE token=0x6013AAE RVA=0x6C2000");
    }
}
