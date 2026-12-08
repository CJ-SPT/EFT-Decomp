// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x2001070")]
[ChatRPC]
[Obfuscation(Exclude = true)]
public interface IChatMember
{
    [Token(Token = "0x6006D7E")]
    void Receive(Message message);

    [Token(Token = "0x6006D7F")]
    void ReceiveReplay(Message message, Message replayMessage);

    [Token(Token = "0x6006D80")]
    void Add(ChatRoomMember[] members);

    [Token(Token = "0x6006D81")]
    void Remove(string[] members);

    [Token(Token = "0x6006D82")]
    void SetBanned(string memberId, DateTime toDateTime);

    [Token(Token = "0x6006D83")]
    void SetUnbanned(string memberId);

    [Token(Token = "0x6006D84")]
    void Drop();
}
