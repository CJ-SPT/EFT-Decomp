// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200033B")]
public interface ISpatialRoom
{
    [Token(Token = "0x170004D2")]
    short ID
    {
        [Token(Token = "0x60014FF")]
        get;
    }

    [Token(Token = "0x6001500")]
    List<ISpatialPortal> GetPortals();
}
