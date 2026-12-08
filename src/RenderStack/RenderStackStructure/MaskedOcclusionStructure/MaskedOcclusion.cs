// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.MaskedOcclusionStructure;

[Token(Token = "0x20001B8")]
public class MaskedOcclusion : IMaskedOcclusion, IFeature
{
    [Token(Token = "0x20001B9")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000D3B")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<MaskedOcclusionSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000D39")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeValue<MaskedOcclusionSettings> _value;

    [Token(Token = "0x4000D3A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly MaskedOcclusionProfile Profile__BackingField;

    [Token(Token = "0x17000536")]
    public MaskedOcclusionProfile Profile
    {
        [Token(Token = "0x6000C54")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C54 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000537")]
    public VolumeValue<MaskedOcclusionSettings> VolumeValue
    {
        [Token(Token = "0x6000C55")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000C55 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x6000C56")]
    [Address(RVA = "0x4B1C6C0", Offset = "0x4B1B0C0", VA = "0x184B1C6C0")]
    public MaskedOcclusion(MaskedOcclusionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C56 token=0x6000C56 RVA=0x4B1C6C0");
    }

    [Token(Token = "0x6000C57")]
    [Address(RVA = "0x4B1CB20", Offset = "0x4B1B520", VA = "0x184B1CB20", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C57 token=0x6000C57 RVA=0x4B1CB20");
    }

    [Token(Token = "0x6000C58")]
    [Address(RVA = "0x4B1CC20", Offset = "0x4B1B620", VA = "0x184B1CC20", Slot = "5")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C58 token=0x6000C58 RVA=0x4B1CC20");
    }

    [Token(Token = "0x6000C59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C59 token=0x6000C59 RVA=0x6C2000");
    }

    [Token(Token = "0x6000C5A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5A token=0x6000C5A RVA=0x6C2000");
    }
}
