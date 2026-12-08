// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityStandardAssets.CinematicEffects;

[Token(Token = "0x200005E")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Cinematic/Ambient Occlusion")]
[ImageEffectAllowedInSceneView]
public class AmbientOcclusion : MonoBehaviour
{
    [Token(Token = "0x200005F")]
    private struct PropertyObserver
    {
        [Token(Token = "0x40002D0")]
        [FieldOffset(Offset = "0x0")]
        private bool _downsampling;

        [Token(Token = "0x40002D1")]
        [FieldOffset(Offset = "0x4")]
        private OcclusionSource _occlusionSource;

        [Token(Token = "0x40002D2")]
        [FieldOffset(Offset = "0x8")]
        private bool _ambientOnly;

        [Token(Token = "0x40002D3")]
        [FieldOffset(Offset = "0x9")]
        private bool _debug;

        [Token(Token = "0x40002D4")]
        [FieldOffset(Offset = "0xC")]
        private int _pixelWidth;

        [Token(Token = "0x40002D5")]
        [FieldOffset(Offset = "0x10")]
        private int _pixelHeight;

        [Token(Token = "0x6000177")]
        [Address(RVA = "0x6F6E30", Offset = "0x6F5830", VA = "0x1806F6E30")]
        public bool CheckNeedsReset(Settings setting, Camera camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000177 token=0x6000177 RVA=0x6F6E30");
        }

        [Token(Token = "0x6000178")]
        [Address(RVA = "0x6F6EC0", Offset = "0x6F58C0", VA = "0x1806F6EC0")]
        public void Update(Settings setting, Camera camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000178 token=0x6000178 RVA=0x6F6EC0");
        }
    }

    [Token(Token = "0x2000060")]
    public enum SampleCount
    {
        [Token(Token = "0x40002D7")]
        Lowest,

        [Token(Token = "0x40002D8")]
        Low,

        [Token(Token = "0x40002D9")]
        Medium,

        [Token(Token = "0x40002DA")]
        High,

        [Token(Token = "0x40002DB")]
        Variable,
    }

    [Token(Token = "0x2000061")]
    public enum OcclusionSource
    {
        [Token(Token = "0x40002DD")]
        DepthTexture,

        [Token(Token = "0x40002DE")]
        DepthNormalsTexture,

        [Token(Token = "0x40002DF")]
        GBuffer,
    }

    [Serializable]
    [Token(Token = "0x2000062")]
    public class Settings
    {
        [Token(Token = "0x40002E0")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        [Range(0f, 4f)]
        [Tooltip("Degree of darkness produced by the effect.")]
        public float intensity;

        [Token(Token = "0x40002E1")]
        [FieldOffset(Offset = "0x14")]
        [SerializeField]
        [Tooltip("Radius of sample points, which affects extent of darkened areas.")]
        public float radius;

        [Token(Token = "0x40002E2")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        [Tooltip("CutOff Distance.")]
        public float cutOffDistance;

        [Token(Token = "0x40002E3")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        [Tooltip("Number of sample points, which affects quality and performance.")]
        public SampleCount sampleCount;

        [Token(Token = "0x40002E4")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        [Tooltip("Determines the sample count when SampleCount.Variable is used.")]
        public int sampleCountValue;

        [Token(Token = "0x40002E5")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        [Tooltip("Halves the resolution of the effect to increase performance.")]
        public bool downsampling;

        [Token(Token = "0x40002E6")]
        [FieldOffset(Offset = "0x25")]
        [SerializeField]
        [Tooltip("If checked, the effect only affects ambient lighting.")]
        public bool ambientOnly;

        [Token(Token = "0x40002E7")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        [Tooltip("Source buffer on which the occlusion estimator is based.")]
        public OcclusionSource occlusionSource;

        [Token(Token = "0x40002E8")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        [Tooltip("Displays occlusion for debug purpose.")]
        public bool debug;

        [Token(Token = "0x1700001E")]
        public static Settings defaultSettings
        {
            [Token(Token = "0x6000179")]
            [Address(RVA = "0x6F7000", Offset = "0x6F5A00", VA = "0x1806F7000")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000179 token=0x6000179 RVA=0x6F7000"); }
        }

        [Token(Token = "0x600017A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017A token=0x600017A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40002C0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public Settings settings;

    [Token(Token = "0x40002C1")]
    [FieldOffset(Offset = "0x28")]
    public bool useTriangleBlit;

    [Token(Token = "0x40002C2")]
    [FieldOffset(Offset = "0x30")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x40002C3")]
    [FieldOffset(Offset = "0x38")]
    private MaterialPropertyBlock[] _prop;

    [Token(Token = "0x40002C4")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Shader _aoShader;

    [Token(Token = "0x40002C5")]
    [FieldOffset(Offset = "0x48")]
    private Material _aoMaterial;

    [Token(Token = "0x40002C6")]
    [FieldOffset(Offset = "0x50")]
    private CommandBuffer _aoCommands;

    [Token(Token = "0x40002C7")]
    [FieldOffset(Offset = "0x58")]
    private PropertyObserver propertyObserver;

    [Token(Token = "0x40002C8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Mesh _quadMesh;

    [Token(Token = "0x40002C9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurVector;

    [Token(Token = "0x40002CA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _occlusionTexture;

    [Token(Token = "0x40002CB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _intensity;

    [Token(Token = "0x40002CC")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _radius;

    [Token(Token = "0x40002CD")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _cutOffDistance;

    [Token(Token = "0x40002CE")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _targetScale;

    [Token(Token = "0x40002CF")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _sampleCount;

    [Token(Token = "0x1700000E")]
    public bool isAmbientOnlySupported
    {
        [Token(Token = "0x600015E")]
        [Address(RVA = "0x6F3060", Offset = "0x6F1A60", VA = "0x1806F3060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015E token=0x600015E RVA=0x6F3060"); }
    }

    [Token(Token = "0x1700000F")]
    public bool isGBufferAvailable
    {
        [Token(Token = "0x600015F")]
        [Address(RVA = "0x6F3160", Offset = "0x6F1B60", VA = "0x1806F3160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015F token=0x600015F RVA=0x6F3160"); }
    }

    [Token(Token = "0x17000010")]
    private float Intensity
    {
        [Token(Token = "0x6000160")]
        [Address(RVA = "0x6F3240", Offset = "0x6F1C40", VA = "0x1806F3240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000160 token=0x6000160 RVA=0x6F3240"); }
    }

    [Token(Token = "0x17000011")]
    private float Radius
    {
        [Token(Token = "0x6000161")]
        [Address(RVA = "0x6F3260", Offset = "0x6F1C60", VA = "0x1806F3260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000161 token=0x6000161 RVA=0x6F3260"); }
    }

    [Token(Token = "0x17000012")]
    private float CutOffDistance
    {
        [Token(Token = "0x6000162")]
        [Address(RVA = "0x6F3290", Offset = "0x6F1C90", VA = "0x1806F3290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000162 token=0x6000162 RVA=0x6F3290"); }
    }

    [Token(Token = "0x17000013")]
    private SampleCount AOSampleCount
    {
        [Token(Token = "0x6000163")]
        [Address(RVA = "0x6F32C0", Offset = "0x6F1CC0", VA = "0x1806F32C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000163 token=0x6000163 RVA=0x6F32C0"); }
    }

    [Token(Token = "0x17000014")]
    private int SampleCountValue
    {
        [Token(Token = "0x6000164")]
        [Address(RVA = "0x6F32E0", Offset = "0x6F1CE0", VA = "0x1806F32E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000164 token=0x6000164 RVA=0x6F32E0"); }
    }

    [Token(Token = "0x17000015")]
    private OcclusionSource AOOcclusionSource
    {
        [Token(Token = "0x6000165")]
        [Address(RVA = "0x6F3360", Offset = "0x6F1D60", VA = "0x1806F3360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000165 token=0x6000165 RVA=0x6F3360"); }
    }

    [Token(Token = "0x17000016")]
    private bool Downsampling
    {
        [Token(Token = "0x6000166")]
        [Address(RVA = "0x6F3480", Offset = "0x6F1E80", VA = "0x1806F3480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000166 token=0x6000166 RVA=0x6F3480"); }
    }

    [Token(Token = "0x17000017")]
    private bool AmbientOnly
    {
        [Token(Token = "0x6000167")]
        [Address(RVA = "0x6F34A0", Offset = "0x6F1EA0", VA = "0x1806F34A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000167 token=0x6000167 RVA=0x6F34A0"); }
    }

    [Token(Token = "0x17000018")]
    private RenderTextureFormat AOTextureFormat
    {
        [Token(Token = "0x6000168")]
        [Address(RVA = "0x6F35D0", Offset = "0x6F1FD0", VA = "0x1806F35D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000168 token=0x6000168 RVA=0x6F35D0"); }
    }

    [Token(Token = "0x17000019")]
    private Shader AOShader
    {
        [Token(Token = "0x6000169")]
        [Address(RVA = "0x6F35F0", Offset = "0x6F1FF0", VA = "0x1806F35F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000169 token=0x6000169 RVA=0x6F35F0"); }
    }

    [Token(Token = "0x1700001A")]
    private Material AOMaterial
    {
        [Token(Token = "0x600016A")]
        [Address(RVA = "0x6F3730", Offset = "0x6F2130", VA = "0x1806F3730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016A token=0x600016A RVA=0x6F3730"); }
    }

    [Token(Token = "0x1700001B")]
    private CommandBuffer AOCommands
    {
        [Token(Token = "0x600016B")]
        [Address(RVA = "0x6F3970", Offset = "0x6F2370", VA = "0x1806F3970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016B token=0x600016B RVA=0x6F3970"); }
    }

    [Token(Token = "0x1700001C")]
    private Camera TargetCamera
    {
        [Token(Token = "0x600016C")]
        [Address(RVA = "0x6F3A90", Offset = "0x6F2490", VA = "0x1806F3A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016C token=0x600016C RVA=0x6F3A90"); }
    }

    [Token(Token = "0x1700001D")]
    private Mesh QuadMesh
    {
        [Token(Token = "0x600016D")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016D token=0x600016D RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x600016E")]
    [Address(RVA = "0x6F3AE0", Offset = "0x6F24E0", VA = "0x1806F3AE0")]
    private void BuildAOCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016E token=0x600016E RVA=0x6F3AE0");
    }

    [Token(Token = "0x600016F")]
    [Address(RVA = "0x6F49B0", Offset = "0x6F33B0", VA = "0x1806F49B0")]
    private void ExecuteAOPass(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016F token=0x600016F RVA=0x6F49B0");
    }

    [Token(Token = "0x6000170")]
    [Address(RVA = "0x6F5E00", Offset = "0x6F4800", VA = "0x1806F5E00")]
    private void UpdateMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000170 token=0x6000170 RVA=0x6F5E00");
    }

    [Token(Token = "0x6000171")]
    [Address(RVA = "0x6F5FE0", Offset = "0x6F49E0", VA = "0x1806F5FE0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000171 token=0x6000171 RVA=0x6F5FE0");
    }

    [Token(Token = "0x6000172")]
    [Address(RVA = "0x6F66A0", Offset = "0x6F50A0", VA = "0x1806F66A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000172 token=0x6000172 RVA=0x6F66A0");
    }

    [Token(Token = "0x6000173")]
    [Address(RVA = "0x6F6940", Offset = "0x6F5340", VA = "0x1806F6940")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000173 token=0x6000173 RVA=0x6F6940");
    }

    [Token(Token = "0x6000174")]
    [Address(RVA = "0x6F6B00", Offset = "0x6F5500", VA = "0x1806F6B00")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000174 token=0x6000174 RVA=0x6F6B00");
    }

    [Token(Token = "0x6000175")]
    [Address(RVA = "0x6F6BB0", Offset = "0x6F55B0", VA = "0x1806F6BB0")]
    public AmbientOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000175 token=0x6000175 RVA=0x6F6BB0");
    }

    [Token(Token = "0x6000176")]
    [Address(RVA = "0x6F6CB0", Offset = "0x6F56B0", VA = "0x1806F6CB0")]
    static AmbientOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000176 token=0x6000176 RVA=0x6F6CB0");
    }
}
