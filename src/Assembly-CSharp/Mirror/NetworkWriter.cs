// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013AF")]
public class NetworkWriter
{
    [Token(Token = "0x40078A7")]
    public const int MaxStringLength = 32768;

    [Token(Token = "0x40078A8")]
    public const int DefaultCapacity = 1500;

    [Token(Token = "0x40078A9")]
    [FieldOffset(Offset = "0x10")]
    internal byte[] buffer;

    [Token(Token = "0x40078AA")]
    [FieldOffset(Offset = "0x18")]
    public int Position;

    [Token(Token = "0x40078AB")]
    [FieldOffset(Offset = "0x20")]
    internal readonly UTF8Encoding encoding;

    [Token(Token = "0x170012CE")]
    public int Capacity
    {
        [Token(Token = "0x6007F8C")]
        [Address(RVA = "0xA84480", Offset = "0xA82E80", VA = "0x180A84480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F8C token=0x6007F8C RVA=0xA84480"); }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F8D")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F8D token=0x6007F8D RVA=0x121E910");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F8E")]
    [Address(RVA = "0x23259B0", Offset = "0x23243B0", VA = "0x1823259B0")]
    internal void EnsureCapacity(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F8E token=0x6007F8E RVA=0x23259B0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F8F")]
    [Address(RVA = "0x2325A50", Offset = "0x2324450", VA = "0x182325A50")]
    public byte[] ToArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F8F token=0x6007F8F RVA=0x2325A50");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F90")]
    [Address(RVA = "0x2325AC0", Offset = "0x23244C0", VA = "0x182325AC0")]
    public ArraySegment<byte> ToArraySegment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F90 token=0x6007F90 RVA=0x2325AC0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F91")]
    [Address(RVA = "0x2325B40", Offset = "0x2324540", VA = "0x182325B40")]
    public static implicit operator ArraySegment<byte>(NetworkWriter w)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F91 token=0x6007F91 RVA=0x2325B40");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F92")]
    internal void WriteBlittable<T>(T value)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F92 token=0x6007F92 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F93")]
    internal void WriteBlittableNullable<T>(T? value)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F93 token=0x6007F93 RVA=unavailable");
    }

    [Token(Token = "0x6007F94")]
    [Address(RVA = "0x2325BE0", Offset = "0x23245E0", VA = "0x182325BE0")]
    public void WriteByte(byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F94 token=0x6007F94 RVA=0x2325BE0");
    }

    [Token(Token = "0x6007F95")]
    [Address(RVA = "0x2325C50", Offset = "0x2324650", VA = "0x182325C50")]
    public void WriteBytes(byte[] array, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F95 token=0x6007F95 RVA=0x2325C50");
    }

    [Token(Token = "0x6007F96")]
    [Address(RVA = "0x2325CC0", Offset = "0x23246C0", VA = "0x182325CC0")]
    public unsafe bool WriteBytes(byte* ptr, int offset, int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F96 token=0x6007F96 RVA=0x2325CC0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007F97")]
    public void Write<T>(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F97 token=0x6007F97 RVA=unavailable");
    }

    [Token(Token = "0x6007F98")]
    [Address(RVA = "0x2325D40", Offset = "0x2324740", VA = "0x182325D40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F98 token=0x6007F98 RVA=0x2325D40");
    }

    [Token(Token = "0x6007F99")]
    [Address(RVA = "0x2325F30", Offset = "0x2324930", VA = "0x182325F30")]
    public NetworkWriter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F99 token=0x6007F99 RVA=0x2325F30");
    }
}
