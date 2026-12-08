// NATIVE-BACKED GAME SOURCE. Rendering profile data and list mutation; original reviewed leaves retained.
// Evidence: evidence/renderstack-rendering-profile-recovery.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Data;

[Token(Token = "0x20003A2")]
[CreateAssetMenu(menuName = "RenderStack/Data/RenderingProfile")]
public class Profile : ScriptableObject
{
    [Token(Token = "0x4001879")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private AntialiasingSettings _antialiasing;

    [Token(Token = "0x400187A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private UpscalerSettings _upscaler;

    [Token(Token = "0x400187B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RenderOrderProfile _orderProfile;

    [Token(Token = "0x400187C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<FeatureProfileBase> _features;

    [Token(Token = "0x400187D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<ImageEffectProfileBase> _imageEffects;

    [Token(Token = "0x400187E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CameraOutputSettingsPair[] _outputSettings;

    [Token(Token = "0x400187F")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private InjectionPoint _imageEffectsPoint;

    [Token(Token = "0x17000908")]
    public IEnumerable<FeatureProfileBase> Features
    {
        [Token(Token = "0x6001872")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001872; original native variants in evidence/renderstack-rendering-profile-native.json.
            // Evidence: evidence/renderstack-rendering-profile-recovery.json.
            return _features;
        }
    }

    [Token(Token = "0x17000909")]
    public IEnumerable<ImageEffectProfileBase> ImageEffects
    {
        [Token(Token = "0x6001873")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06001873; original native variants in evidence/renderstack-rendering-profile-native.json.
            // Evidence: evidence/renderstack-rendering-profile-recovery.json.
            return _imageEffects;
        }
    }

    [Token(Token = "0x1700090A")]
    public UpscalerSettings Upscaler
    {
        [Token(Token = "0x6001874")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001874 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._upscaler;
        }
    }

    [Token(Token = "0x1700090B")]
    public AntialiasingSettings Antialiasing
    {
        [Token(Token = "0x6001875")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001875 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._antialiasing;
        }
    }

    [Token(Token = "0x1700090C")]
    public RenderOrderProfile RenderOrder
    {
        [Token(Token = "0x6001876")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001876 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._orderProfile;
        }
    }

    [Token(Token = "0x1700090D")]
    public IEnumerable<CameraOutputSettingsPair> OutputSettings
    {
        [Token(Token = "0x6001877")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06001877; original native variants in evidence/renderstack-rendering-profile-native.json.
            // Evidence: evidence/renderstack-rendering-profile-recovery.json.
            return _outputSettings;
        }
    }

    [Token(Token = "0x1700090E")]
    public InjectionPoint ImgEffectsPoint
    {
        [Token(Token = "0x6001878")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06001878 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._imageEffectsPoint;
        }
    }

    [Token(Token = "0x1700090F")]
    internal IList FeaturesList
    {
        [Token(Token = "0x6001879")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001879; original native variants in evidence/renderstack-rendering-profile-native.json.
            // Evidence: evidence/renderstack-rendering-profile-recovery.json.
            return _features;
        }
    }

    [Token(Token = "0x17000910")]
    internal IList ImageEffectsList
    {
        [Token(Token = "0x600187A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600187A; original native variants in evidence/renderstack-rendering-profile-native.json.
            // Evidence: evidence/renderstack-rendering-profile-recovery.json.
            return _imageEffects;
        }
    }

    [Token(Token = "0x600187B")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    internal void SetAntialiasing(AntialiasingSettings antialiasing)
    {
        // Reimplemented token=0x0600187B; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _antialiasing = antialiasing;
    }

    [Token(Token = "0x600187C")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    internal void SetUpscaler(UpscalerSettings upscaler)
    {
        // Reimplemented token=0x0600187C; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _upscaler = upscaler;
    }

    [Token(Token = "0x600187D")]
    [Address(RVA = "0x4A76160", Offset = "0x4A74B60", VA = "0x184A76160")]
    internal void AddFeature(FeatureProfileBase featureProfile)
    {
        // Reimplemented token=0x0600187D; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _features.Add(featureProfile);
    }

    [Token(Token = "0x600187E")]
    [Address(RVA = "0x4A76200", Offset = "0x4A74C00", VA = "0x184A76200")]
    internal void RemoveFeature(FeatureProfileBase featureProfile)
    {
        // Reimplemented token=0x0600187E; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _features.Remove(featureProfile);
    }

    [Token(Token = "0x600187F")]
    [Address(RVA = "0x4A76260", Offset = "0x4A74C60", VA = "0x184A76260")]
    internal void SetFeatures(IList<FeatureProfileBase> features)
    {
        // Reimplemented token=0x0600187F; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _features = new List<FeatureProfileBase>(features);
    }

    [Token(Token = "0x6001880")]
    [Address(RVA = "0x4A76330", Offset = "0x4A74D30", VA = "0x184A76330")]
    internal void AddEffect(ImageEffectProfileBase effectProfile)
    {
        // Reimplemented token=0x06001880; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _imageEffects.Add(effectProfile);
    }

    [Token(Token = "0x6001881")]
    [Address(RVA = "0x4A763D0", Offset = "0x4A74DD0", VA = "0x184A763D0")]
    internal void RemoveEffect(ImageEffectProfileBase effectProfile)
    {
        // Reimplemented token=0x06001881; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _imageEffects.Remove(effectProfile);
    }

    [Token(Token = "0x6001882")]
    [Address(RVA = "0x4A76430", Offset = "0x4A74E30", VA = "0x184A76430")]
    internal void SetEffects(IList<ImageEffectProfileBase> effects)
    {
        // Reimplemented token=0x06001882; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
        _imageEffects = new List<ImageEffectProfileBase>(effects);
    }

    [Token(Token = "0x6001883")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public Profile()
    {
        // Reimplemented token=0x06001883; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
    }
}
