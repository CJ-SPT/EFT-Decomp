// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Serializable]
[Token(Token = "0x2000110")]
public class WaterSettings : IWaterSettings
{
    [Serializable]
    [Token(Token = "0x2000111")]
    public class TextureBlendSetting
    {
        [Token(Token = "0x40008A0")]
        [FieldOffset(Offset = "0x10")]
        public float Scale;

        [Token(Token = "0x40008A1")]
        [FieldOffset(Offset = "0x14")]
        public Vector2 MovementDirection;

        [Token(Token = "0x40008A2")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float Blend;

        [Token(Token = "0x600077C")]
        [Address(RVA = "0x20594F0", Offset = "0x2057EF0", VA = "0x1820594F0")]
        public Vector4 Pack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077C token=0x600077C RVA=0x20594F0");
        }

        [Token(Token = "0x600077D")]
        [Address(RVA = "0x4ACBA30", Offset = "0x4ACA430", VA = "0x184ACBA30")]
        public void AddToHash(ref HashCode hash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077D token=0x600077D RVA=0x4ACBA30");
        }

        [Token(Token = "0x600077E")]
        [Address(RVA = "0x2059510", Offset = "0x2057F10", VA = "0x182059510")]
        public TextureBlendSetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077E token=0x600077E RVA=0x2059510");
        }
    }

    [Token(Token = "0x400087F")]
    [FieldOffset(Offset = "0x10")]
    [Header("Resources")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000880")]
    [FieldOffset(Offset = "0x18")]
    [Space(8f)]
    [SerializeField]
    private Texture2D _rippleTexture;

    [Token(Token = "0x4000881")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Texture _normals;

    [Token(Token = "0x4000882")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Texture _normalsDetails;

    [Token(Token = "0x4000883")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture _foam;

    [Token(Token = "0x4000884")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _normalsDetailsMipMapBias;

    [Token(Token = "0x4000885")]
    [FieldOffset(Offset = "0x40")]
    [Space(8f)]
    [Header("Layers Settings")]
    [SerializeField]
    private TextureBlendSetting _normalsA;

    [Token(Token = "0x4000886")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private TextureBlendSetting _normalsB;

    [Token(Token = "0x4000887")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private TextureBlendSetting _normalsDetails0;

    [Token(Token = "0x4000888")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private TextureBlendSetting _foamA;

    [Token(Token = "0x4000889")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private TextureBlendSetting _foamB;

    [Token(Token = "0x400088A")]
    [FieldOffset(Offset = "0x68")]
    [Space(8f)]
    [Header("Depth Settings")]
    [SerializeField]
    [Min(0.001f)]
    private float _edgeFadeDepth;

    [Token(Token = "0x400088B")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float _borderFade;

    [Token(Token = "0x400088C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _borderFadeDistStart;

    [Token(Token = "0x400088D")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _borderFadeDistRange;

    [Token(Token = "0x400088E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _depthFade;

    [Token(Token = "0x400088F")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _depthColorFade;

    [Token(Token = "0x4000890")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _depthRefractions;

    [Token(Token = "0x4000891")]
    [FieldOffset(Offset = "0x84")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _depthColorDeep;

    [Token(Token = "0x4000892")]
    [FieldOffset(Offset = "0x94")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _depthColorShallow;

    [Token(Token = "0x4000893")]
    [FieldOffset(Offset = "0xA4")]
    [Space(8f)]
    [Header("Other")]
    [SerializeField]
    private float _bumpiness;

    [Token(Token = "0x4000894")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private float _rippleScale;

    [Token(Token = "0x4000895")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    private float _rippleBumpness;

    [Token(Token = "0x4000896")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private float _foamSize;

    [Token(Token = "0x4000897")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private float _foamIntensity;

    [Token(Token = "0x4000898")]
    [FieldOffset(Offset = "0xB8")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _foamColor;

    [Token(Token = "0x4000899")]
    [FieldOffset(Offset = "0xC8")]
    [Space(8f)]
    [SerializeField]
    [Range(0f, 1f)]
    private float _fresnelIntensity;

    [Token(Token = "0x400089A")]
    [FieldOffset(Offset = "0xCC")]
    [SerializeField]
    private float _fresnelPower;

    [Token(Token = "0x400089B")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _additionalCubemapReflectionMinWetting;

    [Token(Token = "0x400089C")]
    [FieldOffset(Offset = "0xD4")]
    [SerializeField]
    private float _additionalCubemapReflectionMaxWetting;

    [Token(Token = "0x400089D")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private AnimationCurve _reflectionWettingFunc;

    [Token(Token = "0x400089E")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color _reflectionColor;

    [Token(Token = "0x400089F")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _diffuseColor;

    [Token(Token = "0x1700031D")]
    public Shader Shader
    {
        [Token(Token = "0x600075A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075A token=0x600075A RVA=0x747140"); }
    }

    [Token(Token = "0x1700031E")]
    public Texture2D RippleTexture
    {
        [Token(Token = "0x600075B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075B token=0x600075B RVA=0x765DD0"); }
    }

    [Token(Token = "0x1700031F")]
    public Texture Normals
    {
        [Token(Token = "0x600075C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075C token=0x600075C RVA=0x710A10"); }
    }

    [Token(Token = "0x17000320")]
    public Texture NormalsDetails
    {
        [Token(Token = "0x600075D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075D token=0x600075D RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000321")]
    public float NormalsDetailsMipMapBias
    {
        [Token(Token = "0x600075E")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075E token=0x600075E RVA=0x715F00"); }
    }

    [Token(Token = "0x17000322")]
    public Texture Foam
    {
        [Token(Token = "0x600075F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600075F token=0x600075F RVA=0x78C440"); }
    }

    [Token(Token = "0x17000323")]
    public TextureBlendSetting NormalsA
    {
        [Token(Token = "0x6000760")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000760 token=0x6000760 RVA=0x7397A0"); }
    }

    [Token(Token = "0x17000324")]
    public TextureBlendSetting NormalsB
    {
        [Token(Token = "0x6000761")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000761 token=0x6000761 RVA=0x718780"); }
    }

    [Token(Token = "0x17000325")]
    public TextureBlendSetting NormalsDetails0
    {
        [Token(Token = "0x6000762")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000762 token=0x6000762 RVA=0x7226E0"); }
    }

    [Token(Token = "0x17000326")]
    public TextureBlendSetting FoamA
    {
        [Token(Token = "0x6000763")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000763 token=0x6000763 RVA=0x722750"); }
    }

    [Token(Token = "0x17000327")]
    public TextureBlendSetting FoamB
    {
        [Token(Token = "0x6000764")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000764 token=0x6000764 RVA=0x7227C0"); }
    }

    [Token(Token = "0x17000328")]
    public float EdgeFadeDepth
    {
        [Token(Token = "0x6000765")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000765 token=0x6000765 RVA=0xBE6AB0"); }
    }

    [Token(Token = "0x17000329")]
    public float BorderFade
    {
        [Token(Token = "0x6000766")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000766 token=0x6000766 RVA=0xBE6AC0"); }
    }

    [Token(Token = "0x1700032A")]
    public float BorderFadeDistStart
    {
        [Token(Token = "0x6000767")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000767 token=0x6000767 RVA=0xA6F990"); }
    }

    [Token(Token = "0x1700032B")]
    public float BorderFadeDistRange
    {
        [Token(Token = "0x6000768")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000768 token=0x6000768 RVA=0xBE6AD0"); }
    }

    [Token(Token = "0x1700032C")]
    public float DepthFade
    {
        [Token(Token = "0x6000769")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000769 token=0x6000769 RVA=0xBE6AE0"); }
    }

    [Token(Token = "0x1700032D")]
    public float DepthColorFade
    {
        [Token(Token = "0x600076A")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076A token=0x600076A RVA=0xBE6AF0"); }
    }

    [Token(Token = "0x1700032E")]
    public float DepthRefractions
    {
        [Token(Token = "0x600076B")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076B token=0x600076B RVA=0xBE6B00"); }
    }

    [Token(Token = "0x1700032F")]
    public Color DepthColorDeep
    {
        [Token(Token = "0x600076C")]
        [Address(RVA = "0x4A97830", Offset = "0x4A96230", VA = "0x184A97830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076C token=0x600076C RVA=0x4A97830"); }
    }

    [Token(Token = "0x17000330")]
    public Color DepthColorShallow
    {
        [Token(Token = "0x600076D")]
        [Address(RVA = "0x4ACB5A0", Offset = "0x4AC9FA0", VA = "0x184ACB5A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076D token=0x600076D RVA=0x4ACB5A0"); }
    }

    [Token(Token = "0x17000331")]
    public float Bumpiness
    {
        [Token(Token = "0x600076E")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076E token=0x600076E RVA=0x87D260"); }
    }

    [Token(Token = "0x17000332")]
    public float RippleScale
    {
        [Token(Token = "0x600076F")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076F token=0x600076F RVA=0x72C2D0"); }
    }

    [Token(Token = "0x17000333")]
    public float RippleBumpness
    {
        [Token(Token = "0x6000770")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000770 token=0x6000770 RVA=0x71BCE0"); }
    }

    [Token(Token = "0x17000334")]
    public float FoamSize
    {
        [Token(Token = "0x6000771")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000771 token=0x6000771 RVA=0x71BCF0"); }
    }

    [Token(Token = "0x17000335")]
    public float FoamIntensity
    {
        [Token(Token = "0x6000772")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000772 token=0x6000772 RVA=0x8B3470"); }
    }

    [Token(Token = "0x17000336")]
    public Color FoamColor
    {
        [Token(Token = "0x6000773")]
        [Address(RVA = "0x4A52AB0", Offset = "0x4A514B0", VA = "0x184A52AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000773 token=0x6000773 RVA=0x4A52AB0"); }
    }

    [Token(Token = "0x17000337")]
    public float FresnelIntensity
    {
        [Token(Token = "0x6000774")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000774 token=0x6000774 RVA=0x12DDB50"); }
    }

    [Token(Token = "0x17000338")]
    public float FresnelPower
    {
        [Token(Token = "0x6000775")]
        [Address(RVA = "0xFCDAD0", Offset = "0xFCC4D0", VA = "0x180FCDAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000775 token=0x6000775 RVA=0xFCDAD0"); }
    }

    [Token(Token = "0x17000339")]
    public Color ReflectionColor
    {
        [Token(Token = "0x6000776")]
        [Address(RVA = "0x4ACB5B0", Offset = "0x4AC9FB0", VA = "0x184ACB5B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000776 token=0x6000776 RVA=0x4ACB5B0"); }
    }

    [Token(Token = "0x1700033A")]
    public Color DiffuseColor
    {
        [Token(Token = "0x6000777")]
        [Address(RVA = "0x4ACB5C0", Offset = "0x4AC9FC0", VA = "0x184ACB5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000777 token=0x6000777 RVA=0x4ACB5C0"); }
    }

    [Token(Token = "0x1700033B")]
    public float AdditionalCubemapReflectionMinWetting
    {
        [Token(Token = "0x6000778")]
        [Address(RVA = "0x1526BE0", Offset = "0x15255E0", VA = "0x181526BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000778 token=0x6000778 RVA=0x1526BE0"); }
    }

    [Token(Token = "0x1700033C")]
    public float AdditionalCubemapReflectionMaxWetting
    {
        [Token(Token = "0x6000779")]
        [Address(RVA = "0xD2D6B0", Offset = "0xD2C0B0", VA = "0x180D2D6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000779 token=0x6000779 RVA=0xD2D6B0"); }
    }

    [Token(Token = "0x1700033D")]
    public AnimationCurve ReflectionWettingFunc
    {
        [Token(Token = "0x600077A")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077A token=0x600077A RVA=0x722DE0"); }
    }

    [Token(Token = "0x600077B")]
    [Address(RVA = "0x4ACB5D0", Offset = "0x4AC9FD0", VA = "0x184ACB5D0")]
    public WaterSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077B token=0x600077B RVA=0x4ACB5D0");
    }
}
