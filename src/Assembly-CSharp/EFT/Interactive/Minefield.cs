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

namespace EFT.Interactive;

[Token(Token = "0x2003582")]
public class Minefield : BorderZone
{
    [Serializable]
    [Token(Token = "0x2003583")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401120F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011210")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BodyPartCollider, EBodyPart> _003C_003E9__16_2;

        [Token(Token = "0x6014854")]
        [Address(RVA = "0x13982B0", Offset = "0x1396CB0", VA = "0x1813982B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014854 token=0x6014854 RVA=0x13982B0");
        }

        [Token(Token = "0x6014855")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014855 token=0x6014855 RVA=0x6C2000");
        }

        [Token(Token = "0x6014856")]
        [Address(RVA = "0x1398350", Offset = "0x1396D50", VA = "0x181398350")]
        internal EBodyPart _003CDealExplosionDamage_003Eb__16_2(BodyPartCollider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014856 token=0x6014856 RVA=0x1398350");
        }
    }

    [Token(Token = "0x2003584")]
    [CompilerGenerated]
    private sealed class _003CFireCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011211")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011212")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011213")]
        [FieldOffset(Offset = "0x20")]
        public IPlayer player;

        [Token(Token = "0x4011214")]
        [FieldOffset(Offset = "0x28")]
        public Minefield _003C_003E4__this;

        [Token(Token = "0x4011215")]
        [FieldOffset(Offset = "0x30")]
        private IObserverToPlayerBridge _003Cbridge_003E5__2;

        [Token(Token = "0x4011216")]
        [FieldOffset(Offset = "0x38")]
        private Vector3 _003CentrancePosition_003E5__3;

        [Token(Token = "0x4011217")]
        [FieldOffset(Offset = "0x44")]
        private float _003CnextExplosionDeepening_003E5__4;

        [Token(Token = "0x17003598")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601485A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601485A token=0x601485A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003599")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601485C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601485C token=0x601485C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014857")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFireCoroutine_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014857 token=0x6014857 RVA=0x6C2010");
        }

        [Token(Token = "0x6014858")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014858 token=0x6014858 RVA=0x6C2000");
        }

        [Token(Token = "0x6014859")]
        [Address(RVA = "0x1398370", Offset = "0x1396D70", VA = "0x181398370", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014859 token=0x6014859 RVA=0x1398370");
        }

        [Token(Token = "0x601485B")]
        [Address(RVA = "0x13987A0", Offset = "0x13971A0", VA = "0x1813987A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601485B token=0x601485B RVA=0x13987A0");
        }
    }

    [Token(Token = "0x4011202")]
    private const float DEEPENING_STEP = 1f;

    [Token(Token = "0x4011203")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _zoneDistortionPeriod;

    [Token(Token = "0x4011204")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _zoneDistortionPower;

    [Token(Token = "0x4011205")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _contusionStrength;

    [Token(Token = "0x4011206")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _contusionDuration;

    [Token(Token = "0x4011207")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _collateralContusionRange;

    [Token(Token = "0x4011208")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _collateralDamageRange;

    [Token(Token = "0x4011209")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private List<EBodyPart> _explosionTarget;

    [Token(Token = "0x401120A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private List<EBodyPart> _collateralDamageTarget;

    [Token(Token = "0x401120B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _firstExplosionDamage;

    [Token(Token = "0x401120C")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private float _minRangeToNextExplosion;

    [Token(Token = "0x401120D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private float _maxRangeToNextExplosion;

    [Token(Token = "0x401120E")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private float _secondExplosionDamage;

    [Token(Token = "0x601484D")]
    [Address(RVA = "0x1396D10", Offset = "0x1395710", VA = "0x181396D10", Slot = "13")]
    protected override bool IsInTriggerZone(Vector3 global)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601484D token=0x601484D RVA=0x1396D10");
    }

    [Token(Token = "0x601484E")]
    [Address(RVA = "0x1396F50", Offset = "0x1395950", VA = "0x181396F50", Slot = "11")]
    [IteratorStateMachine(typeof(_003CFireCoroutine_003Ed__14))]
    protected override IEnumerator FireCoroutine(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601484E token=0x601484E RVA=0x1396F50");
    }

    [Token(Token = "0x601484F")]
    [Address(RVA = "0x1397050", Offset = "0x1395A50", VA = "0x181397050")]
    private void Explode(IPlayer player, bool first)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601484F token=0x601484F RVA=0x1397050");
    }

    [Token(Token = "0x6014850")]
    [Address(RVA = "0x1397440", Offset = "0x1395E40", VA = "0x181397440")]
    private void DealExplosionDamage(IPlayer player, float distance, bool first, bool isCollateral)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014850 token=0x6014850 RVA=0x1397440");
    }

    [Token(Token = "0x6014851")]
    [Address(RVA = "0x1398050", Offset = "0x1396A50", VA = "0x181398050")]
    public Minefield()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014851 token=0x6014851 RVA=0x1398050");
    }

    [Token(Token = "0x6014852")]
    [Address(RVA = "0x13981F0", Offset = "0x1396BF0", VA = "0x1813981F0")]
    [CompilerGenerated]
    private bool _003CDealExplosionDamage_003Eb__16_0(BodyPartCollider x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014852 token=0x6014852 RVA=0x13981F0");
    }

    [Token(Token = "0x6014853")]
    [Address(RVA = "0x1398250", Offset = "0x1396C50", VA = "0x181398250")]
    [CompilerGenerated]
    private bool _003CDealExplosionDamage_003Eb__16_1(BodyPartCollider x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014853 token=0x6014853 RVA=0x1398250");
    }
}
