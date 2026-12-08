// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028B2")]
public interface IWeightCalculatorModel
{
    [Token(Token = "0x1700267B")]
    VaultingPoint MaxWeightPoint
    {
        [Token(Token = "0x600FFBA")]
        get;
    }

    [Token(Token = "0x600FFBB")]
    void CalculateWeights(List<VaultingPoint> hits);
}
