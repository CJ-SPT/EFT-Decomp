// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using ImageEffects.ColorCorrectionCurvesStructure;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000203")]
[RenderStackVolumePropertyMenu("Post Processing/Color Curves (Legacy)")]
public sealed class LegacyColorCurvesVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000204")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000ECE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000ECF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ColorCorrectionCurves, VolumeValue<ColorCorrectionCurvesSettings>> _003C_003E9__10_0;

        [Token(Token = "0x6000E4C")]
        [Address(RVA = "0x4B3ACE0", Offset = "0x4B396E0", VA = "0x184B3ACE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E4C token=0x6000E4C RVA=0x4B3ACE0");
        }

        [Token(Token = "0x6000E4D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E4D token=0x6000E4D RVA=0x6C2000");
        }

        [Token(Token = "0x6000E4E")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal VolumeValue<ColorCorrectionCurvesSettings> _003CBind_003Eb__10_0(ColorCorrectionCurves effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E4E token=0x6000E4E RVA=0x9C74B0");
        }
    }

    [Token(Token = "0x4000ECB")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000ECC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    private VolumeChoice<RgbCurves> _curves;

    [Token(Token = "0x4000ECD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 2f)]
    private VolumeFloat _saturation;

    [Token(Token = "0x170005F4")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E45")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E45 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005F5")]
    public VolumeChoice<RgbCurves> Curves
    {
        [Token(Token = "0x6000E46")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E46 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._curves;
        }
    }

    [Token(Token = "0x170005F6")]
    public VolumeFloat Saturation
    {
        [Token(Token = "0x6000E47")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E47 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x6000E48")]
    [Address(RVA = "0x4B3A560", Offset = "0x4B38F60", VA = "0x184B3A560", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E48 token=0x6000E48 RVA=0x4B3A560");
    }

    [Token(Token = "0x6000E49")]
    [Address(RVA = "0x4B3A690", Offset = "0x4B39090", VA = "0x184B3A690", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E49 token=0x6000E49 RVA=0x4B3A690");
    }

    [Token(Token = "0x6000E4A")]
    [Address(RVA = "0x4B3A940", Offset = "0x4B39340", VA = "0x184B3A940")]
    private void Resolve(VolumePropertyState state, ref ColorCorrectionCurvesSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E4A token=0x6000E4A RVA=0x4B3A940");
    }

    [Token(Token = "0x6000E4B")]
    [Address(RVA = "0x4B3AA70", Offset = "0x4B39470", VA = "0x184B3AA70")]
    public LegacyColorCurvesVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E4B token=0x6000E4B RVA=0x4B3AA70");
    }
}
