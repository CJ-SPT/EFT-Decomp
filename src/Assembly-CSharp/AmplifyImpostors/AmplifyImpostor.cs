// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace AmplifyImpostors;

[Token(Token = "0x20042F4")]
public class AmplifyImpostor : MonoBehaviour
{
    [Token(Token = "0x40159BE")]
    private const string ShaderGUID = "e82933f4c0eb9ba42aab0739f48efe21";

    [Token(Token = "0x40159BF")]
    private const string DilateGUID = "57c23892d43bc9f458360024c5985405";

    [Token(Token = "0x40159C0")]
    private const string PackerGUID = "31bd3cd74692f384a916d9d7ea87710d";

    [Token(Token = "0x40159C1")]
    private const string ShaderOctaGUID = "572f9be5706148142b8da6e9de53acdb";

    [Token(Token = "0x40159C2")]
    private const string StandardPreset = "e4786beb7716da54dbb02a632681cc37";

    [Token(Token = "0x40159C3")]
    private const string LWPreset = "089f3a2f6b5f48348a48c755f8d9a7a2";

    [Token(Token = "0x40159C4")]
    private const string LWShaderOctaGUID = "94e2ddcdfb3257a43872042f97e2fb01";

    [Token(Token = "0x40159C5")]
    private const string LWShaderGUID = "990451a2073f6994ebf9fd6f90a842b3";

    [Token(Token = "0x40159C6")]
    private const string HDPreset = "47b6b3dcefe0eaf4997acf89caf8c75e";

    [Token(Token = "0x40159C7")]
    private const string HDShaderOctaGUID = "56236dc63ad9b7949b63a27f0ad180b3";

    [Token(Token = "0x40159C8")]
    private const string HDShaderGUID = "175c951fec709c44fa2f26b8ab78b8dd";

    [Token(Token = "0x40159C9")]
    private const string UPreset = "0403878495ffa3c4e9d4bcb3eac9b559";

    [Token(Token = "0x40159CA")]
    private const string UShaderOctaGUID = "83dd8de9a5c14874884f9012def4fdcc";

    [Token(Token = "0x40159CB")]
    private const string UShaderGUID = "da79d698f4bf0164e910ad798d07efdf";

    [Token(Token = "0x40159CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly int Property_HueVariation;

    [Token(Token = "0x40159CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public static readonly int Property_Hue;

    [Token(Token = "0x40159CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static readonly int Property_Hemi;

    [Token(Token = "0x40159CF")]
    public const string KEYWORD_HEMI_ON = "_HEMI_ON";

    [Token(Token = "0x40159D0")]
    public const string _WIND = "_WIND";

    [Token(Token = "0x40159D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    public static readonly int Property_AlbedoArray;

    [Token(Token = "0x40159D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly int Property_NormalsArray;

    [Token(Token = "0x40159D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public static readonly int Property_Albedo;

    [Token(Token = "0x40159D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static readonly int Property_Normals;

    [Token(Token = "0x40159D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public static readonly int Property_Specular;

    [Token(Token = "0x40159D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public static readonly int Property_Emission;

    [Token(Token = "0x40159D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public static readonly int Property_Index;

    [Token(Token = "0x40159D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public static readonly int Property_Frames;

    [Token(Token = "0x40159D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public static readonly int Property_ImpostorSize;

    [Token(Token = "0x40159DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public static readonly int Property_Offset;

    [Token(Token = "0x40159DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public static readonly int Property_DepthSize;

    [Token(Token = "0x40159DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public static readonly int Property_ClipMask;

    [Token(Token = "0x40159DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public static readonly int Property_AI_ShadowBias;

    [Token(Token = "0x40159DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public static readonly int Property_AI_ShadowView;

    [Token(Token = "0x40159DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public static readonly int Property_FramesX;

    [Token(Token = "0x40159E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public static readonly int Property_FramesY;

    [Token(Token = "0x40159E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public static readonly int Property_AI_Frames;

    [Token(Token = "0x40159E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public static readonly int Property_AI_ImpostorSize;

    [Token(Token = "0x40159E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public static readonly int Property_AI_Offset;

    [Token(Token = "0x40159E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public static readonly int Property_AI_SizeOffset;

    [Token(Token = "0x40159E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public static readonly int Property_TextureBias;

    [Token(Token = "0x40159E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public static readonly int Property_Parallax;

    [Token(Token = "0x40159E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    public static readonly int Property_AI_DepthSize;

    [Token(Token = "0x40159E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public static readonly int Property_AI_FramesX;

    [Token(Token = "0x40159E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    public static readonly int Property_AI_FramesY;

    [Token(Token = "0x40159EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public static readonly int Property_AI_AlphaToCoverage;

    [Token(Token = "0x40159EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AmplifyImpostorAsset m_data;

    [Token(Token = "0x40159EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform m_rootTransform;

    [Token(Token = "0x40159ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private LODGroup m_lodGroup;

    [Token(Token = "0x40159EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Renderer[] m_renderers;

    [Token(Token = "0x40159EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public LODReplacement m_lodReplacement;

    [Token(Token = "0x40159F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    [SerializeField]
    public RenderPipelineInUse m_renderPipelineInUse;

    [Token(Token = "0x40159F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public int m_insertIndex;

    [Token(Token = "0x40159F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    public GameObject m_lastImpostor;

    [Token(Token = "0x40159F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    public string m_folderPath;

    [NonSerialized]
    [Token(Token = "0x40159F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public string m_impostorName;

    [Token(Token = "0x40159F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    public CutMode m_cutMode;

    [NonSerialized]
    [Token(Token = "0x40159F6")]
    private const float StartXRotation = -90f;

    [NonSerialized]
    [Token(Token = "0x40159F7")]
    private const float StartYRotation = 90f;

    [NonSerialized]
    [Token(Token = "0x40159F8")]
    private const int MinAlphaResolution = 256;

    [NonSerialized]
    [Token(Token = "0x40159F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private RenderTexture[] m_rtGBuffers;

    [NonSerialized]
    [Token(Token = "0x40159FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private RenderTexture[] m_alphaGBuffers;

    [NonSerialized]
    [Token(Token = "0x40159FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private RenderTexture m_trueDepth;

    [NonSerialized]
    [Token(Token = "0x40159FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public Texture2D m_alphaTex;

    [NonSerialized]
    [Token(Token = "0x40159FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float m_xyFitSize;

    [NonSerialized]
    [Token(Token = "0x40159FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float m_depthFitSize;

    [NonSerialized]
    [Token(Token = "0x40159FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Vector2 m_pixelOffset;

    [NonSerialized]
    [Token(Token = "0x4015A00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Bounds m_originalBound;

    [NonSerialized]
    [Token(Token = "0x4015A01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Vector3 m_oriPos;

    [NonSerialized]
    [Token(Token = "0x4015A02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private Quaternion m_oriRot;

    [NonSerialized]
    [Token(Token = "0x4015A03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    private Vector3 m_oriSca;

    [NonSerialized]
    [Token(Token = "0x4015A04")]
    private const int BlockSize = 65536;

    [Token(Token = "0x17003F58")]
    public AmplifyImpostorAsset Data
    {
        [Token(Token = "0x6019603")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06019603 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_data;
        }
        [Token(Token = "0x6019604")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019604 token=0x6019604 RVA=0x710A20"); }
    }

    [Token(Token = "0x17003F59")]
    public Transform RootTransform
    {
        [Token(Token = "0x6019605")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06019605 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_rootTransform;
        }
        [Token(Token = "0x6019606")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019606 token=0x6019606 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003F5A")]
    public LODGroup LodGroup
    {
        [Token(Token = "0x6019607")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06019607 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_lodGroup;
        }
        [Token(Token = "0x6019608")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019608 token=0x6019608 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17003F5B")]
    public Renderer[] Renderers
    {
        [Token(Token = "0x6019609")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06019609 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_renderers;
        }
        [Token(Token = "0x601960A")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960A token=0x601960A RVA=0x72C160"); }
    }

    [Token(Token = "0x601960B")]
    [Address(RVA = "0x1A5AD90", Offset = "0x1A59790", VA = "0x181A5AD90")]
    private void GenerateTextures(List<TextureOutput> outputList, bool standardRendering)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960B token=0x601960B RVA=0x1A5AD90");
    }

    [Token(Token = "0x601960C")]
    [Address(RVA = "0x1A5B570", Offset = "0x1A59F70", VA = "0x181A5B570")]
    private void GenerateAlphaTextures(List<TextureOutput> outputList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960C token=0x601960C RVA=0x1A5B570");
    }

    [Token(Token = "0x601960D")]
    [Address(RVA = "0x1A5B930", Offset = "0x1A5A330", VA = "0x181A5B930")]
    private void ClearBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960D token=0x601960D RVA=0x1A5B930");
    }

    [Token(Token = "0x601960E")]
    [Address(RVA = "0x1A5BB00", Offset = "0x1A5A500", VA = "0x181A5BB00")]
    private void ClearAlphaBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960E token=0x601960E RVA=0x1A5BB00");
    }

    [Token(Token = "0x601960F")]
    [Address(RVA = "0x1A5BCD0", Offset = "0x1A5A6D0", VA = "0x181A5BCD0")]
    public void RenderImpostor(
        ImpostorType impostorType,
        int targetAmount,
        [Optional] [DefaultParameterValue(true)] bool impostorMaps,
        [Optional] [DefaultParameterValue(false)] bool combinedAlphas,
        [Optional] [DefaultParameterValue(false)] bool useMinResolution,
        [Optional] Shader customShader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601960F token=0x601960F RVA=0x1A5BCD0");
    }

    [Token(Token = "0x6019610")]
    [Address(RVA = "0x1A5E3F0", Offset = "0x1A5CDF0", VA = "0x181A5E3F0")]
    private Matrix4x4 GetCameraRotationMatrix(ImpostorType impostorType, int hframes, int vframes, int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019610 token=0x6019610 RVA=0x1A5E3F0");
    }

    [Token(Token = "0x6019611")]
    [Address(RVA = "0x1A5EC80", Offset = "0x1A5D680", VA = "0x181A5EC80")]
    private Vector3 OctahedronToVector(Vector2 oct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019611 token=0x6019611 RVA=0x1A5EC80");
    }

    [Token(Token = "0x6019612")]
    [Address(RVA = "0x1A5EE70", Offset = "0x1A5D870", VA = "0x181A5EE70")]
    private Vector3 OctahedronToVector(float x, float y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019612 token=0x6019612 RVA=0x1A5EE70");
    }

    [Token(Token = "0x6019613")]
    [Address(RVA = "0x1A5F040", Offset = "0x1A5DA40", VA = "0x181A5F040")]
    private Vector3 HemiOctahedronToVector(float x, float y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019613 token=0x6019613 RVA=0x1A5F040");
    }

    [Token(Token = "0x6019614")]
    [Address(RVA = "0x1A5F1A0", Offset = "0x1A5DBA0", VA = "0x181A5F1A0")]
    public void GenerateAutomaticMesh(AmplifyImpostorAsset data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019614 token=0x6019614 RVA=0x1A5F1A0");
    }

    [Token(Token = "0x6019615")]
    [Address(RVA = "0x1A5F880", Offset = "0x1A5E280", VA = "0x181A5F880")]
    public Mesh GenerateMesh(Vector2[] points, Vector3 offset, float width = 1f, float height = 1f, bool invertY = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019615 token=0x6019615 RVA=0x1A5F880");
    }

    [Token(Token = "0x6019616")]
    [Address(RVA = "0x1A60030", Offset = "0x1A5EA30", VA = "0x181A60030")]
    internal static bool? IsEqual(AmplifyImpostor impostor, AmplifyImpostor reference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019616 token=0x6019616 RVA=0x1A60030");
    }

    [Token(Token = "0x6019617")]
    [Address(RVA = "0x1A602D0", Offset = "0x1A5ECD0", VA = "0x181A602D0")]
    internal void Apply(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019617 token=0x6019617 RVA=0x1A602D0");
    }

    [Token(Token = "0x6019618")]
    [Address(RVA = "0x1A603D0", Offset = "0x1A5EDD0", VA = "0x181A603D0")]
    private void Apply(Material material, Vector4 offset, Vector4 sizeOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019618 token=0x6019618 RVA=0x1A603D0");
    }

    [Token(Token = "0x6019619")]
    [Address(RVA = "0x1A60680", Offset = "0x1A5F080", VA = "0x181A60680")]
    public AmplifyImpostor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019619 token=0x6019619 RVA=0x1A60680");
    }

    [Token(Token = "0x601961A")]
    [Address(RVA = "0x1A60840", Offset = "0x1A5F240", VA = "0x181A60840")]
    static AmplifyImpostor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601961A token=0x601961A RVA=0x1A60840");
    }
}
