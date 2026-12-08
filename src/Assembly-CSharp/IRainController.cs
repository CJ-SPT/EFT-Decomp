// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A49")]
public interface IRainController
{
    [Token(Token = "0x17000B62")]
    float Wetting
    {
        [Token(Token = "0x60048F9")]
        get;
    }

    [Token(Token = "0x60048FA")]
    void ControlRain(in Vector3 rainDirection, float rain, float layingWater, float cloudiness, float hour);

    [Token(Token = "0x60048FB")]
    void SetWetting(float wetting, float fogginess, Vector2 mainWind, float t01);

    [Token(Token = "0x60048FC")]
    void SetDebugRain(bool b);

    [Token(Token = "0x60048FD")]
    void DisableEffect();
}
