// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Dialogs;

[Token(Token = "0x2003454")]
public class AudioVisualizer
{
    [Token(Token = "0x2003455")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4010BC9")]
        [FieldOffset(Offset = "0x0")]
        public static Func<float, float> _003C0_003E__Abs;
    }

    [Token(Token = "0x4010BC5")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioSource _audioSource;

    [Token(Token = "0x4010BC6")]
    [FieldOffset(Offset = "0x18")]
    private readonly Image _fillImage;

    [Token(Token = "0x4010BC7")]
    private const int SAMPLE_SIZE = 256;

    [Token(Token = "0x4010BC8")]
    [FieldOffset(Offset = "0x20")]
    private readonly float[] _samples;

    [Token(Token = "0x6013D6F")]
    [Address(RVA = "0x12AE7A0", Offset = "0x12AD1A0", VA = "0x1812AE7A0")]
    public AudioVisualizer(AudioSource audioSource, Image fillImage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D6F token=0x6013D6F RVA=0x12AE7A0");
    }

    [Token(Token = "0x6013D70")]
    [Address(RVA = "0x12AE900", Offset = "0x12AD300", VA = "0x1812AE900")]
    public void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D70 token=0x6013D70 RVA=0x12AE900");
    }

    [Token(Token = "0x6013D71")]
    [Address(RVA = "0x12AEC40", Offset = "0x12AD640", VA = "0x1812AEC40")]
    private void UpdateFillImage(float amplitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D71 token=0x6013D71 RVA=0x12AEC40");
    }
}
