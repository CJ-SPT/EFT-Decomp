// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.VolumePropagation.Rendering;

[Token(Token = "0x2002786")]
public interface IVolumeRenderer : IDisposable
{
    [Token(Token = "0x1700240D")]
    float DistanceToCamera
    {
        [Token(Token = "0x600F76B")]
        get;
    }

    [Token(Token = "0x1700240E")]
    bool FadeoutComplete
    {
        [Token(Token = "0x600F76F")]
        get;
    }

    [Token(Token = "0x600F76C")]
    void AppendVoxels(IReadOnlyList<VoxelUnit> voxels, int fromIndex, int count);

    [Token(Token = "0x600F76D")]
    void Update();

    [Token(Token = "0x600F76E")]
    void StartFadeout();
}
