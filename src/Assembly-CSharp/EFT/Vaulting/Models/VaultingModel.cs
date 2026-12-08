// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028B4")]
public class VaultingModel : IVaultingModel, IVaultingModelDebug
{
    [Token(Token = "0x400E2C0")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRootTransform;

    [Token(Token = "0x400E2C1")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVaultingSettings _globalSettings;

    [Token(Token = "0x400E2C2")]
    [FieldOffset(Offset = "0x20")]
    private readonly IVaultingContext _vaultingContext;

    [Token(Token = "0x400E2C3")]
    [FieldOffset(Offset = "0x28")]
    private readonly GridPointsModel _gridPointsModel;

    [Token(Token = "0x400E2C4")]
    [FieldOffset(Offset = "0x30")]
    private readonly GridSettingsModel _gridSettingsModel;

    [Token(Token = "0x400E2C5")]
    [FieldOffset(Offset = "0x38")]
    private readonly VaultingRestrictionsModel _restrictionsModel;

    [Token(Token = "0x400E2C6")]
    [FieldOffset(Offset = "0x40")]
    private readonly VaultingStateModel _vaultingStateModel;

    [Token(Token = "0x400E2C7")]
    [FieldOffset(Offset = "0x48")]
    private readonly GridRootMoverModel _gridRootMoverModel;

    [Token(Token = "0x400E2C8")]
    [FieldOffset(Offset = "0x50")]
    private readonly ObstacleCalculatorModel _obstacleCalculatorModel;

    [Token(Token = "0x400E2C9")]
    [FieldOffset(Offset = "0x58")]
    private readonly AutomaticVaultingRestrictionsModel _automaticVaultingModel;

    [Token(Token = "0x400E2CA")]
    [FieldOffset(Offset = "0x60")]
    private readonly DouglasPeuckerSurfaceApproximator _approximatorModel;

    [Token(Token = "0x400E2CB")]
    [FieldOffset(Offset = "0x68")]
    private readonly WeightCalculatorModel _weightCalculatorModel;

    [Token(Token = "0x400E2CC")]
    [FieldOffset(Offset = "0x70")]
    private readonly StairsCalculatorModel _stairsCalculatorModel;

    [Token(Token = "0x400E2CD")]
    [FieldOffset(Offset = "0x78")]
    private readonly VaultingMovesModel _vaultingMovesModel;

    [Token(Token = "0x1700267D")]
    public IGridPointsModel GridPointsModel
    {
        [Token(Token = "0x600FFBE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFBE token=0x600FFBE RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700267E")]
    public IGridSettingsModel GridSettingsModel
    {
        [Token(Token = "0x600FFBF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFBF token=0x600FFBF RVA=0x78C440"); }
    }

    [Token(Token = "0x1700267F")]
    public IVaultingRestrictionsModel VaultingRestrictionsModel
    {
        [Token(Token = "0x600FFC0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC0 token=0x600FFC0 RVA=0x72C150"); }
    }

    [Token(Token = "0x17002680")]
    public IVaultingStateModel VaultingStateModel
    {
        [Token(Token = "0x600FFC1")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC1 token=0x600FFC1 RVA=0x7397A0"); }
    }

    [Token(Token = "0x17002681")]
    public IGridRootMoverModel GridRootMoverModel
    {
        [Token(Token = "0x600FFC2")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC2 token=0x600FFC2 RVA=0x718780"); }
    }

    [Token(Token = "0x17002682")]
    public IObstacleCalculatorModel ObstacleCalculatorModel
    {
        [Token(Token = "0x600FFC3")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC3 token=0x600FFC3 RVA=0x7226E0"); }
    }

    [Token(Token = "0x17002683")]
    public IAutomaticVaultingModel AutomaticVaultingModel
    {
        [Token(Token = "0x600FFC4")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC4 token=0x600FFC4 RVA=0x722750"); }
    }

    [Token(Token = "0x17002684")]
    public ISurfaceApproximatorModel SurfaceApproximatorModel
    {
        [Token(Token = "0x600FFC5")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC5 token=0x600FFC5 RVA=0x7227C0"); }
    }

    [Token(Token = "0x17002685")]
    public IVaulingMovesModel VaultingStatesModel
    {
        [Token(Token = "0x600FFC6")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC6 token=0x600FFC6 RVA=0x722900"); }
    }

    [Token(Token = "0x17002686")]
    public IWeightCalculatorModel WeightCalculatorModel
    {
        [Token(Token = "0x600FFC7")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC7 token=0x600FFC7 RVA=0x722830"); }
    }

    [Token(Token = "0x17002687")]
    public IStairsCalculator StairsCalculatorModel
    {
        [Token(Token = "0x600FFC8")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC8 token=0x600FFC8 RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x17002688")]
    public IGridPointsModelDebug GridPointsModelDebug
    {
        [Token(Token = "0x600FFC9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFC9 token=0x600FFC9 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17002689")]
    public IGridSettingsModelDebug GridSettingsModelDebug
    {
        [Token(Token = "0x600FFCA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCA token=0x600FFCA RVA=0x78C440"); }
    }

    [Token(Token = "0x1700268A")]
    public IVaultingRestrictionsModelDebug VaultingRestrictionsModelDebug
    {
        [Token(Token = "0x600FFCB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCB token=0x600FFCB RVA=0x72C150"); }
    }

    [Token(Token = "0x1700268B")]
    public IVaultingStateModelDebug VaultingStateModelDebug
    {
        [Token(Token = "0x600FFCC")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCC token=0x600FFCC RVA=0x7397A0"); }
    }

    [Token(Token = "0x1700268C")]
    public IGridRootMoverModelDebug GridRootModelDebug
    {
        [Token(Token = "0x600FFCD")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCD token=0x600FFCD RVA=0x718780"); }
    }

    [Token(Token = "0x1700268D")]
    public IObstacleCalculatorModelDebug ObstacleCalculatorModelDebug
    {
        [Token(Token = "0x600FFCE")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCE token=0x600FFCE RVA=0x7226E0"); }
    }

    [Token(Token = "0x1700268E")]
    public IAutomaticVaultingModelDebug AutomaticVaultingModelDebug
    {
        [Token(Token = "0x600FFCF")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFCF token=0x600FFCF RVA=0x722750"); }
    }

    [Token(Token = "0x1700268F")]
    public ISurfaceApproximatorModelDebug SurfaceApproximatorModelDebug
    {
        [Token(Token = "0x600FFD0")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFD0 token=0x600FFD0 RVA=0x7227C0"); }
    }

    [Token(Token = "0x17002690")]
    public IWeightCalculatorModelDebug WeightCalculatorModelDebug
    {
        [Token(Token = "0x600FFD1")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFD1 token=0x600FFD1 RVA=0x722830"); }
    }

    [Token(Token = "0x600FFBD")]
    [Address(RVA = "0xEBEAD0", Offset = "0xEBD4D0", VA = "0x180EBEAD0")]
    public VaultingModel(IVaultingSettings vaultingGlobalSettings, IVaultingContext vaultingContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFBD token=0x600FFBD RVA=0xEBEAD0");
    }

    [Token(Token = "0x600FFD2")]
    [Address(RVA = "0xEBF6B0", Offset = "0xEBE0B0", VA = "0x180EBF6B0")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFD2 token=0x600FFD2 RVA=0xEBF6B0");
    }
}
