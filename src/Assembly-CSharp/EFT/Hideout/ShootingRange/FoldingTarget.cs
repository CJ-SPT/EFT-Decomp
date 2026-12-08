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

[Token(Token = "0x2002714")]
public class FoldingTarget : MonoBehaviour, IFoldingTarget
{
    [Token(Token = "0x2002715")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400DAB9")]
        [FieldOffset(Offset = "0x10")]
        public FoldingTarget _003C_003E4__this;

        [Token(Token = "0x400DABA")]
        [FieldOffset(Offset = "0x18")]
        public float percent;

        [Token(Token = "0x600F40C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40C token=0x600F40C RVA=0x6C2000");
        }

        [Token(Token = "0x600F40D")]
        [Address(RVA = "0xE00000", Offset = "0xDFEA00", VA = "0x180E00000")]
        internal void _003CFold_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40D token=0x600F40D RVA=0xE00000");
        }
    }

    [Token(Token = "0x2002716")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400DABB")]
        [FieldOffset(Offset = "0x10")]
        public FoldingTarget _003C_003E4__this;

        [Token(Token = "0x400DABC")]
        [FieldOffset(Offset = "0x18")]
        public float percent;

        [Token(Token = "0x600F40E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40E token=0x600F40E RVA=0x6C2000");
        }

        [Token(Token = "0x600F40F")]
        [Address(RVA = "0xE00030", Offset = "0xDFEA30", VA = "0x180E00030")]
        internal void _003CUnfold_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40F token=0x600F40F RVA=0xE00030");
        }
    }

    [Token(Token = "0x400DAAD")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _duration;

    [Token(Token = "0x400DAAE")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private Transform _target;

    [Token(Token = "0x400DAAF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector3 _targetUpRotation;

    [Token(Token = "0x400DAB0")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Vector3 _targetDownRotation;

    [Token(Token = "0x400DAB1")]
    [FieldOffset(Offset = "0x48")]
    [Space]
    [SerializeField]
    private AudioSource _foldAudio;

    [Token(Token = "0x400DAB2")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AudioSource _unfoldAudio;

    [Token(Token = "0x400DAB3")]
    [FieldOffset(Offset = "0x58")]
    private Quaternion _targetUpQuaternion;

    [Token(Token = "0x400DAB4")]
    [FieldOffset(Offset = "0x68")]
    private Quaternion _targetDownQuaternion;

    [Token(Token = "0x400DAB5")]
    [FieldOffset(Offset = "0x78")]
    private float _targetDefaultAngle;

    [Token(Token = "0x400DAB6")]
    [FieldOffset(Offset = "0x7C")]
    private FoldingTargetState _currentState;

    [Token(Token = "0x400DAB7")]
    [FieldOffset(Offset = "0x80")]
    private AudioSource _currentAudio;

    [Token(Token = "0x400DAB8")]
    [FieldOffset(Offset = "0x88")]
    private Sequence _currentSequence;

    [Token(Token = "0x1700233D")]
    public bool Unfolded
    {
        [Token(Token = "0x600F3FD")]
        [Address(RVA = "0xDFF130", Offset = "0xDFDB30", VA = "0x180DFF130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FD token=0x600F3FD RVA=0xDFF130"); }
    }

    [Token(Token = "0x1700233E")]
    public bool Folded
    {
        [Token(Token = "0x600F3FE")]
        [Address(RVA = "0xDFF140", Offset = "0xDFDB40", VA = "0x180DFF140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FE token=0x600F3FE RVA=0xDFF140"); }
    }

    [Token(Token = "0x600F3FF")]
    [Address(RVA = "0xDFF150", Offset = "0xDFDB50", VA = "0x180DFF150")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3FF token=0x600F3FF RVA=0xDFF150");
    }

    [Token(Token = "0x600F400")]
    [Address(RVA = "0xDFF320", Offset = "0xDFDD20", VA = "0x180DFF320", Slot = "4")]
    public Task Fold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F400 token=0x600F400 RVA=0xDFF320");
    }

    [Token(Token = "0x600F401")]
    [Address(RVA = "0xDFF840", Offset = "0xDFE240", VA = "0x180DFF840", Slot = "5")]
    public Task Unfold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F401 token=0x600F401 RVA=0xDFF840");
    }

    [Token(Token = "0x600F402")]
    [Address(RVA = "0xDFFD60", Offset = "0xDFE760", VA = "0x180DFFD60", Slot = "6")]
    public Task Rocking(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F402 token=0x600F402 RVA=0xDFFD60");
    }

    [Token(Token = "0x600F403")]
    [Address(RVA = "0xDFFE00", Offset = "0xDFE800", VA = "0x180DFFE00")]
    public void OnStartCommon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F403 token=0x600F403 RVA=0xDFFE00");
    }

    [Token(Token = "0x600F404")]
    [Address(RVA = "0xDFFE10", Offset = "0xDFE810", VA = "0x180DFFE10")]
    public void OnCompleteFold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F404 token=0x600F404 RVA=0xDFFE10");
    }

    [Token(Token = "0x600F405")]
    [Address(RVA = "0xDFFE20", Offset = "0xDFE820", VA = "0x180DFFE20")]
    public void OnCompleteUnfold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F405 token=0x600F405 RVA=0xDFFE20");
    }

    [Token(Token = "0x600F406")]
    [Address(RVA = "0xDFFE30", Offset = "0xDFE830", VA = "0x180DFFE30")]
    private float GetPercentage(Quaternion leftRotation, Quaternion rightRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F406 token=0x600F406 RVA=0xDFFE30");
    }

    [Token(Token = "0x600F407")]
    [Address(RVA = "0xDFEE40", Offset = "0xDFD840", VA = "0x180DFEE40")]
    private float GetDuration(float percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F407 token=0x600F407 RVA=0xDFEE40");
    }

    [Token(Token = "0x600F408")]
    [Address(RVA = "0xDFFED0", Offset = "0xDFE8D0", VA = "0x180DFFED0")]
    public void PlayFoldAudio(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F408 token=0x600F408 RVA=0xDFFED0");
    }

    [Token(Token = "0x600F409")]
    [Address(RVA = "0xDFFEE0", Offset = "0xDFE8E0", VA = "0x180DFFEE0")]
    public void PlayUnfoldAudio(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F409 token=0x600F409 RVA=0xDFFEE0");
    }

    [Token(Token = "0x600F40A")]
    [Address(RVA = "0xDFFEF0", Offset = "0xDFE8F0", VA = "0x180DFFEF0")]
    public void PlayAudio(AudioSource audioSource, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40A token=0x600F40A RVA=0xDFFEF0");
    }

    [Token(Token = "0x600F40B")]
    [Address(RVA = "0xDFFFB0", Offset = "0xDFE9B0", VA = "0x180DFFFB0")]
    public FoldingTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F40B token=0x600F40B RVA=0xDFFFB0");
    }
}
