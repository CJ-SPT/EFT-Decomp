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

namespace EFT;

[Token(Token = "0x200210C")]
internal sealed class DetailTraumaParticlePool
{
    [Token(Token = "0x200210D")]
    [CompilerGenerated]
    private sealed class _003CPrewarmRoutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BF53")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BF54")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BF55")]
        [FieldOffset(Offset = "0x20")]
        public List<GameObject> prefabs;

        [Token(Token = "0x400BF56")]
        [FieldOffset(Offset = "0x28")]
        public DetailTraumaParticlePool _003C_003E4__this;

        [Token(Token = "0x400BF57")]
        [FieldOffset(Offset = "0x30")]
        private int _003CspawnedThisFrame_003E5__2;

        [Token(Token = "0x400BF58")]
        [FieldOffset(Offset = "0x34")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x400BF59")]
        [FieldOffset(Offset = "0x38")]
        private GameObject _003Cprefab_003E5__4;

        [Token(Token = "0x400BF5A")]
        [FieldOffset(Offset = "0x40")]
        private Stack<DetailTraumaPooledParticle> _003Cstack_003E5__5;

        [Token(Token = "0x17001EA5")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D5A8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A8 token=0x600D5A8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001EA6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D5AA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5AA token=0x600D5AA RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D5A5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPrewarmRoutine_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A5 token=0x600D5A5 RVA=0x6C2010");
        }

        [Token(Token = "0x600D5A6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A6 token=0x600D5A6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D5A7")]
        [Address(RVA = "0xB6ED80", Offset = "0xB6D780", VA = "0x180B6ED80", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A7 token=0x600D5A7 RVA=0xB6ED80");
        }

        [Token(Token = "0x600D5A9")]
        [Address(RVA = "0xB6F1C0", Offset = "0xB6DBC0", VA = "0x180B6F1C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A9 token=0x600D5A9 RVA=0xB6F1C0");
        }
    }

    [Token(Token = "0x400BF49")]
    private const int MAX_ACTIVE_PARTICLES = 32;

    [Token(Token = "0x400BF4A")]
    private const int PREWARM_PER_PREFAB = 6;

    [Token(Token = "0x400BF4B")]
    private const int PREWARM_PER_FRAME = 2;

    [Token(Token = "0x400BF4C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _root;

    [Token(Token = "0x400BF4D")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<GameObject, Stack<DetailTraumaPooledParticle>> _free;

    [Token(Token = "0x400BF4E")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<GameObject, float> _lifetimeCache;

    [Token(Token = "0x400BF4F")]
    [FieldOffset(Offset = "0x28")]
    private readonly LinkedList<DetailTraumaPooledParticle> _active;

    [Token(Token = "0x400BF50")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<string> _prewarmedSources;

    [Token(Token = "0x400BF51")]
    [FieldOffset(Offset = "0x38")]
    private Transform _inactiveRoot;

    [Token(Token = "0x400BF52")]
    [FieldOffset(Offset = "0x40")]
    private DetailTraumaParticlePoolPump _pump;

    [Token(Token = "0x17001EA4")]
    private Transform InactiveRoot
    {
        [Token(Token = "0x600D5A1")]
        [Address(RVA = "0xB6E7A0", Offset = "0xB6D1A0", VA = "0x180B6E7A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A1 token=0x600D5A1 RVA=0xB6E7A0"); }
    }

    [Token(Token = "0x600D59A")]
    [Address(RVA = "0xB6D770", Offset = "0xB6C170", VA = "0x180B6D770")]
    public DetailTraumaParticlePool(Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59A token=0x600D59A RVA=0xB6D770");
    }

    [Token(Token = "0x600D59B")]
    [Address(RVA = "0xB6DA60", Offset = "0xB6C460", VA = "0x180B6DA60")]
    public void Prewarm(string sourceKey, DetailTraumaMeshCatalog catalog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59B token=0x600D59B RVA=0xB6DA60");
    }

    [Token(Token = "0x600D59C")]
    [Address(RVA = "0xB6DDD0", Offset = "0xB6C7D0", VA = "0x180B6DDD0")]
    [IteratorStateMachine(typeof(_003CPrewarmRoutine_003Ed__12))]
    private IEnumerator PrewarmRoutine(List<GameObject> prefabs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59C token=0x600D59C RVA=0xB6DDD0");
    }

    [Token(Token = "0x600D59D")]
    [Address(RVA = "0xB6DED0", Offset = "0xB6C8D0", VA = "0x180B6DED0")]
    private DetailTraumaParticlePoolPump EnsurePump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59D token=0x600D59D RVA=0xB6DED0");
    }

    [Token(Token = "0x600D59E")]
    [Address(RVA = "0xB6E0D0", Offset = "0xB6CAD0", VA = "0x180B6E0D0")]
    public void Spawn(GameObject prefab, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59E token=0x600D59E RVA=0xB6E0D0");
    }

    [Token(Token = "0x600D59F")]
    [Address(RVA = "0xB6E3E0", Offset = "0xB6CDE0", VA = "0x180B6E3E0")]
    private DetailTraumaPooledParticle Acquire(GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D59F token=0x600D59F RVA=0xB6E3E0");
    }

    [Token(Token = "0x600D5A0")]
    [Address(RVA = "0xB6E4B0", Offset = "0xB6CEB0", VA = "0x180B6E4B0")]
    private DetailTraumaPooledParticle CreateInactive(GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A0 token=0x600D5A0 RVA=0xB6E4B0");
    }

    [Token(Token = "0x600D5A2")]
    [Address(RVA = "0xB6E990", Offset = "0xB6D390", VA = "0x180B6E990")]
    private float GetLifetime(GameObject prefab, DetailTraumaPooledParticle instance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A2 token=0x600D5A2 RVA=0xB6E990");
    }

    [Token(Token = "0x600D5A3")]
    [Address(RVA = "0xB6EAB0", Offset = "0xB6D4B0", VA = "0x180B6EAB0")]
    private void RecycleOldest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A3 token=0x600D5A3 RVA=0xB6EAB0");
    }

    [Token(Token = "0x600D5A4")]
    [Address(RVA = "0xB6EB60", Offset = "0xB6D560", VA = "0x180B6EB60")]
    internal void OnReturned(DetailTraumaPooledParticle particle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5A4 token=0x600D5A4 RVA=0xB6EB60");
    }
}
