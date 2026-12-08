// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AAD")]
public class ErrorHandler
{
    [Token(Token = "0x2000AAE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400405A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MonoBehaviour sender;

        [Token(Token = "0x400405B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IEnumerator enumerator;

        [Token(Token = "0x6004B3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3C token=0x6004B3C RVA=0x6C2000");
        }

        [Token(Token = "0x6004B3D")]
        [Address(RVA = "0x1E13510", Offset = "0x1E11F10", VA = "0x181E13510")]
        internal void _003CHandleError_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3D token=0x6004B3D RVA=0x1E13510");
        }
    }

    [Token(Token = "0x2000AAF")]
    [CompilerGenerated]
    private sealed class _003CPause_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400405C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400405D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400405E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x400405F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ErrorHandler _003C_003E4__this;

        [Token(Token = "0x4004060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action callback;

        [Token(Token = "0x17000BD2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004B41")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B41 token=0x6004B41 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000BD3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004B43")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B43 token=0x6004B43 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004B3E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPause_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3E token=0x6004B3E RVA=0x6C2010");
        }

        [Token(Token = "0x6004B3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3F token=0x6004B3F RVA=0x6C2000");
        }

        [Token(Token = "0x6004B40")]
        [Address(RVA = "0x1E13540", Offset = "0x1E11F40", VA = "0x181E13540", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B40 token=0x6004B40 RVA=0x1E13540");
        }

        [Token(Token = "0x6004B42")]
        [Address(RVA = "0x1E13790", Offset = "0x1E12190", VA = "0x181E13790", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B42 token=0x6004B42 RVA=0x1E13790");
        }
    }

    [Token(Token = "0x4004054")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static string DirectoryPath;

    [Token(Token = "0x4004055")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static string ErrorCodeMessage;

    [Token(Token = "0x4004056")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static string PauseWarning;

    [Token(Token = "0x4004057")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static string CloseApplicationError;

    [Token(Token = "0x4004058")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static ErrorHandler _instance;

    [Token(Token = "0x4004059")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private List<string> _errorLogs;

    [Token(Token = "0x17000BD1")]
    internal static ErrorHandler Instance
    {
        [Token(Token = "0x6004B35")]
        [Address(RVA = "0x1E12340", Offset = "0x1E10D40", VA = "0x181E12340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B35 token=0x6004B35 RVA=0x1E12340"); }
    }

    [Token(Token = "0x6004B36")]
    [Address(RVA = "0x1E124E0", Offset = "0x1E10EE0", VA = "0x181E124E0")]
    internal void HandleError(
        MonoBehaviour sender,
        [Optional] [DefaultParameterValue(0)] ErrorCode code,
        [Optional] string message,
        [Optional] IEnumerator enumerator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B36 token=0x6004B36 RVA=0x1E124E0");
    }

    [Token(Token = "0x6004B37")]
    [Address(RVA = "0x1E12AA0", Offset = "0x1E114A0", VA = "0x181E12AA0")]
    private void WriteToFile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B37 token=0x6004B37 RVA=0x1E12AA0");
    }

    [Token(Token = "0x6004B38")]
    [Address(RVA = "0x1E12F80", Offset = "0x1E11980", VA = "0x181E12F80")]
    [IteratorStateMachine(typeof(_003CPause_003Ed__10))]
    private IEnumerator Pause(float time, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B38 token=0x6004B38 RVA=0x1E12F80");
    }

    [Token(Token = "0x6004B39")]
    [Address(RVA = "0x1E130A0", Offset = "0x1E11AA0", VA = "0x181E130A0")]
    private void CloseApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B39 token=0x6004B39 RVA=0x1E130A0");
    }

    [Token(Token = "0x6004B3A")]
    [Address(RVA = "0x1E131E0", Offset = "0x1E11BE0", VA = "0x181E131E0")]
    public ErrorHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3A token=0x6004B3A RVA=0x1E131E0");
    }

    [Token(Token = "0x6004B3B")]
    [Address(RVA = "0x1E132A0", Offset = "0x1E11CA0", VA = "0x181E132A0")]
    static ErrorHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B3B token=0x6004B3B RVA=0x1E132A0");
    }
}
