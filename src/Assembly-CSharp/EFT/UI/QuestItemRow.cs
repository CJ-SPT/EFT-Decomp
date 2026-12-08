// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C2D")]
public class QuestItemRow : MonoBehaviour
{
    [Token(Token = "0x2003C2E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4013767")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action onClick;

        [Token(Token = "0x6016E40")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E40 token=0x6016E40 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E41")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E41 token=0x6016E41 RVA=0x8F63A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C2F")]
    [CompilerGenerated]
    private struct _003CFadeOut_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4013768")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013769")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401376A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestItemRow _003C_003E4__this;

        [Token(Token = "0x401376B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016E42")]
        [Address(RVA = "0x173A7C0", Offset = "0x17391C0", VA = "0x18173A7C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E42 token=0x6016E42 RVA=0x173A7C0");
        }

        [Token(Token = "0x6016E43")]
        [Address(RVA = "0x173AC10", Offset = "0x1739610", VA = "0x18173AC10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E43 token=0x6016E43 RVA=0x173AC10");
        }
    }

    [Token(Token = "0x4013761")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _label;

    [Token(Token = "0x4013762")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private DefaultUIButton _button;

    [Token(Token = "0x4013763")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Graphic _background;

    [Token(Token = "0x4013764")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _defaultBackground;

    [Token(Token = "0x4013765")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _actualBackground;

    [Token(Token = "0x4013766")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x6016E3D")]
    [Address(RVA = "0x173A3A0", Offset = "0x1738DA0", VA = "0x18173A3A0")]
    public void Show(Quest quest, Item item, bool isTargetLocation, Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3D token=0x6016E3D RVA=0x173A3A0");
    }

    [Token(Token = "0x6016E3E")]
    [Address(RVA = "0x173A610", Offset = "0x1739010", VA = "0x18173A610")]
    [AsyncStateMachine(typeof(_003CFadeOut_003Ed__7))]
    public Task FadeOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3E token=0x6016E3E RVA=0x173A610");
    }

    [Token(Token = "0x6016E3F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public QuestItemRow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3F token=0x6016E3F RVA=0x6C3700");
    }
}
