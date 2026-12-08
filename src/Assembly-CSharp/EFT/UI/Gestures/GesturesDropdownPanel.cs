// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F96")]
public class GesturesDropdownPanel : UIInputNode
{
    [Token(Token = "0x40149F8")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GesturesQuickPanelItem _quickTemplate;

    [Token(Token = "0x40149F9")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x40149FA")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _dropdownObject;

    [Token(Token = "0x40149FB")]
    [FieldOffset(Offset = "0x98")]
    private readonly SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem> _views;

    [Token(Token = "0x40149FC")]
    [FieldOffset(Offset = "0xA0")]
    private readonly SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem> _cache;

    [Token(Token = "0x40149FD")]
    [FieldOffset(Offset = "0xA8")]
    internal EPhraseTrigger SelectedPhrase;

    [Token(Token = "0x40149FE")]
    [FieldOffset(Offset = "0xAC")]
    private int _scrollIndex;

    [Token(Token = "0x17003CB8")]
    public bool DropdownPanelActive
    {
        [Token(Token = "0x6018416")]
        [Address(RVA = "0x18DF670", Offset = "0x18DE070", VA = "0x1818DF670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018416 token=0x6018416 RVA=0x18DF670"); }
    }

    [Token(Token = "0x6018414")]
    [Address(RVA = "0x18DF5A0", Offset = "0x18DDFA0", VA = "0x1818DF5A0")]
    private void WarmUpCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018414 token=0x6018414 RVA=0x18DF5A0");
    }

    [Token(Token = "0x6018415")]
    [Address(RVA = "0x18DF5A0", Offset = "0x18DDFA0", VA = "0x1818DF5A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018415 token=0x6018415 RVA=0x18DF5A0");
    }

    [Token(Token = "0x6018417")]
    [Address(RVA = "0x18DF710", Offset = "0x18DE110", VA = "0x1818DF710")]
    public void AddCommand(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018417 token=0x6018417 RVA=0x18DF710");
    }

    [Token(Token = "0x6018418")]
    [Address(RVA = "0x18DF830", Offset = "0x18DE230", VA = "0x1818DF830")]
    private GesturesQuickPanelItem MakeView(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018418 token=0x6018418 RVA=0x18DF830");
    }

    [Token(Token = "0x6018419")]
    [Address(RVA = "0x18DF950", Offset = "0x18DE350", VA = "0x1818DF950")]
    public void RemoveCommand(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018419 token=0x6018419 RVA=0x18DF950");
    }

    [Token(Token = "0x601841A")]
    [Address(RVA = "0x18DFA90", Offset = "0x18DE490", VA = "0x1818DFA90")]
    public void ShowDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841A token=0x601841A RVA=0x18DFA90");
    }

    [Token(Token = "0x601841B")]
    [Address(RVA = "0x18DFE50", Offset = "0x18DE850", VA = "0x1818DFE50")]
    private void RearrangeViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841B token=0x601841B RVA=0x18DFE50");
    }

    [Token(Token = "0x601841C")]
    [Address(RVA = "0x18E0180", Offset = "0x18DEB80", VA = "0x1818E0180")]
    public void CloseDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841C token=0x601841C RVA=0x18E0180");
    }

    [Token(Token = "0x601841D")]
    [Address(RVA = "0x18E01B0", Offset = "0x18DEBB0", VA = "0x1818E01B0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841D token=0x601841D RVA=0x18E01B0");
    }

    [Token(Token = "0x601841E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841E token=0x601841E RVA=0x6C2000");
    }

    [Token(Token = "0x601841F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601841F token=0x601841F RVA=0x6C36F0");
    }

    [Token(Token = "0x6018420")]
    [Address(RVA = "0x18E04F0", Offset = "0x18DEEF0", VA = "0x1818E04F0")]
    public GesturesDropdownPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018420 token=0x6018420 RVA=0x18E04F0");
    }
}
