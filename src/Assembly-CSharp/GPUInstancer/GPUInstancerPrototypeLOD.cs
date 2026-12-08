// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001334")]
public class GPUInstancerPrototypeLOD
{
    [Token(Token = "0x40075E9")]
    [FieldOffset(Offset = "0x10")]
    public List<GPUInstancerRenderer> renderers;

    [Token(Token = "0x40075EA")]
    [FieldOffset(Offset = "0x18")]
    public ComputeBuffer transformationMatrixAppendBuffer;

    [Token(Token = "0x40075EB")]
    [FieldOffset(Offset = "0x20")]
    public ComputeBuffer shadowAppendBuffer;

    [Token(Token = "0x40075EC")]
    [FieldOffset(Offset = "0x28")]
    public bool excludeBounds;

    [Token(Token = "0x40075ED")]
    [FieldOffset(Offset = "0x30")]
    public RenderTexture transformationMatrixAppendTexture;

    [Token(Token = "0x40075EE")]
    [FieldOffset(Offset = "0x38")]
    public RenderTexture shadowAppendTexture;

    [Token(Token = "0x170012AA")]
    public int argsBufferOffset
    {
        [Token(Token = "0x6007C8A")]
        [Address(RVA = "0x22A20A0", Offset = "0x22A0AA0", VA = "0x1822A20A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8A token=0x6007C8A RVA=0x22A20A0"); }
    }

    [Token(Token = "0x6007C8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GPUInstancerPrototypeLOD()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8B token=0x6007C8B RVA=0x6C2000");
    }
}
