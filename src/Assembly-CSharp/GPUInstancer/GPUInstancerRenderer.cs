// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001335")]
public class GPUInstancerRenderer
{
    [Token(Token = "0x40075EF")]
    [FieldOffset(Offset = "0x10")]
    public Mesh mesh;

    [Token(Token = "0x40075F0")]
    [FieldOffset(Offset = "0x18")]
    public List<Material> materials;

    [Token(Token = "0x40075F1")]
    [FieldOffset(Offset = "0x20")]
    public Matrix4x4 transformOffset;

    [Token(Token = "0x40075F2")]
    [FieldOffset(Offset = "0x60")]
    public int argsBufferOffset;

    [Token(Token = "0x40075F3")]
    [FieldOffset(Offset = "0x68")]
    public MaterialPropertyBlock mpb;

    [Token(Token = "0x40075F4")]
    [FieldOffset(Offset = "0x70")]
    public MaterialPropertyBlock shadowMPB;

    [Token(Token = "0x40075F5")]
    [FieldOffset(Offset = "0x78")]
    public int layer;

    [Token(Token = "0x40075F6")]
    [FieldOffset(Offset = "0x7C")]
    public bool castShadows;

    [Token(Token = "0x40075F7")]
    [FieldOffset(Offset = "0x80")]
    public Renderer rendererRef;

    [Token(Token = "0x6007C8C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GPUInstancerRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8C token=0x6007C8C RVA=0x6C2000");
    }
}
