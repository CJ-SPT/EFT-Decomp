// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Grayscale;

[Token(Token = "0x200027C")]
[CreateAssetMenu(menuName = "RenderStack/Features/Grayscale")]
public class GrayscaleProfile : FeatureProfile<GrayscaleFeature>
{
    [Token(Token = "0x40010F6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _changeSpeed;

    [Token(Token = "0x40010F7")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private GrayscaleQuality _defaultQuality;

    [Token(Token = "0x40010F8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40010F9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private QualitySettings<GrayscaleSettings, GrayscaleQuality> _qualitySettings;

    [Token(Token = "0x170006A2")]
    public float ChangeSpeed
    {
        [Token(Token = "0x60010C5")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x060010C5 nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._changeSpeed;
        }
    }

    [Token(Token = "0x170006A3")]
    public GrayscaleQuality DefaultQuality
    {
        [Token(Token = "0x60010C6")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x060010C6 nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._defaultQuality;
        }
    }

    [Token(Token = "0x170006A4")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60010C7")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060010C7 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170006A5")]
    public QualitySettings<GrayscaleSettings, GrayscaleQuality> QualitySettings
    {
        [Token(Token = "0x60010C8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060010C8 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._qualitySettings;
        }
    }

    [Token(Token = "0x60010C9")]
    [Address(RVA = "0x4B5CB50", Offset = "0x4B5B550", VA = "0x184B5CB50", Slot = "5")]
    protected override GrayscaleFeature CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C9 token=0x60010C9 RVA=0x4B5CB50");
    }

    [Token(Token = "0x60010CA")]
    [Address(RVA = "0x4B5CBB0", Offset = "0x4B5B5B0", VA = "0x184B5CBB0")]
    public GrayscaleProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010CA token=0x60010CA RVA=0x4B5CBB0");
    }
}
