// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D4D")]
public class StaticDeferredDecalQuadTreeDrawInstance
{
    [Token(Token = "0x4004F31")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private CommandBuffer CommandBuffer__BackingField;

    [Token(Token = "0x4004F32")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x4004F33")]
    [FieldOffset(Offset = "0x30")]
    private Material _material;

    [Token(Token = "0x4004F34")]
    [FieldOffset(Offset = "0x38")]
    private uint[] _args;

    [Token(Token = "0x4004F35")]
    [FieldOffset(Offset = "0x40")]
    private ComputeBuffer _argsBuffer;

    [Token(Token = "0x4004F36")]
    [FieldOffset(Offset = "0x48")]
    private ComputeBuffer _localToWorldMatrixBuffer;

    [Token(Token = "0x4004F37")]
    [FieldOffset(Offset = "0x50")]
    private ComputeBuffer _worldToLocalMatrixBuffer;

    [Token(Token = "0x4004F38")]
    [FieldOffset(Offset = "0x58")]
    private ComputeBuffer _uvStartEndBuffer;

    [Token(Token = "0x4004F39")]
    [FieldOffset(Offset = "0x60")]
    private ComputeBuffer _normalEdgeClipAndFadeoffBuffer;

    [Token(Token = "0x4004F3A")]
    [FieldOffset(Offset = "0x68")]
    private ComputeBuffer _tintBuffer;

    [Token(Token = "0x4004F3B")]
    [FieldOffset(Offset = "0x70")]
    private bool _enabled;

    [Token(Token = "0x4004F3C")]
    [FieldOffset(Offset = "0x78")]
    private HashSet<Camera> _cameras;

    [Token(Token = "0x4004F3D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _toWorldMatrixBuffer;

    [Token(Token = "0x4004F3E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _toLocalMatrixBuffer;

    [Token(Token = "0x4004F3F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _startEndBuffer;

    [Token(Token = "0x4004F40")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _edgeClipAndFadeoffBuffer;

    [Token(Token = "0x4004F41")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _tintBufferID;

    [Token(Token = "0x17000DBA")]
    public ComputeBuffer ArgsBuffer
    {
        [Token(Token = "0x6005B06")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06005B06 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._argsBuffer;
        }
    }

    [Token(Token = "0x17000DBB")]
    public Material Material
    {
        [Token(Token = "0x6005B07")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06005B07 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000DBC")]
    public CommandBuffer CommandBuffer
    {
        [Token(Token = "0x6005B08")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005B08 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CommandBuffer__BackingField;
        }
        [Token(Token = "0x6005B09")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B09 token=0x6005B09 RVA=0x700780"); }
    }

    [Token(Token = "0x17000DBD")]
    public Bounds Bounds
    {
        [Token(Token = "0x6005B0A")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B0A token=0x6005B0A RVA=0x760320"); }
        [Token(Token = "0x6005B0B")]
        [Address(RVA = "0x1F5E7E0", Offset = "0x1F5D1E0", VA = "0x181F5E7E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B0B token=0x6005B0B RVA=0x1F5E7E0"); }
    }

    [Token(Token = "0x6005B0C")]
    [Address(RVA = "0x1F64980", Offset = "0x1F63380", VA = "0x181F64980")]
    public void InitBuffers(Material material, int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B0C token=0x6005B0C RVA=0x1F64980");
    }

    [Token(Token = "0x6005B0D")]
    [Address(RVA = "0x1F64A80", Offset = "0x1F63480", VA = "0x181F64A80")]
    public void AddCommandBufferToCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B0D token=0x6005B0D RVA=0x1F64A80");
    }

    [Token(Token = "0x6005B0E")]
    [Address(RVA = "0x1F64B10", Offset = "0x1F63510", VA = "0x181F64B10")]
    public void EnableCommandBuffer(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B0E token=0x6005B0E RVA=0x1F64B10");
    }

    [Token(Token = "0x6005B0F")]
    [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
    public bool IsCommandBufferEnabled()
    {
        // Reimplemented token=0x06005B0F nativeRVA=0x1194870.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._enabled;
    }

    [Token(Token = "0x6005B10")]
    [Address(RVA = "0x1F64CD0", Offset = "0x1F636D0", VA = "0x181F64CD0")]
    private void InitArgsBuffer(int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B10 token=0x6005B10 RVA=0x1F64CD0");
    }

    [Token(Token = "0x6005B11")]
    [Address(RVA = "0x1F64EE0", Offset = "0x1F638E0", VA = "0x181F64EE0")]
    private void InitComputeBuffer(ref ComputeBuffer computeBuffer, int stride, int decalsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B11 token=0x6005B11 RVA=0x1F64EE0");
    }

    [Token(Token = "0x6005B12")]
    [Address(RVA = "0x1F64FC0", Offset = "0x1F639C0", VA = "0x181F64FC0")]
    public void UpdateBuffers(List<StaticDeferredDecal> decals, Mesh mesh, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B12 token=0x6005B12 RVA=0x1F64FC0");
    }

    [Token(Token = "0x6005B13")]
    [Address(RVA = "0x1F65220", Offset = "0x1F63C20", VA = "0x181F65220")]
    private void UpdateArgsBuffer(int decalsCount, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B13 token=0x6005B13 RVA=0x1F65220");
    }

    [Token(Token = "0x6005B14")]
    [Address(RVA = "0x1F65280", Offset = "0x1F63C80", VA = "0x181F65280")]
    private void UpdateLocalToWorldBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B14 token=0x6005B14 RVA=0x1F65280");
    }

    [Token(Token = "0x6005B15")]
    [Address(RVA = "0x1F65640", Offset = "0x1F64040", VA = "0x181F65640")]
    private void UpdateWorldToLocalBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B15 token=0x6005B15 RVA=0x1F65640");
    }

    [Token(Token = "0x6005B16")]
    [Address(RVA = "0x1F65A00", Offset = "0x1F64400", VA = "0x181F65A00")]
    private void UpdateUVStartEndBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B16 token=0x6005B16 RVA=0x1F65A00");
    }

    [Token(Token = "0x6005B17")]
    [Address(RVA = "0x1F65C20", Offset = "0x1F64620", VA = "0x181F65C20")]
    private void UpdateNormalEdgeClipAndFadeoffBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B17 token=0x6005B17 RVA=0x1F65C20");
    }

    [Token(Token = "0x6005B18")]
    [Address(RVA = "0x1F65E70", Offset = "0x1F64870", VA = "0x181F65E70")]
    private void UpdateTintBuffer(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B18 token=0x6005B18 RVA=0x1F65E70");
    }

    [Token(Token = "0x6005B19")]
    [Address(RVA = "0x1F660B0", Offset = "0x1F64AB0", VA = "0x181F660B0")]
    public void DestroyBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B19 token=0x6005B19 RVA=0x1F660B0");
    }

    [Token(Token = "0x6005B1A")]
    [Address(RVA = "0x1F66120", Offset = "0x1F64B20", VA = "0x181F66120")]
    private void DestroyDataComputeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1A token=0x6005B1A RVA=0x1F66120");
    }

    [Token(Token = "0x6005B1B")]
    [Address(RVA = "0x1F66180", Offset = "0x1F64B80", VA = "0x181F66180")]
    private void ReleaseComputeBuffer(ref ComputeBuffer computeBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1B token=0x6005B1B RVA=0x1F66180");
    }

    [Token(Token = "0x6005B1C")]
    [Address(RVA = "0x1F661F0", Offset = "0x1F64BF0", VA = "0x181F661F0")]
    public StaticDeferredDecalQuadTreeDrawInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1C token=0x6005B1C RVA=0x1F661F0");
    }

    [Token(Token = "0x6005B1D")]
    [Address(RVA = "0x1F66330", Offset = "0x1F64D30", VA = "0x181F66330")]
    static StaticDeferredDecalQuadTreeDrawInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1D token=0x6005B1D RVA=0x1F66330");
    }
}
