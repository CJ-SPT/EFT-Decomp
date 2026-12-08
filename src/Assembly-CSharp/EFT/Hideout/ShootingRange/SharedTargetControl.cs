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

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002706")]
public class SharedTargetControl : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002707")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SharedTargetControl _003C_003E4__this;

        [Token(Token = "0x400DA65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3C6")]
        [Address(RVA = "0xDF9B10", Offset = "0xDF8510", VA = "0x180DF9B10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C6 token=0x600F3C6 RVA=0xDF9B10");
        }

        [Token(Token = "0x600F3C7")]
        [Address(RVA = "0xDF9F90", Offset = "0xDF8990", VA = "0x180DF9F90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C7 token=0x600F3C7 RVA=0xDF9F90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002708")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SharedTargetControl _003C_003E4__this;

        [Token(Token = "0x400DA69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TargetScenario targetScenario;

        [Token(Token = "0x400DA6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3C8")]
        [Address(RVA = "0xDF9FF0", Offset = "0xDF89F0", VA = "0x180DF9FF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C8 token=0x600F3C8 RVA=0xDF9FF0");
        }

        [Token(Token = "0x600F3C9")]
        [Address(RVA = "0xDFA2E0", Offset = "0xDF8CE0", VA = "0x180DFA2E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C9 token=0x600F3C9 RVA=0xDFA2E0");
        }
    }

    [Token(Token = "0x400DA61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private TargetControl _targetControl;

    [Token(Token = "0x600F3C2")]
    [Address(RVA = "0xDF9610", Offset = "0xDF8010", VA = "0x180DF9610")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__1))]
    public Task Run(TargetScenario targetScenario)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C2 token=0x600F3C2 RVA=0xDF9610");
    }

    [Token(Token = "0x600F3C3")]
    [Address(RVA = "0xDF9810", Offset = "0xDF8210", VA = "0x180DF9810")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__2))]
    public Task Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C3 token=0x600F3C3 RVA=0xDF9810");
    }

    [Token(Token = "0x600F3C4")]
    [Address(RVA = "0xDF99C0", Offset = "0xDF83C0", VA = "0x180DF99C0")]
    public void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C4 token=0x600F3C4 RVA=0xDF99C0");
    }

    [Token(Token = "0x600F3C5")]
    [Address(RVA = "0xDF9A40", Offset = "0xDF8440", VA = "0x180DF9A40")]
    public SharedTargetControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C5 token=0x600F3C5 RVA=0xDF9A40");
    }
}
