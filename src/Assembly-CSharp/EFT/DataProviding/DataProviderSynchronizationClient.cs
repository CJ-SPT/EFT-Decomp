// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.DataProviding;

[Token(Token = "0x2003467")]
public class DataProviderSynchronizationClient
{
    [Token(Token = "0x4010C1B")]
    [FieldOffset(Offset = "0x10")]
    private IBitWriterStream _packetStream;

    [Token(Token = "0x4010C1C")]
    [FieldOffset(Offset = "0x18")]
    private ArraySegment<byte> _packet;

    [Token(Token = "0x4010C1D")]
    [FieldOffset(Offset = "0x28")]
    private ClientPlayer _clientPlayer;

    [Token(Token = "0x4010C1E")]
    [FieldOffset(Offset = "0x0")]
    private static DataProviderSynchronizationClient _dataProviderSynchronizationClient;

    [Token(Token = "0x6013DBE")]
    [Address(RVA = "0x12B4BB0", Offset = "0x12B35B0", VA = "0x1812B4BB0")]
    private DataProviderSynchronizationClient(ClientPlayer clientPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DBE token=0x6013DBE RVA=0x12B4BB0");
    }

    [Token(Token = "0x6013DBF")]
    [Address(RVA = "0x12B4E20", Offset = "0x12B3820", VA = "0x1812B4E20")]
    public static void Initialize(ClientPlayer clientPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DBF token=0x6013DBF RVA=0x12B4E20");
    }

    [Token(Token = "0x6013DC0")]
    [Address(RVA = "0x12B50C0", Offset = "0x12B3AC0", VA = "0x1812B50C0")]
    private void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC0 token=0x6013DC0 RVA=0x12B50C0");
    }

    [Token(Token = "0x6013DC1")]
    [Address(RVA = "0x12B53E0", Offset = "0x12B3DE0", VA = "0x1812B53E0")]
    private ArraySegment<byte> CreatePacket(bool fullData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC1 token=0x6013DC1 RVA=0x12B53E0");
    }

    [Token(Token = "0x6013DC2")]
    [Address(RVA = "0x12B5530", Offset = "0x12B3F30", VA = "0x1812B5530")]
    private void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC2 token=0x6013DC2 RVA=0x12B5530");
    }
}
