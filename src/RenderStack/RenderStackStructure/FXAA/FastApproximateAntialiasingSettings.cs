// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.FXAA;

[Token(Token = "0x2000398")]
[CreateAssetMenu(menuName = "RenderStack/Antialiasing/FXAA Settings")]
public class FastApproximateAntialiasingSettings : AntialiasingSettings
{
    [Token(Token = "0x4001865")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Texture2D[] _blueNoise64;

    [Token(Token = "0x4001866")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip(
        "Boost performances by lowering the effect quality. This setting is meant to be used on mobile and other low-end platforms but can also provide a nice performance boost on desktops and consoles."
    )]
    [SerializeField]
    private bool _fastMode;

    [Token(Token = "0x4001867")]
    [FieldOffset(Offset = "0x29")]
    [Tooltip("Keep alpha channel. This will slightly lower the effect quality but allows rendering against a transparent background.")]
    [SerializeField]
    private bool _keepAlpha;

    [Token(Token = "0x4001868")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4001869")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x170008F3")]
    public Texture2D[] BlueNoise64
    {
        [Token(Token = "0x6001847")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001847 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blueNoise64;
        }
    }

    [Token(Token = "0x170008F4")]
    public bool FastMode
    {
        [Token(Token = "0x6001848")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get
        {
            // Reimplemented token=0x06001848 nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._fastMode;
        }
    }

    [Token(Token = "0x170008F5")]
    public bool KeepAlpha
    {
        [Token(Token = "0x6001849")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        get
        {
            // Reimplemented token=0x06001849 nativeRVA=0xD45950.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._keepAlpha;
        }
    }

    [Token(Token = "0x170008F6")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600184A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600184A nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170008F7")]
    public Shader Shader
    {
        [Token(Token = "0x600184B")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600184B nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x600184C")]
    [Address(RVA = "0x4A75AA0", Offset = "0x4A744A0", VA = "0x184A75AA0", Slot = "4")]
    public override IAntialiasing Create(FeatureContext context)
    {
        // Reimplemented token=0x0600184C; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        return new FastApproximateAntialiasing(this, context);
    }

    [Token(Token = "0x600184D")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public FastApproximateAntialiasingSettings()
    {
        // Reimplemented token=0x0600184D; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
    }
}
