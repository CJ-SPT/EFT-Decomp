// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E66")]
[RequireComponent(typeof(Light))]
[ExecuteInEditMode]
public class VolumetricLight : MonoBehaviour
{
    [Token(Token = "0x40058A8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool NeedToPrerender__BackingField;

    [Token(Token = "0x40058A9")]
    [FieldOffset(Offset = "0x28")]
    private Light _light;

    [Token(Token = "0x40058AA")]
    [FieldOffset(Offset = "0x30")]
    private Shader _shader;

    [Token(Token = "0x40058AB")]
    [FieldOffset(Offset = "0x38")]
    private Material _material;

    [Token(Token = "0x40058AC")]
    [FieldOffset(Offset = "0x40")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x40058AD")]
    [FieldOffset(Offset = "0x48")]
    private CommandBuffer _cascadeShadowCommandBuffer;

    [Token(Token = "0x40058AE")]
    [FieldOffset(Offset = "0x50")]
    [Range(1f, 64f)]
    public int SampleCount;

    [Token(Token = "0x40058AF")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float ScatteringCoef;

    [Token(Token = "0x40058B0")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 0.1f)]
    public float ExtinctionCoef;

    [Token(Token = "0x40058B1")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 1f)]
    public float SkyboxExtinctionCoef;

    [Token(Token = "0x40058B2")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 0.999f)]
    public float MieG;

    [Token(Token = "0x40058B3")]
    [FieldOffset(Offset = "0x64")]
    public bool HeightFog;

    [Token(Token = "0x40058B4")]
    [FieldOffset(Offset = "0x68")]
    [Range(0f, 0.5f)]
    public float HeightScale;

    [Token(Token = "0x40058B5")]
    [FieldOffset(Offset = "0x6C")]
    public float GroundLevel;

    [Token(Token = "0x40058B6")]
    [FieldOffset(Offset = "0x70")]
    public bool Noise;

    [Token(Token = "0x40058B7")]
    [FieldOffset(Offset = "0x74")]
    public float NoiseScale;

    [Token(Token = "0x40058B8")]
    [FieldOffset(Offset = "0x78")]
    public float NoiseIntensity;

    [Token(Token = "0x40058B9")]
    [FieldOffset(Offset = "0x7C")]
    public float NoiseIntensityOffset;

    [Token(Token = "0x40058BA")]
    [FieldOffset(Offset = "0x80")]
    public Vector2 NoiseVelocity;

    [Token(Token = "0x40058BB")]
    [FieldOffset(Offset = "0x88")]
    [Tooltip("")]
    public float MaxRayLength;

    [Token(Token = "0x40058BC")]
    [FieldOffset(Offset = "0x90")]
    private Vector4[] _frustumCorners;

    [Token(Token = "0x40058BD")]
    [FieldOffset(Offset = "0x98")]
    private bool _reversedZ;

    [Token(Token = "0x40058BE")]
    [FieldOffset(Offset = "0x99")]
    private bool _weaponFlashlight;

    [Token(Token = "0x40058BF")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 _lastPosition;

    [Token(Token = "0x40058C0")]
    [FieldOffset(Offset = "0xA8")]
    private Quaternion _lastRotation;

    [Token(Token = "0x40058C1")]
    [FieldOffset(Offset = "0xB8")]
    private float _scale;

    [Token(Token = "0x40058C2")]
    [FieldOffset(Offset = "0xBC")]
    private float _angleScale;

    [Token(Token = "0x40058C3")]
    [FieldOffset(Offset = "0xC0")]
    private Matrix4x4 _world;

    [Token(Token = "0x40058C4")]
    [FieldOffset(Offset = "0x100")]
    private Matrix4x4 _view;

    [Token(Token = "0x40058C5")]
    [FieldOffset(Offset = "0x140")]
    private Matrix4x4 _clip;

    [Token(Token = "0x40058C6")]
    [FieldOffset(Offset = "0x180")]
    private Matrix4x4 _shadowClip;

    [Token(Token = "0x40058C7")]
    [FieldOffset(Offset = "0x1C0")]
    private Matrix4x4 _proj;

    [Token(Token = "0x40058C8")]
    [FieldOffset(Offset = "0x200")]
    private Matrix4x4 _shadowProj;

    [Token(Token = "0x40058C9")]
    [FieldOffset(Offset = "0x240")]
    private Matrix4x4 _tmpMatrix;

    [Token(Token = "0x40058CA")]
    [FieldOffset(Offset = "0x280")]
    private Matrix4x4 _shadowView;

    [Token(Token = "0x40058CB")]
    [FieldOffset(Offset = "0x2C0")]
    private Vector3 _apex;

    [Token(Token = "0x40058CC")]
    [FieldOffset(Offset = "0x2CC")]
    private Vector3 _axis;

    [Token(Token = "0x40058CD")]
    [FieldOffset(Offset = "0x2D8")]
    private Mesh _mesh;

    [Token(Token = "0x40058CE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _sampleCount;

    [Token(Token = "0x40058CF")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _noiseVelocity;

    [Token(Token = "0x40058D0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _noiseData;

    [Token(Token = "0x40058D1")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _mieG;

    [Token(Token = "0x40058D2")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _volumetricLight;

    [Token(Token = "0x40058D3")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _zTest;

    [Token(Token = "0x40058D4")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _heightFog;

    [Token(Token = "0x40058D5")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _cameraForward;

    [Token(Token = "0x40058D6")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _cameraDepthTexture;

    [Token(Token = "0x40058D7")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _lightTexture0;

    [Token(Token = "0x40058D8")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _lightPos;

    [Token(Token = "0x40058D9")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _myLightMatrix0;

    [Token(Token = "0x40058DA")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _worldViewProj;

    [Token(Token = "0x40058DB")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _worldView;

    [Token(Token = "0x40058DC")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _lightColor;

    [Token(Token = "0x40058DD")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _cosAngle;

    [Token(Token = "0x40058DE")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _planeD;

    [Token(Token = "0x40058DF")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _coneApex;

    [Token(Token = "0x40058E0")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _coneAxis;

    [Token(Token = "0x40058E1")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _myWorld2Shadow;

    [Token(Token = "0x40058E2")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _maxRayLength;

    [Token(Token = "0x40058E3")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _lightDir;

    [Token(Token = "0x40058E4")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _corners;

    [Token(Token = "0x40058E5")]
    [FieldOffset(Offset = "0x5C")]
    private static readonly int _shadowStrength;

    [Token(Token = "0x17000F0C")]
    public bool NeedToPrerender
    {
        [Token(Token = "0x60061CF")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060061CF nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NeedToPrerender__BackingField;
        }
        [Token(Token = "0x60061D0")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060061D0 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NeedToPrerender__BackingField = value;
        }
    }

    [Token(Token = "0x17000F0D")]
    public Light Light
    {
        [Token(Token = "0x60061D1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060061D1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._light;
        }
    }

    [Token(Token = "0x17000F0E")]
    public Material VolumetricMaterial
    {
        [Token(Token = "0x60061D2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060061D2 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x60061D3")]
    [Address(RVA = "0x203CF80", Offset = "0x203B980", VA = "0x18203CF80")]
    public static void RefreshAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D3 token=0x60061D3 RVA=0x203CF80");
    }

    [Token(Token = "0x60061D4")]
    [Address(RVA = "0x203D090", Offset = "0x203BA90", VA = "0x18203D090")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D4 token=0x60061D4 RVA=0x203D090");
    }

    [Token(Token = "0x60061D5")]
    [Address(RVA = "0x203D530", Offset = "0x203BF30", VA = "0x18203D530")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D5 token=0x60061D5 RVA=0x203D530");
    }

    [Token(Token = "0x60061D6")]
    [Address(RVA = "0x203D5A0", Offset = "0x203BFA0", VA = "0x18203D5A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D6 token=0x60061D6 RVA=0x203D5A0");
    }

    [Token(Token = "0x60061D7")]
    [Address(RVA = "0x203D660", Offset = "0x203C060", VA = "0x18203D660")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D7 token=0x60061D7 RVA=0x203D660");
    }

    [Token(Token = "0x60061D8")]
    [Address(RVA = "0xF68FD0", Offset = "0xF679D0", VA = "0x180F68FD0")]
    public void SetWeaponFlashlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D8 token=0x60061D8 RVA=0xF68FD0");
    }

    [Token(Token = "0x60061D9")]
    [Address(RVA = "0x203D720", Offset = "0x203C120", VA = "0x18203D720")]
    public void CheckIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061D9 token=0x60061D9 RVA=0x203D720");
    }

    [Token(Token = "0x60061DA")]
    [Address(RVA = "0x203D910", Offset = "0x203C310", VA = "0x18203D910")]
    private void CreateCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DA token=0x60061DA RVA=0x203D910");
    }

    [Token(Token = "0x60061DB")]
    [Address(RVA = "0x203DCC0", Offset = "0x203C6C0", VA = "0x18203DCC0")]
    private void ClearCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DB token=0x60061DB RVA=0x203DCC0");
    }

    [Token(Token = "0x60061DC")]
    [Address(RVA = "0x203DD30", Offset = "0x203C730", VA = "0x18203DD30")]
    private void CreateShaderAndMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DC token=0x60061DC RVA=0x203DD30");
    }

    [Token(Token = "0x60061DD")]
    [Address(RVA = "0x203DF40", Offset = "0x203C940", VA = "0x18203DF40")]
    private void SetDefaultValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DD token=0x60061DD RVA=0x203DF40");
    }

    [Token(Token = "0x60061DE")]
    [Address(RVA = "0x203E300", Offset = "0x203CD00", VA = "0x18203E300")]
    private void SetDefaultLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DE token=0x60061DE RVA=0x203E300");
    }

    [Token(Token = "0x60061DF")]
    [Address(RVA = "0x203E400", Offset = "0x203CE00", VA = "0x18203E400")]
    private void SetDynamicLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061DF token=0x60061DF RVA=0x203E400");
    }

    [Token(Token = "0x60061E0")]
    [Address(RVA = "0x203E500", Offset = "0x203CF00", VA = "0x18203E500")]
    public void VolumetricLightPreRender(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E0 token=0x60061E0 RVA=0x203E500");
    }

    [Token(Token = "0x60061E1")]
    [Address(RVA = "0x203E900", Offset = "0x203D300", VA = "0x18203E900")]
    private void SetDefaultPointLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E1 token=0x60061E1 RVA=0x203E900");
    }

    [Token(Token = "0x60061E2")]
    [Address(RVA = "0x203EBC0", Offset = "0x203D5C0", VA = "0x18203EBC0")]
    private void SetDynamicPointLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E2 token=0x60061E2 RVA=0x203EBC0");
    }

    [Token(Token = "0x60061E3")]
    [Address(RVA = "0x203F5D0", Offset = "0x203DFD0", VA = "0x18203F5D0")]
    private void SetupPointLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E3 token=0x60061E3 RVA=0x203F5D0");
    }

    [Token(Token = "0x60061E4")]
    [Address(RVA = "0x20404E0", Offset = "0x203EEE0", VA = "0x1820404E0")]
    private void SetDefaultSpotLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E4 token=0x60061E4 RVA=0x20404E0");
    }

    [Token(Token = "0x60061E5")]
    [Address(RVA = "0x2040FB0", Offset = "0x203F9B0", VA = "0x182040FB0")]
    private void SetDynamicSpotLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E5 token=0x60061E5 RVA=0x2040FB0");
    }

    [Token(Token = "0x60061E6")]
    [Address(RVA = "0x2041D40", Offset = "0x2040740", VA = "0x182041D40")]
    private void SetupSpotLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E6 token=0x60061E6 RVA=0x2041D40");
    }

    [Token(Token = "0x60061E7")]
    [Address(RVA = "0x2042B30", Offset = "0x2041530", VA = "0x182042B30")]
    private void SetDefaultDirectionalLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E7 token=0x60061E7 RVA=0x2042B30");
    }

    [Token(Token = "0x60061E8")]
    [Address(RVA = "0x2042DB0", Offset = "0x20417B0", VA = "0x182042DB0")]
    private void SetDynamicDirectionalLightValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E8 token=0x60061E8 RVA=0x2042DB0");
    }

    [Token(Token = "0x60061E9")]
    [Address(RVA = "0x2043070", Offset = "0x2041A70", VA = "0x182043070")]
    private void SetupDirectionalLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061E9 token=0x60061E9 RVA=0x2043070");
    }

    [Token(Token = "0x60061EA")]
    [Address(RVA = "0x2043EB0", Offset = "0x20428B0", VA = "0x182043EB0")]
    private bool IsCameraInPointLightBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061EA token=0x60061EA RVA=0x2043EB0");
    }

    [Token(Token = "0x60061EB")]
    [Address(RVA = "0x2044110", Offset = "0x2042B10", VA = "0x182044110")]
    private bool IsCameraInSpotLightBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061EB token=0x60061EB RVA=0x2044110");
    }

    [Token(Token = "0x60061EC")]
    [Address(RVA = "0x2044670", Offset = "0x2043070", VA = "0x182044670")]
    public VolumetricLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061EC token=0x60061EC RVA=0x2044670");
    }

    [Token(Token = "0x60061ED")]
    [Address(RVA = "0x20447A0", Offset = "0x20431A0", VA = "0x1820447A0")]
    static VolumetricLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061ED token=0x60061ED RVA=0x20447A0");
    }
}
