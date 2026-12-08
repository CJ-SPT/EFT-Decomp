// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000124")]
[RequireComponent(typeof(Light))]
public class VolumetricLight : RenderStackObject<VolumetricLight, IVolumetricLight>
{
    [Token(Token = "0x4000900")]
    [FieldOffset(Offset = "0x20")]
    private Light _light;

    [Token(Token = "0x4000901")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [FormerlySerializedAs("SampleCount")]
    [Range(1f, 64f)]
    private int _sampleCount;

    [Token(Token = "0x4000902")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [FormerlySerializedAs("ScatteringCoef")]
    [Range(0f, 1f)]
    private float _scatteringCoef;

    [Token(Token = "0x4000903")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [FormerlySerializedAs("ExtinctionCoef")]
    [Range(0f, 0.1f)]
    private float _extinctionCoef;

    [Token(Token = "0x4000904")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [FormerlySerializedAs("SkyboxExtinctionCoef")]
    [Range(0f, 1f)]
    private float _skyboxExtinctionCoef;

    [Token(Token = "0x4000905")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [FormerlySerializedAs("MieG")]
    [Range(0f, 0.999f)]
    private float _mieG;

    [Token(Token = "0x4000906")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [FormerlySerializedAs("HeightFog")]
    private bool _heightFog;

    [Token(Token = "0x4000907")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [FormerlySerializedAs("HeightScale")]
    [Range(0f, 0.5f)]
    private float _heightScale;

    [Token(Token = "0x4000908")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [FormerlySerializedAs("GroundLevel")]
    private float _groundLevel;

    [Token(Token = "0x4000909")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [FormerlySerializedAs("Noise")]
    private bool _noise;

    [Token(Token = "0x400090A")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [FormerlySerializedAs("NoiseScale")]
    private float _noiseScale;

    [Token(Token = "0x400090B")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [FormerlySerializedAs("NoiseIntensity")]
    private float _noiseIntensity;

    [Token(Token = "0x400090C")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [FormerlySerializedAs("NoiseIntensityOffset")]
    private float _noiseIntensityOffset;

    [Token(Token = "0x400090D")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [FormerlySerializedAs("NoiseVelocity")]
    private Vector2 _noiseVelocity;

    [Token(Token = "0x1700034A")]
    public int SampleCount
    {
        [Token(Token = "0x60007C0")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x060007C0 nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sampleCount;
        }
    }

    [Token(Token = "0x1700034B")]
    public float ScatteringCoef
    {
        [Token(Token = "0x60007C1")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x060007C1 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scatteringCoef;
        }
    }

    [Token(Token = "0x1700034C")]
    public float ExtinctionCoef
    {
        [Token(Token = "0x60007C2")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060007C2 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._extinctionCoef;
        }
    }

    [Token(Token = "0x1700034D")]
    public float SkyboxExtinctionCoef
    {
        [Token(Token = "0x60007C3")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060007C3 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyboxExtinctionCoef;
        }
    }

    [Token(Token = "0x1700034E")]
    public float MieG
    {
        [Token(Token = "0x60007C4")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060007C4 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mieG;
        }
    }

    [Token(Token = "0x1700034F")]
    public bool HeightFog
    {
        [Token(Token = "0x60007C5")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        get
        {
            // Reimplemented token=0x060007C5 nativeRVA=0xBD7B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._heightFog;
        }
    }

    [Token(Token = "0x17000350")]
    public float HeightScale
    {
        [Token(Token = "0x60007C6")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060007C6 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._heightScale;
        }
    }

    [Token(Token = "0x17000351")]
    public float GroundLevel
    {
        [Token(Token = "0x60007C7")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060007C7 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._groundLevel;
        }
    }

    [Token(Token = "0x17000352")]
    public bool Noise
    {
        [Token(Token = "0x60007C8")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x060007C8 nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noise;
        }
    }

    [Token(Token = "0x17000353")]
    public float NoiseScale
    {
        [Token(Token = "0x60007C9")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x060007C9 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseScale;
        }
    }

    [Token(Token = "0x17000354")]
    public float NoiseIntensity
    {
        [Token(Token = "0x60007CA")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060007CA nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseIntensity;
        }
    }

    [Token(Token = "0x17000355")]
    public float NoiseIntensityOffset
    {
        [Token(Token = "0x60007CB")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x060007CB nativeRVA=0x927B30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseIntensityOffset;
        }
    }

    [Token(Token = "0x17000356")]
    public Vector2 NoiseVelocity
    {
        [Token(Token = "0x60007CC")]
        [Address(RVA = "0x4AD4290", Offset = "0x4AD2C90", VA = "0x184AD4290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CC token=0x60007CC RVA=0x4AD4290"); }
    }

    [Token(Token = "0x17000357")]
    internal bool HasIntensity
    {
        [Token(Token = "0x60007CD")]
        [Address(RVA = "0x4AD42B0", Offset = "0x4AD2CB0", VA = "0x184AD42B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CD token=0x60007CD RVA=0x4AD42B0"); }
    }

    [Token(Token = "0x60007CE")]
    [Address(RVA = "0x4AD44A0", Offset = "0x4AD2EA0", VA = "0x184AD44A0")]
    public void CheckIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CE token=0x60007CE RVA=0x4AD44A0");
    }

    [Token(Token = "0x60007CF")]
    [Address(RVA = "0x4AD4550", Offset = "0x4AD2F50", VA = "0x184AD4550")]
    public VolumetricLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CF token=0x60007CF RVA=0x4AD4550");
    }
}
