// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001F18")]
public sealed class SubtitlesStorage
{
    [Token(Token = "0x400B633")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly SubtitlesStorage Instance__BackingField;

    [Token(Token = "0x400B634")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<MongoID, SubtitleParams[]> _subtitlesData;

    [Token(Token = "0x17001D40")]
    public static SubtitlesStorage Instance
    {
        [Token(Token = "0x600C87D")]
        [Address(RVA = "0xA87ED0", Offset = "0xA868D0", VA = "0x180A87ED0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C87D token=0x600C87D RVA=0xA87ED0"); }
    }

    [Token(Token = "0x600C87E")]
    [Address(RVA = "0xA87F30", Offset = "0xA86930", VA = "0x180A87F30")]
    public void AddSubtitleData(Dictionary<MongoID, SubtitleParams[]> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C87E token=0x600C87E RVA=0xA87F30");
    }

    [Token(Token = "0x600C87F")]
    [Address(RVA = "0xA87F80", Offset = "0xA86980", VA = "0x180A87F80")]
    public void AddSubtitleData(MongoID subtitleKey, SubtitleParams[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C87F token=0x600C87F RVA=0xA87F80");
    }

    [Token(Token = "0x600C880")]
    [Address(RVA = "0xA88020", Offset = "0xA86A20", VA = "0x180A88020")]
    public SubtitleParams[] GetSubtitleData(MongoID subtitleKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C880 token=0x600C880 RVA=0xA88020");
    }

    [Token(Token = "0x600C881")]
    [Address(RVA = "0xA88090", Offset = "0xA86A90", VA = "0x180A88090")]
    public bool TryGetSubtitleData(MongoID subtitleKey, out SubtitleParams[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C881 token=0x600C881 RVA=0xA88090");
    }

    [Token(Token = "0x600C882")]
    [Address(RVA = "0xA88110", Offset = "0xA86B10", VA = "0x180A88110")]
    public SubtitlesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C882 token=0x600C882 RVA=0xA88110");
    }

    [Token(Token = "0x600C883")]
    [Address(RVA = "0xA881D0", Offset = "0xA86BD0", VA = "0x180A881D0")]
    static SubtitlesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C883 token=0x600C883 RVA=0xA881D0");
    }
}
