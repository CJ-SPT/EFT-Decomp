// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x200117D")]
public class AudioFilterBlendController : IManualUpdated
{
    [Token(Token = "0x4006B48")]
    private const float APPLY_EPS_FREQ = 1f;

    [Token(Token = "0x4006B49")]
    private const float APPLY_EPS_Q = 0.001f;

    [Token(Token = "0x4006B4A")]
    [FieldOffset(Offset = "0x10")]
    private FilterBandRequest _spatialRequest;

    [Token(Token = "0x4006B4B")]
    [FieldOffset(Offset = "0x28")]
    private bool _hasSpatialRequest;

    [Token(Token = "0x4006B4C")]
    [FieldOffset(Offset = "0x2C")]
    private FilterBandRequest _occluderRequest;

    [Token(Token = "0x4006B4D")]
    [FieldOffset(Offset = "0x44")]
    private bool _hasOccluderRequest;

    [Token(Token = "0x4006B4E")]
    [FieldOffset(Offset = "0x48")]
    private float _smoothSpeed;

    [Token(Token = "0x4006B4F")]
    [FieldOffset(Offset = "0x50")]
    private readonly IAudioEQFilter _eqFilter;

    [Token(Token = "0x4006B50")]
    [FieldOffset(Offset = "0x58")]
    private float _currentLowPassFreq;

    [Token(Token = "0x4006B51")]
    [FieldOffset(Offset = "0x5C")]
    private float _currentHighPassFreq;

    [Token(Token = "0x4006B52")]
    [FieldOffset(Offset = "0x60")]
    private float _currentLowPassQ;

    [Token(Token = "0x4006B53")]
    [FieldOffset(Offset = "0x64")]
    private float _currentHighPassQ;

    [Token(Token = "0x4006B54")]
    [FieldOffset(Offset = "0x68")]
    private float _targetLowPassFreq;

    [Token(Token = "0x4006B55")]
    [FieldOffset(Offset = "0x6C")]
    private float _targetHighPassFreq;

    [Token(Token = "0x4006B56")]
    [FieldOffset(Offset = "0x70")]
    private float _targetLowPassQ;

    [Token(Token = "0x4006B57")]
    [FieldOffset(Offset = "0x74")]
    private float _targetHighPassQ;

    [Token(Token = "0x4006B58")]
    [FieldOffset(Offset = "0x78")]
    private bool _hasTargetLowPass;

    [Token(Token = "0x4006B59")]
    [FieldOffset(Offset = "0x79")]
    private bool _hasTargetHighPass;

    [Token(Token = "0x4006B5A")]
    [FieldOffset(Offset = "0x7C")]
    private float _appliedLowPassFreq;

    [Token(Token = "0x4006B5B")]
    [FieldOffset(Offset = "0x80")]
    private float _appliedHighPassFreq;

    [Token(Token = "0x4006B5C")]
    [FieldOffset(Offset = "0x84")]
    private float _appliedLowPassQ;

    [Token(Token = "0x4006B5D")]
    [FieldOffset(Offset = "0x88")]
    private float _appliedHighPassQ;

    [Token(Token = "0x6007356")]
    [Address(RVA = "0x21FD380", Offset = "0x21FBD80", VA = "0x1821FD380")]
    public AudioFilterBlendController(IAudioEQFilter eqFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007356 token=0x6007356 RVA=0x21FD380");
    }

    [Token(Token = "0x6007357")]
    [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
    public void SetSmoothSpeed(float smoothSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007357 token=0x6007357 RVA=0xE16DC0");
    }

    [Token(Token = "0x6007358")]
    [Address(RVA = "0x21FD440", Offset = "0x21FBE40", VA = "0x1821FD440")]
    public void Update(in FilterBandRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007358 token=0x6007358 RVA=0x21FD440");
    }

    [Token(Token = "0x6007359")]
    [Address(RVA = "0x21FD490", Offset = "0x21FBE90", VA = "0x1821FD490")]
    public void ClearAllRequests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007359 token=0x6007359 RVA=0x21FD490");
    }

    [Token(Token = "0x600735A")]
    [Address(RVA = "0x21FD750", Offset = "0x21FC150", VA = "0x1821FD750")]
    public void ClearRequest(ERequestSource source, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735A token=0x600735A RVA=0x21FD750");
    }

    [Token(Token = "0x600735B")]
    [Address(RVA = "0x21FDA50", Offset = "0x21FC450", VA = "0x1821FDA50")]
    private void ResetTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735B token=0x600735B RVA=0x21FDA50");
    }

    [Token(Token = "0x600735C")]
    [Address(RVA = "0x21FDA90", Offset = "0x21FC490", VA = "0x1821FDA90")]
    private void RecalculateTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735C token=0x600735C RVA=0x21FDA90");
    }

    [Token(Token = "0x600735D")]
    [Address(RVA = "0x21FDCF0", Offset = "0x21FC6F0", VA = "0x1821FDCF0")]
    private void ComputeLowPassTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735D token=0x600735D RVA=0x21FDCF0");
    }

    [Token(Token = "0x600735E")]
    [Address(RVA = "0x21FDE50", Offset = "0x21FC850", VA = "0x1821FDE50")]
    private void ComputeHighPassTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735E token=0x600735E RVA=0x21FDE50");
    }

    [Token(Token = "0x600735F")]
    [Address(RVA = "0x21FDFB0", Offset = "0x21FC9B0", VA = "0x1821FDFB0")]
    public void ApplyTargetsNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600735F token=0x600735F RVA=0x21FDFB0");
    }

    [Token(Token = "0x6007360")]
    [Address(RVA = "0x21FDFF0", Offset = "0x21FC9F0", VA = "0x1821FDFF0")]
    public void ApplyNow(float lpFreq, float hpFreq, float lpQ, float hpQ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007360 token=0x6007360 RVA=0x21FDFF0");
    }

    [Token(Token = "0x6007361")]
    [Address(RVA = "0x21FE250", Offset = "0x21FCC50", VA = "0x1821FE250", Slot = "4")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007361 token=0x6007361 RVA=0x21FE250");
    }

    [Token(Token = "0x6007362")]
    [Address(RVA = "0x21FE560", Offset = "0x21FCF60", VA = "0x1821FE560")]
    private bool ShouldApplyLowPass(float freq, float q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007362 token=0x6007362 RVA=0x21FE560");
    }

    [Token(Token = "0x6007363")]
    [Address(RVA = "0x21FE5A0", Offset = "0x21FCFA0", VA = "0x1821FE5A0")]
    private bool ShouldApplyHighPass(float freq, float q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007363 token=0x6007363 RVA=0x21FE5A0");
    }

    [Token(Token = "0x6007364")]
    [Address(RVA = "0x21FE5E0", Offset = "0x21FCFE0", VA = "0x1821FE5E0")]
    private void ApplyLowPassIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007364 token=0x6007364 RVA=0x21FE5E0");
    }

    [Token(Token = "0x6007365")]
    [Address(RVA = "0x21FE690", Offset = "0x21FD090", VA = "0x1821FE690")]
    private void ApplyHighPassIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007365 token=0x6007365 RVA=0x21FE690");
    }

    [Token(Token = "0x6007366")]
    [Address(RVA = "0x21FE750", Offset = "0x21FD150", VA = "0x1821FE750", Slot = "5")]
    public void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007366 token=0x6007366 RVA=0x21FE750");
    }
}
