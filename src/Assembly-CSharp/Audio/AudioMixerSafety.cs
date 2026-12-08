// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio;

[Token(Token = "0x20010A3")]
public static class AudioMixerSafety
{
    [Token(Token = "0x40066D4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<string> _reportedParams;

    [Token(Token = "0x40066D5")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static int RejectedCount__BackingField;

    [Token(Token = "0x170010D1")]
    public static int RejectedCount
    {
        [Token(Token = "0x6006E5E")]
        [Address(RVA = "0x21A6F10", Offset = "0x21A5910", VA = "0x1821A6F10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E5E token=0x6006E5E RVA=0x21A6F10"); }
        [Token(Token = "0x6006E5F")]
        [Address(RVA = "0x21A6F70", Offset = "0x21A5970", VA = "0x1821A6F70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E5F token=0x6006E5F RVA=0x21A6F70"); }
    }

    [Token(Token = "0x6006E60")]
    [Address(RVA = "0x21A6FD0", Offset = "0x21A59D0", VA = "0x1821A6FD0")]
    public static bool SetFloatSafe(this AudioMixer mixer, string name, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E60 token=0x6006E60 RVA=0x21A6FD0");
    }

    [Token(Token = "0x6006E61")]
    [Address(RVA = "0x21A7080", Offset = "0x21A5A80", VA = "0x1821A7080")]
    public static void ResetReports()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E61 token=0x6006E61 RVA=0x21A7080");
    }

    [Token(Token = "0x6006E62")]
    [Address(RVA = "0x21A7150", Offset = "0x21A5B50", VA = "0x1821A7150")]
    public static string DescribeRejectedWrites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E62 token=0x6006E62 RVA=0x21A7150");
    }

    [Token(Token = "0x6006E63")]
    [Address(RVA = "0x21A72D0", Offset = "0x21A5CD0", VA = "0x1821A72D0")]
    private static void ReportRejected(string name, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E63 token=0x6006E63 RVA=0x21A72D0");
    }

    [Token(Token = "0x6006E64")]
    [Address(RVA = "0x21A74F0", Offset = "0x21A5EF0", VA = "0x1821A74F0")]
    static AudioMixerSafety()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E64 token=0x6006E64 RVA=0x21A74F0");
    }
}
