// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x2002896")]
public interface IGridRootMoverTransferModel
{
    [Token(Token = "0x1700260C")]
    float GridOffsetX
    {
        [Token(Token = "0x600FEE1")]
        get;
        [Token(Token = "0x600FEE2")]
        set;
    }

    [Token(Token = "0x1700260D")]
    float GridOffsetY
    {
        [Token(Token = "0x600FEE3")]
        get;
        [Token(Token = "0x600FEE4")]
        set;
    }

    [Token(Token = "0x1700260E")]
    float GridOffsetZ
    {
        [Token(Token = "0x600FEE5")]
        get;
        [Token(Token = "0x600FEE6")]
        set;
    }

    [Token(Token = "0x1700260F")]
    float CurrentVelocity
    {
        [Token(Token = "0x600FEE7")]
        get;
        [Token(Token = "0x600FEE8")]
        set;
    }

    [Token(Token = "0x17002610")]
    float OffsetFactor
    {
        [Token(Token = "0x600FEE9")]
        get;
        [Token(Token = "0x600FEEA")]
        set;
    }

    [Token(Token = "0x17002611")]
    Vector3 ForwardProjection
    {
        [Token(Token = "0x600FEEB")]
        get;
        [Token(Token = "0x600FEEC")]
        set;
    }

    [Token(Token = "0x17002612")]
    Vector3 PlayerRealForward
    {
        [Token(Token = "0x600FEED")]
        get;
        [Token(Token = "0x600FEEE")]
        set;
    }
}
