// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200277A")]
public struct VolumeInitialSourceState
{
    [Token(Token = "0x400DD64")]
    [FieldOffset(Offset = "0x0")]
    public int SourceId;

    [Token(Token = "0x400DD65")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Position;

    [Token(Token = "0x400DD66")]
    [FieldOffset(Offset = "0x10")]
    public byte PresetId;

    [Token(Token = "0x400DD67")]
    [FieldOffset(Offset = "0x18")]
    public List<VoxelUnit> Renderable;
}
