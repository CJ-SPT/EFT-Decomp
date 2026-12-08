// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B7A")]
public static class ExplosionSharedMethods
{
    [Token(Token = "0x2001B7B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4009FD0")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 grenadePosition;

        [Token(Token = "0x4009FD1")]
        [FieldOffset(Offset = "0x1C")]
        public LayerMask limbsMask;

        [Token(Token = "0x600B3CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CB token=0x600B3CB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001B7C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_1
    {
        [Token(Token = "0x4009FD2")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 hitPosition;

        [Token(Token = "0x4009FD3")]
        [FieldOffset(Offset = "0x20")]
        public RaycastHit hit;

        [Token(Token = "0x4009FD4")]
        [FieldOffset(Offset = "0x50")]
        public float distance;

        [Token(Token = "0x4009FD5")]
        [FieldOffset(Offset = "0x54")]
        public Vector3 forwardHitPoint;

        [Token(Token = "0x4009FD6")]
        [FieldOffset(Offset = "0x60")]
        public _003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600B3CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CC token=0x600B3CC RVA=0x6C2000");
        }

        [Token(Token = "0x600B3CD")]
        [Address(RVA = "0x8580E0", Offset = "0x856AE0", VA = "0x1808580E0")]
        internal float _003CAffectPlayersShared_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CD token=0x600B3CD RVA=0x8580E0");
        }
    }

    [Token(Token = "0x2001B7D")]
    [CompilerGenerated]
    private sealed class _003CSpawnRandomFragments_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009FD7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009FD8")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009FD9")]
        [FieldOffset(Offset = "0x20")]
        public IExplosiveItem grenadeItem;

        [Token(Token = "0x4009FDA")]
        [FieldOffset(Offset = "0x28")]
        public bool skyExpl;

        [Token(Token = "0x4009FDB")]
        [FieldOffset(Offset = "0x29")]
        public bool groundExpl;

        [Token(Token = "0x4009FDC")]
        [FieldOffset(Offset = "0x30")]
        public IBallisticsCalculator calculator;

        [Token(Token = "0x4009FDD")]
        [FieldOffset(Offset = "0x38")]
        public Vector3 grenadePosition;

        [Token(Token = "0x4009FDE")]
        [FieldOffset(Offset = "0x44")]
        public int playerProfileID;

        [Token(Token = "0x4009FDF")]
        [FieldOffset(Offset = "0x48")]
        public Item originalWeaponItem;

        [Token(Token = "0x4009FE0")]
        [FieldOffset(Offset = "0x50")]
        public int fragmentsCount;

        [Token(Token = "0x4009FE1")]
        [FieldOffset(Offset = "0x58")]
        private Ammo _003Cfragments_003E5__2;

        [Token(Token = "0x4009FE2")]
        [FieldOffset(Offset = "0x60")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17001AD3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B3D1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D1 token=0x600B3D1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001AD4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B3D3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D3 token=0x600B3D3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B3CE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnRandomFragments_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CE token=0x600B3CE RVA=0x6C2010");
        }

        [Token(Token = "0x600B3CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CF token=0x600B3CF RVA=0x6C2000");
        }

        [Token(Token = "0x600B3D0")]
        [Address(RVA = "0x858330", Offset = "0x856D30", VA = "0x180858330", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D0 token=0x600B3D0 RVA=0x858330");
        }

        [Token(Token = "0x600B3D2")]
        [Address(RVA = "0x8587B0", Offset = "0x8571B0", VA = "0x1808587B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3D2 token=0x600B3D2 RVA=0x8587B0");
        }
    }

    [Token(Token = "0x4009FC4")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<Vector3, float, int> m_OnExplosion;

    [Token(Token = "0x4009FC5")]
    private const int GIZMOS_DURATION = 10;

    [Token(Token = "0x4009FC6")]
    private const int MAX_FRAGMENTS = 30;

    [Token(Token = "0x4009FC7")]
    private const int MAX_FRAGMENTS_PER_FRAME = 8;

    [Token(Token = "0x4009FC8")]
    [FieldOffset(Offset = "0x8")]
    private static int GlobalFragmentNumber;

    [Token(Token = "0x4009FC9")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<ExplosionDamageInfo, float> _armorDamageBuffer;

    [Token(Token = "0x4009FCA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Collider[] _colliderBuffer;

    [Token(Token = "0x4009FCB")]
    [FieldOffset(Offset = "0x20")]
    private static readonly List<BodyPartCollider> _bodyPartCollidersBuffer;

    [Token(Token = "0x4009FCC")]
    [FieldOffset(Offset = "0x28")]
    private static readonly HashSet<string> _damagedPlayers;

    [Token(Token = "0x4009FCD")]
    [FieldOffset(Offset = "0x30")]
    private static readonly RaycastHit[] _hitsBuffer;

    [Token(Token = "0x4009FCE")]
    [FieldOffset(Offset = "0x38")]
    private static readonly Dictionary<EBodyPart, (BodyPartCollider limb, DamageInfo damageInfo)> _damagedParts;

    [Token(Token = "0x4009FCF")]
    [FieldOffset(Offset = "0x40")]
    private static readonly Dictionary<IObserverToPlayerBridge, PlayerEmitterCache> _playerBuffer;

    [Token(Token = "0x140001DD")]
    public static event Action<Vector3, float, int> OnExplosion
    {
        [Token(Token = "0x600B3C3")]
        [Address(RVA = "0x853610", Offset = "0x852010", VA = "0x180853610")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C3 token=0x600B3C3 RVA=0x853610"); }
        [Token(Token = "0x600B3C4")]
        [Address(RVA = "0x853770", Offset = "0x852170", VA = "0x180853770")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C4 token=0x600B3C4 RVA=0x853770"); }
    }

    [Token(Token = "0x600B3C5")]
    [Address(RVA = "0x8538D0", Offset = "0x8522D0", VA = "0x1808538D0")]
    private static void AffectPlayersShared(
        IReadOnlyDictionary<IObserverToPlayerBridge, PlayerEmitterCache> playerAndDistances,
        IExplosiveItem grenadeItem,
        Vector3 grenadePosition,
        Func<DamageInfo> getDamageInfo,
        float directionalDamageMultiplier,
        float directionalDamageAngle,
        Vector3? explosionDirection,
        bool deadlyMinDistance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C5 token=0x600B3C5 RVA=0x8538D0");
    }

    [Token(Token = "0x600B3C6")]
    [Address(RVA = "0x855BF0", Offset = "0x8545F0", VA = "0x180855BF0")]
    private static float CircularEaseIn(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C6 token=0x600B3C6 RVA=0x855BF0");
    }

    [Token(Token = "0x600B3C7")]
    [Address(RVA = "0x855C50", Offset = "0x854650", VA = "0x180855C50")]
    private static bool TryGetBallisticCollider(RaycastHit hit, out BallisticCollider ballisticCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C7 token=0x600B3C7 RVA=0x855C50");
    }

    [Token(Token = "0x600B3C8")]
    [Address(RVA = "0x855EE0", Offset = "0x8548E0", VA = "0x180855EE0")]
    public static void Explosion(
        this IExplosiveItem grenadeItem,
        Vector3 explosionPosition,
        int playerRaidIDWhoThrew,
        IBallisticsCalculator ballisticsCalculator,
        [CanBeNull] Item originalWeaponItem,
        Func<DamageInfo> getDamageInfo,
        float directionalDamageMultiplier,
        float directionalDamageAngle,
        [CanBeNull] Vector3? explosionDirection,
        bool deadlyMinDistance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C8 token=0x600B3C8 RVA=0x855EE0");
    }

    [Token(Token = "0x600B3C9")]
    [Address(RVA = "0x8578C0", Offset = "0x8562C0", VA = "0x1808578C0")]
    [IteratorStateMachine(typeof(_003CSpawnRandomFragments_003Ed__18))]
    private static IEnumerator SpawnRandomFragments(
        bool groundExpl,
        bool skyExpl,
        int fragmentsCount,
        IBallisticsCalculator calculator,
        IExplosiveItem grenadeItem,
        Vector3 grenadePosition,
        int playerProfileID,
        [CanBeNull] Item originalWeaponItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3C9 token=0x600B3C9 RVA=0x8578C0");
    }

    [Token(Token = "0x600B3CA")]
    [Address(RVA = "0x857A60", Offset = "0x856460", VA = "0x180857A60")]
    static ExplosionSharedMethods()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3CA token=0x600B3CA RVA=0x857A60");
    }
}
