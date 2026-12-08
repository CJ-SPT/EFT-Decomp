// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Attributes;

namespace RenderStackStructure.ScatteringStructure;

[Token(Token = "0x200016F")]
public class Scattering : IScattering, IFeature
{
    [Token(Token = "0x2000170")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000B4E")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<FogSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000B49")]
    private const float HalfOpacity = 0.6931472f;

    [Token(Token = "0x4000B4A")]
    private const float DefaultVisibility = 400f;

    [Token(Token = "0x4000B4B")]
    private const float DefaultFalloffHeight = 100f;

    [Token(Token = "0x4000B4C")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeValue<FogSettings> _value;

    [Token(Token = "0x4000B4D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ScatteringProfile Profile__BackingField;

    [Token(Token = "0x17000421")]
    public ScatteringProfile Profile
    {
        [Token(Token = "0x60009F5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060009F5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000422")]
    public VolumeValue<FogSettings> VolumeValue
    {
        [Token(Token = "0x60009F6")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x060009F6 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000423")]
    [Observable]
    public float HeightFalloff
    {
        [Token(Token = "0x60009F7")]
        [Address(RVA = "0x4AFAA00", Offset = "0x4AF9400", VA = "0x184AFAA00", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F7 token=0x60009F7 RVA=0x4AFAA00"); }
    }

    [Token(Token = "0x17000424")]
    [Observable]
    public float GlobalDensity
    {
        [Token(Token = "0x60009F8")]
        [Address(RVA = "0x4AFAA60", Offset = "0x4AF9460", VA = "0x184AFAA60", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F8 token=0x60009F8 RVA=0x4AFAA60"); }
    }

    [Token(Token = "0x60009F9")]
    [Address(RVA = "0x4AFAAC0", Offset = "0x4AF94C0", VA = "0x184AFAAC0")]
    public Scattering(ScatteringProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F9 token=0x60009F9 RVA=0x4AFAAC0");
    }

    [Token(Token = "0x60009FA")]
    [Address(RVA = "0x4AFAF00", Offset = "0x4AF9900", VA = "0x184AFAF00", Slot = "7")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FA token=0x60009FA RVA=0x4AFAF00");
    }

    [Token(Token = "0x60009FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FB token=0x60009FB RVA=0x6C2000");
    }

    [Token(Token = "0x60009FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FC token=0x60009FC RVA=0x6C2000");
    }

    [Token(Token = "0x60009FD")]
    [Address(RVA = "0x4AFAF70", Offset = "0x4AF9970", VA = "0x184AFAF70", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009FD token=0x60009FD RVA=0x4AFAF70");
    }
}
