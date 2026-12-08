// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A0")]
public interface ISurfaceApproximatorModelDebug
{
    [Token(Token = "0x17002640")]
    float Tolerance
    {
        [Token(Token = "0x600FF44")]
        get;
        [Token(Token = "0x600FF45")]
        set;
    }

    [Token(Token = "0x17002641")]
    List<VaultingPoint> ResultPoints
    {
        [Token(Token = "0x600FF46")]
        get;
    }

    [Token(Token = "0x600FF47")]
    List<VaultingPoint> Approximate(List<VaultingPoint> points);
}
