// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE0")]
public sealed class MainQuestNotesListView : UIElement
{
    [Token(Token = "0x2003DE1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4013F8F")]
        [FieldOffset(Offset = "0x10")]
        public QuestNotesData questNotes;

        [Token(Token = "0x4013F90")]
        [FieldOffset(Offset = "0x18")]
        public MainQuestNotesListView _003C_003E4__this;

        [Token(Token = "0x6017821")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017821 token=0x6017821 RVA=0x6C2000");
        }

        [Token(Token = "0x6017822")]
        [Address(RVA = "0x17D19B0", Offset = "0x17D03B0", VA = "0x1817D19B0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017822 token=0x6017822 RVA=0x17D19B0");
        }

        [Token(Token = "0x6017823")]
        [Address(RVA = "0x17D1A50", Offset = "0x17D0450", VA = "0x1817D1A50")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017823 token=0x6017823 RVA=0x17D1A50");
        }
    }

    [Token(Token = "0x4013F87")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4013F88")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestNoteView _noteViewTemplate;

    [Token(Token = "0x4013F89")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ScrollRectNoDrag _scroll;

    [Token(Token = "0x4013F8A")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action m_OnReadAll;

    [Token(Token = "0x4013F8B")]
    [FieldOffset(Offset = "0x90")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013F8C")]
    [FieldOffset(Offset = "0x98")]
    private double? _showChapterTime;

    [Token(Token = "0x4013F8D")]
    [FieldOffset(Offset = "0xA8")]
    private MainQuestNoteView _lastNoteView;

    [Token(Token = "0x4013F8E")]
    [FieldOffset(Offset = "0xB0")]
    private UiElementPool<MainQuestNoteView> _pool;

    [Token(Token = "0x140004B6")]
    public event Action OnReadAll
    {
        [Token(Token = "0x601781A")]
        [Address(RVA = "0x17D0B50", Offset = "0x17CF550", VA = "0x1817D0B50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781A token=0x601781A RVA=0x17D0B50"); }
        [Token(Token = "0x601781B")]
        [Address(RVA = "0x17D0C50", Offset = "0x17CF650", VA = "0x1817D0C50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781B token=0x601781B RVA=0x17D0C50"); }
    }

    [Token(Token = "0x601781C")]
    [Address(RVA = "0x17D0D50", Offset = "0x17CF750", VA = "0x1817D0D50")]
    public void Show(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781C token=0x601781C RVA=0x17D0D50");
    }

    [Token(Token = "0x601781D")]
    [Address(RVA = "0x17D1580", Offset = "0x17CFF80", VA = "0x1817D1580")]
    private void NoteAddedHandler(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781D token=0x601781D RVA=0x17D1580");
    }

    [Token(Token = "0x601781E")]
    [Address(RVA = "0x17D15A0", Offset = "0x17CFFA0", VA = "0x1817D15A0")]
    private void AddNote(QuestNote note, bool isLast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781E token=0x601781E RVA=0x17D15A0");
    }

    [Token(Token = "0x601781F")]
    [Address(RVA = "0x17D18A0", Offset = "0x17D02A0", VA = "0x1817D18A0")]
    private void TryReadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601781F token=0x601781F RVA=0x17D18A0");
    }

    [Token(Token = "0x6017820")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestNotesListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017820 token=0x6017820 RVA=0xBD6320");
    }
}
