// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UI.Utilities;
using UnityEngine;

namespace UI;

[Token(Token = "0x2000FBC")]
public class RecorderRaidPanel : UIInputNode
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000FBD")]
    [CompilerGenerated]
    private struct _003CPlayProcess_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400624B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400624C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400624D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RecorderRaidPanel _003C_003E4__this;

        [Token(Token = "0x400624E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float totalTime;

        [Token(Token = "0x400624F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4006250")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CcurrentTime_003E5__3;

        [Token(Token = "0x4006251")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private string _003CmaxTime_003E5__4;

        [Token(Token = "0x4006252")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006A4A")]
        [Address(RVA = "0x2135550", Offset = "0x2133F50", VA = "0x182135550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4A token=0x6006A4A RVA=0x2135550");
        }

        [Token(Token = "0x6006A4B")]
        [Address(RVA = "0x2135990", Offset = "0x2134390", VA = "0x182135990", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4B token=0x6006A4B RVA=0x2135990");
        }
    }

    [Token(Token = "0x4006245")]
    private const string TIME_FORMAT = "mm\\:ss";

    [Token(Token = "0x4006246")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TickerLine _tickerLine;

    [Token(Token = "0x4006247")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _tapeNameLabel;

    [Token(Token = "0x4006248")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _timerLabel;

    [Token(Token = "0x4006249")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _keyLabel;

    [Token(Token = "0x400624A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private CancellationTokenSource _tokenSrc;

    [Token(Token = "0x6006A41")]
    [Address(RVA = "0x2134CB0", Offset = "0x21336B0", VA = "0x182134CB0")]
    public void SetTape(string tapeName, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A41 token=0x6006A41 RVA=0x2134CB0");
    }

    [Token(Token = "0x6006A42")]
    [Address(RVA = "0x21350A0", Offset = "0x2133AA0", VA = "0x1821350A0")]
    [AsyncStateMachine(typeof(_003CPlayProcess_003Ed__7))]
    private Task PlayProcess(float totalTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A42 token=0x6006A42 RVA=0x21350A0");
    }

    [Token(Token = "0x6006A43")]
    [Address(RVA = "0x2135280", Offset = "0x2133C80", VA = "0x182135280")]
    private void ValidateInputKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A43 token=0x6006A43 RVA=0x2135280");
    }

    [Token(Token = "0x6006A44")]
    [Address(RVA = "0x2135330", Offset = "0x2133D30", VA = "0x182135330")]
    private string GetTimeString(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A44 token=0x6006A44 RVA=0x2135330");
    }

    [Token(Token = "0x6006A45")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A45 token=0x6006A45 RVA=0x6C36F0");
    }

    [Token(Token = "0x6006A46")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A46 token=0x6006A46 RVA=0x6C2000");
    }

    [Token(Token = "0x6006A47")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A47 token=0x6006A47 RVA=0x6C36F0");
    }

    [Token(Token = "0x6006A48")]
    [Address(RVA = "0x2135440", Offset = "0x2133E40", VA = "0x182135440", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A48 token=0x6006A48 RVA=0x2135440");
    }

    [Token(Token = "0x6006A49")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public RecorderRaidPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A49 token=0x6006A49 RVA=0xDC8C00");
    }
}
