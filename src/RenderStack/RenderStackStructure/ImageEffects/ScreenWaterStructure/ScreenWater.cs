// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ScreenWaterStructure;

[Token(Token = "0x2000056")]
public class ScreenWater : IImageEffect
{
    [Token(Token = "0x4000254")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _splatId;

    [Token(Token = "0x4000255")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _flowId;

    [Token(Token = "0x4000256")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _waterId;

    [Token(Token = "0x4000257")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _speedId;

    [Token(Token = "0x4000258")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _intensityId;

    [Token(Token = "0x4000259")]
    [FieldOffset(Offset = "0x10")]
    private readonly ScreenWaterProfile _profile;

    [Token(Token = "0x400025A")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400025B")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x400025C")]
    [FieldOffset(Offset = "0x28")]
    private float _distortionAmount;

    [Token(Token = "0x400025D")]
    [FieldOffset(Offset = "0x2C")]
    private bool _hasGlasses;

    [Token(Token = "0x400025E")]
    [FieldOffset(Offset = "0x2D")]
    private bool _underRain;

    [Token(Token = "0x400025F")]
    [FieldOffset(Offset = "0x30")]
    private float _intensity;

    [Token(Token = "0x4000260")]
    [FieldOffset(Offset = "0x34")]
    private float _initialIntensity;

    [Token(Token = "0x4000261")]
    [FieldOffset(Offset = "0x38")]
    private float _distortionCooldownTime;

    [Token(Token = "0x4000262")]
    [FieldOffset(Offset = "0x3C")]
    private float _speed;

    [Token(Token = "0x4000263")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x170000C4")]
    public bool IsEnabled
    {
        [Token(Token = "0x60001DD")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060001DD nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60001DE")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060001DE nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60001DF")]
    [Address(RVA = "0x4A0DD70", Offset = "0x4A0C770", VA = "0x184A0DD70")]
    public ScreenWater(ScreenWaterProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001DF token=0x60001DF RVA=0x4A0DD70");
    }

    [Token(Token = "0x60001E0")]
    [Address(RVA = "0x4A0DF70", Offset = "0x4A0C970", VA = "0x184A0DF70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E0 token=0x60001E0 RVA=0x4A0DF70");
    }

    [Token(Token = "0x60001E1")]
    [Address(RVA = "0x4A0E320", Offset = "0x4A0CD20", VA = "0x184A0E320", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E1 token=0x60001E1 RVA=0x4A0E320");
    }

    [Token(Token = "0x60001E2")]
    [Address(RVA = "0x4A0E380", Offset = "0x4A0CD80", VA = "0x184A0E380")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E2 token=0x60001E2 RVA=0x4A0E380");
    }

    [Token(Token = "0x60001E3")]
    [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
    public void SetInitialIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E3 token=0x60001E3 RVA=0xE7E640");
    }

    [Token(Token = "0x60001E4")]
    [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
    public void SetSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E4 token=0x60001E4 RVA=0x715F30");
    }

    [Token(Token = "0x60001E5")]
    [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
    public void SetDistortionCooldownTime(float distortionCooldownTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E5 token=0x60001E5 RVA=0x715F10");
    }

    [Token(Token = "0x60001E6")]
    [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
    public void ChangeGlassesState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E6 token=0x60001E6 RVA=0xE2FEF0");
    }

    [Token(Token = "0x60001E7")]
    [Address(RVA = "0x1DD7B30", Offset = "0x1DD6530", VA = "0x181DD7B30")]
    public void ChangeUnderRainState(bool underRain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E7 token=0x60001E7 RVA=0x1DD7B30");
    }

    [Token(Token = "0x60001E8")]
    [Address(RVA = "0x4A0E3A0", Offset = "0x4A0CDA0", VA = "0x184A0E3A0")]
    static ScreenWater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001E8 token=0x60001E8 RVA=0x4A0E3A0");
    }
}
