// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

[Token(Token = "0x2000B55")]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(LimbIK))]
public class KibaIK : MonoBehaviour
{
    [Token(Token = "0x40043EE")]
    [FieldOffset(Offset = "0x20")]
    private float _animatorLayerWeight;

    [Token(Token = "0x40043EF")]
    [FieldOffset(Offset = "0x28")]
    private Animator _animator;

    [Token(Token = "0x40043F0")]
    [FieldOffset(Offset = "0x30")]
    private LimbIK _limb;

    [Token(Token = "0x40043F1")]
    [FieldOffset(Offset = "0x38")]
    private AnimationCurve _c;

    [Token(Token = "0x40043F2")]
    [FieldOffset(Offset = "0x40")]
    [Header("Curves")]
    public AnimationCurve OnCurve;

    [Token(Token = "0x40043F3")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve OffCurve;

    [Token(Token = "0x40043F4")]
    [FieldOffset(Offset = "0x50")]
    private float _speed;

    [Token(Token = "0x40043F5")]
    [FieldOffset(Offset = "0x54")]
    [Header("Debug")]
    public float TimeScale;

    [Token(Token = "0x40043F6")]
    [FieldOffset(Offset = "0x58")]
    public int GripType;

    [Token(Token = "0x40043F7")]
    [FieldOffset(Offset = "0x5C")]
    private float _time;

    [Token(Token = "0x600505B")]
    [Address(RVA = "0x1E85FC0", Offset = "0x1E849C0", VA = "0x181E85FC0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600505B token=0x600505B RVA=0x1E85FC0");
    }

    [Token(Token = "0x600505C")]
    [Address(RVA = "0x1E86110", Offset = "0x1E84B10", VA = "0x181E86110")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600505C token=0x600505C RVA=0x1E86110");
    }

    [Token(Token = "0x600505D")]
    [Address(RVA = "0x1E86380", Offset = "0x1E84D80", VA = "0x181E86380")]
    public void GripOn(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600505D token=0x600505D RVA=0x1E86380");
    }

    [Token(Token = "0x600505E")]
    [Address(RVA = "0x1E864E0", Offset = "0x1E84EE0", VA = "0x181E864E0")]
    public void GripOff(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600505E token=0x600505E RVA=0x1E864E0");
    }

    [Token(Token = "0x600505F")]
    [Address(RVA = "0x1E86640", Offset = "0x1E85040", VA = "0x181E86640")]
    public KibaIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600505F token=0x600505F RVA=0x1E86640");
    }
}
