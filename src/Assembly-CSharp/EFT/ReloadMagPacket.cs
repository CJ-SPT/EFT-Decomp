// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B55")]
public struct ReloadMagPacket
{
    [Token(Token = "0x4009F3A")]
    [FieldOffset(Offset = "0x0")]
    public bool Reload;

    [Token(Token = "0x4009F3B")]
    [FieldOffset(Offset = "0x8")]
    public string MagId;

    [Token(Token = "0x4009F3C")]
    [FieldOffset(Offset = "0x10")]
    public byte[] LocationDescription;

    [Token(Token = "0x600B29B")]
    [Address(RVA = "0x836700", Offset = "0x835100", VA = "0x180836700")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B29B token=0x600B29B RVA=0x836700");
    }

    [Token(Token = "0x600B29C")]
    [Address(RVA = "0x8367F0", Offset = "0x8351F0", VA = "0x1808367F0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B29C token=0x600B29C RVA=0x8367F0");
    }

    [Token(Token = "0x600B29D")]
    [Address(RVA = "0x836980", Offset = "0x835380", VA = "0x180836980")]
    public static void DeserializeDiffUsing(IBitReaderStream reader, ref ReloadMagPacket reloadMagPacket, ReloadMagPacket reloadMagPacket1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B29D token=0x600B29D RVA=0x836980");
    }

    [Token(Token = "0x600B29E")]
    [Address(RVA = "0x8369A0", Offset = "0x8353A0", VA = "0x1808369A0")]
    public static void SerializeDiffUsing(IBitWriterStream writer, ReloadMagPacket reloadMagPacket, ReloadMagPacket reloadMagPacket1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B29E token=0x600B29E RVA=0x8369A0");
    }

    [Token(Token = "0x600B29F")]
    [Address(RVA = "0x8369C0", Offset = "0x8353C0", VA = "0x1808369C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B29F token=0x600B29F RVA=0x8369C0");
    }
}
