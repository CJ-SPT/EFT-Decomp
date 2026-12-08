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

[Token(Token = "0x2000A71")]
public class CultistSignEffect : HalloweenEffect
{
    [Token(Token = "0x2000A72")]
    [CompilerGenerated]
    private sealed class _003CRunProcess_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4003D98")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003D99")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4003D9A")]
        [FieldOffset(Offset = "0x20")]
        public CultistSignEffect _003C_003E4__this;

        [Token(Token = "0x4003D9B")]
        [FieldOffset(Offset = "0x28")]
        private float _003Cfrom_003E5__2;

        [Token(Token = "0x4003D9C")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cto_003E5__3;

        [Token(Token = "0x4003D9D")]
        [FieldOffset(Offset = "0x30")]
        private float _003Ctime_003E5__4;

        [Token(Token = "0x17000BAB")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004A0C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A0C token=0x6004A0C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000BAC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004A0E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A0E token=0x6004A0E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004A09")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRunProcess_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A09 token=0x6004A09 RVA=0x6C2010");
        }

        [Token(Token = "0x6004A0A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A0A token=0x6004A0A RVA=0x6C2000");
        }

        [Token(Token = "0x6004A0B")]
        [Address(RVA = "0x1DDECF0", Offset = "0x1DDD6F0", VA = "0x181DDECF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A0B token=0x6004A0B RVA=0x1DDECF0");
        }

        [Token(Token = "0x6004A0D")]
        [Address(RVA = "0x1DDF000", Offset = "0x1DDDA00", VA = "0x181DDF000", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A0D token=0x6004A0D RVA=0x1DDF000");
        }
    }

    [Token(Token = "0x4003D92")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _dissolveId;

    [Token(Token = "0x4003D93")]
    [FieldOffset(Offset = "0x28")]
    private MaterialPropertyBlock _mpb;

    [Token(Token = "0x4003D94")]
    [FieldOffset(Offset = "0x30")]
    private MeshRenderer _renderer;

    [Token(Token = "0x4003D95")]
    [FieldOffset(Offset = "0x38")]
    private bool _value;

    [Token(Token = "0x4003D96")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _dissolvePower;

    [Token(Token = "0x4003D97")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 5f)]
    private float _interpolateTime;

    [Token(Token = "0x6004A02")]
    [Address(RVA = "0x1DDE830", Offset = "0x1DDD230", VA = "0x181DDE830")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A02 token=0x6004A02 RVA=0x1DDE830");
    }

    [Token(Token = "0x6004A03")]
    [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
    public void SetValue(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A03 token=0x6004A03 RVA=0x73CB80");
    }

    [Token(Token = "0x6004A04")]
    [Address(RVA = "0x1DDE9A0", Offset = "0x1DDD3A0", VA = "0x181DDE9A0", Slot = "4")]
    [IteratorStateMachine(typeof(_003CRunProcess_003Ed__8))]
    protected override IEnumerator RunProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A04 token=0x6004A04 RVA=0x1DDE9A0");
    }

    [Token(Token = "0x6004A05")]
    [Address(RVA = "0x1DDEA40", Offset = "0x1DDD440", VA = "0x181DDEA40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A05 token=0x6004A05 RVA=0x1DDEA40");
    }

    [Token(Token = "0x6004A06")]
    [Address(RVA = "0x1DDEA60", Offset = "0x1DDD460", VA = "0x181DDEA60")]
    private void ResetEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A06 token=0x6004A06 RVA=0x1DDEA60");
    }

    [Token(Token = "0x6004A07")]
    [Address(RVA = "0x711DD0", Offset = "0x7107D0", VA = "0x180711DD0")]
    public CultistSignEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A07 token=0x6004A07 RVA=0x711DD0");
    }

    [Token(Token = "0x6004A08")]
    [Address(RVA = "0x1DDEC90", Offset = "0x1DDD690", VA = "0x181DDEC90")]
    static CultistSignEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A08 token=0x6004A08 RVA=0x1DDEC90");
    }
}
