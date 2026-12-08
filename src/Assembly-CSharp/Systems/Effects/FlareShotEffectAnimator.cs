// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F8B")]
public sealed class FlareShotEffectAnimator : MonoBehaviour
{
    [Token(Token = "0x4006105")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _intensityId;

    [Token(Token = "0x4006106")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimationCurve _fadeCurve;

    [Token(Token = "0x4006107")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ParticleSystem _flareParticleSystem;

    [Token(Token = "0x4006108")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ParticleSystem _smokeParticleSystem;

    [Token(Token = "0x4006109")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private CullingLightObject _cullingLightObject;

    [Token(Token = "0x400610A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _lightIntensity;

    [Token(Token = "0x400610B")]
    [FieldOffset(Offset = "0x44")]
    private float _localTime;

    [Token(Token = "0x400610C")]
    [FieldOffset(Offset = "0x48")]
    private Material _flareParticleMaterial;

    [Token(Token = "0x400610D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float Frequency__BackingField;

    [Token(Token = "0x17001035")]
    public float LightIntensity
    {
        [Token(Token = "0x600694C")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        set
        {
            // Reimplemented token=0x0600694C nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._lightIntensity = value;
        }
    }

    [Token(Token = "0x17001036")]
    public float Frequency
    {
        [Token(Token = "0x600694D")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600694D nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Frequency__BackingField;
        }
        [Token(Token = "0x600694E")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600694E nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Frequency__BackingField = value;
        }
    }

    [Token(Token = "0x600694F")]
    [Address(RVA = "0x211D040", Offset = "0x211BA40", VA = "0x18211D040")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600694F token=0x600694F RVA=0x211D040");
    }

    [Token(Token = "0x6006950")]
    [Address(RVA = "0x211D1D0", Offset = "0x211BBD0", VA = "0x18211D1D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006950 token=0x6006950 RVA=0x211D1D0");
    }

    [Token(Token = "0x6006951")]
    [Address(RVA = "0x211D1D0", Offset = "0x211BBD0", VA = "0x18211D1D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006951 token=0x6006951 RVA=0x211D1D0");
    }

    [Token(Token = "0x6006952")]
    [Address(RVA = "0x211D210", Offset = "0x211BC10", VA = "0x18211D210")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006952 token=0x6006952 RVA=0x211D210");
    }

    [Token(Token = "0x6006953")]
    [Address(RVA = "0x711DD0", Offset = "0x7107D0", VA = "0x180711DD0")]
    public FlareShotEffectAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006953 token=0x6006953 RVA=0x711DD0");
    }

    [Token(Token = "0x6006954")]
    [Address(RVA = "0x211D4A0", Offset = "0x211BEA0", VA = "0x18211D4A0")]
    static FlareShotEffectAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006954 token=0x6006954 RVA=0x211D4A0");
    }
}
