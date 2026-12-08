// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Visual;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024B3")]
public sealed class FlickerAmbiance : AmbianceObject<AnimationCurve>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024B4")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FlickerAmbiance _003C_003E4__this;

        [Token(Token = "0x400CF65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CF66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E719")]
        [Address(RVA = "0xCDECC0", Offset = "0xCDD6C0", VA = "0x180CDECC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E719 token=0x600E719 RVA=0xCDECC0");
        }

        [Token(Token = "0x600E71A")]
        [Address(RVA = "0xCDF210", Offset = "0xCDDC10", VA = "0x180CDF210", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E71A token=0x600E71A RVA=0xCDF210");
        }
    }

    [Token(Token = "0x400CF61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private List<Flicker> _flickers;

    [Token(Token = "0x600E716")]
    [Address(RVA = "0xCDEAA0", Offset = "0xCDD4A0", VA = "0x180CDEAA0", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__1))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E716 token=0x600E716 RVA=0xCDEAA0");
    }

    [Token(Token = "0x600E717")]
    [Address(RVA = "0xCDEC30", Offset = "0xCDD630", VA = "0x180CDEC30")]
    public FlickerAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E717 token=0x600E717 RVA=0xCDEC30");
    }

    [Token(Token = "0x600E718")]
    [Address(RVA = "0xCDEC70", Offset = "0xCDD670", VA = "0x180CDEC70")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E718 token=0x600E718 RVA=0xCDEC70");
    }
}
