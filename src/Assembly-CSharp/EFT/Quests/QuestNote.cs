// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004250")]
public sealed class QuestNote
{
    [Token(Token = "0x40156C5")]
    [FieldOffset(Offset = "0x10")]
    private readonly QuestNoteTemplate _template;

    [Token(Token = "0x40156C6")]
    [FieldOffset(Offset = "0x18")]
    private readonly Profile _profile;

    [Token(Token = "0x40156C7")]
    [FieldOffset(Offset = "0x20")]
    private bool? _hasChapter;

    [Token(Token = "0x17003EDE")]
    public MongoID Id
    {
        [Token(Token = "0x6019316")]
        [Address(RVA = "0x19FEED0", Offset = "0x19FD8D0", VA = "0x1819FEED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019316 token=0x6019316 RVA=0x19FEED0"); }
    }

    [Token(Token = "0x17003EDF")]
    public string Locale
    {
        [Token(Token = "0x6019317")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019317 token=0x6019317 RVA=0xD5D320"); }
    }

    [Token(Token = "0x17003EE0")]
    public IEnumerable<QuestNoteLink> Links
    {
        [Token(Token = "0x6019318")]
        [Address(RVA = "0x19FEF00", Offset = "0x19FD900", VA = "0x1819FEF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019318 token=0x6019318 RVA=0x19FEF00"); }
    }

    [Token(Token = "0x17003EE1")]
    public IEnumerable<QuestNoteLinkItemBase> LinkedItems
    {
        [Token(Token = "0x6019319")]
        [Address(RVA = "0x19FEF20", Offset = "0x19FD920", VA = "0x1819FEF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019319 token=0x6019319 RVA=0x19FEF20"); }
    }

    [Token(Token = "0x601931A")]
    [Address(RVA = "0x19FEF70", Offset = "0x19FD970", VA = "0x1819FEF70")]
    public bool CheckChapter(bool enableWarnings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601931A token=0x601931A RVA=0x19FEF70");
    }

    [Token(Token = "0x601931B")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public QuestNote(QuestNoteTemplate template, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601931B token=0x601931B RVA=0x6FF8D0");
    }

    [Token(Token = "0x601931C")]
    [Address(RVA = "0x19FF080", Offset = "0x19FDA80", VA = "0x1819FF080")]
    public bool FromChapter(QuestChapter chapter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601931C token=0x601931C RVA=0x19FF080");
    }

    [Token(Token = "0x601931D")]
    [Address(RVA = "0x19FF120", Offset = "0x19FDB20", VA = "0x1819FF120")]
    [CompilerGenerated]
    private bool _003CCheckChapter_003Eb__11_0(QuestStatusData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601931D token=0x601931D RVA=0x19FF120");
    }
}
