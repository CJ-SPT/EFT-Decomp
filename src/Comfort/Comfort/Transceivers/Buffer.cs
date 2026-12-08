// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Transceivers;

[Token(Token = "0x2000002")]
public class Buffer
{
    [Token(Token = "0x4000001")]
    [FieldOffset(Offset = "0x10")]
    private readonly object _syncObject;

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x18")]
    private byte[] _buffer;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x20")]
    private int _count;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x24")]
    private bool _readed;

    [Token(Token = "0x17000001")]
    public int Count
    {
        [Token(Token = "0x6000001")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000001 token=0x6000001 RVA=0x8093C0"); }
    }

    [Token(Token = "0x6000002")]
    [Address(RVA = "0x2770C90", Offset = "0x276F690", VA = "0x182770C90")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000002 token=0x6000002 RVA=0x2770C90");
    }

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x2770DA0", Offset = "0x276F7A0", VA = "0x182770DA0", Slot = "4")]
    public virtual int Write(ref ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x2770DA0");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x27710B0", Offset = "0x276FAB0", VA = "0x1827710B0")]
    public void Read(Transceiver transceiver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x27710B0");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x2771390", Offset = "0x276FD90", VA = "0x182771390")]
    public byte[] Peak()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x2771390");
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x27713A0", Offset = "0x276FDA0", VA = "0x1827713A0")]
    public byte[] Peak(int skip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x27713A0");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x2771560", Offset = "0x276FF60", VA = "0x182771560")]
    public void Skip(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x2771560");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x27716C0", Offset = "0x27700C0", VA = "0x1827716C0")]
    private void ExpandBuffer(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x27716C0");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x2771790", Offset = "0x2770190", VA = "0x182771790")]
    private void ReduceBuffer(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x2771790");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x27717E0", Offset = "0x27701E0", VA = "0x1827717E0")]
    public Buffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x27717E0");
    }
}
