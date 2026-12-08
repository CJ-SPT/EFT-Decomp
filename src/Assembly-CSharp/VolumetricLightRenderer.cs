// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E67")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class VolumetricLightRenderer : MonoBehaviour
{
    [Token(Token = "0x2000E68")]
    public enum VolumtericResolution
    {
        [Token(Token = "0x4005910")]
        Full,

        [Token(Token = "0x4005911")]
        Half,

        [Token(Token = "0x4005912")]
        Quarter,
    }

    [Token(Token = "0x40058E6")]
    [FieldOffset(Offset = "0x0")]
    private static List<VolumetricLight> _lights;

    [Token(Token = "0x40058E7")]
    [FieldOffset(Offset = "0x8")]
    private static Mesh _pointLightMesh;

    [Token(Token = "0x40058E8")]
    [FieldOffset(Offset = "0x10")]
    private static Mesh _spotLightMesh;

    [Token(Token = "0x40058E9")]
    [FieldOffset(Offset = "0x18")]
    private static Material _lightMaterial;

    [Token(Token = "0x40058EA")]
    [FieldOffset(Offset = "0x20")]
    public bool IsOn;

    [Token(Token = "0x40058EB")]
    [FieldOffset(Offset = "0x21")]
    public bool IsOptic;

    [Token(Token = "0x40058EC")]
    [FieldOffset(Offset = "0x28")]
    private Camera _camera;

    [Token(Token = "0x40058ED")]
    [FieldOffset(Offset = "0x30")]
    private SSAA _ssaa;

    [Token(Token = "0x40058EE")]
    [FieldOffset(Offset = "0x38")]
    private CommandBuffer _preLightPass;

    [Token(Token = "0x40058EF")]
    [FieldOffset(Offset = "0x40")]
    private CommandBuffer _postRenderPass;

    [Token(Token = "0x40058F0")]
    [FieldOffset(Offset = "0x48")]
    private Matrix4x4 _viewProj;

    [Token(Token = "0x40058F1")]
    [FieldOffset(Offset = "0x88")]
    private Material _blitAddMaterial;

    [Token(Token = "0x40058F2")]
    [FieldOffset(Offset = "0x90")]
    private Material _bilateralBlurMaterial;

    [Token(Token = "0x40058F3")]
    [FieldOffset(Offset = "0x98")]
    private RenderTexture _volumeLightTexture;

    [Token(Token = "0x40058F4")]
    [FieldOffset(Offset = "0xA0")]
    private RenderTexture _halfVolumeLightTexture;

    [Token(Token = "0x40058F5")]
    [FieldOffset(Offset = "0xA8")]
    private RenderTexture _quarterVolumeLightTexture;

    [Token(Token = "0x40058F6")]
    [FieldOffset(Offset = "0x20")]
    private static Texture _defaultSpotCookie;

    [Token(Token = "0x40058F7")]
    [FieldOffset(Offset = "0xB0")]
    private RenderTexture _halfDepthBuffer;

    [Token(Token = "0x40058F8")]
    [FieldOffset(Offset = "0xB8")]
    private RenderTexture _quarterDepthBuffer;

    [Token(Token = "0x40058F9")]
    [FieldOffset(Offset = "0xC0")]
    private VolumtericResolution _currentResolution;

    [Token(Token = "0x40058FA")]
    [FieldOffset(Offset = "0x28")]
    private static Texture2D _ditheringTexture;

    [Token(Token = "0x40058FB")]
    [FieldOffset(Offset = "0x30")]
    private static Texture3D _noiseTexture;

    [Token(Token = "0x40058FC")]
    [FieldOffset(Offset = "0x38")]
    private static bool _opticTexturesInited;

    [Token(Token = "0x40058FD")]
    [FieldOffset(Offset = "0x3C")]
    private static int _opticTexturesUsedSize;

    [Token(Token = "0x40058FE")]
    [FieldOffset(Offset = "0x40")]
    private static RenderTexture _opticVolumeLightTexture;

    [Token(Token = "0x40058FF")]
    [FieldOffset(Offset = "0x48")]
    private static RenderTexture _opticHalfVolumeLightTexture;

    [Token(Token = "0x4005900")]
    [FieldOffset(Offset = "0x50")]
    private static RenderTexture _opticHalfDepthBuffer;

    [Token(Token = "0x4005901")]
    [FieldOffset(Offset = "0x58")]
    private static RenderTexture _opticQuarterVolumeLightTexture;

    [Token(Token = "0x4005902")]
    [FieldOffset(Offset = "0x60")]
    private static RenderTexture _opticQuarterDepthBuffer;

    [Token(Token = "0x4005903")]
    [FieldOffset(Offset = "0xC4")]
    public VolumtericResolution Resolution;

    [Token(Token = "0x4005904")]
    [FieldOffset(Offset = "0xC8")]
    public Texture DefaultSpotCookie;

    [Token(Token = "0x4005905")]
    [FieldOffset(Offset = "0xD0")]
    private Matrix4x4 _proj;

    [Token(Token = "0x4005906")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _halfResDepthBuffer;

    [Token(Token = "0x4005907")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _halfResColor;

    [Token(Token = "0x4005908")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int _quarterResDepthBuffer;

    [Token(Token = "0x4005909")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int _quarterResColor;

    [Token(Token = "0x400590A")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int _ditherTexture;

    [Token(Token = "0x400590B")]
    [FieldOffset(Offset = "0x7C")]
    private static readonly int _texture;

    [Token(Token = "0x400590C")]
    [FieldOffset(Offset = "0x80")]
    private static readonly int _volumetricTexId;

    [Token(Token = "0x400590D")]
    [FieldOffset(Offset = "0x110")]
    private bool _isNeedToRecreateRT;

    [Token(Token = "0x400590E")]
    [FieldOffset(Offset = "0x111")]
    private bool _isNeedToRecreateOpticRT;

    [Token(Token = "0x17000F0F")]
    public CommandBuffer GlobalCommandBuffer
    {
        [Token(Token = "0x60061EE")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060061EE nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._preLightPass;
        }
    }

    [Token(Token = "0x17000F10")]
    public List<VolumetricLight> Lights
    {
        [Token(Token = "0x60061EF")]
        [Address(RVA = "0x2044C50", Offset = "0x2043650", VA = "0x182044C50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061EF token=0x60061EF RVA=0x2044C50"); }
    }

    [Token(Token = "0x60061F0")]
    [Address(RVA = "0x2044CB0", Offset = "0x20436B0", VA = "0x182044CB0")]
    public static void AddLight(VolumetricLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F0 token=0x60061F0 RVA=0x2044CB0");
    }

    [Token(Token = "0x60061F1")]
    [Address(RVA = "0x2044E00", Offset = "0x2043800", VA = "0x182044E00")]
    public static void RemoveLight(VolumetricLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F1 token=0x60061F1 RVA=0x2044E00");
    }

    [Token(Token = "0x60061F2")]
    [Address(RVA = "0x2044E90", Offset = "0x2043890", VA = "0x182044E90")]
    public static Material GetLightMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F2 token=0x60061F2 RVA=0x2044E90");
    }

    [Token(Token = "0x60061F3")]
    [Address(RVA = "0x2044EF0", Offset = "0x20438F0", VA = "0x182044EF0")]
    public static Mesh GetPointLightMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F3 token=0x60061F3 RVA=0x2044EF0");
    }

    [Token(Token = "0x60061F4")]
    [Address(RVA = "0x2044F50", Offset = "0x2043950", VA = "0x182044F50")]
    public static Mesh GetSpotLightMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F4 token=0x60061F4 RVA=0x2044F50");
    }

    [Token(Token = "0x60061F5")]
    [Address(RVA = "0x2044FB0", Offset = "0x20439B0", VA = "0x182044FB0")]
    public RenderTexture GetVolumeLightBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F5 token=0x60061F5 RVA=0x2044FB0");
    }

    [Token(Token = "0x60061F6")]
    [Address(RVA = "0x2044FE0", Offset = "0x20439E0", VA = "0x182044FE0")]
    public RenderTexture GetVolumeLightDepthBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F6 token=0x60061F6 RVA=0x2044FE0");
    }

    [Token(Token = "0x60061F7")]
    [Address(RVA = "0x2045010", Offset = "0x2043A10", VA = "0x182045010")]
    public static Texture GetDefaultSpotCookie()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F7 token=0x60061F7 RVA=0x2045010");
    }

    [Token(Token = "0x60061F8")]
    [Address(RVA = "0x2045070", Offset = "0x2043A70", VA = "0x182045070")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F8 token=0x60061F8 RVA=0x2045070");
    }

    [Token(Token = "0x60061F9")]
    [Address(RVA = "0x2045F00", Offset = "0x2044900", VA = "0x182045F00")]
    private void CreateOpticVolumetricRenderTexture(int opticResolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061F9 token=0x60061F9 RVA=0x2045F00");
    }

    [Token(Token = "0x60061FA")]
    [Address(RVA = "0x2046E20", Offset = "0x2045820", VA = "0x182046E20")]
    private void SetOpticTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FA token=0x60061FA RVA=0x2046E20");
    }

    [Token(Token = "0x60061FB")]
    [Address(RVA = "0x20470A0", Offset = "0x2045AA0", VA = "0x1820470A0")]
    private void CreateVolumetricRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FB token=0x60061FB RVA=0x20470A0");
    }

    [Token(Token = "0x60061FC")]
    [Address(RVA = "0x2047F30", Offset = "0x2046930", VA = "0x182047F30")]
    public void OnPreRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FC token=0x60061FC RVA=0x2047F30");
    }

    [Token(Token = "0x60061FD")]
    [Address(RVA = "0x2048640", Offset = "0x2047040", VA = "0x182048640")]
    private void RecreateRTsIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FD token=0x60061FD RVA=0x2048640");
    }

    [Token(Token = "0x60061FE")]
    [Address(RVA = "0x20487A0", Offset = "0x20471A0", VA = "0x1820487A0")]
    private void InitPrePass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FE token=0x60061FE RVA=0x20487A0");
    }

    [Token(Token = "0x60061FF")]
    [Address(RVA = "0x2048BA0", Offset = "0x20475A0", VA = "0x182048BA0")]
    private void InitPostRenderPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061FF token=0x60061FF RVA=0x2048BA0");
    }

    [Token(Token = "0x6006200")]
    [Address(RVA = "0x20498A0", Offset = "0x20482A0", VA = "0x1820498A0")]
    private void UpdateMaterialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006200 token=0x6006200 RVA=0x20498A0");
    }

    [Token(Token = "0x6006201")]
    [Address(RVA = "0x2049B00", Offset = "0x2048500", VA = "0x182049B00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006201 token=0x6006201 RVA=0x2049B00");
    }

    [Token(Token = "0x6006202")]
    [Address(RVA = "0x2049E30", Offset = "0x2048830", VA = "0x182049E30")]
    private void LoadNoise3dTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006202 token=0x6006202 RVA=0x2049E30");
    }

    [Token(Token = "0x6006203")]
    [Address(RVA = "0x204A550", Offset = "0x2048F50", VA = "0x18204A550")]
    private void GenerateDitherTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006203 token=0x6006203 RVA=0x204A550");
    }

    [Token(Token = "0x6006204")]
    [Address(RVA = "0x204AE70", Offset = "0x2049870", VA = "0x18204AE70")]
    private Mesh CreateSpotLightMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006204 token=0x6006204 RVA=0x204AE70");
    }

    [Token(Token = "0x6006205")]
    [Address(RVA = "0x204B5F0", Offset = "0x2049FF0", VA = "0x18204B5F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006205 token=0x6006205 RVA=0x204B5F0");
    }

    [Token(Token = "0x6006206")]
    [Address(RVA = "0x204B610", Offset = "0x204A010", VA = "0x18204B610")]
    private void CleanRT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006206 token=0x6006206 RVA=0x204B610");
    }

    [Token(Token = "0x6006207")]
    [Address(RVA = "0x204BBF0", Offset = "0x204A5F0", VA = "0x18204BBF0")]
    private void CleanOpticRT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006207 token=0x6006207 RVA=0x204BBF0");
    }

    [Token(Token = "0x6006208")]
    [Address(RVA = "0x204C390", Offset = "0x204AD90", VA = "0x18204C390")]
    public VolumetricLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006208 token=0x6006208 RVA=0x204C390");
    }

    [Token(Token = "0x6006209")]
    [Address(RVA = "0x204C400", Offset = "0x204AE00", VA = "0x18204C400")]
    static VolumetricLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006209 token=0x6006209 RVA=0x204C400");
    }
}
