// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.Prestige;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Prestige;

[Token(Token = "0x2003DF1")]
[UsedImplicitly]
public sealed class PrestigeLevelView : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x4014002")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4014003")]
    [FieldOffset(Offset = "0x78")]
    private PrestigeTemplate _prestigeLevel;

    [Token(Token = "0x4014004")]
    [FieldOffset(Offset = "0x80")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x4014005")]
    [FieldOffset(Offset = "0x88")]
    private readonly BindableState<bool> _selectionState;

    [Token(Token = "0x17003B84")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x6017880")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017880 token=0x6017880 RVA=0x702D60"); }
    }

    [Token(Token = "0x6017881")]
    [Address(RVA = "0x17DB740", Offset = "0x17DA140", VA = "0x1817DB740")]
    public void Show(PrestigeTemplate prestigeLevel, IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017881 token=0x6017881 RVA=0x17DB740");
    }

    [Token(Token = "0x6017882")]
    [Address(RVA = "0x17DB940", Offset = "0x17DA340", VA = "0x1817DB940")]
    public void SetCurrentLevel(PrestigeTemplate prestigeLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017882 token=0x6017882 RVA=0x17DB940");
    }

    [Token(Token = "0x6017883")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SelectionStateHandler(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017883 token=0x6017883 RVA=0x6C2000");
    }

    [Token(Token = "0x6017884")]
    [Address(RVA = "0x17DB980", Offset = "0x17DA380", VA = "0x1817DB980", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017884 token=0x6017884 RVA=0x17DB980");
    }

    [Token(Token = "0x6017885")]
    [Address(RVA = "0x17DB9C0", Offset = "0x17DA3C0", VA = "0x1817DB9C0")]
    public PrestigeLevelView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017885 token=0x6017885 RVA=0x17DB9C0");
    }
}
