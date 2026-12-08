// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FD6")]
public sealed class BattlePassRewardPageControlsView : UIElement
{
    [Token(Token = "0x2003FD7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4014B83")]
        [FieldOffset(Offset = "0x10")]
        public IBattlePassPage page;

        [Token(Token = "0x4014B84")]
        [FieldOffset(Offset = "0x18")]
        public BattlePassRewardPageControlsView _003C_003E4__this;

        [Token(Token = "0x6018586")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018586 token=0x6018586 RVA=0x6C2000");
        }

        [Token(Token = "0x6018587")]
        [Address(RVA = "0x1904EA0", Offset = "0x19038A0", VA = "0x181904EA0")]
        internal void _003CInitMarkers_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018587 token=0x6018587 RVA=0x1904EA0");
        }
    }

    [Token(Token = "0x2003FD8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_1
    {
        [Token(Token = "0x4014B85")]
        [FieldOffset(Offset = "0x10")]
        public BattlePassPageMarkerView marker;

        [Token(Token = "0x4014B86")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6018588")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018588 token=0x6018588 RVA=0x6C2000");
        }

        [Token(Token = "0x6018589")]
        [Address(RVA = "0x1904F20", Offset = "0x1903920", VA = "0x181904F20")]
        internal void _003CInitMarkers_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018589 token=0x6018589 RVA=0x1904F20");
        }
    }

    [Token(Token = "0x4014B75")]
    [FieldOffset(Offset = "0x70")]
    private readonly BindableEvent<IBattlePassPage> _onPageSelected;

    [Token(Token = "0x4014B76")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private BattlePassPageMarkerView _pageMarkerTemplate;

    [Token(Token = "0x4014B77")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _pageMarkerContainer;

    [Token(Token = "0x4014B78")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _backButton;

    [Token(Token = "0x4014B79")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Button _forwardButton;

    [Token(Token = "0x4014B7A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ButtonShortcutInputNode _backShortcut;

    [Token(Token = "0x4014B7B")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ButtonShortcutInputNode _forwardShortcut;

    [Token(Token = "0x4014B7C")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _pageNumberField;

    [Token(Token = "0x4014B7D")]
    [FieldOffset(Offset = "0xB0")]
    private BattlePass _battlePass;

    [Token(Token = "0x4014B7E")]
    [FieldOffset(Offset = "0xB8")]
    private IBattlePassPage _previousPage;

    [Token(Token = "0x4014B7F")]
    [FieldOffset(Offset = "0xC0")]
    private IBattlePassPage _currentPage;

    [Token(Token = "0x4014B80")]
    [FieldOffset(Offset = "0xC8")]
    private IBattlePassPage _nextPage;

    [Token(Token = "0x4014B81")]
    [FieldOffset(Offset = "0xD0")]
    private int _pageCount;

    [Token(Token = "0x4014B82")]
    [FieldOffset(Offset = "0xD8")]
    private readonly List<BattlePassPageMarkerView> _markers;

    [Token(Token = "0x17003CD2")]
    public IBindableEvent<IBattlePassPage> OnPageSelected
    {
        [Token(Token = "0x601857B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857B token=0x601857B RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x601857C")]
    [Address(RVA = "0x19038C0", Offset = "0x19022C0", VA = "0x1819038C0")]
    public void Show(BattlePass battlePass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857C token=0x601857C RVA=0x19038C0");
    }

    [Token(Token = "0x601857D")]
    [Address(RVA = "0x1903A40", Offset = "0x1902440", VA = "0x181903A40")]
    private void InitMarkers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857D token=0x601857D RVA=0x1903A40");
    }

    [Token(Token = "0x601857E")]
    [Address(RVA = "0x1904230", Offset = "0x1902C30", VA = "0x181904230")]
    private void InitButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857E token=0x601857E RVA=0x1904230");
    }

    [Token(Token = "0x601857F")]
    [Address(RVA = "0x1904720", Offset = "0x1903120", VA = "0x181904720")]
    private void InvokePageSelect(IBattlePassPage page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857F token=0x601857F RVA=0x1904720");
    }

    [Token(Token = "0x6018580")]
    [Address(RVA = "0x1904790", Offset = "0x1903190", VA = "0x181904790")]
    public void SetPage(IBattlePassPage page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018580 token=0x6018580 RVA=0x1904790");
    }

    [Token(Token = "0x6018581")]
    [Address(RVA = "0x1904C60", Offset = "0x1903660", VA = "0x181904C60")]
    public BattlePassRewardPageControlsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018581 token=0x6018581 RVA=0x1904C60");
    }

    [Token(Token = "0x6018582")]
    [Address(RVA = "0x1904DC0", Offset = "0x19037C0", VA = "0x181904DC0")]
    [CompilerGenerated]
    private void _003CInitButtons_003Eb__18_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018582 token=0x6018582 RVA=0x1904DC0");
    }

    [Token(Token = "0x6018583")]
    [Address(RVA = "0x1904E30", Offset = "0x1903830", VA = "0x181904E30")]
    [CompilerGenerated]
    private void _003CInitButtons_003Eb__18_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018583 token=0x6018583 RVA=0x1904E30");
    }

    [Token(Token = "0x6018584")]
    [Address(RVA = "0x1904DC0", Offset = "0x19037C0", VA = "0x181904DC0")]
    [CompilerGenerated]
    private void _003CInitButtons_003Eb__18_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018584 token=0x6018584 RVA=0x1904DC0");
    }

    [Token(Token = "0x6018585")]
    [Address(RVA = "0x1904E30", Offset = "0x1903830", VA = "0x181904E30")]
    [CompilerGenerated]
    private void _003CInitButtons_003Eb__18_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018585 token=0x6018585 RVA=0x1904E30");
    }
}
