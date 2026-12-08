// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.HbaoStructure;

[Token(Token = "0x2000273")]
public class HbaoFeature : IHbaoFeature, IFeature
{
    [Token(Token = "0x2000274")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40010BB")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<HbaoSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40010B7")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeValue<HbaoSettings> _value;

    [Token(Token = "0x40010B8")]
    [FieldOffset(Offset = "0x18")]
    private QualityPreset _qualityPreset;

    [Token(Token = "0x40010B9")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly HbaoProfile Profile__BackingField;

    [Token(Token = "0x40010BA")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<QualityPreset> m_QualityChanged;

    [Token(Token = "0x17000690")]
    public HbaoProfile Profile
    {
        [Token(Token = "0x6001084")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001084 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000691")]
    public VolumeValue<HbaoSettings> VolumeValue
    {
        [Token(Token = "0x6001085")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x06001085 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000692")]
    public QualityPreset QualityPreset
    {
        [Token(Token = "0x6001086")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06001086 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._qualityPreset;
        }
        [Token(Token = "0x6001087")]
        [Address(RVA = "0x4B57AE0", Offset = "0x4B564E0", VA = "0x184B57AE0", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001087 token=0x6001087 RVA=0x4B57AE0"); }
    }

    [Token(Token = "0x1400001B")]
    public event Action<QualityPreset> QualityChanged
    {
        [Token(Token = "0x6001088")]
        [Address(RVA = "0x4B57BE0", Offset = "0x4B565E0", VA = "0x184B57BE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001088 token=0x6001088 RVA=0x4B57BE0"); }
        [Token(Token = "0x6001089")]
        [Address(RVA = "0x4B57CF0", Offset = "0x4B566F0", VA = "0x184B57CF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001089 token=0x6001089 RVA=0x4B57CF0"); }
    }

    [Token(Token = "0x600108A")]
    [Address(RVA = "0x4B57E00", Offset = "0x4B56800", VA = "0x184B57E00")]
    public HbaoFeature(HbaoProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108A token=0x600108A RVA=0x4B57E00");
    }

    [Token(Token = "0x600108B")]
    [Address(RVA = "0x4B583A0", Offset = "0x4B56DA0", VA = "0x184B583A0", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108B token=0x600108B RVA=0x4B583A0");
    }

    [Token(Token = "0x600108C")]
    [Address(RVA = "0x4B584F0", Offset = "0x4B56EF0", VA = "0x184B584F0", Slot = "7")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108C token=0x600108C RVA=0x4B584F0");
    }

    [Token(Token = "0x600108D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108D token=0x600108D RVA=0x6C2000");
    }

    [Token(Token = "0x600108E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108E token=0x600108E RVA=0x6C2000");
    }
}
