// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Animations;

[Token(Token = "0x20029A5")]
public class AnimValProcessor
{
    [Token(Token = "0x400E651")]
    [FieldOffset(Offset = "0x10")]
    public AnimVal Values;

    [Token(Token = "0x400E652")]
    [FieldOffset(Offset = "0x18")]
    private float _intensity;

    [Token(Token = "0x400E653")]
    [FieldOffset(Offset = "0x1C")]
    public float _frequency;

    [Token(Token = "0x400E654")]
    [FieldOffset(Offset = "0x20")]
    public float _time;

    [Token(Token = "0x400E655")]
    [FieldOffset(Offset = "0x28")]
    public ValProcessor[] Processors;

    [Token(Token = "0x6010387")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AnimValProcessor(AnimVal values)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010387 token=0x6010387 RVA=0x700780");
    }

    [Token(Token = "0x6010388")]
    [Address(RVA = "0xF02760", Offset = "0xF01160", VA = "0x180F02760")]
    public void SetupParentValues(float parentIntensity, float parentFrequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010388 token=0x6010388 RVA=0xF02760");
    }

    [Token(Token = "0x6010389")]
    [Address(RVA = "0xF02770", Offset = "0xF01170", VA = "0x180F02770")]
    public void Initialize(
        Spring rootRotation,
        Spring handsPosition,
        Spring handsRotation,
        float parentIntensity = 1f,
        float parentFrequency = 1f,
        bool isHeadbobbing = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010389 token=0x6010389 RVA=0xF02770");
    }

    [Token(Token = "0x601038A")]
    [Address(RVA = "0xF02BA0", Offset = "0xF015A0", VA = "0x180F02BA0")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038A token=0x601038A RVA=0xF02BA0");
    }

    [Token(Token = "0x601038B")]
    [Address(RVA = "0xF02D10", Offset = "0xF01710", VA = "0x180F02D10")]
    public void ProcessAtTime(float time, float intensity = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038B token=0x601038B RVA=0xF02D10");
    }

    [Token(Token = "0x601038C")]
    [Address(RVA = "0xF02F40", Offset = "0xF01940", VA = "0x180F02F40")]
    public void ProcessRaw(float deltaTime, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038C token=0x601038C RVA=0xF02F40");
    }

    [Token(Token = "0x601038D")]
    [Address(RVA = "0xC10160", Offset = "0xC0EB60", VA = "0x180C10160")]
    internal void ResetTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038D token=0x601038D RVA=0xC10160");
    }
}
