// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000309")]
public interface IDetails : IRenderStackObjectHost<DetailAuthoring>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x170007DF")]
    bool CastShadows
    {
        [Token(Token = "0x600149E")]
        get;
        [Token(Token = "0x600149F")]
        set;
    }

    [Token(Token = "0x60014A0")]
    void SetTrample(Vector3 position, Vector3 direction);
}
