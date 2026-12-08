// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB1")]
public interface IAdjustableOpticData
{
    [Token(Token = "0x17002BBE")]
    bool IsAdjustableOptic
    {
        [Token(Token = "0x6011A07")]
        get;
    }

    [Token(Token = "0x17002BBF")]
    Vector3 MinMaxFov
    {
        [Token(Token = "0x6011A08")]
        get;
    }

    [Token(Token = "0x17002BC0")]
    float ZoomSensitivity
    {
        [Token(Token = "0x6011A09")]
        get;
    }

    [Token(Token = "0x17002BC1")]
    float AdjustableOpticSensitivity
    {
        [Token(Token = "0x6011A0A")]
        get;
    }

    [Token(Token = "0x17002BC2")]
    float AdjustableOpticSensitivityMax
    {
        [Token(Token = "0x6011A0B")]
        get;
    }
}
