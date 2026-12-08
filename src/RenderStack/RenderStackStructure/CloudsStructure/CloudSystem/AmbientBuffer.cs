// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x2000354")]
internal sealed class AmbientBuffer : IDisposable
{
    [Token(Token = "0x4001653")]
    [FieldOffset(Offset = "0x10")]
    private readonly ComputeBuffer _buffer;

    [Token(Token = "0x4001654")]
    [FieldOffset(Offset = "0x18")]
    private SphericalHarmonicsL2 _sourceSH;

    [Token(Token = "0x4001655")]
    [FieldOffset(Offset = "0x84")]
    private Color _color;

    [Token(Token = "0x4001656")]
    [FieldOffset(Offset = "0x94")]
    private bool _ready;

    [Token(Token = "0x600167A")]
    [Address(RVA = "0x4A518C0", Offset = "0x4A502C0", VA = "0x184A518C0")]
    public bool TryUpdate(ISky sky, Gradient ambientGradient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167A token=0x600167A RVA=0x4A518C0");
    }

    [Token(Token = "0x600167B")]
    [Address(RVA = "0x4A51D20", Offset = "0x4A50720", VA = "0x184A51D20")]
    private void Upload(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167B token=0x600167B RVA=0x4A51D20");
    }

    [Token(Token = "0x600167C")]
    [Address(RVA = "0x4A520C0", Offset = "0x4A50AC0", VA = "0x184A520C0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167C token=0x600167C RVA=0x4A520C0");
    }

    [Token(Token = "0x600167D")]
    [Address(RVA = "0xC02640", Offset = "0xC01040", VA = "0x180C02640")]
    public static implicit operator ComputeBuffer(AmbientBuffer ambientBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167D token=0x600167D RVA=0xC02640");
    }

    [Token(Token = "0x600167E")]
    [Address(RVA = "0x4A520F0", Offset = "0x4A50AF0", VA = "0x184A520F0")]
    public AmbientBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167E token=0x600167E RVA=0x4A520F0");
    }
}
