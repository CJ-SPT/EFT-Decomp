// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C78")]
[BinaryReaderCompatible("ReadTaskConditionCounterDescriptor", "WriteTaskConditionCounterDescriptor")]
public sealed class TaskConditionCounterDescriptor
{
    [Token(Token = "0x400A678")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID Id;

    [Token(Token = "0x400A679")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("value")]
    public int Value;

    [Token(Token = "0x400A67A")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("sourceId")]
    public string SourceId;

    [Token(Token = "0x400A67B")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("type")]
    public string Type;

    [Token(Token = "0x600BC69")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TaskConditionCounterDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC69 token=0x600BC69 RVA=0x6C2000");
    }

    [Token(Token = "0x600BC6A")]
    [Address(RVA = "0x8FC650", Offset = "0x8FB050", VA = "0x1808FC650")]
    public TaskConditionCounterDescriptor(TaskConditionCounter counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC6A token=0x600BC6A RVA=0x8FC650");
    }
}
