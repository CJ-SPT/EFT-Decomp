// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F16")]
[UsedImplicitly]
public sealed class SearchableView : UIElement
{
    [Token(Token = "0x2003F17")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40146AF")]
        [FieldOffset(Offset = "0x10")]
        public IItemOwner owner;

        [Token(Token = "0x40146B0")]
        [FieldOffset(Offset = "0x18")]
        public SearchableView _003C_003E4__this;

        [Token(Token = "0x601812F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812F token=0x601812F RVA=0x6C2000");
        }

        [Token(Token = "0x6018130")]
        [Address(RVA = "0x1881EB0", Offset = "0x18808B0", VA = "0x181881EB0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018130 token=0x6018130 RVA=0x1881EB0");
        }
    }

    [Token(Token = "0x40146A8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SearchButton _searchButton;

    [Token(Token = "0x40146A9")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TimerText _searchTimer;

    [Token(Token = "0x40146AA")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Button _unsearchedPanel;

    [Token(Token = "0x40146AB")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _unsearchedButtonLoader;

    [Token(Token = "0x40146AC")]
    [FieldOffset(Offset = "0x90")]
    [CanBeNull]
    private IPlayerSearchController _searchController;

    [Token(Token = "0x40146AD")]
    [FieldOffset(Offset = "0x98")]
    private SearchableItem _item;

    [Token(Token = "0x40146AE")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BindableEvent _onShowGrids;

    [Token(Token = "0x17003C8A")]
    public IBindableEvent OnShowGrids
    {
        [Token(Token = "0x6018122")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018122 token=0x6018122 RVA=0x702D50"); }
    }

    [Token(Token = "0x6018123")]
    [Address(RVA = "0x1880AA0", Offset = "0x187F4A0", VA = "0x181880AA0")]
    [UsedImplicitly]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018123 token=0x6018123 RVA=0x1880AA0");
    }

    [Token(Token = "0x6018124")]
    [Address(RVA = "0x1880B50", Offset = "0x187F550", VA = "0x181880B50")]
    public void Show(SearchableItem item, [CanBeNull] IPlayerSearchController searchController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018124 token=0x6018124 RVA=0x1880B50");
    }

    [Token(Token = "0x6018125")]
    [Address(RVA = "0x1881330", Offset = "0x187FD30", VA = "0x181881330")]
    private void ItemChangeHandler(ItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018125 token=0x6018125 RVA=0x1881330");
    }

    [Token(Token = "0x6018126")]
    [Address(RVA = "0x18813C0", Offset = "0x187FDC0", VA = "0x1818813C0")]
    private void ItemSearchedHandler(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018126 token=0x6018126 RVA=0x18813C0");
    }

    [Token(Token = "0x6018127")]
    [Address(RVA = "0x18813F0", Offset = "0x187FDF0", VA = "0x1818813F0")]
    private void UpdateSearchState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018127 token=0x6018127 RVA=0x18813F0");
    }

    [Token(Token = "0x6018128")]
    [Address(RVA = "0x1881790", Offset = "0x1880190", VA = "0x181881790")]
    public void ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018128 token=0x6018128 RVA=0x1881790");
    }

    [Token(Token = "0x6018129")]
    [Address(RVA = "0x1881810", Offset = "0x1880210", VA = "0x181881810", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018129 token=0x6018129 RVA=0x1881810");
    }

    [Token(Token = "0x601812A")]
    [Address(RVA = "0x1881B60", Offset = "0x1880560", VA = "0x181881B60")]
    public SearchableView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812A token=0x601812A RVA=0x1881B60");
    }

    [Token(Token = "0x601812B")]
    [Address(RVA = "0x1881C00", Offset = "0x1880600", VA = "0x181881C00")]
    [CompilerGenerated]
    private void _003CStart_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812B token=0x601812B RVA=0x1881C00");
    }

    [Token(Token = "0x601812C")]
    [Address(RVA = "0x1881C50", Offset = "0x1880650", VA = "0x181881C50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812C token=0x601812C RVA=0x1881C50");
    }

    [Token(Token = "0x601812D")]
    [Address(RVA = "0x1881D00", Offset = "0x1880700", VA = "0x181881D00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_2(bool search)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812D token=0x601812D RVA=0x1881D00");
    }

    [Token(Token = "0x601812E")]
    [Address(RVA = "0x1881E80", Offset = "0x1880880", VA = "0x181881E80")]
    [CompilerGenerated]
    private bool _003CUpdateSearchState_003Eb__13_0(SearchContentOperation x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601812E token=0x601812E RVA=0x1881E80");
    }
}
