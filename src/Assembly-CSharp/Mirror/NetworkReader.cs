// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013A9")]
public class NetworkReader
{
    [Token(Token = "0x40078A1")]
    [FieldOffset(Offset = "0x10")]
    internal ArraySegment<byte> buffer;

    [Token(Token = "0x40078A2")]
    [FieldOffset(Offset = "0x20")]
    public int Position;

    [Token(Token = "0x40078A3")]
    [FieldOffset(Offset = "0x28")]
    internal readonly UTF8Encoding encoding;

    [Token(Token = "0x170012CC")]
    public int Remaining
    {
        [Token(Token = "0x6007F38")]
        [Address(RVA = "0x2321D00", Offset = "0x2320700", VA = "0x182321D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F38 token=0x6007F38 RVA=0x2321D00"); }
    }

    [Token(Token = "0x170012CD")]
    public int Capacity
    {
        [Token(Token = "0x6007F39")]
        [Address(RVA = "0x2321D60", Offset = "0x2320760", VA = "0x182321D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F39 token=0x6007F39 RVA=0x2321D60"); }
    }

    [Token(Token = "0x6007F3A")]
    [Address(RVA = "0x2321DC0", Offset = "0x23207C0", VA = "0x182321DC0")]
    public NetworkReader(ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3A token=0x6007F3A RVA=0x2321DC0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F3B")]
    [Address(RVA = "0x2321F00", Offset = "0x2320900", VA = "0x182321F00")]
    public void SetBuffer(ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3B token=0x6007F3B RVA=0x2321F00");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F3C")]
    internal T ReadBlittable<T>()
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3C token=0x6007F3C RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F3D")]
    internal T? ReadBlittableNullable<T>()
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3D token=0x6007F3D RVA=unavailable");
    }

    [Token(Token = "0x6007F3E")]
    [Address(RVA = "0x2321F70", Offset = "0x2320970", VA = "0x182321F70")]
    public byte ReadByte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3E token=0x6007F3E RVA=0x2321F70");
    }

    [Token(Token = "0x6007F3F")]
    [Address(RVA = "0x2321FB0", Offset = "0x23209B0", VA = "0x182321FB0")]
    public byte[] ReadBytes(byte[] bytes, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F3F token=0x6007F3F RVA=0x2321FB0");
    }

    [Token(Token = "0x6007F40")]
    [Address(RVA = "0x2322200", Offset = "0x2320C00", VA = "0x182322200")]
    public ArraySegment<byte> ReadBytesSegment(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F40 token=0x6007F40 RVA=0x2322200");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F41")]
    public T Read<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F41 token=0x6007F41 RVA=unavailable");
    }

    [Token(Token = "0x6007F42")]
    [Address(RVA = "0x2322420", Offset = "0x2320E20", VA = "0x182322420", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F42 token=0x6007F42 RVA=0x2322420");
    }
}
