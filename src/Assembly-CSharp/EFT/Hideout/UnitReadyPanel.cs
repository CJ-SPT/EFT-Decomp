// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200267D")]
public sealed class UnitReadyPanel : AbstractPanel<EAreaStatus>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200267E")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400D78D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D78E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D78F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UnitReadyPanel _003C_003E4__this;

        [Token(Token = "0x400D790")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F142")]
        [Address(RVA = "0xDC4D10", Offset = "0xDC3710", VA = "0x180DC4D10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F142 token=0x600F142 RVA=0xDC4D10");
        }

        [Token(Token = "0x600F143")]
        [Address(RVA = "0xDC4EF0", Offset = "0xDC38F0", VA = "0x180DC4EF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F143 token=0x600F143 RVA=0xDC4EF0");
        }
    }

    [Token(Token = "0x400D78A")]
    private const string UNIT_READY_TEXT = "Unit is ready to be installed";

    [Token(Token = "0x400D78B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _statusLabel;

    [Token(Token = "0x400D78C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _descriptionLabel;

    [Token(Token = "0x600F13F")]
    [Address(RVA = "0xDC4990", Offset = "0xDC3390", VA = "0x180DC4990", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__3))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F13F token=0x600F13F RVA=0xDC4990");
    }

    [Token(Token = "0x600F140")]
    [Address(RVA = "0xDC4B40", Offset = "0xDC3540", VA = "0x180DC4B40", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F140 token=0x600F140 RVA=0xDC4B40");
    }

    [Token(Token = "0x600F141")]
    [Address(RVA = "0xDC4CD0", Offset = "0xDC36D0", VA = "0x180DC4CD0")]
    public UnitReadyPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F141 token=0x600F141 RVA=0xDC4CD0");
    }
}
