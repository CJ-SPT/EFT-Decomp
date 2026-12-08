// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Builds;

[Token(Token = "0x2002455")]
public interface IBuild
{
    [Token(Token = "0x17002128")]
    MongoID Id
    {
        [Token(Token = "0x600E560")]
        get;
    }

    [Token(Token = "0x17002129")]
    string Name
    {
        [Token(Token = "0x600E561")]
        get;
    }

    [Token(Token = "0x1700212A")]
    EEquipmentBuildType BuildType
    {
        [Token(Token = "0x600E562")]
        get;
    }
}
