// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.RshgExplosionStructure;

[Token(Token = "0x2000178")]
[CreateAssetMenu(menuName = "RenderStack/Features/RSHG Explosion")]
public class RshgExplosionProfile : FeatureProfile<RshgExplosion>
{
    [Token(Token = "0x4000B86")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000B87")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000B88")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _maxParticleCount;

    [Token(Token = "0x4000B89")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _bloomDuration;

    [Token(Token = "0x4000B8A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _edgeLifeTime;

    [Token(Token = "0x4000B8B")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _innerParticleSizeMultiplier;

    [Token(Token = "0x4000B8C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _innerParticleCount;

    [Token(Token = "0x17000439")]
    public Material Material
    {
        [Token(Token = "0x6000A35")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000A35 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x1700043A")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000A36")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000A36 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x1700043B")]
    public int MaxParticleCount
    {
        [Token(Token = "0x6000A37")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06000A37 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxParticleCount;
        }
    }

    [Token(Token = "0x1700043C")]
    public float BloomDuration
    {
        [Token(Token = "0x6000A38")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000A38 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloomDuration;
        }
    }

    [Token(Token = "0x1700043D")]
    public float EdgeLifeTime
    {
        [Token(Token = "0x6000A39")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000A39 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._edgeLifeTime;
        }
    }

    [Token(Token = "0x1700043E")]
    public float InnerParticleSizeMultiplier
    {
        [Token(Token = "0x6000A3A")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000A3A nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._innerParticleSizeMultiplier;
        }
    }

    [Token(Token = "0x1700043F")]
    public float InnerParticleCount
    {
        [Token(Token = "0x6000A3B")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000A3B nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._innerParticleCount;
        }
    }

    [Token(Token = "0x6000A3C")]
    [Address(RVA = "0x4AFE710", Offset = "0x4AFD110", VA = "0x184AFE710", Slot = "5")]
    protected override RshgExplosion CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A3C token=0x6000A3C RVA=0x4AFE710");
    }

    [Token(Token = "0x6000A3D")]
    [Address(RVA = "0x4AFE770", Offset = "0x4AFD170", VA = "0x184AFE770")]
    public RshgExplosionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A3D token=0x6000A3D RVA=0x4AFE770");
    }
}
