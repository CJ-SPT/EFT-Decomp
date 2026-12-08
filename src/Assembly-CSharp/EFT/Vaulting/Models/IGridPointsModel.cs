// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A2")]
public interface IGridPointsModel
{
    [Token(Token = "0x17002648")]
    List<VaultingPoint> ForwardWorldHitPoints
    {
        [Token(Token = "0x600FF5B")]
        get;
    }

    [Token(Token = "0x17002649")]
    List<VaultingPoint> VerticalWorldHitPoints
    {
        [Token(Token = "0x600FF5C")]
        get;
    }

    [Token(Token = "0x1700264A")]
    List<VaultingPoint> AllWorldHitPoints
    {
        [Token(Token = "0x600FF5D")]
        get;
    }

    [Token(Token = "0x600FF5E")]
    void RecalculateGrid(IGridSettingsDataTransferModel data);

    [Token(Token = "0x600FF5F")]
    void CalculateHitPoints();
}
