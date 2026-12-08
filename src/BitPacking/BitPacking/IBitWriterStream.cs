// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x2000022")]
public interface IBitWriterStream : IBitStream
{
    [Token(Token = "0x1700003E")]
    int BitsWritten
    {
        [Token(Token = "0x6000134")]
        get;
    }

    [Token(Token = "0x1700003F")]
    int BytesWritten
    {
        [Token(Token = "0x6000135")]
        get;
    }

    [Token(Token = "0x6000136")]
    void WriteLimitedInt32(int value, int min, int max, BitPackingTag tag);

    [Token(Token = "0x6000137")]
    void WriteUInt32UsingBitRange(uint value, int[] rangeBits, BitPackingTag tag);

    [Token(Token = "0x6000138")]
    void WriteLimitedFloat(float value, float min, float max, float res, BitPackingTag tag);

    [Token(Token = "0x6000139")]
    void WriteLimitedString(string value, char min, char max, BitPackingTag tag, uint? maxSize);

    [Token(Token = "0x600013A")]
    void WriteBits(uint value, int bits);

    [Token(Token = "0x600013B")]
    void WriteBytes(byte[] data, int startIndex, int length);

    [Token(Token = "0x600013C")]
    void WriteBytesAndSize(byte[] data);

    [Token(Token = "0x600013D")]
    void Write(char value);

    [Token(Token = "0x600013E")]
    void Write(byte value);

    [Token(Token = "0x600013F")]
    void Write(short value);

    [Token(Token = "0x6000140")]
    void Write(ushort value);

    [Token(Token = "0x6000141")]
    void Write(int value);

    [Token(Token = "0x6000142")]
    void Write(uint value);

    [Token(Token = "0x6000143")]
    void Write(long value);

    [Token(Token = "0x6000144")]
    void Write(ulong value);

    [Token(Token = "0x6000145")]
    void Write(float value);

    [Token(Token = "0x6000146")]
    void Write(double value);

    [Token(Token = "0x6000147")]
    void Write(string value);

    [Token(Token = "0x6000148")]
    void Write(Vector3 value);

    [Token(Token = "0x6000149")]
    void Write(Vector2 value);

    [Token(Token = "0x600014A")]
    void Write(Quaternion value);

    [Token(Token = "0x600014B")]
    void Write(bool value);

    [Token(Token = "0x600014C")]
    void Write<TEnum>(TEnum value)
        where TEnum : struct, Enum, IConvertible;

    [Token(Token = "0x600014D")]
    void Write(IBitWriterStream value);

    [Token(Token = "0x600014E")]
    void WriteCheck(uint checkNumber);

    [Token(Token = "0x600014F")]
    void WriteAlign();

    [Token(Token = "0x6000150")]
    void Flush();
}
