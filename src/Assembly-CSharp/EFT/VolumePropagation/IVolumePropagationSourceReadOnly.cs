// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002770")]
public interface IVolumePropagationSourceReadOnly
{
    [Token(Token = "0x170023CD")]
    int SourceId
    {
        [Token(Token = "0x600F696")]
        get;
    }

    [Token(Token = "0x170023CE")]
    Vector3 Position
    {
        [Token(Token = "0x600F697")]
        get;
    }

    [Token(Token = "0x170023CF")]
    float Lifetime
    {
        [Token(Token = "0x600F698")]
        get;
    }

    [Token(Token = "0x170023D0")]
    float CurrentReachRadius
    {
        [Token(Token = "0x600F699")]
        get;
    }

    [Token(Token = "0x170023D1")]
    bool IsAlive
    {
        [Token(Token = "0x600F69A")]
        get;
    }

    [Token(Token = "0x170023D2")]
    IVolumePropagationSettings Settings
    {
        [Token(Token = "0x600F69B")]
        get;
    }

    [Token(Token = "0x170023D3")]
    byte PresetId
    {
        [Token(Token = "0x600F69C")]
        get;
    }

    [Token(Token = "0x170023D4")]
    IReadOnlyList<VoxelUnit> RenderableVoxels
    {
        [Token(Token = "0x600F69D")]
        get;
    }

    [Token(Token = "0x600F69E")]
    bool IsFilled(int x, int y, int z);
}
