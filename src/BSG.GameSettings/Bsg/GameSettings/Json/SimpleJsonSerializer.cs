// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x2000021")]
public sealed class SimpleJsonSerializer : BaseJsonSettingsProvider.IJsonSerializer
{
    [Token(Token = "0x400003F")]
    [FieldOffset(Offset = "0x10")]
    private readonly JsonSerializer _jsonSerializer;

    [Token(Token = "0x60000A3")]
    [Address(RVA = "0x26349D0", Offset = "0x26333D0", VA = "0x1826349D0")]
    public SimpleJsonSerializer([CanBeNull] JsonSerializerSettings serializerSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A3 token=0x60000A3 RVA=0x26349D0");
    }

    [Token(Token = "0x60000A4")]
    public T Populate<T>(JObject json, T item, out bool needReSave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A4 token=0x60000A4 RVA=unavailable");
    }

    [Token(Token = "0x60000A5")]
    public JObject PrepareToSave<T>(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A5 token=0x60000A5 RVA=unavailable");
    }
}
