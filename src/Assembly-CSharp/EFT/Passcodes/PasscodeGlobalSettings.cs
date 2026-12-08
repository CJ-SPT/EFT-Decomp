// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Passcodes;

[Serializable]
[Token(Token = "0x2003271")]
public sealed class PasscodeGlobalSettings
{
    [Token(Token = "0x4010539")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("lists")]
    public PasscodeList[] Lists;

    [Token(Token = "0x6013237")]
    [Address(RVA = "0x1219E20", Offset = "0x1218820", VA = "0x181219E20")]
    public bool TryFindList(string listId, out PasscodeList passcodeList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013237 token=0x6013237 RVA=0x1219E20");
    }

    [Token(Token = "0x6013238")]
    [Address(RVA = "0x1219F40", Offset = "0x1218940", VA = "0x181219F40")]
    public PasscodeGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013238 token=0x6013238 RVA=0x1219F40");
    }
}
