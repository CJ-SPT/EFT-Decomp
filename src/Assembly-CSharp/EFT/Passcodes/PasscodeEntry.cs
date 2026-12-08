// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Passcodes;

[Serializable]
[Token(Token = "0x2003274")]
public sealed class PasscodeEntry
{
    [Token(Token = "0x401053E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("passcodeId")]
    public string PasscodeId;

    [Token(Token = "0x401053F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("passcodeListId")]
    public string PasscodeListId;

    [Token(Token = "0x601323E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PasscodeEntry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601323E token=0x601323E RVA=0x6C2000");
    }
}
