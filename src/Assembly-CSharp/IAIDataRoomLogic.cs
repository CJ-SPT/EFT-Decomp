// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20005E5")]
public interface IAIDataRoomLogic
{
    [Token(Token = "0x6002C4D")]
    void AddRoom(ISpatialRoom room);

    [Token(Token = "0x6002C4E")]
    void RemoveRoom(ISpatialRoom room);

    [Token(Token = "0x6002C4F")]
    bool HaveRoom();

    [Token(Token = "0x6002C50")]
    List<ISpatialPortal> GetPortals();
}
