// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.SsrStructure;

[Token(Token = "0x200015F")]
[CreateAssetMenu(menuName = "RenderStack/Features/Screen space reflections")]
public sealed class ScreenSpaceReflectionsProfile : FeatureProfile<ScreenSpaceReflections>
{
    [Token(Token = "0x4000AB5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _isEnabled;

    [Token(Token = "0x4000AB6")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Maximum distance to traverse after which it will stop drawing reflections.")]
    [SerializeField]
    [Min(1f)]
    private float _maximumMarchDistance;

    [Token(Token = "0x4000AB7")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1f)]
    [Tooltip("Fades reflections close to the near planes.")]
    [SerializeField]
    private float _distanceFade;

    [Token(Token = "0x4000AB8")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    [Tooltip("Fades reflections close to the screen edges.")]
    [SerializeField]
    private float _vignette;

    [Token(Token = "0x4000AB9")]
    [FieldOffset(Offset = "0x30")]
    [Range(-1f, 1f)]
    [Tooltip("Eliminates excess reflections.")]
    [SerializeField]
    private float _angleRejection;

    [Token(Token = "0x4000ABA")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    [Tooltip("Cuts off ray marching by gloss from G-buffer.")]
    [SerializeField]
    private float _cutOffThreshold;

    [Token(Token = "0x4000ABB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000ABC")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ComputeShader _gaussianDownsample;

    [Token(Token = "0x4000ABD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture2D _blueNoise256;

    [Token(Token = "0x4000ABE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000ABF")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private QualitySettings<Settings, Quality> _qualitySettings;

    [Token(Token = "0x170003F3")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000978")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06000978 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
    }

    [Token(Token = "0x170003F4")]
    public float MaximumMarchDistance
    {
        [Token(Token = "0x6000979")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06000979 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maximumMarchDistance;
        }
    }

    [Token(Token = "0x170003F5")]
    public float DistanceFade
    {
        [Token(Token = "0x600097A")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x0600097A nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distanceFade;
        }
    }

    [Token(Token = "0x170003F6")]
    public float Vignette
    {
        [Token(Token = "0x600097B")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x0600097B nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignette;
        }
    }

    [Token(Token = "0x170003F7")]
    public float AngleRejection
    {
        [Token(Token = "0x600097C")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x0600097C nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._angleRejection;
        }
    }

    [Token(Token = "0x170003F8")]
    public float CutOffThreshold
    {
        [Token(Token = "0x600097D")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x0600097D nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cutOffThreshold;
        }
    }

    [Token(Token = "0x170003F9")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600097E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600097E nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170003FA")]
    public Shader Shader
    {
        [Token(Token = "0x600097F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600097F nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170003FB")]
    public ComputeShader GaussianDownsample
    {
        [Token(Token = "0x6000980")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000980 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gaussianDownsample;
        }
    }

    [Token(Token = "0x170003FC")]
    public Texture2D BlueNoise256
    {
        [Token(Token = "0x6000981")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000981 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blueNoise256;
        }
    }

    [Token(Token = "0x170003FD")]
    public QualitySettings<Settings, Quality> QualitySettings
    {
        [Token(Token = "0x6000982")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000982 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._qualitySettings;
        }
    }

    [Token(Token = "0x6000983")]
    [Address(RVA = "0x4AEFEF0", Offset = "0x4AEE8F0", VA = "0x184AEFEF0", Slot = "5")]
    protected override ScreenSpaceReflections CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000983 token=0x6000983 RVA=0x4AEFEF0");
    }

    [Token(Token = "0x6000984")]
    [Address(RVA = "0x4AF0070", Offset = "0x4AEEA70", VA = "0x184AF0070")]
    public ScreenSpaceReflectionsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000984 token=0x6000984 RVA=0x4AF0070");
    }
}
