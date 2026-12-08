// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003597")]
public class SniperFiringZone : BorderZone
{
    [Serializable]
    [Token(Token = "0x2003598")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011264")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011265")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BodyPartCollider, bool> _003C_003E9__23_0;

        [Token(Token = "0x60148D5")]
        [Address(RVA = "0x13A0500", Offset = "0x139EF00", VA = "0x1813A0500")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D5 token=0x60148D5 RVA=0x13A0500");
        }

        [Token(Token = "0x60148D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D6 token=0x60148D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60148D7")]
        [Address(RVA = "0x742100", Offset = "0x740B00", VA = "0x180742100")]
        internal bool _003CShoot_003Eb__23_0(BodyPartCollider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D7 token=0x60148D7 RVA=0x742100");
        }
    }

    [Token(Token = "0x2003599")]
    [CompilerGenerated]
    private sealed class _003CFireCoroutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011266")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011267")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011268")]
        [FieldOffset(Offset = "0x20")]
        public SniperFiringZone _003C_003E4__this;

        [Token(Token = "0x4011269")]
        [FieldOffset(Offset = "0x28")]
        public IPlayer player;

        [Token(Token = "0x401126A")]
        [FieldOffset(Offset = "0x30")]
        private bool _003CisFirst_003E5__2;

        [Token(Token = "0x401126B")]
        [FieldOffset(Offset = "0x34")]
        private int _003CtriggerZoneShots_003E5__3;

        [Token(Token = "0x401126C")]
        [FieldOffset(Offset = "0x38")]
        private bool _003CisInTriggerZone_003E5__4;

        [Token(Token = "0x401126D")]
        [FieldOffset(Offset = "0x39")]
        private bool _003CwillHit_003E5__5;

        [Token(Token = "0x170035B0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60148DB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148DB token=0x60148DB RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035B1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60148DD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148DD token=0x60148DD RVA=0x765DD0"); }
        }

        [Token(Token = "0x60148D8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFireCoroutine_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D8 token=0x60148D8 RVA=0x6C2010");
        }

        [Token(Token = "0x60148D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D9 token=0x60148D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60148DA")]
        [Address(RVA = "0x13A05A0", Offset = "0x139EFA0", VA = "0x1813A05A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148DA token=0x60148DA RVA=0x13A05A0");
        }

        [Token(Token = "0x60148DC")]
        [Address(RVA = "0x13A0D30", Offset = "0x139F730", VA = "0x1813A0D30", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148DC token=0x60148DC RVA=0x13A0D30");
        }
    }

    [Token(Token = "0x4011257")]
    protected const float IMITATOR_NOTIFICATION_DELAY = 2f;

    [Token(Token = "0x4011258")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _shotFrequency;

    [Token(Token = "0x4011259")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _triggerZoneHitProbability;

    [Token(Token = "0x401125A")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _bufferZoneHitProbability;

    [Token(Token = "0x401125B")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _firstShotHitProbability;

    [Token(Token = "0x401125C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private int _becomeLethalIfShotsCountExceed;

    [Token(Token = "0x401125D")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private string _ammoTemplate;

    [Token(Token = "0x401125E")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private List<EBodyPart> _triggerZoneTarget;

    [Token(Token = "0x401125F")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private List<EBodyPart> _bufferZoneTarget;

    [Token(Token = "0x4011260")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PlayersWithImmuneToSniperFire _playersWithImmuneToFire;

    [Token(Token = "0x4011261")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private EDamageType _damageType;

    [Token(Token = "0x4011262")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    private bool _needToWaitDelay;

    [Token(Token = "0x4011263")]
    [FieldOffset(Offset = "0xB0")]
    private Ammo _ammo;

    [Token(Token = "0x170035AC")]
    public Ammo Ammo
    {
        [Token(Token = "0x60148C9")]
        [Address(RVA = "0x139F290", Offset = "0x139DC90", VA = "0x18139F290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C9 token=0x60148C9 RVA=0x139F290"); }
    }

    [Token(Token = "0x170035AD")]
    public float BulletSpeed
    {
        [Token(Token = "0x60148CA")]
        [Address(RVA = "0x139F480", Offset = "0x139DE80", VA = "0x18139F480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CA token=0x60148CA RVA=0x139F480"); }
    }

    [Token(Token = "0x170035AE")]
    private float ShotDamage
    {
        [Token(Token = "0x60148CB")]
        [Address(RVA = "0x139F4E0", Offset = "0x139DEE0", VA = "0x18139F4E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CB token=0x60148CB RVA=0x139F4E0"); }
    }

    [Token(Token = "0x170035AF")]
    public override float Delay
    {
        [Token(Token = "0x60148D1")]
        [Address(RVA = "0x13A0230", Offset = "0x139EC30", VA = "0x1813A0230", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D1 token=0x60148D1 RVA=0x13A0230"); }
    }

    [Token(Token = "0x60148CC")]
    [Address(RVA = "0x139F550", Offset = "0x139DF50", VA = "0x18139F550")]
    private bool IsPlayerCanBeDamaged(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CC token=0x60148CC RVA=0x139F550");
    }

    [Token(Token = "0x60148CD")]
    [Address(RVA = "0x139F6F0", Offset = "0x139E0F0", VA = "0x18139F6F0")]
    private bool IsSniperImmuneBot(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CD token=0x60148CD RVA=0x139F6F0");
    }

    [Token(Token = "0x60148CE")]
    [Address(RVA = "0x139F7F0", Offset = "0x139E1F0", VA = "0x18139F7F0")]
    private bool IsInBtr(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CE token=0x60148CE RVA=0x139F7F0");
    }

    [Token(Token = "0x60148CF")]
    [Address(RVA = "0x139F9A0", Offset = "0x139E3A0", VA = "0x18139F9A0", Slot = "11")]
    [IteratorStateMachine(typeof(_003CFireCoroutine_003Ed__22))]
    protected override IEnumerator FireCoroutine(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148CF token=0x60148CF RVA=0x139F9A0");
    }

    [Token(Token = "0x60148D0")]
    [Address(RVA = "0x139FAA0", Offset = "0x139E4A0", VA = "0x18139FAA0", Slot = "14")]
    protected virtual void Shoot(IPlayer player, bool isInTriggerZone, bool first, bool lethal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D0 token=0x60148D0 RVA=0x139FAA0");
    }

    [Token(Token = "0x60148D2")]
    [Address(RVA = "0x13A0250", Offset = "0x139EC50", VA = "0x1813A0250")]
    public SniperFiringZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D2 token=0x60148D2 RVA=0x13A0250");
    }

    [Token(Token = "0x60148D3")]
    [Address(RVA = "0x13A0440", Offset = "0x139EE40", VA = "0x1813A0440")]
    [CompilerGenerated]
    private bool _003CShoot_003Eb__23_1(BodyPartCollider x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D3 token=0x60148D3 RVA=0x13A0440");
    }

    [Token(Token = "0x60148D4")]
    [Address(RVA = "0x13A04A0", Offset = "0x139EEA0", VA = "0x1813A04A0")]
    [CompilerGenerated]
    private bool _003CShoot_003Eb__23_2(BodyPartCollider x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148D4 token=0x60148D4 RVA=0x13A04A0");
    }
}
