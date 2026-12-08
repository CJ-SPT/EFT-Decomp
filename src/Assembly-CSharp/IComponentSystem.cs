// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A18")]
public interface IComponentSystem<T>
    where T : IComponent
{
    [Token(Token = "0x600481C")]
    void Register(T component);

    [Token(Token = "0x600481D")]
    void Unregister(T component);
}
