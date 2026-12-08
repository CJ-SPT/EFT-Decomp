// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033CD")]
public sealed class BackendDialogNodeConditionJsonConverter : JsonConverter<BackendDialogNodeConditionData>
{
    [Token(Token = "0x17003311")]
    public override bool CanWrite
    {
        [Token(Token = "0x6013A50")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06013A50 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013A51")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void WriteJson(JsonWriter writer, BackendDialogNodeConditionData data, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A51 token=0x6013A51 RVA=0x6C2000");
    }

    [Token(Token = "0x6013A52")]
    [Address(RVA = "0x1283750", Offset = "0x1282150", VA = "0x181283750", Slot = "10")]
    public override BackendDialogNodeConditionData ReadJson(
        JsonReader reader,
        Type objectType,
        BackendDialogNodeConditionData existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A52 token=0x6013A52 RVA=0x1283750");
    }

    [Token(Token = "0x6013A53")]
    [Address(RVA = "0x1283A70", Offset = "0x1282470", VA = "0x181283A70")]
    public BackendDialogNodeConditionJsonConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A53 token=0x6013A53 RVA=0x1283A70");
    }
}
