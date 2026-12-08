// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace MultiFlare;

[Token(Token = "0x2000F4A")]
public class FlareBatch : IFlareBatch
{
    [Token(Token = "0x4005F4C")]
    protected const int InterLoopBatchCount = 100;

    [Token(Token = "0x4005F4D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int FlareBufferId;

    [Token(Token = "0x4005F4E")]
    [FieldOffset(Offset = "0x10")]
    private readonly ProFlareAtlas _atlas;

    [Token(Token = "0x4005F4F")]
    [FieldOffset(Offset = "0x18")]
    private readonly BatchSettings _settings;

    [Token(Token = "0x4005F50")]
    [FieldOffset(Offset = "0x20")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x4005F51")]
    [FieldOffset(Offset = "0x28")]
    private GraphicsBuffer _gpuBuffer;

    [Token(Token = "0x4005F52")]
    [FieldOffset(Offset = "0x30")]
    private NativeList<FlareData> _flares;

    [Token(Token = "0x4005F53")]
    [FieldOffset(Offset = "0x38")]
    private NativeList<FlareGpuData> _gpuData;

    [Token(Token = "0x4005F54")]
    [FieldOffset(Offset = "0x40")]
    private JobHandle _handle;

    [Token(Token = "0x4005F55")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly Material Material__BackingField;

    [Token(Token = "0x17000FFF")]
    public virtual bool IsInstant
    {
        [Token(Token = "0x6006766")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06006766 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001000")]
    public Material Material
    {
        [Token(Token = "0x6006767")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006767 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
    }

    [Token(Token = "0x17001001")]
    public int Length
    {
        [Token(Token = "0x6006768")]
        [Address(RVA = "0x20D7700", Offset = "0x20D6100", VA = "0x1820D7700", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006768 token=0x6006768 RVA=0x20D7700"); }
    }

    [Token(Token = "0x17001002")]
    public int Capacity
    {
        [Token(Token = "0x6006769")]
        [Address(RVA = "0x20D7750", Offset = "0x20D6150", VA = "0x1820D7750", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006769 token=0x6006769 RVA=0x20D7750"); }
    }

    [Token(Token = "0x600676A")]
    [Address(RVA = "0x20D77A0", Offset = "0x20D61A0", VA = "0x1820D77A0")]
    public FlareBatch(ProFlareAtlas atlas, BatchSettings settings, LightStorage lightStorage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676A token=0x600676A RVA=0x20D77A0");
    }

    [Token(Token = "0x600676B")]
    [Address(RVA = "0x20D7BC0", Offset = "0x20D65C0", VA = "0x1820D7BC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676B token=0x600676B RVA=0x20D7BC0");
    }

    [Token(Token = "0x600676C")]
    [Address(RVA = "0x20D7D70", Offset = "0x20D6770", VA = "0x1820D7D70")]
    public void Schedule(JobHandle dependsOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676C token=0x600676C RVA=0x20D7D70");
    }

    [Token(Token = "0x600676D")]
    [Address(RVA = "0x20D7E20", Offset = "0x20D6820", VA = "0x1820D7E20")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676D token=0x600676D RVA=0x20D7E20");
    }

    [Token(Token = "0x600676E")]
    [Address(RVA = "0x20D80A0", Offset = "0x20D6AA0", VA = "0x1820D80A0")]
    public void ApplyRenderCommands(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676E token=0x600676E RVA=0x20D80A0");
    }

    [Token(Token = "0x600676F")]
    [Address(RVA = "0x20D81E0", Offset = "0x20D6BE0", VA = "0x1820D81E0")]
    public void Add(int lightIndex, Flare flare)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600676F token=0x600676F RVA=0x20D81E0");
    }

    [Token(Token = "0x6006770")]
    [Address(RVA = "0x20D84F0", Offset = "0x20D6EF0", VA = "0x1820D84F0")]
    public void Remove(int removedLightIndex, int replacedLightIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006770 token=0x6006770 RVA=0x20D84F0");
    }

    [Token(Token = "0x6006771")]
    [Address(RVA = "0x20D8620", Offset = "0x20D7020", VA = "0x1820D8620", Slot = "8")]
    protected virtual JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<FlareData> flares, NativeList<FlareGpuData> gpuData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006771 token=0x6006771 RVA=0x20D8620");
    }

    [Token(Token = "0x6006772")]
    [Address(RVA = "0x20D8740", Offset = "0x20D7140", VA = "0x1820D8740")]
    private void ResizeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006772 token=0x6006772 RVA=0x20D8740");
    }

    [Token(Token = "0x6006773")]
    [Address(RVA = "0x20D8970", Offset = "0x20D7370", VA = "0x1820D8970")]
    private void LogWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006773 token=0x6006773 RVA=0x20D8970");
    }

    [Token(Token = "0x6006774")]
    [Address(RVA = "0x20D8A90", Offset = "0x20D7490", VA = "0x1820D8A90")]
    static FlareBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006774 token=0x6006774 RVA=0x20D8A90");
    }
}
