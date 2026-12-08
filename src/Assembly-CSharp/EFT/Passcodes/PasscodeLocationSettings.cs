// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Passcodes;

[Serializable]
[Token(Token = "0x2003273")]
public sealed class PasscodeLocationSettings
{
    [Token(Token = "0x401053D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("passcodeEntries")]
    public PasscodeEntry[] Entries;

    [Token(Token = "0x601323C")]
    [Address(RVA = "0x1219E20", Offset = "0x1218820", VA = "0x181219E20")]
    public bool TryFindEntry(string passcodeId, out PasscodeEntry passcodeEntry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601323C token=0x601323C RVA=0x1219E20");
    }

    [Token(Token = "0x601323D")]
    [Address(RVA = "0x121A4E0", Offset = "0x1218EE0", VA = "0x18121A4E0")]
    public PasscodeLocationSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601323D token=0x601323D RVA=0x121A4E0");
    }
}
