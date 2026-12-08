// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x2001475")]
public interface ISpecification
{
    [Token(Token = "0x1700135D")]
    float Value
    {
        [Token(Token = "0x600838B")]
        get;
        [Token(Token = "0x600838C")]
        set;
    }

    [Token(Token = "0x600838D")]
    string GetStringValue(string postfix = "");

    [Token(Token = "0x600838E")]
    string GetFullStringValue(string displayName);
}
