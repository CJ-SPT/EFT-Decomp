// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.PrecipitationOcclusionStructure;

[Token(Token = "0x2000180")]
public interface IPrecipitationOcclusion : IFeature
{
    [Token(Token = "0x17000456")]
    bool Enable
    {
        [Token(Token = "0x6000A7A")]
        get;
        [Token(Token = "0x6000A7B")]
        set;
    }

    [Token(Token = "0x6000A7C")]
    void ProvideMesh(Mesh mesh);

    [Token(Token = "0x6000A7D")]
    void ProvideBounds(Bounds bounds);

    [Token(Token = "0x6000A7E")]
    bool CheckIfCameraUnderRain(Transform transform, MeshCollider collider);
}
