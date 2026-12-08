// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001A4")]
[CreateAssetMenu(menuName = "RenderStack/Features/PbrSky")]
public class PbrSkyProfile : FeatureProfile<PbrSky>
{
    [Token(Token = "0x4000CA0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000CA1")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private Cycle _cycle;

    [Token(Token = "0x4000CA2")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private Mesh _quad;

    [Token(Token = "0x4000CA3")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Mesh _sphereHigh;

    [Token(Token = "0x4000CA4")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Mesh _icosphereHigh;

    [Token(Token = "0x4000CA5")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Material _spaceMaterial;

    [Token(Token = "0x4000CA6")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Material _atmosphereMaterial;

    [Token(Token = "0x4000CA7")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Material _sunMaterial;

    [Token(Token = "0x4000CA8")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Material _moonMaterial;

    [Token(Token = "0x4000CA9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Planet _planet;

    [Token(Token = "0x4000CAA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SunParameters _sun;

    [Token(Token = "0x4000CAB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private MoonParameters _moon;

    [Token(Token = "0x4000CAC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private StarParameters _stars;

    [Token(Token = "0x4000CAD")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DayParameters _dayParameters;

    [Token(Token = "0x4000CAE")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private NightParameters _nightParameters;

    [Token(Token = "0x4000CAF")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private HarmonicsParameters _harmonicsParameters;

    [Token(Token = "0x170004D7")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000B78")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B78 token=0x6000B78 RVA=0x710A10"); }
    }

    [Token(Token = "0x170004D8")]
    public Cycle Cycle
    {
        [Token(Token = "0x6000B79")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B79 token=0x6000B79 RVA=0xCE8870"); }
    }

    [Token(Token = "0x170004D9")]
    public Mesh Quad
    {
        [Token(Token = "0x6000B7A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7A token=0x6000B7A RVA=0x72C150"); }
    }

    [Token(Token = "0x170004DA")]
    public Mesh SphereHigh
    {
        [Token(Token = "0x6000B7B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7B token=0x6000B7B RVA=0x7397A0"); }
    }

    [Token(Token = "0x170004DB")]
    public Mesh IcosphereHigh
    {
        [Token(Token = "0x6000B7C")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7C token=0x6000B7C RVA=0x718780"); }
    }

    [Token(Token = "0x170004DC")]
    public Material SpaceMaterial
    {
        [Token(Token = "0x6000B7D")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7D token=0x6000B7D RVA=0x7226E0"); }
    }

    [Token(Token = "0x170004DD")]
    public Material AtmosphereMaterial
    {
        [Token(Token = "0x6000B7E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7E token=0x6000B7E RVA=0x722750"); }
    }

    [Token(Token = "0x170004DE")]
    public Material SunMaterial
    {
        [Token(Token = "0x6000B7F")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7F token=0x6000B7F RVA=0x7227C0"); }
    }

    [Token(Token = "0x170004DF")]
    public Material MoonMaterial
    {
        [Token(Token = "0x6000B80")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B80 token=0x6000B80 RVA=0x722830"); }
    }

    [Token(Token = "0x170004E0")]
    public Planet Planet
    {
        [Token(Token = "0x6000B81")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B81 token=0x6000B81 RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x170004E1")]
    public SunParameters Sun
    {
        [Token(Token = "0x6000B82")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B82 token=0x6000B82 RVA=0x722900"); }
    }

    [Token(Token = "0x170004E2")]
    public MoonParameters Moon
    {
        [Token(Token = "0x6000B83")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B83 token=0x6000B83 RVA=0x702D60"); }
    }

    [Token(Token = "0x170004E3")]
    public StarParameters Stars
    {
        [Token(Token = "0x6000B84")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B84 token=0x6000B84 RVA=0x7229D0"); }
    }

    [Token(Token = "0x170004E4")]
    public DayParameters DayParameters
    {
        [Token(Token = "0x6000B85")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B85 token=0x6000B85 RVA=0x702D30"); }
    }

    [Token(Token = "0x170004E5")]
    public NightParameters NightParameters
    {
        [Token(Token = "0x6000B86")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B86 token=0x6000B86 RVA=0x702D40"); }
    }

    [Token(Token = "0x170004E6")]
    public HarmonicsParameters HarmonicsParameters
    {
        [Token(Token = "0x6000B87")]
        [Address(RVA = "0x4B113F0", Offset = "0x4B0FDF0", VA = "0x184B113F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B87 token=0x6000B87 RVA=0x4B113F0"); }
    }

    [Token(Token = "0x6000B88")]
    [Address(RVA = "0x4B11490", Offset = "0x4B0FE90", VA = "0x184B11490", Slot = "5")]
    protected override PbrSky CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B88 token=0x6000B88 RVA=0x4B11490");
    }

    [Token(Token = "0x6000B89")]
    [Address(RVA = "0x4B114F0", Offset = "0x4B0FEF0", VA = "0x184B114F0")]
    public PbrSkyProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B89 token=0x6000B89 RVA=0x4B114F0");
    }
}
