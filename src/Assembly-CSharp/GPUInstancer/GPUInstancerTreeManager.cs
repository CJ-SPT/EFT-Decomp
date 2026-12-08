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

[Token(Token = "0x2001373")]
[ExecuteInEditMode]
public class GPUInstancerTreeManager : GPUInstancerTerrainManager
{
    [Token(Token = "0x2001374")]
    [CompilerGenerated]
    private sealed class _003CReplaceUnityTrees_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4007753")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4007754")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4007755")]
        [FieldOffset(Offset = "0x20")]
        public GPUInstancerTreeManager _003C_003E4__this;

        [Token(Token = "0x4007756")]
        [FieldOffset(Offset = "0x28")]
        private int _003CinstanceTotal_003E5__2;

        [Token(Token = "0x4007757")]
        [FieldOffset(Offset = "0x30")]
        private Vector4[] _003CtreeScales_003E5__3;

        [Token(Token = "0x4007758")]
        [FieldOffset(Offset = "0x38")]
        private Vector4[] _003CtreeDataArray_003E5__4;

        [Token(Token = "0x4007759")]
        [FieldOffset(Offset = "0x40")]
        private int[] _003CinstanceCounts_003E5__5;

        [Token(Token = "0x400775A")]
        [FieldOffset(Offset = "0x48")]
        private ComputeBuffer _003CtreeDataBuffer_003E5__6;

        [Token(Token = "0x400775B")]
        [FieldOffset(Offset = "0x50")]
        private ComputeBuffer _003CtreeScalesBuffer_003E5__7;

        [Token(Token = "0x400775C")]
        [FieldOffset(Offset = "0x58")]
        private ComputeBuffer _003CcounterBuffer_003E5__8;

        [Token(Token = "0x400775D")]
        [FieldOffset(Offset = "0x60")]
        private uint[] _003CemptyCounterData_003E5__9;

        [Token(Token = "0x400775E")]
        [FieldOffset(Offset = "0x68")]
        private int _003Ci_003E5__10;

        [Token(Token = "0x170012BD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007E34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E34 token=0x6007E34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012BE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007E36")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E36 token=0x6007E36 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007E31")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReplaceUnityTrees_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E31 token=0x6007E31 RVA=0x6C2010");
        }

        [Token(Token = "0x6007E32")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E32 token=0x6007E32 RVA=0x6C2000");
        }

        [Token(Token = "0x6007E33")]
        [Address(RVA = "0x23020C0", Offset = "0x2300AC0", VA = "0x1823020C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E33 token=0x6007E33 RVA=0x23020C0");
        }

        [Token(Token = "0x6007E35")]
        [Address(RVA = "0x2303610", Offset = "0x2302010", VA = "0x182303610", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E35 token=0x6007E35 RVA=0x2303610");
        }
    }

    [Token(Token = "0x4007751")]
    [FieldOffset(Offset = "0x0")]
    private static ComputeShader _treeInstantiationComputeShader;

    [Token(Token = "0x4007752")]
    [FieldOffset(Offset = "0xE0")]
    public bool initializeWithCoroutine;

    [Token(Token = "0x6007E2A")]
    [Address(RVA = "0x2300C30", Offset = "0x22FF630", VA = "0x182300C30", Slot = "5")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2A token=0x6007E2A RVA=0x2300C30");
    }

    [Token(Token = "0x6007E2B")]
    [Address(RVA = "0x2300DE0", Offset = "0x22FF7E0", VA = "0x182300DE0", Slot = "11")]
    public override void ClearInstancingData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2B token=0x6007E2B RVA=0x2300DE0");
    }

    [Token(Token = "0x6007E2C")]
    [Address(RVA = "0x2300F90", Offset = "0x22FF990", VA = "0x182300F90", Slot = "12")]
    public override void GeneratePrototypes(bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2C token=0x6007E2C RVA=0x2300F90");
    }

    [Token(Token = "0x6007E2D")]
    [Address(RVA = "0x2301270", Offset = "0x22FFC70", VA = "0x182301270", Slot = "13")]
    public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2D token=0x6007E2D RVA=0x2301270");
    }

    [Token(Token = "0x6007E2E")]
    [Address(RVA = "0x2301480", Offset = "0x22FFE80", VA = "0x182301480", Slot = "16")]
    public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2E token=0x6007E2E RVA=0x2301480");
    }

    [Token(Token = "0x6007E2F")]
    [Address(RVA = "0x2301FC0", Offset = "0x23009C0", VA = "0x182301FC0")]
    [IteratorStateMachine(typeof(_003CReplaceUnityTrees_003Ed__7))]
    public IEnumerator ReplaceUnityTrees()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E2F token=0x6007E2F RVA=0x2301FC0");
    }

    [Token(Token = "0x6007E30")]
    [Address(RVA = "0x2302060", Offset = "0x2300A60", VA = "0x182302060")]
    public GPUInstancerTreeManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E30 token=0x6007E30 RVA=0x2302060");
    }
}
