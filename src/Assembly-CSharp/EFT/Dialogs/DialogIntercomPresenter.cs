// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cinemachine;
using EFT.AnimationSequencePlayer;
using Game.Hideout;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Dialogs;

[Token(Token = "0x2003459")]
public sealed class DialogIntercomPresenter : DialogMediaPresenter
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200345A")]
    [CompilerGenerated]
    private struct _003CExecuteDialogOption_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4010BDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DialogIntercomPresenter _003C_003E4__this;

        [Token(Token = "0x4010BDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D83")]
        [Address(RVA = "0x12AFCC0", Offset = "0x12AE6C0", VA = "0x1812AFCC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D83 token=0x6013D83 RVA=0x12AFCC0");
        }

        [Token(Token = "0x6013D84")]
        [Address(RVA = "0x12B0180", Offset = "0x12AEB80", VA = "0x1812B0180", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D84 token=0x6013D84 RVA=0x12B0180");
        }
    }

    [Token(Token = "0x4010BD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4010BD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AmbientAudioFilterBase _audioFilter;

    [Token(Token = "0x6013D7D")]
    [Address(RVA = "0x12AF700", Offset = "0x12AE100", VA = "0x1812AF700", Slot = "23")]
    public override void Show(
        ClientDialogController dialogController,
        CinemachineVirtualCamera dialogueCamera,
        LipSyncDictionary lipSyncDictionary
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7D token=0x6013D7D RVA=0x12AF700");
    }

    [Token(Token = "0x6013D7E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public override void ShowPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7E token=0x6013D7E RVA=0x6C2000");
    }

    [Token(Token = "0x6013D7F")]
    [Address(RVA = "0x12AF850", Offset = "0x12AE250", VA = "0x1812AF850", Slot = "27")]
    [AsyncStateMachine(typeof(_003CExecuteDialogOption_003Ed__4))]
    public override Task ExecuteDialogOption(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7F token=0x6013D7F RVA=0x12AF850");
    }

    [Token(Token = "0x6013D80")]
    [Address(RVA = "0x12AFA50", Offset = "0x12AE450", VA = "0x1812AFA50", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D80 token=0x6013D80 RVA=0x12AFA50");
    }

    [Token(Token = "0x6013D81")]
    [Address(RVA = "0x12AFBC0", Offset = "0x12AE5C0", VA = "0x1812AFBC0", Slot = "25")]
    protected override void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D81 token=0x6013D81 RVA=0x12AFBC0");
    }

    [Token(Token = "0x6013D82")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialogIntercomPresenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D82 token=0x6013D82 RVA=0xBD6320");
    }
}
