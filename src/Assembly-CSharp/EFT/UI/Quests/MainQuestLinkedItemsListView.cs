// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DDC")]
public sealed class MainQuestLinkedItemsListView : UIElement
{
    [Token(Token = "0x2003DDD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4013F79")]
        [FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x4013F7A")]
        [FieldOffset(Offset = "0x18")]
        public IChaptersViewController viewController;

        [Token(Token = "0x4013F7B")]
        [FieldOffset(Offset = "0x20")]
        public MainQuestLinkedItemsListView _003C_003E4__this;

        [Token(Token = "0x4013F7C")]
        [FieldOffset(Offset = "0x28")]
        public QuestChapter chapter;

        [Token(Token = "0x601780A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780A token=0x601780A RVA=0x6C2000");
        }

        [Token(Token = "0x601780B")]
        [Address(RVA = "0x17CFD80", Offset = "0x17CE780", VA = "0x1817CFD80")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780B token=0x601780B RVA=0x17CFD80");
        }

        [Token(Token = "0x601780C")]
        [Address(RVA = "0x17CFEC0", Offset = "0x17CE8C0", VA = "0x1817CFEC0")]
        internal void _003CShow_003Eg__SelectChapterHandler_007C1(QuestChapter _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780C token=0x601780C RVA=0x17CFEC0");
        }

        [Token(Token = "0x601780D")]
        [Address(RVA = "0x17CFEF0", Offset = "0x17CE8F0", VA = "0x1817CFEF0")]
        internal void _003CShow_003Eg__NoteAddedHandler_007C2(QuestNote note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780D token=0x601780D RVA=0x17CFEF0");
        }

        [Token(Token = "0x601780E")]
        [Address(RVA = "0x17CFF40", Offset = "0x17CE940", VA = "0x1817CFF40")]
        internal void _003CShow_003Eg__QuestChangeHandler_007C3(Conditional<Quest> quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780E token=0x601780E RVA=0x17CFF40");
        }
    }

    [Token(Token = "0x2003DDE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4013F7D")]
        [FieldOffset(Offset = "0x10")]
        public MainQuestLinkedItemView itemView;

        [Token(Token = "0x601780F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601780F token=0x601780F RVA=0x6C2000");
        }

        [Token(Token = "0x6017810")]
        [Address(RVA = "0x17CFFE0", Offset = "0x17CE9E0", VA = "0x1817CFFE0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017810 token=0x6017810 RVA=0x17CFFE0");
        }
    }

    [Token(Token = "0x4013F75")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _itemsContainer;

    [Token(Token = "0x4013F76")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestLinkedItemView _itemViewTemplate;

    [Token(Token = "0x4013F77")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _parentPanel;

    [Token(Token = "0x4013F78")]
    [FieldOffset(Offset = "0x88")]
    private readonly List<QuestNoteLinkItemBase> _linkedItems;

    [Token(Token = "0x6017806")]
    [Address(RVA = "0x17CF0F0", Offset = "0x17CDAF0", VA = "0x1817CF0F0")]
    public void Show(QuestNote note, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017806 token=0x6017806 RVA=0x17CF0F0");
    }

    [Token(Token = "0x6017807")]
    [Address(RVA = "0x17CF120", Offset = "0x17CDB20", VA = "0x1817CF120")]
    public void Show(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017807 token=0x6017807 RVA=0x17CF120");
    }

    [Token(Token = "0x6017808")]
    [Address(RVA = "0x17CF5F0", Offset = "0x17CDFF0", VA = "0x1817CF5F0")]
    private void Show(IEnumerable<QuestNoteLink> linkedItems, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017808 token=0x6017808 RVA=0x17CF5F0");
    }

    [Token(Token = "0x6017809")]
    [Address(RVA = "0x17CFCB0", Offset = "0x17CE6B0", VA = "0x1817CFCB0")]
    public MainQuestLinkedItemsListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017809 token=0x6017809 RVA=0x17CFCB0");
    }
}
