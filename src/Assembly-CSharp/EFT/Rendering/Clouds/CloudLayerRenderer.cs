// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x200224B")]
internal class CloudLayerRenderer : CloudRenderer
{
    [Token(Token = "0x200224C")]
    private struct UpdateGuard
    {
        [Token(Token = "0x400C59E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly UpdateGuard Default;

        [Token(Token = "0x400C59F")]
        [FieldOffset(Offset = "0x0")]
        private int _lastFrame;

        [Token(Token = "0x600DCB5")]
        [Address(RVA = "0xC05AA0", Offset = "0xC044A0", VA = "0x180C05AA0")]
        public bool NeedUpdate(int currentFrame)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB5 token=0x600DCB5 RVA=0xC05AA0");
        }

        [Token(Token = "0x600DCB6")]
        [Address(RVA = "0xC05AB0", Offset = "0xC044B0", VA = "0x180C05AB0")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB6 token=0x600DCB6 RVA=0xC05AB0");
        }

        [Token(Token = "0x600DCB7")]
        [Address(RVA = "0xC05AC0", Offset = "0xC044C0", VA = "0x180C05AC0")]
        static UpdateGuard()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB7 token=0x600DCB7 RVA=0xC05AC0");
        }
    }

    [Token(Token = "0x200224D")]
    private class PrecomputationCache
    {
        [Token(Token = "0x200224E")]
        private class RefCountedData
        {
            [Token(Token = "0x400C5A2")]
            [FieldOffset(Offset = "0x10")]
            public int refCount;

            [Token(Token = "0x400C5A3")]
            [FieldOffset(Offset = "0x18")]
            public readonly PrecomputationData data;

            [Token(Token = "0x600DCBB")]
            [Address(RVA = "0xC06190", Offset = "0xC04B90", VA = "0x180C06190")]
            public RefCountedData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBB token=0x600DCBB RVA=0xC06190");
            }
        }

        [Token(Token = "0x400C5A0")]
        [FieldOffset(Offset = "0x10")]
        private readonly RenderingUtils.ObjectPool<RefCountedData> m_DataPool;

        [Token(Token = "0x400C5A1")]
        [FieldOffset(Offset = "0x18")]
        private readonly Dictionary<int, RefCountedData> m_CachedData;

        [Token(Token = "0x600DCB8")]
        [Address(RVA = "0xC05B00", Offset = "0xC04500", VA = "0x180C05B00")]
        public PrecomputationData Get(CloudLayer cloudLayer, int currentHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB8 token=0x600DCB8 RVA=0xC05B00");
        }

        [Token(Token = "0x600DCB9")]
        [Address(RVA = "0xC05CA0", Offset = "0xC046A0", VA = "0x180C05CA0")]
        public void Release(int hash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB9 token=0x600DCB9 RVA=0xC05CA0");
        }

        [Token(Token = "0x600DCBA")]
        [Address(RVA = "0xC05E50", Offset = "0xC04850", VA = "0x180C05E50")]
        public PrecomputationCache()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBA token=0x600DCBA RVA=0xC05E50");
        }
    }

    [Token(Token = "0x200224F")]
    private sealed class PrecomputationData
    {
        [Token(Token = "0x2002250")]
        private struct TextureCache
        {
            [Token(Token = "0x400C5AC")]
            [FieldOffset(Offset = "0x0")]
            private int width;

            [Token(Token = "0x400C5AD")]
            [FieldOffset(Offset = "0x4")]
            private int height;

            [Token(Token = "0x400C5AE")]
            [FieldOffset(Offset = "0x8")]
            private RenderTexture rt;

            [Token(Token = "0x600DCC1")]
            [Address(RVA = "0xC08290", Offset = "0xC06C90", VA = "0x180C08290")]
            public bool TryGet(int textureWidth, int textureHeight, ref RenderTexture texture)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC1 token=0x600DCC1 RVA=0xC08290");
            }

            [Token(Token = "0x600DCC2")]
            [Address(RVA = "0xC083C0", Offset = "0xC06DC0", VA = "0x180C083C0")]
            public void Cache(int textureWidth, int textureHeight, RenderTexture texture)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC2 token=0x600DCC2 RVA=0xC083C0");
            }
        }

        [Token(Token = "0x400C5A4")]
        [FieldOffset(Offset = "0x0")]
        private static TextureCache cloudTextureCache;

        [Token(Token = "0x400C5A5")]
        [FieldOffset(Offset = "0x10")]
        private static TextureCache cloudShadowsCache;

        [Token(Token = "0x400C5A6")]
        [FieldOffset(Offset = "0x10")]
        private bool initialized;

        [Token(Token = "0x400C5A7")]
        [FieldOffset(Offset = "0x14")]
        private int cloudTextureWidth;

        [Token(Token = "0x400C5A8")]
        [FieldOffset(Offset = "0x18")]
        private int cloudTextureHeight;

        [Token(Token = "0x400C5A9")]
        [FieldOffset(Offset = "0x1C")]
        private int cloudShadowsResolution;

        [Token(Token = "0x400C5AA")]
        [FieldOffset(Offset = "0x20")]
        public RenderTexture cloudTextureRT;

        [Token(Token = "0x400C5AB")]
        [FieldOffset(Offset = "0x28")]
        public RenderTexture cloudShadowsRT;

        [Token(Token = "0x600DCBC")]
        [Address(RVA = "0xC06220", Offset = "0xC04C20", VA = "0x180C06220")]
        public void Allocate(CloudLayer cloudLayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBC token=0x600DCBC RVA=0xC06220");
        }

        [Token(Token = "0x600DCBD")]
        [Address(RVA = "0xC06C20", Offset = "0xC05620", VA = "0x180C06C20")]
        public void Release()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBD token=0x600DCBD RVA=0xC06C20");
        }

        [Token(Token = "0x600DCBE")]
        [Address(RVA = "0xC06CA0", Offset = "0xC056A0", VA = "0x180C06CA0")]
        public bool InitIfNeeded(CloudLayer cloudLayer, Light sunLight, CommandBuffer cmd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBE token=0x600DCBE RVA=0xC06CA0");
        }

        [Token(Token = "0x600DCBF")]
        [Address(RVA = "0xC07610", Offset = "0xC06010", VA = "0x180C07610")]
        public void BakeCloudShadows(CloudLayer cloudLayer, Light sunLight, CommandBuffer cmd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCBF token=0x600DCBF RVA=0xC07610");
        }

        [Token(Token = "0x600DCC0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PrecomputationData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC0 token=0x600DCC0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400C58C")]
    [FieldOffset(Offset = "0x18")]
    private Material _cloudLayerMaterial;

    [Token(Token = "0x400C58D")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x400C58E")]
    [FieldOffset(Offset = "0x28")]
    private float _lastTime;

    [Token(Token = "0x400C58F")]
    [FieldOffset(Offset = "0x2C")]
    private int _lastPrecomputationParamHash;

    [Token(Token = "0x400C590")]
    [FieldOffset(Offset = "0x30")]
    private UpdateGuard _cacheGuard;

    [Token(Token = "0x400C591")]
    [FieldOffset(Offset = "0x34")]
    private UpdateGuard _shadowsGuard;

    [Token(Token = "0x400C592")]
    [FieldOffset(Offset = "0x38")]
    private UpdateGuard _textureGuard;

    [Token(Token = "0x400C593")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int CloudTextureID;

    [Token(Token = "0x400C594")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CloudShadowsID;

    [Token(Token = "0x400C595")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int CloudMapAid;

    [Token(Token = "0x400C596")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int AmbientProbeBufferID;

    [Token(Token = "0x400C597")]
    [FieldOffset(Offset = "0x10")]
    private static ComputeShader _bakeCloudTextureCs;

    [Token(Token = "0x400C598")]
    [FieldOffset(Offset = "0x18")]
    private static ComputeShader _bakeCloudShadowsCs;

    [Token(Token = "0x400C599")]
    [FieldOffset(Offset = "0x20")]
    private static int _bakeCloudTextureKernel;

    [Token(Token = "0x400C59A")]
    [FieldOffset(Offset = "0x24")]
    private static int _bakeCloudShadowsKernel;

    [Token(Token = "0x400C59B")]
    [FieldOffset(Offset = "0x40")]
    public readonly RenderTargetIdentifier[] MRTToRenderCloudOcclusion;

    [Token(Token = "0x400C59C")]
    [FieldOffset(Offset = "0x28")]
    private static readonly PrecomputationCache s_PrecomputationCache;

    [Token(Token = "0x400C59D")]
    [FieldOffset(Offset = "0x48")]
    private PrecomputationData m_PrecomputedData;

    [Token(Token = "0x17001FAF")]
    public RenderTargetIdentifier CloudTexture
    {
        [Token(Token = "0x600DCA7")]
        [Address(RVA = "0xC03AB0", Offset = "0xC024B0", VA = "0x180C03AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA7 token=0x600DCA7 RVA=0xC03AB0"); }
    }

    [Token(Token = "0x600DCA8")]
    [Address(RVA = "0xC03B20", Offset = "0xC02520", VA = "0x180C03B20", Slot = "4")]
    public override void Build()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA8 token=0x600DCA8 RVA=0xC03B20");
    }

    [Token(Token = "0x600DCA9")]
    [Address(RVA = "0xC03E00", Offset = "0xC02800", VA = "0x180C03E00", Slot = "5")]
    public override void Cleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA9 token=0x600DCA9 RVA=0xC03E00");
    }

    [Token(Token = "0x600DCAA")]
    [Address(RVA = "0xC04030", Offset = "0xC02A30", VA = "0x180C04030")]
    private bool UpdateCache(CloudLayer cloudLayer, Light sunLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAA token=0x600DCAA RVA=0xC04030");
    }

    [Token(Token = "0x600DCAB")]
    [Address(RVA = "0xC04160", Offset = "0xC02B60", VA = "0x180C04160", Slot = "8")]
    internal override bool DoUpdate(BuiltinSkyParameters builtinParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAB token=0x600DCAB RVA=0xC04160");
    }

    [Token(Token = "0x600DCAC")]
    [Address(RVA = "0xC04350", Offset = "0xC02D50", VA = "0x180C04350")]
    internal void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAC token=0x600DCAC RVA=0xC04350");
    }

    [Token(Token = "0x600DCAD")]
    [Address(RVA = "0xC043B0", Offset = "0xC02DB0", VA = "0x180C043B0", Slot = "6")]
    public override bool GetSunLightCookieParameters(
        CloudSettings settings,
        BuiltinSkyParameters parameters,
        out CookieParameters cookieParams
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAD token=0x600DCAD RVA=0xC043B0");
    }

    [Token(Token = "0x600DCAE")]
    [Address(RVA = "0xC044E0", Offset = "0xC02EE0", VA = "0x180C044E0", Slot = "7")]
    public override void RenderSunLightCookie(BuiltinSunCookieParameters builtinParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAE token=0x600DCAE RVA=0xC044E0");
    }

    [Token(Token = "0x600DCAF")]
    [Address(RVA = "0xC04630", Offset = "0xC03030", VA = "0x180C04630")]
    public bool UpdateTexture(BuiltinSunCookieParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCAF token=0x600DCAF RVA=0xC04630");
    }

    [Token(Token = "0x600DCB0")]
    [Address(RVA = "0xC046F0", Offset = "0xC030F0", VA = "0x180C046F0")]
    public bool UpdateTexture(BuiltinSkyParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB0 token=0x600DCB0 RVA=0xC046F0");
    }

    [Token(Token = "0x600DCB1")]
    [Address(RVA = "0xC047B0", Offset = "0xC031B0", VA = "0x180C047B0")]
    public bool UpdateTexture(CloudLayer settings, Light sunLight, CommandBuffer cmd, int frameIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB1 token=0x600DCB1 RVA=0xC047B0");
    }

    [Token(Token = "0x600DCB2")]
    [Address(RVA = "0xC04860", Offset = "0xC03260", VA = "0x180C04860", Slot = "11")]
    public override void RenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB2 token=0x600DCB2 RVA=0xC04860");
    }

    [Token(Token = "0x600DCB3")]
    [Address(RVA = "0xC05760", Offset = "0xC04160", VA = "0x180C05760")]
    public CloudLayerRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB3 token=0x600DCB3 RVA=0xC05760");
    }

    [Token(Token = "0x600DCB4")]
    [Address(RVA = "0xC05920", Offset = "0xC04320", VA = "0x180C05920")]
    static CloudLayerRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCB4 token=0x600DCB4 RVA=0xC05920");
    }
}
