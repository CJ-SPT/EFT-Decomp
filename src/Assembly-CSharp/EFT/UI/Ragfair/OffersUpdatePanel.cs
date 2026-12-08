// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200406D")]
public sealed class OffersUpdatePanel : UIElement
{
    [Serializable]
    [Token(Token = "0x200406E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014F4B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014F4C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<int, string> _003C_003E9__16_0;

        [Token(Token = "0x4014F4D")]
        [FieldOffset(Offset = "0x10")]
        public static Action<int> _003C_003E9__16_1;

        [Token(Token = "0x6018953")]
        [Address(RVA = "0x195E830", Offset = "0x195D230", VA = "0x18195E830")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018953 token=0x6018953 RVA=0x195E830");
        }

        [Token(Token = "0x6018954")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018954 token=0x6018954 RVA=0x6C2000");
        }

        [Token(Token = "0x6018955")]
        [Address(RVA = "0x127DF70", Offset = "0x127C970", VA = "0x18127DF70")]
        internal string _003CShow_003Eb__16_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018955 token=0x6018955 RVA=0x127DF70");
        }

        [Token(Token = "0x6018956")]
        [Address(RVA = "0x195E8D0", Offset = "0x195D2D0", VA = "0x18195E8D0")]
        internal void _003CShow_003Eb__16_1(int _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018956 token=0x6018956 RVA=0x195E8D0");
        }
    }

    [Token(Token = "0x4014F3C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ReadOnlyCollection<int> _linesCountVariants;

    [Token(Token = "0x4014F3D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DefaultUIButton _updateButton;

    [Token(Token = "0x4014F3E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DropDownBox _pagesCountDropdown;

    [Token(Token = "0x4014F3F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private PageButton _pageButton;

    [Token(Token = "0x4014F40")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _buttonsContainer;

    [Token(Token = "0x4014F41")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Button _previousPageButton;

    [Token(Token = "0x4014F42")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _nextPageButton;

    [Token(Token = "0x4014F43")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _firstPageButton;

    [Token(Token = "0x4014F44")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _lastPageButton;

    [Token(Token = "0x4014F45")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<PageButton> _buttons;

    [Token(Token = "0x4014F46")]
    [FieldOffset(Offset = "0xB8")]
    private int _currentPage;

    [Token(Token = "0x4014F47")]
    [FieldOffset(Offset = "0xBC")]
    private int _pageCount;

    [Token(Token = "0x4014F48")]
    [FieldOffset(Offset = "0xC0")]
    private Action _onUpdate;

    [Token(Token = "0x4014F49")]
    [FieldOffset(Offset = "0xC8")]
    private Action<int> _onPageClicked;

    [Token(Token = "0x4014F4A")]
    [FieldOffset(Offset = "0xD0")]
    private bool _isInit;

    [Token(Token = "0x6018948")]
    [Address(RVA = "0x195D400", Offset = "0x195BE00", VA = "0x18195D400")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018948 token=0x6018948 RVA=0x195D400");
    }

    [Token(Token = "0x6018949")]
    [Address(RVA = "0x195D410", Offset = "0x195BE10", VA = "0x18195D410")]
    public void Show(int onePageCount, int currentPage, int pageCount, Action onUpdate, Action<int> onPageClicked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018949 token=0x6018949 RVA=0x195D410");
    }

    [Token(Token = "0x601894A")]
    [Address(RVA = "0x195D940", Offset = "0x195C340", VA = "0x18195D940")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894A token=0x601894A RVA=0x195D940");
    }

    [Token(Token = "0x601894B")]
    [Address(RVA = "0x195DC80", Offset = "0x195C680", VA = "0x18195DC80")]
    private void ShowButtons(int currentPage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894B token=0x601894B RVA=0x195DC80");
    }

    [Token(Token = "0x601894C")]
    [Address(RVA = "0x195E580", Offset = "0x195CF80", VA = "0x18195E580")]
    public OffersUpdatePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894C token=0x601894C RVA=0x195E580");
    }

    [Token(Token = "0x601894D")]
    [Address(RVA = "0x195E650", Offset = "0x195D050", VA = "0x18195E650")]
    static OffersUpdatePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894D token=0x601894D RVA=0x195E650");
    }

    [Token(Token = "0x601894E")]
    [Address(RVA = "0x14DC310", Offset = "0x14DAD10", VA = "0x1814DC310")]
    [CompilerGenerated]
    private void _003CInit_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894E token=0x601894E RVA=0x14DC310");
    }

    [Token(Token = "0x601894F")]
    [Address(RVA = "0x195E740", Offset = "0x195D140", VA = "0x18195E740")]
    [CompilerGenerated]
    private void _003CInit_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601894F token=0x601894F RVA=0x195E740");
    }

    [Token(Token = "0x6018950")]
    [Address(RVA = "0x195E780", Offset = "0x195D180", VA = "0x18195E780")]
    [CompilerGenerated]
    private void _003CInit_003Eb__17_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018950 token=0x6018950 RVA=0x195E780");
    }

    [Token(Token = "0x6018951")]
    [Address(RVA = "0x195E7C0", Offset = "0x195D1C0", VA = "0x18195E7C0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__17_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018951 token=0x6018951 RVA=0x195E7C0");
    }

    [Token(Token = "0x6018952")]
    [Address(RVA = "0x195E7F0", Offset = "0x195D1F0", VA = "0x18195E7F0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__17_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018952 token=0x6018952 RVA=0x195E7F0");
    }
}
