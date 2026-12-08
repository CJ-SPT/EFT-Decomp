// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001394")]
[AddComponentMenu("Effects/Particle Force Fields/Turbulence Particle Force Field")]
public class TurbulenceParticleForceField : ParticleForceField
{
    [Token(Token = "0x2001395")]
    public enum NoiseType
    {
        [Token(Token = "0x4007832")]
        PseudoPerlin,

        [Token(Token = "0x4007833")]
        Perlin,

        [Token(Token = "0x4007834")]
        Simplex,

        [Token(Token = "0x4007835")]
        OctavePerlin,

        [Token(Token = "0x4007836")]
        OctaveSimplex,
    }

    [Token(Token = "0x4007824")]
    [FieldOffset(Offset = "0xC0")]
    [Header("ForceField Controls")]
    [Tooltip("Noise texture mutation speed.")]
    public float scrollSpeed;

    [Token(Token = "0x4007825")]
    [FieldOffset(Offset = "0xC4")]
    [Range(0f, 8f)]
    [Tooltip("Noise texture detail amplifier.")]
    public float frequency;

    [Token(Token = "0x4007826")]
    [FieldOffset(Offset = "0xC8")]
    public NoiseType noiseType;

    [Token(Token = "0x4007827")]
    [FieldOffset(Offset = "0xCC")]
    [Header("Octave Variant-Only Controls")]
    [Range(1f, 8f)]
    [Tooltip("Overlapping noise iterations. 1 = no additional iterations.")]
    public int octaves;

    [Token(Token = "0x4007828")]
    [FieldOffset(Offset = "0xD0")]
    [Range(0f, 4f)]
    [Tooltip("Frequency scale per-octave. Can be used to change the overlap every iteration.")]
    public float octaveMultiplier;

    [Token(Token = "0x4007829")]
    [FieldOffset(Offset = "0xD4")]
    [Range(0f, 1f)]
    [Tooltip("Amplitude scale per-octave. Can be used to change the overlap every iteration.")]
    public float octaveScale;

    [Token(Token = "0x400782A")]
    [FieldOffset(Offset = "0xD8")]
    private float time;

    [Token(Token = "0x400782B")]
    [FieldOffset(Offset = "0xDC")]
    private float randomX;

    [Token(Token = "0x400782C")]
    [FieldOffset(Offset = "0xE0")]
    private float randomY;

    [Token(Token = "0x400782D")]
    [FieldOffset(Offset = "0xE4")]
    private float randomZ;

    [Token(Token = "0x400782E")]
    [FieldOffset(Offset = "0xE8")]
    private float offsetX;

    [Token(Token = "0x400782F")]
    [FieldOffset(Offset = "0xEC")]
    private float offsetY;

    [Token(Token = "0x4007830")]
    [FieldOffset(Offset = "0xF0")]
    private float offsetZ;

    [Token(Token = "0x6007EE0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE0 token=0x6007EE0 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EE1")]
    [Address(RVA = "0x2316AD0", Offset = "0x23154D0", VA = "0x182316AD0", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE1 token=0x6007EE1 RVA=0x2316AD0");
    }

    [Token(Token = "0x6007EE2")]
    [Address(RVA = "0x230F3F0", Offset = "0x230DDF0", VA = "0x18230F3F0", Slot = "8")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE2 token=0x6007EE2 RVA=0x230F3F0");
    }

    [Token(Token = "0x6007EE3")]
    [Address(RVA = "0x2316BF0", Offset = "0x23155F0", VA = "0x182316BF0", Slot = "9")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE3 token=0x6007EE3 RVA=0x2316BF0");
    }

    [Token(Token = "0x6007EE4")]
    [Address(RVA = "0x2316C60", Offset = "0x2315660", VA = "0x182316C60", Slot = "7")]
    protected override Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE4 token=0x6007EE4 RVA=0x2316C60");
    }

    [Token(Token = "0x6007EE5")]
    [Address(RVA = "0x230FC30", Offset = "0x230E630", VA = "0x18230FC30", Slot = "10")]
    protected override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE5 token=0x6007EE5 RVA=0x230FC30");
    }

    [Token(Token = "0x6007EE6")]
    [Address(RVA = "0x23173D0", Offset = "0x2315DD0", VA = "0x1823173D0")]
    public TurbulenceParticleForceField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE6 token=0x6007EE6 RVA=0x23173D0");
    }
}
