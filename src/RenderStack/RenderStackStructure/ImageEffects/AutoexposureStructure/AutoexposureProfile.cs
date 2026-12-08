// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D3")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Autoexposure")]
public class AutoexposureProfile : ImageEffectProfile<Autoexposure>
{
    [Token(Token = "0x40006B5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _exposurePyramid;

    [Token(Token = "0x40006B6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _composeShader;

    [Token(Token = "0x40006B7")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _exposureSpeed;

    [Token(Token = "0x40006B8")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _exposureMiddleGrey;

    [Token(Token = "0x40006B9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _exposureLowerLimit;

    [Token(Token = "0x40006BA")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _exposureUpperLimit;

    [Token(Token = "0x1700028D")]
    public Shader ExposurePyramid
    {
        [Token(Token = "0x60005CE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CE token=0x60005CE RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700028E")]
    public Shader ComposeShader
    {
        [Token(Token = "0x60005CF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CF token=0x60005CF RVA=0x78C440"); }
    }

    [Token(Token = "0x1700028F")]
    public float ExposureSpeed
    {
        [Token(Token = "0x60005D0")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D0 token=0x60005D0 RVA=0x715F00"); }
    }

    [Token(Token = "0x17000290")]
    public float ExposureMiddleGrey
    {
        [Token(Token = "0x60005D1")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D1 token=0x60005D1 RVA=0x715F20"); }
    }

    [Token(Token = "0x17000291")]
    public float ExposureLowerLimit
    {
        [Token(Token = "0x60005D2")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D2 token=0x60005D2 RVA=0x715F40"); }
    }

    [Token(Token = "0x17000292")]
    public float ExposureUpperLimit
    {
        [Token(Token = "0x60005D3")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D3 token=0x60005D3 RVA=0xE16DA0"); }
    }

    [Token(Token = "0x60005D4")]
    [Address(RVA = "0x4AB0E90", Offset = "0x4AAF890", VA = "0x184AB0E90", Slot = "6")]
    protected override Autoexposure CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D4 token=0x60005D4 RVA=0x4AB0E90");
    }

    [Token(Token = "0x60005D5")]
    [Address(RVA = "0x4AB0F00", Offset = "0x4AAF900", VA = "0x184AB0F00")]
    public AutoexposureProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D5 token=0x60005D5 RVA=0x4AB0F00");
    }
}
