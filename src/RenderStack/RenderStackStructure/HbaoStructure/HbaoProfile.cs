// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Token(Token = "0x2000275")]
[CreateAssetMenu(menuName = "RenderStack/Features/HBAO")]
public class HbaoProfile : FeatureProfile<HbaoFeature>
{
    [Token(Token = "0x40010BC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _enabled;

    [Token(Token = "0x40010BD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40010BE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40010BF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private GeneralSettings m_GeneralSettings;

    [Token(Token = "0x40010C0")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AOSettings m_AOSettings;

    [Token(Token = "0x40010C1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ColorBleedingSettings m_ColorBleedingSettings;

    [Token(Token = "0x40010C2")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private BlurSettings m_BlurSettings;

    [Token(Token = "0x40010C3")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private QualitySettings<Settings, QualityPreset> _qualitySettings;

    [Token(Token = "0x17000693")]
    public bool Enabled
    {
        [Token(Token = "0x600108F")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600108F nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000694")]
    public Shader Shader
    {
        [Token(Token = "0x6001090")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001090 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000695")]
    public GeneralSettings generalSettings
    {
        [Token(Token = "0x6001091")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001091 token=0x6001091 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000696")]
    public AOSettings aoSettings
    {
        [Token(Token = "0x6001092")]
        [Address(RVA = "0x4B58560", Offset = "0x4B56F60", VA = "0x184B58560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001092 token=0x6001092 RVA=0x4B58560"); }
    }

    [Token(Token = "0x17000697")]
    public ColorBleedingSettings colorBleedingSettings
    {
        [Token(Token = "0x6001093")]
        [Address(RVA = "0x4B58580", Offset = "0x4B56F80", VA = "0x184B58580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001093 token=0x6001093 RVA=0x4B58580"); }
    }

    [Token(Token = "0x17000698")]
    public BlurSettings blurSettings
    {
        [Token(Token = "0x6001094")]
        [Address(RVA = "0x1927570", Offset = "0x1925F70", VA = "0x181927570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001094 token=0x6001094 RVA=0x1927570"); }
    }

    [Token(Token = "0x17000699")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001095")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001095 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x1700069A")]
    public QualitySettings<Settings, QualityPreset> QualitySettings
    {
        [Token(Token = "0x6001096")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06001096 nativeRVA=0x702D30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._qualitySettings;
        }
    }

    [Token(Token = "0x6001097")]
    [Address(RVA = "0x4B585A0", Offset = "0x4B56FA0", VA = "0x184B585A0", Slot = "5")]
    protected override HbaoFeature CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001097 token=0x6001097 RVA=0x4B585A0");
    }

    [Token(Token = "0x6001098")]
    [Address(RVA = "0x4B58600", Offset = "0x4B57000", VA = "0x184B58600")]
    public HbaoProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001098 token=0x6001098 RVA=0x4B58600");
    }
}
