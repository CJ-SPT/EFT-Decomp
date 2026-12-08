// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033E0")]
public sealed class BackendCombinedAnimationData
{
    [Serializable]
    [Token(Token = "0x20033E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010A0D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010A0E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BackendSubtitleParams, SubtitleParams> _003C_003E9__8_0;

        [Token(Token = "0x6013ABC")]
        [Address(RVA = "0x1285390", Offset = "0x1283D90", VA = "0x181285390")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ABC token=0x6013ABC RVA=0x1285390");
        }

        [Token(Token = "0x6013ABD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ABD token=0x6013ABD RVA=0x6C2000");
        }

        [Token(Token = "0x6013ABE")]
        [Address(RVA = "0x1285430", Offset = "0x1283E30", VA = "0x181285430")]
        internal SubtitleParams _003CToCombinedAnimationData_003Eb__8_0(BackendSubtitleParams subtitle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ABE token=0x6013ABE RVA=0x1285430");
        }
    }

    [Token(Token = "0x4010A08")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("animations")]
    public List<AnimationParams> animKeysWithParams;

    [Token(Token = "0x4010A09")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("secondaryAnimations")]
    public List<AnimationParams> secondaryAnimKeysWithParams;

    [Token(Token = "0x4010A0A")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("lipSyncs")]
    public List<LipSyncParams> lipSyncKeysWithParams;

    [Token(Token = "0x4010A0B")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("subtitles")]
    public List<BackendSubtitleParams> subtitleKeysWithParams;

    [Token(Token = "0x4010A0C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("media")]
    public MediaData mediaData;

    [Token(Token = "0x17003338")]
    public static BackendCombinedAnimationData Default
    {
        [Token(Token = "0x6013ABA")]
        [Address(RVA = "0x1284E30", Offset = "0x1283830", VA = "0x181284E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ABA token=0x6013ABA RVA=0x1284E30"); }
    }

    [Token(Token = "0x6013AB9")]
    [Address(RVA = "0x1284C80", Offset = "0x1283680", VA = "0x181284C80")]
    [JsonConstructor]
    public BackendCombinedAnimationData(
        [JsonProperty("animations")] List<AnimationParams> animKeysWithParams,
        [JsonProperty("secondaryAnimations")] List<AnimationParams> secondaryAnimKeysWithParams,
        [JsonProperty("lipSyncs")] List<LipSyncParams> lipSyncKeysWithParams,
        [JsonProperty("subtitles")] List<BackendSubtitleParams> subtitleKeysWithParams,
        [JsonProperty("media")] MediaData mediaData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB9 token=0x6013AB9 RVA=0x1284C80");
    }

    [Token(Token = "0x6013ABB")]
    [Address(RVA = "0x1285140", Offset = "0x1283B40", VA = "0x181285140")]
    public CombinedAnimationData ToCombinedAnimationData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013ABB token=0x6013ABB RVA=0x1285140");
    }
}
