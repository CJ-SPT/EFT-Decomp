// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003425")]
public sealed class DialogConditionConverter : JsonConverter<DialogCondition>
{
    [Token(Token = "0x170033BF")]
    public override bool CanWrite
    {
        [Token(Token = "0x6013C65")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06013C65 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C66")]
    [Address(RVA = "0x129B110", Offset = "0x1299B10", VA = "0x18129B110", Slot = "10")]
    public override DialogCondition ReadJson(
        JsonReader reader,
        Type objectType,
        DialogCondition existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C66 token=0x6013C66 RVA=0x129B110");
    }

    [Token(Token = "0x6013C67")]
    [Address(RVA = "0x129B580", Offset = "0x1299F80", VA = "0x18129B580", Slot = "9")]
    public override void WriteJson(JsonWriter writer, DialogCondition value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C67 token=0x6013C67 RVA=0x129B580");
    }

    [Token(Token = "0x6013C68")]
    [Address(RVA = "0x129B5C0", Offset = "0x1299FC0", VA = "0x18129B5C0")]
    public DialogConditionConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C68 token=0x6013C68 RVA=0x129B5C0");
    }
}
