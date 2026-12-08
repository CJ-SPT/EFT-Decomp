// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D48")]
public class StaticDeferredDecalDrawInstance
{
    [Token(Token = "0x4004EF1")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private CommandBuffer CommandBuffer__BackingField;

    [Token(Token = "0x4004EF2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x4004EF3")]
    [FieldOffset(Offset = "0x30")]
    private Material _material;

    [Token(Token = "0x4004EF4")]
    [FieldOffset(Offset = "0x38")]
    private bool _isMaterialInstance;

    [Token(Token = "0x4004EF5")]
    [FieldOffset(Offset = "0x40")]
    private readonly SortedList<int, Material> _materials;

    [Token(Token = "0x4004EF6")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<int> _textureArrayMaterialKeys;

    [Token(Token = "0x4004EF7")]
    [FieldOffset(Offset = "0x50")]
    private uint[] _args;

    [Token(Token = "0x4004EF8")]
    [FieldOffset(Offset = "0x58")]
    private ComputeBuffer _argsBuffer;

    [Token(Token = "0x4004EF9")]
    [FieldOffset(Offset = "0x60")]
    private int _startIndex;

    [Token(Token = "0x4004EFA")]
    [FieldOffset(Offset = "0x64")]
    private int bumpWidth;

    [Token(Token = "0x4004EFB")]
    [FieldOffset(Offset = "0x68")]
    private int bumpHeight;

    [Token(Token = "0x4004EFC")]
    [FieldOffset(Offset = "0x6C")]
    private TextureFormat bumpFormat;

    [Token(Token = "0x4004EFD")]
    [FieldOffset(Offset = "0x0")]
    private static ComputeBuffer _localToWorldMatrixBuffer;

    [Token(Token = "0x4004EFE")]
    [FieldOffset(Offset = "0x8")]
    private static ComputeBuffer _worldToLocalMatrixBuffer;

    [Token(Token = "0x4004EFF")]
    [FieldOffset(Offset = "0x10")]
    private static ComputeBuffer _uvStartEndBuffer;

    [Token(Token = "0x4004F00")]
    [FieldOffset(Offset = "0x18")]
    private static ComputeBuffer _normalEdgeClipAndFadeoffBuffer;

    [Token(Token = "0x4004F01")]
    [FieldOffset(Offset = "0x20")]
    private static ComputeBuffer _tintBuffer;

    [Token(Token = "0x4004F02")]
    [FieldOffset(Offset = "0x28")]
    private static ComputeBuffer _textureArrayIndexBuffer;

    [Token(Token = "0x4004F03")]
    [FieldOffset(Offset = "0x30")]
    private static ComputeBuffer _scaleOffsetBuffer;

    [Token(Token = "0x4004F04")]
    [FieldOffset(Offset = "0x38")]
    private static ComputeBuffer _colorBuffer;

    [Token(Token = "0x4004F05")]
    [FieldOffset(Offset = "0x40")]
    private static ComputeBuffer _normalPowerBuffer;

    [Token(Token = "0x4004F06")]
    [FieldOffset(Offset = "0x48")]
    private static ComputeBuffer _specularColorBuffer;

    [Token(Token = "0x4004F07")]
    [FieldOffset(Offset = "0x50")]
    private static ComputeBuffer _specSmoothnessBuffer;

    [Token(Token = "0x4004F08")]
    [FieldOffset(Offset = "0x58")]
    private static ComputeBuffer _alphaMultiplierBuffer;

    [Token(Token = "0x4004F09")]
    [FieldOffset(Offset = "0x60")]
    private static ComputeBuffer _temperatureBuffer;

    [Token(Token = "0x4004F0A")]
    [FieldOffset(Offset = "0x70")]
    private int _decalsCount;

    [Token(Token = "0x4004F0B")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _toWorldMatrixBuffer;

    [Token(Token = "0x4004F0C")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _toLocalMatrixBuffer;

    [Token(Token = "0x4004F0D")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int _startEndBuffer;

    [Token(Token = "0x4004F0E")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int _edgeClipAndFadeoffBuffer;

    [Token(Token = "0x4004F0F")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int _tintBufferID;

    [Token(Token = "0x4004F10")]
    [FieldOffset(Offset = "0x7C")]
    private static readonly int _textureArrayIndexBufferID;

    [Token(Token = "0x4004F11")]
    [FieldOffset(Offset = "0x80")]
    private static readonly int _scaleOffsetBufferID;

    [Token(Token = "0x4004F12")]
    [FieldOffset(Offset = "0x84")]
    private static readonly int _colorBufferID;

    [Token(Token = "0x4004F13")]
    [FieldOffset(Offset = "0x88")]
    private static readonly int _normalPowerBufferID;

    [Token(Token = "0x4004F14")]
    [FieldOffset(Offset = "0x8C")]
    private static readonly int _specularColorBufferID;

    [Token(Token = "0x4004F15")]
    [FieldOffset(Offset = "0x90")]
    private static readonly int _specSmoothnessBufferID;

    [Token(Token = "0x4004F16")]
    [FieldOffset(Offset = "0x94")]
    private static readonly int _alphaMultiplierBufferID;

    [Token(Token = "0x4004F17")]
    [FieldOffset(Offset = "0x98")]
    private static readonly int _temperatureBufferID;

    [Token(Token = "0x4004F18")]
    [FieldOffset(Offset = "0x9C")]
    private static readonly int _colorPropertyID;

    [Token(Token = "0x4004F19")]
    [FieldOffset(Offset = "0xA0")]
    private static readonly int _normalPowerPropertyID;

    [Token(Token = "0x4004F1A")]
    [FieldOffset(Offset = "0xA4")]
    private static readonly int _specularColorPropertyID;

    [Token(Token = "0x4004F1B")]
    [FieldOffset(Offset = "0xA8")]
    private static readonly int _specSmoothnessPropertyID;

    [Token(Token = "0x4004F1C")]
    [FieldOffset(Offset = "0xAC")]
    private static readonly int _alphaMultiplierPropertyID;

    [Token(Token = "0x4004F1D")]
    [FieldOffset(Offset = "0xB0")]
    private static readonly int _temperaturePropertyID;

    [Token(Token = "0x4004F1E")]
    [FieldOffset(Offset = "0xB4")]
    private static readonly int _mainTextureID;

    [Token(Token = "0x4004F1F")]
    [FieldOffset(Offset = "0xB8")]
    private static readonly int _bumpMapTextureID;

    [Token(Token = "0x4004F20")]
    [FieldOffset(Offset = "0xBC")]
    private static readonly int _mainTextureArrayID;

    [Token(Token = "0x4004F21")]
    [FieldOffset(Offset = "0xC0")]
    private static readonly int _bumpTextureArrayID;

    [Token(Token = "0x4004F22")]
    [FieldOffset(Offset = "0x78")]
    private Texture2DArray _mainTextureArray;

    [Token(Token = "0x4004F23")]
    [FieldOffset(Offset = "0x80")]
    private Texture2DArray _bumpTextureArray;

    [Token(Token = "0x17000DAF")]
    public ComputeBuffer ArgsBuffer
    {
        [Token(Token = "0x6005AD6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06005AD6 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._argsBuffer;
        }
    }

    [Token(Token = "0x17000DB0")]
    public Material Material
    {
        [Token(Token = "0x6005AD7")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06005AD7 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000DB1")]
    public CommandBuffer CommandBuffer
    {
        [Token(Token = "0x6005AD8")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005AD8 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CommandBuffer__BackingField;
        }
        [Token(Token = "0x6005AD9")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD9 token=0x6005AD9 RVA=0x700780"); }
    }

    [Token(Token = "0x17000DB2")]
    public Bounds Bounds
    {
        [Token(Token = "0x6005ADA")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ADA token=0x6005ADA RVA=0x760320"); }
        [Token(Token = "0x6005ADB")]
        [Address(RVA = "0x1F5E7E0", Offset = "0x1F5D1E0", VA = "0x181F5E7E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ADB token=0x6005ADB RVA=0x1F5E7E0"); }
    }

    [Token(Token = "0x17000DB3")]
    public int Count
    {
        [Token(Token = "0x6005ADC")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x06005ADC nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._decalsCount;
        }
    }

    [Token(Token = "0x17000DB4")]
    public int StartIndex
    {
        [Token(Token = "0x6005ADD")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x06005ADD nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startIndex;
        }
    }

    [Token(Token = "0x17000DB5")]
    public ComputeBuffer LocalToWorldMatrixBuffer
    {
        [Token(Token = "0x6005ADE")]
        [Address(RVA = "0x1F5E800", Offset = "0x1F5D200", VA = "0x181F5E800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ADE token=0x6005ADE RVA=0x1F5E800"); }
    }

    [Token(Token = "0x17000DB6")]
    public ComputeBuffer WorldToLocalMatrixBuffer
    {
        [Token(Token = "0x6005ADF")]
        [Address(RVA = "0x1F5E860", Offset = "0x1F5D260", VA = "0x181F5E860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ADF token=0x6005ADF RVA=0x1F5E860"); }
    }

    [Token(Token = "0x17000DB7")]
    public ComputeBuffer UVStartEndBuffer
    {
        [Token(Token = "0x6005AE0")]
        [Address(RVA = "0x1F5E8C0", Offset = "0x1F5D2C0", VA = "0x181F5E8C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE0 token=0x6005AE0 RVA=0x1F5E8C0"); }
    }

    [Token(Token = "0x17000DB8")]
    public ComputeBuffer NormalEdgeClipAndFadeoffBuffer
    {
        [Token(Token = "0x6005AE1")]
        [Address(RVA = "0x1F5E920", Offset = "0x1F5D320", VA = "0x181F5E920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE1 token=0x6005AE1 RVA=0x1F5E920"); }
    }

    [Token(Token = "0x17000DB9")]
    public ComputeBuffer TintBuffer
    {
        [Token(Token = "0x6005AE2")]
        [Address(RVA = "0x1F5E980", Offset = "0x1F5D380", VA = "0x181F5E980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE2 token=0x6005AE2 RVA=0x1F5E980"); }
    }

    [Token(Token = "0x6005AE3")]
    [Address(RVA = "0x1F5E9E0", Offset = "0x1F5D3E0", VA = "0x181F5E9E0")]
    public static void InitGlobalBuffers(int decalsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE3 token=0x6005AE3 RVA=0x1F5E9E0");
    }

    [Token(Token = "0x6005AE4")]
    [Address(RVA = "0x1F5EC80", Offset = "0x1F5D680", VA = "0x181F5EC80")]
    public void InitInstance(Material material, bool isMaterialInstance, int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE4 token=0x6005AE4 RVA=0x1F5EC80");
    }

    [Token(Token = "0x6005AE5")]
    [Address(RVA = "0x1648390", Offset = "0x1646D90", VA = "0x181648390")]
    public void SetStartIndex(int startIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE5 token=0x6005AE5 RVA=0x1648390");
    }

    [Token(Token = "0x6005AE6")]
    [Address(RVA = "0x1F5ED00", Offset = "0x1F5D700", VA = "0x181F5ED00")]
    private void InitArgsBuffer(int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE6 token=0x6005AE6 RVA=0x1F5ED00");
    }

    [Token(Token = "0x6005AE7")]
    private static void InitComputeBuffer<T>(ref ComputeBuffer computeBuffer, int decalsCount)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE7 token=0x6005AE7 RVA=unavailable");
    }

    [Token(Token = "0x6005AE8")]
    [Address(RVA = "0x1F5EF20", Offset = "0x1F5D920", VA = "0x181F5EF20")]
    public void UpdateBuffers(List<StaticDeferredDecal> decals, Mesh mesh, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE8 token=0x6005AE8 RVA=0x1F5EF20");
    }

    [Token(Token = "0x6005AE9")]
    [Address(RVA = "0x1F5F860", Offset = "0x1F5E260", VA = "0x181F5F860")]
    private void CreateTextureArray(ref Texture2DArray textureArray, int width, int height, TextureFormat format, int textureID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AE9 token=0x6005AE9 RVA=0x1F5F860");
    }

    [Token(Token = "0x6005AEA")]
    [Address(RVA = "0x1F5FF40", Offset = "0x1F5E940", VA = "0x181F5FF40")]
    private void CopyMipsManual(Texture2D texture, Texture2DArray textureArray, int slice, int startMip, int endMip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AEA token=0x6005AEA RVA=0x1F5FF40");
    }

    [Token(Token = "0x6005AEB")]
    [Address(RVA = "0x1F60180", Offset = "0x1F5EB80", VA = "0x181F60180")]
    private void UpdateArgsBuffer(int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AEB token=0x6005AEB RVA=0x1F60180");
    }

    [Token(Token = "0x6005AEC")]
    [Address(RVA = "0x1F601E0", Offset = "0x1F5EBE0", VA = "0x181F601E0")]
    private void UpdateLocalToWorldBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AEC token=0x6005AEC RVA=0x1F601E0");
    }

    [Token(Token = "0x6005AED")]
    [Address(RVA = "0x1F60520", Offset = "0x1F5EF20", VA = "0x181F60520")]
    private void UpdateWorldToLocalBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AED token=0x6005AED RVA=0x1F60520");
    }

    [Token(Token = "0x6005AEE")]
    [Address(RVA = "0x1F60860", Offset = "0x1F5F260", VA = "0x181F60860")]
    private void UpdateUVStartEndBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AEE token=0x6005AEE RVA=0x1F60860");
    }

    [Token(Token = "0x6005AEF")]
    [Address(RVA = "0x1F60A10", Offset = "0x1F5F410", VA = "0x181F60A10")]
    private void UpdateNormalEdgeClipAndFadeoffBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AEF token=0x6005AEF RVA=0x1F60A10");
    }

    [Token(Token = "0x6005AF0")]
    [Address(RVA = "0x1F60BE0", Offset = "0x1F5F5E0", VA = "0x181F60BE0")]
    private void UpdateTintBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF0 token=0x6005AF0 RVA=0x1F60BE0");
    }

    [Token(Token = "0x6005AF1")]
    [Address(RVA = "0x1F60DA0", Offset = "0x1F5F7A0", VA = "0x181F60DA0")]
    private bool UpdateTextureArrayIndices(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF1 token=0x6005AF1 RVA=0x1F60DA0");
    }

    [Token(Token = "0x6005AF2")]
    [Address(RVA = "0x1F61F50", Offset = "0x1F60950", VA = "0x181F61F50")]
    public void DestroyResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF2 token=0x6005AF2 RVA=0x1F61F50");
    }

    [Token(Token = "0x6005AF3")]
    [Address(RVA = "0x1F620A0", Offset = "0x1F60AA0", VA = "0x181F620A0")]
    public static void DestroyDataComputeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF3 token=0x6005AF3 RVA=0x1F620A0");
    }

    [Token(Token = "0x6005AF4")]
    [Address(RVA = "0x1F62220", Offset = "0x1F60C20", VA = "0x181F62220")]
    private static void ReleaseComputeBuffer(ref ComputeBuffer computeBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF4 token=0x6005AF4 RVA=0x1F62220");
    }

    [Token(Token = "0x6005AF5")]
    [Address(RVA = "0x1F62290", Offset = "0x1F60C90", VA = "0x181F62290")]
    private void DestroyTextureArray(ref Texture2DArray textureArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF5 token=0x6005AF5 RVA=0x1F62290");
    }

    [Token(Token = "0x6005AF6")]
    [Address(RVA = "0x1F62400", Offset = "0x1F60E00", VA = "0x181F62400")]
    public StaticDeferredDecalDrawInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF6 token=0x6005AF6 RVA=0x1F62400");
    }

    [Token(Token = "0x6005AF7")]
    [Address(RVA = "0x1F625D0", Offset = "0x1F60FD0", VA = "0x181F625D0")]
    static StaticDeferredDecalDrawInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF7 token=0x6005AF7 RVA=0x1F625D0");
    }
}
