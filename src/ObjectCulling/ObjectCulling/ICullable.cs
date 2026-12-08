// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace ObjectCulling;

[Token(Token = "0x2000009")]
public interface ICullable
{
    [Token(Token = "0x1700000F")]
    Vector3 Position
    {
        [Token(Token = "0x6000038")]
        get;
    }

    [Token(Token = "0x17000010")]
    float Radius
    {
        [Token(Token = "0x6000039")]
        get;
    }

    [Token(Token = "0x17000011")]
    float CullDistanceSqr
    {
        [Token(Token = "0x600003A")]
        get;
    }

    [Token(Token = "0x17000012")]
    bool CullByDistanceOnly
    {
        [Token(Token = "0x600003B")]
        get;
    }

    [Token(Token = "0x17000013")]
    bool IsAutocullVisible
    {
        [Token(Token = "0x600003C")]
        get;
    }

    [Token(Token = "0x17000014")]
    bool IsDynamic
    {
        [Token(Token = "0x600003D")]
        get;
    }

    [Token(Token = "0x600003E")]
    void SetVisibility(bool isVisible);

    [Token(Token = "0x600003F")]
    void CustomUpdate();
}
