// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x2000009")]
public class BitWriterStream : IBitWriterStream, IBitStream
{
    [Token(Token = "0x40000FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IBitWriter _writer;

    [Token(Token = "0x17000014")]
    public bool IsOverflow
    {
        [Token(Token = "0x600005A")]
        [Address(RVA = "0x260BF90", Offset = "0x260A990", VA = "0x18260BF90", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x260BF90"); }
    }

    [Token(Token = "0x17000015")]
    public int BitsWritten
    {
        [Token(Token = "0x600005B")]
        [Address(RVA = "0x260BFE0", Offset = "0x260A9E0", VA = "0x18260BFE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x260BFE0"); }
    }

    [Token(Token = "0x17000016")]
    public int BitsCount
    {
        [Token(Token = "0x600005C")]
        [Address(RVA = "0x260C030", Offset = "0x260AA30", VA = "0x18260C030", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x260C030"); }
    }

    [Token(Token = "0x17000017")]
    public int BitsRemain
    {
        [Token(Token = "0x600005D")]
        [Address(RVA = "0x260C080", Offset = "0x260AA80", VA = "0x18260C080", Slot = "35")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x260C080"); }
    }

    [Token(Token = "0x17000018")]
    public int BytesWritten
    {
        [Token(Token = "0x600005E")]
        [Address(RVA = "0x260C120", Offset = "0x260AB20", VA = "0x18260C120", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x260C120"); }
    }

    [Token(Token = "0x17000019")]
    public byte[] Buffer
    {
        [Token(Token = "0x600005F")]
        [Address(RVA = "0x260C170", Offset = "0x260AB70", VA = "0x18260C170", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x260C170"); }
    }

    [Token(Token = "0x1700001A")]
    public EBitStreamMode StreamMode
    {
        [Token(Token = "0x6000060")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6000059")]
    [Address(RVA = "0x260BE40", Offset = "0x260A840", VA = "0x18260BE40")]
    public BitWriterStream(byte[] buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x260BE40");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x260C1C0", Offset = "0x260ABC0", VA = "0x18260C1C0", Slot = "6")]
    public void WriteLimitedInt32(int value, int min, int max, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x260C1C0");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x260C440", Offset = "0x260AE40", VA = "0x18260C440", Slot = "7")]
    public void WriteUInt32UsingBitRange(uint value, int[] rangeBits, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x260C440");
    }

    [Token(Token = "0x6000063")]
    [Address(RVA = "0x260C5E0", Offset = "0x260AFE0", VA = "0x18260C5E0", Slot = "8")]
    public void WriteLimitedFloat(float value, float min, float max, float res, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x260C5E0");
    }

    [Token(Token = "0x6000064")]
    [Address(RVA = "0x260C900", Offset = "0x260B300", VA = "0x18260C900", Slot = "9")]
    public void WriteLimitedString(string value, char min, char max, BitPackingTag tag, uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=0x260C900");
    }

    [Token(Token = "0x6000065")]
    [Address(RVA = "0x260CE50", Offset = "0x260B850", VA = "0x18260CE50", Slot = "10")]
    public void WriteBits(uint value, int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=0x260CE50");
    }

    [Token(Token = "0x6000066")]
    [Address(RVA = "0x260CEC0", Offset = "0x260B8C0", VA = "0x18260CEC0", Slot = "11")]
    public void WriteBytes(byte[] data, int startIndex, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=0x260CEC0");
    }

    [Token(Token = "0x6000067")]
    [Address(RVA = "0x260CF80", Offset = "0x260B980", VA = "0x18260CF80", Slot = "12")]
    public void WriteBytesAndSize(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=0x260CF80");
    }

    [Token(Token = "0x6000068")]
    [Address(RVA = "0x260D020", Offset = "0x260BA20", VA = "0x18260D020", Slot = "13")]
    public void Write(char value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=0x260D020");
    }

    [Token(Token = "0x6000069")]
    [Address(RVA = "0x260D090", Offset = "0x260BA90", VA = "0x18260D090", Slot = "14")]
    public void Write(byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=0x260D090");
    }

    [Token(Token = "0x600006A")]
    [Address(RVA = "0x260D100", Offset = "0x260BB00", VA = "0x18260D100", Slot = "15")]
    public void Write(short value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=0x260D100");
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x260D020", Offset = "0x260BA20", VA = "0x18260D020", Slot = "16")]
    public void Write(ushort value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=0x260D020");
    }

    [Token(Token = "0x600006C")]
    [Address(RVA = "0x260D170", Offset = "0x260BB70", VA = "0x18260D170", Slot = "17")]
    public void Write(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=0x260D170");
    }

    [Token(Token = "0x600006D")]
    [Address(RVA = "0x260D170", Offset = "0x260BB70", VA = "0x18260D170", Slot = "18")]
    public void Write(uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=0x260D170");
    }

    [Token(Token = "0x600006E")]
    [Address(RVA = "0x260D1E0", Offset = "0x260BBE0", VA = "0x18260D1E0", Slot = "19")]
    public void Write(long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x260D1E0");
    }

    [Token(Token = "0x600006F")]
    [Address(RVA = "0x260D1E0", Offset = "0x260BBE0", VA = "0x18260D1E0", Slot = "20")]
    public void Write(ulong value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x260D1E0");
    }

    [Token(Token = "0x6000070")]
    [Address(RVA = "0x260D2A0", Offset = "0x260BCA0", VA = "0x18260D2A0", Slot = "21")]
    public void Write(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x260D2A0");
    }

    [Token(Token = "0x6000071")]
    [Address(RVA = "0x260D310", Offset = "0x260BD10", VA = "0x18260D310", Slot = "22")]
    public void Write(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=0x260D310");
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x260D320", Offset = "0x260BD20", VA = "0x18260D320", Slot = "23")]
    public void Write(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000072 token=0x6000072 RVA=0x260D320");
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x260D490", Offset = "0x260BE90", VA = "0x18260D490", Slot = "24")]
    public void Write(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000073 token=0x6000073 RVA=0x260D490");
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x260D5A0", Offset = "0x260BFA0", VA = "0x18260D5A0", Slot = "25")]
    public void Write(Vector2 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=0x260D5A0");
    }

    [Token(Token = "0x6000075")]
    [Address(RVA = "0x260D660", Offset = "0x260C060", VA = "0x18260D660", Slot = "26")]
    public void Write(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x260D660");
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x260D7C0", Offset = "0x260C1C0", VA = "0x18260D7C0", Slot = "27")]
    public void Write(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x260D7C0");
    }

    [Token(Token = "0x6000077")]
    [Address(RVA = "0x260D830", Offset = "0x260C230", VA = "0x18260D830", Slot = "29")]
    public void Write(IBitWriterStream value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x260D830");
    }

    [Token(Token = "0x6000078")]
    [Address(RVA = "0x260DAB0", Offset = "0x260C4B0", VA = "0x18260DAB0", Slot = "30")]
    public void WriteCheck(uint checkNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x260DAB0");
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x260DB50", Offset = "0x260C550", VA = "0x18260DB50", Slot = "31")]
    public void WriteAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x260DB50");
    }

    [Token(Token = "0x600007A")]
    public void Write<TEnum>(TEnum value)
        where TEnum : struct, Enum, IConvertible
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007A token=0x600007A RVA=unavailable");
    }

    [Token(Token = "0x600007B")]
    [Address(RVA = "0x260DBA0", Offset = "0x260C5A0", VA = "0x18260DBA0", Slot = "32")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=0x260DBA0");
    }

    [Token(Token = "0x600007C")]
    [Address(RVA = "0x260DBF0", Offset = "0x260C5F0", VA = "0x18260DBF0", Slot = "63")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=0x260DBF0");
    }

    [Token(Token = "0x600007D")]
    [Address(RVA = "0x260DC40", Offset = "0x260C640", VA = "0x18260DC40", Slot = "38")]
    public void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007D token=0x600007D RVA=0x260DC40");
    }

    [Token(Token = "0x600007E")]
    [Address(RVA = "0x260DC50", Offset = "0x260C650", VA = "0x18260DC50", Slot = "39")]
    public void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007E token=0x600007E RVA=0x260DC50");
    }

    [Token(Token = "0x600007F")]
    [Address(RVA = "0x260DDF0", Offset = "0x260C7F0", VA = "0x18260DDF0", Slot = "40")]
    public void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007F token=0x600007F RVA=0x260DDF0");
    }

    [Token(Token = "0x6000080")]
    [Address(RVA = "0x260DE10", Offset = "0x260C810", VA = "0x18260DE10", Slot = "41")]
    public void SerializeLimitedString(
        ref string value,
        char min,
        char max,
        BitPackingTag tag,
        [Optional] [MetadataOffset(Offset = "0x29E3A1")] uint? maxSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000080 token=0x6000080 RVA=0x260DE10");
    }

    [Token(Token = "0x6000081")]
    [Address(RVA = "0x260DE30", Offset = "0x260C830", VA = "0x18260DE30", Slot = "42")]
    public void SerializeBits(ref uint value, int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000081 token=0x6000081 RVA=0x260DE30");
    }

    [Token(Token = "0x6000082")]
    [Address(RVA = "0x260DEA0", Offset = "0x260C8A0", VA = "0x18260DEA0", Slot = "43")]
    public void SerializeBytes(ref byte[] data, int startIndex, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000082 token=0x6000082 RVA=0x260DEA0");
    }

    [Token(Token = "0x6000083")]
    [Address(RVA = "0x260DEC0", Offset = "0x260C8C0", VA = "0x18260DEC0", Slot = "44")]
    public void SerializeBytesAndSize(ref byte[] data, uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000083 token=0x6000083 RVA=0x260DEC0");
    }

    [Token(Token = "0x6000084")]
    [Address(RVA = "0x260E010", Offset = "0x260CA10", VA = "0x18260E010", Slot = "45")]
    public void Serialize(ref char value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000084 token=0x6000084 RVA=0x260E010");
    }

    [Token(Token = "0x6000085")]
    [Address(RVA = "0x260E080", Offset = "0x260CA80", VA = "0x18260E080", Slot = "46")]
    public void Serialize(ref byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000085 token=0x6000085 RVA=0x260E080");
    }

    [Token(Token = "0x6000086")]
    [Address(RVA = "0x260E0F0", Offset = "0x260CAF0", VA = "0x18260E0F0", Slot = "47")]
    public void Serialize(ref short value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000086 token=0x6000086 RVA=0x260E0F0");
    }

    [Token(Token = "0x6000087")]
    [Address(RVA = "0x260E010", Offset = "0x260CA10", VA = "0x18260E010", Slot = "48")]
    public void Serialize(ref ushort value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000087 token=0x6000087 RVA=0x260E010");
    }

    [Token(Token = "0x6000088")]
    [Address(RVA = "0x260E160", Offset = "0x260CB60", VA = "0x18260E160", Slot = "49")]
    public void Serialize(ref int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000088 token=0x6000088 RVA=0x260E160");
    }

    [Token(Token = "0x6000089")]
    [Address(RVA = "0x260E160", Offset = "0x260CB60", VA = "0x18260E160", Slot = "50")]
    public void Serialize(ref uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000089 token=0x6000089 RVA=0x260E160");
    }

    [Token(Token = "0x600008A")]
    [Address(RVA = "0x260E1D0", Offset = "0x260CBD0", VA = "0x18260E1D0", Slot = "51")]
    public void Serialize(ref long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008A token=0x600008A RVA=0x260E1D0");
    }

    [Token(Token = "0x600008B")]
    [Address(RVA = "0x260E290", Offset = "0x260CC90", VA = "0x18260E290", Slot = "52")]
    public void Serialize(ref ulong value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=0x260E290");
    }

    [Token(Token = "0x600008C")]
    [Address(RVA = "0x260E2A0", Offset = "0x260CCA0", VA = "0x18260E2A0", Slot = "53")]
    public void Serialize(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=0x260E2A0");
    }

    [Token(Token = "0x600008D")]
    [Address(RVA = "0x260E290", Offset = "0x260CC90", VA = "0x18260E290", Slot = "54")]
    public void Serialize(ref double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=0x260E290");
    }

    [Token(Token = "0x600008E")]
    [Address(RVA = "0x260E310", Offset = "0x260CD10", VA = "0x18260E310", Slot = "55")]
    public void Serialize(ref string value, uint? maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=0x260E310");
    }

    [Token(Token = "0x600008F")]
    [Address(RVA = "0x260E540", Offset = "0x260CF40", VA = "0x18260E540", Slot = "56")]
    public void Serialize(ref Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=0x260E540");
    }

    [Token(Token = "0x6000090")]
    [Address(RVA = "0x260E650", Offset = "0x260D050", VA = "0x18260E650", Slot = "57")]
    public void Serialize(ref Vector2 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=0x260E650");
    }

    [Token(Token = "0x6000091")]
    [Address(RVA = "0x260E710", Offset = "0x260D110", VA = "0x18260E710", Slot = "58")]
    public void Serialize(ref Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x260E710");
    }

    [Token(Token = "0x6000092")]
    [Address(RVA = "0x260E870", Offset = "0x260D270", VA = "0x18260E870", Slot = "59")]
    public void Serialize(ref bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=0x260E870");
    }

    [Token(Token = "0x6000093")]
    public void Serialize<TEnum>(ref TEnum value)
        where TEnum : struct, Enum, IConvertible
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=unavailable");
    }

    [Token(Token = "0x6000094")]
    [Address(RVA = "0x260E8E0", Offset = "0x260D2E0", VA = "0x18260E8E0", Slot = "61")]
    public bool SerializeCheck(uint checkNumber, [Optional] string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x260E8E0");
    }

    [Token(Token = "0x6000095")]
    [Address(RVA = "0x260DB50", Offset = "0x260C550", VA = "0x18260DB50", Slot = "62")]
    public void SerializeAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0x260DB50");
    }
}
