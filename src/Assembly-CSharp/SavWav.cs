// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B1A")]
public static class SavWav
{
    [Token(Token = "0x40042E5")]
    private const int HEADER_SIZE = 44;

    [Token(Token = "0x6004E5C")]
    [Address(RVA = "0x1E4AB70", Offset = "0x1E49570", VA = "0x181E4AB70")]
    public static bool Save(string filename, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E5C token=0x6004E5C RVA=0x1E4AB70");
    }

    [Token(Token = "0x6004E5D")]
    [Address(RVA = "0x1E4AE10", Offset = "0x1E49810", VA = "0x181E4AE10")]
    public static AudioClip TrimSilence(AudioClip clip, float min)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E5D token=0x6004E5D RVA=0x1E4AE10");
    }

    [Token(Token = "0x6004E5E")]
    [Address(RVA = "0x1E4B070", Offset = "0x1E49A70", VA = "0x181E4B070")]
    public static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E5E token=0x6004E5E RVA=0x1E4B070");
    }

    [Token(Token = "0x6004E5F")]
    [Address(RVA = "0x1E4B0A0", Offset = "0x1E49AA0", VA = "0x181E4B0A0")]
    public static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz, bool _3D, bool stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E5F token=0x6004E5F RVA=0x1E4B0A0");
    }

    [Token(Token = "0x6004E60")]
    [Address(RVA = "0x1E4B2E0", Offset = "0x1E49CE0", VA = "0x181E4B2E0")]
    private static FileStream CreateEmpty(string filepath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E60 token=0x6004E60 RVA=0x1E4B2E0");
    }

    [Token(Token = "0x6004E61")]
    [Address(RVA = "0x1E4B3A0", Offset = "0x1E49DA0", VA = "0x181E4B3A0")]
    private static void ConvertAndWrite(FileStream fileStream, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E61 token=0x6004E61 RVA=0x1E4B3A0");
    }

    [Token(Token = "0x6004E62")]
    [Address(RVA = "0x1E4B6E0", Offset = "0x1E4A0E0", VA = "0x181E4B6E0")]
    private static void WriteHeader(FileStream fileStream, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E62 token=0x6004E62 RVA=0x1E4B6E0");
    }
}
