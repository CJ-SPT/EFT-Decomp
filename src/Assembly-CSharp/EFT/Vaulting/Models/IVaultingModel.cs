// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028B5")]
public interface IVaultingModel
{
    [Token(Token = "0x17002691")]
    IGridPointsModel GridPointsModel
    {
        [Token(Token = "0x600FFD3")]
        get;
    }

    [Token(Token = "0x17002692")]
    IGridSettingsModel GridSettingsModel
    {
        [Token(Token = "0x600FFD4")]
        get;
    }

    [Token(Token = "0x17002693")]
    IVaultingRestrictionsModel VaultingRestrictionsModel
    {
        [Token(Token = "0x600FFD5")]
        get;
    }

    [Token(Token = "0x17002694")]
    IVaultingStateModel VaultingStateModel
    {
        [Token(Token = "0x600FFD6")]
        get;
    }

    [Token(Token = "0x17002695")]
    IGridRootMoverModel GridRootMoverModel
    {
        [Token(Token = "0x600FFD7")]
        get;
    }

    [Token(Token = "0x17002696")]
    IObstacleCalculatorModel ObstacleCalculatorModel
    {
        [Token(Token = "0x600FFD8")]
        get;
    }

    [Token(Token = "0x17002697")]
    IAutomaticVaultingModel AutomaticVaultingModel
    {
        [Token(Token = "0x600FFD9")]
        get;
    }

    [Token(Token = "0x17002698")]
    ISurfaceApproximatorModel SurfaceApproximatorModel
    {
        [Token(Token = "0x600FFDA")]
        get;
    }

    [Token(Token = "0x17002699")]
    IVaulingMovesModel VaultingStatesModel
    {
        [Token(Token = "0x600FFDB")]
        get;
    }

    [Token(Token = "0x1700269A")]
    IWeightCalculatorModel WeightCalculatorModel
    {
        [Token(Token = "0x600FFDC")]
        get;
    }

    [Token(Token = "0x1700269B")]
    IStairsCalculator StairsCalculatorModel
    {
        [Token(Token = "0x600FFDD")]
        get;
    }
}
