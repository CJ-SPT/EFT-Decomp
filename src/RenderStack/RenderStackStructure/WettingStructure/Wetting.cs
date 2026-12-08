// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.WettingStructure;

[Token(Token = "0x20000D6")]
public class Wetting : IWetting, IFeature
{
    [Token(Token = "0x20000D7")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40006C3")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<WettingSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40006C0")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeValue<WettingSettings> _value;

    [Token(Token = "0x40006C1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool WetOffMaskUsed__BackingField;

    [Token(Token = "0x40006C2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly WettingProfile Profile__BackingField;

    [Token(Token = "0x17000295")]
    public VolumeValue<WettingSettings> VolumeValue
    {
        [Token(Token = "0x60005DB")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x060005DB nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000296")]
    public bool WetOffMaskUsed
    {
        [Token(Token = "0x60005DC")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060005DC nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.WetOffMaskUsed__BackingField;
        }
        [Token(Token = "0x60005DD")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "6")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060005DD nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.WetOffMaskUsed__BackingField = value;
        }
    }

    [Token(Token = "0x17000297")]
    public WettingProfile Profile
    {
        [Token(Token = "0x60005DE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060005DE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x60005DF")]
    [Address(RVA = "0x4AB1070", Offset = "0x4AAFA70", VA = "0x184AB1070")]
    public Wetting(WettingProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DF token=0x60005DF RVA=0x4AB1070");
    }

    [Token(Token = "0x60005E0")]
    [Address(RVA = "0x4AB1410", Offset = "0x4AAFE10", VA = "0x184AB1410", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E0 token=0x60005E0 RVA=0x4AB1410");
    }

    [Token(Token = "0x60005E1")]
    [Address(RVA = "0x4AB1510", Offset = "0x4AAFF10", VA = "0x184AB1510", Slot = "7")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E1 token=0x60005E1 RVA=0x4AB1510");
    }

    [Token(Token = "0x60005E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E2 token=0x60005E2 RVA=0x6C2000");
    }

    [Token(Token = "0x60005E3")]
    [Address(RVA = "0x4AB1580", Offset = "0x4AAFF80", VA = "0x184AB1580", Slot = "10")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E3 token=0x60005E3 RVA=0x4AB1580");
    }
}
