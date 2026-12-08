// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CD1")]
public interface IBaseHealthController
{
    [Token(Token = "0x17002AAC")]
    ValueStruct Hydration
    {
        [Token(Token = "0x60115A1")]
        get;
    }

    [Token(Token = "0x17002AAD")]
    ValueStruct Energy
    {
        [Token(Token = "0x60115A2")]
        get;
    }

    [Token(Token = "0x17002AAE")]
    ValueStruct Temperature
    {
        [Token(Token = "0x60115A3")]
        get;
    }

    [Token(Token = "0x17002AAF")]
    ValueStruct Poison
    {
        [Token(Token = "0x60115A4")]
        get;
    }

    [Token(Token = "0x60115A5")]
    ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false);
}
