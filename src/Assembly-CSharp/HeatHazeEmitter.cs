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

[Token(Token = "0x2000D8E")]
public class HeatHazeEmitter : MonoBehaviour
{
    [Token(Token = "0x2000D8F")]
    [CompilerGenerated]
    private sealed class _003CDelay_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400523A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400523B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400523C")]
        [FieldOffset(Offset = "0x20")]
        public HeatHazeEmitter _003C_003E4__this;

        [Token(Token = "0x400523D")]
        [FieldOffset(Offset = "0x28")]
        public IHeatHazeEmitter emitter;

        [Token(Token = "0x17000DFD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005D09")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D09 token=0x6005D09 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000DFE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005D0B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D0B token=0x6005D0B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005D06")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDelay_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D06 token=0x6005D06 RVA=0x6C2010");
        }

        [Token(Token = "0x6005D07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D07 token=0x6005D07 RVA=0x6C2000");
        }

        [Token(Token = "0x6005D08")]
        [Address(RVA = "0x1FA6DF0", Offset = "0x1FA57F0", VA = "0x181FA6DF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D08 token=0x6005D08 RVA=0x1FA6DF0");
        }

        [Token(Token = "0x6005D0A")]
        [Address(RVA = "0x1FA6EE0", Offset = "0x1FA58E0", VA = "0x181FA6EE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D0A token=0x6005D0A RVA=0x1FA6EE0");
        }
    }

    [Token(Token = "0x4005231")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Bounds;

    [Token(Token = "0x4005232")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Center;

    [Token(Token = "0x4005233")]
    [FieldOffset(Offset = "0x38")]
    [MinMaxVec2(0f, 2f, -1f)]
    public Vector2 LifetimeDelta;

    [Token(Token = "0x4005234")]
    [FieldOffset(Offset = "0x40")]
    [MinMaxVec2(0.01f, 1f, -1f)]
    public Vector2 Size;

    [Token(Token = "0x4005235")]
    [FieldOffset(Offset = "0x48")]
    public int Count;

    [Token(Token = "0x4005236")]
    [FieldOffset(Offset = "0x4C")]
    public float VelocityFactor;

    [Token(Token = "0x4005237")]
    [FieldOffset(Offset = "0x50")]
    public float Angle;

    [Token(Token = "0x4005238")]
    [FieldOffset(Offset = "0x54")]
    public float DelayInSec;

    [Token(Token = "0x4005239")]
    [FieldOffset(Offset = "0x58")]
    [HideInInspector]
    public float Chance;

    [Token(Token = "0x6005D01")]
    [Address(RVA = "0x1FA5DE0", Offset = "0x1FA47E0", VA = "0x181FA5DE0")]
    public void OnShot(IHeatHazeEmitter emitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D01 token=0x6005D01 RVA=0x1FA5DE0");
    }

    [Token(Token = "0x6005D02")]
    [Address(RVA = "0x1FA5F60", Offset = "0x1FA4960", VA = "0x181FA5F60")]
    [IteratorStateMachine(typeof(_003CDelay_003Ed__10))]
    private IEnumerator Delay(IHeatHazeEmitter emitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D02 token=0x6005D02 RVA=0x1FA5F60");
    }

    [Token(Token = "0x6005D03")]
    [Address(RVA = "0x1FA6060", Offset = "0x1FA4A60", VA = "0x181FA6060")]
    private void Emit(IHeatHazeEmitter emitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D03 token=0x6005D03 RVA=0x1FA6060");
    }

    [Token(Token = "0x6005D04")]
    [Address(RVA = "0x1FA6C20", Offset = "0x1FA5620", VA = "0x181FA6C20")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D04 token=0x6005D04 RVA=0x1FA6C20");
    }

    [Token(Token = "0x6005D05")]
    [Address(RVA = "0x1FA6D50", Offset = "0x1FA5750", VA = "0x181FA6D50")]
    public HeatHazeEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D05 token=0x6005D05 RVA=0x1FA6D50");
    }
}
