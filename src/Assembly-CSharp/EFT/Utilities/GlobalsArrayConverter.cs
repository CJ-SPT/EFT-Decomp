// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Utilities;

[Token(Token = "0x20027AC")]
public sealed class GlobalsArrayConverter : JsonConverter<IGlobalsArray>
{
    [Token(Token = "0x17002437")]
    public override bool CanWrite
    {
        [Token(Token = "0x600F80D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600F80D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600F80C")]
    [Address(RVA = "0xE44DD0", Offset = "0xE437D0", VA = "0x180E44DD0", Slot = "10")]
    public override IGlobalsArray ReadJson(
        JsonReader reader,
        Type objectType,
        IGlobalsArray existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F80C token=0x600F80C RVA=0xE44DD0");
    }

    [Token(Token = "0x600F80E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void WriteJson(JsonWriter writer, IGlobalsArray value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F80E token=0x600F80E RVA=0x6C2000");
    }

    [Token(Token = "0x600F80F")]
    [Address(RVA = "0xE44F20", Offset = "0xE43920", VA = "0x180E44F20")]
    public GlobalsArrayConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F80F token=0x600F80F RVA=0xE44F20");
    }
}
