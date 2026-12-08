// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002746")]
public class WeatherNode
{
    [Token(Token = "0x400DB9D")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Vector2[] WindDirections;

    [Token(Token = "0x400DB9E")]
    [FieldOffset(Offset = "0x10")]
    public long Time;

    [Token(Token = "0x400DB9F")]
    [FieldOffset(Offset = "0x18")]
    public float Cloudness;

    [Token(Token = "0x400DBA0")]
    [FieldOffset(Offset = "0x1C")]
    public float Wind;

    [Token(Token = "0x400DBA1")]
    [FieldOffset(Offset = "0x20")]
    public int WindDirection;

    [Token(Token = "0x400DBA2")]
    [FieldOffset(Offset = "0x24")]
    public float Turbulence;

    [Token(Token = "0x400DBA3")]
    [FieldOffset(Offset = "0x28")]
    public float Rain;

    [Token(Token = "0x400DBA4")]
    [FieldOffset(Offset = "0x2C")]
    public float RainRandomness;

    [Token(Token = "0x400DBA5")]
    [FieldOffset(Offset = "0x30")]
    public float ScaterringFogDensity;

    [Token(Token = "0x400DBA6")]
    [FieldOffset(Offset = "0x34")]
    public float ScaterringFogHeight;

    [Token(Token = "0x400DBA7")]
    [FieldOffset(Offset = "0x38")]
    public float GlobalFogDensity;

    [Token(Token = "0x400DBA8")]
    [FieldOffset(Offset = "0x3C")]
    public float GlobalFogHeight;

    [Token(Token = "0x400DBA9")]
    [FieldOffset(Offset = "0x40")]
    public float Temperature;

    [Token(Token = "0x400DBAA")]
    [FieldOffset(Offset = "0x44")]
    public float AtmospherePressure;

    [Token(Token = "0x400DBAB")]
    [FieldOffset(Offset = "0x48")]
    public Vector2 MainWindPosition;

    [Token(Token = "0x400DBAC")]
    [FieldOffset(Offset = "0x50")]
    public Vector2 MainWindDirection;

    [Token(Token = "0x400DBAD")]
    [FieldOffset(Offset = "0x58")]
    public Vector2 TopWindPosition;

    [Token(Token = "0x400DBAE")]
    [FieldOffset(Offset = "0x60")]
    public Vector2 TopWindDirection;

    [Token(Token = "0x400DBAF")]
    [FieldOffset(Offset = "0x68")]
    public float LyingWater;

    [Token(Token = "0x600F511")]
    [Address(RVA = "0xE14810", Offset = "0xE13210", VA = "0x180E14810")]
    public static WeatherNode CreateDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F511 token=0x600F511 RVA=0xE14810");
    }

    [Token(Token = "0x600F512")]
    [Address(RVA = "0xE14940", Offset = "0xE13340", VA = "0x180E14940")]
    public EWeatherType GetWeatherTypeByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F512 token=0x600F512 RVA=0xE14940");
    }

    [Token(Token = "0x600F513")]
    [Address(RVA = "0xE14C00", Offset = "0xE13600", VA = "0x180E14C00")]
    public static WeatherNode[] GetFineTestWeatherNodes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F513 token=0x600F513 RVA=0xE14C00");
    }

    [Token(Token = "0x600F514")]
    [Address(RVA = "0xE14F20", Offset = "0xE13920", VA = "0x180E14F20")]
    public static WeatherNode[] GetRandomTestWeatherNodes(int nodeDurationSeconds = 600, int nodeCount = 12)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F514 token=0x600F514 RVA=0xE14F20");
    }

    [Token(Token = "0x600F515")]
    [Address(RVA = "0xE15170", Offset = "0xE13B70", VA = "0x180E15170")]
    private static WeatherNode GetRandomWeatherNode(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F515 token=0x600F515 RVA=0xE15170");
    }

    [Token(Token = "0x600F516")]
    [Address(RVA = "0xE15530", Offset = "0xE13F30", VA = "0x180E15530")]
    private static WeatherNode GetFineWeatherNode(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F516 token=0x600F516 RVA=0xE15530");
    }

    [Token(Token = "0x600F517")]
    [Address(RVA = "0xE15630", Offset = "0xE14030", VA = "0x180E15630")]
    private static WeatherNode GetTestWeatherNode(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F517 token=0x600F517 RVA=0xE15630");
    }

    [Token(Token = "0x600F518")]
    [Address(RVA = "0xE15730", Offset = "0xE14130", VA = "0x180E15730")]
    public static WeatherNode GetHalloweenWeatherNode(int secDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F518 token=0x600F518 RVA=0xE15730");
    }

    [Token(Token = "0x600F519")]
    [Address(RVA = "0xE158B0", Offset = "0xE142B0", VA = "0x180E158B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F519 token=0x600F519 RVA=0xE158B0");
    }

    [Token(Token = "0x600F51A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeatherNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51A token=0x600F51A RVA=0x6C2000");
    }

    [Token(Token = "0x600F51B")]
    [Address(RVA = "0xE15EC0", Offset = "0xE148C0", VA = "0x180E15EC0")]
    static WeatherNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F51B token=0x600F51B RVA=0xE15EC0");
    }
}
