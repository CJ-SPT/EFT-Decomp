// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;

[Token(Token = "0x2000A3A")]
public interface ICloudController
{
    [Token(Token = "0x17000B3C")]
    CloudLayer Settings
    {
        [Token(Token = "0x60048A8")]
        get;
        [Token(Token = "0x60048A9")]
        set;
    }

    [Token(Token = "0x60048A5")]
    void OnDisable();

    [Token(Token = "0x60048A6")]
    void OnEnable();

    [Token(Token = "0x60048A7")]
    void Apply();
}
