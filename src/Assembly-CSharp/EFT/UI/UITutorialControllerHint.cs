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

namespace EFT.UI;

[Token(Token = "0x2003C3F")]
public class UITutorialControllerHint : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C40")]
    [CompilerGenerated]
    private struct _003CDelayedRebuild_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x40137B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40137B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40137B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UITutorialControllerHint _003C_003E4__this;

        [Token(Token = "0x40137B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016E8C")]
        [Address(RVA = "0x1741390", Offset = "0x173FD90", VA = "0x181741390", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E8C token=0x6016E8C RVA=0x1741390");
        }

        [Token(Token = "0x6016E8D")]
        [Address(RVA = "0x17415A0", Offset = "0x173FFA0", VA = "0x1817415A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E8D token=0x6016E8D RVA=0x17415A0");
        }
    }

    [Token(Token = "0x40137B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _arrow;

    [Token(Token = "0x40137B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _hintBlock;

    [Token(Token = "0x40137B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _indexLabel;

    [Token(Token = "0x40137B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _textLabel;

    [Token(Token = "0x40137B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _finisherLabel;

    [Token(Token = "0x6016E88")]
    [Address(RVA = "0x1740B50", Offset = "0x173F550", VA = "0x181740B50")]
    public void Show(
        RectTransform target,
        Vector2Int anchor,
        bool isHorizontal,
        float textBlockOffset,
        string indexText,
        string mainText,
        string finisherText
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E88 token=0x6016E88 RVA=0x1740B50");
    }

    [Token(Token = "0x6016E89")]
    [Address(RVA = "0x1740EC0", Offset = "0x173F8C0", VA = "0x181740EC0")]
    [AsyncStateMachine(typeof(_003CDelayedRebuild_003Ed__6))]
    private Task DelayedRebuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E89 token=0x6016E89 RVA=0x1740EC0");
    }

    [Token(Token = "0x6016E8A")]
    [Address(RVA = "0x1741070", Offset = "0x173FA70", VA = "0x181741070")]
    private void SetPosition(RectTransform target, Vector2Int anchor, bool isHorizontal, float textBlockOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E8A token=0x6016E8A RVA=0x1741070");
    }

    [Token(Token = "0x6016E8B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public UITutorialControllerHint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E8B token=0x6016E8B RVA=0xBD6320");
    }
}
