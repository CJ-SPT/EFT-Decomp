// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Hideout;

[Token(Token = "0x2000FD4")]
public abstract class AbstractHideoutAreaTransferItemsScreen<TController, TScreen>
    : BaseHideoutAreaTransferItemsScreen<TController, TScreen>
    where TController : BaseHideoutAreaTransferItemsScreen<TController, TScreen>.BaseHideoutAreaTransferItemsScreenController
    where TScreen : BaseHideoutAreaTransferItemsScreen<TController, TScreen>
{
    [Token(Token = "0x2000FD5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40062D1")]
        [FieldOffset(Offset = "0x0")]
        public TemplatedGridsView templatedGridsView;

        [Token(Token = "0x40062D2")]
        [FieldOffset(Offset = "0x0")]
        public AbstractHideoutAreaTransferItemsScreen<TController, TScreen> _003C_003E4__this;

        [Token(Token = "0x6006ABF")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABF token=0x6006ABF RVA=unavailable");
        }

        [Token(Token = "0x6006AC0")]
        internal void _003CUpdateAreaStashView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC0 token=0x6006AC0 RVA=unavailable");
        }
    }

    [Token(Token = "0x40062CB")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Transform _parent;

    [Token(Token = "0x40062CC")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private HandoverHideoutAreaStashItemsWindow _handoverItemsWindow;

    [Token(Token = "0x40062CD")]
    [FieldOffset(Offset = "0x0")]
    protected ContainedGridsView _containedGridsView;

    [Token(Token = "0x40062CE")]
    [FieldOffset(Offset = "0x0")]
    private WindowContext _handoverWindowContext;

    [Token(Token = "0x40062CF")]
    [FieldOffset(Offset = "0x0")]
    private bool _canAddToFavorites;

    [Token(Token = "0x40062D0")]
    [FieldOffset(Offset = "0x0")]
    private VirtualContainer _filteredContainer;

    [Token(Token = "0x1700105B")]
    protected override bool SetAsLastSiblingTabGroup
    {
        [Token(Token = "0x6006AB5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB5 token=0x6006AB5 RVA=unavailable"); }
    }

    [Token(Token = "0x6006AB6")]
    protected void Show(AreaData areaData, InventoryController controller, bool canAddToFavorites, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB6 token=0x6006AB6 RVA=unavailable");
    }

    [Token(Token = "0x6006AB7")]
    protected override void UpdateTabGroup(int selectedTabIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB7 token=0x6006AB7 RVA=unavailable");
    }

    [Token(Token = "0x6006AB8")]
    protected override void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB8 token=0x6006AB8 RVA=unavailable");
    }

    [Token(Token = "0x6006AB9")]
    private void OpenHandoverWindow(IContainer container, string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB9 token=0x6006AB9 RVA=unavailable");
    }

    [Token(Token = "0x6006ABA")]
    private void OnAllItemFilterHandler(string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABA token=0x6006ABA RVA=unavailable");
    }

    [Token(Token = "0x6006ABB")]
    private void DestroyPreviousGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABB token=0x6006ABB RVA=unavailable");
    }

    [Token(Token = "0x6006ABC")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABC token=0x6006ABC RVA=unavailable");
    }

    [Token(Token = "0x6006ABD")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABD token=0x6006ABD RVA=unavailable");
    }

    [Token(Token = "0x6006ABE")]
    protected AbstractHideoutAreaTransferItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ABE token=0x6006ABE RVA=unavailable");
    }
}
