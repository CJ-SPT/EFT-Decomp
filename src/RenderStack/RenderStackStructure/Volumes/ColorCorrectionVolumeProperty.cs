// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000207")]
[RenderStackVolumePropertyMenu("Post Processing/Color Correction")]
public sealed class ColorCorrectionVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000208")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EE7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EE8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ColorCorrection, VolumeValue<ColorCorrectionSettings>> _003C_003E9__49_0;

        [Token(Token = "0x6000E6C")]
        [Address(RVA = "0x4B3C890", Offset = "0x4B3B290", VA = "0x184B3C890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6C token=0x6000E6C RVA=0x4B3C890");
        }

        [Token(Token = "0x6000E6D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6D token=0x6000E6D RVA=0x6C2000");
        }

        [Token(Token = "0x6000E6E")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<ColorCorrectionSettings> _003CBind_003Eb__49_0(ColorCorrection effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6E token=0x6000E6E RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000ED5")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000ED6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    private VolumeChoice<ECorrectionMode> _mode;

    [Token(Token = "0x4000ED7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [InspectorName("LUT")]
    private VolumeChoice<Texture2D> _lut;

    [Token(Token = "0x4000ED8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    private VolumeChoice<RgbCurves> _curves;

    [Token(Token = "0x4000ED9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(-1f, 1f)]
    [Tooltip("Brightness offset.")]
    private VolumeFloat _brightness;

    [Token(Token = "0x4000EDA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 2f)]
    private VolumeFloat _contrast;

    [Token(Token = "0x4000EDB")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.1f, 5f)]
    [Tooltip("Midtone response.")]
    private VolumeFloat _gamma;

    [Token(Token = "0x4000EDC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 2f)]
    private VolumeFloat _saturation;

    [Token(Token = "0x4000EDD")]
    [FieldOffset(Offset = "0x58")]
    [Header("White Balance")]
    [SerializeReference]
    [RenderStackVolumeParameter(-100f, 100f)]
    private VolumeFloat _temperature;

    [Token(Token = "0x4000EDE")]
    [FieldOffset(Offset = "0x60")]
    [SerializeReference]
    [RenderStackVolumeParameter(-100f, 100f)]
    private VolumeFloat _tint;

    [Token(Token = "0x4000EDF")]
    [FieldOffset(Offset = "0x68")]
    [Header("Tone")]
    [SerializeReference]
    [RenderStackVolumeParameter(-180f, 180f)]
    private VolumeFloat _hueShift;

    [Token(Token = "0x4000EE0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    private VolumeColor _colorFilter;

    [Token(Token = "0x4000EE1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeReference]
    [RenderStackVolumeParameter(ColorWheel = true)]
    [Tooltip("Shadows: RGB shifts the tint, W changes brightness. Zero is neutral.")]
    private VolumeVector4 _lift;

    [Token(Token = "0x4000EE2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeReference]
    [RenderStackVolumeParameter(ColorWheel = true)]
    [InspectorName("Gamma Wheel")]
    [Tooltip("Midtones: RGB shifts the tint, W changes brightness. Zero is neutral.")]
    private VolumeVector4 _gammaWheel;

    [Token(Token = "0x4000EE3")]
    [FieldOffset(Offset = "0x88")]
    [SerializeReference]
    [RenderStackVolumeParameter(ColorWheel = true)]
    [Tooltip("Highlights: RGB shifts the tint, W changes brightness. Zero is neutral.")]
    private VolumeVector4 _gain;

    [Token(Token = "0x4000EE4")]
    public const string LiftPropertyName = "_lift";

    [Token(Token = "0x4000EE5")]
    public const string GammaWheelPropertyName = "_gammaWheel";

    [Token(Token = "0x4000EE6")]
    public const string GainPropertyName = "_gain";

    [Token(Token = "0x170005FA")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E59")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E59 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005FB")]
    public VolumeChoice<ECorrectionMode> Mode
    {
        [Token(Token = "0x6000E5A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E5A nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x170005FC")]
    public VolumeChoice<Texture2D> Lut
    {
        [Token(Token = "0x6000E5B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E5B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lut;
        }
    }

    [Token(Token = "0x170005FD")]
    public VolumeChoice<RgbCurves> Curves
    {
        [Token(Token = "0x6000E5C")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E5C nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._curves;
        }
    }

    [Token(Token = "0x170005FE")]
    public VolumeFloat Brightness
    {
        [Token(Token = "0x6000E5D")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000E5D nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x170005FF")]
    public VolumeFloat Contrast
    {
        [Token(Token = "0x6000E5E")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000E5E nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._contrast;
        }
    }

    [Token(Token = "0x17000600")]
    public VolumeFloat Gamma
    {
        [Token(Token = "0x6000E5F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000E5F nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gamma;
        }
    }

    [Token(Token = "0x17000601")]
    public VolumeFloat Saturation
    {
        [Token(Token = "0x6000E60")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000E60 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x17000602")]
    public VolumeFloat Temperature
    {
        [Token(Token = "0x6000E61")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000E61 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._temperature;
        }
    }

    [Token(Token = "0x17000603")]
    public VolumeFloat Tint
    {
        [Token(Token = "0x6000E62")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000E62 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tint;
        }
    }

    [Token(Token = "0x17000604")]
    public VolumeFloat HueShift
    {
        [Token(Token = "0x6000E63")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000E63 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hueShift;
        }
    }

    [Token(Token = "0x17000605")]
    public VolumeColor ColorFilter
    {
        [Token(Token = "0x6000E64")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06000E64 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorFilter;
        }
    }

    [Token(Token = "0x17000606")]
    public VolumeVector4 Lift
    {
        [Token(Token = "0x6000E65")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06000E65 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lift;
        }
    }

    [Token(Token = "0x17000607")]
    public VolumeVector4 GammaWheel
    {
        [Token(Token = "0x6000E66")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06000E66 nativeRVA=0x702D60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gammaWheel;
        }
    }

    [Token(Token = "0x17000608")]
    public VolumeVector4 Gain
    {
        [Token(Token = "0x6000E67")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06000E67 nativeRVA=0x7229D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gain;
        }
    }

    [Token(Token = "0x6000E68")]
    [Address(RVA = "0x4B3B4A0", Offset = "0x4B39EA0", VA = "0x184B3B4A0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E68 token=0x6000E68 RVA=0x4B3B4A0");
    }

    [Token(Token = "0x6000E69")]
    [Address(RVA = "0x4B3B8E0", Offset = "0x4B3A2E0", VA = "0x184B3B8E0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E69 token=0x6000E69 RVA=0x4B3B8E0");
    }

    [Token(Token = "0x6000E6A")]
    [Address(RVA = "0x4B3BB90", Offset = "0x4B3A590", VA = "0x184B3BB90")]
    private void Resolve(VolumePropertyState state, ref ColorCorrectionSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6A token=0x6000E6A RVA=0x4B3BB90");
    }

    [Token(Token = "0x6000E6B")]
    [Address(RVA = "0x4B3BEC0", Offset = "0x4B3A8C0", VA = "0x184B3BEC0")]
    public ColorCorrectionVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6B token=0x6000E6B RVA=0x4B3BEC0");
    }
}
