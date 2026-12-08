// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AmplifyImpostors;

[Token(Token = "0x20042F8")]
[CreateAssetMenu(fileName = "New Impostor", order = 85)]
public class AmplifyImpostorAsset : ScriptableObject
{
    [Token(Token = "0x4015A11")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public Material Material;

    [Token(Token = "0x4015A12")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public Mesh Mesh;

    [Token(Token = "0x4015A13")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspector]
    [SerializeField]
    public int Version;

    [Token(Token = "0x4015A14")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    public ImpostorType ImpostorType;

    [Token(Token = "0x4015A15")]
    [FieldOffset(Offset = "0x30")]
    [HideInInspector]
    [SerializeField]
    public bool LockedSizes;

    [Token(Token = "0x4015A16")]
    [FieldOffset(Offset = "0x34")]
    [HideInInspector]
    [SerializeField]
    public int SelectedSize;

    [Token(Token = "0x4015A17")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public Vector2 TexSize;

    [Token(Token = "0x4015A18")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspector]
    [SerializeField]
    public bool DecoupleAxisFrames;

    [Token(Token = "0x4015A19")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(1f, 32f)]
    public int HorizontalFrames;

    [Token(Token = "0x4015A1A")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(1f, 33f)]
    public int VerticalFrames;

    [Token(Token = "0x4015A1B")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Range(0f, 64f)]
    public int PixelPadding;

    [Token(Token = "0x4015A1C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(4f, 16f)]
    public int MaxVertices;

    [Token(Token = "0x4015A1D")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [Range(0f, 0.2f)]
    public float Tolerance;

    [Token(Token = "0x4015A1E")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    public float NormalScale;

    [Token(Token = "0x4015A1F")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public Vector2[] ShapePoints;

    [Token(Token = "0x4015A20")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    public AmplifyImpostorBakePreset Preset;

    [Token(Token = "0x4015A21")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    public List<TextureOutput> OverrideOutput;

    [Token(Token = "0x601961B")]
    [Address(RVA = "0x1A60F30", Offset = "0x1A5F930", VA = "0x181A60F30")]
    public AmplifyImpostorAsset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601961B token=0x601961B RVA=0x1A60F30");
    }
}
