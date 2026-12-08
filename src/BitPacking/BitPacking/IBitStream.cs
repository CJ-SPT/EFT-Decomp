// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x200001F")]
public interface IBitStream
{
    [Token(Token = "0x17000033")]
    byte[] Buffer
    {
        [Token(Token = "0x6000108")]
        get;
    }

    [Token(Token = "0x17000034")]
    int BitsCount
    {
        [Token(Token = "0x6000109")]
        get;
    }

    [Token(Token = "0x17000035")]
    int BitsRemain
    {
        [Token(Token = "0x600010A")]
        get;
    }

    [Token(Token = "0x17000036")]
    bool IsOverflow
    {
        [Token(Token = "0x600010B")]
        get;
    }

    [Token(Token = "0x17000037")]
    EBitStreamMode StreamMode
    {
        [Token(Token = "0x600010C")]
        get;
    }

    [Token(Token = "0x600010D")]
    void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag);

    [Token(Token = "0x600010E")]
    void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag);

    [Token(Token = "0x600010F")]
    void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag);

    [Token(Token = "0x6000110")]
    void SerializeLimitedString(
        ref string value,
        char min,
        char max,
        BitPackingTag tag,
        [Optional] [MetadataOffset(Offset = "0x29E3C1")] uint? maxSize
    );

    [Token(Token = "0x6000111")]
    void SerializeBits(ref uint value, int bits);

    [Token(Token = "0x6000112")]
    void SerializeBytes(ref byte[] data, int startIndex, int length);

    [Token(Token = "0x6000113")]
    void SerializeBytesAndSize(ref byte[] data, [Optional] [MetadataOffset(Offset = "0x29E3C3")] uint? maxSize);

    [Token(Token = "0x6000114")]
    void Serialize(ref char value);

    [Token(Token = "0x6000115")]
    void Serialize(ref byte value);

    [Token(Token = "0x6000116")]
    void Serialize(ref short value);

    [Token(Token = "0x6000117")]
    void Serialize(ref ushort value);

    [Token(Token = "0x6000118")]
    void Serialize(ref int value);

    [Token(Token = "0x6000119")]
    void Serialize(ref uint value);

    [Token(Token = "0x600011A")]
    void Serialize(ref long value);

    [Token(Token = "0x600011B")]
    void Serialize(ref ulong value);

    [Token(Token = "0x600011C")]
    void Serialize(ref float value);

    [Token(Token = "0x600011D")]
    void Serialize(ref double value);

    [Token(Token = "0x600011E")]
    void Serialize(ref string value, [Optional] [MetadataOffset(Offset = "0x29E3C5")] uint? maxSize);

    [Token(Token = "0x600011F")]
    void Serialize(ref Vector3 value);

    [Token(Token = "0x6000120")]
    void Serialize(ref Vector2 value);

    [Token(Token = "0x6000121")]
    void Serialize(ref Quaternion value);

    [Token(Token = "0x6000122")]
    void Serialize(ref bool value);

    [Token(Token = "0x6000123")]
    void Serialize<TEnum>(ref TEnum value)
        where TEnum : struct, Enum, IConvertible;

    [Token(Token = "0x6000124")]
    bool SerializeCheck(uint checkNumber, [Optional] string message);

    [Token(Token = "0x6000125")]
    void SerializeAlign();

    [Token(Token = "0x6000126")]
    void Reset();
}
