// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DD6")]
[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class MuzzleParticleLight : MonoBehaviour
{
    [Token(Token = "0x400546E")]
    private const float LIGHT_EPSILON = 0.01f;

    [Token(Token = "0x400546F")]
    [FieldOffset(Offset = "0x20")]
    private float _targetIntensity;

    [Token(Token = "0x4005470")]
    [FieldOffset(Offset = "0x24")]
    private float _velocity;

    [Token(Token = "0x4005471")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Light _light;

    [Token(Token = "0x4005472")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ParticleSystem _particleSystem;

    [Token(Token = "0x4005473")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Vector2 _minMaxIntensity;

    [Token(Token = "0x4005474")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _time;

    [Token(Token = "0x6005E49")]
    [Address(RVA = "0x1FD9CB0", Offset = "0x1FD86B0", VA = "0x181FD9CB0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E49 token=0x6005E49 RVA=0x1FD9CB0");
    }

    [Token(Token = "0x6005E4A")]
    [Address(RVA = "0x1FD9F50", Offset = "0x1FD8950", VA = "0x181FD9F50")]
    public MuzzleParticleLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E4A token=0x6005E4A RVA=0x1FD9F50");
    }
}
