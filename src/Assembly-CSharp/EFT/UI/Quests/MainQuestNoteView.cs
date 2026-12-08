// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DDF")]
public sealed class MainQuestNoteView : UIElement
{
    [Token(Token = "0x4013F7E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CanvasGroup _mainCanvasGroup;

    [Token(Token = "0x4013F7F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CanvasGroup _unreadWarning;

    [Token(Token = "0x4013F80")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _text;

    [Token(Token = "0x4013F81")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private MainQuestLinkedItemsListView _itemsView;

    [Token(Token = "0x4013F82")]
    [FieldOffset(Offset = "0x90")]
    private QuestNote _note;

    [Token(Token = "0x4013F83")]
    [FieldOffset(Offset = "0x98")]
    private Profile _profile;

    [Token(Token = "0x4013F84")]
    [FieldOffset(Offset = "0xA0")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013F85")]
    [FieldOffset(Offset = "0xA8")]
    private HoverReadTrigger _hoverReadTrigger;

    [Token(Token = "0x4013F86")]
    [FieldOffset(Offset = "0xB0")]
    private bool _isLast;

    [Token(Token = "0x6017811")]
    [Address(RVA = "0x17D0090", Offset = "0x17CEA90", VA = "0x1817D0090")]
    public void Show(QuestNote note, bool showLinks, bool isLast, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017811 token=0x6017811 RVA=0x17D0090");
    }

    [Token(Token = "0x6017812")]
    [Address(RVA = "0x17D0610", Offset = "0x17CF010", VA = "0x1817D0610")]
    public void SetIsLast(bool isLast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017812 token=0x6017812 RVA=0x17D0610");
    }

    [Token(Token = "0x6017813")]
    [Address(RVA = "0x17D0710", Offset = "0x17CF110", VA = "0x1817D0710")]
    private void ShowLinkedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017813 token=0x6017813 RVA=0x17D0710");
    }

    [Token(Token = "0x6017814")]
    [Address(RVA = "0x17D07A0", Offset = "0x17CF1A0", VA = "0x1817D07A0")]
    private void UpdateUnreadWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017814 token=0x6017814 RVA=0x17D07A0");
    }

    [Token(Token = "0x6017815")]
    [Address(RVA = "0x17D0880", Offset = "0x17CF280", VA = "0x1817D0880")]
    private void ReadDataChangeHandler(QuestNote readNote)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017815 token=0x6017815 RVA=0x17D0880");
    }

    [Token(Token = "0x6017816")]
    [Address(RVA = "0x17D08A0", Offset = "0x17CF2A0", VA = "0x1817D08A0")]
    private void InitReadTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017816 token=0x6017816 RVA=0x17D08A0");
    }

    [Token(Token = "0x6017817")]
    [Address(RVA = "0x17D09D0", Offset = "0x17CF3D0", VA = "0x1817D09D0")]
    private void ReadHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017817 token=0x6017817 RVA=0x17D09D0");
    }

    [Token(Token = "0x6017818")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestNoteView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017818 token=0x6017818 RVA=0xBD6320");
    }

    [Token(Token = "0x6017819")]
    [Address(RVA = "0x17D0AA0", Offset = "0x17CF4A0", VA = "0x1817D0AA0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017819 token=0x6017819 RVA=0x17D0AA0");
    }
}
