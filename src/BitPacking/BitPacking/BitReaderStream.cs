// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x2000007")]
public class BitReaderStream : IBitReaderStream, IBitStream
{
    [Token(Token = "0x40000F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IBitReader _reader;

    [Token(Token = "0x17000007")]
    public byte[] Buffer
    {
        [Token(Token = "0x6000011")]
        [Address(RVA = "0x2609640", Offset = "0x2608040", VA = "0x182609640", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2609640"); }
    }

    [Token(Token = "0x17000008")]
    public int BitsRead
    {
        [Token(Token = "0x6000012")]
        [Address(RVA = "0x2609690", Offset = "0x2608090", VA = "0x182609690", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x2609690"); }
    }

    [Token(Token = "0x17000009")]
    public int BitsCount
    {
        [Token(Token = "0x6000013")]
        [Address(RVA = "0x26096E0", Offset = "0x26080E0", VA = "0x1826096E0", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x26096E0"); }
    }

    [Token(Token = "0x1700000A")]
    public int BitsRemain
    {
        [Token(Token = "0x6000014")]
        [Address(RVA = "0x2609730", Offset = "0x2608130", VA = "0x182609730", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x2609730"); }
    }

    [Token(Token = "0x1700000B")]
    public int BytesRead
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x26097D0", Offset = "0x26081D0", VA = "0x1826097D0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x26097D0"); }
    }

    [Token(Token = "0x1700000C")]
    public bool IsOverflow
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x2609820", Offset = "0x2608220", VA = "0x182609820", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x2609820"); }
    }

    [Token(Token = "0x1700000D")]
    public EBitStreamMode StreamMode
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "35")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x26094F0", Offset = "0x2607EF0", VA = "0x1826094F0")]
    public BitReaderStream(byte[] buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x26094F0");
    }

    [Token(Token = "0x6000018")]
    [Address(RVA = "0x2609870", Offset = "0x2608270", VA = "0x182609870", Slot = "6")]
    public int ReadLimitedInt32(int min, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x2609870");
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x26098F0", Offset = "0x26082F0", VA = "0x1826098F0", Slot = "7")]
    public uint ReadUInt32UsingBitRange(int[] rangeBits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x26098F0");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x2609A60", Offset = "0x2608460", VA = "0x182609A60", Slot = "8")]
    public float ReadLimitedFloat(float min, float max, float res)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2609A60");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x2609B30", Offset = "0x2608530", VA = "0x182609B30", Slot = "9")]
    public string ReadLimitedString(char min, char max, [Optional] [MetadataOffset(Offset = "0x29E39D")] uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x2609B30");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x2609EB0", Offset = "0x26088B0", VA = "0x182609EB0", Slot = "10")]
    public uint ReadBits(int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x2609EB0");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x2609F10", Offset = "0x2608910", VA = "0x182609F10", Slot = "11")]
    public void ReadBytes(byte[] destinationBytes, int destinationStartIndex, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x2609F10");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x2609FD0", Offset = "0x26089D0", VA = "0x182609FD0", Slot = "12")]
    public byte[] ReadBytesAlloc(uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x2609FD0");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x260A120", Offset = "0x2608B20", VA = "0x18260A120", Slot = "13")]
    public char ReadChar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x260A120");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x260A180", Offset = "0x2608B80", VA = "0x18260A180", Slot = "14")]
    public byte ReadByte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x260A180");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x260A1E0", Offset = "0x2608BE0", VA = "0x18260A1E0", Slot = "15")]
    public short ReadInt16()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x260A1E0");
    }

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x260A240", Offset = "0x2608C40", VA = "0x18260A240", Slot = "16")]
    public ushort ReadUInt16()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x260A240");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x260A2A0", Offset = "0x2608CA0", VA = "0x18260A2A0", Slot = "17")]
    public int ReadInt32()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x260A2A0");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x260A300", Offset = "0x2608D00", VA = "0x18260A300", Slot = "18")]
    public uint ReadUInt32()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x260A300");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x260A360", Offset = "0x2608D60", VA = "0x18260A360", Slot = "19")]
    public long ReadInt64()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x260A360");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x260A360", Offset = "0x2608D60", VA = "0x18260A360", Slot = "20")]
    public ulong ReadUInt64()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x260A360");
    }

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x260A410", Offset = "0x2608E10", VA = "0x18260A410", Slot = "21")]
    public float ReadFloat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x260A410");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x260A470", Offset = "0x2608E70", VA = "0x18260A470", Slot = "22")]
    public double ReadDouble()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x260A470");
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x260A490", Offset = "0x2608E90", VA = "0x18260A490", Slot = "23")]
    public string ReadString(uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x260A490");
    }

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x260A7C0", Offset = "0x26091C0", VA = "0x18260A7C0", Slot = "24")]
    public Vector3 ReadVector3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x260A7C0");
    }

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x260A8D0", Offset = "0x26092D0", VA = "0x18260A8D0", Slot = "25")]
    public Vector2 ReadVector2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x260A8D0");
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x260A990", Offset = "0x2609390", VA = "0x18260A990", Slot = "26")]
    public Quaternion ReadQuaternion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x260A990");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x260AB00", Offset = "0x2609500", VA = "0x18260AB00", Slot = "27")]
    public bool ReadBool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x260AB00");
    }

    [Token(Token = "0x600002E")]
    public TEnum ReadEnum<TEnum>()
        where TEnum : struct, Enum, IConvertible
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=unavailable");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x260AB60", Offset = "0x2609560", VA = "0x18260AB60", Slot = "29")]
    public bool ReadCheck(uint magic, [Optional] string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x260AB60");
    }

    [Token(Token = "0x6000030")]
    [Address(RVA = "0x260AC10", Offset = "0x2609610", VA = "0x18260AC10", Slot = "30")]
    public void ReadAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x260AC10");
    }

    [Token(Token = "0x6000031")]
    [Address(RVA = "0x260AC60", Offset = "0x2609660", VA = "0x18260AC60", Slot = "61")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x260AC60");
    }

    [Token(Token = "0x6000032")]
    [Address(RVA = "0x260ACB0", Offset = "0x26096B0", VA = "0x18260ACB0", Slot = "36")]
    public void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x260ACB0");
    }

    [Token(Token = "0x6000033")]
    [Address(RVA = "0x260ACE0", Offset = "0x26096E0", VA = "0x18260ACE0", Slot = "37")]
    public void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x260ACE0");
    }

    [Token(Token = "0x6000034")]
    [Address(RVA = "0x260AE60", Offset = "0x2609860", VA = "0x18260AE60", Slot = "38")]
    public void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x260AE60");
    }

    [Token(Token = "0x6000035")]
    [Address(RVA = "0x260AF40", Offset = "0x2609940", VA = "0x18260AF40", Slot = "39")]
    public void SerializeLimitedString(
        ref string value,
        char min,
        char max,
        BitPackingTag tag,
        [Optional] [MetadataOffset(Offset = "0x29E39F")] uint? maxSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x260AF40");
    }

    [Token(Token = "0x6000036")]
    [Address(RVA = "0x260AFC0", Offset = "0x26099C0", VA = "0x18260AFC0", Slot = "40")]
    public void SerializeBits(ref uint value, int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x260AFC0");
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x260B030", Offset = "0x2609A30", VA = "0x18260B030", Slot = "41")]
    public void SerializeBytes(ref byte[] data, int startIndex, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x260B030");
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x260B050", Offset = "0x2609A50", VA = "0x18260B050", Slot = "42")]
    public void SerializeBytesAndSize(ref byte[] data, uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x260B050");
    }

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x260B1F0", Offset = "0x2609BF0", VA = "0x18260B1F0", Slot = "43")]
    public void Serialize(ref char value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x260B1F0");
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x260B260", Offset = "0x2609C60", VA = "0x18260B260", Slot = "44")]
    public void Serialize(ref byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x260B260");
    }

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x260B2D0", Offset = "0x2609CD0", VA = "0x18260B2D0", Slot = "45")]
    public void Serialize(ref short value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x260B2D0");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x260B340", Offset = "0x2609D40", VA = "0x18260B340", Slot = "46")]
    public void Serialize(ref ushort value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x260B340");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x260B3B0", Offset = "0x2609DB0", VA = "0x18260B3B0", Slot = "47")]
    public void Serialize(ref int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x260B3B0");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x260B420", Offset = "0x2609E20", VA = "0x18260B420", Slot = "48")]
    public void Serialize(ref uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x260B420");
    }

    [Token(Token = "0x600003F")]
    [Address(RVA = "0x260B490", Offset = "0x2609E90", VA = "0x18260B490", Slot = "49")]
    public void Serialize(ref long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x260B490");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x260B550", Offset = "0x2609F50", VA = "0x18260B550", Slot = "50")]
    public void Serialize(ref ulong value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x260B550");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x260B420", Offset = "0x2609E20", VA = "0x18260B420", Slot = "51")]
    public void Serialize(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x260B420");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x260B550", Offset = "0x2609F50", VA = "0x18260B550", Slot = "52")]
    public void Serialize(ref double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x260B550");
    }

    [Token(Token = "0x6000043")]
    [Address(RVA = "0x260B570", Offset = "0x2609F70", VA = "0x18260B570", Slot = "53")]
    public void Serialize(ref string value, uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x260B570");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x260B5D0", Offset = "0x2609FD0", VA = "0x18260B5D0", Slot = "54")]
    public void Serialize(ref Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x260B5D0");
    }

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x260B6F0", Offset = "0x260A0F0", VA = "0x18260B6F0", Slot = "55")]
    public void Serialize(ref Vector2 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x260B6F0");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x260B7B0", Offset = "0x260A1B0", VA = "0x18260B7B0", Slot = "56")]
    public void Serialize(ref Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x260B7B0");
    }

    [Token(Token = "0x6000047")]
    [Address(RVA = "0x260B940", Offset = "0x260A340", VA = "0x18260B940", Slot = "57")]
    public void Serialize(ref bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x260B940");
    }

    [Token(Token = "0x6000048")]
    public void Serialize<TEnum>(ref TEnum value)
        where TEnum : struct, Enum, IConvertible
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=unavailable");
    }

    [Token(Token = "0x6000049")]
    [Address(RVA = "0x260AB60", Offset = "0x2609560", VA = "0x18260AB60", Slot = "59")]
    public bool SerializeCheck(uint checkNumber, [Optional] string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x260AB60");
    }

    [Token(Token = "0x600004A")]
    [Address(RVA = "0x260AC10", Offset = "0x2609610", VA = "0x18260AC10", Slot = "60")]
    public void SerializeAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x260AC10");
    }
}
