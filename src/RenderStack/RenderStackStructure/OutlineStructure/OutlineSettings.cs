// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.OutlineStructure;

[Serializable]
[Token(Token = "0x20001B6")]
public struct OutlineSettings
{
    [Token(Token = "0x4000D35")]
    [FieldOffset(Offset = "0x0")]
    [Range(6f, 24f)]
    public int Samples;

    [Token(Token = "0x4000D36")]
    [FieldOffset(Offset = "0x4")]
    [Range(1f, 60f)]
    public float Width;

    [Token(Token = "0x4000D37")]
    [FieldOffset(Offset = "0x8")]
    [Range(0.02f, 1f)]
    public float Fade;

    [Token(Token = "0x4000D38")]
    [FieldOffset(Offset = "0xC")]
    [Range(0f, 2f)]
    public int DownscaleFactor;

    [Token(Token = "0x17000530")]
    public static OutlineSettings Default
    {
        [Token(Token = "0x6000C4E")]
        [Address(RVA = "0x4B1C620", Offset = "0x4B1B020", VA = "0x184B1C620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4E token=0x6000C4E RVA=0x4B1C620"); }
    }

    [Token(Token = "0x17000531")]
    public int ValidSampleCount
    {
        [Token(Token = "0x6000C4F")]
        [Address(RVA = "0x4B1C640", Offset = "0x4B1B040", VA = "0x184B1C640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4F token=0x6000C4F RVA=0x4B1C640"); }
    }

    [Token(Token = "0x17000532")]
    public float ValidWidth
    {
        [Token(Token = "0x6000C50")]
        [Address(RVA = "0x4B1C670", Offset = "0x4B1B070", VA = "0x184B1C670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C50 token=0x6000C50 RVA=0x4B1C670"); }
    }

    [Token(Token = "0x17000533")]
    public float ValidFade
    {
        [Token(Token = "0x6000C51")]
        [Address(RVA = "0x4B1C680", Offset = "0x4B1B080", VA = "0x184B1C680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C51 token=0x6000C51 RVA=0x4B1C680"); }
    }

    [Token(Token = "0x17000534")]
    public int ValidDownscaleFactor
    {
        [Token(Token = "0x6000C52")]
        [Address(RVA = "0x4B1C6A0", Offset = "0x4B1B0A0", VA = "0x184B1C6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C52 token=0x6000C52 RVA=0x4B1C6A0"); }
    }
}
