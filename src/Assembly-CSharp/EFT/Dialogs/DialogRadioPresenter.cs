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
using UnityEngine.UI;

namespace EFT.Dialogs;

[Token(Token = "0x200345F")]
public sealed class DialogRadioPresenter : DialogMediaPresenter
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003460")]
    [CompilerGenerated]
    private struct _003CExecuteDialogOption_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4010BFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DialogRadioPresenter _003C_003E4__this;

        [Token(Token = "0x4010BFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013DA5")]
        [Address(RVA = "0x12B21B0", Offset = "0x12B0BB0", VA = "0x1812B21B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA5 token=0x6013DA5 RVA=0x12B21B0");
        }

        [Token(Token = "0x6013DA6")]
        [Address(RVA = "0x12B2670", Offset = "0x12B1070", VA = "0x1812B2670", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA6 token=0x6013DA6 RVA=0x12B2670");
        }
    }

    [Token(Token = "0x4010BF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4010BF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _fillImage;

    [Token(Token = "0x4010BF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private AmbientAudioFilterBase _audioFilter;

    [Token(Token = "0x4010BF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private AudioVisualizer _audioVisualizer;

    [Token(Token = "0x4010BF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _canUpdate;

    [Token(Token = "0x6013D9E")]
    [Address(RVA = "0x12B19E0", Offset = "0x12B03E0", VA = "0x1812B19E0", Slot = "23")]
    public override void Show(
        ClientDialogController dialogController,
        CinemachineVirtualCamera dialogueCamera,
        LipSyncDictionary lipSyncDictionary
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9E token=0x6013D9E RVA=0x12B19E0");
    }

    [Token(Token = "0x6013D9F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public override void ShowPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9F token=0x6013D9F RVA=0x6C2000");
    }

    [Token(Token = "0x6013DA0")]
    [Address(RVA = "0x12B1CE0", Offset = "0x12B06E0", VA = "0x1812B1CE0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA0 token=0x6013DA0 RVA=0x12B1CE0");
    }

    [Token(Token = "0x6013DA1")]
    [Address(RVA = "0x12B1D10", Offset = "0x12B0710", VA = "0x1812B1D10", Slot = "27")]
    [AsyncStateMachine(typeof(_003CExecuteDialogOption_003Ed__8))]
    public override Task ExecuteDialogOption(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA1 token=0x6013DA1 RVA=0x12B1D10");
    }

    [Token(Token = "0x6013DA2")]
    [Address(RVA = "0x12B1F10", Offset = "0x12B0910", VA = "0x1812B1F10", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA2 token=0x6013DA2 RVA=0x12B1F10");
    }

    [Token(Token = "0x6013DA3")]
    [Address(RVA = "0x12B20B0", Offset = "0x12B0AB0", VA = "0x1812B20B0", Slot = "25")]
    protected override void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA3 token=0x6013DA3 RVA=0x12B20B0");
    }

    [Token(Token = "0x6013DA4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialogRadioPresenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DA4 token=0x6013DA4 RVA=0xBD6320");
    }
}
