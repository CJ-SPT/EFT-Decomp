// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.Dialogs;

[Token(Token = "0x2003461")]
[ExecuteAlways]
public sealed class DialogueVideoAnimationPlayer : UIElement
{
    [Token(Token = "0x2003462")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4010C07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationTokenSource cancellationToken;

        [Token(Token = "0x6013DB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DB0 token=0x6013DB0 RVA=0x6C2000");
        }

        [Token(Token = "0x6013DB1")]
        [Address(RVA = "0x823A50", Offset = "0x822450", VA = "0x180823A50")]
        internal void _003CPlay_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DB1 token=0x6013DB1 RVA=0x823A50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003463")]
    [CompilerGenerated]
    private struct _003CPlay_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4010C08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010C09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010C0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogueVideoAnimationPlayer _003C_003E4__this;

        [Token(Token = "0x4010C0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string key;

        [Token(Token = "0x4010C0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float duration;

        [Token(Token = "0x4010C0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

        [Token(Token = "0x4010C0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationTokenRegistration _003C_003E7__wrap1;

        [Token(Token = "0x4010C0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private object _003C_003E7__wrap2;

        [Token(Token = "0x4010C10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x4010C11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010C12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private ValueTaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6013DB2")]
        [Address(RVA = "0x12B30C0", Offset = "0x12B1AC0", VA = "0x1812B30C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DB2 token=0x6013DB2 RVA=0x12B30C0");
        }

        [Token(Token = "0x6013DB3")]
        [Address(RVA = "0x12B3FD0", Offset = "0x12B29D0", VA = "0x1812B3FD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DB3 token=0x6013DB3 RVA=0x12B3FD0");
        }
    }

    [Token(Token = "0x4010BFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private VideoPlayer _videoPlayer;

    [Token(Token = "0x4010BFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RawImage _sourceImage;

    [Token(Token = "0x4010BFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x4010C00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4010C01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private VideoClip _idleVideoClip;

    [Token(Token = "0x4010C02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private VideoClip _speechVideoClip;

    [Token(Token = "0x4010C03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private VideoClip _transitionVideoClip;

    [Token(Token = "0x4010C04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private int _transitionDurationMilliSec;

    [Token(Token = "0x4010C05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private LipSyncDictionary _lipSyncDictionary;

    [Token(Token = "0x4010C06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x6013DA7")]
    [Address(RVA = "0x12B26D0", Offset = "0x12B10D0", VA = "0x1812B26D0")]
    public void Show(bool loop, LipSyncDictionary lipSyncDictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA7 token=0x6013DA7 RVA=0x12B26D0");
    }

    [Token(Token = "0x6013DA8")]
    [Address(RVA = "0x12B27B0", Offset = "0x12B11B0", VA = "0x1812B27B0")]
    [AsyncStateMachine(typeof(_003CPlay_003Ed__11))]
    public Task Play(string key, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA8 token=0x6013DA8 RVA=0x12B27B0");
    }

    [Token(Token = "0x6013DA9")]
    [Address(RVA = "0x12B29F0", Offset = "0x12B13F0", VA = "0x1812B29F0")]
    public void PlayIdle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA9 token=0x6013DA9 RVA=0x12B29F0");
    }

    [Token(Token = "0x6013DAA")]
    [Address(RVA = "0x12B2B00", Offset = "0x12B1500", VA = "0x1812B2B00")]
    private void Play(VideoClip clip, [CanBeNull] AudioClip audioClip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAA token=0x6013DAA RVA=0x12B2B00");
    }

    [Token(Token = "0x6013DAB")]
    [Address(RVA = "0x12B2B70", Offset = "0x12B1570", VA = "0x1812B2B70")]
    private void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAB token=0x6013DAB RVA=0x12B2B70");
    }

    [Token(Token = "0x6013DAC")]
    [Address(RVA = "0x12B2D50", Offset = "0x12B1750", VA = "0x1812B2D50")]
    private void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAC token=0x6013DAC RVA=0x12B2D50");
    }

    [Token(Token = "0x6013DAD")]
    [Address(RVA = "0x12B3020", Offset = "0x12B1A20", VA = "0x1812B3020")]
    public void StopWithCancellation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAD token=0x6013DAD RVA=0x12B3020");
    }

    [Token(Token = "0x6013DAE")]
    [Address(RVA = "0x12B0990", Offset = "0x12AF390", VA = "0x1812B0990", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAE token=0x6013DAE RVA=0x12B0990");
    }

    [Token(Token = "0x6013DAF")]
    [Address(RVA = "0x12B30A0", Offset = "0x12B1AA0", VA = "0x1812B30A0")]
    public DialogueVideoAnimationPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DAF token=0x6013DAF RVA=0x12B30A0");
    }
}
