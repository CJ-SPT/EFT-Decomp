// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Debug.Controller.PageControllers;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;
using Il2CppDummyDll;

namespace EFT.Vaulting.Debug.Controller;

[Token(Token = "0x2002881")]
public class PageController
{
    [Token(Token = "0x400E219")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _pageViewer;

    [Token(Token = "0x400E21A")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaultingModelDebug _vaultingModel;

    [Token(Token = "0x400E21B")]
    [FieldOffset(Offset = "0x20")]
    private readonly VaultingController _vaultingController;

    [Token(Token = "0x400E21C")]
    [FieldOffset(Offset = "0x28")]
    private StartPageController _startPageController;

    [Token(Token = "0x400E21D")]
    [FieldOffset(Offset = "0x30")]
    private GridOptionsPageController _gridOptionsController;

    [Token(Token = "0x400E21E")]
    [FieldOffset(Offset = "0x38")]
    private VaultingRestrictionsPageController _heightRestrictionsController;

    [Token(Token = "0x400E21F")]
    [FieldOffset(Offset = "0x40")]
    private MainInfoPageController _mainInfoPageController;

    [Token(Token = "0x400E220")]
    [FieldOffset(Offset = "0x48")]
    private DiscreteSurfacePageController _discreteSurfacePageController;

    [Token(Token = "0x400E221")]
    [FieldOffset(Offset = "0x50")]
    private AutomaticVaultingPageController _automaticVaultingPageController;

    [Token(Token = "0x400E222")]
    [FieldOffset(Offset = "0x58")]
    private ApproximationPageController _approximationVaultingPageController;

    [Token(Token = "0x600FDEE")]
    [Address(RVA = "0xEB20D0", Offset = "0xEB0AD0", VA = "0x180EB20D0")]
    public PageController(PageViewer pageView, IVaultingModelDebug model, VaultingController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FDEE token=0x600FDEE RVA=0xEB20D0");
    }

    [Token(Token = "0x600FDEF")]
    [Address(RVA = "0xEB2270", Offset = "0xEB0C70", VA = "0x180EB2270", Slot = "1")]
    ~PageController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FDEF token=0x600FDEF RVA=0xEB2270");
    }

    [Token(Token = "0x600FDF0")]
    [Address(RVA = "0xEB22D0", Offset = "0xEB0CD0", VA = "0x180EB22D0")]
    private void InitializePageControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FDF0 token=0x600FDF0 RVA=0xEB22D0");
    }

    [Token(Token = "0x600FDF1")]
    [Address(RVA = "0xEB2B10", Offset = "0xEB1510", VA = "0x180EB2B10")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FDF1 token=0x600FDF1 RVA=0xEB2B10");
    }

    [Token(Token = "0x600FDF2")]
    [Address(RVA = "0xEB3730", Offset = "0xEB2130", VA = "0x180EB3730")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FDF2 token=0x600FDF2 RVA=0xEB3730");
    }
}
