// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000905")]
public class SmokeGrenade : Grenade, MovingPlatform.IPlatformTransportee
{
    [Token(Token = "0x2000906")]
    [CompilerGenerated]
    private sealed class _003CDelayForEmitEvent_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40034B1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40034B2")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40034B3")]
        [FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x40034B4")]
        [FieldOffset(Offset = "0x28")]
        public SmokeGrenade _003C_003E4__this;

        [Token(Token = "0x17000A2B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60040EB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040EB token=0x60040EB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000A2C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60040ED")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040ED token=0x60040ED RVA=0x765DD0"); }
        }

        [Token(Token = "0x60040E8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDelayForEmitEvent_003Ed__34(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E8 token=0x60040E8 RVA=0x6C2010");
        }

        [Token(Token = "0x60040E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E9 token=0x60040E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60040EA")]
        [Address(RVA = "0x1D442F0", Offset = "0x1D42CF0", VA = "0x181D442F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040EA token=0x60040EA RVA=0x1D442F0");
        }

        [Token(Token = "0x60040EC")]
        [Address(RVA = "0x1D445A0", Offset = "0x1D42FA0", VA = "0x181D445A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040EC token=0x60040EC RVA=0x1D445A0");
        }
    }

    [Token(Token = "0x2000907")]
    [CompilerGenerated]
    private sealed class _003CEmissionAreaHandler_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40034B5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40034B6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40034B7")]
        [FieldOffset(Offset = "0x20")]
        public SmokeGrenade _003C_003E4__this;

        [Token(Token = "0x40034B8")]
        [FieldOffset(Offset = "0x28")]
        public float rate;

        [Token(Token = "0x40034B9")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CnormalTime_003E5__2;

        [Token(Token = "0x17000A2D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60040F1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F1 token=0x60040F1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000A2E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60040F3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F3 token=0x60040F3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60040EE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CEmissionAreaHandler_003Ed__35(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040EE token=0x60040EE RVA=0x6C2010");
        }

        [Token(Token = "0x60040EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040EF token=0x60040EF RVA=0x6C2000");
        }

        [Token(Token = "0x60040F0")]
        [Address(RVA = "0x1D445E0", Offset = "0x1D42FE0", VA = "0x181D445E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F0 token=0x60040F0 RVA=0x1D445E0");
        }

        [Token(Token = "0x60040F2")]
        [Address(RVA = "0x1D448A0", Offset = "0x1D432A0", VA = "0x181D448A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F2 token=0x60040F2 RVA=0x1D448A0");
        }
    }

    [Token(Token = "0x40034AA")]
    [FieldOffset(Offset = "0xF0")]
    private float _emissionStart;

    [Token(Token = "0x40034AB")]
    [FieldOffset(Offset = "0xF4")]
    private float _radius;

    [Token(Token = "0x40034AC")]
    [FieldOffset(Offset = "0xF8")]
    private float _emitTime;

    [Token(Token = "0x40034AD")]
    [FieldOffset(Offset = "0xFC")]
    private Vector3 _startScaleVector;

    [Token(Token = "0x40034AE")]
    [FieldOffset(Offset = "0x108")]
    public Action<Grenade> EmissionEnd;

    [Token(Token = "0x40034AF")]
    private const float _maxRigidbodyLifeTime = 60f;

    [Token(Token = "0x40034B0")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private MovingPlatform Platform__BackingField;

    [Token(Token = "0x17000A23")]
    public float EmitTime
    {
        [Token(Token = "0x60040D0")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260")]
        get
        {
            // Reimplemented token=0x060040D0 nativeRVA=0xE20260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._emitTime;
        }
    }

    [Token(Token = "0x17000A24")]
    private SmokeGrenadeSettings _smokeGrenadeSettings
    {
        [Token(Token = "0x60040D1")]
        [Address(RVA = "0x1D421D0", Offset = "0x1D40BD0", VA = "0x181D421D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D1 token=0x60040D1 RVA=0x1D421D0"); }
    }

    [Token(Token = "0x17000A25")]
    public SphereCollider Area
    {
        [Token(Token = "0x60040D2")]
        [Address(RVA = "0x1D42250", Offset = "0x1D40C50", VA = "0x181D42250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D2 token=0x60040D2 RVA=0x1D42250"); }
    }

    [Token(Token = "0x17000A26")]
    public float Radius
    {
        [Token(Token = "0x60040D3")]
        [Address(RVA = "0x1D42270", Offset = "0x1D40C70", VA = "0x181D42270")]
        get
        {
            // Reimplemented token=0x060040D3 nativeRVA=0x1D42270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x17000A27")]
    public MovingPlatform Platform
    {
        [Token(Token = "0x60040D4")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060040D4 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Platform__BackingField;
        }
        [Token(Token = "0x60040D5")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D5 token=0x60040D5 RVA=0x7230F0"); }
    }

    [Token(Token = "0x17000A28")]
    public SmokeGrenadeNetworkData NetworkData
    {
        [Token(Token = "0x60040D6")]
        [Address(RVA = "0x1D42280", Offset = "0x1D40C80", VA = "0x181D42280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D6 token=0x60040D6 RVA=0x1D42280"); }
    }

    [Token(Token = "0x17000A29")]
    private Vector3 Position
    {
        [Token(Token = "0x60040D7")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D7 token=0x60040D7 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000A2A")]
    public float LifeTime
    {
        [Token(Token = "0x60040D8")]
        [Address(RVA = "0x1D42A10", Offset = "0x1D41410", VA = "0x181D42A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D8 token=0x60040D8 RVA=0x1D42A10"); }
    }

    [Token(Token = "0x60040D9")]
    [Address(RVA = "0x1D42B60", Offset = "0x1D41560", VA = "0x181D42B60", Slot = "17")]
    public override void Init(
        GrenadeSettings settings,
        int playerRaidId,
        ThrowWeap throwWeap,
        float timeSpent,
        IBallisticsCalculator calculator,
        bool isBeingPlanted
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040D9 token=0x60040D9 RVA=0x1D42B60");
    }

    [Token(Token = "0x60040DA")]
    [Address(RVA = "0x1D42E80", Offset = "0x1D41880", VA = "0x181D42E80")]
    private void GetMaxSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DA token=0x60040DA RVA=0x1D42E80");
    }

    [Token(Token = "0x60040DB")]
    [Address(RVA = "0x1D43080", Offset = "0x1D41A80", VA = "0x181D43080")]
    public void SetEmission(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DB token=0x60040DB RVA=0x1D43080");
    }

    [Token(Token = "0x60040DC")]
    [Address(RVA = "0x1D430B0", Offset = "0x1D41AB0", VA = "0x181D430B0")]
    [ContextMenu("Update Emission Area")]
    public void UpdateEmissionArea(float normalTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DC token=0x60040DC RVA=0x1D430B0");
    }

    [Token(Token = "0x60040DD")]
    [Address(RVA = "0x1D43730", Offset = "0x1D42130", VA = "0x181D43730", Slot = "19")]
    public override void OnExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DD token=0x60040DD RVA=0x1D43730");
    }

    [Token(Token = "0x60040DE")]
    [Address(RVA = "0x1D43900", Offset = "0x1D42300", VA = "0x181D43900", Slot = "16")]
    public override void SetThrowForce(Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DE token=0x60040DE RVA=0x1D43900");
    }

    [Token(Token = "0x60040DF")]
    [Address(RVA = "0x1D43AB0", Offset = "0x1D424B0", VA = "0x181D43AB0")]
    public void StartEmissionBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040DF token=0x60040DF RVA=0x1D43AB0");
    }

    [Token(Token = "0x60040E0")]
    [Address(RVA = "0x1D43B40", Offset = "0x1D42540", VA = "0x181D43B40", Slot = "23")]
    protected virtual void RemoveRigidBodyOnVelocityDrop(Throwable grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E0 token=0x60040E0 RVA=0x1D43B40");
    }

    [Token(Token = "0x60040E1")]
    [Address(RVA = "0x1D43B50", Offset = "0x1D42550", VA = "0x181D43B50")]
    public void RemoveRigidbody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E1 token=0x60040E1 RVA=0x1D43B50");
    }

    [Token(Token = "0x60040E2")]
    [Address(RVA = "0x1D43E90", Offset = "0x1D42890", VA = "0x181D43E90")]
    [ContextMenu("EmissionEnd")]
    public void InvokeEmissionEndEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E2 token=0x60040E2 RVA=0x1D43E90");
    }

    [Token(Token = "0x60040E3")]
    [Address(RVA = "0x1D43EC0", Offset = "0x1D428C0", VA = "0x181D43EC0")]
    [IteratorStateMachine(typeof(_003CDelayForEmitEvent_003Ed__34))]
    public IEnumerator DelayForEmitEvent(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E3 token=0x60040E3 RVA=0x1D43EC0");
    }

    [Token(Token = "0x60040E4")]
    [Address(RVA = "0x1D43F80", Offset = "0x1D42980", VA = "0x181D43F80")]
    [IteratorStateMachine(typeof(_003CEmissionAreaHandler_003Ed__35))]
    public IEnumerator EmissionAreaHandler(float rate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E4 token=0x60040E4 RVA=0x1D43F80");
    }

    [Token(Token = "0x60040E5")]
    [Address(RVA = "0x1D44040", Offset = "0x1D42A40", VA = "0x181D44040", Slot = "21")]
    public void Board(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E5 token=0x60040E5 RVA=0x1D44040");
    }

    [Token(Token = "0x60040E6")]
    [Address(RVA = "0x1D440E0", Offset = "0x1D42AE0", VA = "0x181D440E0", Slot = "22")]
    public void GetOff(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E6 token=0x60040E6 RVA=0x1D440E0");
    }

    [Token(Token = "0x60040E7")]
    [Address(RVA = "0x1D44280", Offset = "0x1D42C80", VA = "0x181D44280")]
    public SmokeGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040E7 token=0x60040E7 RVA=0x1D44280");
    }
}
