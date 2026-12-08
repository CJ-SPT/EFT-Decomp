// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GameRandoms;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E8F")]
public class RainSplashController : MonoBehaviour
{
    [Token(Token = "0x40059EB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ParticleSystem _splashes;

    [Token(Token = "0x40059EC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _splashLifetime;

    [Token(Token = "0x40059ED")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private Vector2 _particleSizeRange;

    [Token(Token = "0x40059EE")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _splashesOffset;

    [Token(Token = "0x40059EF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _minDistance;

    [Token(Token = "0x40059F0")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _maxDistance;

    [Token(Token = "0x40059F1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _maxGeneratedParticlesInFrame;

    [Token(Token = "0x40059F2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _falloffCurve;

    [Token(Token = "0x40059F3")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _dispersionCurve;

    [Token(Token = "0x40059F4")]
    [FieldOffset(Offset = "0x58")]
    private Transform _target;

    [Token(Token = "0x40059F5")]
    [FieldOffset(Offset = "0x60")]
    private float _intensity;

    [Token(Token = "0x40059F6")]
    [FieldOffset(Offset = "0x68")]
    private PrecalculatedFloatRandoms _floatRandoms;

    [Token(Token = "0x17000F4E")]
    public float Intensity
    {
        [Token(Token = "0x6006302")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06006302 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x6006303")]
        [Address(RVA = "0x205D8E0", Offset = "0x205C2E0", VA = "0x18205D8E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006303 token=0x6006303 RVA=0x205D8E0"); }
    }

    [Token(Token = "0x6006304")]
    [Address(RVA = "0x205D900", Offset = "0x205C300", VA = "0x18205D900")]
    public void Init(Camera targetCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006304 token=0x6006304 RVA=0x205D900");
    }

    [Token(Token = "0x6006305")]
    [Address(RVA = "0x205D970", Offset = "0x205C370", VA = "0x18205D970")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006305 token=0x6006305 RVA=0x205D970");
    }

    [Token(Token = "0x6006306")]
    [Address(RVA = "0x205DA20", Offset = "0x205C420", VA = "0x18205DA20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006306 token=0x6006306 RVA=0x205DA20");
    }

    [Token(Token = "0x6006307")]
    [Address(RVA = "0x205E080", Offset = "0x205CA80", VA = "0x18205E080")]
    public RainSplashController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006307 token=0x6006307 RVA=0x205E080");
    }
}
