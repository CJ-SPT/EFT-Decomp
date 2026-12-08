// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Cutscenes;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007AB")]
public class FinalGateOpenHandler : MonoBehaviour
{
    [Token(Token = "0x20007AC")]
    [CompilerGenerated]
    private sealed class _003CInitCoroutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4002D19")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4002D1A")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4002D1B")]
        [FieldOffset(Offset = "0x20")]
        public FinalGateOpenHandler _003C_003E4__this;

        [Token(Token = "0x4002D1C")]
        [FieldOffset(Offset = "0x28")]
        private AbstractGame _003Cgame_003E5__2;

        [Token(Token = "0x1700090C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60036B1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036B1 token=0x60036B1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700090D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60036B3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036B3 token=0x60036B3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60036AE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitCoroutine_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AE token=0x60036AE RVA=0x6C2010");
        }

        [Token(Token = "0x60036AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AF token=0x60036AF RVA=0x6C2000");
        }

        [Token(Token = "0x60036B0")]
        [Address(RVA = "0x1C4FEC0", Offset = "0x1C4E8C0", VA = "0x181C4FEC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036B0 token=0x60036B0 RVA=0x1C4FEC0");
        }

        [Token(Token = "0x60036B2")]
        [Address(RVA = "0x1C50390", Offset = "0x1C4ED90", VA = "0x181C50390", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036B2 token=0x60036B2 RVA=0x1C50390");
        }
    }

    [Token(Token = "0x4002D16")]
    [FieldOffset(Offset = "0x20")]
    public string doorID;

    [Token(Token = "0x4002D17")]
    [FieldOffset(Offset = "0x28")]
    public FinallExitZone finalExitZone;

    [Token(Token = "0x4002D18")]
    [FieldOffset(Offset = "0x30")]
    private Door door;

    [Token(Token = "0x60036A9")]
    [Address(RVA = "0x1C4FB60", Offset = "0x1C4E560", VA = "0x181C4FB60")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036A9 token=0x60036A9 RVA=0x1C4FB60");
    }

    [Token(Token = "0x60036AA")]
    [Address(RVA = "0x1C4FC10", Offset = "0x1C4E610", VA = "0x181C4FC10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AA token=0x60036AA RVA=0x1C4FC10");
    }

    [Token(Token = "0x60036AB")]
    [Address(RVA = "0x1C4FD50", Offset = "0x1C4E750", VA = "0x181C4FD50")]
    [IteratorStateMachine(typeof(_003CInitCoroutine_003Ed__5))]
    private IEnumerator InitCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AB token=0x60036AB RVA=0x1C4FD50");
    }

    [Token(Token = "0x60036AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDoorStateChanged(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AC token=0x60036AC RVA=0x6C2000");
    }

    [Token(Token = "0x60036AD")]
    [Address(RVA = "0x1C4FDF0", Offset = "0x1C4E7F0", VA = "0x181C4FDF0")]
    public FinalGateOpenHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036AD token=0x60036AD RVA=0x1C4FDF0");
    }
}
