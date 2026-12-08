// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.UiBloom;

[Token(Token = "0x2000044")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/UI Bloom")]
public class UiBloomProfile : ImageEffectProfile<UiBloom>
{
    [Token(Token = "0x40001D4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private UiBloomScreenBlendMode _screenBlendMode;

    [Token(Token = "0x40001D5")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private UiBloomHdrMode _hdr;

    [Token(Token = "0x40001D6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private UiBloomQuality _quality;

    [Token(Token = "0x40001D7")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _sepBlurSpread;

    [Token(Token = "0x40001D8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _bloomIntensity;

    [Token(Token = "0x40001D9")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _bloomThreshold;

    [Token(Token = "0x40001DA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Color _bloomThresholdColor;

    [Token(Token = "0x40001DB")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(1f, 10f)]
    private int _bloomBlurIterations;

    [Token(Token = "0x40001DC")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private UiBloomLensFlareStyle _lensFlareMode;

    [Token(Token = "0x40001DD")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private int _hollywoodFlareBlurIterations;

    [Token(Token = "0x40001DE")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _flareRotation;

    [Token(Token = "0x40001DF")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _hollyStretchWidth;

    [Token(Token = "0x40001E0")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private float _lensFlareIntensity;

    [Token(Token = "0x40001E1")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _lensFlareThreshold;

    [Token(Token = "0x40001E2")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float _lensFlareSaturation;

    [Token(Token = "0x40001E3")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Color _flareColorA;

    [Token(Token = "0x40001E4")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color _flareColorB;

    [Token(Token = "0x40001E5")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _flareColorC;

    [Token(Token = "0x40001E6")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _flareColorD;

    [Token(Token = "0x40001E7")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Texture2D _lensFlareVignetteMask;

    [Token(Token = "0x40001E8")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Shader _lensFlareShader;

    [Token(Token = "0x40001E9")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Shader _screenBlendShader;

    [Token(Token = "0x40001EA")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Shader _blurAndFlaresShader;

    [Token(Token = "0x40001EB")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Shader _brightPassFilterShader;

    [Token(Token = "0x17000083")]
    public UiBloomScreenBlendMode ScreenBlendMode
    {
        [Token(Token = "0x600016F")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016F token=0x600016F RVA=0x75EB90"); }
    }

    [Token(Token = "0x17000084")]
    public UiBloomHdrMode Hdr
    {
        [Token(Token = "0x6000170")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000170 token=0x6000170 RVA=0x871A50"); }
    }

    [Token(Token = "0x17000085")]
    public UiBloomQuality Quality
    {
        [Token(Token = "0x6000171")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000171 token=0x6000171 RVA=0x7C63F0"); }
    }

    [Token(Token = "0x17000086")]
    public float SepBlurSpread
    {
        [Token(Token = "0x6000172")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000172 token=0x6000172 RVA=0xCE5970"); }
    }

    [Token(Token = "0x17000087")]
    public float BloomIntensity
    {
        [Token(Token = "0x6000173")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000173 token=0x6000173 RVA=0x715F00"); }
    }

    [Token(Token = "0x17000088")]
    public float BloomThreshold
    {
        [Token(Token = "0x6000174")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000174 token=0x6000174 RVA=0x715F20"); }
    }

    [Token(Token = "0x17000089")]
    public Color BloomThresholdColor
    {
        [Token(Token = "0x6000175")]
        [Address(RVA = "0x8E9D10", Offset = "0x8E8710", VA = "0x1808E9D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000175 token=0x6000175 RVA=0x8E9D10"); }
    }

    [Token(Token = "0x1700008A")]
    public int BloomBlurIterations
    {
        [Token(Token = "0x6000176")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000176 token=0x6000176 RVA=0x73EC80"); }
    }

    [Token(Token = "0x1700008B")]
    public UiBloomLensFlareStyle LensFlareMode
    {
        [Token(Token = "0x6000177")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000177 token=0x6000177 RVA=0xDBE320"); }
    }

    [Token(Token = "0x1700008C")]
    public int HollywoodFlareBlurIterations
    {
        [Token(Token = "0x6000178")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000178 token=0x6000178 RVA=0xCB3470"); }
    }

    [Token(Token = "0x1700008D")]
    public float FlareRotation
    {
        [Token(Token = "0x6000179")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000179 token=0x6000179 RVA=0xBE6B20"); }
    }

    [Token(Token = "0x1700008E")]
    public float HollyStretchWidth
    {
        [Token(Token = "0x600017A")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017A token=0x600017A RVA=0xBE6AA0"); }
    }

    [Token(Token = "0x1700008F")]
    public float LensFlareIntensity
    {
        [Token(Token = "0x600017B")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017B token=0x600017B RVA=0x78D420"); }
    }

    [Token(Token = "0x17000090")]
    public float LensFlareThreshold
    {
        [Token(Token = "0x600017C")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017C token=0x600017C RVA=0xBE6AB0"); }
    }

    [Token(Token = "0x17000091")]
    public float LensFlareSaturation
    {
        [Token(Token = "0x600017D")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017D token=0x600017D RVA=0xBE6AC0"); }
    }

    [Token(Token = "0x17000092")]
    public Color FlareColorA
    {
        [Token(Token = "0x600017E")]
        [Address(RVA = "0xE75C60", Offset = "0xE74660", VA = "0x180E75C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017E token=0x600017E RVA=0xE75C60"); }
    }

    [Token(Token = "0x17000093")]
    public Color FlareColorB
    {
        [Token(Token = "0x600017F")]
        [Address(RVA = "0x23EDB30", Offset = "0x23EC530", VA = "0x1823EDB30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017F token=0x600017F RVA=0x23EDB30"); }
    }

    [Token(Token = "0x17000094")]
    public Color FlareColorC
    {
        [Token(Token = "0x6000180")]
        [Address(RVA = "0x4A0A510", Offset = "0x4A08F10", VA = "0x184A0A510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000180 token=0x6000180 RVA=0x4A0A510"); }
    }

    [Token(Token = "0x17000095")]
    public Color FlareColorD
    {
        [Token(Token = "0x6000181")]
        [Address(RVA = "0x2120380", Offset = "0x211ED80", VA = "0x182120380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000181 token=0x6000181 RVA=0x2120380"); }
    }

    [Token(Token = "0x17000096")]
    public Texture2D LensFlareVignetteMask
    {
        [Token(Token = "0x6000182")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000182 token=0x6000182 RVA=0x722BC0"); }
    }

    [Token(Token = "0x17000097")]
    public Shader LensFlareShader
    {
        [Token(Token = "0x6000183")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000183 token=0x6000183 RVA=0x722C30"); }
    }

    [Token(Token = "0x17000098")]
    public Shader ScreenBlendShader
    {
        [Token(Token = "0x6000184")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000184 token=0x6000184 RVA=0x722CA0"); }
    }

    [Token(Token = "0x17000099")]
    public Shader BlurAndFlaresShader
    {
        [Token(Token = "0x6000185")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000185 token=0x6000185 RVA=0x722D10"); }
    }

    [Token(Token = "0x1700009A")]
    public Shader BrightPassFilterShader
    {
        [Token(Token = "0x6000186")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000186 token=0x6000186 RVA=0x702D70"); }
    }

    [Token(Token = "0x6000187")]
    [Address(RVA = "0x4A0A520", Offset = "0x4A08F20", VA = "0x184A0A520", Slot = "6")]
    protected override UiBloom CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000187 token=0x6000187 RVA=0x4A0A520");
    }

    [Token(Token = "0x6000188")]
    [Address(RVA = "0x4A0A590", Offset = "0x4A08F90", VA = "0x184A0A590")]
    public UiBloomProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000188 token=0x6000188 RVA=0x4A0A590");
    }
}
