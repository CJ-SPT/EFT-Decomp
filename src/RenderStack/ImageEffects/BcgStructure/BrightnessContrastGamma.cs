// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace ImageEffects.BcgStructure;

[Token(Token = "0x200000D")]
public class BrightnessContrastGamma : IImageEffect
{
    [Token(Token = "0x200000E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400002B")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<BrightnessContrastGammaSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BcgId;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CoeffsId;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x10")]
    private readonly BrightnessContrastGammaProfile _profile;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<BrightnessContrastGammaSettings> _value;

    [Token(Token = "0x1700000F")]
    public VolumeValue<BrightnessContrastGammaSettings> VolumeValue
    {
        [Token(Token = "0x6000029")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000029 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000010")]
    public bool IsEnabled
    {
        [Token(Token = "0x600002A")]
        [Address(RVA = "0x49EFC10", Offset = "0x49EE610", VA = "0x1849EFC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x49EFC10"); }
        [Token(Token = "0x600002B")]
        [Address(RVA = "0x49EFC60", Offset = "0x49EE660", VA = "0x1849EFC60", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x49EFC60"); }
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x49EFDD0", Offset = "0x49EE7D0", VA = "0x1849EFDD0")]
    public BrightnessContrastGamma(ImageEffectContext context, BrightnessContrastGammaProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x49EFDD0");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x49F02B0", Offset = "0x49EECB0", VA = "0x1849F02B0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x49F02B0");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x49F03E0", Offset = "0x49EEDE0", VA = "0x1849F03E0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x49F03E0");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x49F05E0", Offset = "0x49EEFE0", VA = "0x1849F05E0")]
    static BrightnessContrastGamma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x49F05E0");
    }
}
