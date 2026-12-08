// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B1")]
public class ColorCorrection : IImageEffect
{
    [Token(Token = "0x20000B2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000597")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x400057F")]
    private const string NONE_MODE = "None";

    [Token(Token = "0x4000580")]
    private const string CURVES_MODE = "Curves";

    [Token(Token = "0x4000581")]
    private const string LUT_MODE = "LUT";

    [Token(Token = "0x4000582")]
    private const int CURVE_SIZE = 256;

    [Token(Token = "0x4000583")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorCorrectionTexId;

    [Token(Token = "0x4000584")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int UseAdjustmentsId;

    [Token(Token = "0x4000585")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int AdjustmentsId;

    [Token(Token = "0x4000586")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int UseColorGradingId;

    [Token(Token = "0x4000587")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int UseWhiteBalanceId;

    [Token(Token = "0x4000588")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int UseWheelsId;

    [Token(Token = "0x4000589")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int ColorBalanceId;

    [Token(Token = "0x400058A")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int HueShiftId;

    [Token(Token = "0x400058B")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int ColorFilterId;

    [Token(Token = "0x400058C")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int LiftId;

    [Token(Token = "0x400058D")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int InvGammaId;

    [Token(Token = "0x400058E")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int GainId;

    [Token(Token = "0x400058F")]
    [FieldOffset(Offset = "0x10")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000590")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000591")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ColorCorrectionSettings> _value;

    [Token(Token = "0x4000592")]
    [FieldOffset(Offset = "0x28")]
    private RgbCurves _curves;

    [Token(Token = "0x4000593")]
    [FieldOffset(Offset = "0x40")]
    private Texture2D _curvesTexture;

    [Token(Token = "0x4000594")]
    [FieldOffset(Offset = "0x48")]
    private Color[] _curvePixels;

    [Token(Token = "0x4000595")]
    [FieldOffset(Offset = "0x50")]
    private bool _curvesDirty;

    [Token(Token = "0x4000596")]
    [FieldOffset(Offset = "0x51")]
    private bool _currentDirty;

    [Token(Token = "0x17000217")]
    public VolumeValue<ColorCorrectionSettings> VolumeValue
    {
        [Token(Token = "0x60004DA")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060004DA nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000218")]
    public bool IsEnabled
    {
        [Token(Token = "0x60004DB")]
        [Address(RVA = "0x4AA28F0", Offset = "0x4AA12F0", VA = "0x184AA28F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DB token=0x60004DB RVA=0x4AA28F0"); }
        [Token(Token = "0x60004DC")]
        [Address(RVA = "0x4AA2940", Offset = "0x4AA1340", VA = "0x184AA2940", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DC token=0x60004DC RVA=0x4AA2940"); }
    }

    [Token(Token = "0x17000219")]
    public ECorrectionMode Mode
    {
        [Token(Token = "0x60004DD")]
        [Address(RVA = "0x4AA2BC0", Offset = "0x4AA15C0", VA = "0x184AA2BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DD token=0x60004DD RVA=0x4AA2BC0"); }
    }

    [Token(Token = "0x1700021A")]
    public Texture2D LutTexture
    {
        [Token(Token = "0x60004DE")]
        [Address(RVA = "0x4AA2C10", Offset = "0x4AA1610", VA = "0x184AA2C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DE token=0x60004DE RVA=0x4AA2C10"); }
    }

    [Token(Token = "0x1700021B")]
    public RgbCurves Curves
    {
        [Token(Token = "0x60004DF")]
        [Address(RVA = "0x4AA2C60", Offset = "0x4AA1660", VA = "0x184AA2C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DF token=0x60004DF RVA=0x4AA2C60"); }
    }

    [Token(Token = "0x60004E0")]
    [Address(RVA = "0x4AA2CD0", Offset = "0x4AA16D0", VA = "0x184AA2CD0")]
    public ColorCorrection(ImageEffectContext context, ColorCorrectionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E0 token=0x60004E0 RVA=0x4AA2CD0");
    }

    [Token(Token = "0x60004E1")]
    [Address(RVA = "0x4AA3820", Offset = "0x4AA2220", VA = "0x184AA3820", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E1 token=0x60004E1 RVA=0x4AA3820");
    }

    [Token(Token = "0x60004E2")]
    [Address(RVA = "0x4AA49D0", Offset = "0x4AA33D0", VA = "0x184AA49D0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E2 token=0x60004E2 RVA=0x4AA49D0");
    }

    [Token(Token = "0x60004E3")]
    [Address(RVA = "0x4AA4B90", Offset = "0x4AA3590", VA = "0x184AA4B90")]
    private void EnableColorCorrectionCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E3 token=0x60004E3 RVA=0x4AA4B90");
    }

    [Token(Token = "0x60004E4")]
    [Address(RVA = "0x4AA4CA0", Offset = "0x4AA36A0", VA = "0x184AA4CA0")]
    private void ApplyCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E4 token=0x60004E4 RVA=0x4AA4CA0");
    }

    [Token(Token = "0x60004E5")]
    [Address(RVA = "0x24667C0", Offset = "0x24651C0", VA = "0x1824667C0")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E5 token=0x60004E5 RVA=0x24667C0");
    }

    [Token(Token = "0x60004E6")]
    [Address(RVA = "0x4AA4DA0", Offset = "0x4AA37A0", VA = "0x184AA4DA0")]
    private void EnableColorCorrectionLut(Texture2D lut)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E6 token=0x60004E6 RVA=0x4AA4DA0");
    }

    [Token(Token = "0x60004E7")]
    [Address(RVA = "0x4AA4EA0", Offset = "0x4AA38A0", VA = "0x184AA4EA0")]
    private void DisableColorCorrection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E7 token=0x60004E7 RVA=0x4AA4EA0");
    }

    [Token(Token = "0x60004E8")]
    [Address(RVA = "0x4AA4F40", Offset = "0x4AA3940", VA = "0x184AA4F40")]
    private void UpdateCurveTextureIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E8 token=0x60004E8 RVA=0x4AA4F40");
    }

    [Token(Token = "0x60004E9")]
    [Address(RVA = "0x4AA54A0", Offset = "0x4AA3EA0", VA = "0x184AA54A0")]
    static ColorCorrection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E9 token=0x60004E9 RVA=0x4AA54A0");
    }
}
