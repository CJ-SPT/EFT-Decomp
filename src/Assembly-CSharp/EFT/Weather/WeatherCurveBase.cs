// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x2002739")]
public abstract class WeatherCurveBase : IWeatherCurve
{
    [Token(Token = "0x400DB54")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private long StartTime__BackingField;

    [Token(Token = "0x400DB55")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private long FinishTime__BackingField;

    [Token(Token = "0x400DB56")]
    [FieldOffset(Offset = "0x20")]
    protected AnimationCurve windXCurve;

    [Token(Token = "0x400DB57")]
    [FieldOffset(Offset = "0x28")]
    protected AnimationCurve windYCurve;

    [Token(Token = "0x400DB58")]
    [FieldOffset(Offset = "0x30")]
    protected AnimationCurve topWindXCurve;

    [Token(Token = "0x400DB59")]
    [FieldOffset(Offset = "0x38")]
    protected AnimationCurve topWindYCurve;

    [Token(Token = "0x400DB5A")]
    [FieldOffset(Offset = "0x40")]
    protected AnimationCurve rainCurve;

    [Token(Token = "0x400DB5B")]
    [FieldOffset(Offset = "0x48")]
    protected AnimationCurve cloudinessCurve;

    [Token(Token = "0x400DB5C")]
    [FieldOffset(Offset = "0x50")]
    protected AnimationCurve fogCurve;

    [Token(Token = "0x400DB5D")]
    [FieldOffset(Offset = "0x58")]
    protected AnimationCurve temperatureCurve;

    [Token(Token = "0x400DB5E")]
    protected const float MAX_WIND_DERIVATIVE = 1.0416667E-10f;

    [Token(Token = "0x17002357")]
    public long StartTime
    {
        [Token(Token = "0x600F4E0")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E0 token=0x600F4E0 RVA=0x747140"); }
        [Token(Token = "0x600F4E1")]
        [Address(RVA = "0xE10590", Offset = "0xE0EF90", VA = "0x180E10590")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E1 token=0x600F4E1 RVA=0xE10590"); }
    }

    [Token(Token = "0x17002358")]
    public long FinishTime
    {
        [Token(Token = "0x600F4E2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E2 token=0x600F4E2 RVA=0x765DD0"); }
        [Token(Token = "0x600F4E3")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E3 token=0x600F4E3 RVA=0xE105A0"); }
    }

    [Token(Token = "0x17002359")]
    public Vector2 Wind
    {
        [Token(Token = "0x600F4E4")]
        [Address(RVA = "0xE105B0", Offset = "0xE0EFB0", VA = "0x180E105B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E4 token=0x600F4E4 RVA=0xE105B0"); }
    }

    [Token(Token = "0x1700235A")]
    public Vector2 TopWind
    {
        [Token(Token = "0x600F4E5")]
        [Address(RVA = "0xE10740", Offset = "0xE0F140", VA = "0x180E10740", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E5 token=0x600F4E5 RVA=0xE10740"); }
    }

    [Token(Token = "0x1700235B")]
    public float Rain
    {
        [Token(Token = "0x600F4E6")]
        [Address(RVA = "0xE108D0", Offset = "0xE0F2D0", VA = "0x180E108D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E6 token=0x600F4E6 RVA=0xE108D0"); }
    }

    [Token(Token = "0x1700235C")]
    public float Cloudiness
    {
        [Token(Token = "0x600F4E7")]
        [Address(RVA = "0xE109C0", Offset = "0xE0F3C0", VA = "0x180E109C0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E7 token=0x600F4E7 RVA=0xE109C0"); }
    }

    [Token(Token = "0x1700235D")]
    public float Fog
    {
        [Token(Token = "0x600F4E8")]
        [Address(RVA = "0xE10A90", Offset = "0xE0F490", VA = "0x180E10A90", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E8 token=0x600F4E8 RVA=0xE10A90"); }
    }

    [Token(Token = "0x1700235E")]
    public float Temperature
    {
        [Token(Token = "0x600F4E9")]
        [Address(RVA = "0xE10B80", Offset = "0xE0F580", VA = "0x180E10B80", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4E9 token=0x600F4E9 RVA=0xE10B80"); }
    }

    [Token(Token = "0x1700235F")]
    public float LightningThunderProbability
    {
        [Token(Token = "0x600F4EA")]
        [Address(RVA = "0xE10C50", Offset = "0xE0F650", VA = "0x180E10C50", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4EA token=0x600F4EA RVA=0xE10C50"); }
    }

    [Token(Token = "0x17002360")]
    public float CurrentNormalizedTimeValue
    {
        [Token(Token = "0x600F4EB")]
        [Address(RVA = "0xE10D50", Offset = "0xE0F750", VA = "0x180E10D50", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4EB token=0x600F4EB RVA=0xE10D50"); }
    }

    [Token(Token = "0x17002361")]
    protected float CurrentNormalizedTime
    {
        [Token(Token = "0x600F4EC")]
        [Address(RVA = "0xE10D50", Offset = "0xE0F750", VA = "0x180E10D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4EC token=0x600F4EC RVA=0xE10D50"); }
    }

    [Token(Token = "0x17002362")]
    protected long NowTimeSec
    {
        [Token(Token = "0x600F4ED")]
        [Address(RVA = "0xE10DA0", Offset = "0xE0F7A0", VA = "0x180E10DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4ED token=0x600F4ED RVA=0xE10DA0"); }
    }

    [Token(Token = "0x17002363")]
    protected double DurationWeather
    {
        [Token(Token = "0x600F4EE")]
        [Address(RVA = "0xE10DB0", Offset = "0xE0F7B0", VA = "0x180E10DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4EE token=0x600F4EE RVA=0xE10DB0"); }
    }

    [Token(Token = "0x600F4EF")]
    [Address(RVA = "0xE10DD0", Offset = "0xE0F7D0", VA = "0x180E10DD0")]
    public static void SetCurveConstant(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4EF token=0x600F4EF RVA=0xE10DD0");
    }

    [Token(Token = "0x600F4F0")]
    [Address(RVA = "0xE110A0", Offset = "0xE0FAA0", VA = "0x180E110A0")]
    public static void SetCurveLinear(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F0 token=0x600F4F0 RVA=0xE110A0");
    }

    [Token(Token = "0x600F4F1")]
    [Address(RVA = "0xE113E0", Offset = "0xE0FDE0", VA = "0x180E113E0")]
    private long NowTimeSecImpl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F1 token=0x600F4F1 RVA=0xE113E0");
    }

    [Token(Token = "0x600F4F2")]
    [Address(RVA = "0xE10A90", Offset = "0xE0F490", VA = "0x180E10A90")]
    private float SampleFog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F2 token=0x600F4F2 RVA=0xE10A90");
    }

    [Token(Token = "0x600F4F3")]
    [Address(RVA = "0xE11620", Offset = "0xE10020", VA = "0x180E11620")]
    public void SetHalloweenWind(int secDuration, int windDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F3 token=0x600F4F3 RVA=0xE11620");
    }

    [Token(Token = "0x600F4F4")]
    [Address(RVA = "0xE11B00", Offset = "0xE10500", VA = "0x180E11B00")]
    private void AddWindNode(long time, float windVal, int windDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F4 token=0x600F4F4 RVA=0xE11B00");
    }

    [Token(Token = "0x600F4F5")]
    [Address(RVA = "0xE11CE0", Offset = "0xE106E0", VA = "0x180E11CE0")]
    protected void SetWrapMode(WrapMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F5 token=0x600F4F5 RVA=0xE11CE0");
    }

    [Token(Token = "0x600F4F6")]
    [Address(RVA = "0xE12050", Offset = "0xE10A50", VA = "0x180E12050")]
    protected void ConvertNodes(WeatherNode[] _nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F6 token=0x600F4F6 RVA=0xE12050");
    }

    [Token(Token = "0x600F4F7")]
    [Address(RVA = "0xE127E0", Offset = "0xE111E0", VA = "0x180E127E0")]
    private void LinearizeCurve(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F7 token=0x600F4F7 RVA=0xE127E0");
    }

    [Token(Token = "0x600F4F8")]
    [Address(RVA = "0xE12B30", Offset = "0xE11530", VA = "0x180E12B30")]
    private float GetLyingWater(
        float lyingWater,
        float rainA,
        float rainB,
        float temperatureA,
        float temperatureB,
        float transitionLength,
        float t = 1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F8 token=0x600F4F8 RVA=0xE12B30");
    }

    [Token(Token = "0x600F4F9")]
    [Address(RVA = "0xE12D70", Offset = "0xE11770", VA = "0x180E12D70")]
    private float Integral(float a, float b, float tl, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4F9 token=0x600F4F9 RVA=0xE12D70");
    }

    [Token(Token = "0x600F4FA")]
    [Address(RVA = "0xE12DC0", Offset = "0xE117C0", VA = "0x180E12DC0")]
    protected WeatherCurveBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4FA token=0x600F4FA RVA=0xE12DC0");
    }
}
