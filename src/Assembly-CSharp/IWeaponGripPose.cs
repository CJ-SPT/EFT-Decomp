// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000869")]
public interface IWeaponGripPose
{
    [Token(Token = "0x17000995")]
    Quaternion this[int index]
    {
        [Token(Token = "0x6003BA9")]
        get;
        [Token(Token = "0x6003BAA")]
        set;
    }

    [Token(Token = "0x17000996")]
    bool IsAlternative
    {
        [Token(Token = "0x6003BAB")]
        get;
    }

    [Token(Token = "0x17000997")]
    bool IsCached
    {
        [Token(Token = "0x6003BAC")]
        get;
    }

    [Token(Token = "0x17000998")]
    Vector3 Position
    {
        [Token(Token = "0x6003BAD")]
        get;
    }

    [Token(Token = "0x17000999")]
    Quaternion Rotation
    {
        [Token(Token = "0x6003BAE")]
        get;
    }
}
