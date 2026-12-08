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

[Token(Token = "0x2003DD7")]
public sealed class MainQuestChapterListView : UIElement
{
    [Token(Token = "0x4013F58")]
    private const int VIEWS_DEFAULT_CAPACITY = 10;

    [Token(Token = "0x4013F59")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4013F5A")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestChapterIconView _iconTemplate;

    [Token(Token = "0x4013F5B")]
    [FieldOffset(Offset = "0x80")]
    private readonly Dictionary<string, QuestChapter> _chaptersById;

    [Token(Token = "0x4013F5C")]
    [FieldOffset(Offset = "0x88")]
    private UiElementPool<MainQuestChapterIconView> _pool;

    [Token(Token = "0x4013F5D")]
    [FieldOffset(Offset = "0x90")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013F5E")]
    [FieldOffset(Offset = "0x98")]
    private QuestController _questController;

    [Token(Token = "0x60177E7")]
    [Address(RVA = "0x17CC410", Offset = "0x17CAE10", VA = "0x1817CC410")]
    public void Show(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E7 token=0x60177E7 RVA=0x17CC410");
    }

    [Token(Token = "0x60177E8")]
    [Address(RVA = "0x17CC7E0", Offset = "0x17CB1E0", VA = "0x1817CC7E0")]
    private void UpdateChapters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E8 token=0x60177E8 RVA=0x17CC7E0");
    }

    [Token(Token = "0x60177E9")]
    [Address(RVA = "0x17CCDB0", Offset = "0x17CB7B0", VA = "0x1817CCDB0")]
    public MainQuestChapterListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177E9 token=0x60177E9 RVA=0x17CCDB0");
    }

    [Token(Token = "0x60177EA")]
    [Address(RVA = "0x17CCF20", Offset = "0x17CB920", VA = "0x1817CCF20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__7_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177EA token=0x60177EA RVA=0x17CCF20");
    }

    [Token(Token = "0x60177EB")]
    [Address(RVA = "0x17CCFD0", Offset = "0x17CB9D0", VA = "0x1817CCFD0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__7_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177EB token=0x60177EB RVA=0x17CCFD0");
    }

    [Token(Token = "0x60177EC")]
    [Address(RVA = "0x17CD070", Offset = "0x17CBA70", VA = "0x1817CD070")]
    [CompilerGenerated]
    private void _003CShow_003Eg__QuestChangeHandler_007C7_2(Conditional<Quest> quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177EC token=0x60177EC RVA=0x17CD070");
    }
}
