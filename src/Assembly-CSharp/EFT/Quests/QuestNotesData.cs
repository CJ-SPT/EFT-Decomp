// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004255")]
public sealed class QuestNotesData : IEnumerable<QuestNote>, IEnumerable
{
    [Serializable]
    [Token(Token = "0x2004256")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40156D5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40156D6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<QuestNote, bool>, MongoID> _003C_003E9__19_0;

        [Token(Token = "0x40156D7")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<QuestNote, bool>, bool> _003C_003E9__19_1;

        [Token(Token = "0x6019337")]
        [Address(RVA = "0x1A00AF0", Offset = "0x19FF4F0", VA = "0x181A00AF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019337 token=0x6019337 RVA=0x1A00AF0");
        }

        [Token(Token = "0x6019338")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019338 token=0x6019338 RVA=0x6C2000");
        }

        [Token(Token = "0x6019339")]
        [Address(RVA = "0x1A00B90", Offset = "0x19FF590", VA = "0x181A00B90")]
        internal MongoID _003CToDescriptor_003Eb__19_0(KeyValuePair<QuestNote, bool> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019339 token=0x6019339 RVA=0x1A00B90");
        }

        [Token(Token = "0x601933A")]
        [Address(RVA = "0x1A00C00", Offset = "0x19FF600", VA = "0x181A00C00")]
        internal bool _003CToDescriptor_003Eb__19_1(KeyValuePair<QuestNote, bool> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933A token=0x601933A RVA=0x1A00C00");
        }
    }

    [Token(Token = "0x2004257")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40156D8")]
        [FieldOffset(Offset = "0x10")]
        public MongoID noteId;

        [Token(Token = "0x601933B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933B token=0x601933B RVA=0x6C2000");
        }

        [Token(Token = "0x601933C")]
        [Address(RVA = "0x1A00C40", Offset = "0x19FF640", VA = "0x181A00C40")]
        internal bool _003CHasNote_003Eb__0(QuestNote note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933C token=0x601933C RVA=0x1A00C40");
        }
    }

    [Token(Token = "0x2004258")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x40156D9")]
        [FieldOffset(Offset = "0x10")]
        public MongoID noteId;

        [Token(Token = "0x601933D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933D token=0x601933D RVA=0x6C2000");
        }

        [Token(Token = "0x601933E")]
        [Address(RVA = "0x1A00D40", Offset = "0x19FF740", VA = "0x181A00D40")]
        internal bool _003CGetNoteTemplate_003Eb__0(QuestNoteTemplate noteTemplate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933E token=0x601933E RVA=0x1A00D40");
        }
    }

    [Token(Token = "0x2004259")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x40156DA")]
        [FieldOffset(Offset = "0x10")]
        public QuestNoteTemplate noteTemplate;

        [Token(Token = "0x601933F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601933F token=0x601933F RVA=0x6C2000");
        }

        [Token(Token = "0x6019340")]
        [Address(RVA = "0x1A00E30", Offset = "0x19FF830", VA = "0x181A00E30")]
        internal bool _003CTryGetNote_003Eb__0(QuestNote note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019340 token=0x6019340 RVA=0x1A00E30");
        }
    }

    [Token(Token = "0x40156D1")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<QuestNote> m_OnNoteAdded;

    [Token(Token = "0x40156D2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<QuestNote> m_OnNoteRead;

    [Token(Token = "0x40156D3")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<QuestNote, bool> _notesList;

    [Token(Token = "0x40156D4")]
    [FieldOffset(Offset = "0x28")]
    private readonly Profile _profile;

    [Token(Token = "0x17003EE5")]
    public IEnumerable<QuestNote> NotesList
    {
        [Token(Token = "0x601932A")]
        [Address(RVA = "0x19FF960", Offset = "0x19FE360", VA = "0x1819FF960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932A token=0x601932A RVA=0x19FF960"); }
    }

    [Token(Token = "0x14000522")]
    public event Action<QuestNote> OnNoteAdded
    {
        [Token(Token = "0x6019326")]
        [Address(RVA = "0x19FF520", Offset = "0x19FDF20", VA = "0x1819FF520")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019326 token=0x6019326 RVA=0x19FF520"); }
        [Token(Token = "0x6019327")]
        [Address(RVA = "0x19FF630", Offset = "0x19FE030", VA = "0x1819FF630")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019327 token=0x6019327 RVA=0x19FF630"); }
    }

    [Token(Token = "0x14000523")]
    public event Action<QuestNote> OnNoteRead
    {
        [Token(Token = "0x6019328")]
        [Address(RVA = "0x19FF740", Offset = "0x19FE140", VA = "0x1819FF740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019328 token=0x6019328 RVA=0x19FF740"); }
        [Token(Token = "0x6019329")]
        [Address(RVA = "0x19FF850", Offset = "0x19FE250", VA = "0x1819FF850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019329 token=0x6019329 RVA=0x19FF850"); }
    }

    [Token(Token = "0x601932B")]
    [Address(RVA = "0x19FF9B0", Offset = "0x19FE3B0", VA = "0x1819FF9B0")]
    public QuestNotesData(IReadOnlyDictionary<MongoID, bool> data, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932B token=0x601932B RVA=0x19FF9B0");
    }

    [Token(Token = "0x601932C")]
    [Address(RVA = "0x19FFE70", Offset = "0x19FE870", VA = "0x1819FFE70")]
    public bool IsRead(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932C token=0x601932C RVA=0x19FFE70");
    }

    [Token(Token = "0x601932D")]
    [Address(RVA = "0x19FFF20", Offset = "0x19FE920", VA = "0x1819FFF20")]
    public QuestNote AddNote(QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932D token=0x601932D RVA=0x19FFF20");
    }

    [Token(Token = "0x601932E")]
    [Address(RVA = "0x1A00120", Offset = "0x19FEB20", VA = "0x181A00120")]
    public void ReadNote(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932E token=0x601932E RVA=0x1A00120");
    }

    [Token(Token = "0x601932F")]
    [Address(RVA = "0x1A00240", Offset = "0x19FEC40", VA = "0x181A00240")]
    public bool HasNote(QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601932F token=0x601932F RVA=0x1A00240");
    }

    [Token(Token = "0x6019330")]
    [Address(RVA = "0x1A00280", Offset = "0x19FEC80", VA = "0x181A00280")]
    public bool HasNote(MongoID noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019330 token=0x6019330 RVA=0x1A00280");
    }

    [Token(Token = "0x6019331")]
    [Address(RVA = "0x1A003E0", Offset = "0x19FEDE0", VA = "0x181A003E0")]
    private QuestNoteTemplate GetNoteTemplate(MongoID noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019331 token=0x6019331 RVA=0x1A003E0");
    }

    [Token(Token = "0x6019332")]
    [Address(RVA = "0x1A00550", Offset = "0x19FEF50", VA = "0x181A00550")]
    public bool TryGetNote(QuestNoteTemplate noteTemplate, out QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019332 token=0x6019332 RVA=0x1A00550");
    }

    [Token(Token = "0x6019333")]
    [Address(RVA = "0x1A00720", Offset = "0x19FF120", VA = "0x181A00720")]
    public bool TryGetNoteTemplate(MongoID noteId, out QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019333 token=0x6019333 RVA=0x1A00720");
    }

    [Token(Token = "0x6019334")]
    [Address(RVA = "0x1A007A0", Offset = "0x19FF1A0", VA = "0x181A007A0")]
    public Dictionary<MongoID, bool> ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019334 token=0x6019334 RVA=0x1A007A0");
    }

    [Token(Token = "0x6019335")]
    [Address(RVA = "0x1A00A50", Offset = "0x19FF450", VA = "0x181A00A50", Slot = "4")]
    public IEnumerator<QuestNote> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019335 token=0x6019335 RVA=0x1A00A50");
    }

    [Token(Token = "0x6019336")]
    [Address(RVA = "0x1A00AE0", Offset = "0x19FF4E0", VA = "0x181A00AE0", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019336 token=0x6019336 RVA=0x1A00AE0");
    }
}
