// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x2001336")]
public class GPUInstancerSettings : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2001337")]
    public class GPUIRenderingSettings
    {
        [Token(Token = "0x4007619")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GPUIPlatform platform;

        [Token(Token = "0x400761A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public GPUIMatrixHandlingType matrixHandlingType;

        [Token(Token = "0x400761B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GPUIComputeThreadCount computeThreadCount;

        [Token(Token = "0x6007CA0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GPUIRenderingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA0 token=0x6007CA0 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001338")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400761C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400761D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<GPUInstancerSettingsExtension> _003C_003E9__33_0;

        [Token(Token = "0x6007CA1")]
        [Address(RVA = "0x22A3350", Offset = "0x22A1D50", VA = "0x1822A3350")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA1 token=0x6007CA1 RVA=0x22A3350");
        }

        [Token(Token = "0x6007CA2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA2 token=0x6007CA2 RVA=0x6C2000");
        }

        [Token(Token = "0x6007CA3")]
        [Address(RVA = "0x22A33F0", Offset = "0x22A1DF0", VA = "0x1822A33F0")]
        internal bool _003CAddExtension_003Eb__33_0(GPUInstancerSettingsExtension ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CA3 token=0x6007CA3 RVA=0x22A33F0");
        }
    }

    [Token(Token = "0x40075F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public float versionNo;

    [Token(Token = "0x40075F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public GPUInstancerShaderBindings shaderBindings;

    [Token(Token = "0x40075FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public GPUInstancerBillboardAtlasBindings billboardAtlasBindings;

    [Token(Token = "0x40075FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public ShaderVariantCollection shaderVariantCollection;

    [Token(Token = "0x40075FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public bool packagesLoaded;

    [Token(Token = "0x40075FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    public bool isHDRP;

    [Token(Token = "0x40075FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
    public bool isLWRP;

    [Token(Token = "0x40075FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B")]
    public bool isShaderGraphPresent;

    [Token(Token = "0x4007600")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public int instancingBoundsSize;

    [Token(Token = "0x4007601")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public float MAX_DETAIL_DISTANCE;

    [Token(Token = "0x4007602")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public float MAX_TREE_DISTANCE;

    [Token(Token = "0x4007603")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public float MAX_PREFAB_DISTANCE;

    [Token(Token = "0x4007604")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public int MAX_PREFAB_EXTRA_BUFFER_SIZE;

    [Token(Token = "0x4007605")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Vector2Int DEFAULT_DETAIL_DISTANCE;

    [Token(Token = "0x4007606")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public Vector2Int DEFAULT_DETAIL_CELL_SIZE;

    [Token(Token = "0x4007607")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public Vector2 DEFAULT_DETAIL_DENSITY_FACTOR;

    [Token(Token = "0x4007608")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Vector2 DEFAULT_FRUSTUM_OFFSET;

    [Token(Token = "0x4007609")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public bool DEFAULT_USE_DENSITY_MASK;

    [Token(Token = "0x400760A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    public float DEFAULT_GRASS_SHADOW_DISTANCE;

    [Token(Token = "0x400760B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public bool useCustomPreviewBackgroundColor;

    [Token(Token = "0x400760C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    public Color previewBackgroundColor;

    [Token(Token = "0x400760D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public bool disableAutoGenerateBillboards;

    [Token(Token = "0x400760E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8D")]
    public bool disableShaderVariantCollection;

    [Token(Token = "0x400760F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8E")]
    public bool disableInstanceCountWarning;

    [Token(Token = "0x4007610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8F")]
    public bool disableAutoShaderConversion;

    [Token(Token = "0x4007611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public bool disableAutoVariantHandling;

    [Token(Token = "0x4007612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    public bool testBothEyesForVROcclusion;

    [Token(Token = "0x4007613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    public int vrRenderingMode;

    [Token(Token = "0x4007614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public List<GPUInstancerSettingsExtension> extensionSettings;

    [Token(Token = "0x4007615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public List<GPUIRenderingSettings> renderingSettingPresets;

    [Token(Token = "0x4007616")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public bool hasCustomRenderingSettings;

    [Token(Token = "0x4007617")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public GPUIRenderingSettings customRenderingSettings;

    [Token(Token = "0x4007618")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public GPUIOcclusionCullingType occlusionCullingType;

    [Token(Token = "0x6007C8D")]
    [Address(RVA = "0x22A2130", Offset = "0x22A0B30", VA = "0x1822A2130")]
    public int GetDefaultDetailDistance(bool isOptic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8D token=0x6007C8D RVA=0x22A2130");
    }

    [Token(Token = "0x6007C8E")]
    [Address(RVA = "0x22A2140", Offset = "0x22A0B40", VA = "0x1822A2140")]
    public float GetDefaultFrustumOffset(bool isOptic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8E token=0x6007C8E RVA=0x22A2140");
    }

    [Token(Token = "0x6007C8F")]
    [Address(RVA = "0x22A2150", Offset = "0x22A0B50", VA = "0x1822A2150")]
    public int GetDefaultDetailCellSize(bool isOptic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C8F token=0x6007C8F RVA=0x22A2150");
    }

    [Token(Token = "0x6007C90")]
    [Address(RVA = "0x22A2160", Offset = "0x22A0B60", VA = "0x1822A2160")]
    public float GetDefaultDetailDensity(Terrain terrain, bool isOptic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C90 token=0x6007C90 RVA=0x22A2160");
    }

    [Token(Token = "0x6007C91")]
    [Address(RVA = "0x22A2230", Offset = "0x22A0C30", VA = "0x1822A2230")]
    public void AddExtension(GPUInstancerSettingsExtension extension)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C91 token=0x6007C91 RVA=0x22A2230");
    }

    [Token(Token = "0x6007C92")]
    [Address(RVA = "0x22A2600", Offset = "0x22A1000", VA = "0x1822A2600")]
    public static GPUInstancerSettings GetDefaultGPUInstancerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C92 token=0x6007C92 RVA=0x22A2600");
    }

    [Token(Token = "0x6007C93")]
    [Address(RVA = "0x22A26B0", Offset = "0x22A10B0", VA = "0x1822A26B0", Slot = "4")]
    public virtual void SetDefultBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C93 token=0x6007C93 RVA=0x22A26B0");
    }

    [Token(Token = "0x6007C94")]
    [Address(RVA = "0x22A2940", Offset = "0x22A1340", VA = "0x1822A2940", Slot = "5")]
    public virtual void SetDefaultGPUInstancerShaderBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C94 token=0x6007C94 RVA=0x22A2940");
    }

    [Token(Token = "0x6007C95")]
    [Address(RVA = "0x22A2AE0", Offset = "0x22A14E0", VA = "0x1822A2AE0")]
    public static GPUInstancerShaderBindings GetDefaultGPUInstancerShaderBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C95 token=0x6007C95 RVA=0x22A2AE0");
    }

    [Token(Token = "0x6007C96")]
    [Address(RVA = "0x22A2B70", Offset = "0x22A1570", VA = "0x1822A2B70", Slot = "6")]
    public virtual void SetDefaultGPUInstancerBillboardAtlasBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C96 token=0x6007C96 RVA=0x22A2B70");
    }

    [Token(Token = "0x6007C97")]
    [Address(RVA = "0x22A2D10", Offset = "0x22A1710", VA = "0x1822A2D10")]
    public static GPUInstancerBillboardAtlasBindings GetDefaultGPUInstancerBillboardAtlasBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C97 token=0x6007C97 RVA=0x22A2D10");
    }

    [Token(Token = "0x6007C98")]
    [Address(RVA = "0x22A2DA0", Offset = "0x22A17A0", VA = "0x1822A2DA0", Slot = "7")]
    public virtual void SetDefaultShaderVariantCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C98 token=0x6007C98 RVA=0x22A2DA0");
    }

    [Token(Token = "0x6007C99")]
    [Address(RVA = "0x22A2F60", Offset = "0x22A1960", VA = "0x1822A2F60")]
    public static ShaderVariantCollection GetDefaultShaderVariantCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C99 token=0x6007C99 RVA=0x22A2F60");
    }

    [Token(Token = "0x6007C9A")]
    [Address(RVA = "0x22A2FF0", Offset = "0x22A19F0", VA = "0x1822A2FF0", Slot = "8")]
    public virtual void SetDefaultShaderVariants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9A token=0x6007C9A RVA=0x22A2FF0");
    }

    [Token(Token = "0x6007C9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void AddShaderVariantToCollection(string shaderName, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9B token=0x6007C9B RVA=0x6C2000");
    }

    [Token(Token = "0x6007C9C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void AddShaderVariantToCollection(Material material, [Optional] string extensionCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9C token=0x6007C9C RVA=0x6C2000");
    }

    [Token(Token = "0x6007C9D")]
    [Address(RVA = "0x22A30D0", Offset = "0x22A1AD0", VA = "0x1822A30D0")]
    public GPUIMatrixHandlingType GetMatrixHandlingType(GPUIPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9D token=0x6007C9D RVA=0x22A30D0");
    }

    [Token(Token = "0x6007C9E")]
    [Address(RVA = "0x22A31C0", Offset = "0x22A1BC0", VA = "0x1822A31C0")]
    public GPUIComputeThreadCount GetComputeThreadCount(GPUIPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9E token=0x6007C9E RVA=0x22A31C0");
    }

    [Token(Token = "0x6007C9F")]
    [Address(RVA = "0x22A32B0", Offset = "0x22A1CB0", VA = "0x1822A32B0")]
    public GPUInstancerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C9F token=0x6007C9F RVA=0x22A32B0");
    }
}
