// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Prism.Demo;

[Token(Token = "0x20012E6")]
[RequireComponent(typeof(Light))]
public class PrismLightFlicker : MonoBehaviour
{
    [Token(Token = "0x400724C")]
    [FieldOffset(Offset = "0x20")]
    [Range(-2f, 2f)]
    public float offset;

    [Token(Token = "0x400724D")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float flickerChance;

    [Token(Token = "0x400724E")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 5f)]
    public float minAliveTime;

    [Token(Token = "0x400724F")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 5f)]
    public float maxAliveTime;

    [Token(Token = "0x4007250")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 5f)]
    public float flickerSpeed;

    [Token(Token = "0x4007251")]
    [FieldOffset(Offset = "0x34")]
    private float nextTick;

    [Token(Token = "0x4007252")]
    [FieldOffset(Offset = "0x38")]
    private Light m_light;

    [Token(Token = "0x4007253")]
    [FieldOffset(Offset = "0x40")]
    private float initialIntensity;

    [Token(Token = "0x4007254")]
    [FieldOffset(Offset = "0x44")]
    private float targetIntensity;

    [Token(Token = "0x4007255")]
    [FieldOffset(Offset = "0x48")]
    private float lerpAmount;

    [Token(Token = "0x6007AE0")]
    [Address(RVA = "0x226E490", Offset = "0x226CE90", VA = "0x18226E490")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AE0 token=0x6007AE0 RVA=0x226E490");
    }

    [Token(Token = "0x6007AE1")]
    [Address(RVA = "0x226E5C0", Offset = "0x226CFC0", VA = "0x18226E5C0")]
    private static float cubicEaseIn(float start, float end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AE1 token=0x6007AE1 RVA=0x226E5C0");
    }

    [Token(Token = "0x6007AE2")]
    [Address(RVA = "0x226E5E0", Offset = "0x226CFE0", VA = "0x18226E5E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AE2 token=0x6007AE2 RVA=0x226E5E0");
    }

    [Token(Token = "0x6007AE3")]
    [Address(RVA = "0x226E850", Offset = "0x226D250", VA = "0x18226E850")]
    public PrismLightFlicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AE3 token=0x6007AE3 RVA=0x226E850");
    }
}
