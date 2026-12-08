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

namespace GPUInstancer;

[Token(Token = "0x200135D")]
public class GPUInstancerLODColorDebugger : MonoBehaviour
{
    [Token(Token = "0x200135E")]
    [CompilerGenerated]
    private sealed class _003CColorLODs_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400770E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400770F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4007710")]
        [FieldOffset(Offset = "0x20")]
        public GPUInstancerLODColorDebugger _003C_003E4__this;

        [Token(Token = "0x170012BA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007DB6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB6 token=0x6007DB6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012BB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007DB8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB8 token=0x6007DB8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007DB3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CColorLODs_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB3 token=0x6007DB3 RVA=0x6C2010");
        }

        [Token(Token = "0x6007DB4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB4 token=0x6007DB4 RVA=0x6C2000");
        }

        [Token(Token = "0x6007DB5")]
        [Address(RVA = "0x22F2F60", Offset = "0x22F1960", VA = "0x1822F2F60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB5 token=0x6007DB5 RVA=0x22F2F60");
        }

        [Token(Token = "0x6007DB7")]
        [Address(RVA = "0x22F3020", Offset = "0x22F1A20", VA = "0x1822F3020", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB7 token=0x6007DB7 RVA=0x22F3020");
        }
    }

    [Token(Token = "0x400770B")]
    [FieldOffset(Offset = "0x20")]
    public GPUInstancerManager gPUIManager;

    [Token(Token = "0x400770C")]
    [FieldOffset(Offset = "0x28")]
    public List<Color> lODColors;

    [Token(Token = "0x400770D")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<Material, Color> _previousColors;

    [Token(Token = "0x6007DAC")]
    [Address(RVA = "0x22F1C00", Offset = "0x22F0600", VA = "0x1822F1C00")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DAC token=0x6007DAC RVA=0x22F1C00");
    }

    [Token(Token = "0x6007DAD")]
    [Address(RVA = "0x22F1D70", Offset = "0x22F0770", VA = "0x1822F1D70")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DAD token=0x6007DAD RVA=0x22F1D70");
    }

    [Token(Token = "0x6007DAE")]
    [Address(RVA = "0x22F1E50", Offset = "0x22F0850", VA = "0x1822F1E50")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DAE token=0x6007DAE RVA=0x22F1E50");
    }

    [Token(Token = "0x6007DAF")]
    [Address(RVA = "0x22F1FA0", Offset = "0x22F09A0", VA = "0x1822F1FA0")]
    [IteratorStateMachine(typeof(_003CColorLODs_003Ed__6))]
    private IEnumerator ColorLODs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DAF token=0x6007DAF RVA=0x22F1FA0");
    }

    [Token(Token = "0x6007DB0")]
    [Address(RVA = "0x22F2040", Offset = "0x22F0A40", VA = "0x1822F2040")]
    public void ChangeLODColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB0 token=0x6007DB0 RVA=0x22F2040");
    }

    [Token(Token = "0x6007DB1")]
    [Address(RVA = "0x22F2730", Offset = "0x22F1130", VA = "0x1822F2730")]
    private void ResetColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB1 token=0x6007DB1 RVA=0x22F2730");
    }

    [Token(Token = "0x6007DB2")]
    [Address(RVA = "0x22F2D20", Offset = "0x22F1720", VA = "0x1822F2D20")]
    public GPUInstancerLODColorDebugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DB2 token=0x6007DB2 RVA=0x22F2D20");
    }
}
