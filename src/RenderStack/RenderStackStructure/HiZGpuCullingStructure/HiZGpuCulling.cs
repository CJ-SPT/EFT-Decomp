// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E0")]
public sealed class HiZGpuCulling : IHiZGpuCulling, IFeature
{
    [Token(Token = "0x20001E1")]
    internal readonly struct PyramidKernels
    {
        [Token(Token = "0x4000E49")]
        [FieldOffset(Offset = "0x0")]
        public readonly int Lower;

        [Token(Token = "0x4000E4A")]
        [FieldOffset(Offset = "0x8")]
        private readonly int[] _upper;

        [Token(Token = "0x4000E4B")]
        [FieldOffset(Offset = "0x10")]
        private readonly int _tail13;

        [Token(Token = "0x4000E4C")]
        [FieldOffset(Offset = "0x14")]
        private readonly int _tail14;

        [Token(Token = "0x6000D91")]
        [Address(RVA = "0x4B2F940", Offset = "0x4B2E340", VA = "0x184B2F940")]
        public PyramidKernels(ComputeShader compute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D91 token=0x6000D91 RVA=0x4B2F940");
        }

        [Token(Token = "0x6000D92")]
        [Address(RVA = "0x4B2FBA0", Offset = "0x4B2E5A0", VA = "0x184B2FBA0")]
        public int UpperFor(int maxMip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D92 token=0x6000D92 RVA=0x4B2FBA0");
        }

        [Token(Token = "0x6000D93")]
        [Address(RVA = "0x4B2FC80", Offset = "0x4B2E680", VA = "0x184B2FC80")]
        public int TailFor(int maxMip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D93 token=0x6000D93 RVA=0x4B2FC80");
        }
    }

    [Token(Token = "0x20001E2")]
    internal readonly struct CullingKernels
    {
        [Token(Token = "0x4000E4D")]
        [FieldOffset(Offset = "0x0")]
        public readonly int Sphere;

        [Token(Token = "0x4000E4E")]
        [FieldOffset(Offset = "0x4")]
        public readonly int Aabb;

        [Token(Token = "0x6000D94")]
        [Address(RVA = "0x4B2FD40", Offset = "0x4B2E740", VA = "0x184B2FD40")]
        public CullingKernels(ComputeShader compute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D94 token=0x6000D94 RVA=0x4B2FD40");
        }

        [Token(Token = "0x6000D95")]
        [Address(RVA = "0x4B2FDD0", Offset = "0x4B2E7D0", VA = "0x184B2FDD0")]
        public int KernelFor(GpuCullingShape shape)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D95 token=0x6000D95 RVA=0x4B2FDD0");
        }
    }

    [Token(Token = "0x4000E43")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<RenderStackStructure.Data.CameraType, HiZGpuCullingRenderer> _renderers;

    [Token(Token = "0x4000E44")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly HiZGpuCullingProfile Profile__BackingField;

    [Token(Token = "0x4000E45")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ComputeShader PyramidCompute__BackingField;

    [Token(Token = "0x4000E46")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly ComputeShader CullingCompute__BackingField;

    [Token(Token = "0x4000E47")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly PyramidKernels Pyramid__BackingField;

    [Token(Token = "0x4000E48")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly CullingKernels Culling__BackingField;

    [Token(Token = "0x170005AE")]
    public HiZGpuCullingProfile Profile
    {
        [Token(Token = "0x6000D83")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D83 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170005AF")]
    internal ComputeShader PyramidCompute
    {
        [Token(Token = "0x6000D84")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D84 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.PyramidCompute__BackingField;
        }
    }

    [Token(Token = "0x170005B0")]
    internal ComputeShader CullingCompute
    {
        [Token(Token = "0x6000D85")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D85 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CullingCompute__BackingField;
        }
    }

    [Token(Token = "0x170005B1")]
    internal PyramidKernels Pyramid
    {
        [Token(Token = "0x6000D86")]
        [Address(RVA = "0xCC4090", Offset = "0xCC2A90", VA = "0x180CC4090")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D86 token=0x6000D86 RVA=0xCC4090"); }
    }

    [Token(Token = "0x170005B2")]
    internal CullingKernels Culling
    {
        [Token(Token = "0x6000D87")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D87 token=0x6000D87 RVA=0x718780"); }
    }

    [Token(Token = "0x170005B3")]
    private static bool IsSupportedBackend
    {
        [Token(Token = "0x6000D90")]
        [Address(RVA = "0x4B2F8A0", Offset = "0x4B2E2A0", VA = "0x184B2F8A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D90 token=0x6000D90 RVA=0x4B2F8A0"); }
    }

    [Token(Token = "0x6000D88")]
    [Address(RVA = "0x4B2F020", Offset = "0x4B2DA20", VA = "0x184B2F020")]
    public HiZGpuCulling(HiZGpuCullingProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D88 token=0x6000D88 RVA=0x4B2F020");
    }

    [Token(Token = "0x6000D89")]
    [Address(RVA = "0x4B2F2E0", Offset = "0x4B2DCE0", VA = "0x184B2F2E0", Slot = "4")]
    public bool TryGetForCamera(RenderStackStructure.Data.CameraType cameraType, out IHiZCameraCulling culling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D89 token=0x6000D89 RVA=0x4B2F2E0");
    }

    [Token(Token = "0x6000D8A")]
    [Address(RVA = "0x4B2F4D0", Offset = "0x4B2DED0", VA = "0x184B2F4D0", Slot = "5")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8A token=0x6000D8A RVA=0x4B2F4D0");
    }

    [Token(Token = "0x6000D8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8B token=0x6000D8B RVA=0x6C2000");
    }

    [Token(Token = "0x6000D8C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8C token=0x6000D8C RVA=0x6C2000");
    }

    [Token(Token = "0x6000D8D")]
    [Address(RVA = "0x4B2F5D0", Offset = "0x4B2DFD0", VA = "0x184B2F5D0", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8D token=0x6000D8D RVA=0x4B2F5D0");
    }

    [Token(Token = "0x6000D8E")]
    [Address(RVA = "0x4B2F620", Offset = "0x4B2E020", VA = "0x184B2F620")]
    internal void RegisterRenderer(RenderStackStructure.Data.CameraType cameraType, HiZGpuCullingRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8E token=0x6000D8E RVA=0x4B2F620");
    }

    [Token(Token = "0x6000D8F")]
    [Address(RVA = "0x4B2F750", Offset = "0x4B2E150", VA = "0x184B2F750")]
    internal void UnregisterRenderer(RenderStackStructure.Data.CameraType cameraType, HiZGpuCullingRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D8F token=0x6000D8F RVA=0x4B2F750");
    }
}
