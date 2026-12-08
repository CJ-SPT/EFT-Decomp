// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000118")]
public interface IVolumetricLight : IRenderStackObjectHost<VolumetricLight>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x17000341")]
    bool IsEnabled
    {
        [Token(Token = "0x600079D")]
        get;
        [Token(Token = "0x600079E")]
        set;
    }

    [Token(Token = "0x17000342")]
    VolumetricResolution Resolution
    {
        [Token(Token = "0x600079F")]
        get;
        [Token(Token = "0x60007A0")]
        set;
    }
}
