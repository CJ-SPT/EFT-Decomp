// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D01")]
public abstract class BaseNetworkCryptography
{
    [Token(Token = "0x400F32B")]
    public const int BUFFER_SIZE = 65535;

    [Token(Token = "0x400F32C")]
    public const int BUFFER_OVERHAND_SIZE = 16;

    [Token(Token = "0x400F32D")]
    [FieldOffset(Offset = "0x10")]
    private readonly byte[] _destinationArray;

    [Token(Token = "0x400F32E")]
    [FieldOffset(Offset = "0x18")]
    protected bool encryptionEnabled;

    [Token(Token = "0x400F32F")]
    [FieldOffset(Offset = "0x19")]
    protected bool decryptionEnabled;

    [Token(Token = "0x400F330")]
    [FieldOffset(Offset = "0x20")]
    private readonly byte[] _defaultKey;

    [Token(Token = "0x6011677")]
    [Address(RVA = "0x1041C70", Offset = "0x1040670", VA = "0x181041C70")]
    protected BaseNetworkCryptography(bool encryptionEnabled, bool decryptionEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011677 token=0x6011677 RVA=0x1041C70");
    }

    [Token(Token = "0x6011678")]
    [Address(RVA = "0x1041DB0", Offset = "0x10407B0", VA = "0x181041DB0")]
    public ArraySegment<byte> Encrypt(ArraySegment<byte> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011678 token=0x6011678 RVA=0x1041DB0");
    }

    [Token(Token = "0x6011679")]
    [Address(RVA = "0x1041F50", Offset = "0x1040950", VA = "0x181041F50")]
    public ArraySegment<byte> Decrypt(ArraySegment<byte> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011679 token=0x6011679 RVA=0x1041F50");
    }

    [Token(Token = "0x601167A")]
    [Address(RVA = "0x10420F0", Offset = "0x1040AF0", VA = "0x1810420F0")]
    public ArraySegment<byte> Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167A token=0x601167A RVA=0x10420F0");
    }

    [Token(Token = "0x601167B")]
    [Address(RVA = "0x1042230", Offset = "0x1040C30", VA = "0x181042230")]
    public ArraySegment<byte> Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167B token=0x601167B RVA=0x1042230");
    }

    [Token(Token = "0x601167C")]
    [Address(RVA = "0x1042370", Offset = "0x1040D70", VA = "0x181042370")]
    public ArraySegment<byte> Encrypt(ArraySegment<byte> source, byte[] destinationArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167C token=0x601167C RVA=0x1042370");
    }

    [Token(Token = "0x601167D")]
    [Address(RVA = "0x1042510", Offset = "0x1040F10", VA = "0x181042510")]
    public ArraySegment<byte> Decrypt(ArraySegment<byte> source, byte[] destinationArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167D token=0x601167D RVA=0x1042510");
    }

    [Token(Token = "0x601167E")]
    [Address(RVA = "0x10426B0", Offset = "0x10410B0", VA = "0x1810426B0")]
    public ArraySegment<byte> Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167E token=0x601167E RVA=0x10426B0");
    }

    [Token(Token = "0x601167F")]
    [Address(RVA = "0x10427E0", Offset = "0x10411E0", VA = "0x1810427E0")]
    public ArraySegment<byte> Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601167F token=0x601167F RVA=0x10427E0");
    }

    [Token(Token = "0x6011680")]
    public abstract void Encrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    );

    [Token(Token = "0x6011681")]
    public abstract void Decrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    );

    [Token(Token = "0x6011682")]
    [Address(RVA = "0x1042910", Offset = "0x1041310", VA = "0x181042910")]
    protected void DefaultEncrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011682 token=0x6011682 RVA=0x1042910");
    }

    [Token(Token = "0x6011683")]
    [Address(RVA = "0x10429B0", Offset = "0x10413B0", VA = "0x1810429B0")]
    protected void DefaultDecrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011683 token=0x6011683 RVA=0x10429B0");
    }
}
