// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Microsoft.Extensions.ObjectPool;

namespace EFT;

[Token(Token = "0x2001AF3")]
public class Client2ServerPacketArrayPoolCreationPolicy : PooledObjectPolicy<Client2ServerPacket[]>
{
    [Token(Token = "0x4009D4E")]
    public const int CLIENT_INPUT_PACKETS_QUEUE_BLOCK_SIZE = 256;

    [Token(Token = "0x4009D4F")]
    public const int CLIENT_INPUT_PACKETS_QUEUE_MAX_LENGTH = 5000;

    [Token(Token = "0x600B105")]
    [Address(RVA = "0x819880", Offset = "0x818280", VA = "0x180819880", Slot = "6")]
    public override Client2ServerPacket[] Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B105 token=0x600B105 RVA=0x819880");
    }

    [Token(Token = "0x600B106")]
    [Address(RVA = "0x8198C0", Offset = "0x8182C0", VA = "0x1808198C0", Slot = "7")]
    public override bool Return(Client2ServerPacket[] obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B106 token=0x600B106 RVA=0x8198C0");
    }

    [Token(Token = "0x600B107")]
    [Address(RVA = "0x8198F0", Offset = "0x8182F0", VA = "0x1808198F0")]
    public Client2ServerPacketArrayPoolCreationPolicy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B107 token=0x600B107 RVA=0x8198F0");
    }
}
