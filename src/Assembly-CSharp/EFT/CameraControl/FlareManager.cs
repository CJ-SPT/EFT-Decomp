// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034AF")]
public class FlareManager
{
    [Token(Token = "0x20034B0")]
    [CompilerGenerated]
    private sealed class _003CExecute_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010D50")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010D51")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010D52")]
        [FieldOffset(Offset = "0x20")]
        public FlareManager _003C_003E4__this;

        [Token(Token = "0x17003475")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013FDB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FDB token=0x6013FDB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003476")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013FDD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FDD token=0x6013FDD RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013FD8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExecute_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD8 token=0x6013FD8 RVA=0x6C2010");
        }

        [Token(Token = "0x6013FD9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD9 token=0x6013FD9 RVA=0x6C2000");
        }

        [Token(Token = "0x6013FDA")]
        [Address(RVA = "0x12D4510", Offset = "0x12D2F10", VA = "0x1812D4510", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FDA token=0x6013FDA RVA=0x12D4510");
        }

        [Token(Token = "0x6013FDC")]
        [Address(RVA = "0x12D47C0", Offset = "0x12D31C0", VA = "0x1812D47C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FDC token=0x6013FDC RVA=0x12D47C0");
        }
    }

    [Token(Token = "0x4010D4A")]
    [FieldOffset(Offset = "0x10")]
    private readonly EmptyEffectController _effectsController;

    [Token(Token = "0x4010D4B")]
    [FieldOffset(Offset = "0x18")]
    private readonly IFlares _flares;

    [Token(Token = "0x4010D4C")]
    [FieldOffset(Offset = "0x20")]
    private readonly Player _player;

    [Token(Token = "0x4010D4D")]
    [FieldOffset(Offset = "0x28")]
    private float _currentBlindnessValue;

    [Token(Token = "0x4010D4E")]
    [FieldOffset(Offset = "0x2C")]
    private float _desiredBlindnessValue;

    [Token(Token = "0x4010D4F")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _routine;

    [Token(Token = "0x6013FD2")]
    [Address(RVA = "0x12D3DC0", Offset = "0x12D27C0", VA = "0x1812D3DC0")]
    public FlareManager(EmptyEffectController effectsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD2 token=0x6013FD2 RVA=0x12D3DC0");
    }

    [Token(Token = "0x6013FD3")]
    [Address(RVA = "0x12D4000", Offset = "0x12D2A00", VA = "0x1812D4000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD3 token=0x6013FD3 RVA=0x12D4000");
    }

    [Token(Token = "0x6013FD4")]
    [Address(RVA = "0x12D4160", Offset = "0x12D2B60", VA = "0x1812D4160")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD4 token=0x6013FD4 RVA=0x12D4160");
    }

    [Token(Token = "0x6013FD5")]
    [Address(RVA = "0x12D4200", Offset = "0x12D2C00", VA = "0x1812D4200")]
    private void OnBlindnessProtectionChanged(float blindnessProtection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD5 token=0x6013FD5 RVA=0x12D4200");
    }

    [Token(Token = "0x6013FD6")]
    [Address(RVA = "0x12D4430", Offset = "0x12D2E30", VA = "0x1812D4430")]
    private void TryStopRoutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD6 token=0x6013FD6 RVA=0x12D4430");
    }

    [Token(Token = "0x6013FD7")]
    [Address(RVA = "0x12D4470", Offset = "0x12D2E70", VA = "0x1812D4470")]
    [IteratorStateMachine(typeof(_003CExecute_003Ed__11))]
    private IEnumerator Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD7 token=0x6013FD7 RVA=0x12D4470");
    }
}
