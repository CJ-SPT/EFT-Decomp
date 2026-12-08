// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012C1")]
public sealed class SoundAmbientZoneCalculator : BaseSplineEmitterCalculator
{
    [Token(Token = "0x40071AC")]
    private const float BLEND_EPSILON = 0.02f;

    [Token(Token = "0x40071AD")]
    private const float POSITION_THRESHOLD = 0.1f;

    [Token(Token = "0x40071AE")]
    private const float SPATIAL_BLEND_SPEED = 3f;

    [Token(Token = "0x40071AF")]
    private const float SPATIAL_BLEND_EXIT_SPEED = 7.5f;

    [Token(Token = "0x40071B0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _blendSpeed;

    [Token(Token = "0x40071B1")]
    [FieldOffset(Offset = "0x84")]
    [Range(0.01f, 0.5f)]
    [SerializeField]
    private float _spatialBlendFadeFraction;

    [Token(Token = "0x40071B2")]
    [FieldOffset(Offset = "0x88")]
    private Vector3[] _startPoints;

    [Token(Token = "0x40071B3")]
    [FieldOffset(Offset = "0x90")]
    private Vector3[] _endPoints;

    [Token(Token = "0x40071B4")]
    [FieldOffset(Offset = "0x98")]
    private NativeArray<AverageAttenuatedDirection> _resultArray;

    [Token(Token = "0x40071B5")]
    [FieldOffset(Offset = "0xA8")]
    private AverageAttenuatedDirection _result;

    [Token(Token = "0x40071B6")]
    [FieldOffset(Offset = "0xD8")]
    private JobHandle _jobHandle;

    [Token(Token = "0x40071B7")]
    [FieldOffset(Offset = "0xE8")]
    private AverageAttenuatedDirectionJobScheduler _attenuationJobScheduler;

    [Token(Token = "0x40071B8")]
    [FieldOffset(Offset = "0xF0")]
    private float _currentSpread;

    [Token(Token = "0x40071B9")]
    [FieldOffset(Offset = "0xF4")]
    private float _targetSpread;

    [Token(Token = "0x40071BA")]
    [FieldOffset(Offset = "0xF8")]
    private float _currentSpatialBlend;

    [Token(Token = "0x40071BB")]
    [FieldOffset(Offset = "0xFC")]
    private float _targetSpatialBlend;

    [Token(Token = "0x40071BC")]
    [FieldOffset(Offset = "0x100")]
    private bool _isFirstCalculation;

    [Token(Token = "0x40071BD")]
    [FieldOffset(Offset = "0x101")]
    private bool _isReset;

    [Token(Token = "0x40071BE")]
    [FieldOffset(Offset = "0x104")]
    private Vector3 _lastPos;

    [Token(Token = "0x40071BF")]
    [FieldOffset(Offset = "0x110")]
    private bool _initialized;

    [Token(Token = "0x40071C0")]
    [FieldOffset(Offset = "0x111")]
    private bool _isJobScheduled;

    [Token(Token = "0x1700126C")]
    private bool IsLoopInside
    {
        [Token(Token = "0x60079F8")]
        [Address(RVA = "0x22627F0", Offset = "0x22611F0", VA = "0x1822627F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F8 token=0x60079F8 RVA=0x22627F0"); }
    }

    [Token(Token = "0x1700126D")]
    private float InsideFactor
    {
        [Token(Token = "0x60079F9")]
        [Address(RVA = "0x2262820", Offset = "0x2261220", VA = "0x182262820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F9 token=0x60079F9 RVA=0x2262820"); }
    }

    [Token(Token = "0x1700126E")]
    private Vector3 ListenerPos
    {
        [Token(Token = "0x60079FA")]
        [Address(RVA = "0x22628D0", Offset = "0x22612D0", VA = "0x1822628D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FA token=0x60079FA RVA=0x22628D0"); }
    }

    [Token(Token = "0x1700126F")]
    private bool HasListenerMoved
    {
        [Token(Token = "0x60079FB")]
        [Address(RVA = "0x2262940", Offset = "0x2261340", VA = "0x182262940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FB token=0x60079FB RVA=0x2262940"); }
    }

    [Token(Token = "0x17001270")]
    private bool NeedsBlendUpdate
    {
        [Token(Token = "0x60079FC")]
        [Address(RVA = "0x2262A00", Offset = "0x2261400", VA = "0x182262A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FC token=0x60079FC RVA=0x2262A00"); }
    }

    [Token(Token = "0x60079FD")]
    [Address(RVA = "0x2262A70", Offset = "0x2261470", VA = "0x182262A70", Slot = "7")]
    public override void Init(Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FD token=0x60079FD RVA=0x2262A70");
    }

    [Token(Token = "0x60079FE")]
    [Address(RVA = "0x2262CF0", Offset = "0x22616F0", VA = "0x182262CF0", Slot = "12")]
    protected override void CalculatePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FE token=0x60079FE RVA=0x2262CF0");
    }

    [Token(Token = "0x60079FF")]
    [Address(RVA = "0x2262EC0", Offset = "0x22618C0", VA = "0x182262EC0", Slot = "10")]
    protected override void OnTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079FF token=0x60079FF RVA=0x2262EC0");
    }

    [Token(Token = "0x6007A00")]
    [Address(RVA = "0x2262ED0", Offset = "0x22618D0", VA = "0x182262ED0", Slot = "11")]
    protected override void OnLateTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A00 token=0x6007A00 RVA=0x2262ED0");
    }

    [Token(Token = "0x6007A01")]
    [Address(RVA = "0x2263230", Offset = "0x2261C30", VA = "0x182263230")]
    private void ApplyJobResult(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A01 token=0x6007A01 RVA=0x2263230");
    }

    [Token(Token = "0x6007A02")]
    [Address(RVA = "0x2263310", Offset = "0x2261D10", VA = "0x182263310")]
    private void DiscardScheduledResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A02 token=0x6007A02 RVA=0x2263310");
    }

    [Token(Token = "0x6007A03")]
    [Address(RVA = "0x22633D0", Offset = "0x2261DD0", VA = "0x1822633D0")]
    private void ApplyEmitterParameters(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A03 token=0x6007A03 RVA=0x22633D0");
    }

    [Token(Token = "0x6007A04")]
    [Address(RVA = "0x2263640", Offset = "0x2262040", VA = "0x182263640")]
    private void StartJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A04 token=0x6007A04 RVA=0x2263640");
    }

    [Token(Token = "0x6007A05")]
    [Address(RVA = "0x2263830", Offset = "0x2262230", VA = "0x182263830")]
    private void UpdateSpatialParameters(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A05 token=0x6007A05 RVA=0x2263830");
    }

    [Token(Token = "0x6007A06")]
    [Address(RVA = "0x22639B0", Offset = "0x22623B0", VA = "0x1822639B0")]
    private void UpdateEmitterSpread(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A06 token=0x6007A06 RVA=0x22639B0");
    }

    [Token(Token = "0x6007A07")]
    [Address(RVA = "0x2263A30", Offset = "0x2262430", VA = "0x182263A30")]
    private void UpdateEmitterSpatialBlend(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A07 token=0x6007A07 RVA=0x2263A30");
    }

    [Token(Token = "0x6007A08")]
    [Address(RVA = "0x2263B30", Offset = "0x2262530", VA = "0x182263B30")]
    private void DisposeAttenuationJobScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A08 token=0x6007A08 RVA=0x2263B30");
    }

    [Token(Token = "0x6007A09")]
    [Address(RVA = "0x2263CD0", Offset = "0x22626D0", VA = "0x182263CD0")]
    private void ResetEmitterAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A09 token=0x6007A09 RVA=0x2263CD0");
    }

    [Token(Token = "0x6007A0A")]
    [Address(RVA = "0x2263D70", Offset = "0x2262770", VA = "0x182263D70", Slot = "13")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0A token=0x6007A0A RVA=0x2263D70");
    }

    [Token(Token = "0x6007A0B")]
    [Address(RVA = "0x2263F60", Offset = "0x2262960", VA = "0x182263F60")]
    public SoundAmbientZoneCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0B token=0x6007A0B RVA=0x2263F60");
    }
}
