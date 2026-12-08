// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.CrosshairFeatureStructure;

[Token(Token = "0x200034D")]
public interface ICrosshairFeature : IFeature
{
    [Token(Token = "0x17000834")]
    bool IsEnabled
    {
        [Token(Token = "0x6001643")]
        get;
        [Token(Token = "0x6001644")]
        set;
    }

    [Token(Token = "0x17000835")]
    bool UseGeometryShrinking
    {
        [Token(Token = "0x6001645")]
        get;
        [Token(Token = "0x6001646")]
        set;
    }

    [Token(Token = "0x6001647")]
    void SetRenderer(SkinnedMeshRenderer renderer);

    [Token(Token = "0x6001648")]
    void SetCrosshair(bool enabled, [Optional] Mesh mesh);

    [Token(Token = "0x6001649")]
    void SetRasterizationProperties(float shrinkSize, float minPixelCullSize);

    [Token(Token = "0x600164A")]
    void UpdateTransform(Vector3 position, Vector3 rotation, float scale);
}
