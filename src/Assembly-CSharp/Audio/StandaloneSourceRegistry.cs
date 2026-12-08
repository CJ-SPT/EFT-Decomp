// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio;

[Token(Token = "0x20010A7")]
public sealed class StandaloneSourceRegistry : IAudioEngineResetListener
{
    [Serializable]
    [Token(Token = "0x20010A8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40066E1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40066E2")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<BetterSource> _003C_003E9__2_0;

        [Token(Token = "0x6006E73")]
        [Address(RVA = "0x21A81C0", Offset = "0x21A6BC0", VA = "0x1821A81C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E73 token=0x6006E73 RVA=0x21A81C0");
        }

        [Token(Token = "0x6006E74")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E74 token=0x6006E74 RVA=0x6C2000");
        }

        [Token(Token = "0x6006E75")]
        [Address(RVA = "0x21A8260", Offset = "0x21A6C60", VA = "0x1821A8260")]
        internal bool _003COnAudioEngineReset_003Eb__2_0(BetterSource source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E75 token=0x6006E75 RVA=0x21A8260");
        }
    }

    [Token(Token = "0x40066E0")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<BetterSource> _sources;

    [Token(Token = "0x6006E6F")]
    [Address(RVA = "0x21A7B90", Offset = "0x21A6590", VA = "0x1821A7B90")]
    public void Register(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E6F token=0x6006E6F RVA=0x21A7B90");
    }

    [Token(Token = "0x6006E70")]
    [Address(RVA = "0x21A7D00", Offset = "0x21A6700", VA = "0x1821A7D00", Slot = "4")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E70 token=0x6006E70 RVA=0x21A7D00");
    }

    [Token(Token = "0x6006E71")]
    [Address(RVA = "0x21A8040", Offset = "0x21A6A40", VA = "0x1821A8040")]
    private void Unregister(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E71 token=0x6006E71 RVA=0x21A8040");
    }

    [Token(Token = "0x6006E72")]
    [Address(RVA = "0x21A8100", Offset = "0x21A6B00", VA = "0x1821A8100")]
    public StandaloneSourceRegistry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E72 token=0x6006E72 RVA=0x21A8100");
    }
}
