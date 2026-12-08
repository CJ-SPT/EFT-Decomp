// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure.Data;
using Unity.Collections;
using Unity.Jobs;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000294")]
public class FlashLightBatch : FlareBatch
{
    [Token(Token = "0x4001160")]
    [FieldOffset(Offset = "0x58")]
    private readonly FlareOverlapSettings _settings;

    [Token(Token = "0x4001161")]
    [FieldOffset(Offset = "0x60")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x4001162")]
    [FieldOffset(Offset = "0x68")]
    private readonly DynamicValues _dynamicValues;

    [Token(Token = "0x170006ED")]
    public override bool IsInstant
    {
        [Token(Token = "0x600116C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600116C nativeRVA=0x746A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600116D")]
    [Address(RVA = "0x4B64170", Offset = "0x4B62B70", VA = "0x184B64170")]
    public FlashLightBatch(ProFlareAtlas atlas, FlareOverlapSettings settings, LightStorage lightStorage, DynamicValues dynamicValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116D token=0x600116D RVA=0x4B64170");
    }

    [Token(Token = "0x600116E")]
    [Address(RVA = "0x4B64310", Offset = "0x4B62D10", VA = "0x184B64310", Slot = "5")]
    protected override JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<FlareData> flares, NativeList<FlareGpuData> gpuData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116E token=0x600116E RVA=0x4B64310");
    }
}
