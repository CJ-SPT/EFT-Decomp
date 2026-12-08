// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028AF")]
public interface IVaultingStateModel
{
    [Token(Token = "0x17002675")]
    float? AverageHeight
    {
        [Token(Token = "0x600FFAD")]
        get;
    }

    [Token(Token = "0x17002676")]
    float? AverageLength
    {
        [Token(Token = "0x600FFAE")]
        get;
    }

    [Token(Token = "0x17002677")]
    float? AverageDistance
    {
        [Token(Token = "0x600FFAF")]
        get;
    }

    [Token(Token = "0x17002678")]
    Vector3? CurrentMotion
    {
        [Token(Token = "0x600FFB0")]
        get;
        [Token(Token = "0x600FFB1")]
        set;
    }

    [Token(Token = "0x17002679")]
    float VerticalOffset
    {
        [Token(Token = "0x600FFB2")]
        get;
        [Token(Token = "0x600FFB3")]
        set;
    }

    [Token(Token = "0x600FFB4")]
    void CalculateParameters(VaultingStateDataTransferModel data);
}
