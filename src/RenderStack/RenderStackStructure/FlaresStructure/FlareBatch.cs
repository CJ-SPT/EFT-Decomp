// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure.Data;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000293")]
public class FlareBatch
{
    [Token(Token = "0x4001156")]
    protected const int InterLoopBatchCount = 100;

    [Token(Token = "0x4001157")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int FlareBufferId;

    [Token(Token = "0x4001158")]
    [FieldOffset(Offset = "0x10")]
    private readonly ProFlareAtlas _atlas;

    [Token(Token = "0x4001159")]
    [FieldOffset(Offset = "0x18")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x400115A")]
    [FieldOffset(Offset = "0x20")]
    private readonly DynamicValues _dynamicValues;

    [Token(Token = "0x400115B")]
    [FieldOffset(Offset = "0x28")]
    private GraphicsBuffer _gpuBuffer;

    [Token(Token = "0x400115C")]
    [FieldOffset(Offset = "0x30")]
    private NativeList<FlareData> _flares;

    [Token(Token = "0x400115D")]
    [FieldOffset(Offset = "0x38")]
    private NativeList<FlareGpuData> _gpuData;

    [Token(Token = "0x400115E")]
    [FieldOffset(Offset = "0x40")]
    private JobHandle _handle;

    [Token(Token = "0x400115F")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly Material Material__BackingField;

    [Token(Token = "0x170006E8")]
    public virtual bool IsInstant
    {
        [Token(Token = "0x600115D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600115D nativeRVA=0x6C3680.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170006E9")]
    public Material Material
    {
        [Token(Token = "0x600115E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600115E nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
    }

    [Token(Token = "0x170006EA")]
    public int TotalFlareCount
    {
        [Token(Token = "0x600115F")]
        [Address(RVA = "0x4B62E80", Offset = "0x4B61880", VA = "0x184B62E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115F token=0x600115F RVA=0x4B62E80"); }
    }

    [Token(Token = "0x170006EB")]
    public int FlareToRender
    {
        [Token(Token = "0x6001160")]
        [Address(RVA = "0x4B62ED0", Offset = "0x4B618D0", VA = "0x184B62ED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001160 token=0x6001160 RVA=0x4B62ED0"); }
    }

    [Token(Token = "0x170006EC")]
    public int Capacity
    {
        [Token(Token = "0x6001161")]
        [Address(RVA = "0x4B62F20", Offset = "0x4B61920", VA = "0x184B62F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001161 token=0x6001161 RVA=0x4B62F20"); }
    }

    [Token(Token = "0x6001162")]
    [Address(RVA = "0x4B62F70", Offset = "0x4B61970", VA = "0x184B62F70")]
    public FlareBatch(ProFlareAtlas atlas, BatchSettings settings, LightStorage lightStorage, DynamicValues dynamicValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001162 token=0x6001162 RVA=0x4B62F70");
    }

    [Token(Token = "0x6001163")]
    [Address(RVA = "0x4B633B0", Offset = "0x4B61DB0", VA = "0x184B633B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001163 token=0x6001163 RVA=0x4B633B0");
    }

    [Token(Token = "0x6001164")]
    [Address(RVA = "0x4B634E0", Offset = "0x4B61EE0", VA = "0x184B634E0")]
    public void Schedule(JobHandle dependsOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001164 token=0x6001164 RVA=0x4B634E0");
    }

    [Token(Token = "0x6001165")]
    [Address(RVA = "0x4B635C0", Offset = "0x4B61FC0", VA = "0x184B635C0")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001165 token=0x6001165 RVA=0x4B635C0");
    }

    [Token(Token = "0x6001166")]
    [Address(RVA = "0x4B63860", Offset = "0x4B62260", VA = "0x184B63860")]
    public void Add(int lightIndex, Flare flare)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001166 token=0x6001166 RVA=0x4B63860");
    }

    [Token(Token = "0x6001167")]
    [Address(RVA = "0x4B63B70", Offset = "0x4B62570", VA = "0x184B63B70")]
    public void Remove(int removedLightIndex, int replacedLightIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001167 token=0x6001167 RVA=0x4B63B70");
    }

    [Token(Token = "0x6001168")]
    [Address(RVA = "0x4B63CA0", Offset = "0x4B626A0", VA = "0x184B63CA0", Slot = "5")]
    protected virtual JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<FlareData> flares, NativeList<FlareGpuData> gpuData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001168 token=0x6001168 RVA=0x4B63CA0");
    }

    [Token(Token = "0x6001169")]
    [Address(RVA = "0x4B63DC0", Offset = "0x4B627C0", VA = "0x184B63DC0")]
    private void ResizeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001169 token=0x6001169 RVA=0x4B63DC0");
    }

    [Token(Token = "0x600116A")]
    [Address(RVA = "0x4B63FF0", Offset = "0x4B629F0", VA = "0x184B63FF0")]
    private void LogWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116A token=0x600116A RVA=0x4B63FF0");
    }

    [Token(Token = "0x600116B")]
    [Address(RVA = "0x4B64110", Offset = "0x4B62B10", VA = "0x184B64110")]
    static FlareBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116B token=0x600116B RVA=0x4B64110");
    }
}
