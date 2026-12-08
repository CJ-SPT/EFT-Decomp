// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cutscene;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042D6")]
public sealed class SequenceReader : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042D7")]
    [CompilerGenerated]
    private struct _003CPlay_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x401590E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401590F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015910")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SequenceReader _003C_003E4__this;

        [Token(Token = "0x4015911")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4015912")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601957C")]
        [Address(RVA = "0x1A49270", Offset = "0x1A47C70", VA = "0x181A49270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601957C token=0x601957C RVA=0x1A49270");
        }

        [Token(Token = "0x601957D")]
        [Address(RVA = "0x1A495C0", Offset = "0x1A47FC0", VA = "0x181A495C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601957D token=0x601957D RVA=0x1A495C0");
        }
    }

    [Token(Token = "0x4015908")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [TextArea(4, 32)]
    public string json;

    [Token(Token = "0x4015909")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Animator _animator;

    [Token(Token = "0x401590A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ULipSyncCurvesPlayer _lipSyncPlayer;

    [Token(Token = "0x401590B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AnimationDictionary _animationDictionary;

    [Token(Token = "0x401590C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private SecondaryAnimationDictionary _secondaryAnimationDictionary;

    [Token(Token = "0x401590D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private LipSyncDictionary _lipSyncDictionary;

    [Token(Token = "0x6019577")]
    [Address(RVA = "0x1A48870", Offset = "0x1A47270", VA = "0x181A48870")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019577 token=0x6019577 RVA=0x1A48870");
    }

    [Token(Token = "0x6019578")]
    [Address(RVA = "0x1A48B90", Offset = "0x1A47590", VA = "0x181A48B90")]
    private bool ParseJson(out CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019578 token=0x6019578 RVA=0x1A48B90");
    }

    [Token(Token = "0x6019579")]
    [Address(RVA = "0x1A48D20", Offset = "0x1A47720", VA = "0x181A48D20")]
    [ContextMenu("Play")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019579 token=0x6019579 RVA=0x1A48D20");
    }

    [Token(Token = "0x601957A")]
    [Address(RVA = "0x1A49070", Offset = "0x1A47A70", VA = "0x181A49070")]
    [AsyncStateMachine(typeof(_003CPlay_003Ed__9))]
    public Task Play(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601957A token=0x601957A RVA=0x1A49070");
    }

    [Token(Token = "0x601957B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SequenceReader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601957B token=0x601957B RVA=0x6C3700");
    }
}
