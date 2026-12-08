// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DD5")]
public sealed class MainQuestChapterIconView : UIElement
{
    [Token(Token = "0x2003DD6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4013F55")]
        [FieldOffset(Offset = "0x10")]
        public QuestController questController;

        [Token(Token = "0x4013F56")]
        [FieldOffset(Offset = "0x18")]
        public MainQuestChapterIconView _003C_003E4__this;

        [Token(Token = "0x4013F57")]
        [FieldOffset(Offset = "0x20")]
        public QuestChapter chapter;

        [Token(Token = "0x60177E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E1 token=0x60177E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60177E2")]
        [Address(RVA = "0x17CC100", Offset = "0x17CAB00", VA = "0x1817CC100")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E2 token=0x60177E2 RVA=0x17CC100");
        }

        [Token(Token = "0x60177E3")]
        [Address(RVA = "0x17CC1B0", Offset = "0x17CABB0", VA = "0x1817CC1B0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E3 token=0x60177E3 RVA=0x17CC1B0");
        }

        [Token(Token = "0x60177E4")]
        [Address(RVA = "0x17CC2D0", Offset = "0x17CACD0", VA = "0x1817CC2D0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E4 token=0x60177E4 RVA=0x17CC2D0");
        }

        [Token(Token = "0x60177E5")]
        [Address(RVA = "0x17CC370", Offset = "0x17CAD70", VA = "0x1817CC370")]
        internal void _003CShow_003Eg__SelectionHandler_007C3(QuestChapter _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E5 token=0x60177E5 RVA=0x17CC370");
        }

        [Token(Token = "0x60177E6")]
        [Address(RVA = "0x17CC3A0", Offset = "0x17CADA0", VA = "0x1817CC3A0")]
        internal void _003CShow_003Eg__QuestChangeHandler_007C4(Conditional<Quest> quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E6 token=0x60177E6 RVA=0x17CC3A0");
        }
    }

    [Token(Token = "0x4013F4B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _chapterIcon;

    [Token(Token = "0x4013F4C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestUnreadWarning _unreadWarning;

    [Token(Token = "0x4013F4D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _selectionObject;

    [Token(Token = "0x4013F4E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Dictionary<EQuestStatus, GameObject> _statusObjects;

    [Token(Token = "0x4013F4F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Dictionary<EQuestStatus, GameObject> _statusObjectsSelected;

    [Token(Token = "0x4013F50")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Dictionary<EQuestStatus, GameObject> _statusIcons;

    [Token(Token = "0x4013F51")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4013F52")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HoverTrigger _buttonHoverTrigger;

    [Token(Token = "0x4013F53")]
    [FieldOffset(Offset = "0xB0")]
    private QuestChapter _chapter;

    [Token(Token = "0x4013F54")]
    [FieldOffset(Offset = "0xB8")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x60177D9")]
    [Address(RVA = "0x17CB210", Offset = "0x17C9C10", VA = "0x1817CB210")]
    public void Show(QuestChapter chapter, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D9 token=0x60177D9 RVA=0x17CB210");
    }

    [Token(Token = "0x60177DA")]
    [Address(RVA = "0x17CB940", Offset = "0x17CA340", VA = "0x1817CB940")]
    private void UpdateSelection(QuestChapter chapter, IChaptersViewController chaptersView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DA token=0x60177DA RVA=0x17CB940");
    }

    [Token(Token = "0x60177DB")]
    [Address(RVA = "0x17CBAD0", Offset = "0x17CA4D0", VA = "0x1817CBAD0")]
    private void UpdateStatus(QuestChapter chapter, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DB token=0x60177DB RVA=0x17CBAD0");
    }

    [Token(Token = "0x60177DC")]
    [Address(RVA = "0x17CBBD0", Offset = "0x17CA5D0", VA = "0x1817CBBD0")]
    private void ActivateObjects(EQuestStatus? currentStatus, Dictionary<EQuestStatus, GameObject> objects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DC token=0x60177DC RVA=0x17CBBD0");
    }

    [Token(Token = "0x60177DD")]
    [Address(RVA = "0x17CBFA0", Offset = "0x17CA9A0", VA = "0x1817CBFA0")]
    private Task ShowIcon(QuestChapter chapter, IImageLoader loader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DD token=0x60177DD RVA=0x17CBFA0");
    }

    [Token(Token = "0x60177DE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestChapterIconView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DE token=0x60177DE RVA=0xBD6320");
    }

    [Token(Token = "0x60177DF")]
    [Address(RVA = "0x17CC070", Offset = "0x17CAA70", VA = "0x1817CC070")]
    [CompilerGenerated]
    internal static void _003CShow_003Eg__PlaySound_007C10_5(EUISoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177DF token=0x60177DF RVA=0x17CC070");
    }

    [Token(Token = "0x60177E0")]
    [Address(RVA = "0x17CC0C0", Offset = "0x17CAAC0", VA = "0x1817CC0C0")]
    [CompilerGenerated]
    internal static void _003CShow_003Eg__PlayHoverSound_007C10_6(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E0 token=0x60177E0 RVA=0x17CC0C0");
    }
}
