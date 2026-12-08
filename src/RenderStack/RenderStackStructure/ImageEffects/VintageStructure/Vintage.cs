// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VintageStructure;

[Token(Token = "0x200002A")]
public class Vintage : IImageEffect
{
    [Token(Token = "0x200002B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40000FD")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<VintageSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40000F9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int LookupTexId;

    [Token(Token = "0x40000FA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AmountId;

    [Token(Token = "0x40000FB")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x40000FC")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<VintageSettings> _value;

    [Token(Token = "0x1700005C")]
    public VolumeValue<VintageSettings> VolumeValue
    {
        [Token(Token = "0x60000E5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060000E5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700005D")]
    public bool IsEnabled
    {
        [Token(Token = "0x60000E6")]
        [Address(RVA = "0x49FD710", Offset = "0x49FC110", VA = "0x1849FD710", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E6 token=0x60000E6 RVA=0x49FD710"); }
        [Token(Token = "0x60000E7")]
        [Address(RVA = "0x49FD760", Offset = "0x49FC160", VA = "0x1849FD760", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E7 token=0x60000E7 RVA=0x49FD760"); }
    }

    [Token(Token = "0x1700005E")]
    public Texture2D LookupTexture
    {
        [Token(Token = "0x60000E8")]
        [Address(RVA = "0x49FD910", Offset = "0x49FC310", VA = "0x1849FD910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E8 token=0x60000E8 RVA=0x49FD910"); }
    }

    [Token(Token = "0x60000E9")]
    [Address(RVA = "0x49FD960", Offset = "0x49FC360", VA = "0x1849FD960")]
    public Vintage(ImageEffectContext context, VintageProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E9 token=0x60000E9 RVA=0x49FD960");
    }

    [Token(Token = "0x60000EA")]
    [Address(RVA = "0x49FDF10", Offset = "0x49FC910", VA = "0x1849FDF10", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EA token=0x60000EA RVA=0x49FDF10");
    }

    [Token(Token = "0x60000EB")]
    [Address(RVA = "0x49FE040", Offset = "0x49FCA40", VA = "0x1849FE040", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EB token=0x60000EB RVA=0x49FE040");
    }

    [Token(Token = "0x60000EC")]
    [Address(RVA = "0x49FE1F0", Offset = "0x49FCBF0", VA = "0x1849FE1F0")]
    static Vintage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EC token=0x60000EC RVA=0x49FE1F0");
    }
}
