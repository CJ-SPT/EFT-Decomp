// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Utils;

[Token(Token = "0x2000022")]
public class KeyProgress
{
    [Serializable]
    [Token(Token = "0x2000023")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000075")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000076")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__4_0;

        [Token(Token = "0x4000077")]
        [FieldOffset(Offset = "0x10")]
        public static Func<string, float> _003C_003E9__4_1;

        [Token(Token = "0x6000095")]
        [Address(RVA = "0x5964DB0", Offset = "0x59637B0", VA = "0x185964DB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0x5964DB0");
        }

        [Token(Token = "0x6000096")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=0x6C2000");
        }

        [Token(Token = "0x6000097")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal string _003C_002Ector_003Eb__4_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=0x7BF0C0");
        }

        [Token(Token = "0x6000098")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
        internal float _003C_002Ector_003Eb__4_1(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=0x7D5FC0");
        }
    }

    [Token(Token = "0x4000071")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, float> _dict;

    [Token(Token = "0x4000072")]
    [FieldOffset(Offset = "0x18")]
    private readonly IProgress<float> _progress;

    [Token(Token = "0x4000073")]
    [FieldOffset(Offset = "0x20")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x4000074")]
    [FieldOffset(Offset = "0x28")]
    private long _lastUpdateTime;

    [Token(Token = "0x6000091")]
    [Address(RVA = "0x5964810", Offset = "0x5963210", VA = "0x185964810")]
    public KeyProgress(IProgress<float> progress, IEnumerable<string> keys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x5964810");
    }

    [Token(Token = "0x6000092")]
    [Address(RVA = "0x5964BE0", Offset = "0x59635E0", VA = "0x185964BE0")]
    public void Report(string key, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=0x5964BE0");
    }

    [Token(Token = "0x6000093")]
    [Address(RVA = "0x5964D10", Offset = "0x5963710", VA = "0x185964D10")]
    public long GetTicksSinceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=0x5964D10");
    }

    [Token(Token = "0x6000094")]
    [Address(RVA = "0x5964D40", Offset = "0x5963740", VA = "0x185964D40")]
    public TimeSpan GetTimeSinceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x5964D40");
    }
}
