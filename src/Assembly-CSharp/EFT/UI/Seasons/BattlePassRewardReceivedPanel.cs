// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.InputSystem;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FDA")]
[ExecuteInEditMode]
public sealed class BattlePassRewardReceivedPanel : UIInputNode, BattlePassRewardReceivedPanel.ITweenController
{
    [Token(Token = "0x2003FDB")]
    public interface ITweenController
    {
        [Token(Token = "0x601859C")]
        Task Run(Tween tween);
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FDC")]
    [CompilerGenerated]
    private struct _003CCloseFade_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassRewardReceivedPanel _003C_003E4__this;

        [Token(Token = "0x4014B97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601859D")]
        [Address(RVA = "0x1906580", Offset = "0x1904F80", VA = "0x181906580", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601859D token=0x601859D RVA=0x1906580");
        }

        [Token(Token = "0x601859E")]
        [Address(RVA = "0x1906930", Offset = "0x1905330", VA = "0x181906930", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601859E token=0x601859E RVA=0x1906930");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FDD")]
    [CompilerGenerated]
    private struct _003CEFT_002DUI_002DSeasons_002DBattlePassRewardReceivedPanel_002DITweenController_002DRun_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassRewardReceivedPanel _003C_003E4__this;

        [Token(Token = "0x4014B9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Tween tween;

        [Token(Token = "0x4014B9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601859F")]
        [Address(RVA = "0x1906990", Offset = "0x1905390", VA = "0x181906990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601859F token=0x601859F RVA=0x1906990");
        }

        [Token(Token = "0x60185A0")]
        [Address(RVA = "0x1906CE0", Offset = "0x19056E0", VA = "0x181906CE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A0 token=0x60185A0 RVA=0x1906CE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FDE")]
    [CompilerGenerated]
    private struct _003CFadeIn_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014BA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassRewardReceivedPanel _003C_003E4__this;

        [Token(Token = "0x4014BA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ITweenController tweenController;

        [Token(Token = "0x4014BA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014BA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task _003CbackgroundTask_003E5__3;

        [Token(Token = "0x4014BA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task _003CtextTask_003E5__4;

        [Token(Token = "0x4014BA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Task _003ChighlightTask_003E5__5;

        [Token(Token = "0x4014BA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60185A1")]
        [Address(RVA = "0x1906D40", Offset = "0x1905740", VA = "0x181906D40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A1 token=0x60185A1 RVA=0x1906D40");
        }

        [Token(Token = "0x60185A2")]
        [Address(RVA = "0x1907DB0", Offset = "0x19067B0", VA = "0x181907DB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A2 token=0x60185A2 RVA=0x1907DB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FDF")]
    [CompilerGenerated]
    private struct _003CFadeOut_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x4014BA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014BA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014BA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassRewardReceivedPanel _003C_003E4__this;

        [Token(Token = "0x4014BAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ITweenController tweenController;

        [Token(Token = "0x4014BAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014BAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task _003CbuttonTask_003E5__3;

        [Token(Token = "0x4014BAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task _003CbackgroundTask_003E5__4;

        [Token(Token = "0x4014BAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60185A3")]
        [Address(RVA = "0x1907E10", Offset = "0x1906810", VA = "0x181907E10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A3 token=0x60185A3 RVA=0x1907E10");
        }

        [Token(Token = "0x60185A4")]
        [Address(RVA = "0x1908850", Offset = "0x1907250", VA = "0x181908850", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A4 token=0x60185A4 RVA=0x1908850");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FE0")]
    [CompilerGenerated]
    private struct _003CShowFade_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4014BAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014BB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014BB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassRewardReceivedPanel _003C_003E4__this;

        [Token(Token = "0x4014BB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014BB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60185A5")]
        [Address(RVA = "0x19088B0", Offset = "0x19072B0", VA = "0x1819088B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A5 token=0x60185A5 RVA=0x19088B0");
        }

        [Token(Token = "0x60185A6")]
        [Address(RVA = "0x1908C50", Offset = "0x1907650", VA = "0x181908C50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185A6 token=0x60185A6 RVA=0x1908C50");
        }
    }

    [Token(Token = "0x4014B88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014B89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4014B8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _nameField;

    [Token(Token = "0x4014B8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DefaultUIButton _continueButton;

    [Token(Token = "0x4014B8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private EUISoundType _showSound;

    [Token(Token = "0x4014B8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _textGroup;

    [Token(Token = "0x4014B8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _imageGroup;

    [Token(Token = "0x4014B8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _highlightGroup;

    [Token(Token = "0x4014B90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _buttonGroup;

    [Token(Token = "0x4014B91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RectMask2D _mask;

    [Token(Token = "0x4014B92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private bool _animationComplete;

    [Token(Token = "0x4014B93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly List<Tween> _tweens;

    [Token(Token = "0x601858E")]
    [Address(RVA = "0x1905140", Offset = "0x1903B40", VA = "0x181905140")]
    public void Show(BattlePassReward reward, Rect imageSize, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601858E token=0x601858E RVA=0x1905140");
    }

    [Token(Token = "0x601858F")]
    [Address(RVA = "0x1905770", Offset = "0x1904170", VA = "0x181905770")]
    [AsyncStateMachine(typeof(_003CShowFade_003Ed__14))]
    private Task ShowFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601858F token=0x601858F RVA=0x1905770");
    }

    [Token(Token = "0x6018590")]
    [Address(RVA = "0x1905920", Offset = "0x1904320", VA = "0x181905920")]
    [AsyncStateMachine(typeof(_003CCloseFade_003Ed__15))]
    private Task CloseFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018590 token=0x6018590 RVA=0x1905920");
    }

    [Token(Token = "0x6018591")]
    [Address(RVA = "0x1905AD0", Offset = "0x19044D0", VA = "0x181905AD0")]
    [AsyncStateMachine(typeof(_003CFadeIn_003Ed__16))]
    public Task FadeIn(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018591 token=0x6018591 RVA=0x1905AD0");
    }

    [Token(Token = "0x6018592")]
    [Address(RVA = "0x1905CF0", Offset = "0x19046F0", VA = "0x181905CF0")]
    [AsyncStateMachine(typeof(_003CFadeOut_003Ed__17))]
    public Task FadeOut(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018592 token=0x6018592 RVA=0x1905CF0");
    }

    [Token(Token = "0x6018593")]
    [Address(RVA = "0x1905F00", Offset = "0x1904900", VA = "0x181905F00", Slot = "24")]
    [AsyncStateMachine(typeof(_003CEFT_002DUI_002DSeasons_002DBattlePassRewardReceivedPanel_002DITweenController_002DRun_003Ed__18))]
    private Task EFT_002EUI_002ESeasons_002EBattlePassRewardReceivedPanel_002EITweenController_002ERun(Tween tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018593 token=0x6018593 RVA=0x1905F00");
    }

    [Token(Token = "0x6018594")]
    [Address(RVA = "0x1906100", Offset = "0x1904B00", VA = "0x181906100")]
    private void StopTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018594 token=0x6018594 RVA=0x1906100");
    }

    [Token(Token = "0x6018595")]
    [Address(RVA = "0x19062C0", Offset = "0x1904CC0", VA = "0x1819062C0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018595 token=0x6018595 RVA=0x19062C0");
    }

    [Token(Token = "0x6018596")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018596 token=0x6018596 RVA=0x142C8A0");
    }

    [Token(Token = "0x6018597")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018597 token=0x6018597 RVA=0x90B070");
    }

    [Token(Token = "0x6018598")]
    [Address(RVA = "0x1544870", Offset = "0x1543270", VA = "0x181544870")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018598 token=0x6018598 RVA=0x1544870");
    }

    [Token(Token = "0x6018599")]
    [Address(RVA = "0x19063C0", Offset = "0x1904DC0", VA = "0x1819063C0")]
    public BattlePassRewardReceivedPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018599 token=0x6018599 RVA=0x19063C0");
    }

    [Token(Token = "0x601859A")]
    [Address(RVA = "0x19064A0", Offset = "0x1904EA0", VA = "0x1819064A0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601859A token=0x601859A RVA=0x19064A0");
    }

    [Token(Token = "0x601859B")]
    [Address(RVA = "0x1906550", Offset = "0x1904F50", VA = "0x181906550")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601859B token=0x601859B RVA=0x1906550");
    }
}
