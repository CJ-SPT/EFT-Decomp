// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001398")]
[RequireComponent(typeof(ParticleSystem))]
[AddComponentMenu("Effects/Particle Plexus")]
public class ParticlePlexus : MonoBehaviour
{
    [Token(Token = "0x4007841")]
    [FieldOffset(Offset = "0x20")]
    public float maxDistance;

    [Token(Token = "0x4007842")]
    [FieldOffset(Offset = "0x24")]
    public int maxConnections;

    [Token(Token = "0x4007843")]
    [FieldOffset(Offset = "0x28")]
    public int maxLineRenderers;

    [Token(Token = "0x4007844")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float widthFromParticle;

    [Token(Token = "0x4007845")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float colourFromParticle;

    [Token(Token = "0x4007846")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float alphaFromParticle;

    [Token(Token = "0x4007847")]
    [FieldOffset(Offset = "0x38")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x4007848")]
    [FieldOffset(Offset = "0x40")]
    private ParticleSystem.Particle[] particles;

    [Token(Token = "0x4007849")]
    [FieldOffset(Offset = "0x48")]
    private Vector3[] particlePositions;

    [Token(Token = "0x400784A")]
    [FieldOffset(Offset = "0x50")]
    private Color[] particleColours;

    [Token(Token = "0x400784B")]
    [FieldOffset(Offset = "0x58")]
    private float[] particleSizes;

    [Token(Token = "0x400784C")]
    [FieldOffset(Offset = "0x60")]
    private ParticleSystem.MainModule particleSystemMainModule;

    [Token(Token = "0x400784D")]
    [FieldOffset(Offset = "0x68")]
    public LineRenderer lineRendererTemplate;

    [Token(Token = "0x400784E")]
    [FieldOffset(Offset = "0x70")]
    private List<LineRenderer> lineRenderers;

    [Token(Token = "0x400784F")]
    [FieldOffset(Offset = "0x78")]
    private Transform _transform;

    [Token(Token = "0x4007850")]
    [FieldOffset(Offset = "0x80")]
    [Header("General Performance Settings")]
    [Range(0f, 1f)]
    public float delay;

    [Token(Token = "0x4007851")]
    [FieldOffset(Offset = "0x84")]
    private float timer;

    [Token(Token = "0x4007852")]
    [FieldOffset(Offset = "0x88")]
    public bool alwaysUpdate;

    [Token(Token = "0x4007853")]
    [FieldOffset(Offset = "0x89")]
    private bool visible;

    [Token(Token = "0x6007EF5")]
    [Address(RVA = "0x23189B0", Offset = "0x23173B0", VA = "0x1823189B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF5 token=0x6007EF5 RVA=0x23189B0");
    }

    [Token(Token = "0x6007EF6")]
    [Address(RVA = "0x2318B70", Offset = "0x2317570", VA = "0x182318B70")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF6 token=0x6007EF6 RVA=0x2318B70");
    }

    [Token(Token = "0x6007EF7")]
    [Address(RVA = "0x2318CE0", Offset = "0x23176E0", VA = "0x182318CE0")]
    private void OnBecameVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF7 token=0x6007EF7 RVA=0x2318CE0");
    }

    [Token(Token = "0x6007EF8")]
    [Address(RVA = "0x2318CF0", Offset = "0x23176F0", VA = "0x182318CF0")]
    private void OnBecameInvisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF8 token=0x6007EF8 RVA=0x2318CF0");
    }

    [Token(Token = "0x6007EF9")]
    [Address(RVA = "0x2318D00", Offset = "0x2317700", VA = "0x182318D00")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF9 token=0x6007EF9 RVA=0x2318D00");
    }

    [Token(Token = "0x6007EFA")]
    [Address(RVA = "0x231B0E0", Offset = "0x2319AE0", VA = "0x18231B0E0")]
    public ParticlePlexus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EFA token=0x6007EFA RVA=0x231B0E0");
    }
}
