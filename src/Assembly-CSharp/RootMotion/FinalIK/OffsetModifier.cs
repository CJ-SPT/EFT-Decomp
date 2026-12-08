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

namespace RootMotion.FinalIK;

[Token(Token = "0x2001541")]
public abstract class OffsetModifier : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001542")]
    public class OffsetLimits
    {
        [Token(Token = "0x400817E")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The effector type (this is just an enum)")]
        public FullBodyBipedEffector effector;

        [Token(Token = "0x400817F")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("Spring force, if zero then this is a hard limit, if not, offset can exceed the limit.")]
        public float spring;

        [Token(Token = "0x4008180")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Which axes to limit the offset on?")]
        public bool x;

        [Token(Token = "0x4008181")]
        [FieldOffset(Offset = "0x19")]
        [Tooltip("Which axes to limit the offset on?")]
        public bool y;

        [Token(Token = "0x4008182")]
        [FieldOffset(Offset = "0x1A")]
        [Tooltip("Which axes to limit the offset on?")]
        public bool z;

        [Token(Token = "0x4008183")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("The limits")]
        public float minX;

        [Token(Token = "0x4008184")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The limits")]
        public float maxX;

        [Token(Token = "0x4008185")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("The limits")]
        public float minY;

        [Token(Token = "0x4008186")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("The limits")]
        public float maxY;

        [Token(Token = "0x4008187")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("The limits")]
        public float minZ;

        [Token(Token = "0x4008188")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("The limits")]
        public float maxZ;

        [Token(Token = "0x60089DD")]
        [Address(RVA = "0x240DD70", Offset = "0x240C770", VA = "0x18240DD70")]
        public void Apply(IKEffector e, Quaternion rootRotation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DD token=0x60089DD RVA=0x240DD70");
        }

        [Token(Token = "0x60089DE")]
        [Address(RVA = "0x240E1D0", Offset = "0x240CBD0", VA = "0x18240E1D0")]
        private float SpringAxis(float value, float min, float max)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DE token=0x60089DE RVA=0x240E1D0");
        }

        [Token(Token = "0x60089DF")]
        [Address(RVA = "0x240E240", Offset = "0x240CC40", VA = "0x18240E240")]
        private float Spring(float value, float limit, bool negative)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DF token=0x60089DF RVA=0x240E240");
        }

        [Token(Token = "0x60089E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public OffsetLimits()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E0 token=0x60089E0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001543")]
    [CompilerGenerated]
    private sealed class _003CInitiate_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008189")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400818A")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400818B")]
        [FieldOffset(Offset = "0x20")]
        public OffsetModifier _003C_003E4__this;

        [Token(Token = "0x17001420")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60089E4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E4 token=0x60089E4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001421")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60089E6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E6 token=0x60089E6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60089E1")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitiate_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E1 token=0x60089E1 RVA=0x6C2010");
        }

        [Token(Token = "0x60089E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E2 token=0x60089E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60089E3")]
        [Address(RVA = "0x240E290", Offset = "0x240CC90", VA = "0x18240E290", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E3 token=0x60089E3 RVA=0x240E290");
        }

        [Token(Token = "0x60089E5")]
        [Address(RVA = "0x240E580", Offset = "0x240CF80", VA = "0x18240E580", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E5 token=0x60089E5 RVA=0x240E580");
        }
    }

    [Token(Token = "0x400817B")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The master weight")]
    public float weight;

    [Token(Token = "0x400817C")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Reference to the FBBIK component")]
    [SerializeField]
    protected FullBodyBipedIK ik;

    [Token(Token = "0x400817D")]
    [FieldOffset(Offset = "0x30")]
    private float lastTime;

    [Token(Token = "0x1700141F")]
    protected float deltaTime
    {
        [Token(Token = "0x60089D5")]
        [Address(RVA = "0x1B20DC0", Offset = "0x1B1F7C0", VA = "0x181B20DC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D5 token=0x60089D5 RVA=0x1B20DC0"); }
    }

    [Token(Token = "0x60089D6")]
    protected abstract void OnModifyOffset();

    [Token(Token = "0x60089D7")]
    [Address(RVA = "0x240D600", Offset = "0x240C000", VA = "0x18240D600", Slot = "5")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D7 token=0x60089D7 RVA=0x240D600");
    }

    [Token(Token = "0x60089D8")]
    [Address(RVA = "0x240D6B0", Offset = "0x240C0B0", VA = "0x18240D6B0")]
    [IteratorStateMachine(typeof(_003CInitiate_003Ed__8))]
    private IEnumerator Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D8 token=0x60089D8 RVA=0x240D6B0");
    }

    [Token(Token = "0x60089D9")]
    [Address(RVA = "0x240D750", Offset = "0x240C150", VA = "0x18240D750")]
    private void ModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D9 token=0x60089D9 RVA=0x240D750");
    }

    [Token(Token = "0x60089DA")]
    [Address(RVA = "0x240D960", Offset = "0x240C360", VA = "0x18240D960")]
    protected void ApplyLimits(OffsetLimits[] limits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DA token=0x60089DA RVA=0x240D960");
    }

    [Token(Token = "0x60089DB")]
    [Address(RVA = "0x240DB70", Offset = "0x240C570", VA = "0x18240DB70", Slot = "6")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DB token=0x60089DB RVA=0x240DB70");
    }

    [Token(Token = "0x60089DC")]
    [Address(RVA = "0xDFFFB0", Offset = "0xDFE9B0", VA = "0x180DFFFB0")]
    protected OffsetModifier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089DC token=0x60089DC RVA=0xDFFFB0");
    }
}
