// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x2002747")]
public sealed class WeatherSerializer : ISerializer<WeatherNode>
{
    [Token(Token = "0x400DBB0")]
    [FieldOffset(Offset = "0x10")]
    public string time;

    [Token(Token = "0x400DBB1")]
    [FieldOffset(Offset = "0x18")]
    public float cloud;

    [Token(Token = "0x400DBB2")]
    [FieldOffset(Offset = "0x1C")]
    public float wind_speed;

    [Token(Token = "0x400DBB3")]
    [FieldOffset(Offset = "0x20")]
    public int wind_direction;

    [Token(Token = "0x400DBB4")]
    [FieldOffset(Offset = "0x24")]
    public float wind_gustiness;

    [Token(Token = "0x400DBB5")]
    [FieldOffset(Offset = "0x28")]
    public float rain;

    [Token(Token = "0x400DBB6")]
    [FieldOffset(Offset = "0x2C")]
    public float rain_intensity;

    [Token(Token = "0x400DBB7")]
    [FieldOffset(Offset = "0x30")]
    public float fog;

    [Token(Token = "0x400DBB8")]
    [FieldOffset(Offset = "0x34")]
    public float fogHeight;

    [Token(Token = "0x400DBB9")]
    [FieldOffset(Offset = "0x38")]
    public float temp;

    [Token(Token = "0x400DBBA")]
    [FieldOffset(Offset = "0x3C")]
    public float pressure;

    [Token(Token = "0x400DBBB")]
    [FieldOffset(Offset = "0x40")]
    public float MainWindPositionX;

    [Token(Token = "0x400DBBC")]
    [FieldOffset(Offset = "0x44")]
    public float MainWindPositionY;

    [Token(Token = "0x400DBBD")]
    [FieldOffset(Offset = "0x48")]
    public float MainWindDirectionX;

    [Token(Token = "0x400DBBE")]
    [FieldOffset(Offset = "0x4C")]
    public float MainWindDirectionY;

    [Token(Token = "0x400DBBF")]
    [FieldOffset(Offset = "0x50")]
    public float TopWindPositionX;

    [Token(Token = "0x400DBC0")]
    [FieldOffset(Offset = "0x54")]
    public float TopWindPositionY;

    [Token(Token = "0x400DBC1")]
    [FieldOffset(Offset = "0x58")]
    public float TopWindDirectionX;

    [Token(Token = "0x400DBC2")]
    [FieldOffset(Offset = "0x5C")]
    public float TopWindDirectionY;

    [Token(Token = "0x400DBC3")]
    [FieldOffset(Offset = "0x60")]
    public float LyingWater;

    [Token(Token = "0x600F51C")]
    [Address(RVA = "0xE16210", Offset = "0xE14C10", VA = "0x180E16210", Slot = "4")]
    public WeatherNode Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51C token=0x600F51C RVA=0xE16210");
    }

    [Token(Token = "0x600F51D")]
    [Address(RVA = "0xE16550", Offset = "0xE14F50", VA = "0x180E16550", Slot = "5")]
    public object Serialize(WeatherNode t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51D token=0x600F51D RVA=0xE16550");
    }

    [Token(Token = "0x600F51E")]
    [Address(RVA = "0xE16760", Offset = "0xE15160", VA = "0x180E16760", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51E token=0x600F51E RVA=0xE16760");
    }

    [Token(Token = "0x600F51F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeatherSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51F token=0x600F51F RVA=0x6C2000");
    }
}
