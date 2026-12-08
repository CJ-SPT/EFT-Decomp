// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200177A")]
public sealed class SteamStatusSettings
{
    [Token(Token = "0x4008C5E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Enabled")]
    public bool Enabled;

    [Token(Token = "0x4008C5F")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("IdleStatusChangeDelaySeconds")]
    public float IdleStatusChangeDelaySeconds;

    [Token(Token = "0x6009885")]
    [Address(RVA = "0x2525C20", Offset = "0x2524620", VA = "0x182525C20")]
    public SteamStatusSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009885 token=0x6009885 RVA=0x2525C20");
    }
}
