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

[Token(Token = "0x200345B")]
public sealed class DialogLaptopPresenter : DialogMediaPresenter
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200345C")]
    [CompilerGenerated]
    private struct _003CExecuteDialogOption_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4010BE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DialogLaptopPresenter _003C_003E4__this;

        [Token(Token = "0x4010BE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D8B")]
        [Address(RVA = "0x12B09D0", Offset = "0x12AF3D0", VA = "0x1812B09D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D8B token=0x6013D8B RVA=0x12B09D0");
        }

        [Token(Token = "0x6013D8C")]
        [Address(RVA = "0x12B0DC0", Offset = "0x12AF7C0", VA = "0x1812B0DC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D8C token=0x6013D8C RVA=0x12B0DC0");
        }
    }

    [Token(Token = "0x4010BDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DialogueVideoAnimationPlayer _videoAnimationPlayer;

    [Token(Token = "0x4010BDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _videoImageReplacer;

    [Token(Token = "0x4010BE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DynamicIterativeTextOutput _dynamicIterativeTextOutput;

    [Token(Token = "0x4010BE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private AmbientAudioFilterBase _audioFilter;

    [Token(Token = "0x6013D85")]
    [Address(RVA = "0x12B01E0", Offset = "0x12AEBE0", VA = "0x1812B01E0", Slot = "23")]
    public override void Show(
        ClientDialogController dialogController,
        CinemachineVirtualCamera dialogueCamera,
        LipSyncDictionary lipSyncDictionary
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D85 token=0x6013D85 RVA=0x12B01E0");
    }

    [Token(Token = "0x6013D86")]
    [Address(RVA = "0x12B0360", Offset = "0x12AED60", VA = "0x1812B0360", Slot = "24")]
    public override void ShowPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D86 token=0x6013D86 RVA=0x12B0360");
    }

    [Token(Token = "0x6013D87")]
    [Address(RVA = "0x12B05D0", Offset = "0x12AEFD0", VA = "0x1812B05D0", Slot = "27")]
    [AsyncStateMachine(typeof(_003CExecuteDialogOption_003Ed__6))]
    public override Task ExecuteDialogOption(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D87 token=0x6013D87 RVA=0x12B05D0");
    }

    [Token(Token = "0x6013D88")]
    [Address(RVA = "0x12B07D0", Offset = "0x12AF1D0", VA = "0x1812B07D0", Slot = "25")]
    protected override void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D88 token=0x6013D88 RVA=0x12B07D0");
    }

    [Token(Token = "0x6013D89")]
    [Address(RVA = "0x12B0990", Offset = "0x12AF390", VA = "0x1812B0990", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D89 token=0x6013D89 RVA=0x12B0990");
    }

    [Token(Token = "0x6013D8A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialogLaptopPresenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D8A token=0x6013D8A RVA=0xBD6320");
    }
}
