// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Notes;

[Token(Token = "0x2002D41")]
[GenerateBinarySerialization]
public sealed class Note
{
    [NonSerialized]
    [Token(Token = "0x400F440")]
    public const int TEXT_CHARACTER_LIMIT = 1024;

    [NonSerialized]
    [Token(Token = "0x400F441")]
    public const int NOTES_LIMIT = 50;

    [Token(Token = "0x400F442")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Time")]
    public float Time;

    [Token(Token = "0x400F443")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Text")]
    public string Text;

    [Token(Token = "0x6011807")]
    [Address(RVA = "0x105ABC0", Offset = "0x10595C0", VA = "0x18105ABC0")]
    public void CopyFields(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011807 token=0x6011807 RVA=0x105ABC0");
    }

    [Token(Token = "0x6011808")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Note()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011808 token=0x6011808 RVA=0x6C2000");
    }
}
