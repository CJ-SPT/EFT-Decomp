// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x200138B")]
public class TurbulenceParticleAffector : ParticleAffector
{
    [Token(Token = "0x200138C")]
    public enum NoiseType
    {
        [Token(Token = "0x40077EC")]
        PseudoPerlin,

        [Token(Token = "0x40077ED")]
        Perlin,

        [Token(Token = "0x40077EE")]
        Simplex,

        [Token(Token = "0x40077EF")]
        OctavePerlin,

        [Token(Token = "0x40077F0")]
        OctaveSimplex,
    }

    [Token(Token = "0x40077DE")]
    [FieldOffset(Offset = "0xC0")]
    [Header("Affector Controls")]
    public float speed;

    [Token(Token = "0x40077DF")]
    [FieldOffset(Offset = "0xC4")]
    [Range(0f, 8f)]
    public float frequency;

    [Token(Token = "0x40077E0")]
    [FieldOffset(Offset = "0xC8")]
    public NoiseType noiseType;

    [Token(Token = "0x40077E1")]
    [FieldOffset(Offset = "0xCC")]
    [Header("Octave Variant-Only Controls")]
    [Range(1f, 8f)]
    public int octaves;

    [Token(Token = "0x40077E2")]
    [FieldOffset(Offset = "0xD0")]
    [Range(0f, 4f)]
    public float lacunarity;

    [Token(Token = "0x40077E3")]
    [FieldOffset(Offset = "0xD4")]
    [Range(0f, 1f)]
    public float persistence;

    [Token(Token = "0x40077E4")]
    [FieldOffset(Offset = "0xD8")]
    private float time;

    [Token(Token = "0x40077E5")]
    [FieldOffset(Offset = "0xDC")]
    private float randomX;

    [Token(Token = "0x40077E6")]
    [FieldOffset(Offset = "0xE0")]
    private float randomY;

    [Token(Token = "0x40077E7")]
    [FieldOffset(Offset = "0xE4")]
    private float randomZ;

    [Token(Token = "0x40077E8")]
    [FieldOffset(Offset = "0xE8")]
    private float offsetX;

    [Token(Token = "0x40077E9")]
    [FieldOffset(Offset = "0xEC")]
    private float offsetY;

    [Token(Token = "0x40077EA")]
    [FieldOffset(Offset = "0xF0")]
    private float offsetZ;

    [Token(Token = "0x6007EAA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAA token=0x6007EAA RVA=0x6C2000");
    }

    [Token(Token = "0x6007EAB")]
    [Address(RVA = "0x230F2D0", Offset = "0x230DCD0", VA = "0x18230F2D0", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAB token=0x6007EAB RVA=0x230F2D0");
    }

    [Token(Token = "0x6007EAC")]
    [Address(RVA = "0x230F3F0", Offset = "0x230DDF0", VA = "0x18230F3F0", Slot = "8")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAC token=0x6007EAC RVA=0x230F3F0");
    }

    [Token(Token = "0x6007EAD")]
    [Address(RVA = "0x230F450", Offset = "0x230DE50", VA = "0x18230F450", Slot = "9")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAD token=0x6007EAD RVA=0x230F450");
    }

    [Token(Token = "0x6007EAE")]
    [Address(RVA = "0x230F4C0", Offset = "0x230DEC0", VA = "0x18230F4C0", Slot = "7")]
    protected override Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAE token=0x6007EAE RVA=0x230F4C0");
    }

    [Token(Token = "0x6007EAF")]
    [Address(RVA = "0x230FC30", Offset = "0x230E630", VA = "0x18230FC30", Slot = "10")]
    protected override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EAF token=0x6007EAF RVA=0x230FC30");
    }

    [Token(Token = "0x6007EB0")]
    [Address(RVA = "0x230FCE0", Offset = "0x230E6E0", VA = "0x18230FCE0")]
    public TurbulenceParticleAffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EB0 token=0x6007EB0 RVA=0x230FCE0");
    }
}
