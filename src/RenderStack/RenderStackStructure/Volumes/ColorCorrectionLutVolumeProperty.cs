// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using ImageEffects.ColorCorrectionLutStructure;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000205")]
[RenderStackVolumePropertyMenu("Post Processing/Color Correction LUT")]
public sealed class ColorCorrectionLutVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000206")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000ED3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000ED4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ColorCorrectionLut, VolumeValue<ColorCorrectionLutSettings>> _003C_003E9__10_0;

        [Token(Token = "0x6000E56")]
        [Address(RVA = "0x4B3B400", Offset = "0x4B39E00", VA = "0x184B3B400")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E56 token=0x6000E56 RVA=0x4B3B400");
        }

        [Token(Token = "0x6000E57")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E57 token=0x6000E57 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E58")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<ColorCorrectionLutSettings> _003CBind_003Eb__10_0(ColorCorrectionLut effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E58 token=0x6000E58 RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000ED0")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000ED1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _gammaExponent;

    [Token(Token = "0x4000ED2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _lutAmount;

    [Token(Token = "0x170005F7")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E4F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E4F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005F8")]
    public VolumeFloat GammaExponent
    {
        [Token(Token = "0x6000E50")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E50 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gammaExponent;
        }
    }

    [Token(Token = "0x170005F9")]
    public VolumeFloat LutAmount
    {
        [Token(Token = "0x6000E51")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E51 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lutAmount;
        }
    }

    [Token(Token = "0x6000E52")]
    [Address(RVA = "0x4B3AD80", Offset = "0x4B39780", VA = "0x184B3AD80", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E52 token=0x6000E52 RVA=0x4B3AD80");
    }

    [Token(Token = "0x6000E53")]
    [Address(RVA = "0x4B3AEB0", Offset = "0x4B398B0", VA = "0x184B3AEB0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E53 token=0x6000E53 RVA=0x4B3AEB0");
    }

    [Token(Token = "0x6000E54")]
    [Address(RVA = "0x4B3B160", Offset = "0x4B39B60", VA = "0x184B3B160")]
    private void Resolve(VolumePropertyState state, ref ColorCorrectionLutSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E54 token=0x6000E54 RVA=0x4B3B160");
    }

    [Token(Token = "0x6000E55")]
    [Address(RVA = "0x4B3B210", Offset = "0x4B39C10", VA = "0x184B3B210")]
    public ColorCorrectionLutVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E55 token=0x6000E55 RVA=0x4B3B210");
    }
}
