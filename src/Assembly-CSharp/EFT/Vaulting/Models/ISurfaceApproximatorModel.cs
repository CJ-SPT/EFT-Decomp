// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200289F")]
public interface ISurfaceApproximatorModel
{
    [Token(Token = "0x1700263F")]
    float Tolerance
    {
        [Token(Token = "0x600FF42")]
        get;
    }

    [Token(Token = "0x600FF43")]
    List<VaultingPoint> Approximate(List<VaultingPoint> points);
}
