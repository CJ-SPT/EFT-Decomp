// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.CameraControl;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A3C")]
public interface ICrosshairOpticController
{
    [Token(Token = "0x17000B3E")]
    bool IsEnabled
    {
        [Token(Token = "0x60048AD")]
        get;
    }

    [Token(Token = "0x17000B3F")]
    SkinnedMeshRenderer Renderer
    {
        [Token(Token = "0x60048AE")]
        get;
    }

    [Token(Token = "0x60048AF")]
    void SetCrosshair(OpticSight opticSight);

    [Token(Token = "0x60048B0")]
    void UpdateTransform(Vector3 position, Vector3 rotation, float scale);

    [Token(Token = "0x60048B1")]
    void SetBlendShapeWeight(int index, float to);
}
