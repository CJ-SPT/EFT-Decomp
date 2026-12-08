// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000EF2")]
public class MBOITParticlesManager
{
    [Token(Token = "0x2000EF3")]
    private struct VertexStruct
    {
        [Token(Token = "0x4005CD5")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 color;

        [Token(Token = "0x4005CD6")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 pos;

        [Token(Token = "0x4005CD7")]
        [FieldOffset(Offset = "0x20")]
        public Vector4 uv0;

        [Token(Token = "0x4005CD8")]
        [FieldOffset(Offset = "0x30")]
        public Vector4 uv1;

        [Token(Token = "0x4005CD9")]
        [FieldOffset(Offset = "0x40")]
        public Vector2 distortAndFog;

        [Token(Token = "0x4005CDA")]
        [FieldOffset(Offset = "0x48")]
        public Vector4 projPos;
    }

    [Token(Token = "0x2000EF4")]
    private struct DrawParams
    {
        [Token(Token = "0x4005CDB")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _MainTex_ST;

        [Token(Token = "0x4005CDC")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 _TintColor;

        [Token(Token = "0x4005CDD")]
        [FieldOffset(Offset = "0x20")]
        public Vector4 _IndoorTintColor;

        [Token(Token = "0x4005CDE")]
        [FieldOffset(Offset = "0x30")]
        public float _AnimationSpeed;

        [Token(Token = "0x4005CDF")]
        [FieldOffset(Offset = "0x34")]
        public float _Distortion;

        [Token(Token = "0x4005CE0")]
        [FieldOffset(Offset = "0x38")]
        public float _InvFade;

        [Token(Token = "0x4005CE1")]
        [FieldOffset(Offset = "0x3C")]
        public uint _MainTexArrayOffset;

        [Token(Token = "0x4005CE2")]
        [FieldOffset(Offset = "0x40")]
        public uint _NoiseTexArrayOffset;

        [Token(Token = "0x4005CE3")]
        [FieldOffset(Offset = "0x44")]
        public float _Indoor;

        [Token(Token = "0x60065BF")]
        [Address(RVA = "0x2099F20", Offset = "0x2098920", VA = "0x182099F20")]
        public void SetIndoorPropertiesForce(Vector4 indoorTintColor, float indoor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BF token=0x60065BF RVA=0x2099F20");
        }
    }

    [Token(Token = "0x2000EF5")]
    private struct IndirectDrawArgs
    {
        [Token(Token = "0x4005CE4")]
        [FieldOffset(Offset = "0x0")]
        public int vertexCountPerInstance;

        [Token(Token = "0x4005CE5")]
        [FieldOffset(Offset = "0x4")]
        public int instanceCount;

        [Token(Token = "0x4005CE6")]
        [FieldOffset(Offset = "0x8")]
        public int startVertex;

        [Token(Token = "0x4005CE7")]
        [FieldOffset(Offset = "0xC")]
        public int startInstance;
    }

    [Token(Token = "0x2000EF6")]
    private struct IndirectDispatchArgs
    {
        [Token(Token = "0x4005CE8")]
        [FieldOffset(Offset = "0x0")]
        public int groupsX;

        [Token(Token = "0x4005CE9")]
        [FieldOffset(Offset = "0x4")]
        public int groupsY;

        [Token(Token = "0x4005CEA")]
        [FieldOffset(Offset = "0x8")]
        public int groupsZ;
    }

    [Token(Token = "0x2000EF7")]
    private struct GlobalOffsets
    {
        [Token(Token = "0x4005CEB")]
        [FieldOffset(Offset = "0x0")]
        public uint DrawParamsOffset;

        [Token(Token = "0x4005CEC")]
        [FieldOffset(Offset = "0x4")]
        public uint ShaderIndex;
    }

    [Token(Token = "0x2000EF8")]
    private struct DynamicSystem
    {
        [Token(Token = "0x4005CED")]
        [FieldOffset(Offset = "0x0")]
        public ParticleSystem ParticleSystem;

        [Token(Token = "0x4005CEE")]
        [FieldOffset(Offset = "0x8")]
        public int MaxParticles;
    }

    [Token(Token = "0x2000EF9")]
    private struct PerShaderData
    {
        [Token(Token = "0x4005CEF")]
        [FieldOffset(Offset = "0x0")]
        public int DrawArgsOffset;

        [Token(Token = "0x4005CF0")]
        [FieldOffset(Offset = "0x8")]
        public Material Material;

        [Token(Token = "0x4005CF1")]
        [FieldOffset(Offset = "0x10")]
        public HashSet<ParticleSystem> ParticleSystems;

        [Token(Token = "0x4005CF2")]
        [FieldOffset(Offset = "0x18")]
        public ResizableVertexBuffer ParticlesBuffers;
    }

    [Token(Token = "0x2000EFA")]
    private struct CopyTexturesJob
    {
        [Token(Token = "0x4005CF3")]
        [FieldOffset(Offset = "0x0")]
        public Texture2D noiseTexture;

        [Token(Token = "0x4005CF4")]
        [FieldOffset(Offset = "0x8")]
        public Texture2D mainTexture;

        [Token(Token = "0x4005CF5")]
        [FieldOffset(Offset = "0x10")]
        public int drawParamsIndex;
    }

    [Token(Token = "0x2000EFB")]
    private class TextureArrayHolder
    {
        [Token(Token = "0x4005CF6")]
        [FieldOffset(Offset = "0x10")]
        private RenderTexture _storage;

        [Token(Token = "0x4005CF7")]
        [FieldOffset(Offset = "0x18")]
        private List<bool> _emptyLayer;

        [Token(Token = "0x4005CF8")]
        [FieldOffset(Offset = "0x20")]
        private ComputeShader _copyShader;

        [Token(Token = "0x4005CF9")]
        [FieldOffset(Offset = "0x28")]
        private Action _textureIsRecreatedAction;

        [Token(Token = "0x4005CFA")]
        [FieldOffset(Offset = "0x30")]
        private List<RenderTexture> _garbageTextures;

        [Token(Token = "0x4005CFB")]
        [FieldOffset(Offset = "0x38")]
        private Dictionary<Texture2D, int> _existingTextures;

        [Token(Token = "0x17000FBE")]
        public RenderTexture Storage
        {
            [Token(Token = "0x60065C0")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get
            {
                // Reimplemented token=0x060065C0 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._storage;
            }
        }

        [Token(Token = "0x60065C1")]
        [Address(RVA = "0x2099F30", Offset = "0x2098930", VA = "0x182099F30")]
        public TextureArrayHolder(int resolution, int initialLayers, ComputeShader copyShader, Action textureIsRecreated)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C1 token=0x60065C1 RVA=0x2099F30");
        }

        [Token(Token = "0x60065C2")]
        [Address(RVA = "0x209A4F0", Offset = "0x2098EF0", VA = "0x18209A4F0")]
        public void ReserveTextureSpace(int count, CommandBuffer cmdBuf)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C2 token=0x60065C2 RVA=0x209A4F0");
        }

        [Token(Token = "0x60065C3")]
        [Address(RVA = "0x209AE10", Offset = "0x2099810", VA = "0x18209AE10")]
        public int ContainsTexture(Texture2D texture)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C3 token=0x60065C3 RVA=0x209AE10");
        }

        [Token(Token = "0x60065C4")]
        [Address(RVA = "0x209AF60", Offset = "0x2099960", VA = "0x18209AF60")]
        public int AddTexture(CommandBuffer cmdBuf, Texture2D texture)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C4 token=0x60065C4 RVA=0x209AF60");
        }

        [Token(Token = "0x60065C5")]
        [Address(RVA = "0x209B6D0", Offset = "0x209A0D0", VA = "0x18209B6D0")]
        public int CopyTexture(CommandBuffer cmdBuf, Texture2D texture, int copyTo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C5 token=0x60065C5 RVA=0x209B6D0");
        }

        [Token(Token = "0x60065C6")]
        [Address(RVA = "0x209BCA0", Offset = "0x209A6A0", VA = "0x18209BCA0")]
        public void RemoveTexture(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C6 token=0x60065C6 RVA=0x209BCA0");
        }

        [Token(Token = "0x60065C7")]
        [Address(RVA = "0x209BD20", Offset = "0x209A720", VA = "0x18209BD20")]
        public void ProcessDelayedJobs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065C7 token=0x60065C7 RVA=0x209BD20");
        }
    }

    [Token(Token = "0x2000EFC")]
    private class ResizableVertexBuffer
    {
        [Token(Token = "0x2000EFD")]
        private struct ArrayChunk
        {
            [Token(Token = "0x4005D03")]
            [FieldOffset(Offset = "0x0")]
            public int offset;

            [Token(Token = "0x4005D04")]
            [FieldOffset(Offset = "0x4")]
            public int count;
        }

        [Token(Token = "0x4005CFC")]
        [FieldOffset(Offset = "0x10")]
        private ComputeBuffer _particlesVerticesGlobal;

        [Token(Token = "0x4005CFD")]
        [FieldOffset(Offset = "0x18")]
        private ComputeBuffer _particlesOffsetsGlobal;

        [Token(Token = "0x4005CFE")]
        [FieldOffset(Offset = "0x20")]
        private List<ArrayChunk> _availableChunks;

        [Token(Token = "0x4005CFF")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<ParticleSystem, ArrayChunk> _memoryInUse;

        [Token(Token = "0x4005D00")]
        [FieldOffset(Offset = "0x30")]
        private int _incrementSize;

        [Token(Token = "0x4005D01")]
        [FieldOffset(Offset = "0x38")]
        private string _offsetsName;

        [Token(Token = "0x4005D02")]
        [FieldOffset(Offset = "0x40")]
        private string _verticesNames;

        [Token(Token = "0x17000FBF")]
        public ComputeBuffer ParticlesVertices
        {
            [Token(Token = "0x60065C8")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get
            {
                // Reimplemented token=0x060065C8 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._particlesVerticesGlobal;
            }
        }

        [Token(Token = "0x17000FC0")]
        public ComputeBuffer ParticlesOffsets
        {
            [Token(Token = "0x60065C9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get
            {
                // Reimplemented token=0x060065C9 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._particlesOffsetsGlobal;
            }
        }

        [Token(Token = "0x60065CA")]
        [Address(RVA = "0x209BF90", Offset = "0x209A990", VA = "0x18209BF90")]
        public ResizableVertexBuffer(
            int initialSize,
            int incrementSize,
            int vertexStride,
            int offsetStride,
            string offsetsName,
            string verticesName
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065CA token=0x60065CA RVA=0x209BF90");
        }

        [Token(Token = "0x60065CB")]
        [Address(RVA = "0x209C530", Offset = "0x209AF30", VA = "0x18209C530")]
        public bool HasData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065CB token=0x60065CB RVA=0x209C530");
        }

        [Token(Token = "0x60065CC")]
        [Address(RVA = "0x209C580", Offset = "0x209AF80", VA = "0x18209C580")]
        public void Cleanup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065CC token=0x60065CC RVA=0x209C580");
        }

        [Token(Token = "0x60065CD")]
        [Address(RVA = "0x209C5C0", Offset = "0x209AFC0", VA = "0x18209C5C0")]
        public void AddParticleSystem(ParticleSystem ps, out int outOffset, out int outCount, out bool outNeedToRebingBuffers)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065CD token=0x60065CD RVA=0x209C5C0");
        }

        [Token(Token = "0x60065CE")]
        [Address(RVA = "0x209CDB0", Offset = "0x209B7B0", VA = "0x18209CDB0")]
        public void RemoveParticleSystem(ParticleSystem ps)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065CE token=0x60065CE RVA=0x209CDB0");
        }
    }

    [Token(Token = "0x2000EFE")]
    private struct MiscData
    {
        [Token(Token = "0x4005D05")]
        [FieldOffset(Offset = "0x0")]
        public ParticleSystemRenderer renderer;

        [Token(Token = "0x4005D06")]
        [FieldOffset(Offset = "0x8")]
        public Material material;

        [Token(Token = "0x4005D07")]
        [FieldOffset(Offset = "0x10")]
        public int renderArgsOffset;

        [Token(Token = "0x4005D08")]
        [FieldOffset(Offset = "0x14")]
        public int drawParamsOffset;
    }

    [Token(Token = "0x4005CBE")]
    [FieldOffset(Offset = "0x10")]
    private ResizableVertexBuffer _globalVertexBuffer;

    [Token(Token = "0x4005CBF")]
    [FieldOffset(Offset = "0x18")]
    private ComputeBuffer _indirectDataBufferGlobal;

    [Token(Token = "0x4005CC0")]
    [FieldOffset(Offset = "0x20")]
    private ComputeBuffer _indirectDataBufferLocal;

    [Token(Token = "0x4005CC1")]
    [FieldOffset(Offset = "0x28")]
    private ComputeBuffer _drawParamsBuffer;

    [Token(Token = "0x4005CC2")]
    [FieldOffset(Offset = "0x30")]
    private ComputeBuffer _indirectDispatchArgs;

    [Token(Token = "0x4005CC3")]
    [FieldOffset(Offset = "0x38")]
    private List<IndirectDrawArgs> _indirectData;

    [Token(Token = "0x4005CC4")]
    [FieldOffset(Offset = "0x40")]
    private List<int> _availableIndirectData;

    [Token(Token = "0x4005CC5")]
    [FieldOffset(Offset = "0x48")]
    private List<DrawParams> _drawParamsData;

    [Token(Token = "0x4005CC6")]
    [FieldOffset(Offset = "0x50")]
    private List<int> _availableDrawParamsData;

    [Token(Token = "0x4005CC7")]
    [FieldOffset(Offset = "0x58")]
    private List<DynamicSystem> _dynamicSystems;

    [Token(Token = "0x4005CC8")]
    [FieldOffset(Offset = "0x60")]
    private int _incrementSize;

    [Token(Token = "0x4005CC9")]
    [FieldOffset(Offset = "0x68")]
    private ComputeShader _particlesIndirectArgsCleaner;

    [Token(Token = "0x4005CCA")]
    [FieldOffset(Offset = "0x70")]
    private ComputeShader _renderDataCopyShader;

    [Token(Token = "0x4005CCB")]
    [FieldOffset(Offset = "0x78")]
    private TextureArrayHolder _noiseTexture2DArray;

    [Token(Token = "0x4005CCC")]
    [FieldOffset(Offset = "0x80")]
    private TextureArrayHolder _mainTexTexture2DArray;

    [Token(Token = "0x4005CCD")]
    [FieldOffset(Offset = "0x88")]
    private Dictionary<string, PerShaderData> _perShaderData;

    [Token(Token = "0x4005CCE")]
    [FieldOffset(Offset = "0x90")]
    private List<PerShaderData> _drawInfo;

    [Token(Token = "0x4005CCF")]
    [FieldOffset(Offset = "0x98")]
    private List<CopyTexturesJob> _copyTexturesJobs;

    [Token(Token = "0x4005CD0")]
    [FieldOffset(Offset = "0x0")]
    private static ComputeBufferType _bufferType;

    [Token(Token = "0x4005CD1")]
    [FieldOffset(Offset = "0xA0")]
    private Dictionary<ParticleSystem, MiscData> _rendereres;

    [Token(Token = "0x4005CD2")]
    [FieldOffset(Offset = "0xA8")]
    private int _buffersInitialSize;

    [Token(Token = "0x4005CD3")]
    private const string ParticlesBeforeRenderMarker = "MBOIT Particles Before Render";

    [Token(Token = "0x4005CD4")]
    private const string IndirectDataCleanupMarker = "Clear Particles Indirect Data";

    [Token(Token = "0x17000FBB")]
    public ComputeBuffer ParticlesVertices
    {
        [Token(Token = "0x60065A7")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A7 token=0x60065A7 RVA=0xC93B80"); }
    }

    [Token(Token = "0x17000FBC")]
    public ComputeBuffer ParticlesOffsets
    {
        [Token(Token = "0x60065A8")]
        [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A8 token=0x60065A8 RVA=0xC93BA0"); }
    }

    [Token(Token = "0x17000FBD")]
    public ComputeBuffer IndirectDataBuffer
    {
        [Token(Token = "0x60065A9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060065A9 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._indirectDataBufferGlobal;
        }
    }

    [Token(Token = "0x60065AA")]
    [Address(RVA = "0x20944B0", Offset = "0x2092EB0", VA = "0x1820944B0")]
    public MBOITParticlesManager(
        int initialSize,
        int incrementSize,
        ComputeShader particlesIndirectArgsCleaner,
        ComputeShader texturesCopyShader,
        ComputeShader renderDataCopyShader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AA token=0x60065AA RVA=0x20944B0");
    }

    [Token(Token = "0x60065AB")]
    [Address(RVA = "0x2095470", Offset = "0x2093E70", VA = "0x182095470")]
    public void Cleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AB token=0x60065AB RVA=0x2095470");
    }

    [Token(Token = "0x60065AC")]
    [Address(RVA = "0x20956B0", Offset = "0x20940B0", VA = "0x1820956B0")]
    public void AddParticleSystem(ParticleSystem ps, bool isDynamic = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AC token=0x60065AC RVA=0x20956B0");
    }

    [Token(Token = "0x60065AD")]
    [Address(RVA = "0x20963A0", Offset = "0x2094DA0", VA = "0x1820963A0")]
    public void UpdateParticleSystemMaterial(ParticleSystem ps, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AD token=0x60065AD RVA=0x20963A0");
    }

    [Token(Token = "0x60065AE")]
    [Address(RVA = "0x2096670", Offset = "0x2095070", VA = "0x182096670")]
    private void ApplyIndoorProperties(Material material, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AE token=0x60065AE RVA=0x2096670");
    }

    [Token(Token = "0x60065AF")]
    [Address(RVA = "0x20967B0", Offset = "0x20951B0", VA = "0x1820967B0")]
    private int AddRenderArgs(int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065AF token=0x60065AF RVA=0x20967B0");
    }

    [Token(Token = "0x60065B0")]
    [Address(RVA = "0x2096D70", Offset = "0x2095770", VA = "0x182096D70")]
    private int AddDrawParams(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B0 token=0x60065B0 RVA=0x2096D70");
    }

    [Token(Token = "0x60065B1")]
    [Address(RVA = "0x2097370", Offset = "0x2095D70", VA = "0x182097370")]
    private DrawParams MakeDrawParamsFromMaterial(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B1 token=0x60065B1 RVA=0x2097370");
    }

    [Token(Token = "0x60065B2")]
    [Address(RVA = "0x20978A0", Offset = "0x20962A0", VA = "0x1820978A0")]
    private int ShaderIndexFromDrawArgsOffset(int argsOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B2 token=0x60065B2 RVA=0x20978A0");
    }

    [Token(Token = "0x60065B3")]
    [Address(RVA = "0x20978B0", Offset = "0x20962B0", VA = "0x1820978B0")]
    public void BeforeRendering(CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B3 token=0x60065B3 RVA=0x20978B0");
    }

    [Token(Token = "0x60065B4")]
    [Address(RVA = "0x2097FE0", Offset = "0x20969E0", VA = "0x182097FE0")]
    public void ProcessJobs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B4 token=0x60065B4 RVA=0x2097FE0");
    }

    [Token(Token = "0x60065B5")]
    [Address(RVA = "0x2098A60", Offset = "0x2097460", VA = "0x182098A60")]
    private void ReAssignGlobalVertexBufferToMPBs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B5 token=0x60065B5 RVA=0x2098A60");
    }

    [Token(Token = "0x60065B6")]
    [Address(RVA = "0x2098CF0", Offset = "0x20976F0", VA = "0x182098CF0")]
    private void ReAssignLocalVertexBufferToMPBs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B6 token=0x60065B6 RVA=0x2098CF0");
    }

    [Token(Token = "0x60065B7")]
    [Address(RVA = "0x2098F70", Offset = "0x2097970", VA = "0x182098F70")]
    public void ReAssignDrawArgsBufferToMPBs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B7 token=0x60065B7 RVA=0x2098F70");
    }

    [Token(Token = "0x60065B8")]
    [Address(RVA = "0x2099160", Offset = "0x2097B60", VA = "0x182099160")]
    public void ReAssignDrawParamsBuffersToMPBs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B8 token=0x60065B8 RVA=0x2099160");
    }

    [Token(Token = "0x60065B9")]
    [Address(RVA = "0x2099350", Offset = "0x2097D50", VA = "0x182099350")]
    private void MainTextureArrayIsReCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065B9 token=0x60065B9 RVA=0x2099350");
    }

    [Token(Token = "0x60065BA")]
    [Address(RVA = "0x2099550", Offset = "0x2097F50", VA = "0x182099550")]
    private void NoiseTextureArrayIsReCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BA token=0x60065BA RVA=0x2099550");
    }

    [Token(Token = "0x60065BB")]
    [Address(RVA = "0x2099750", Offset = "0x2098150", VA = "0x182099750")]
    public void RemoveParticleSystem(ParticleSystem ps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BB token=0x60065BB RVA=0x2099750");
    }

    [Token(Token = "0x60065BC")]
    [Address(RVA = "0x2099A70", Offset = "0x2098470", VA = "0x182099A70")]
    public void RenderParticles(CommandBuffer cmdBuf, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BC token=0x60065BC RVA=0x2099A70");
    }

    [Token(Token = "0x60065BD")]
    [Address(RVA = "0x2099CF0", Offset = "0x20986F0", VA = "0x182099CF0")]
    public void ClearIndirectDrawData(CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BD token=0x60065BD RVA=0x2099CF0");
    }

    [Token(Token = "0x60065BE")]
    [Address(RVA = "0x2099EE0", Offset = "0x20988E0", VA = "0x182099EE0")]
    static MBOITParticlesManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065BE token=0x60065BE RVA=0x2099EE0");
    }
}
