// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Hideout;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B3D")]
public sealed class TraderRequirementIcon : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B3E")]
    [CompilerGenerated]
    private struct _003CSetAvatar_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x40131CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40131CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40131CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GlobalConfiguration.TraderSettings traderSettings;

        [Token(Token = "0x40131CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TraderRequirementIcon _003C_003E4__this;

        [Token(Token = "0x40131D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60168A5")]
        [Address(RVA = "0x167F7E0", Offset = "0x167E1E0", VA = "0x18167F7E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168A5 token=0x60168A5 RVA=0x167F7E0");
        }

        [Token(Token = "0x60168A6")]
        [Address(RVA = "0x167FC80", Offset = "0x167E680", VA = "0x18167FC80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168A6 token=0x60168A6 RVA=0x167FC80");
        }
    }

    [Token(Token = "0x40131C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x40131CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40131CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x60168A2")]
    [Address(RVA = "0x167F450", Offset = "0x167DE50", VA = "0x18167F450")]
    public void Show(TraderRequirement requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168A2 token=0x60168A2 RVA=0x167F450");
    }

    [Token(Token = "0x60168A3")]
    [Address(RVA = "0x167F5E0", Offset = "0x167DFE0", VA = "0x18167F5E0")]
    [AsyncStateMachine(typeof(_003CSetAvatar_003Ed__4))]
    private Task SetAvatar(GlobalConfiguration.TraderSettings traderSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168A3 token=0x60168A3 RVA=0x167F5E0");
    }

    [Token(Token = "0x60168A4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TraderRequirementIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168A4 token=0x60168A4 RVA=0xBD6320");
    }
}
