// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20016DC")]
public interface IAbstractSession
{
    [Token(Token = "0x1700162C")]
    NetworkConnection Connection
    {
        [Token(Token = "0x60094EE")]
        get;
    }

    [Token(Token = "0x60094EF")]
    void AddMessageListener(NetworkMessageType messageType, Action listener);

    [Token(Token = "0x60094F0")]
    void AddMessageListener(NetworkMessageType messageType, Action<byte[], int> listener);

    [Token(Token = "0x60094F1")]
    void AddMessageListener(NetworkMessageType messageType, Action<NetworkMessage> listener);

    [Token(Token = "0x60094F2")]
    void AddMessageListener(NetworkMessageType messageType, Action<NetworkChannel, short, byte[], int> listener);

    [Token(Token = "0x60094F3")]
    void RemoveMessageListener(NetworkMessageType messageType);

    [Token(Token = "0x60094F4")]
    void Send(NetworkChannel channel, NetworkMessageType messageType);

    [Token(Token = "0x60094F5")]
    void Send(NetworkChannel channel, NetworkMessageType messageType, ISerializableMessage message);

    [Token(Token = "0x60094F6")]
    void Send(NetworkChannel channel, NetworkMessageType messageType, ArraySegment<byte> buffer);

    [Token(Token = "0x60094F7")]
    void Send(NetworkChannel channel, NetworkMessageType messageType, byte[] buffer, int bufferOffset, int bufferCount);
}
