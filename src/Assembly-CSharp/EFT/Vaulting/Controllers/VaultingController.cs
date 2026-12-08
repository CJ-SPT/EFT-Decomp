// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Models;
using EFT.Vaulting.Views;
using Il2CppDummyDll;

namespace EFT.Vaulting.Controllers;

[Token(Token = "0x20028BD")]
public class VaultingController
{
    [Token(Token = "0x400E2D7")]
    [FieldOffset(Offset = "0x10")]
    private readonly IVaultingView _view;

    [Token(Token = "0x400E2D8")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaultingModel _model;

    [Token(Token = "0x400E2D9")]
    [FieldOffset(Offset = "0x20")]
    private GridPointsController _gridCalculatorController;

    [Token(Token = "0x400E2DA")]
    [FieldOffset(Offset = "0x28")]
    private VaultingStateController _vaultingStateController;

    [Token(Token = "0x400E2DB")]
    [FieldOffset(Offset = "0x30")]
    private GridMoverController _gridMoverController;

    [Token(Token = "0x400E2DC")]
    [FieldOffset(Offset = "0x38")]
    private GridSurfaceCalculatorController _gridSurfaceCalculatorController;

    [Token(Token = "0x400E2DD")]
    [FieldOffset(Offset = "0x40")]
    private HitPointsApproximatorController _approximatorController;

    [Token(Token = "0x400E2DE")]
    [FieldOffset(Offset = "0x48")]
    private WeightCalculatorController _weightCalculatorController;

    [Token(Token = "0x170026A5")]
    public GridPointsController GridPointsController
    {
        [Token(Token = "0x600FFF3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FFF3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gridCalculatorController;
        }
    }

    [Token(Token = "0x600FFF4")]
    [Address(RVA = "0xEC0200", Offset = "0xEBEC00", VA = "0x180EC0200")]
    public VaultingController(IVaultingModel model, IVaultingView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFF4 token=0x600FFF4 RVA=0xEC0200");
    }

    [Token(Token = "0x600FFF5")]
    [Address(RVA = "0xEC02C0", Offset = "0xEBECC0", VA = "0x180EC02C0")]
    public void Tick(VaultingTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFF5 token=0x600FFF5 RVA=0xEC02C0");
    }

    [Token(Token = "0x600FFF6")]
    [Address(RVA = "0xEC0500", Offset = "0xEBEF00", VA = "0x180EC0500")]
    private void InitializeSubcontrollers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFF6 token=0x600FFF6 RVA=0xEC0500");
    }
}
