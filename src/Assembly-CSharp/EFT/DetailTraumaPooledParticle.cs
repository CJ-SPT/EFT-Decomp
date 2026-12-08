// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200210E")]
internal sealed class DetailTraumaPooledParticle : MonoBehaviour
{
    [Token(Token = "0x400BF5B")]
    private const float LIFETIME_MARGIN = 0.1f;

    [Token(Token = "0x400BF5C")]
    private const float MIN_LIFETIME = 0.25f;

    [Token(Token = "0x400BF5D")]
    [FieldOffset(Offset = "0x20")]
    private DetailTraumaParticlePool _owner;

    [Token(Token = "0x400BF5E")]
    [FieldOffset(Offset = "0x28")]
    private ParticleSystem[] _systems;

    [Token(Token = "0x400BF5F")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private GameObject PrefabKey__BackingField;

    [Token(Token = "0x400BF60")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private LinkedListNode<DetailTraumaPooledParticle> ActiveNode__BackingField;

    [Token(Token = "0x17001EA7")]
    internal GameObject PrefabKey
    {
        [Token(Token = "0x600D5AB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D5AB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrefabKey__BackingField;
        }
        [Token(Token = "0x600D5AC")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5AC token=0x600D5AC RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001EA8")]
    internal LinkedListNode<DetailTraumaPooledParticle> ActiveNode
    {
        [Token(Token = "0x600D5AD")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D5AD nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActiveNode__BackingField;
        }
        [Token(Token = "0x600D5AE")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5AE token=0x600D5AE RVA=0x72C160"); }
    }

    [Token(Token = "0x600D5AF")]
    [Address(RVA = "0xB6F200", Offset = "0xB6DC00", VA = "0x180B6F200")]
    public void Init(DetailTraumaParticlePool owner, GameObject prefabKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5AF token=0x600D5AF RVA=0xB6F200");
    }

    [Token(Token = "0x600D5B0")]
    [Address(RVA = "0xB6F3B0", Offset = "0xB6DDB0", VA = "0x180B6F3B0")]
    public void Play(Vector3 position, float lifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B0 token=0x600D5B0 RVA=0xB6F3B0");
    }

    [Token(Token = "0x600D5B1")]
    [Address(RVA = "0xB6F6D0", Offset = "0xB6E0D0", VA = "0x180B6F6D0")]
    public void ForceReturn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B1 token=0x600D5B1 RVA=0xB6F6D0");
    }

    [Token(Token = "0x600D5B2")]
    [Address(RVA = "0xB6F720", Offset = "0xB6E120", VA = "0x180B6F720")]
    public float ComputeLifetime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B2 token=0x600D5B2 RVA=0xB6F720");
    }

    [Token(Token = "0x600D5B3")]
    [Address(RVA = "0xB6F950", Offset = "0xB6E350", VA = "0x180B6F950")]
    private static float GetMaxStartLifetime(ParticleSystem.MinMaxCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B3 token=0x600D5B3 RVA=0xB6F950");
    }

    [Token(Token = "0x600D5B4")]
    [Address(RVA = "0xB6F980", Offset = "0xB6E380", VA = "0x180B6F980")]
    private void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B4 token=0x600D5B4 RVA=0xB6F980");
    }

    [Token(Token = "0x600D5B5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DetailTraumaPooledParticle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5B5 token=0x600D5B5 RVA=0x6C3700");
    }
}
