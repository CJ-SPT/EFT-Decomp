// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CFC")]
[UsedImplicitly]
public sealed class SubtitlesView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CFD")]
    [CompilerGenerated]
    private struct _003CAddCCLine_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4013B0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013B10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013B11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SubtitlesView _003C_003E4__this;

        [Token(Token = "0x4013B12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Subtitles.ActiveCCLine line;

        [Token(Token = "0x4013B13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60172EC")]
        [Address(RVA = "0x1780930", Offset = "0x177F330", VA = "0x181780930", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172EC token=0x60172EC RVA=0x1780930");
        }

        [Token(Token = "0x60172ED")]
        [Address(RVA = "0x1780C70", Offset = "0x177F670", VA = "0x181780C70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172ED token=0x60172ED RVA=0x1780C70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CFE")]
    [CompilerGenerated]
    private struct _003CShowSubtitles_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4013B14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013B15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013B16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SubtitlesView _003C_003E4__this;

        [Token(Token = "0x4013B17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<SubtitleParams> ccData;

        [Token(Token = "0x4013B18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<double> passedTime;

        [Token(Token = "0x4013B19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Subtitles _003CcurrentSubs_003E5__2;

        [Token(Token = "0x4013B1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskCompletionSource _003CtaskSource_003E5__3;

        [Token(Token = "0x4013B1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60172EE")]
        [Address(RVA = "0x1780CD0", Offset = "0x177F6D0", VA = "0x181780CD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172EE token=0x60172EE RVA=0x1780CD0");
        }

        [Token(Token = "0x60172EF")]
        [Address(RVA = "0x1781D50", Offset = "0x1780750", VA = "0x181781D50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172EF token=0x60172EF RVA=0x1781D50");
        }
    }

    [Token(Token = "0x4013B0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _textField;

    [Token(Token = "0x4013B0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly CompositeDisposable _currentSubsDisposable;

    [Token(Token = "0x4013B0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly HashSet<Subtitles.ActiveCCLine> _activeLines;

    [Token(Token = "0x60172E6")]
    [Address(RVA = "0x177FF80", Offset = "0x177E980", VA = "0x18177FF80")]
    [AsyncStateMachine(typeof(_003CShowSubtitles_003Ed__3))]
    public Task ShowSubtitles(IEnumerable<SubtitleParams> ccData, [Optional] Func<double> passedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E6 token=0x60172E6 RVA=0x177FF80");
    }

    [Token(Token = "0x60172E7")]
    [Address(RVA = "0x1780200", Offset = "0x177EC00", VA = "0x181780200")]
    private void ShowCCLine(Subtitles.ActiveCCLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E7 token=0x60172E7 RVA=0x1780200");
    }

    [Token(Token = "0x60172E8")]
    [Address(RVA = "0x17802C0", Offset = "0x177ECC0", VA = "0x1817802C0")]
    [AsyncStateMachine(typeof(_003CAddCCLine_003Ed__5))]
    private Task AddCCLine(Subtitles.ActiveCCLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E8 token=0x60172E8 RVA=0x17802C0");
    }

    [Token(Token = "0x60172E9")]
    [Address(RVA = "0x17804C0", Offset = "0x177EEC0", VA = "0x1817804C0")]
    private void CompileText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E9 token=0x60172E9 RVA=0x17804C0");
    }

    [Token(Token = "0x60172EA")]
    [Address(RVA = "0x1780740", Offset = "0x177F140", VA = "0x181780740")]
    public SubtitlesView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172EA token=0x60172EA RVA=0x1780740");
    }

    [Token(Token = "0x60172EB")]
    [Address(RVA = "0x17808E0", Offset = "0x177F2E0", VA = "0x1817808E0")]
    [CompilerGenerated]
    private void _003CShowSubtitles_003Eb__3_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172EB token=0x60172EB RVA=0x17808E0");
    }
}
