// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015CD")]
public class CutscenePlayableDirector : MonoBehaviour
{
    [Token(Token = "0x20015CE")]
    [CompilerGenerated]
    private sealed class _003CRegisterCoroutine_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008330")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008331")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008332")]
        [FieldOffset(Offset = "0x20")]
        public CutscenePlayableDirector _003C_003E4__this;

        [Token(Token = "0x4008333")]
        [FieldOffset(Offset = "0x28")]
        private GameWorld _003CgameWorld_003E5__2;

        [Token(Token = "0x17001476")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008C86")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C86 token=0x6008C86 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001477")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008C88")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C88 token=0x6008C88 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008C83")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRegisterCoroutine_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C83 token=0x6008C83 RVA=0x6C2010");
        }

        [Token(Token = "0x6008C84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C84 token=0x6008C84 RVA=0x6C2000");
        }

        [Token(Token = "0x6008C85")]
        [Address(RVA = "0x2463590", Offset = "0x2461F90", VA = "0x182463590", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C85 token=0x6008C85 RVA=0x2463590");
        }

        [Token(Token = "0x6008C87")]
        [Address(RVA = "0x2463740", Offset = "0x2462140", VA = "0x182463740", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C87 token=0x6008C87 RVA=0x2463740");
        }
    }

    [Token(Token = "0x400832F")]
    [FieldOffset(Offset = "0x20")]
    public Action<string> SignalActionReceived;

    [Token(Token = "0x6008C7E")]
    [Address(RVA = "0x2463160", Offset = "0x2461B60", VA = "0x182463160")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7E token=0x6008C7E RVA=0x2463160");
    }

    [Token(Token = "0x6008C7F")]
    [Address(RVA = "0x2463210", Offset = "0x2461C10", VA = "0x182463210")]
    [IteratorStateMachine(typeof(_003CRegisterCoroutine_003Ed__2))]
    private IEnumerator RegisterCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7F token=0x6008C7F RVA=0x2463210");
    }

    [Token(Token = "0x6008C80")]
    [Address(RVA = "0x24632B0", Offset = "0x2461CB0", VA = "0x1824632B0")]
    public void RegisterInController(CutscenesClientController cutsceneController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C80 token=0x6008C80 RVA=0x24632B0");
    }

    [Token(Token = "0x6008C81")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0")]
    public void OnSignalEmit(string eventName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C81 token=0x6008C81 RVA=0x89ACC0");
    }

    [Token(Token = "0x6008C82")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CutscenePlayableDirector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C82 token=0x6008C82 RVA=0x6C3700");
    }
}
