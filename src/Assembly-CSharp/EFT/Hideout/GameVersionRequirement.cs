// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002671")]
public sealed class GameVersionRequirement : Requirement
{
    [Token(Token = "0x400D75E")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("GameVersions")]
    public string[] GameVersions;

    [Token(Token = "0x170022FB")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0E5")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E5 token=0x600F0E5 RVA=0xDBF4E0"); }
    }

    [Token(Token = "0x600F0E6")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public GameVersionRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E6 token=0x600F0E6 RVA=0xDBE1E0");
    }
}
