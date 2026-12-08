// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Token(Token = "0x2000F58")]
public class FlareBlindnessController
{
    [Token(Token = "0x2000F59")]
    [CompilerGenerated]
    private sealed class _003CExecute_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005F7B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005F7C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005F7D")]
        [FieldOffset(Offset = "0x20")]
        public FlareBlindnessController _003C_003E4__this;

        [Token(Token = "0x1700100E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60067BC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BC token=0x60067BC RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700100F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60067BE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BE token=0x60067BE RVA=0x765DD0"); }
        }

        [Token(Token = "0x60067B9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExecute_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B9 token=0x60067B9 RVA=0x6C2010");
        }

        [Token(Token = "0x60067BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BA token=0x60067BA RVA=0x6C2000");
        }

        [Token(Token = "0x60067BB")]
        [Address(RVA = "0x20DD130", Offset = "0x20DBB30", VA = "0x1820DD130", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BB token=0x60067BB RVA=0x20DD130");
        }

        [Token(Token = "0x60067BD")]
        [Address(RVA = "0x20DD3D0", Offset = "0x20DBDD0", VA = "0x1820DD3D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BD token=0x60067BD RVA=0x20DD3D0");
        }
    }

    [Token(Token = "0x4005F76")]
    [FieldOffset(Offset = "0x10")]
    private readonly MonoBehaviour _owner;

    [Token(Token = "0x4005F77")]
    [FieldOffset(Offset = "0x18")]
    private readonly FlareSettings _settings;

    [Token(Token = "0x4005F78")]
    [FieldOffset(Offset = "0x20")]
    private float _currentValue;

    [Token(Token = "0x4005F79")]
    [FieldOffset(Offset = "0x24")]
    private float _desiredValue;

    [Token(Token = "0x4005F7A")]
    [FieldOffset(Offset = "0x28")]
    private Coroutine _routine;

    [Token(Token = "0x60067B4")]
    [Address(RVA = "0x20DCD50", Offset = "0x20DB750", VA = "0x1820DCD50")]
    public FlareBlindnessController(MonoBehaviour owner, FlareSettings settings, float initValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B4 token=0x60067B4 RVA=0x20DCD50");
    }

    [Token(Token = "0x60067B5")]
    [Address(RVA = "0x20DCEE0", Offset = "0x20DB8E0", VA = "0x1820DCEE0")]
    public void Enable(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B5 token=0x60067B5 RVA=0x20DCEE0");
    }

    [Token(Token = "0x60067B6")]
    [Address(RVA = "0x20DCFA0", Offset = "0x20DB9A0", VA = "0x1820DCFA0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B6 token=0x60067B6 RVA=0x20DCFA0");
    }

    [Token(Token = "0x60067B7")]
    [Address(RVA = "0x20DD050", Offset = "0x20DBA50", VA = "0x1820DD050")]
    [IteratorStateMachine(typeof(_003CExecute_003Ed__8))]
    private IEnumerator Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B7 token=0x60067B7 RVA=0x20DD050");
    }

    [Token(Token = "0x60067B8")]
    [Address(RVA = "0x20DD0F0", Offset = "0x20DBAF0", VA = "0x1820DD0F0")]
    private void TryStopRoutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B8 token=0x60067B8 RVA=0x20DD0F0");
    }
}
