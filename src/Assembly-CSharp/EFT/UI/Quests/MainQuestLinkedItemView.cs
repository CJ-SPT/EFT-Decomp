// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DDB")]
public sealed class MainQuestLinkedItemView : UIElement
{
    [Token(Token = "0x4013F6D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _itemIconContainer;

    [Token(Token = "0x4013F6E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Dictionary<QuestNoteLink.ELinkedItemType, Sprite> _typeIcons;

    [Token(Token = "0x4013F6F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _typeIcon;

    [Token(Token = "0x4013F70")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _unreadMarker;

    [Token(Token = "0x4013F71")]
    [FieldOffset(Offset = "0x90")]
    private QuestNoteLinkItemBase _linkedItem;

    [Token(Token = "0x4013F72")]
    [FieldOffset(Offset = "0x98")]
    private Profile _profile;

    [Token(Token = "0x4013F73")]
    [FieldOffset(Offset = "0xA0")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013F74")]
    [FieldOffset(Offset = "0xA8")]
    private HoverReadTrigger _hoverReadTrigger;

    [Token(Token = "0x60177FD")]
    [Address(RVA = "0x17CE030", Offset = "0x17CCA30", VA = "0x1817CE030")]
    public void Show(QuestNoteLinkItemBase linkedItem, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FD token=0x60177FD RVA=0x17CE030");
    }

    [Token(Token = "0x60177FE")]
    [Address(RVA = "0x17CE610", Offset = "0x17CD010", VA = "0x1817CE610")]
    private void UpdateReadStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FE token=0x60177FE RVA=0x17CE610");
    }

    [Token(Token = "0x60177FF")]
    [Address(RVA = "0x17CE6A0", Offset = "0x17CD0A0", VA = "0x1817CE6A0")]
    private void CreateItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FF token=0x60177FF RVA=0x17CE6A0");
    }

    [Token(Token = "0x6017800")]
    [Address(RVA = "0x17CEB80", Offset = "0x17CD580", VA = "0x1817CEB80")]
    private void InitReadTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017800 token=0x6017800 RVA=0x17CEB80");
    }

    [Token(Token = "0x6017801")]
    [Address(RVA = "0x17CECB0", Offset = "0x17CD6B0", VA = "0x1817CECB0")]
    private void ReadHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017801 token=0x6017801 RVA=0x17CECB0");
    }

    [Token(Token = "0x6017802")]
    [Address(RVA = "0x17CED80", Offset = "0x17CD780", VA = "0x1817CED80")]
    private void SetTypeIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017802 token=0x6017802 RVA=0x17CED80");
    }

    [Token(Token = "0x6017803")]
    [Address(RVA = "0x17CEF00", Offset = "0x17CD900", VA = "0x1817CEF00")]
    private void ReadDataChangeHandler(MongoID changedId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017803 token=0x6017803 RVA=0x17CEF00");
    }

    [Token(Token = "0x6017804")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestLinkedItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017804 token=0x6017804 RVA=0xBD6320");
    }

    [Token(Token = "0x6017805")]
    [Address(RVA = "0x17CEFE0", Offset = "0x17CD9E0", VA = "0x1817CEFE0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017805 token=0x6017805 RVA=0x17CEFE0");
    }
}
