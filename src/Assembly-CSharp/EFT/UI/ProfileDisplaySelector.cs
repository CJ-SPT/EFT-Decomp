// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A14")]
public sealed class ProfileDisplaySelector : MonoBehaviour
{
    [Token(Token = "0x4012BE9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SlotViewHeader _slotHeader;

    [Token(Token = "0x4012BEA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _currentIcon;

    [Token(Token = "0x4012BEB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _optionsRoot;

    [Token(Token = "0x4012BEC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _optionsContainer;

    [Token(Token = "0x4012BED")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ProfileDisplayOptionView _optionTemplate;

    [Token(Token = "0x4012BEE")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<ProfileDisplayOptionView> _views;

    [Token(Token = "0x4012BEF")]
    [FieldOffset(Offset = "0x50")]
    private string _selectedId;

    [Token(Token = "0x4012BF0")]
    [FieldOffset(Offset = "0x58")]
    private bool _canOpen;

    [Token(Token = "0x4012BF1")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_Opened;

    [Token(Token = "0x4012BF2")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<string> m_Selected;

    [Token(Token = "0x14000474")]
    public event Action Opened
    {
        [Token(Token = "0x6016360")]
        [Address(RVA = "0x1605850", Offset = "0x1604250", VA = "0x181605850")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016360 token=0x6016360 RVA=0x1605850"); }
        [Token(Token = "0x6016361")]
        [Address(RVA = "0x1605940", Offset = "0x1604340", VA = "0x181605940")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016361 token=0x6016361 RVA=0x1605940"); }
    }

    [Token(Token = "0x14000475")]
    public event Action<string> Selected
    {
        [Token(Token = "0x6016362")]
        [Address(RVA = "0x1605A30", Offset = "0x1604430", VA = "0x181605A30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016362 token=0x6016362 RVA=0x1605A30"); }
        [Token(Token = "0x6016363")]
        [Address(RVA = "0x1605B40", Offset = "0x1604540", VA = "0x181605B40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016363 token=0x6016363 RVA=0x1605B40"); }
    }

    [Token(Token = "0x6016364")]
    [Address(RVA = "0x1605C50", Offset = "0x1604650", VA = "0x181605C50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016364 token=0x6016364 RVA=0x1605C50");
    }

    [Token(Token = "0x6016365")]
    [Address(RVA = "0x1605D50", Offset = "0x1604750", VA = "0x181605D50")]
    public void Show(string header, IReadOnlyList<ProfileDisplayOption> options, string selectedId, bool canSelect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016365 token=0x6016365 RVA=0x1605D50");
    }

    [Token(Token = "0x6016366")]
    [Address(RVA = "0x1606110", Offset = "0x1604B10", VA = "0x181606110")]
    public void Select(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016366 token=0x6016366 RVA=0x1606110");
    }

    [Token(Token = "0x6016367")]
    [Address(RVA = "0x1606310", Offset = "0x1604D10", VA = "0x181606310")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016367 token=0x6016367 RVA=0x1606310");
    }

    [Token(Token = "0x6016368")]
    [Address(RVA = "0x1606460", Offset = "0x1604E60", VA = "0x181606460")]
    public void Collapse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016368 token=0x6016368 RVA=0x1606460");
    }

    [Token(Token = "0x6016369")]
    [Address(RVA = "0x1606470", Offset = "0x1604E70", VA = "0x181606470")]
    private void OnHeaderSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016369 token=0x6016369 RVA=0x1606470");
    }

    [Token(Token = "0x601636A")]
    [Address(RVA = "0x16064D0", Offset = "0x1604ED0", VA = "0x1816064D0")]
    private void ClosePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636A token=0x601636A RVA=0x16064D0");
    }

    [Token(Token = "0x601636B")]
    [Address(RVA = "0x16065D0", Offset = "0x1604FD0", VA = "0x1816065D0")]
    private void SetOpen(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636B token=0x601636B RVA=0x16065D0");
    }

    [Token(Token = "0x601636C")]
    [Address(RVA = "0x16066D0", Offset = "0x16050D0", VA = "0x1816066D0")]
    private void PlaceWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636C token=0x601636C RVA=0x16066D0");
    }

    [Token(Token = "0x601636D")]
    [Address(RVA = "0x1606C80", Offset = "0x1605680", VA = "0x181606C80")]
    private void CreateOptions(IReadOnlyList<ProfileDisplayOption> options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636D token=0x601636D RVA=0x1606C80");
    }

    [Token(Token = "0x601636E")]
    [Address(RVA = "0x16071B0", Offset = "0x1605BB0", VA = "0x1816071B0")]
    private void OnOptionClicked(ProfileDisplayOptionView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636E token=0x601636E RVA=0x16071B0");
    }

    [Token(Token = "0x601636F")]
    [Address(RVA = "0x1607260", Offset = "0x1605C60", VA = "0x181607260")]
    private void ApplyCurrentIcon(ProfileDisplayOption option)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601636F token=0x601636F RVA=0x1607260");
    }

    [Token(Token = "0x6016370")]
    [Address(RVA = "0x1607410", Offset = "0x1605E10", VA = "0x181607410")]
    private void CloseOptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016370 token=0x6016370 RVA=0x1607410");
    }

    [Token(Token = "0x6016371")]
    [Address(RVA = "0x1607870", Offset = "0x1606270", VA = "0x181607870")]
    private static bool HasAvailable(IReadOnlyList<ProfileDisplayOption> options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016371 token=0x6016371 RVA=0x1607870");
    }

    [Token(Token = "0x6016372")]
    [Address(RVA = "0x1607920", Offset = "0x1606320", VA = "0x181607920")]
    private static ProfileDisplayOption FindOption(IReadOnlyList<ProfileDisplayOption> options, string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016372 token=0x6016372 RVA=0x1607920");
    }

    [Token(Token = "0x6016373")]
    [Address(RVA = "0x1607A10", Offset = "0x1606410", VA = "0x181607A10")]
    public ProfileDisplaySelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016373 token=0x6016373 RVA=0x1607A10");
    }
}
