// REIMPLEMENTED GAME SOURCE. Native-backed TAA settings with retained reviewed leaves.
// Evidence: evidence/renderstack-taa-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.TAA;

[Token(Token = "0x2000396")]
[CreateAssetMenu(menuName = "RenderStack/Antialiasing/TAA Settings")]
public class TemporalAntialiasingSettings : AntialiasingSettings
{
    [Token(Token = "0x400184E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Tooltip(
        "The diameter (in texels) inside which jitter samples are spread. Smaller values result in crisper but more aliased output, while larger values result in more stable, but blurrier, output."
    )]
    [Range(0f, 10f)]
    private float _jitterSpread = 0.75f;

    [Token(Token = "0x400184F")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Tooltip("Controls the amount of sharpening applied to the color buffer. High values may introduce dark-border artifacts.")]
    [Range(0f, 3f)]
    private float _sharpness = 0.25f;

    [Token(Token = "0x4001850")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Tooltip("The blend coefficient for a stationary fragment. Controls the percentage of history sample blended into the final color.")]
    [Range(0f, 0.99f)]
    private float _stationaryBlending = 0.95f;

    [Token(Token = "0x4001851")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Tooltip(
        "The blend coefficient for a fragment with significant motion. Controls the percentage of history sample blended into the final color."
    )]
    [Range(0f, 0.99f)]
    private float _motionBlending = 0.85f;

    [Token(Token = "0x4001852")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4001853")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _copyShader;

    [Token(Token = "0x4001854")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x170008EB")]
    public float JitterSpread
    {
        [Token(Token = "0x6001837")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x06001837 nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._jitterSpread;
        }
    }

    [Token(Token = "0x170008EC")]
    public float Sharpness
    {
        [Token(Token = "0x6001838")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06001838 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sharpness;
        }
    }

    [Token(Token = "0x170008ED")]
    public float StationaryBlending
    {
        [Token(Token = "0x6001839")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06001839 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._stationaryBlending;
        }
    }

    [Token(Token = "0x170008EE")]
    public float MotionBlending
    {
        [Token(Token = "0x600183A")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x0600183A nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._motionBlending;
        }
    }

    [Token(Token = "0x170008EF")]
    public Shader Shader
    {
        [Token(Token = "0x600183B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600183B nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170008F0")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600183C")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600183C nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170008F1")]
    public Shader CopyShader
    {
        [Token(Token = "0x600183D")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600183D nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._copyShader;
        }
    }

    [Token(Token = "0x600183E")]
    [Address(RVA = "0x4A74C00", Offset = "0x4A73600", VA = "0x184A74C00", Slot = "4")]
    public override IAntialiasing Create(FeatureContext context)
    {
        // Reimplemented token=0x0600183E; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        return new TemporalAntialiasing(this, context);
    }

    [Token(Token = "0x600183F")]
    [Address(RVA = "0x4A74C70", Offset = "0x4A73670", VA = "0x184A74C70")]
    public TemporalAntialiasingSettings()
    {
        // Reimplemented token=0x0600183F; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
    }
}
