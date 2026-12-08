// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Prestige;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001755")]
public sealed class PrestigeSettings
{
    [Token(Token = "0x4008B6B")]
    [FieldOffset(Offset = "0x10")]
    public readonly IReadOnlyList<PrestigeTemplate> Templates;

    [Token(Token = "0x600981B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    [JsonConstructor]
    public PrestigeSettings([JsonProperty("elements")] List<PrestigeTemplate> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600981B token=0x600981B RVA=0x700780");
    }
}
