// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Comfort.Communication.Core;

[Token(Token = "0x20000B5")]
[RemoteProcedure]
public interface IRemoteCommunicator
{
    [Token(Token = "0x600037A")]
    void Validate(CommunicatorDefinition definition);

    [Token(Token = "0x600037B")]
    void Register(CommunicationId id, bool unreliable);

    [Token(Token = "0x600037C")]
    void Register(CommunicationId[] reliableIds, CommunicationId[] unreliableIds);

    [Token(Token = "0x600037D")]
    void Unregister(CommunicationId id);

    [Token(Token = "0x600037E")]
    void Unregister(CommunicationId[] ids);
}
