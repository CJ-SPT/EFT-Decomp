// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002711")]
public class FoldingPopperTarget : MonoBehaviour, IFoldingTarget
{
    [Token(Token = "0x2002712")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x400DAA9")]
        [FieldOffset(Offset = "0x10")]
        public FoldingPopperTarget _003C_003E4__this;

        [Token(Token = "0x400DAAA")]
        [FieldOffset(Offset = "0x18")]
        public float targetPercent;

        [Token(Token = "0x600F3F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F9 token=0x600F3F9 RVA=0x6C2000");
        }

        [Token(Token = "0x600F3FA")]
        [Address(RVA = "0xDFF050", Offset = "0xDFDA50", VA = "0x180DFF050")]
        internal void _003CFold_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FA token=0x600F3FA RVA=0xDFF050");
        }
    }

    [Token(Token = "0x2002713")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x400DAAB")]
        [FieldOffset(Offset = "0x10")]
        public FoldingPopperTarget _003C_003E4__this;

        [Token(Token = "0x400DAAC")]
        [FieldOffset(Offset = "0x18")]
        public float targetPercent;

        [Token(Token = "0x600F3FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FB token=0x600F3FB RVA=0x6C2000");
        }

        [Token(Token = "0x600F3FC")]
        [Address(RVA = "0xDFF100", Offset = "0xDFDB00", VA = "0x180DFF100")]
        internal void _003CUnfold_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FC token=0x600F3FC RVA=0xDFF100");
        }
    }

    [Token(Token = "0x400DA91")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _duration;

    [Token(Token = "0x400DA92")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private Transform _target;

    [Token(Token = "0x400DA93")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _targetUpEase;

    [Token(Token = "0x400DA94")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _targetDownEase;

    [Token(Token = "0x400DA95")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector3 _targetUpRotation;

    [Token(Token = "0x400DA96")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private Vector3 _targetDownRotation;

    [Token(Token = "0x400DA97")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    private Transform _roller;

    [Token(Token = "0x400DA98")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AnimationCurve _rollerUpEase;

    [Token(Token = "0x400DA99")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private AnimationCurve _rollerDownEase;

    [Token(Token = "0x400DA9A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector3 _rollerUpRotation;

    [Token(Token = "0x400DA9B")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private Vector3 _rollerDownRotation;

    [Token(Token = "0x400DA9C")]
    [FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    private AudioSource[] _foldAudios;

    [Token(Token = "0x400DA9D")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AudioSource _unfoldAudio;

    [Token(Token = "0x400DA9E")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private AudioSource _rockingAudio;

    [Token(Token = "0x400DA9F")]
    [FieldOffset(Offset = "0xA0")]
    private Quaternion _targetUpQuaternion;

    [Token(Token = "0x400DAA0")]
    [FieldOffset(Offset = "0xB0")]
    private Quaternion _targetDownQuaternion;

    [Token(Token = "0x400DAA1")]
    [FieldOffset(Offset = "0xC0")]
    private Quaternion _rollerUpQuaternion;

    [Token(Token = "0x400DAA2")]
    [FieldOffset(Offset = "0xD0")]
    private Quaternion _rollerDownQuaternion;

    [Token(Token = "0x400DAA3")]
    [FieldOffset(Offset = "0xE0")]
    private float _targetDefaultAngle;

    [Token(Token = "0x400DAA4")]
    [FieldOffset(Offset = "0xE4")]
    private float _rollerDefaultAngle;

    [Token(Token = "0x400DAA5")]
    [FieldOffset(Offset = "0xE8")]
    private FoldingTargetState _currentState;

    [Token(Token = "0x400DAA6")]
    [FieldOffset(Offset = "0xEC")]
    private float _changeStateTime;

    [Token(Token = "0x400DAA7")]
    [FieldOffset(Offset = "0xF0")]
    private AudioSource _currentAudio;

    [Token(Token = "0x400DAA8")]
    [FieldOffset(Offset = "0xF8")]
    private Sequence _currentSequence;

    [Token(Token = "0x1700233A")]
    public bool Folded
    {
        [Token(Token = "0x600F3E8")]
        [Address(RVA = "0xDFD130", Offset = "0xDFBB30", VA = "0x180DFD130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3E8 token=0x600F3E8 RVA=0xDFD130"); }
    }

    [Token(Token = "0x1700233B")]
    public bool Unfolded
    {
        [Token(Token = "0x600F3E9")]
        [Address(RVA = "0xDFD140", Offset = "0xDFBB40", VA = "0x180DFD140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3E9 token=0x600F3E9 RVA=0xDFD140"); }
    }

    [Token(Token = "0x1700233C")]
    public float StateTime
    {
        [Token(Token = "0x600F3EA")]
        [Address(RVA = "0xDFD150", Offset = "0xDFBB50", VA = "0x180DFD150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3EA token=0x600F3EA RVA=0xDFD150"); }
    }

    [Token(Token = "0x600F3EB")]
    [Address(RVA = "0xDFD1B0", Offset = "0xDFBBB0", VA = "0x180DFD1B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3EB token=0x600F3EB RVA=0xDFD1B0");
    }

    [Token(Token = "0x600F3EC")]
    [Address(RVA = "0xDFD540", Offset = "0xDFBF40", VA = "0x180DFD540", Slot = "4")]
    public Task Fold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3EC token=0x600F3EC RVA=0xDFD540");
    }

    [Token(Token = "0x600F3ED")]
    [Address(RVA = "0xDFDCC0", Offset = "0xDFC6C0", VA = "0x180DFDCC0", Slot = "5")]
    public Task Unfold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3ED token=0x600F3ED RVA=0xDFDCC0");
    }

    [Token(Token = "0x600F3EE")]
    [Address(RVA = "0xDFE440", Offset = "0xDFCE40", VA = "0x180DFE440", Slot = "6")]
    public Task Rocking(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3EE token=0x600F3EE RVA=0xDFE440");
    }

    [Token(Token = "0x600F3EF")]
    [Address(RVA = "0xDFEC70", Offset = "0xDFD670", VA = "0x180DFEC70")]
    public void OnStartCommon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3EF token=0x600F3EF RVA=0xDFEC70");
    }

    [Token(Token = "0x600F3F0")]
    [Address(RVA = "0xDFECD0", Offset = "0xDFD6D0", VA = "0x180DFECD0")]
    public void OnCompleteFold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F0 token=0x600F3F0 RVA=0xDFECD0");
    }

    [Token(Token = "0x600F3F1")]
    [Address(RVA = "0xDFED30", Offset = "0xDFD730", VA = "0x180DFED30")]
    public void OnCompleteUnfold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F1 token=0x600F3F1 RVA=0xDFED30");
    }

    [Token(Token = "0x600F3F2")]
    [Address(RVA = "0xDFED90", Offset = "0xDFD790", VA = "0x180DFED90")]
    private float GetPercentage(Quaternion leftRotation, Quaternion rightRotation, float defaultAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F2 token=0x600F3F2 RVA=0xDFED90");
    }

    [Token(Token = "0x600F3F3")]
    [Address(RVA = "0xDFEE40", Offset = "0xDFD840", VA = "0x180DFEE40")]
    private float GetDuration(float percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F3 token=0x600F3F3 RVA=0xDFEE40");
    }

    [Token(Token = "0x600F3F4")]
    [Address(RVA = "0xDFEE50", Offset = "0xDFD850", VA = "0x180DFEE50")]
    public void PlayFoldAudio(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F4 token=0x600F3F4 RVA=0xDFEE50");
    }

    [Token(Token = "0x600F3F5")]
    [Address(RVA = "0xDFEEF0", Offset = "0xDFD8F0", VA = "0x180DFEEF0")]
    public void PlayUnfoldAudio(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F5 token=0x600F3F5 RVA=0xDFEEF0");
    }

    [Token(Token = "0x600F3F6")]
    [Address(RVA = "0xDFEF10", Offset = "0xDFD910", VA = "0x180DFEF10")]
    public void PlayRockingAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F6 token=0x600F3F6 RVA=0xDFEF10");
    }

    [Token(Token = "0x600F3F7")]
    [Address(RVA = "0xDFEF30", Offset = "0xDFD930", VA = "0x180DFEF30")]
    public void PlayAudio(AudioSource audioSource, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F7 token=0x600F3F7 RVA=0xDFEF30");
    }

    [Token(Token = "0x600F3F8")]
    [Address(RVA = "0xDFEFF0", Offset = "0xDFD9F0", VA = "0x180DFEFF0")]
    public FoldingPopperTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3F8 token=0x600F3F8 RVA=0xDFEFF0");
    }
}
