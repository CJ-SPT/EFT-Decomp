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

[Token(Token = "0x20024B1")]
public sealed class ColorAmbiance : AmbianceObject<Color>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024B2")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ColorAmbiance _003C_003E4__this;

        [Token(Token = "0x400CF5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CF60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E714")]
        [Address(RVA = "0xCDE490", Offset = "0xCDCE90", VA = "0x180CDE490", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E714 token=0x600E714 RVA=0xCDE490");
        }

        [Token(Token = "0x600E715")]
        [Address(RVA = "0xCDEA30", Offset = "0xCDD430", VA = "0x180CDEA30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E715 token=0x600E715 RVA=0xCDEA30");
        }
    }

    [Token(Token = "0x400CF5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Light[] _lights;

    [Token(Token = "0x600E711")]
    [Address(RVA = "0xCDE020", Offset = "0xCDCA20", VA = "0x180CDE020", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__1))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E711 token=0x600E711 RVA=0xCDE020");
    }

    [Token(Token = "0x600E712")]
    [Address(RVA = "0xCDE1B0", Offset = "0xCDCBB0", VA = "0x180CDE1B0")]
    public ColorAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E712 token=0x600E712 RVA=0xCDE1B0");
    }

    [Token(Token = "0x600E713")]
    [Address(RVA = "0xCDE2D0", Offset = "0xCDCCD0", VA = "0x180CDE2D0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E713 token=0x600E713 RVA=0xCDE2D0");
    }
}
