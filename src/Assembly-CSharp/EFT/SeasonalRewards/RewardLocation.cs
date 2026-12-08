// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002806")]
public readonly struct RewardLocation
{
    [Token(Token = "0x400E012")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("x")]
    public readonly int X;

    [Token(Token = "0x400E013")]
    [FieldOffset(Offset = "0x4")]
    [JsonProperty("y")]
    public readonly int Y;

    [Token(Token = "0x400E014")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("w")]
    public readonly int Width;

    [Token(Token = "0x400E015")]
    [FieldOffset(Offset = "0xC")]
    [JsonProperty("h")]
    public readonly int Height;

    [Token(Token = "0x600FA0B")]
    [Address(RVA = "0x9093A0", Offset = "0x907DA0", VA = "0x1809093A0")]
    [JsonConstructor]
    public RewardLocation(
        [JsonProperty("x")] int x,
        [JsonProperty("y")] int y,
        [JsonProperty("w")] int width,
        [JsonProperty("h")] int height
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA0B token=0x600FA0B RVA=0x9093A0");
    }
}
