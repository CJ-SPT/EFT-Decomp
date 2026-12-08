// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DD4")]
public class MuzzleParticleContainer : MonoBehaviour
{
    [Token(Token = "0x2000DD5")]
    public struct MuzzleParticlePlayerData
    {
        [Token(Token = "0x400546B")]
        [FieldOffset(Offset = "0x0")]
        public ParticleSystem System;

        [Token(Token = "0x400546C")]
        [FieldOffset(Offset = "0x8")]
        public ParticleSystemRenderer Renderer;

        [Token(Token = "0x400546D")]
        [FieldOffset(Offset = "0x10")]
        public Material Material;
    }

    [Token(Token = "0x4005468")]
    [FieldOffset(Offset = "0x20")]
    private ParticleSystem _rootParticleSystem;

    [Token(Token = "0x4005469")]
    [FieldOffset(Offset = "0x28")]
    private MuzzleParticlePlayerData[] _muzzleParticlePlayerData;

    [Token(Token = "0x400546A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private EMuzzleParticlePivot _pivot;

    [Token(Token = "0x17000E16")]
    public ParticleSystem RootParticleSystem
    {
        [Token(Token = "0x6005E44")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06005E44 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rootParticleSystem;
        }
    }

    [Token(Token = "0x17000E17")]
    public MuzzleParticlePlayerData[] MuzzleParticleData
    {
        [Token(Token = "0x6005E45")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06005E45 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._muzzleParticlePlayerData;
        }
    }

    [Token(Token = "0x17000E18")]
    public EMuzzleParticlePivot Pivot
    {
        [Token(Token = "0x6005E46")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06005E46 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pivot;
        }
    }

    [Token(Token = "0x6005E47")]
    [Address(RVA = "0x1FD9840", Offset = "0x1FD8240", VA = "0x181FD9840")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E47 token=0x6005E47 RVA=0x1FD9840");
    }

    [Token(Token = "0x6005E48")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public MuzzleParticleContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E48 token=0x6005E48 RVA=0x6C3700");
    }
}
