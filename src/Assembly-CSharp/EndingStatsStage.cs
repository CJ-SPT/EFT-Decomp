// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000C85")]
public class EndingStatsStage : FinalStatisticScreenStage
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C86")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4004ADD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004ADE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004ADF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EndingStatsStage _003C_003E4__this;

        [Token(Token = "0x4004AE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600576C")]
        [Address(RVA = "0x1F14800", Offset = "0x1F13200", VA = "0x181F14800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600576C token=0x600576C RVA=0x1F14800");
        }

        [Token(Token = "0x600576D")]
        [Address(RVA = "0x1F14F20", Offset = "0x1F13920", VA = "0x181F14F20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600576D token=0x600576D RVA=0x1F14F20");
        }
    }

    [Token(Token = "0x4004AD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _endingIcon;

    [Token(Token = "0x4004AD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _endingTitle;

    [Token(Token = "0x4004AD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _endingDescription;

    [Token(Token = "0x4004ADA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _endingProgressText;

    [Token(Token = "0x4004ADB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CanvasGroup _captionCanvasGroup;

    [Token(Token = "0x4004ADC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    protected FinalStatisticsConsequences _finalStatisticsConsequences;

    [Token(Token = "0x6005768")]
    [Address(RVA = "0x1F14300", Offset = "0x1F12D00", VA = "0x181F14300", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__6))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005768 token=0x6005768 RVA=0x1F14300");
    }

    [Token(Token = "0x6005769")]
    [Address(RVA = "0x1F144B0", Offset = "0x1F12EB0", VA = "0x181F144B0")]
    private void FillData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005769 token=0x6005769 RVA=0x1F144B0");
    }

    [Token(Token = "0x600576A")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    public EndingStatsStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600576A token=0x600576A RVA=0x14BC6A0");
    }

    [Token(Token = "0x600576B")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600576B token=0x600576B RVA=0x14BC6B0");
    }
}
