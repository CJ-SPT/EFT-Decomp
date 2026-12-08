// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001CB")]
public interface IImpostors : IRenderStackObjectHost<Impostor>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x17000568")]
    int MipLimit
    {
        [Token(Token = "0x6000CC3")]
        get;
        [Token(Token = "0x6000CC4")]
        set;
    }

    [Token(Token = "0x17000569")]
    bool IsEnabled
    {
        [Token(Token = "0x6000CC5")]
        get;
        [Token(Token = "0x6000CC6")]
        set;
    }

    [Token(Token = "0x1700056A")]
    ImpostorsStatus Status
    {
        [Token(Token = "0x6000CC7")]
        get;
    }
}
