// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001F19")]
public class TapeSubtitlesStorage
{
    [Token(Token = "0x400B635")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly TapeSubtitlesStorage Instance__BackingField;

    [Token(Token = "0x400B636")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<MongoID, SubtitleParams[]> _subtitlesData;

    [Token(Token = "0x17001D41")]
    public static TapeSubtitlesStorage Instance
    {
        [Token(Token = "0x600C884")]
        [Address(RVA = "0xA88330", Offset = "0xA86D30", VA = "0x180A88330")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C884 token=0x600C884 RVA=0xA88330"); }
    }

    [Token(Token = "0x600C885")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void SetData(Dictionary<MongoID, SubtitleParams[]> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C885 token=0x600C885 RVA=0x700780");
    }

    [Token(Token = "0x600C886")]
    [Address(RVA = "0xA88390", Offset = "0xA86D90", VA = "0x180A88390")]
    public void AddSubtitleData(MongoID subtitleKey, SubtitleParams[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C886 token=0x600C886 RVA=0xA88390");
    }

    [Token(Token = "0x600C887")]
    [Address(RVA = "0xA88430", Offset = "0xA86E30", VA = "0x180A88430")]
    public SubtitleParams[] GetTemplate(MongoID subtitleKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C887 token=0x600C887 RVA=0xA88430");
    }

    [Token(Token = "0x600C888")]
    [Address(RVA = "0xA884A0", Offset = "0xA86EA0", VA = "0x180A884A0")]
    public bool TryGetTemplate(MongoID subtitleKey, out SubtitleParams[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C888 token=0x600C888 RVA=0xA884A0");
    }

    [Token(Token = "0x600C889")]
    [Address(RVA = "0xA88520", Offset = "0xA86F20", VA = "0x180A88520")]
    public TapeSubtitlesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C889 token=0x600C889 RVA=0xA88520");
    }

    [Token(Token = "0x600C88A")]
    [Address(RVA = "0xA885E0", Offset = "0xA86FE0", VA = "0x180A885E0")]
    static TapeSubtitlesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88A token=0x600C88A RVA=0xA885E0");
    }
}
