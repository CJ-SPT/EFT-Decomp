// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.DLSS;

[Token(Token = "0x200038E")]
[CreateAssetMenu(menuName = "RenderStack/Upscalers/DLSS")]
public class DlssProfile : UpscalerSettings
{
    [Token(Token = "0x400180A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _copyShader;

    [Token(Token = "0x400180B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x400180C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _jitterSpread;

    [Token(Token = "0x400180D")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Quality _quality;

    [Token(Token = "0x170008DD")]
    public Shader CopyShader
    {
        [Token(Token = "0x60017FC")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FC token=0x60017FC RVA=0x710A10"); }
    }

    [Token(Token = "0x170008DE")]
    public Quality Quality
    {
        [Token(Token = "0x60017FD")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FD token=0x60017FD RVA=0x70EAD0"); }
    }

    [Token(Token = "0x170008DF")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017FE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FE token=0x60017FE RVA=0x7246A0"); }
    }

    [Token(Token = "0x170008E0")]
    public float JitterSpread
    {
        [Token(Token = "0x60017FF")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FF token=0x60017FF RVA=0x8AF510"); }
    }

    [Token(Token = "0x6001800")]
    [Address(RVA = "0x4A6F4A0", Offset = "0x4A6DEA0", VA = "0x184A6F4A0", Slot = "4")]
    public override bool IsSupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001800 token=0x6001800 RVA=0x4A6F4A0");
    }

    [Token(Token = "0x6001801")]
    [Address(RVA = "0x4A6F4B0", Offset = "0x4A6DEB0", VA = "0x184A6F4B0", Slot = "5")]
    public override IUpscaler Create(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001801 token=0x6001801 RVA=0x4A6F4B0");
    }

    [Token(Token = "0x6001802")]
    [Address(RVA = "0x4A6F520", Offset = "0x4A6DF20", VA = "0x184A6F520")]
    public DlssProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001802 token=0x6001802 RVA=0x4A6F520");
    }
}
