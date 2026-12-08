// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout;

[Token(Token = "0x20025FF")]
public sealed class BoostPanel : AbstractPanel<Requirement>
{
    [Serializable]
    [Token(Token = "0x2002600")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D58E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D58F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static UnityAction _003C_003E9__3_0;

        [Token(Token = "0x600EEE2")]
        [Address(RVA = "0xD75860", Offset = "0xD74260", VA = "0x180D75860")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE2 token=0x600EEE2 RVA=0xD75860");
        }

        [Token(Token = "0x600EEE3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE3 token=0x600EEE3 RVA=0x6C2000");
        }

        [Token(Token = "0x600EEE4")]
        [Address(RVA = "0xD75900", Offset = "0xD74300", VA = "0x180D75900")]
        internal void _003CAwake_003Eb__3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE4 token=0x600EEE4 RVA=0xD75900");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002601")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400D590")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D591")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D592")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BoostPanel _003C_003E4__this;

        [Token(Token = "0x400D593")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EEE5")]
        [Address(RVA = "0xD75960", Offset = "0xD74360", VA = "0x180D75960", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE5 token=0x600EEE5 RVA=0xD75960");
        }

        [Token(Token = "0x600EEE6")]
        [Address(RVA = "0xD75D10", Offset = "0xD74710", VA = "0x180D75D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE6 token=0x600EEE6 RVA=0xD75D10");
        }
    }

    [Token(Token = "0x400D58B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RequirementsPanel _boostRequirementsPanel;

    [Token(Token = "0x400D58C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _boostButton;

    [Token(Token = "0x400D58D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _boostInfo;

    [Token(Token = "0x600EEDD")]
    [Address(RVA = "0xD754A0", Offset = "0xD73EA0", VA = "0x180D754A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDD token=0x600EEDD RVA=0xD754A0");
    }

    [Token(Token = "0x600EEDE")]
    [Address(RVA = "0xD75610", Offset = "0xD74010", VA = "0x180D75610", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__4))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDE token=0x600EEDE RVA=0xD75610");
    }

    [Token(Token = "0x600EEDF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDF token=0x600EEDF RVA=0x6C2000");
    }

    [Token(Token = "0x600EEE0")]
    [Address(RVA = "0xD757C0", Offset = "0xD741C0", VA = "0x180D757C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE0 token=0x600EEE0 RVA=0xD757C0");
    }

    [Token(Token = "0x600EEE1")]
    [Address(RVA = "0xD75820", Offset = "0xD74220", VA = "0x180D75820")]
    public BoostPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE1 token=0x600EEE1 RVA=0xD75820");
    }
}
