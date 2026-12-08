// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AB")]
public interface IFeatureSet
{
    [Token(Token = "0x60018AF")]
    T Get<T>()
        where T : class, IFeature;
}
