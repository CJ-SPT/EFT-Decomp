// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200340D")]
public sealed class DialogActionJsonConverter : JsonConverter<DialogAction>
{
    [Token(Token = "0x1700338D")]
    public override bool CanWrite
    {
        [Token(Token = "0x6013BEE")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06013BEE nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013BEF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void WriteJson(JsonWriter writer, DialogAction data, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BEF token=0x6013BEF RVA=0x6C2000");
    }

    [Token(Token = "0x6013BF0")]
    [Address(RVA = "0x1298B60", Offset = "0x1297560", VA = "0x181298B60", Slot = "10")]
    public override DialogAction ReadJson(
        JsonReader reader,
        Type objectType,
        DialogAction existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF0 token=0x6013BF0 RVA=0x1298B60");
    }

    [Token(Token = "0x6013BF1")]
    [Address(RVA = "0x1299100", Offset = "0x1297B00", VA = "0x181299100")]
    public DialogActionJsonConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF1 token=0x6013BF1 RVA=0x1299100");
    }
}
