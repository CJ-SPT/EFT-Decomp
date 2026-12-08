// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Visual;
using Il2CppDummyDll;
using RenderStackStructure.VolumetricsStructure;
using UnityEngine;

[Token(Token = "0x2000ECD")]
[ExecuteInEditMode]
public class CullingLightObject : CullingObject
{
    [Token(Token = "0x4005BDC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Light _light;

    [Token(Token = "0x4005BDD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _fadeStartDistance;

    [Token(Token = "0x4005BDE")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _fadeEndDistance;

    [Token(Token = "0x4005BDF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AnimationCurve _fadeCurve;

    [Token(Token = "0x4005BE0")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private bool _useLightIntensityFromEditor;

    [Token(Token = "0x4005BE1")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    [Range(0f, 8f)]
    private float _maxLightIntensity;

    [Token(Token = "0x4005BE2")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private bool _takeFlareParametersFromThisScript;

    [Token(Token = "0x4005BE3")]
    [FieldOffset(Offset = "0xA8")]
    private GUIStyle style;

    [Token(Token = "0x4005BE4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private bool _cullShadowsByDistance;

    [Token(Token = "0x4005BE5")]
    [FieldOffset(Offset = "0xB4")]
    [Header("Shadows")]
    [SerializeField]
    private float _shadowsFadeStartDistance;

    [Token(Token = "0x4005BE6")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private float _shadowsFadeEndDistance;

    [Token(Token = "0x4005BE7")]
    [FieldOffset(Offset = "0xBC")]
    private float _initialShadowStrength;

    [Token(Token = "0x4005BE8")]
    [FieldOffset(Offset = "0xC0")]
    private float _maxIntensityFinal;

    [Token(Token = "0x4005BE9")]
    [FieldOffset(Offset = "0xC4")]
    private bool _isEnabled;

    [Token(Token = "0x4005BEA")]
    [FieldOffset(Offset = "0xC8")]
    private float _intensityMultiplier;

    [Token(Token = "0x4005BEB")]
    [FieldOffset(Offset = "0xCC")]
    private float _fadeStartDistanceSqr;

    [Token(Token = "0x4005BEC")]
    [FieldOffset(Offset = "0xD0")]
    private float _fadeEndDistanceSqr;

    [Token(Token = "0x4005BED")]
    [FieldOffset(Offset = "0xD4")]
    private float _fadeLengthDistanceSqr;

    [Token(Token = "0x4005BEE")]
    [FieldOffset(Offset = "0xD8")]
    private LightFlicker _flicker;

    [Token(Token = "0x4005BEF")]
    [FieldOffset(Offset = "0xE0")]
    private RenderStackStructure.VolumetricsStructure.VolumetricLight _volumetricLight;

    [Token(Token = "0x4005BF0")]
    [FieldOffset(Offset = "0xE8")]
    private float _fadeShadowStartDistanceSqr;

    [Token(Token = "0x4005BF1")]
    [FieldOffset(Offset = "0xEC")]
    private float _fadeShadowEndDistanceSqr;

    [Token(Token = "0x4005BF2")]
    [FieldOffset(Offset = "0xF0")]
    private float _shadowFadeLengthDistanceSqr;

    [Token(Token = "0x4005BF3")]
    [FieldOffset(Offset = "0xF4")]
    private float _lastShadowMultiplier;

    [Token(Token = "0x4005BF4")]
    [FieldOffset(Offset = "0xF8")]
    private float _lastMultiplier;

    [Token(Token = "0x4005BF5")]
    [FieldOffset(Offset = "0xFC")]
    private float _lastIntensityMultiplier;

    [Token(Token = "0x4005BF6")]
    [FieldOffset(Offset = "0x100")]
    private bool _callUpdateWhenMagicHappens;

    [Token(Token = "0x4005BF7")]
    [FieldOffset(Offset = "0x104")]
    [SerializeField]
    private LightShadows _initialShadowsMode;

    [Token(Token = "0x17000F7D")]
    public float IntensityMultiplier
    {
        [Token(Token = "0x600647A")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        get
        {
            // Reimplemented token=0x0600647A nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._intensityMultiplier;
        }
        [Token(Token = "0x600647B")]
        [Address(RVA = "0x1B9A4B0", Offset = "0x1B98EB0", VA = "0x181B9A4B0")]
        set
        {
            // Reimplemented token=0x0600647B nativeRVA=0x1B9A4B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._intensityMultiplier = value;
        }
    }

    [Token(Token = "0x17000F7E")]
    public float CurrentLightIntensity
    {
        [Token(Token = "0x600647C")]
        [Address(RVA = "0x2083AC0", Offset = "0x20824C0", VA = "0x182083AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600647C token=0x600647C RVA=0x2083AC0"); }
    }

    [Token(Token = "0x17000F7F")]
    public bool IsLightEnabled
    {
        [Token(Token = "0x600647D")]
        [Address(RVA = "0x2083AE0", Offset = "0x20824E0", VA = "0x182083AE0")]
        get
        {
            // Reimplemented token=0x0600647D nativeRVA=0x2083AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isEnabled;
        }
    }

    [Token(Token = "0x17000F80")]
    public bool TakeFlareParametersFromCullingLight
    {
        [Token(Token = "0x600647E")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        get
        {
            // Reimplemented token=0x0600647E nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._takeFlareParametersFromThisScript;
        }
    }

    [Token(Token = "0x17000F81")]
    public float MaxLightIntensity
    {
        [Token(Token = "0x600647F")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x0600647F nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxLightIntensity;
        }
    }

    [Token(Token = "0x17000F82")]
    public bool CullShadowsByDistance
    {
        [Token(Token = "0x6006480")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        get
        {
            // Reimplemented token=0x06006480 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullShadowsByDistance;
        }
    }

    [Token(Token = "0x6006481")]
    [Address(RVA = "0x2083AF0", Offset = "0x20824F0", VA = "0x182083AF0", Slot = "25")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006481 token=0x6006481 RVA=0x2083AF0");
    }

    [Token(Token = "0x6006482")]
    [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
    public float getMaxIntensityFinal()
    {
        // Reimplemented token=0x06006482 nativeRVA=0x72C4F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._maxIntensityFinal;
    }

    [Token(Token = "0x6006483")]
    [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
    public LightFlicker GetFlicker()
    {
        // Reimplemented token=0x06006483 nativeRVA=0x722DE0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._flicker;
    }

    [Token(Token = "0x6006484")]
    [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
    public Light GetLight()
    {
        // Reimplemented token=0x06006484 nativeRVA=0x702D60.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._light;
    }

    [Token(Token = "0x6006485")]
    [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
    public bool GetCullShadowsByDistance()
    {
        // Reimplemented token=0x06006485 nativeRVA=0xBD0070.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._cullShadowsByDistance;
    }

    [Token(Token = "0x6006486")]
    [Address(RVA = "0x729BD0", Offset = "0x7285D0", VA = "0x180729BD0")]
    public LightShadows GetInitialShadowsMode()
    {
        // Reimplemented token=0x06006486 nativeRVA=0x729BD0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._initialShadowsMode;
    }

    [Token(Token = "0x6006487")]
    [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
    public float GetFadeStartDistance()
    {
        // Reimplemented token=0x06006487 nativeRVA=0x8094C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._fadeStartDistance;
    }

    [Token(Token = "0x6006488")]
    [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10")]
    public float GetFadEndDistance()
    {
        // Reimplemented token=0x06006488 nativeRVA=0xBE6B10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._fadeEndDistance;
    }

    [Token(Token = "0x6006489")]
    [Address(RVA = "0x2083F50", Offset = "0x2082950", VA = "0x182083F50")]
    private void CacheLightSqrDistances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006489 token=0x6006489 RVA=0x2083F50");
    }

    [Token(Token = "0x600648A")]
    [Address(RVA = "0x2083F90", Offset = "0x2082990", VA = "0x182083F90", Slot = "21")]
    public override void SetVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648A token=0x600648A RVA=0x2083F90");
    }

    [Token(Token = "0x600648B")]
    [Address(RVA = "0x2083FC0", Offset = "0x20829C0", VA = "0x182083FC0", Slot = "22")]
    public override void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648B token=0x600648B RVA=0x2083FC0");
    }

    [Token(Token = "0x600648C")]
    [Address(RVA = "0x2083FD0", Offset = "0x20829D0", VA = "0x182083FD0")]
    private void UpdateIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648C token=0x600648C RVA=0x2083FD0");
    }

    [Token(Token = "0x600648D")]
    [Address(RVA = "0x2084310", Offset = "0x2082D10", VA = "0x182084310", Slot = "29")]
    protected virtual void UpdateCullingObject(float multiplier, float shadowMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648D token=0x600648D RVA=0x2084310");
    }

    [Token(Token = "0x600648E")]
    [Address(RVA = "0x2084550", Offset = "0x2082F50", VA = "0x182084550")]
    private float CalculateMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648E token=0x600648E RVA=0x2084550");
    }

    [Token(Token = "0x600648F")]
    [Address(RVA = "0x2084680", Offset = "0x2083080", VA = "0x182084680")]
    protected float CalculateShadowMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600648F token=0x600648F RVA=0x2084680");
    }

    [Token(Token = "0x6006490")]
    [Address(RVA = "0x20847D0", Offset = "0x20831D0", VA = "0x1820847D0")]
    private void CacheShadowSqrDistances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006490 token=0x6006490 RVA=0x20847D0");
    }

    [Token(Token = "0x6006491")]
    [Address(RVA = "0x2084810", Offset = "0x2083210", VA = "0x182084810")]
    public void Switch(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006491 token=0x6006491 RVA=0x2084810");
    }

    [Token(Token = "0x6006492")]
    [Address(RVA = "0x2084820", Offset = "0x2083220", VA = "0x182084820", Slot = "30")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006492 token=0x6006492 RVA=0x2084820");
    }

    [Token(Token = "0x6006493")]
    [Address(RVA = "0x2084980", Offset = "0x2083380", VA = "0x182084980", Slot = "27")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006493 token=0x6006493 RVA=0x2084980");
    }

    [Token(Token = "0x6006494")]
    [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
    public Light GetEditorLight()
    {
        // Reimplemented token=0x06006494 nativeRVA=0x702D60.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._light;
    }

    [Token(Token = "0x6006495")]
    [Address(RVA = "0x2084AC0", Offset = "0x20834C0", VA = "0x182084AC0")]
    public CullingLightObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006495 token=0x6006495 RVA=0x2084AC0");
    }
}
