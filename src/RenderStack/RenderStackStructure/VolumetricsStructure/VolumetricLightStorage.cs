// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000123")]
public sealed class VolumetricLightStorage : IDisposable
{
    [Token(Token = "0x40008F6")]
    private const int InitialCapacity = 64;

    [Token(Token = "0x40008F7")]
    private const int InterLoopBatchCount = 16;

    [Token(Token = "0x40008F8")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<VolumetricLight, int> _indexMap;

    [Token(Token = "0x40008F9")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<VolumetricLight> _owners;

    [Token(Token = "0x40008FA")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Light> _sources;

    [Token(Token = "0x40008FB")]
    [FieldOffset(Offset = "0x28")]
    private NativeList<VolumetricLightData> _lights;

    [Token(Token = "0x40008FC")]
    [FieldOffset(Offset = "0x30")]
    private NativeList<VolumetricLightDynamic> _dynamic;

    [Token(Token = "0x40008FD")]
    [FieldOffset(Offset = "0x38")]
    private NativeList<VolumetricGpuData> _gpu;

    [Token(Token = "0x40008FE")]
    [FieldOffset(Offset = "0x40")]
    private NativeList<VolumetricCullData> _cull;

    [Token(Token = "0x40008FF")]
    [FieldOffset(Offset = "0x48")]
    private TransformAccessArray _transforms;

    [Token(Token = "0x17000345")]
    public int Count
    {
        [Token(Token = "0x60007B3")]
        [Address(RVA = "0x4AD1F60", Offset = "0x4AD0960", VA = "0x184AD1F60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B3 token=0x60007B3 RVA=0x4AD1F60"); }
    }

    [Token(Token = "0x17000346")]
    public IReadOnlyList<VolumetricLight> Owners
    {
        [Token(Token = "0x60007B4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B4 token=0x60007B4 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000347")]
    public NativeArray<VolumetricLightDynamic> Dynamic
    {
        [Token(Token = "0x60007B5")]
        [Address(RVA = "0x4AD1FB0", Offset = "0x4AD09B0", VA = "0x184AD1FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B5 token=0x60007B5 RVA=0x4AD1FB0"); }
    }

    [Token(Token = "0x17000348")]
    public NativeArray<VolumetricCullData> Cull
    {
        [Token(Token = "0x60007B6")]
        [Address(RVA = "0x4AD2060", Offset = "0x4AD0A60", VA = "0x184AD2060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B6 token=0x60007B6 RVA=0x4AD2060"); }
    }

    [Token(Token = "0x17000349")]
    public NativeArray<VolumetricGpuData> Gpu
    {
        [Token(Token = "0x60007B7")]
        [Address(RVA = "0x4AD2110", Offset = "0x4AD0B10", VA = "0x184AD2110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B7 token=0x60007B7 RVA=0x4AD2110"); }
    }

    [Token(Token = "0x60007B8")]
    [Address(RVA = "0x4AD21C0", Offset = "0x4AD0BC0", VA = "0x184AD21C0")]
    public VolumetricLightStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B8 token=0x60007B8 RVA=0x4AD21C0");
    }

    [Token(Token = "0x60007B9")]
    [Address(RVA = "0x4AD2760", Offset = "0x4AD1160", VA = "0x184AD2760", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007B9 token=0x60007B9 RVA=0x4AD2760");
    }

    [Token(Token = "0x60007BA")]
    [Address(RVA = "0x4AD2970", Offset = "0x4AD1370", VA = "0x184AD2970")]
    public bool Contains(VolumetricLight owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BA token=0x60007BA RVA=0x4AD2970");
    }

    [Token(Token = "0x60007BB")]
    [Address(RVA = "0x4AD29F0", Offset = "0x4AD13F0", VA = "0x184AD29F0")]
    public void Add(VolumetricLight owner, Light source, in VolumetricLightData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BB token=0x60007BB RVA=0x4AD29F0");
    }

    [Token(Token = "0x60007BC")]
    [Address(RVA = "0x4AD2C80", Offset = "0x4AD1680", VA = "0x184AD2C80")]
    public void Set(VolumetricLight owner, in VolumetricLightData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BC token=0x60007BC RVA=0x4AD2C80");
    }

    [Token(Token = "0x60007BD")]
    [Address(RVA = "0x4AD2D50", Offset = "0x4AD1750", VA = "0x184AD2D50")]
    public bool Remove(VolumetricLight owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BD token=0x60007BD RVA=0x4AD2D50");
    }

    [Token(Token = "0x60007BE")]
    [Address(RVA = "0x4AD3160", Offset = "0x4AD1B60", VA = "0x184AD3160")]
    public void UpdateDynamic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BE token=0x60007BE RVA=0x4AD3160");
    }

    [Token(Token = "0x60007BF")]
    [Address(RVA = "0x4AD3690", Offset = "0x4AD2090", VA = "0x184AD3690")]
    public JobHandle Schedule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BF token=0x60007BF RVA=0x4AD3690");
    }
}
