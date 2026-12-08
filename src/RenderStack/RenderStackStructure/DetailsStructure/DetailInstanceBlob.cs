// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D3")]
internal static class DetailInstanceBlob
{
    [Token(Token = "0x20002D4")]
    public readonly struct Reader
    {
        [Token(Token = "0x40012B1")]
        [FieldOffset(Offset = "0x0")]
        private readonly unsafe byte* _bytes;

        [Token(Token = "0x40012B2")]
        [FieldOffset(Offset = "0x8")]
        public readonly int Length;

        [Token(Token = "0x6001301")]
        [Address(RVA = "0x32F9370", Offset = "0x32F7D70", VA = "0x1832F9370")]
        public unsafe Reader(byte* bytes, int length)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001301 token=0x6001301 RVA=0x32F9370");
        }

        [Token(Token = "0x6001302")]
        public T Read<T>(int offset)
            where T : struct
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001302 token=0x6001302 RVA=unavailable");
        }

        [Token(Token = "0x6001303")]
        [Address(RVA = "0x4B7CEA0", Offset = "0x4B7B8A0", VA = "0x184B7CEA0")]
        public int ReadInt32(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001303 token=0x6001303 RVA=0x4B7CEA0");
        }

        [Token(Token = "0x6001304")]
        [Address(RVA = "0x4B7CF00", Offset = "0x4B7B900", VA = "0x184B7CF00")]
        public float ReadSingle(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001304 token=0x6001304 RVA=0x4B7CF00");
        }
    }

    [Token(Token = "0x40012AF")]
    public const int HeaderSize = 12;

    [Token(Token = "0x40012B0")]
    public const int MaxCount = 134217728;

    [Token(Token = "0x60012FF")]
    [Address(RVA = "0x4B7CD30", Offset = "0x4B7B730", VA = "0x184B7CD30")]
    public static int MakeMagic(char a, char b, char c, char d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FF token=0x60012FF RVA=0x4B7CD30");
    }

    [Token(Token = "0x6001300")]
    [Address(RVA = "0x4B7CD50", Offset = "0x4B7B750", VA = "0x184B7CD50")]
    public static bool TryReadHeader(byte[] bytes, int expectedMagic, int expectedVersion, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001300 token=0x6001300 RVA=0x4B7CD50");
    }
}
