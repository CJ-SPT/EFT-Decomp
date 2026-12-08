// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Serializable]
[Token(Token = "0x20011DF")]
public class CommonOcclusionSettings
{
    [Token(Token = "0x4006DD0")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Layer mask used for occlusion raycasts")]
    public LayerMask occlusionLayerMask;

    [Token(Token = "0x4006DD1")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("How much position change triggers a recalculation start")]
    public QualityFloatValue[] positionChangeThreshold;

    [Token(Token = "0x4006DD2")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("How fast the effect value adapts to changes. Higher value = faster.")]
    public float smoothingFactor;

    [Token(Token = "0x4006DD3")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Minimum change in occlusion effect to trigger per-source recalculation")]
    public float effectChangeThreshold;

    [Token(Token = "0x4006DD4")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Maximum distance at which occlusion is calculated")]
    public float maxDistance;

    [Token(Token = "0x4006DD5")]
    [FieldOffset(Offset = "0x2C")]
    public float floorHeight;

    [Token(Token = "0x4006DD6")]
    [FieldOffset(Offset = "0x30")]
    public float playerObstructionYOffset;

    [Token(Token = "0x4006DD7")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Threshold above which transmission score triggers reflection stage (0 to 1)")]
    [Range(0f, 1f)]
    public float transmissionThreshold;

    [Token(Token = "0x4006DD8")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Threshold above which diffraction score triggers reflection stage (0 to 1)")]
    [Range(0f, 1f)]
    public float diffractionThreshold;

    [Token(Token = "0x4006DD9")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<EAudioQuality, float> _positionChangeThresholdMap;

    [Token(Token = "0x60075CA")]
    [Address(RVA = "0x22238A0", Offset = "0x22222A0", VA = "0x1822238A0")]
    public float GetPositionThresholdByQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CA token=0x60075CA RVA=0x22238A0");
    }

    [Token(Token = "0x60075CB")]
    [Address(RVA = "0x2223A50", Offset = "0x2222450", VA = "0x182223A50")]
    public void Apply(CommonOcclusionSettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CB token=0x60075CB RVA=0x2223A50");
    }

    [Token(Token = "0x60075CC")]
    [Address(RVA = "0x2223B00", Offset = "0x2222500", VA = "0x182223B00")]
    public CommonOcclusionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CC token=0x60075CC RVA=0x2223B00");
    }
}
