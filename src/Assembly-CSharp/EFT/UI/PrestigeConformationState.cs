// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A05")]
public sealed class PrestigeConformationState : EftScreenState
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A06")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4012B95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012B96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012B97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeConformationState _003C_003E4__this;

        [Token(Token = "0x4012B98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601631C")]
        [Address(RVA = "0x15FEEA0", Offset = "0x15FD8A0", VA = "0x1815FEEA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601631C token=0x601631C RVA=0x15FEEA0");
        }

        [Token(Token = "0x601631D")]
        [Address(RVA = "0x15FF2F0", Offset = "0x15FDCF0", VA = "0x1815FF2F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601631D token=0x601631D RVA=0x15FF2F0");
        }
    }

    [Token(Token = "0x4012B86")]
    private const string DESCRIPTION_KEY = "Prestige/Conformation/Text";

    [Token(Token = "0x4012B87")]
    private const string DESCRIPTION_PVE_KEY = "Prestige/Conformation/Text/Pve";

    [Token(Token = "0x4012B88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _levelLastImage;

    [Token(Token = "0x4012B89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _levelCurrentImage;

    [Token(Token = "0x4012B8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _levelNextImage;

    [Token(Token = "0x4012B8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _layoutHolder;

    [Token(Token = "0x4012B8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _eftSaveLabel;

    [Token(Token = "0x4012B8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _arenaSaveLabel;

    [Token(Token = "0x4012B8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RectTransform _arenaBlock;

    [Token(Token = "0x4012B8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private LocalizedText _description;

    [Token(Token = "0x4012B90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _animationDuration;

    [Token(Token = "0x4012B91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    [SerializeField]
    private int _animationStartValue;

    [Token(Token = "0x4012B92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Ease _animationEase;

    [Token(Token = "0x4012B93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private TweenerCore<Vector2, Vector2, VectorOptions> _layoutTween;

    [Token(Token = "0x4012B94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private bool _firstTimeShow;

    [Token(Token = "0x6016317")]
    [Address(RVA = "0x15FE450", Offset = "0x15FCE50", VA = "0x1815FE450")]
    public void Init(int prestigeLevelToSet, EGameMode gameMode = EGameMode.Regular)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016317 token=0x6016317 RVA=0x15FE450");
    }

    [Token(Token = "0x6016318")]
    [Address(RVA = "0x15FEBE0", Offset = "0x15FD5E0", VA = "0x1815FEBE0", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__16))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016318 token=0x6016318 RVA=0x15FEBE0");
    }

    [Token(Token = "0x6016319")]
    [Address(RVA = "0x15FED90", Offset = "0x15FD790", VA = "0x1815FED90", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016319 token=0x6016319 RVA=0x15FED90");
    }

    [Token(Token = "0x601631A")]
    [Address(RVA = "0x15FEE70", Offset = "0x15FD870", VA = "0x1815FEE70")]
    public PrestigeConformationState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601631A token=0x601631A RVA=0x15FEE70");
    }

    [Token(Token = "0x601631B")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601631B token=0x601631B RVA=0x14BC6B0");
    }
}
