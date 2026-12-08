// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002969")]
[JsonConverter(typeof(EnumConverter<EPerkItemFilterField>))]
public enum EPerkItemFilterField : byte
{
    [Token(Token = "0x400E462")]
    [JsonEnumName("_tpl")]
    TemplateId,

    [Token(Token = "0x400E463")]
    [JsonEnumName("ParentId")]
    ParentId,
}
