// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Passcodes;

[Serializable]
[Token(Token = "0x2003272")]
public sealed class PasscodeList
{
    [Token(Token = "0x401053A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("listId")]
    public string ListId;

    [Token(Token = "0x401053B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("passcodes")]
    public string Passcodes;

    [Token(Token = "0x401053C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("passcodeFormats")]
    public string PasscodeFormats;

    [Token(Token = "0x6013239")]
    [Address(RVA = "0x121A1C0", Offset = "0x1218BC0", VA = "0x18121A1C0")]
    public bool TryGetParsedPasscodes(out string[] passcodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013239 token=0x6013239 RVA=0x121A1C0");
    }

    [Token(Token = "0x601323A")]
    [Address(RVA = "0x121A350", Offset = "0x1218D50", VA = "0x18121A350")]
    public bool TryGetParsedPasscodesFormats(out string[] passcodeFormats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601323A token=0x601323A RVA=0x121A350");
    }

    [Token(Token = "0x601323B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PasscodeList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601323B token=0x601323B RVA=0x6C2000");
    }
}
