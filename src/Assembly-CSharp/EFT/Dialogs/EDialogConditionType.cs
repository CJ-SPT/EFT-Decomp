// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003423")]
[JsonConverter(typeof(EnumConverter<EDialogConditionType>))]
public enum EDialogConditionType
{
    [Token(Token = "0x4010ADB")]
    [JsonEnumName("VariableValue")]
    VariableValue,

    [Token(Token = "0x4010ADC")]
    [JsonEnumName("QuestStatus")]
    QuestStatus,

    [Token(Token = "0x4010ADD")]
    [JsonEnumName("TraderReputation")]
    TraderReputation,

    [Token(Token = "0x4010ADE")]
    [JsonEnumName("QuestConditionStatus")]
    QuestConditionStatus,

    [Token(Token = "0x4010ADF")]
    [JsonEnumName("HasNewQuests")]
    HasNewQuests,

    [Token(Token = "0x4010AE0")]
    [JsonEnumName("MainLogicalGroup")]
    MainLogicalGroup,

    [Token(Token = "0x4010AE1")]
    [JsonEnumName("LogicalSubGroup")]
    LogicalSubGroup,

    [Token(Token = "0x4010AE2")]
    [JsonEnumName("HasItemForHandover")]
    HasItemForHandover,

    [Token(Token = "0x4010AE3")]
    [JsonEnumName("ServiceAvailable")]
    ServiceAvailable,

    [Token(Token = "0x4010AE4")]
    [JsonEnumName("CurrentTrader")]
    CurrentTrader,

    [Token(Token = "0x4010AE5")]
    [JsonEnumName("HasFreeSpecialSlot")]
    HasFreeSpecialSlot,

    [Token(Token = "0x4010AE6")]
    [JsonEnumName("CompletableItem")]
    CompletableItem,
}
