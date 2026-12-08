// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200009E")]
public interface ITODSky
{
    [Token(Token = "0x1700012F")]
    Light LightObject
    {
        [Token(Token = "0x60003B6")]
        get;
    }

    [Token(Token = "0x17000130")]
    TOD_CycleParameters Cycle
    {
        [Token(Token = "0x60003B7")]
        get;
    }

    [Token(Token = "0x17000131")]
    ITOD_Time CurrentTime
    {
        [Token(Token = "0x60003B8")]
        get;
    }

    [Token(Token = "0x17000132")]
    TOD_AtmosphereParameters Atmosphere
    {
        [Token(Token = "0x60003B9")]
        get;
    }

    [Token(Token = "0x17000133")]
    Vector3 SunDirection
    {
        [Token(Token = "0x60003BA")]
        get;
    }

    [Token(Token = "0x17000134")]
    float UpdateInterval
    {
        [Token(Token = "0x60003BB")]
        get;
        [Token(Token = "0x60003BC")]
        set;
    }

    [Token(Token = "0x17000135")]
    float SunVisibility
    {
        [Token(Token = "0x60003BD")]
        get;
    }

    [Token(Token = "0x17000136")]
    float ClearSky
    {
        [Token(Token = "0x60003BE")]
        get;
    }

    [Token(Token = "0x17000137")]
    bool IsDay
    {
        [Token(Token = "0x60003BF")]
        get;
    }

    [Token(Token = "0x60003C0")]
    Vector3 LightDirectionExtrapolated(float addTime);
}
