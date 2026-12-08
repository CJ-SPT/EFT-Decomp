// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace ImageEffects.ColorCorrectionLutStructure;

[Token(Token = "0x2000005")]
public class ColorCorrectionLut : IImageEffect
{
    [Token(Token = "0x2000006")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400000A")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionLutSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int LutScaleId;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int LutOffsetId;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int LutTexId;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int LutAmountId;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int GammaId;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture3D _lookupTexture3D;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ColorCorrectionLutSettings> _value;

    [Token(Token = "0x17000001")]
    public VolumeValue<ColorCorrectionLutSettings> VolumeValue
    {
        [Token(Token = "0x6000004")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000004 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000002")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x49ED3E0", Offset = "0x49EBDE0", VA = "0x1849ED3E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x49ED3E0"); }
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x49ED430", Offset = "0x49EBE30", VA = "0x1849ED430", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x49ED430"); }
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x49ED580", Offset = "0x49EBF80", VA = "0x1849ED580")]
    public ColorCorrectionLut(ColorCorrectionLutProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x49ED580");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x49EDB20", Offset = "0x49EC520", VA = "0x1849EDB20", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x49EDB20");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x49EDC60", Offset = "0x49EC660", VA = "0x1849EDC60", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x49EDC60");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x49EDED0", Offset = "0x49EC8D0", VA = "0x1849EDED0")]
    private static Texture3D Convert(Texture2D temp2DTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x49EDED0");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x49EE2A0", Offset = "0x49ECCA0", VA = "0x1849EE2A0")]
    private static bool ValidDimensions(Texture2D tex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x49EE2A0");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x49EE3E0", Offset = "0x49ECDE0", VA = "0x1849EE3E0")]
    static ColorCorrectionLut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x49EE3E0");
    }
}
