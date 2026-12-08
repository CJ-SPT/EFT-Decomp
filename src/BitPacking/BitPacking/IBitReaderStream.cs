// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x200001D")]
public interface IBitReaderStream : IBitStream
{
    [Token(Token = "0x17000031")]
    int BitsRead
    {
        [Token(Token = "0x60000ED")]
        get;
    }

    [Token(Token = "0x17000032")]
    int BytesRead
    {
        [Token(Token = "0x60000EE")]
        get;
    }

    [Token(Token = "0x60000EF")]
    int ReadLimitedInt32(int min, int max);

    [Token(Token = "0x60000F0")]
    uint ReadUInt32UsingBitRange(int[] rangeBits);

    [Token(Token = "0x60000F1")]
    float ReadLimitedFloat(float min, float max, float res);

    [Token(Token = "0x60000F2")]
    string ReadLimitedString(char min, char max, [Optional] [MetadataOffset(Offset = "0x29E3B9")] uint? maxSize);

    [Token(Token = "0x60000F3")]
    uint ReadBits(int bits);

    [Token(Token = "0x60000F4")]
    void ReadBytes(byte[] destinationBytes, int destinationStartIndex, int length);

    [Token(Token = "0x60000F5")]
    byte[] ReadBytesAlloc([Optional] [MetadataOffset(Offset = "0x29E3BB")] uint? maxSize);

    [Token(Token = "0x60000F6")]
    char ReadChar();

    [Token(Token = "0x60000F7")]
    byte ReadByte();

    [Token(Token = "0x60000F8")]
    short ReadInt16();

    [Token(Token = "0x60000F9")]
    ushort ReadUInt16();

    [Token(Token = "0x60000FA")]
    int ReadInt32();

    [Token(Token = "0x60000FB")]
    uint ReadUInt32();

    [Token(Token = "0x60000FC")]
    long ReadInt64();

    [Token(Token = "0x60000FD")]
    ulong ReadUInt64();

    [Token(Token = "0x60000FE")]
    float ReadFloat();

    [Token(Token = "0x60000FF")]
    double ReadDouble();

    [Token(Token = "0x6000100")]
    string ReadString([Optional] [MetadataOffset(Offset = "0x29E3BD")] uint? maxSize);

    [Token(Token = "0x6000101")]
    Vector3 ReadVector3();

    [Token(Token = "0x6000102")]
    Vector2 ReadVector2();

    [Token(Token = "0x6000103")]
    Quaternion ReadQuaternion();

    [Token(Token = "0x6000104")]
    bool ReadBool();

    [Token(Token = "0x6000105")]
    TEnum ReadEnum<TEnum>()
        where TEnum : struct, Enum, IConvertible;

    [Token(Token = "0x6000106")]
    bool ReadCheck(uint magic, [Optional] string message);

    [Token(Token = "0x6000107")]
    void ReadAlign();
}
