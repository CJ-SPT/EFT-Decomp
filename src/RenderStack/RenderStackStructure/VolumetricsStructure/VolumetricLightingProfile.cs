// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000127")]
[CreateAssetMenu(menuName = "RenderStack/Features/Volumetric Lighting")]
public class VolumetricLightingProfile : FeatureProfile<VolumetricLighting>
{
    [Token(Token = "0x4000932")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _isOn;

    [Token(Token = "0x4000933")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _preLightPoint;

    [Token(Token = "0x4000934")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _postRenderPoint;

    [Token(Token = "0x4000935")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TextAsset _noiseVolumeAsset;

    [Token(Token = "0x4000936")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Shader _blitAddShader;

    [Token(Token = "0x4000937")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Shader _bilateralBlur;

    [Token(Token = "0x4000938")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Shader _volumetricLightShader;

    [Token(Token = "0x4000939")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private VolumetricResolution _resolution;

    [Token(Token = "0x400093A")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Texture _defaultSpotCookie;

    [Token(Token = "0x17000362")]
    public bool IsOn
    {
        [Token(Token = "0x6000805")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06000805 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isOn;
        }
    }

    [Token(Token = "0x17000363")]
    public InjectionPoint PreLightPoint
    {
        [Token(Token = "0x6000806")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000806 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._preLightPoint;
        }
    }

    [Token(Token = "0x17000364")]
    public InjectionPoint PostRenderPoint
    {
        [Token(Token = "0x6000807")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000807 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._postRenderPoint;
        }
    }

    [Token(Token = "0x17000365")]
    public VolumetricResolution Resolution
    {
        [Token(Token = "0x6000808")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06000808 nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resolution;
        }
    }

    [Token(Token = "0x17000366")]
    public TextAsset NoiseVolumeAsset
    {
        [Token(Token = "0x6000809")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000809 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseVolumeAsset;
        }
    }

    [Token(Token = "0x17000367")]
    public Shader BlitAddShader
    {
        [Token(Token = "0x600080A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600080A nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blitAddShader;
        }
    }

    [Token(Token = "0x17000368")]
    public Shader BilateralBlur
    {
        [Token(Token = "0x600080B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600080B nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bilateralBlur;
        }
    }

    [Token(Token = "0x17000369")]
    public Shader VolumetricLightShader
    {
        [Token(Token = "0x600080C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600080C nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._volumetricLightShader;
        }
    }

    [Token(Token = "0x1700036A")]
    public Texture DefaultSpotCookie
    {
        [Token(Token = "0x600080D")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600080D nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._defaultSpotCookie;
        }
    }

    [Token(Token = "0x600080E")]
    [Address(RVA = "0x4ADB210", Offset = "0x4AD9C10", VA = "0x184ADB210", Slot = "5")]
    protected override VolumetricLighting CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600080E token=0x600080E RVA=0x4ADB210");
    }

    [Token(Token = "0x600080F")]
    [Address(RVA = "0x4ADB270", Offset = "0x4AD9C70", VA = "0x184ADB270")]
    public VolumetricLightingProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600080F token=0x600080F RVA=0x4ADB270");
    }
}
