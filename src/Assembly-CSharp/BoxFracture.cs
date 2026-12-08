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

[Token(Token = "0x2000E6A")]
[RequireComponent(typeof(Trigger))]
[RequireComponent(typeof(Rigidbody))]
[AddComponentMenu("Destruction/Box Fracture")]
[RequireComponent(typeof(BoxCollider))]
public class BoxFracture : BaseFracture
{
    [Token(Token = "0x2000E6B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x4005922")]
        [FieldOffset(Offset = "0x10")]
        public Vector3[] points;

        [Token(Token = "0x4005923")]
        [FieldOffset(Offset = "0x18")]
        public int i;

        [Token(Token = "0x4005924")]
        [FieldOffset(Offset = "0x20")]
        public Comparison<Vector3> _003C_003E9__0;

        [Token(Token = "0x600621E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621E token=0x600621E RVA=0x6C2000");
        }

        [Token(Token = "0x600621F")]
        [Address(RVA = "0x204F4A0", Offset = "0x204DEA0", VA = "0x18204F4A0")]
        internal int _003CImmediateFracture_003Eb__0(Vector3 p1, Vector3 p2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621F token=0x600621F RVA=0x204F4A0");
        }
    }

    [Token(Token = "0x2000E6C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x4005925")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 point;

        [Token(Token = "0x6006220")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006220 token=0x6006220 RVA=0x6C2000");
        }

        [Token(Token = "0x6006221")]
        [Address(RVA = "0x204F5D0", Offset = "0x204DFD0", VA = "0x18204F5D0")]
        internal int _003CSpreadFracture_003Eb__0(Vector3 p1, Vector3 p2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006221 token=0x6006221 RVA=0x204F5D0");
        }
    }

    [Token(Token = "0x2000E6D")]
    [CompilerGenerated]
    private sealed class _003CSpreadFracture_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005926")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005927")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005928")]
        [FieldOffset(Offset = "0x20")]
        public BoxFracture _003C_003E4__this;

        [Token(Token = "0x4005929")]
        [FieldOffset(Offset = "0x28")]
        public Vector3[] points;

        [Token(Token = "0x400592A")]
        [FieldOffset(Offset = "0x30")]
        private int _003CcurrentShard_003E5__2;

        [Token(Token = "0x400592B")]
        [FieldOffset(Offset = "0x34")]
        private int _003CremainingShards_003E5__3;

        [Token(Token = "0x17000F13")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006225")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006225 token=0x6006225 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000F14")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006227")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006227 token=0x6006227 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006222")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpreadFracture_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006222 token=0x6006222 RVA=0x6C2010");
        }

        [Token(Token = "0x6006223")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006223 token=0x6006223 RVA=0x6C2000");
        }

        [Token(Token = "0x6006224")]
        [Address(RVA = "0x204F6B0", Offset = "0x204E0B0", VA = "0x18204F6B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006224 token=0x6006224 RVA=0x204F6B0");
        }

        [Token(Token = "0x6006226")]
        [Address(RVA = "0x204FA00", Offset = "0x204E400", VA = "0x18204FA00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006226 token=0x6006226 RVA=0x204FA00");
        }
    }

    [Token(Token = "0x4005921")]
    [FieldOffset(Offset = "0x90")]
    private List<Vector3> sortedVoronoiPoints;

    [Token(Token = "0x6006217")]
    [Address(RVA = "0x204E4B0", Offset = "0x204CEB0", VA = "0x18204E4B0", Slot = "5")]
    protected override void ImmediateFracture(Vector3[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006217 token=0x6006217 RVA=0x204E4B0");
    }

    [Token(Token = "0x6006218")]
    [Address(RVA = "0x204E810", Offset = "0x204D210", VA = "0x18204E810", Slot = "4")]
    [IteratorStateMachine(typeof(_003CSpreadFracture_003Ed__2))]
    protected override IEnumerator SpreadFracture(Vector3[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006218 token=0x6006218 RVA=0x204E810");
    }

    [Token(Token = "0x6006219")]
    [Address(RVA = "0x204E910", Offset = "0x204D310", VA = "0x18204E910")]
    private void CreateInitialPlanes(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006219 token=0x6006219 RVA=0x204E910");
    }

    [Token(Token = "0x600621A")]
    [Address(RVA = "0x204EB80", Offset = "0x204D580", VA = "0x18204EB80")]
    private void CalculateVerts(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621A token=0x600621A RVA=0x204EB80");
    }

    [Token(Token = "0x600621B")]
    [Address(RVA = "0x204EF40", Offset = "0x204D940", VA = "0x18204EF40")]
    private float GetMaxDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621B token=0x600621B RVA=0x204EF40");
    }

    [Token(Token = "0x600621C")]
    [Address(RVA = "0x204F0D0", Offset = "0x204DAD0", VA = "0x18204F0D0")]
    private void ReorderPlanes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621C token=0x600621C RVA=0x204F0D0");
    }

    [Token(Token = "0x600621D")]
    [Address(RVA = "0x204F450", Offset = "0x204DE50", VA = "0x18204F450")]
    public BoxFracture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600621D token=0x600621D RVA=0x204F450");
    }
}
