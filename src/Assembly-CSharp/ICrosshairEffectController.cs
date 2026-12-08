// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x2000A3B")]
public interface ICrosshairEffectController
{
    [Token(Token = "0x17000B3D")]
    bool IsEnabled
    {
        [Token(Token = "0x60048AA")]
        get;
    }

    [Token(Token = "0x60048AB")]
    void Initialize();

    [Token(Token = "0x60048AC")]
    void SetOpticSight(IOpticSight opticSight);
}
