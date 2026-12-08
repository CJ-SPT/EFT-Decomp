// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x200414C")]
public class ExplosionTester : MonoBehaviour
{
    [Token(Token = "0x200414D")]
    private class VisualSettings : IVisualSettings
    {
        [Token(Token = "0x40153F0")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly float Duration__BackingField;

        [Token(Token = "0x40153F1")]
        [FieldOffset(Offset = "0x14")]
        [CompilerGenerated]
        private readonly float ParticleSize__BackingField;

        [Token(Token = "0x40153F2")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly int Capacity__BackingField;

        [Token(Token = "0x17003DF8")]
        public float Duration
        {
            [Token(Token = "0x6018E2B")]
            [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018E2B nativeRVA=0x7262B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Duration__BackingField;
            }
        }

        [Token(Token = "0x17003DF9")]
        public float ParticleSize
        {
            [Token(Token = "0x6018E2C")]
            [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018E2C nativeRVA=0xA52A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ParticleSize__BackingField;
            }
        }

        [Token(Token = "0x17003DFA")]
        public int Capacity
        {
            [Token(Token = "0x6018E2D")]
            [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018E2D nativeRVA=0x78F5F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Capacity__BackingField;
            }
        }

        [Token(Token = "0x6018E2E")]
        [Address(RVA = "0x19C8650", Offset = "0x19C7050", VA = "0x1819C8650")]
        public VisualSettings(float duration, float particleSize, int capacity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E2E token=0x6018E2E RVA=0x19C8650");
        }
    }

    [Token(Token = "0x200414E")]
    [CompilerGenerated]
    private sealed class _003CExplode_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40153F3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40153F4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40153F5")]
        [FieldOffset(Offset = "0x20")]
        public ExplosionTester _003C_003E4__this;

        [Token(Token = "0x17003DFB")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018E32")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E32 token=0x6018E32 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DFC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018E34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E34 token=0x6018E34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018E2F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExplode_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E2F token=0x6018E2F RVA=0x6C2010");
        }

        [Token(Token = "0x6018E30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E30 token=0x6018E30 RVA=0x6C2000");
        }

        [Token(Token = "0x6018E31")]
        [Address(RVA = "0x19C8660", Offset = "0x19C7060", VA = "0x1819C8660", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E31 token=0x6018E31 RVA=0x19C8660");
        }

        [Token(Token = "0x6018E33")]
        [Address(RVA = "0x19C8830", Offset = "0x19C7230", VA = "0x1819C8830", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E33 token=0x6018E33 RVA=0x19C8830");
        }
    }

    [Token(Token = "0x40153E7")]
    [FieldOffset(Offset = "0x20")]
    private ParticleRenderer _renderer;

    [Token(Token = "0x40153E8")]
    [FieldOffset(Offset = "0x28")]
    private bool _isInProgress;

    [Token(Token = "0x40153E9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x40153EA")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _radius;

    [Token(Token = "0x40153EB")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _particleSize;

    [Token(Token = "0x40153EC")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _duration;

    [Token(Token = "0x40153ED")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private int _capacity;

    [Token(Token = "0x40153EE")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private KeyCode _explodeKey;

    [Token(Token = "0x40153EF")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Gradient _thermalVision;

    [Token(Token = "0x6018E25")]
    [Address(RVA = "0x19C7B50", Offset = "0x19C6550", VA = "0x1819C7B50")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E25 token=0x6018E25 RVA=0x19C7B50");
    }

    [Token(Token = "0x6018E26")]
    [Address(RVA = "0x19C7D70", Offset = "0x19C6770", VA = "0x1819C7D70")]
    private void TryInitialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E26 token=0x6018E26 RVA=0x19C7D70");
    }

    [Token(Token = "0x6018E27")]
    [Address(RVA = "0x19C7E90", Offset = "0x19C6890", VA = "0x1819C7E90")]
    [IteratorStateMachine(typeof(_003CExplode_003Ed__11))]
    private IEnumerator Explode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E27 token=0x6018E27 RVA=0x19C7E90");
    }

    [Token(Token = "0x6018E28")]
    [Address(RVA = "0x19C7F30", Offset = "0x19C6930", VA = "0x1819C7F30")]
    private IEnumerable<ComputableUnit> GetEdge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E28 token=0x6018E28 RVA=0x19C7F30");
    }

    [Token(Token = "0x6018E29")]
    [Address(RVA = "0x19C8280", Offset = "0x19C6C80", VA = "0x1819C8280")]
    private IEnumerable<ComputableUnit> GetGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E29 token=0x6018E29 RVA=0x19C8280");
    }

    [Token(Token = "0x6018E2A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ExplosionTester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E2A token=0x6018E2A RVA=0x6C3700");
    }
}
