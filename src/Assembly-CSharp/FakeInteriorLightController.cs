// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

[Token(Token = "0x2000A5B")]
public sealed class FakeInteriorLightController : MonoBehaviour
{
    [Token(Token = "0x2000A5C")]
    private enum ETimePeriod
    {
        [Token(Token = "0x4003D33")]
        Day,

        [Token(Token = "0x4003D34")]
        Night,
    }

    [Token(Token = "0x4003D26")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _layerIndexOffsetId;

    [Token(Token = "0x4003D27")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _emissionMultiplierId;

    [Token(Token = "0x4003D28")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Vector2 _minMaxEmissionMultiplier;

    [Token(Token = "0x4003D29")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0.01f, 3f)]
    private float _switchDuration;

    [Token(Token = "0x4003D2A")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private Vector2 _dayTimeRange;

    [Token(Token = "0x4003D2B")]
    [FieldOffset(Offset = "0x38")]
    private ISky _sky;

    [Token(Token = "0x4003D2C")]
    [FieldOffset(Offset = "0x40")]
    private ETimePeriod _currentPeriod;

    [Token(Token = "0x4003D2D")]
    [FieldOffset(Offset = "0x44")]
    private ETimePeriod _targetPeriod;

    [Token(Token = "0x4003D2E")]
    [FieldOffset(Offset = "0x48")]
    private float _currentEmission;

    [Token(Token = "0x4003D2F")]
    [FieldOffset(Offset = "0x4C")]
    private float _startEmission;

    [Token(Token = "0x4003D30")]
    [FieldOffset(Offset = "0x50")]
    private float _transitionTime;

    [Token(Token = "0x4003D31")]
    [FieldOffset(Offset = "0x54")]
    private bool _initialized;

    [Token(Token = "0x6004969")]
    [Address(RVA = "0x1DD7B40", Offset = "0x1DD6540", VA = "0x181DD7B40")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004969 token=0x6004969 RVA=0x1DD7B40");
    }

    [Token(Token = "0x600496A")]
    [Address(RVA = "0x1DD7D70", Offset = "0x1DD6770", VA = "0x181DD7D70")]
    private void Initialize(ETimePeriod period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496A token=0x600496A RVA=0x1DD7D70");
    }

    [Token(Token = "0x600496B")]
    [Address(RVA = "0x1DD7DC0", Offset = "0x1DD67C0", VA = "0x181DD7DC0")]
    private void StartTransition(ETimePeriod targetPeriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496B token=0x600496B RVA=0x1DD7DC0");
    }

    [Token(Token = "0x600496C")]
    [Address(RVA = "0x1DD7DE0", Offset = "0x1DD67E0", VA = "0x181DD7DE0")]
    private void UpdateTransition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496C token=0x600496C RVA=0x1DD7DE0");
    }

    [Token(Token = "0x600496D")]
    [Address(RVA = "0x1DD7EE0", Offset = "0x1DD68E0", VA = "0x181DD7EE0")]
    private float GetEmission(ETimePeriod period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496D token=0x600496D RVA=0x1DD7EE0");
    }

    [Token(Token = "0x600496E")]
    [Address(RVA = "0x1DD7EF0", Offset = "0x1DD68F0", VA = "0x181DD7EF0")]
    private void ApplyEmission(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496E token=0x600496E RVA=0x1DD7EF0");
    }

    [Token(Token = "0x600496F")]
    [Address(RVA = "0x1DD7FA0", Offset = "0x1DD69A0", VA = "0x181DD7FA0")]
    private void ApplyLayer(ETimePeriod period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600496F token=0x600496F RVA=0x1DD7FA0");
    }

    [Token(Token = "0x6004970")]
    [Address(RVA = "0x1DD8060", Offset = "0x1DD6A60", VA = "0x181DD8060")]
    private bool IsDayTime(float hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004970 token=0x6004970 RVA=0x1DD8060");
    }

    [Token(Token = "0x6004971")]
    [Address(RVA = "0x1DD8090", Offset = "0x1DD6A90", VA = "0x181DD8090")]
    public FakeInteriorLightController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004971 token=0x6004971 RVA=0x1DD8090");
    }

    [Token(Token = "0x6004972")]
    [Address(RVA = "0x1DD8100", Offset = "0x1DD6B00", VA = "0x181DD8100")]
    static FakeInteriorLightController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004972 token=0x6004972 RVA=0x1DD8100");
    }
}
