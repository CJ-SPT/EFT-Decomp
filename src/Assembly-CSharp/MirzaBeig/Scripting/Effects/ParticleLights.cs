// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Serializable]
[Token(Token = "0x2001397")]
[RequireComponent(typeof(ParticleSystem))]
public class ParticleLights : MonoBehaviour
{
    [Token(Token = "0x4007839")]
    [FieldOffset(Offset = "0x20")]
    private ParticleSystem ps;

    [Token(Token = "0x400783A")]
    [FieldOffset(Offset = "0x28")]
    private List<Light> lights;

    [Token(Token = "0x400783B")]
    [FieldOffset(Offset = "0x30")]
    public float scale;

    [Token(Token = "0x400783C")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 8f)]
    public float intensity;

    [Token(Token = "0x400783D")]
    [FieldOffset(Offset = "0x38")]
    public Color colour;

    [Token(Token = "0x400783E")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 1f)]
    public float colourFromParticle;

    [Token(Token = "0x400783F")]
    [FieldOffset(Offset = "0x4C")]
    public LightShadows shadows;

    [Token(Token = "0x4007840")]
    [FieldOffset(Offset = "0x50")]
    private GameObject template;

    [Token(Token = "0x6007EF0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF0 token=0x6007EF0 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EF1")]
    [Address(RVA = "0x23178F0", Offset = "0x23162F0", VA = "0x1823178F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF1 token=0x6007EF1 RVA=0x23178F0");
    }

    [Token(Token = "0x6007EF2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF2 token=0x6007EF2 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EF3")]
    [Address(RVA = "0x2317AB0", Offset = "0x23164B0", VA = "0x182317AB0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF3 token=0x6007EF3 RVA=0x2317AB0");
    }

    [Token(Token = "0x6007EF4")]
    [Address(RVA = "0x23188A0", Offset = "0x23172A0", VA = "0x1823188A0")]
    public ParticleLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EF4 token=0x6007EF4 RVA=0x23188A0");
    }
}
