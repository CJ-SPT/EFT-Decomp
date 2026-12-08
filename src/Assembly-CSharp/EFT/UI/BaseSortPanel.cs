// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003AC5")]
public abstract class BaseSortPanel<TSortProperty> : UIElement
    where TSortProperty : struct, Enum
{
    [Token(Token = "0x2003AC6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4012F60")]
        [FieldOffset(Offset = "0x0")]
        public BaseSortPanel<TSortProperty> _003C_003E4__this;

        [Token(Token = "0x4012F61")]
        [FieldOffset(Offset = "0x0")]
        public TSortProperty sortType;

        [Token(Token = "0x4012F62")]
        [FieldOffset(Offset = "0x0")]
        public FilterButton button;

        [Token(Token = "0x60166C4")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C4 token=0x60166C4 RVA=unavailable");
        }

        [Token(Token = "0x60166C5")]
        internal void _003CInitButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C5 token=0x60166C5 RVA=unavailable");
        }
    }

    [Token(Token = "0x4012F5C")]
    [FieldOffset(Offset = "0x0")]
    private SerializableEnumDictionary<TSortProperty, FilterButton> _buttons;

    [Token(Token = "0x4012F5D")]
    [FieldOffset(Offset = "0x0")]
    private FilterButton _currentSortButton;

    [Token(Token = "0x4012F5E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TSortProperty, bool> m_OnSort;

    [Token(Token = "0x4012F5F")]
    [FieldOffset(Offset = "0x0")]
    private bool _ascending;

    [Token(Token = "0x14000480")]
    public event Action<TSortProperty, bool> OnSort
    {
        [Token(Token = "0x60166BE")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166BE token=0x60166BE RVA=unavailable"); }
        [Token(Token = "0x60166BF")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166BF token=0x60166BF RVA=unavailable"); }
    }

    [Token(Token = "0x60166C0")]
    protected void Show(
        SerializableEnumDictionary<TSortProperty, FilterButton> buttons,
        TSortProperty defaultSortingType,
        bool defaultAscending
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C0 token=0x60166C0 RVA=unavailable");
    }

    [Token(Token = "0x60166C1")]
    private void InitButton(TSortProperty sortType, FilterButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C1 token=0x60166C1 RVA=unavailable");
    }

    [Token(Token = "0x60166C2")]
    private void OnButtonClick(TSortProperty sortType, FilterButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C2 token=0x60166C2 RVA=unavailable");
    }

    [Token(Token = "0x60166C3")]
    protected BaseSortPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C3 token=0x60166C3 RVA=unavailable");
    }
}
