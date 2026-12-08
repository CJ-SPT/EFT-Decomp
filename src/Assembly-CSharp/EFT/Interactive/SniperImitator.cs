// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003602")]
public class SniperImitator : MonoBehaviour
{
    [Token(Token = "0x2003603")]
    [CompilerGenerated]
    private sealed class _003CShotCoroutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40114AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40114AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40114B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SniperWeaponView sniperView;

        [Token(Token = "0x40114B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector3 sniperPosition;

        [Token(Token = "0x40114B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SniperImitator _003C_003E4__this;

        [Token(Token = "0x40114B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float tMinus;

        [Token(Token = "0x40114B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Quaternion sniperRotation;

        [Token(Token = "0x40114B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public IObserverToPlayerBridge player;

        [Token(Token = "0x40114B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public bool willHit;

        [Token(Token = "0x40114B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        private float _003CsqrDistance_003E5__2;

        [Token(Token = "0x40114B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private float _003CbulletTime_003E5__3;

        [Token(Token = "0x1700364A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014B8E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8E token=0x6014B8E RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700364B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014B90")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B90 token=0x6014B90 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014B8B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CShotCoroutine_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8B token=0x6014B8B RVA=0x6C2010");
        }

        [Token(Token = "0x6014B8C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8C token=0x6014B8C RVA=0x6C2000");
        }

        [Token(Token = "0x6014B8D")]
        [Address(RVA = "0x13D4340", Offset = "0x13D2D40", VA = "0x1813D4340", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8D token=0x6014B8D RVA=0x13D4340");
        }

        [Token(Token = "0x6014B8F")]
        [Address(RVA = "0x13D53A0", Offset = "0x13D3DA0", VA = "0x1813D53A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8F token=0x6014B8F RVA=0x13D53A0");
        }
    }

    [Token(Token = "0x40114A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Quaternion _offset;

    [Token(Token = "0x40114A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private FirearmsEffects FirearmsEffects;

    [Token(Token = "0x40114A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SniperFiringZone SniperFiringZone;

    [Token(Token = "0x40114A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SoundBank SoundBank;

    [Token(Token = "0x40114A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<Transform> SniperPositions;

    [Token(Token = "0x40114AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Transform _effectsTransform;

    [Token(Token = "0x40114AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [Header("Weapon View Settings")]
    [SerializeField]
    private bool _useWeaponViews;

    [Token(Token = "0x40114AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private List<SniperWeaponView> _sniperViews;

    [Token(Token = "0x40114AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _isInitialized;

    [Token(Token = "0x17003648")]
    public Transform GetRandomSniperPosition
    {
        [Token(Token = "0x6014B83")]
        [Address(RVA = "0x13D2FD0", Offset = "0x13D19D0", VA = "0x1813D2FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B83 token=0x6014B83 RVA=0x13D2FD0"); }
    }

    [Token(Token = "0x17003649")]
    public SniperWeaponView GetRandomSniperView
    {
        [Token(Token = "0x6014B84")]
        [Address(RVA = "0x13D30A0", Offset = "0x13D1AA0", VA = "0x1813D30A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B84 token=0x6014B84 RVA=0x13D30A0"); }
    }

    [Token(Token = "0x6014B85")]
    [Address(RVA = "0x13D3170", Offset = "0x13D1B70", VA = "0x1813D3170")]
    public SniperImitator(
        FirearmsEffects firearmsEffects,
        SniperFiringZone sniperFiringZone,
        SoundBank soundBank,
        List<Transform> sniperPositions,
        [Optional] List<SniperWeaponView> sniperViews
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B85 token=0x6014B85 RVA=0x13D3170");
    }

    [Token(Token = "0x6014B86")]
    [Address(RVA = "0x13D33F0", Offset = "0x13D1DF0", VA = "0x1813D33F0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B86 token=0x6014B86 RVA=0x13D33F0");
    }

    [Token(Token = "0x6014B87")]
    [Address(RVA = "0x13D3490", Offset = "0x13D1E90", VA = "0x1813D3490")]
    private void OnPlayerShotEvent(IObserverToPlayerBridge player, BorderZone firingZone, float tMinus, bool willHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B87 token=0x6014B87 RVA=0x13D3490");
    }

    [Token(Token = "0x6014B88")]
    [Address(RVA = "0x13D4050", Offset = "0x13D2A50", VA = "0x1813D4050")]
    [IteratorStateMachine(typeof(_003CShotCoroutine_003Ed__16))]
    private IEnumerator ShotCoroutine(
        float tMinus,
        IObserverToPlayerBridge player,
        Vector3 sniperPosition,
        Quaternion sniperRotation,
        bool willHit,
        [Optional] SniperWeaponView sniperView
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B88 token=0x6014B88 RVA=0x13D4050");
    }

    [Token(Token = "0x6014B89")]
    [Address(RVA = "0x13D4200", Offset = "0x13D2C00", VA = "0x1813D4200")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B89 token=0x6014B89 RVA=0x13D4200");
    }

    [Token(Token = "0x6014B8A")]
    [Address(RVA = "0x13D42A0", Offset = "0x13D2CA0", VA = "0x1813D42A0")]
    static SniperImitator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B8A token=0x6014B8A RVA=0x13D42A0");
    }
}
