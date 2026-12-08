// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using UnityEngine;

[Token(Token = "0x2000ECC")]
[ExecuteInEditMode]
public class CullingAdvancedLightObject : CullingObject
{
    [Token(Token = "0x4005BD1")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RenderStackStructure.Features.CustomLights.BaseLight _light;

    [Token(Token = "0x4005BD2")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _fadeStartDistance;

    [Token(Token = "0x4005BD3")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _fadeEndDistance;

    [Token(Token = "0x4005BD4")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AnimationCurve _fadeCurve;

    [Token(Token = "0x4005BD5")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _maxLightIntensity;

    [Token(Token = "0x4005BD6")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private bool _isControlledByLampController;

    [Token(Token = "0x4005BD7")]
    [FieldOffset(Offset = "0xA0")]
    private float _maxIntensityFinal;

    [Token(Token = "0x4005BD8")]
    [FieldOffset(Offset = "0xA4")]
    private float _intensityMultiplier;

    [Token(Token = "0x4005BD9")]
    [FieldOffset(Offset = "0xA8")]
    private float _fadeStartDistanceSqr;

    [Token(Token = "0x4005BDA")]
    [FieldOffset(Offset = "0xAC")]
    private float _fadeEndDistanceSqr;

    [Token(Token = "0x4005BDB")]
    [FieldOffset(Offset = "0xB0")]
    private float _fadeLengthDistanceSqr;

    [Token(Token = "0x17000F7C")]
    public float IntensityMultiplier
    {
        [Token(Token = "0x6006470")]
        [Address(RVA = "0x20830B0", Offset = "0x2081AB0", VA = "0x1820830B0")]
        set
        {
            // Reimplemented token=0x06006470 nativeRVA=0x20830B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._intensityMultiplier = value;
        }
    }

    [Token(Token = "0x6006471")]
    [Address(RVA = "0x20830C0", Offset = "0x2081AC0", VA = "0x1820830C0", Slot = "25")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006471 token=0x6006471 RVA=0x20830C0");
    }

    [Token(Token = "0x6006472")]
    [Address(RVA = "0x2083320", Offset = "0x2081D20", VA = "0x182083320", Slot = "22")]
    public override void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006472 token=0x6006472 RVA=0x2083320");
    }

    [Token(Token = "0x6006473")]
    [Address(RVA = "0x2083330", Offset = "0x2081D30", VA = "0x182083330", Slot = "21")]
    public override void SetVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006473 token=0x6006473 RVA=0x2083330");
    }

    [Token(Token = "0x6006474")]
    [Address(RVA = "0x2083360", Offset = "0x2081D60", VA = "0x182083360")]
    private void UpdateIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006474 token=0x6006474 RVA=0x2083360");
    }

    [Token(Token = "0x6006475")]
    [Address(RVA = "0x2083590", Offset = "0x2081F90", VA = "0x182083590")]
    protected void UpdateCullingObject(float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006475 token=0x6006475 RVA=0x2083590");
    }

    [Token(Token = "0x6006476")]
    [Address(RVA = "0x20836B0", Offset = "0x20820B0", VA = "0x1820836B0")]
    protected float CalculateMultiplayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006476 token=0x6006476 RVA=0x20836B0");
    }

    [Token(Token = "0x6006477")]
    [Address(RVA = "0x20837F0", Offset = "0x20821F0", VA = "0x1820837F0", Slot = "29")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006477 token=0x6006477 RVA=0x20837F0");
    }

    [Token(Token = "0x6006478")]
    [Address(RVA = "0x2083900", Offset = "0x2082300", VA = "0x182083900", Slot = "27")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006478 token=0x6006478 RVA=0x2083900");
    }

    [Token(Token = "0x6006479")]
    [Address(RVA = "0x2083A10", Offset = "0x2082410", VA = "0x182083A10")]
    public CullingAdvancedLightObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006479 token=0x6006479 RVA=0x2083A10");
    }
}
