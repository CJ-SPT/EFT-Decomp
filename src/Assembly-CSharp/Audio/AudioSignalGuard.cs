// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Audio;

[Token(Token = "0x20010A4")]
public sealed class AudioSignalGuard
{
    [Token(Token = "0x20010A5")]
    public enum ESlot
    {
        [Token(Token = "0x40066DD")]
        BeforeMeta,

        [Token(Token = "0x40066DE")]
        AfterMeta,

        [Token(Token = "0x40066DF")]
        Master,
    }

    [Token(Token = "0x40066D6")]
    private const string LIBRARY_NAME = "AudioPlugin_EFTSignalGuard";

    [Token(Token = "0x40066D7")]
    private const int SLOT_COUNT = 3;

    [Token(Token = "0x40066D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly uint[] _pendingBadBuffers;

    [Token(Token = "0x40066D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly uint[] _totalBadBuffers;

    [Token(Token = "0x40066DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly uint[] _processedBuffers;

    [Token(Token = "0x40066DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private bool _isUnavailable;

    [Token(Token = "0x170010D2")]
    public bool IsAvailable
    {
        [Token(Token = "0x6006E65")]
        [Address(RVA = "0x90B220", Offset = "0x909C20", VA = "0x18090B220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E65 token=0x6006E65 RVA=0x90B220"); }
    }

    [Token(Token = "0x6006E66")]
    [Address(RVA = "0x21A75D0", Offset = "0x21A5FD0", VA = "0x1821A75D0")]
    public void Poll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E66 token=0x6006E66 RVA=0x21A75D0");
    }

    [Token(Token = "0x6006E67")]
    [Address(RVA = "0x21A7830", Offset = "0x21A6230", VA = "0x1821A7830")]
    public uint TakePending(ESlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E67 token=0x6006E67 RVA=0x21A7830");
    }

    [Token(Token = "0x6006E68")]
    [Address(RVA = "0x21A7870", Offset = "0x21A6270", VA = "0x1821A7870")]
    public void ClearPending()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E68 token=0x6006E68 RVA=0x21A7870");
    }

    [Token(Token = "0x6006E69")]
    [Address(RVA = "0x21A78C0", Offset = "0x21A62C0", VA = "0x1821A78C0")]
    public uint GetTotal(ESlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E69 token=0x6006E69 RVA=0x21A78C0");
    }

    [Token(Token = "0x6006E6A")]
    [Address(RVA = "0x21A78F0", Offset = "0x21A62F0", VA = "0x1821A78F0")]
    public bool HasProcessed(ESlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E6A token=0x6006E6A RVA=0x21A78F0");
    }

    [PreserveSig]
    [Token(Token = "0x6006E6B")]
    [Address(RVA = "0x21A7920", Offset = "0x21A6320", VA = "0x1821A7920")]
    private static extern uint ConsumeBadBuffers(int slot);

    [PreserveSig]
    [Token(Token = "0x6006E6C")]
    [Address(RVA = "0x21A79A0", Offset = "0x21A63A0", VA = "0x1821A79A0")]
    private static extern uint ConsumeProcessedBuffers(int slot);

    [Token(Token = "0x6006E6D")]
    [Address(RVA = "0x21A7A20", Offset = "0x21A6420", VA = "0x1821A7A20")]
    public AudioSignalGuard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E6D token=0x6006E6D RVA=0x21A7A20");
    }
}
