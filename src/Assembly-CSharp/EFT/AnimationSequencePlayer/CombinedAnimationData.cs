// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042DD")]
public sealed class CombinedAnimationData
{
    [Token(Token = "0x401591E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("animations")]
    public List<AnimationParams> animKeysWithParams;

    [Token(Token = "0x401591F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("secondaryAnimations")]
    public List<AnimationParams> secondaryAnimKeysWithParams;

    [Token(Token = "0x4015920")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("lipSyncs")]
    public List<LipSyncParams> lipSyncKeysWithParams;

    [Token(Token = "0x4015921")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("subtitles")]
    public List<SubtitleParams> subtitleKeysWithParams;

    [Token(Token = "0x4015922")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("media")]
    public MediaData mediaData;

    [Token(Token = "0x17003F4B")]
    public static CombinedAnimationData Default
    {
        [Token(Token = "0x601959C")]
        [Address(RVA = "0x1A49DB0", Offset = "0x1A487B0", VA = "0x181A49DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601959C token=0x601959C RVA=0x1A49DB0"); }
    }

    [Token(Token = "0x601959B")]
    [Address(RVA = "0x1284C80", Offset = "0x1283680", VA = "0x181284C80")]
    [JsonConstructor]
    public CombinedAnimationData(
        [JsonProperty("animations")] List<AnimationParams> animKeysWithParams,
        [JsonProperty("secondaryAnimations")] List<AnimationParams> secondaryAnimKeysWithParams,
        [JsonProperty("lipSyncs")] List<LipSyncParams> lipSyncKeysWithParams,
        [JsonProperty("subtitles")] List<SubtitleParams> subtitleKeysWithParams,
        [JsonProperty("media")] MediaData mediaData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601959B token=0x601959B RVA=0x1284C80");
    }
}
